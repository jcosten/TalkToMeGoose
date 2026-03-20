namespace TalkToMeGoose.App.Config;

public sealed class ActionMapOptions
{
    public const string SectionName = "Actions";

    public Dictionary<string, string> Map { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
