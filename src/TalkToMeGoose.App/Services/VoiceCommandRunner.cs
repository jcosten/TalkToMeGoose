using Microsoft.Extensions.Logging;

namespace TalkToMeGoose.App.Services;

public sealed class VoiceCommandRunner : IVoiceCommandRunner
{
    private readonly ISpeechRecognizer speechRecognizer;
    private readonly ICommandActionRouter actionRouter;
    private readonly ILogger<VoiceCommandRunner> logger;

    public VoiceCommandRunner(
        ISpeechRecognizer speechRecognizer,
        ICommandActionRouter actionRouter,
        ILogger<VoiceCommandRunner> logger)
    {
        this.speechRecognizer = speechRecognizer;
        this.actionRouter = actionRouter;
        this.logger = logger;
    }

    public async Task CaptureAndExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Listening for one voice command...");

        var text = await speechRecognizer.RecognizeOnceAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(text))
        {
            logger.LogWarning("No voice input recognized.");
            return;
        }

        logger.LogInformation("Recognized command: {RecognizedText}", text);
        await actionRouter.ExecuteAsync(text, cancellationToken);
    }
}
