using AutoBlend.Clips;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AutoBlend.UI;

internal class StartProcessingButton : Button
{
    protected override Type StyleKeyOverride => typeof(Button);

    public StartProcessingButton()
    {
        Content = "Start Processing";
        HorizontalAlignment = HorizontalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Center;
        Margin = new Thickness(10);
        Grid.SetRow(this, 3);
    }
    public event EventHandler? ProcessClipRequest;



    // private async void ProcessClips()
    // {
    //
    //     var handler = new ClipsHandler();
    //     var validClips = handler.ProcessUploadedClips(files);
    //     Logger.Info($"received {validClips.Count} {(validClips.Count is 1 ? "clip" : "clips")}");
    //     if (handler.UploadErrorMessage != null)
    //     {
    //         Logger.Warn(handler.UploadErrorMessage);
    //         _statusMessageText.Text = handler.UploadErrorMessage;
    //         _statusMessageText.IsVisible = true;
    //     }
    //
    //     var channels = new List<AudioChannel>();
    //     if (_toolbar.CombineMicAudio) channels.Add(AudioChannel.Mic);
    //     if (_toolbar.CombineGameAudio) channels.Add(AudioChannel.Game);
    //     if (_toolbar.CombineDiscordAudio) channels.Add(AudioChannel.Discord);
    //     if (_toolbar.CombineMusicAudio) channels.Add(AudioChannel.Music);
    //     if (_toolbar.CombineDesktopAudio) channels.Add(AudioChannel.Desktop);
    //     if (_toolbar.UseMaster) channels.Add(AudioChannel.Master);
    //
    //     _workCts?.Dispose();
    //     _workCts = new CancellationTokenSource();
    //     var ct = _workCts.Token;
    //
    //     var audioFixer = new AudioFixer(StorageProvider);
    //     try
    //     {
    //         Logger.Info($"combining audio channels on {validClips.Count} {(validClips.Count is 1 ? "clip" : "clips")}");
    //         var fixTask = audioFixer.CombineAudioChannels(validClips, ct, [.. channels]);
    //         _activeWork = fixTask;
    //         var fixResult = await fixTask;
    //
    //         if (fixResult is CompletedWithErrors fixFailures)
    //         {
    //             foreach (var error in fixFailures.Errors)
    //             {
    //                 Logger.Error(error);
    //             }
    //         }
    //
    //         if (fixResult is not Completed fixCompleted || fixCompleted.Clips.Count is 0)
    //         {
    //             _statusMessageText.Text = "Audio fixing failed, check logs for errors";
    //             _statusMessageText.IsVisible = true;
    //             return;
    //         }
    //
    //         Logger.Info($"frameblending {fixCompleted.Clips.Count} {(fixCompleted.Clips.Count is 1 ? "clip" : "clips")}");
    //         var blendTask = Smoothie.FrameBlendClips(fixCompleted.Clips, ct);
    //         _activeWork = blendTask;
    //         var blendResult = await blendTask;
    //
    //         if (blendResult is CompletedWithErrors blendFailures)
    //         {
    //             foreach (var err in blendFailures.Errors)
    //             {
    //                 Logger.Error(err);
    //             }
    //         }
    //
    //         switch (blendResult)
    //         {
    //             case Completed c:
    //                 _statusMessageText.Text = $"Done! Blended {c.SuccessCount} {(c.SuccessCount is > 1 ? "clips" : "clip")}";
    //                 Logger.Info(_statusMessageText.Text);
    //                 break;
    //             case CompletedWithErrors ce:
    //                 _statusMessageText.Text = $"{ce.SuccessCount} blended, {ce.Errors.Count} failed, check logs for errors";
    //                 break;
    //         }
    //         _statusMessageText.IsVisible = true;
    //     }
    //     catch (OperationCanceledException)
    //     {
    //         Logger.Warn("cancelled");
    //         _statusMessageText.Text = "Cancelled";
    //         _statusMessageText.IsVisible = true;
    //     }
    //     finally
    //     {
    //         e.Handled = true;
    //     }
    // }
}
