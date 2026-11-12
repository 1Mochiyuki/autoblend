
using Avalonia.Platform.Storage;

namespace autoblend
{
    public readonly union ProcessResult(Completed, CompletedWithErrors);

    public record Completed(List<IStorageItem> Clips)
    {
        public int SuccessCount => Clips.Count;
    }

    public record CompletedWithErrors(List<IStorageItem> Clips, List<string> Errors)
    {
        public int SuccessCount => Clips.Count;
    }
}

