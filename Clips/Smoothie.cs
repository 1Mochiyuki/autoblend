using Avalonia.Platform.Storage;
using AutoBlend.Logging;
using AutoBlend.Results;

namespace AutoBlend.Clips
{
    public class Smoothie
    {
        public static async Task<ProcessResult> FrameBlendClips(List<IStorageItem> validClips, CancellationToken ct)
        {
            var errors = new List<string>();
            var frameBlendedClips = new List<IStorageItem>();

            if (validClips.Count is 0)
            {
                return new Completed(frameBlendedClips);
            }

            try
            {
                var outDir = Path.GetDirectoryName(validClips[0].Path.LocalPath)!;
                await RunSmoothie(validClips, outDir, ct);
                frameBlendedClips.AddRange(validClips);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                errors.Add(e.Message);
            }

            if (errors.Count is not 0)
            {
                return new CompletedWithErrors(frameBlendedClips, errors);
            }
            return new Completed(frameBlendedClips);
        }

        // smoothie-rs CLI reference: https://ctt.cx/video/smoothie/cli/
        private static async Task RunSmoothie(List<IStorageItem> validClips, string outDir, CancellationToken ct)
        {
            var inputs = string.Join(", ", validClips.Select(c => $"\"{c.Path.LocalPath}\""));
            var args = $"-i {inputs} --outdir \"{outDir}\"";
            await ClipsHandler.RunToolAsync("smoothie-rs", args, ct, line => Logger.Debug($"smoothie: {line}"));
        }
    }
}
