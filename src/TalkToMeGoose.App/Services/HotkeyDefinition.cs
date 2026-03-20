using SharpHook.Native;

namespace TalkToMeGoose.App.Services;

public sealed class HotkeyDefinition
{
    private static readonly Dictionary<string, KeyCode> Keys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Space"] = KeyCode.VcSpace,
        ["Enter"] = KeyCode.VcEnter,
        ["A"] = KeyCode.VcA,
        ["B"] = KeyCode.VcB,
        ["C"] = KeyCode.VcC,
        ["D"] = KeyCode.VcD,
        ["E"] = KeyCode.VcE,
        ["F"] = KeyCode.VcF,
        ["G"] = KeyCode.VcG,
        ["H"] = KeyCode.VcH,
        ["I"] = KeyCode.VcI,
        ["J"] = KeyCode.VcJ,
        ["K"] = KeyCode.VcK,
        ["L"] = KeyCode.VcL,
        ["M"] = KeyCode.VcM,
        ["N"] = KeyCode.VcN,
        ["O"] = KeyCode.VcO,
        ["P"] = KeyCode.VcP,
        ["Q"] = KeyCode.VcQ,
        ["R"] = KeyCode.VcR,
        ["S"] = KeyCode.VcS,
        ["T"] = KeyCode.VcT,
        ["U"] = KeyCode.VcU,
        ["V"] = KeyCode.VcV,
        ["W"] = KeyCode.VcW,
        ["X"] = KeyCode.VcX,
        ["Y"] = KeyCode.VcY,
        ["Z"] = KeyCode.VcZ,
        ["F1"] = KeyCode.VcF1,
        ["F2"] = KeyCode.VcF2,
        ["F3"] = KeyCode.VcF3,
        ["F4"] = KeyCode.VcF4,
        ["F5"] = KeyCode.VcF5,
        ["F6"] = KeyCode.VcF6,
        ["F7"] = KeyCode.VcF7,
        ["F8"] = KeyCode.VcF8,
        ["F9"] = KeyCode.VcF9,
        ["F10"] = KeyCode.VcF10,
        ["F11"] = KeyCode.VcF11,
        ["F12"] = KeyCode.VcF12
    };

    public string Original { get; }

    public KeyCode TriggerKey { get; }

    public bool RequireCtrl { get; }

    public bool RequireShift { get; }

    public bool RequireAlt { get; }

    private HotkeyDefinition(string original, KeyCode triggerKey, bool requireCtrl, bool requireShift, bool requireAlt)
    {
        Original = original;
        TriggerKey = triggerKey;
        RequireCtrl = requireCtrl;
        RequireShift = requireShift;
        RequireAlt = requireAlt;
    }

    public static HotkeyDefinition Parse(string gesture)
    {
        if (string.IsNullOrWhiteSpace(gesture))
        {
            throw new ArgumentException("Hotkey gesture cannot be empty.", nameof(gesture));
        }

        var tokens = gesture.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 2)
        {
            throw new ArgumentException("Hotkey gesture must include at least one modifier and one key.", nameof(gesture));
        }

        var requireCtrl = tokens.Any(token => token.Equals("Ctrl", StringComparison.OrdinalIgnoreCase));
        var requireShift = tokens.Any(token => token.Equals("Shift", StringComparison.OrdinalIgnoreCase));
        var requireAlt = tokens.Any(token => token.Equals("Alt", StringComparison.OrdinalIgnoreCase));

        var keyToken = tokens[^1];
        if (!Keys.TryGetValue(keyToken, out var triggerKey))
        {
            throw new ArgumentException($"Unsupported trigger key '{keyToken}'.", nameof(gesture));
        }

        return new HotkeyDefinition(gesture, triggerKey, requireCtrl, requireShift, requireAlt);
    }
}
