namespace TalkToMeGoose.App.Config;

public sealed class HotkeyOptions
{
    public const string SectionName = "Hotkey";

    public string Gesture { get; set; } = "Ctrl+Shift+Space";
}
