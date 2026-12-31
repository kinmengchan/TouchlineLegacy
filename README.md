# Matchday Legend

Finish a competitive game to earn XP, then use **Player → Stats** to preview and spend a point. See the [playtest guide](docs/Playtest.md#earn-and-allocate-a-point).

In Academy Career, look for [Turning points](docs/CareerEvents.md) on **Today**. Your responses can change relationships, club standing and your next contract.

Offline football RPG for Android and iOS. [GDD v1.0](docs/Touchline-v1/Touchline_Legacy_GDD_v1.0.md) defines the design. Read [Architecture](docs/Architecture.md), [Development status](docs/DevelopmentStatus.md), [Decisions](docs/Decisions.md), [Engineering](docs/Touchline-v1/Engineering.md) and [Backlog](docs/Touchline-v1/Backlog.md).

See the [screen tour and navigation guide](docs/GameExperience.md) for the career, exhibition and practice routes.

To test only the match mechanics, choose **Training Ground → Match review / 18 scenarios**. Choose a situation or **Play all 18**. Retry, flag and advance without a career. [Review guide](docs/Playtest.md#review-the-match).

Open **Start Career** to choose a nation and one of three clubs from its lowest division. After signing, use **Club → World football** to browse [64 countries, 102 fictional divisions and international call-ups](docs/WorldFootball.md). Each club plays every opponent home and away. Malaysia has 12 clubs and 22 league games. England starts with 24 clubs and 46 games. See [season sizes](docs/WorldFootball.md#full-league-seasons).

Open **Continue Career** for the [weekly career preview](docs/Playtest.md#academy-career). Train, visit Glasswater, meet people, play key moments or simulate Saturday. Use the yellow [Continue button](docs/Playtest.md#today) to preview one period and confirm to advance. Use **Schedule → Advance to next fixture** to skip optional activities. Academy progress saves locally and separately from exhibition results and the standalone After Hours profile.

[Career honours](docs/Playtest.md#season-and-individual-honours) collects annual Golden Meridian ballots, Rising Star awards, club titles and international honours. These progress during normal academy play.

Open **Training Ground → Play 11 v 11 → Player Studio** to rotate the five featured players, switch between portrait and full kit, and preview their run cycle.

Open **Celebrations** for eight looping goal routines. Choose **Use for No. 7** for a favourite or **Rotate all eight**. Tap **Skip** on the pitch to end the sequence. With reduced motion enabled the preview holds a single pose.

Choose **Player record** to browse all 32 players with **Prev** and **Next**. The local exhibition tracks completed league fixtures and advances one season every 14 fixtures. Practice is excluded. New exhibition matches use No. 7’s finishing, balance and composure to resolve shooting error.

Select No. 7 and tap **Edit look** to change nine features. Preview, undo, reset or cancel changes before saving offline. Other players have fixed identities. Tap **Face** repeatedly to preview focus, smile, surprise, frustration and a wink before returning to neutral. The [animated Blender source](ArtSource/Glasswater07-Modular.blend) uses the approved second portrait in the studio and in matches. Unity loads the exported FBX. Blender is only needed to edit or regenerate the player. From the repository root run `/Applications/Blender.app/Contents/MacOS/Blender --background --factory-startup --python-exit-code 1 --python scripts/blender_winger.py` to stage a fresh source, FBX and portrait in `Builds/Art/Modular`. Repeat with ` -- --squad-head` appended to export the [lighter squad head](ArtSource/SquadHead.blend). Review before importing. The generator does not modify the tracked source. Keep the existing FBX metadata when revising the asset.

In [dual-thumb match controls](docs/Playtest.md#dual-thumb-controls), tap Shoot, aim with the left stick, select a technique and hold the right pad to charge. Release to strike. Selecting Shoot locks the action. Holding past full power forces a miss. The decision clock gives you more time in space. Passes, headers and crosses share the same charge gesture.

Choose **Play 11 v 11 → Review All** to try 18 situations with Retry, Flag and OK. Try **Beat the press**, **Pick a runner** and **Advantage** to review touch weight, passing and referee decisions. **Key moments** runs the 90-minute fixture with fewer decisions. **Full 90 min** returns control on each involvement. Practice and match saves are local. See the [match review guide](docs/Playtest.md#review-the-match).

See the [Glasswater playtest guide](docs/Playtest.md) for controls and scope. In the receiving drill, tap **Behind** for a rear view of No. 7. Guided timing slows the approach and waits at **2 / Choose** until you release Pass, Shoot or Touch. In Guided, [aim on the goal grid, choose a shot technique and set power](docs/Playtest.md#shooting). Tap Shoot to strike and Watch shot to replay.

Open the repository root in Unity Hub with Unity 6.7 LTS **6000.7.1f1**. Open `Assets/_Project/Scenes/Bootstrap.unity` and press Play. Explore Demo opens the Glasswater break. Drag the left pad to steer No. 7, release to slow, hold Sprint for pace or tap Call to request a pass. Select Close, Follow or Delay to restart, Switch to mirror and II to pause or return to the menu. Try running straight up the wing in Close to meet the pass, then repeat in Follow to watch No. 8 attack the centre. In Delay, compare an ordinary run with a sprint. Use Touch to cushion or drag for a weighted exit, or choose Pass or Shoot first time. In Guided, keeping control after Touch opens **3 / On Ball** with Dribble, Shield, Pass and Shoot. The drill ends after that move, a first-time pass or shot, or a turnover. Retry restores the same start. Hold either Scan button to look along a shoulder. Lift your thumb on entering first person to let No. 7 meet the pass. A fresh drag takes back control. Receive assist defaults on for practice and can be switched off in Pause. Pause to change timing, toggle scans or show a fading last sighting. The InteractiveMoment3D scene hosts the match centre. The career and character editor remain unfinished.

**Training Ground → After Hours** opens the [offline city preview](docs/Glasswater.md) with a separate adult profile. Academy evenings use your own match results, training and history. The Story tab remembers people you have met. Settings controls menu music, effects and motion.

Use the [v1.0 workflow](docs/Touchline-v1/START_HERE.md) and the [live backlog](docs/Touchline-v1/Backlog.md). The original TL001 drill remains a regression. Development builds run it offline at startup and log six seed-71 results. See [TL002-A evidence](docs/TL002-A.md).

## Commands

See [workstation setup](docs/Tools.md) for Android support, iOS support, Xcode and the licensed Editor. Close the interactive project before running batch commands. Run one command at a time from the repository root. Set `UNITY_EDITOR` to an alternative executable for the same patch if needed.

| Command | Result |
|---|---|
| `python scripts/career_data.py` | Check the packaged career catalogue against the original story and club data |
| `python tests/reference.py` | Python 3.10+ reference checks |
| `dotnet run --project tests/Headless --configuration Release -- --contact-sweep` | [Close shots across six release phases and three keeper ratings](docs/MatchLab.md#me-04-finishing) |
| `dotnet run --project tests/Headless --configuration Release -- --chase-sweep` | Compare acceleration, pace and queued versus live carries in both halves |
| `dotnet run --project tests/Headless --configuration Release` | .NET 8 fixture and 600-tick replay checks |
| `scripts/unity.sh Validate` | Check assemblies, Editor version, packages, input, portrait, scene dependencies and build order |
| `scripts/unity.sh Compile` | Import, compile and check assembly loading without running tests |
| `scripts/unity.sh MatchLab` | [Matched league fixtures and player shooting tests](docs/MatchLab.md) with local CSV exports |
| `scripts/unity.sh EditMode` | NUnit settings, deterministic random state and pass tests |
| `scripts/unity.sh PlayMode` | Bootstrap, menu round trip and frame-boundary replay |
| `scripts/unity.sh CityCapture` | Check city portraits, title pixels and audio imports in a graphics session |
| `TOUCHLINE_KICK_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && bash scripts/review_kicks.sh` | [Review kick motion](docs/Playtest.md#kick-motion) from two angles and at game speed. Move existing exports before running again. |
| `TOUCHLINE_RUNUP_MOVIE=1 scripts/unity.sh MatchCapture` | Record open play, penalty, free kick and shootout approaches to Logs/RunUp at 30 fps. [Export and timing](docs/Playtest.md#run-ups). |
| `scripts/unity.sh MatchCapture` | Walk through the match centre, 18 review situations, restart, flags, pitch and resume. Capture seed 872101 to Logs. |
| `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep` | Compare 2,400 full-power shots against a keeper at six distances |
| `python scripts/review.py --star` | After MatchCapture, build Builds/Review/MatchdayLegend-Star-Review.html with career and match controls, 102 stills and shared notes export. |
| `python scripts/review.py` | After MatchCapture, build the self-contained Builds/Review/MatchdayLegend-Shot-Review.html with 96 frames and one notes export. |
| `scripts/unity.sh EyeCapture` | Check both receiving transitions and save Logs/Eye-*.png and Logs/Return-*.png |
| `scripts/unity.sh PitchCapture` | Render all six starts at 320 × 568 and 780 × 1688 with 30 and 60 fps targets to Logs/Pitch-*.png |
| `scripts/unity.sh Capture` | Run the separate graphics test and render the menu to Logs/MainMenu.png |
| `scripts/unity.sh Android` | Build a development APK at Builds/Android/MatchdayLegend.apk |
| `scripts/unity.sh iOS` | Export a development Xcode project to Builds/iOS |

Commands return nonzero on failure. See Logs for per-command logs and NUnit XML. PlayMode, capture and mobile builds use a graphics-capable session. The [launcher artwork](Assets/_Project/Art/Textures/LegacyIcon.png) has separate player and stadium layers for Android. Keep work outside the generated Builds folder. The [Xcode command](docs/Tools.md) checks an unsigned iOS build. Device signing and physical touch checks are separate.

Python and the .NET SDK are development tools only. No network account or remote service is required by the preview.
