using AutoBlend.Settings;
using Avalonia.Platform.Storage;

public record Clip(IStorageFile File)
{
    public string FileName => File.Name;
    public ClipSettings Settings { get; set; } = new();
}
