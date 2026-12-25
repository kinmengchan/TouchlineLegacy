# Touchline Legacy

Offline football RPG for Android and iOS. [GDD v0.3](Touchline_Legacy_GDD.md) defines the design. Read [Architecture](docs/Architecture.md), [Development status](docs/DevelopmentStatus.md), [Decisions](docs/Decisions.md), [Engineering](docs/Engineering.md) and [Backlog](docs/Backlog.md).

Open the repository root in Unity Hub with Unity 6.7 LTS **6000.7.1f1**. Open `Assets/_Project/Scenes/Bootstrap.unity` and press Play. The portrait menu links to three placeholder scenes. There is no playable match, career or character editor yet.

## Commands

See [workstation setup](docs/Tools.md) for Android support, iOS support, Xcode and the licensed Editor. Close the interactive project before running batch commands. Run one command at a time from the repository root. Set `UNITY_EDITOR` to an alternative executable for the same patch if needed.

| Command | Result |
|---|---|
| `python tests/reference.py` | Python 3.10+ reference checks |
| `dotnet run --project tests/Headless --configuration Release` | .NET 8 fixture and 600-tick replay checks |
| `scripts/unity.sh Validate` | Check assemblies, Editor version, packages, input, portrait, scene dependencies and build order |
| `scripts/unity.sh Compile` | Import, compile and check assembly loading without running tests |
| `scripts/unity.sh EditMode` | NUnit settings, deterministic random state and pass tests |
| `scripts/unity.sh PlayMode` | Bootstrap, menu round trip and frame-boundary replay |
| `scripts/unity.sh Capture` | Run the separate graphics test and render the menu to Logs/MainMenu.png |
| `scripts/unity.sh Android` | Build a development APK at Builds/Android/Touchline.apk |
| `scripts/unity.sh iOS` | Export a development Xcode project to Builds/iOS |

Commands return nonzero on failure. See Logs for per-command logs and NUnit XML. Capture requires a graphics-capable session. Keep work outside the generated Builds folder. The [Xcode command](docs/Tools.md) checks an unsigned iOS build. Device signing and physical touch checks are separate.

Python and the .NET SDK are development tools only. No network account or remote service is required by the preview.
