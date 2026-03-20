namespace TalkToMeGoose.App.Services;

public interface ISpeechRecognizer
{
    Task<string?> RecognizeOnceAsync(CancellationToken cancellationToken);
}
