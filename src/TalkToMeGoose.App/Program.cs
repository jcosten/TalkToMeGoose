using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TalkToMeGoose.App.Actions;
using TalkToMeGoose.App.Config;
using TalkToMeGoose.App.Services;

namespace TalkToMeGoose.App;

internal static class Program
{
    [STAThread]
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        await host.StartAsync();

        AppHost.Instance = host;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

        await host.StopAsync();
        host.Dispose();
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((_, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                config.AddEnvironmentVariables(prefix: "GOOSE_");
            })
            .ConfigureServices((context, services) =>
            {
                services.Configure<HotkeyOptions>(context.Configuration.GetSection(HotkeyOptions.SectionName));
                services.Configure<SpeechOptions>(context.Configuration.GetSection(SpeechOptions.SectionName));
                services.Configure<ActionMapOptions>(context.Configuration.GetSection(ActionMapOptions.SectionName));

                services.AddSingleton<ISpeechRecognizer, AzureSpeechRecognizer>();
                services.AddSingleton<ICommandActionRouter, CommandActionRouter>();
                services.AddSingleton<IVoiceCommandRunner, VoiceCommandRunner>();
                services.AddHostedService<GlobalHotkeyService>();
            });
    }
}
