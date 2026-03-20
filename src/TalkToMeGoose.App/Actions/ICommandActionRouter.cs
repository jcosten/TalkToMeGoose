namespace TalkToMeGoose.App.Actions;

public interface ICommandActionRouter
{
    Task ExecuteAsync(string recognizedText, CancellationToken cancellationToken);
}
