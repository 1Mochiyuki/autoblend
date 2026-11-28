using System.Diagnostics;
using System.Text.Json;
using Avalonia.Platform.Storage;
using AutoBlend.Clips;
using AutoBlend.Logging;
using AutoBlend.Results;

namespace AutoBlend.Audio
{
    public class AudioFixer(IStorageProvider storageProvider)
    {
        // audio channels on a clip: the tag name is the enum name, and the value doubles as
        // the fallback stream index for clips without title tags (mic = 0 ... master = 5)
        public enum AudioChannel
        {
            Mic = 0,
            Game = 1,
            Discord = 2,
            Music = 3,
            Desktop = 4,
            Master = 5,
        }
        private sealed record AudioStreamInfo(int AbsoluteIndex, string? Title);

        // ffprobe lists every audio stream with its absolute index and optional title tag.
        private static async Task<List<AudioStreamInfo>?> ProbeAudioStreamsAsync(string inputPath, CancellationToken ct)
        {
            try
            {
                var startInfo = new ProcessStartInfo("ffprobe")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                foreach (var arg in new[] { "-v", "error", "-select_streams", "a", "-show_entries", "stream=index:stream_tags=title", "-of", "json", inputPath })
                {
                    startInfo.ArgumentList.Add(arg);
                }

                var result = await Process.RunAndCaptureTextAsync(startInfo, ct);
                if (result.ExitStatus.Canceled)
                {
                    throw new OperationCanceledException(ct);
                }
                if (result.ExitStatus.ExitCode != 0)
                {
                    return null;
                }

                var streams = new List<AudioStreamInfo>();
                using var doc = JsonDocument.Parse(result.StandardOutput);
                foreach (var stream in doc.RootElement.GetProperty("streams").EnumerateArray())
                {
                    var index = stream.GetProperty("index").GetInt32();
                    string? title = null;
                    if (stream.TryGetProperty("tags", out var tags) &&
                        tags.TryGetProperty("title", out var titleTag) &&
                        titleTag.ValueKind == JsonValueKind.String)
                    {
                        title = titleTag.GetString();
                    }
                    streams.Add(new AudioStreamInfo(index, title));
                }
                return streams;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                return null;
            }
        }

        // resolves a channel to a stream selector: the stream tagged with the channel name
        // if one exists, otherwise the channel's fixed index
        private static string ResolveChannelInput(List<AudioStreamInfo>? audioStreams, AudioChannel channel)
        {
            var tagged = audioStreams?.FirstOrDefault(s =>
                string.Equals(s.Title?.Trim(), channel.ToString(), StringComparison.OrdinalIgnoreCase));
            return tagged is not null ? $"0:{tagged.AbsoluteIndex}" : $"0:a:{(int)channel}";
        }



        public async Task<ProcessResult> CombineAudioChannels(List<IStorageItem> validClips, CancellationToken ct, params AudioChannel[] channels)
        {
            var errors = new List<string>();
            var audioFixedClips = new List<IStorageItem>();

            if (channels.Length is 0)
            {
                errors.Add("no audio channels were selected to combine");
                return new CompletedWithErrors(audioFixedClips, errors);
            }

            if (channels.Contains(AudioChannel.Master) && channels.Length > 1)
            {
                errors.Add("the master track can't be combined with other channels");
                return new CompletedWithErrors(audioFixedClips, errors);
            }

            Logger.Debug($"channels: {string.Join(", ", channels)}");

            foreach (var clip in validClips)
            {
                try
                {
                    var inputPath = clip.Path.LocalPath;
                    var outputPath = Path.Combine(
                        Path.GetDirectoryName(inputPath)!,
                        $"{Path.GetFileNameWithoutExtension(inputPath)}-AUDIO-FIX.mp4");

                    var audioStreams = await ProbeAudioStreamsAsync(inputPath, ct);

                    string args;
                    if (channels.Contains(AudioChannel.Master))
                    {
                        args = $"-y -i \"{inputPath}\" -map 0:v -map {ResolveChannelInput(audioStreams, AudioChannel.Master)} -c:v copy -c:a aac \"{outputPath}\"";
                    }
                    else
                    {
                        var inputs = string.Concat(channels.Select(c => $"[{ResolveChannelInput(audioStreams, c)}]"));
                        args = $"-y -i \"{inputPath}\" -filter_complex \"{inputs}amix=inputs={channels.Length}:duration=longest[aout]\" -map 0:v -map \"[aout]\" -c:v copy -c:a aac \"{outputPath}\"";
                    }

                    await ClipsHandler.RunToolAsync("ffmpeg", args, ct, line => Logger.Debug($"ffmpeg: {line}"));

                    var fixedClip = (await storageProvider.TryGetFileFromPathAsync(outputPath))
                        ?? throw new InvalidOperationException($"fixed output \"{Path.GetFileName(outputPath)}\" could not be accessed");
                    audioFixedClips.Add(fixedClip);
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    errors.Add($"{clip.Name}: {e.Message}");
                }
            }

            if (errors.Count is not 0)
            {
                return new CompletedWithErrors(audioFixedClips, errors);
            }
            return new Completed(audioFixedClips);
        }
    }
}
