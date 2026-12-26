# Touchline Legacy

Offline football RPG for Android and iOS. [GDD v1.0](docs/Touchline-v1/Touchline_Legacy_GDD_v1.0.md) defines the design. Read [Architecture](docs/Architecture.md), [Development status](docs/DevelopmentStatus.md), [Decisions](docs/Decisions.md), [Engineering](docs/Touchline-v1/Engineering.md) and [Backlog](docs/Touchline-v1/Backlog.md).

See the [Glasswater playtest guide](docs/Playtest.md) for controls and scope. In the receiving drill, tap **Behind** for a rear view of No. 7. Guided timing slows the approach and waits at **2 / Choose** until you release Pass, Shoot or Touch. Choose **Watch shot** after a strike to replay it.

Open the repository root in Unity Hub with Unity 6.7 LTS **6000.7.1f1**. Open `Assets/_Project/Scenes/Bootstrap.unity` and press Play. Explore Demo opens the Glasswater break. Drag the left pad to steer No. 7, release to slow, hold Sprint for pace or tap Call to request a pass. Select Close, Follow or Delay to restart, Switch to mirror and II to pause or return to the menu. Try running straight up the wing in Close to meet the pass, then repeat in Follow to watch No. 8 attack the centre. In Delay, compare an ordinary run with a sprint. Use Touch to cushion or drag for a weighted exit, or choose Pass or Shoot first time. In Guided, keeping control after Touch opens **3 / On Ball** with Dribble, Shield, Pass and Shoot. The drill ends after that move, a first-time pass or shot, or a turnover. Retry restores the same start. Hold either Scan button to look along a shoulder. Lift your thumb on entering first person to let No. 7 meet the pass. A fresh drag takes back control. Receive assist defaults on for practice and can be switched off in Pause. Pause to change timing, toggle scans or show a fading last sighting. The separate scene gallery 3D and character scenes remain placeholders. There is no playable match, career or character editor yet.

After Hours opens the [offline city preview](docs/Glasswater.md). It has an independent adult story profile, not a career save. Settings controls menu music, effects and motion.

Use the [v1.0 workflow](docs/Touchline-v1/START_HERE.md) and the [live backlog](docs/Touchline-v1/Backlog.md). The original TL001 drill remains a regression. Development builds run it offline at startup and log six seed-71 results. See [TL002-A evidence](docs/TL002-A.md).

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
| `scripts/unity.sh CityCapture` | Check city portraits, title pixels and audio imports in a graphics session |
| `scripts/unity.sh EyeCapture` | Check both receiving transitions and save Logs/Eye-*.png and Logs/Return-*.png |
| `scripts/unity.sh PitchCapture` | Render all six starts at 320 × 568 and 780 × 1688 with 30 and 60 fps targets to Logs/Pitch-*.png |
| `scripts/unity.sh Capture` | Run the separate graphics test and render the menu to Logs/MainMenu.png |
| `scripts/unity.sh Android` | Build a development APK at Builds/Android/Touchline.apk |
| `scripts/unity.sh iOS` | Export a development Xcode project to Builds/iOS |

Commands return nonzero on failure. See Logs for per-command logs and NUnit XML. Capture requires a graphics-capable session. Keep work outside the generated Builds folder. The [Xcode command](docs/Tools.md) checks an unsigned iOS build. Device signing and physical touch checks are separate.

Python and the .NET SDK are development tools only. No network account or remote service is required by the preview.
