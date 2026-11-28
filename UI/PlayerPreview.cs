using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AutoBlend.Logging;
using HanumanInstitute.LibMpv.Avalonia;

namespace AutoBlend.UI;

internal class PlayerPreview : Grid
{
    private readonly MpvView _player = new() { IsVisible = false };
    private readonly TextBlock _placeholder = new()
    {
        Text = "Drag clips to the window and select one from the queue",
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    public PlayerPreview()
    {
        Margin = new Thickness(10);
        Children.Add(_player);
        Children.Add(_placeholder);
    }

    public async Task ShowClipAsync(Clip? clip)
    {
        if (clip is null)
        {
            _player.IsVisible = false;
            _placeholder.IsVisible = true;
            return;
        }

        _placeholder.IsVisible = false;
        _player.IsVisible = true;

        if (_player.MpvContext is { } mpv)
        {
            try
            {
                await mpv.LoadFile(clip.File.Path.LocalPath).InvokeAsync();
            }
            catch (Exception e)
            {
                Logger.Error($"Couldn't load {clip.FileName}: {e.Message}");
            }
            Logger.Info($"should be playing {clip.FileName}");
        }
    }

    public void SetPaused(bool paused)
    {
        if (_player.MpvContext is { } mpv)
        {
            mpv.Pause.Set(paused);
        }
    }
}
