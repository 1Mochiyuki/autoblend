using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AvaloniaUIKit;

namespace AutoBlend.UI;

internal class PlayerControls : Grid
{
    public PlayerControls(PlayerPreview preview)
    {
        var playButton = new Button { Content = new Icon { Kind = IconName.Play } };
        playButton.Click += (_, _) => preview.SetPaused(false);

        var pauseButton = new Button { Content = new Icon { Kind = IconName.Pause } };
        pauseButton.Click += (_, _) => preview.SetPaused(true);

        SetColumn(pauseButton, 1);
        ColumnDefinitions = [with("Auto,Auto")];
        HorizontalAlignment = HorizontalAlignment.Center;
        Margin = new Thickness(10, 0, 10, 0);

        Children.Add(playButton);
        Children.Add(pauseButton);
    }
}
