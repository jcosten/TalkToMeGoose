using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using TalkToMeGoose.App.Services;

namespace TalkToMeGoose.App;

public partial class App : Application
{
    private TrayIcon? trayIcon;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            trayIcon = BuildTrayIcon(desktop);
            trayIcon.IsVisible = true;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private TrayIcon BuildTrayIcon(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var menu = new NativeMenu();

        var runNow = new NativeMenuItem("Capture Voice Now");
        runNow.Click += async (_, _) =>
        {
            var runner = AppHost.Instance.Services.GetRequiredService<IVoiceCommandRunner>();
            await runner.CaptureAndExecuteAsync(CancellationToken.None);
        };

        var exit = new NativeMenuItem("Exit");
        exit.Click += (_, _) => desktop.Shutdown();

        menu.Add(runNow);
        menu.Add(new NativeMenuItemSeparator());
        menu.Add(exit);

        return new TrayIcon
        {
            ToolTipText = "TalkToMeGoose",
            Menu = menu,
            IsVisible = true
        };
    }
}
