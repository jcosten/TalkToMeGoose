using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TalkToMeGoose.App.Config;

namespace TalkToMeGoose.App.Services;

public sealed class AzureSpeechRecognizer : ISpeechRecognizer
{
    private readonly SpeechOptions options;
    private readonly ILogger<AzureSpeechRecognizer> logger;

    public AzureSpeechRecognizer(IOptions<SpeechOptions> options, ILogger<AzureSpeechRecognizer> logger)
    {
        this.options = options.Value;
        this.logger = logger;
    }

    public async Task<string?> RecognizeOnceAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.SubscriptionKey) || string.IsNullOrWhiteSpace(options.Region))
        {
            logger.LogError("Speech credentials are missing. Configure Speech:SubscriptionKey and Speech:Region.");
            return null;
        }

        var speechConfig = SpeechConfig.FromSubscription(options.SubscriptionKey, options.Region);
        using var audioConfig = AudioConfig.FromDefaultMicrophoneInput();
        using var recognizer = new SpeechRecognizer(speechConfig, audioConfig);

        var result = await recognizer.RecognizeOnceAsync().WaitAsync(cancellationToken);

        return result.Reason switch
        {
            ResultReason.RecognizedSpeech => result.Text,
            ResultReason.NoMatch => null,
            ResultReason.Canceled => null,
            _ => null
        };
    }
}
