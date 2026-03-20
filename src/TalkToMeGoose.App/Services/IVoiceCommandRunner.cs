namespace TalkToMeGoose.App.Services;

public interface IVoiceCommandRunner
{
    Task CaptureAndExecuteAsync(CancellationToken cancellationToken);
}
