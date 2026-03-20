using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharpHook;
using SharpHook.Native;
using TalkToMeGoose.App.Config;

namespace TalkToMeGoose.App.Services;

public sealed class GlobalHotkeyService : BackgroundService
{
    private readonly HotkeyDefinition hotkey;
    private readonly IVoiceCommandRunner voiceCommandRunner;
    private readonly ILogger<GlobalHotkeyService> logger;
    private readonly IGlobalHook hook;

    private readonly object lockObj = new();
    private readonly HashSet<KeyCode> downKeys = new();
    private int isCapturing;

    public GlobalHotkeyService(
        IOptions<HotkeyOptions> options,
        IVoiceCommandRunner voiceCommandRunner,
        ILogger<GlobalHotkeyService> logger)
    {
        hotkey = HotkeyDefinition.Parse(options.Value.Gesture);
        this.voiceCommandRunner = voiceCommandRunner;
        this.logger = logger;
        hook = new TaskPoolGlobalHook();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Global hotkey active: {Gesture}", hotkey.Original);

        hook.KeyPressed += OnKeyPressed;
        hook.KeyReleased += OnKeyReleased;

        using var registration = stoppingToken.Register(() => hook.Dispose());

        try
        {
            await hook.RunAsync();
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Global hotkey service stopped.");
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        hook.KeyPressed -= OnKeyPressed;
        hook.KeyReleased -= OnKeyReleased;
        hook.Dispose();
        return base.StopAsync(cancellationToken);
    }

    private void OnKeyPressed(object? sender, KeyboardHookEventArgs e)
    {
        lock (lockObj)
        {
            downKeys.Add(e.Data.KeyCode);
        }

        if (e.Data.KeyCode != hotkey.TriggerKey)
        {
            return;
        }

        if (!AreRequiredModifiersPressed())
        {
            return;
        }

        if (Interlocked.Exchange(ref isCapturing, 1) == 1)
        {
            return;
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await voiceCommandRunner.CaptureAndExecuteAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while handling voice command.");
            }
            finally
            {
                Interlocked.Exchange(ref isCapturing, 0);
            }
        });
    }

    private void OnKeyReleased(object? sender, KeyboardHookEventArgs e)
    {
        lock (lockObj)
        {
            downKeys.Remove(e.Data.KeyCode);
        }
    }

    private bool AreRequiredModifiersPressed()
    {
        if (hotkey.RequireCtrl && !IsCtrlPressed())
        {
            return false;
        }

        if (hotkey.RequireShift && !IsShiftPressed())
        {
            return false;
        }

        if (hotkey.RequireAlt && !IsAltPressed())
        {
            return false;
        }

        return true;
    }

    private bool IsCtrlPressed() =>
        downKeys.Contains(KeyCode.VcLeftControl) || downKeys.Contains(KeyCode.VcRightControl);

    private bool IsShiftPressed() =>
        downKeys.Contains(KeyCode.VcLeftShift) || downKeys.Contains(KeyCode.VcRightShift);

    private bool IsAltPressed() =>
        downKeys.Contains(KeyCode.VcLeftAlt) || downKeys.Contains(KeyCode.VcRightAlt);
}
