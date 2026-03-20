# TalkToMeGoose

TalkToMeGoose is a cross-platform C# system tray app that listens for a global hotkey, captures one voice utterance, and maps recognized text to actions.

## What It Does

- Runs in the system tray (no main window required).
- Registers a global hotkey (default: Ctrl+Shift+Space).
- Captures a single voice command from the microphone.
- Routes recognized phrases to configured actions.
- Supports launching URLs and shell commands out of the box.

## Tech Stack

- .NET 8
- Avalonia UI (tray integration, cross-platform desktop app)
- SharpHook (global hotkey listener)
- Azure Cognitive Services Speech SDK (speech-to-text)

## Project Structure

- `TalkToMeGoose.sln`
- `src/TalkToMeGoose.App/TalkToMeGoose.App.csproj`
- `src/TalkToMeGoose.App/App.axaml.cs` tray icon and tray menu
- `src/TalkToMeGoose.App/Services/GlobalHotkeyService.cs` global hotkey detection
- `src/TalkToMeGoose.App/Services/AzureSpeechRecognizer.cs` speech capture and transcription
- `src/TalkToMeGoose.App/Actions/CommandActionRouter.cs` phrase-to-action routing
- `src/TalkToMeGoose.App/appsettings.json` hotkey, speech, and action mapping config

## Configuration

Edit `src/TalkToMeGoose.App/appsettings.json`:

```json
{
	"Hotkey": {
		"Gesture": "Ctrl+Shift+Space"
	},
	"Speech": {
		"SubscriptionKey": "",
		"Region": ""
	},
	"Actions": {
		"Map": {
			"open github": "open-url:https://github.com",
			"open repository": "open-url:https://github.com/jcosten/TalkToMeGoose",
			"run tests": "shell:dotnet test"
		}
	}
}
```

You can also supply speech credentials via environment variables:

- `GOOSE_Speech__SubscriptionKey`
- `GOOSE_Speech__Region`

## Run

From the repository root:

```bash
dotnet restore
dotnet run --project src/TalkToMeGoose.App
```

## How To Use

1. Start the app.
2. Press the hotkey (default Ctrl+Shift+Space).
3. Speak one command.
4. If the recognized phrase matches an entry in `Actions:Map`, the mapped action is executed.

You can also click the tray icon and choose `Capture Voice Now`.

## Action Formats

- `open-url:https://...`
- `shell:your-command-here`

## Notes

- The global hotkey parser currently supports Ctrl/Shift/Alt modifiers and trigger keys Space, Enter, A-Z, and F1-F12.
- Ensure microphone permissions are allowed on your OS.
- Shell commands execute with:
	- Windows: `cmd.exe /C`
	- Linux/macOS: `/bin/bash -lc`

## Next Improvements

- Push-to-talk start/stop behavior (hold key to record).
- Better fuzzy matching for recognized text.
- Native desktop notifications for command success/failure.
- Plugin-style action handlers (HTTP, clipboard, app automation).
