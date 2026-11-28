using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.Layout;
using AutoBlend.Logging;
using Avalonia.Platform.Storage;

namespace AutoBlend.UI;

internal class ClipsWindow : Window
{
    private readonly TextBlock _statusMessageText = new()
    {
        Text = string.Empty,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        Foreground = Brushes.Red,
        FontSize = 18,
        IsVisible = false

    };
    private readonly Toolbar _toolbar = new();

    private CancellationTokenSource? _workCts;
    private Task _activeWork = Task.CompletedTask;
    private readonly AppState _state = new();
    private readonly PlayerPreview _preview = new();


    public ClipsWindow()
    {
        Title = "Autoblend";
        Width = 1000;
        Height = 620;

        SizeToContent = SizeToContent.Manual;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DropEvent, OnDrop);

        _toolbar.SaveSettingsClicked += OnSaveSettingsClicked;
        _toolbar.OpenLoggerClicked += OnOpenLoggerClicked;


        Content = BuildLayout();
    }

    private LoggerWindow? _loggerWindow;

    private void OnOpenLoggerClicked(object? sender, EventArgs e)
    {
        if (_loggerWindow is { IsVisible: true })
        {
            _loggerWindow.Activate();
            return;
        }
        _loggerWindow = new LoggerWindow();
        _loggerWindow.Show(this);
    }

    private void OnSaveSettingsClicked(object? sender, EventArgs e)
    {
        _toolbar.ApplySettings(_toolbar.CaptureSettings);
    }

    private Grid BuildLayout()
    {
        var sidebar = new ClipQueue(_state);
        sidebar.SelectionChanged += async (_, _) =>
        {
            _state.SelectedClip = sidebar.SelectedItem as Clip;
            await _preview.ShowClipAsync(_state.SelectedClip);
        };
        var controls = new PlayerControls(_preview);

        Grid.SetRow(controls, 1);
        var playerArea = new Grid
        {
            RowDefinitions = [with("*,Auto")],
            Children = { _preview, controls }
        };
        Grid.SetColumn(playerArea, 1);

        var middle = new Grid
        {
            ColumnDefinitions = [with("150,*")],
            Children = { sidebar, playerArea }
        };

        Grid.SetRow(_statusMessageText, 1);
        Grid.SetRow(middle, 2);


        return new Grid
        {
            RowDefinitions = [with("Auto,Auto,*,Auto")],
            Children = { _toolbar, _statusMessageText, middle, new StartProcessingButton() },
        };
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {

        if (e.DataTransfer.Contains(DataFormat.File))
        {
            e.DragEffects = DragDropEffects.Copy;
            e.Handled = true;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {

        if (e.DataTransfer.TryGetFiles() is { } files)
        {

            foreach (var file in files.OfType<IStorageFile>())
            {
                Logger.Info($"adding {file.Name} to app state");
                _state.Clips.Add(new Clip(file));
            }

            Logger.Info($"current clips: [{string.Join(",", _state.Clips.Select(clip => clip.FileName))}]");



        }
    }




    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        if (_workCts is { IsCancellationRequested: false })
        {
            e.Cancel = true;
            _statusMessageText.Text = "Cancelling";
            _statusMessageText.IsVisible = true;
            _workCts.Cancel();
            try
            {

                await _activeWork;
            }
            catch (OperationCanceledException)
            {
                Logger.Debug("cancelled while closing, work aborted");
            }
            catch (Exception)
            {

            }
            Close();
        }
        base.OnClosing(e);
    }
}
