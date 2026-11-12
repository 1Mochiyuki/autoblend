using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.Layout;
using autoblend;
using static autoblend.AudioFixer;

class ClipsWindow : Window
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


    public ClipsWindow()
    {
        Title = "Autoblend";
        Width = 350;
        Height = 400;
        SizeToContent = SizeToContent.Width;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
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
        _loggerWindow.Show();
    }

    private void OnSaveSettingsClicked(object? sender, EventArgs e)
    {
        _toolbar.ApplySettings(_toolbar.CaptureSettings);
    }

    private Grid BuildLayout()
    {
        Grid.SetRow(_statusMessageText, 1);

        return new Grid
        {
            RowDefinitions = [with("Auto,Auto,*")],
            Children = { _toolbar, _statusMessageText, CreateDropZone() },
        };
    }

    private static Border CreateDropZone()
    {
        var dropZone = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#1c1c1c")),
            BorderThickness = new Thickness(2),
            Margin = new Thickness(10),

            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,


            Child = new TextBlock
            {
                Text = "Drop files here",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Brushes.WhiteSmoke,
                FontSize = 18
            }
        };

        DragDrop.SetAllowDrop(dropZone, true);

        Grid.SetRow(dropZone, 2);
        return dropZone;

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


            var handler = new ClipsHandler();
            var validClips = handler.ProcessUploadedClips(files);
            Logger.Info($"received {validClips.Count} {(validClips.Count is 1 ? "clip" : "clips")}");
            if (handler.UploadErrorMessage != null)
            {
                Logger.Warn(handler.UploadErrorMessage);
                _statusMessageText.Text = handler.UploadErrorMessage;
                _statusMessageText.IsVisible = true;
            }

            var channels = new List<AudioChannel>();
            if (_toolbar.CombineMicAudio) channels.Add(AudioChannel.Mic);
            if (_toolbar.CombineGameAudio) channels.Add(AudioChannel.Game);
            if (_toolbar.CombineDiscordAudio) channels.Add(AudioChannel.Discord);
            if (_toolbar.CombineMusicAudio) channels.Add(AudioChannel.Music);
            if (_toolbar.CombineDesktopAudio) channels.Add(AudioChannel.Desktop);
            if (_toolbar.UseMaster) channels.Add(AudioChannel.Master);

            _workCts?.Dispose();
            _workCts = new CancellationTokenSource();
            var ct = _workCts.Token;

            var audioFixer = new AudioFixer(StorageProvider);
            try
            {
                Logger.Info($"combining audio channels on {validClips.Count} {(validClips.Count is 1 ? "clip" : "clips")}");
                var fixTask = audioFixer.CombineAudioChannels(validClips, ct, [.. channels]);
                _activeWork = fixTask;
                var fixResult = await fixTask;

                if (fixResult is CompletedWithErrors fixFailures)
                {
                    foreach (var error in fixFailures.Errors)
                    {
                        Logger.Error(error);
                    }
                }

                if (fixResult is not Completed fixCompleted || fixCompleted.Clips.Count is 0)
                {
                    _statusMessageText.Text = "Audio fixing failed, check logs for errors";
                    _statusMessageText.IsVisible = true;
                    return;
                }

                Logger.Info($"frameblending {fixCompleted.Clips.Count} {(fixCompleted.Clips.Count is 1 ? "clip" : "clips")}");
                var blendTask = Smoothie.FrameBlendClips(fixCompleted.Clips, ct);
                _activeWork = blendTask;
                var blendResult = await blendTask;

                if (blendResult is CompletedWithErrors blendFailures)
                {
                    foreach (var err in blendFailures.Errors)
                    {
                        Logger.Error(err);
                    }
                }

                switch (blendResult)
                {
                    case Completed c:
                        _statusMessageText.Text = $"Done! Blended {c.SuccessCount} {(c.SuccessCount is > 1 ? "clips" : "clip")}";
                        Logger.Info(_statusMessageText.Text);
                        break;
                    case CompletedWithErrors ce:
                        _statusMessageText.Text = $"{ce.SuccessCount} blended, {ce.Errors.Count} failed, check logs for errors";
                        break;
                }
                _statusMessageText.IsVisible = true;
            }
            catch (OperationCanceledException)
            {
                Logger.Warn("cancelled");
                _statusMessageText.Text = "Cancelled";
                _statusMessageText.IsVisible = true;
            }
            finally
            {
                e.Handled = true;
            }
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
