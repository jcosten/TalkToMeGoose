namespace TalkToMeGoose.App.Config;

public sealed class SpeechOptions
{
    public const string SectionName = "Speech";

    public string SubscriptionKey { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;
}
