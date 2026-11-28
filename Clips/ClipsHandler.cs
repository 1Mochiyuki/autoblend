using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Avalonia.Platform.Storage;


namespace AutoBlend.Clips
{

    public class ClipsHandler
    {

        public string? UploadErrorMessage { get; set; }
        private List<IStorageItem> ValidClips { get; } = [];
        private List<IStorageItem> InvalidClips { get; } = [];

        // Clip audio layout: mic = 0, game = 1, discord = 2, music = 3, desktop = 4, master track = 5 (audio stream indexes).
        // Each channel is resolved by its title tag ("mic", "game", ...) when the clip has one,
        // otherwise it falls back to the fixed index above (see AudioChannel in AudioFixer.cs).

        public List<IStorageItem> ProcessUploadedClips(IStorageItem[] uploadedClips)
        {

            ValidClips.Clear();

            UploadErrorMessage = null;


            foreach (var file in uploadedClips)
            {
                if (file.Name.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
                {
                    ValidClips.Add(file);

                }
                else
                {

                    InvalidClips.Add(file);
                }


            }
            if (InvalidClips.Count > 0)
            {
                UploadErrorMessage = InvalidClips.Count > 1 ? $"{InvalidClips.Count} files were of the wrong type and were ignored. Only .mp4 is supported" : $"\"{InvalidClips.First().Name}\" is of the wrong type and was ignored. Only .mp4 is supported";
            }
            return ValidClips;

        }


        // when onOutput is set, every stdout/stderr line is streamed to it while the tool runs;
        // the returned string is still the full stdout, and stderr stays buffered for error messages
        public static async Task<string> RunToolAsync(string toolName, string args, CancellationToken ct, Action<string>? onOutput = null)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = toolName,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,

            };
            using var process = new Process { StartInfo = processInfo };
            using var register = ct.Register(() => process.Kill(entireProcessTree: true));

            var output = new StringBuilder();
            var error = new StringBuilder();

            // the data handlers run on threadpool threads, so the builders are touched under a lock
            process.OutputDataReceived += (_, e) =>
            {
                if (e.Data is null) return;
                lock (output)
                {
                    output.AppendLine(e.Data);
                }
                onOutput?.Invoke(e.Data);
            };
            process.ErrorDataReceived += (_, e) =>
            {
                if (e.Data is null) return;
                lock (error)
                {
                    error.AppendLine(e.Data);
                }
                onOutput?.Invoke(e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync(ct);
            process.WaitForExit(); // without timeout: flushes the async streams so no tail lines are lost

            if (process.ExitCode != 0)
            {
                string stderr;
                lock (error)
                {
                    stderr = error.ToString();
                }
                throw new InvalidOperationException($"{toolName} failed {stderr}");
            }
            return output.ToString();
        }

    }
}
