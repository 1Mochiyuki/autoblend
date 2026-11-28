using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaUIKit;
using AutoBlend.UI;
using HanumanInstitute.LibMpv.Core;

namespace AutoBlend;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        MpvApi.RootPath = Path.Combine(AppContext.BaseDirectory, "mpv");
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UsePlatformDetect();
}



internal class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new UIKitTheme());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new ClipsWindow();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
