# Guided follow-up · 26 December 2026

[Controls](Playtest.md#on-ball) · [Unity capture](captures/OnBall.png)

Branch feature/guided-follow-up. Close, seed 872101. In Guided a successful controlled touch opens a third phase from the current positions. One fresh input can trigger a directed dribble, tap shield, pass or shot. The drill ends after that move. A first-time pass or shot bypasses the third phase. Standard and Untimed retain the first-contact drill.

Changed under Assets/_Project
- Simulation/MatchEngine/{FirstContact,BreakPlay}.cs and Gameplay/Movement/WingerRun.cs
- Presentation/UI/{OverheadPitch,ReceiveControls,EyeView}.cs and Foundation.uss
- Tests/EditMode/FirstContactTests.cs and Tests/PlayMode/EyeTests.cs

Also updated README.md, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and captures.

Ran `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed 192 headless paths, 62 EditMode tests, four ordinary PlayMode tests and two explicit graphics checks. Two other explicit checks were outside this run. EyeCapture verifies all four follow-up selections and a first-time return. EditMode covers both wings, a stationary wait, stale releases, duplicate actions and exposed versus unpressured shielding.

Physical phones and iOS unverified. The next step is continuous dribbling and hold-to-shield under pressure. The current tap shield and directed carry each last up to 36 ticks, using the existing approach duration as provisional tuning.

Built Builds/Android/Touchline-Legacy-On-Ball-arm64.apk, SHA-256 081a7f52724e6070b19a6b41a92a57aeb7e26dcf1df79553fb81c42cb76cff72. Offline Android 15 emulator, Close right wing, Behind. At Choose used `adb -s emulator-5580 shell input tap 905 2210`. [On Ball](captures/OnBallAndroid.png) appeared after the touch. After eight seconds `adb -s emulator-5580 shell input swipe 800 2030 920 1640 450` produced a [saved shot](captures/SetupShotAndroid.png) with 20.3 m travel. No Unity or AndroidRuntime errors in logcat.

# Guided reception · 26 December 2026

[Playtest](Playtest.md#first-touch) · [First person](captures/GuidedFirstPerson.png) · [Behind](captures/GuidedChoice.png)

Branch feature/guided-reception. Guided timing is a playtest override for the Glasswater exercise. Half-speed Receive, then an untimed Choose phase before the first collision. Actions become available during Choose. A valid release resumes the simulation. No extra possession or second touch is granted. Pause cycles timing through Guided, Standard and Untimed. Standard keeps the original four-second maximum. The next task is a playable second decision after a successful controlled touch. Physical phone usability and iOS are unverified.

Changed under Assets/_Project
- Simulation/MatchEngine/{DecisionClock,BreakPlay}.cs
- Presentation/UI/{OverheadPitch,ReceiveControls,EyeView}.cs and Foundation.uss
- Tests/EditMode/ClockTests.cs and Tests/PlayMode/EyeTests.cs

Also updated README.md, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/Guided*.png.

Seed 872101, Close. EyeCapture exercises Standard on both wings and delays input in Guided for 480 frame steps on the mirrored wing before testing Shoot, Touch and Pass. All resolved. The clock test checks that a 600-second wait consumes zero simulation steps. The old timing and replay checks passed.

Ran `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh EyeCapture && scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh PitchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed 192 headless paths, 58 EditMode tests, four ordinary PlayMode tests and two explicit graphics checks. Two other explicit checks were outside this run.

Built Builds/Android/Touchline-Legacy-Guided-arm64.apk, SHA-256 fe5ccf7acb4cebda28ac982012a8f1eed20afa461f9a5bfe922337d55a48ade4. Offline Android 15 emulator, Close right wing, Behind. [Choose](captures/GuidedAndroid.png) held still for seven seconds between screenshots. `cmp Logs/ChoiceAndroid.png Logs/WaitingAndroid.png` passed. `adb -s emulator-5580 shell input swipe 540 2220 660 1810 500` produced a [first-time goal](captures/GuidedGoal.png). The rear camera can obscure the ball behind No. 7 at this angle. No Unity or AndroidRuntime error messages in logcat.

# Shot feedback and camera preview · 26 December 2026

[Playtest](Playtest.md#first-touch) · [Aim](captures/GlasswaterAimShot.png) · [Half-speed replay](captures/GlasswaterShotReplay.png)

Branch feature/shot-feedback-camera. The former 125-unit drag cancellation threshold silently discarded long shooting swipes. A release over Cancel shot now cancels deliberately. The current attempt records release tick, horizontal aim, contact, foot and outcome. Interrupted or late requests do not count as strikes. Replay uses the same positions without advancing the live simulation. This does not export a clip or add shooting to saved careers. First person remains the default. The optional camera and No. 7 use prototype geometry.

Changed Assets/_Project/Simulation/MatchEngine/FirstContact.cs, Presentation/UI/{EyeView.cs,ReceiveControls.cs,OverheadPitch.cs,Foundation.uss} under Assets/_Project, Tests/{EditMode/FirstContactTests.cs,PlayMode/EyeTests.cs} there, README.md, docs/{Playtest,DevelopmentStatus,Decisions,Touchline-v1/Backlog}.md and captures.

Seed 872101, Close, mirrored wing in EyeCapture. Start forward, advance 27 frames, select Behind and drag Shoot 40 units right and 170 up. Assert queued, right aim, replay camera change, unchanged result text and retry cleanup. Seed 872103 covers a request interrupted by interception.

Ran `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed reference and 192 headless combinations, 57 EditMode, four ordinary PlayMode and two explicit graphics checks. Two other explicit checks were outside this run. Physical phones and iOS unverified. Ground shots only. Next address low and high targeting under TL003-D6.

Build `Builds/Android/Touchline-Legacy-Shot-Replay-arm64.apk`, SHA-256 4c73ced646b7097dfc6554efb7de5594cc86d42abcc79363a23ce1602a4a978a. Offline Android 15 emulator at 1080 × 2400, Close right wing, Behind. Ran `adb -s emulator-5580 shell input swipe 640 2290 755 1820 300` during reception. [Result](captures/ShotAndroid.png) showed right aim, left foot, 20.7 m, saved. Ran `adb -s emulator-5580 shell input tap 540 1815` for [replay](captures/ReplayAndroid.png). After automatic return, `cmp Logs/ShotAndroid.png Logs/AfterShotAndroid.png` passed. No Unity or AndroidRuntime errors in logcat.

# First touch preview · 26 December 2026

[Playtest guide](Playtest.md#first-touch) · [Android controls](captures/FirstAndroid.png) · [Drag](captures/FirstContact-Drag-0.png) · [Cushion](captures/TouchAndroid.png) · [Push](captures/FirstPushAndroid.png) · [First-time goal](captures/FirstShotAndroid.png) · [Return](captures/ReturnMadeAndroid.png)

Local branch feature/tl003-d-receiving, uncommitted changes based on b665d0a. Builds/Android/Touchline-Legacy-First-Touch-arm64.apk, SHA-256 f880620d5dde2e33fedac0c1072f1163a235494901c9740878b765402822844b. This supersedes earlier APKs for the receiving drill.

Reviewed GDD §§03, 10, 14, 16 and 22 and the First Touch, Shoulder Check and Shot Controls mockups. Integrated an owner-requested preview across TL003-D, D1, D2, D3, E and D4. The prior APK only let the winger approach the ball and resume the clock. The new version has an independent movement pointer, look surface, foot options, Touch with weight and a gold direction cue, first-time return and horizontal shot aiming. The release gesture uses the original camera basis. First-time strikes can replace a queued touch. Receive assist still helps with the approach. Tap presets are in Pause.

Changes under Assets/_Project include Simulation/MatchEngine/{BreakPlay,FirstContact}, Gameplay/Movement/WingerRun, Presentation/UI/{OverheadPitch,EyeView,ReceiveControls,Foundation.uss}, Tests/EditMode/FirstContactTests, Tests/PlayMode/EyeTests and new metadata. Also data/steering.v1.json, tests/Headless/Program.cs, README, decisions, playtest guide, live backlog, captures and this record.

Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile, scripts/unity.sh EditMode, scripts/unity.sh PlayMode, scripts/unity.sh EyeCapture, scripts/unity.sh PitchCapture, scripts/unity.sh Validate and scripts/unity.sh Android. Passed 56 EditMode, 4 regular PlayMode and both requested graphics suites. The other two explicit suites were excluded. The initial capture had corrupted text. Added a label pixel assertion, then fixed a failing offscreen marker check and repeated. Seed 71 preserved. Seed 872101 tested on both flanks including early lost passes, late returns, shots and touch weights. 872103 tests cancellation on interception.

Installed with adb -s emulator-5580 install Builds/Android/Touchline-Legacy-First-Touch-arm64.apk, Android 15 offline 1080 × 2400, Close right. Lift on 3D, tap Touch for 0.3 m, drag up for 2 m, drag Shoot right for a 2–1 goal. Tapping Pass early was intercepted. A later pass went loose and a further delayed pass returned to No. 8. No error-level Unity or AndroidRuntime log entries observed.

Outstanding verification covers simultaneous physical touches and tap preset parity. The prototype uses simplified foot setup and ground flight. Full reach, contact surfaces, pass targeting, shot height, advanced goalkeeper behaviour, specialist shots, continued possession and defensive recovery remain open. The gallery scene remains separate. Next check the aiming presets, landing projection and calibration with real thumb input. No iOS or physical phone checks this revision.

# Glasswater Android preview · 25 December 2026

[Playtest guide](Playtest.md) · [First person](captures/Glasswater-Receive.png) · [First contact](captures/Glasswater-End.png) · [Settings in practice](captures/Glasswater-Choice.png) · [After Hours](captures/Glasswater-After.png)

Latest local APK at Builds/Android/Touchline-Legacy-Glasswater-Playtest-arm64.apk. The TL003-C delivery record below covers testing. The preview stops at the first outcome. TL003-D is next and the full TL003-G gate is open.

# After Hours · Additional city and audio preview

[Cast, locations, assets and scope](Glasswater.md) · [Android restored decision](captures/AfterHours-Restored.png). Builds/Android/Touchline-Legacy-After-Hours-arm64.apk was tested offline on Android 15. Verified the branch after cold restart and an active audio stream. No subjective hardware audio test. The APK predates texture size and audio compression optimisations. CityCapture initially showed scrambled text. Creating the final render target before loading the menu passed the same title pixel check twice. 31 EditMode and four regular PlayMode tests passed. This is separate from the career and the original 48 events.

# TL002-D · Touch steering

[Android cut inside](captures/TL002-D.png) · feature/tl002-d-touch-steering · Builds/Android/Touchline-Legacy-TL002-D-arm64.apk

The input pad, Sprint and Call track separate pointers. Each accepted input records a tick, sequence, phase and pointer in the current attempt. Retry restores the same seed. Only No. 7 moves in this build. Calls do not compel a pass. Tuning in data/steering.v1.json is provisional.

From seed 872101 at 120 ticks, wide ended at (16712,38420), inside at (10690,35729) and short at (17487,25090) mm. Paired replays agreed. The Android 15 emulator verified offline launch, dragging, release and Pause. Multitouch was tested with simulated independent pointers. Physical simultaneous touches and iOS remain unverified.

Passed `python tests/reference.py`, `python tests/verify_specs.py`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh Compile`, `scripts/unity.sh Validate`, `scripts/unity.sh EditMode` (29), `scripts/unity.sh PlayMode` (4 regular), `scripts/unity.sh PitchCapture` (24 layouts), `scripts/unity.sh Android` and `git diff --check`.

Paths include GlasswaterBuild, Gameplay/Movement/WingerRun, Presentation/UI/{FoundationScreen,Foundation.uss,OverheadPitch,RunControls}, EditMode assembly and WingerRunTests, PlayMode SteeringLifecycleTests, their metadata, tests/Domain and tests/Headless, the tuning file, README, Architecture, Decisions, status, capture and live backlog.

# TL002-C · Readable overhead pitch

DONE on `feature/tl002-c-overhead-pitch`. [Corrected Android pitch](captures/TL002-C-pitch-Android.png) · [Small portrait](captures/TL002-C-pitch-small.png). Next is TL002-D for touch steering and sprint.

[Smaller markers on Android](captures/TL002-C-markers-Android.png) · [780 × 1688](captures/TL002-C-markers.png) · [320 × 568](captures/TL002-C-markers-small.png)

The latest Builds/Android/Touchline-Legacy-TL002-C-markers-arm64.apk passed offline Android 15 emulator launch and inspection of Close (872101). OverheadPitch.cs and Foundation.uss use 10–11 panel unit radii, with a separate selection ring. PitchTests.cs checks shirt footprint, separation, ring colour and positions. Compile, Validate, EditMode (22), PlayMode (3 regular), PitchCapture (24 views) and Android passed. Physical devices and iOS remain unverified.

The previous Builds/Android/Touchline-Legacy-TL002-C-pitch-arm64.apk passed offline Android emulator launch and inspection of Close (872101). OverheadPitch.cs and Foundation.uss now show both touchlines, a full centre circle and symmetric markings. Short screens crop the far end. PitchTests.cs verifies line pixels and actor positions. All 12 pitch and scoreboard pairs matched after repeating the checks below. The unrelated menu capture was not repeated for this correction.

The previous Builds/Android/Touchline-Legacy-TL002-C-circle-arm64.apk passed offline Android 15 emulator launch and visual inspection of Close on the right (872101). Repeated Compile, Validate, EditMode, PlayMode, PitchCapture and Android. The earlier APK and screenshots retain the diamond for comparison.

Explore Demo opens a frozen 87:12 break. Select Close (872101), Follow (872102) or Delay (872103) and switch flanks. No. 7 has a yellow ring and YOU label. No. 8's number sits below the ball. No. 4 now uses a coral circle with a contrasting double outline. The keeper remains square. The goal is at positive Y. These are original vector proxies. No character assets were imported.

Changed Assets/Editor/GlasswaterBuild.cs, Assets/_Project/Presentation/UI/{FoundationScreen.cs,Foundation.uss,OverheadPitch.cs}, Assets/_Project/Tests/PlayMode/PitchTests.cs, Unity metadata, scripts/unity.sh, README, Architecture, Decisions, DevelopmentStatus, captures and the live v1 backlog.

- Passed `python tests/reference.py`, `python tests/verify_specs.py`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false` and `git diff --check`.
- Passed `scripts/unity.sh Compile`, `scripts/unity.sh Validate`, `scripts/unity.sh EditMode` (22), `scripts/unity.sh PlayMode` (three regular tests), `scripts/unity.sh Capture` and `scripts/unity.sh PitchCapture` (both explicit tests run separately).
- The first carrier pixel check failed on the small target. Widening the ring fixed it without changing the assertion. One early capture lacked text. Final scoreboard and pitch pixels matched in all 12 paired comparisons across 320 × 568 and 780 × 1688. Only the Switch wing pressed state differed in one pair. The 30 and 60 fps settings test snapshot consistency, not measured device throughput.
- `scripts/unity.sh Android` passed. Builds/Android/Touchline-Legacy-TL002-C-arm64.apk installed and launched offline on the read-only Android 15 emulator. Explore Demo, Close, Follow, Switch wing and Delay worked. All six seed-71 hashes matched. Physical devices and iOS remain unverified for this change.

# TL002-B · Seeded Glasswater break

DONE on `feature/tl002-b-glasswater`. The overhead pitch followed in TL002-C. No scene, APK or device changes in this ticket.

At 87:12 and 1–1, Glasswater No. 8 has possession with No. 7 behind the ball. Each start includes Kilnbridge No. 4 and keeper No. 1. Replay close with seed 872101, follow with 872102 and delay with 872103. Each mirror shares its seed. Coordinates, velocities, preferred feet, the opponent and seeds are prototype choices. Only the defender's initial geometry and movement differ between pressure variants. No decision or outcome is preselected.

Changed `data/glasswater.v1.json`, `Assets/_Project/Simulation/MatchEngine/GlasswaterBreak.cs`, `Assets/_Project/Tests/EditMode/GlasswaterTests.cs`, both Unity metadata files, `tests/Headless/Program.cs`, Architecture, Decisions, DevelopmentStatus and the live v1 backlog.

- `python tests/reference.py` passed before and after, including 192 paths. `python tests/verify_specs.py` passed all 94 cards. `cmp data/winger.json docs/Touchline-v1/reference/data/winger.json` matched.
- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false` passed six starts, retry, mirror, release and seed-71 regressions with .NET SDK 8.0.204. The host emitted a CSSM_ModuleLoad warning and exited successfully.
- Unity 6000.7.1f1 passed `scripts/unity.sh Compile`, `scripts/unity.sh Validate`, `scripts/unity.sh EditMode` (22 passed, including ten new cases) and `scripts/unity.sh PlayMode` (three passed, explicit capture skipped). No visual change to capture.
- The fixture is read by the standalone runner and Editor tests. Player packaging, rendering and real match decisions remain outside this ticket. Offside position uses point proxies at the teammate touch. It does not adjudicate interference or award a restart.

# TL-UI-001 · Matchday main menu

## Matchday effects pass

[Unity capture](captures/TL-UI-001-FX.png) · Local build and Android recording under Builds/Android as Touchline-Legacy-Matchday-FX-arm64.apk and MatchdayFX.mp4.

MatchdayEffects.cs and its metadata, MatchdayMenu.cs, Foundation.uss and MatchdayTests.cs add a pulsing play outline, diagonal sheen, angled press highlights, stadium glints and windblown foil. The decorative layer ignores input. The 33 ms scheduler pauses when menu motion is disabled. No simulation changes.

Repeated the checks listed below. Offline Android 15 emulator installation and cold launch passed with all six seed-71 hashes. Verified gallery navigation and return on video. Two screenshots taken two seconds apart after disabling motion matched byte for byte. Physical device performance and iOS remain unverified.

## Original menu delivery

[Offline Android 15 capture](captures/TL-UI-001-Android.png) · Branch `feature/tl-ui-001-main-menu`

MainMenu uses the approved C direction. Explore Demo opens the Match 2D placeholder. Scene gallery opens all three previews. Settings toggles menu transitions across launches. No gameplay has been added. Changes cover FoundationScreen.cs, Foundation.uss and MatchdayMenu.cs under Presentation/UI, Art/Textures/Matchday.png, Tests/PlayMode/MatchdayTests.cs, new asset metadata, this capture, Decisions and the live backlog.

Passed `python tests/reference.py`, `python tests/verify_specs.py`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `git diff --check` and separate invocations of `scripts/unity.sh` with Compile, Validate, EditMode (12), PlayMode (3), Capture (1 explicit test) and Android.

The first emulator launch exited during startup for unknown reasons. Relaunch, cold restart and a fresh reinstall passed offline. Confirmed touch navigation, motion persistence and all six seed-71 hashes on the emulator. The local ARM64 development APK is Builds/Android/Touchline-Legacy-Matchday-arm64.apk. Verify first launch and safe areas on a physical Android phone. This menu has not been verified on iOS.

# TL002-A · Mobile host integration

[Live v1.0 backlog](Touchline-v1/Backlog.md) · [Verification and commands](TL002-A.md) · [Android emulator](captures/TL002-A-Android.png)

The existing TL001 regression passed in .NET, Unity and the offline Android 15 emulator for all six paired seed-71 cases. The generic iOS ARM64 app compiled unsigned. Physical phones, signing and iOS launch remain unverified.

## Historical delivery · TL-001 Unity project foundation

Local branch `feature/unity-foundation` starts at `3c0bed2`. [TL01](TL01.md) records the earlier, single-scene baseline. This delivery replaces its blank startup scene with five navigable previews. Follow [README](../README.md) to run the current project.

[Portrait main menu captured in Unity at 780 × 1688](captures/TL-001-MainMenu.png)

## Changed paths

| Paths | Change |
|---|---|
| Assets/_Project/Core, Simulation, Gameplay, Presentation, Infrastructure | Assembly boundaries, original pass regression, seeded stream, startup and UI |
| Assets/_Project/Scenes, Settings, Art, Prefabs | Ordered scenes, URP settings, runtime theme, mobile panel and reserved folders |
| Assets/_Project/Tests, tests/Domain/Touchline.Domain.csproj | Moved existing tests, seed and scene checks, shared standalone source paths |
| Assets/Editor, ProjectSettings, scripts/unity.sh | Validation, compilation, scene list, development builds and capture |
| .github/workflows/foundation.yml | Validate and compile before licensed Unity CI tests |
| README.md, AGENTS.md, docs/Architecture.md, docs/DevelopmentStatus.md, docs/Decisions.md, docs/Engineering.md, docs/Backlog.md, docs/captures | Setup, boundaries, evidence and delivery order |

The repository keeps Unity metadata and the package lock. The GDD, all JSON fixtures, Python expectations and existing test bodies are unchanged. No football mechanics, career progression or player customization were added.

## Local verification

Apple Silicon macOS, Unity 6000.7.1f1. Run from the root with the interactive Editor closed.

```sh
python tests/reference.py
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false
bash -n scripts/unity.sh
scripts/unity.sh Validate
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Capture
scripts/unity.sh Android
scripts/unity.sh iOS
```

- The pre-change Python baseline passed. The .NET runner covered 192 complete routes and six paired 600-tick regression cases at seed 71. Both LB variants kept their pinned interception hashes. Seed 1 verifies the new random sequence independently. The decorative menu is independent of seed.
- The first play test found missing serialized panel and stylesheet references. All four screens were rebound. Validation now checks the scene dependencies, and PlayMode submits each menu route and verifies the active destination. The normal PlayMode run excludes the explicit graphics capture. Run Capture separately with graphics support.
- The placeholder navigation uses single-scene loads. Sharing live state through future transitions remains a design constraint. The two-on-one layout has no authored fixture yet. Floodlights energy requirements and the famous-shirt reward still differ from the prototype data as documented in TL01.
- No physical device, release signing, remote GitHub Actions, thermal or performance verification. Actual touch gestures and display cutouts require devices. SQLite and Addressables are deferred. The initial camera and light in Bootstrap come from the existing template. Screens use UI Toolkit. Cinemachine and Timeline are installed for later work.

## Results on 25 December 2026

| Check | Result |
|---|---|
| Python before and after, .NET Release | Passed. All 48 entries reachable, 192 routes and six paired replays |
| Unity startup, validation and compilation | Passed with Unity 6000.7.1f1, URP 17.7.0 and all required packages |
| EditMode | 6 passed |
| PlayMode | 2 passed. The explicit capture test was excluded here and passed separately |
| Capture | 1 passed. Visually inspected the rendered main menu |
| Android development | Built the five-scene APK, verified v2 signature, ARM64, portrait, minimum API 29 and target API 36 |
| iOS development | Exported all five scenes and compiled the unsigned device player in Xcode 26.5 |

Additional checks run from the project root on this Mac

```sh
~/Library/Android/sdk/build-tools/36.0.0/apksigner verify --verbose Builds/Android/Touchline.apk
~/Library/Android/sdk/build-tools/36.0.0/aapt dump badging Builds/Android/Touchline.apk
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -destination 'generic/platform=iOS' -derivedDataPath Builds/DerivedData CODE_SIGNING_ALLOWED=NO build
git diff --cached --check
```

The local .NET sandbox printed a CSSM_ModuleLoad diagnostic but the Release runner completed successfully. No on-device signing or installation was attempted. See [Tools](Tools.md) for external Android SDK selection and CI prerequisites.

## TL002-F · DONE

[Traditional winger](captures/TL002-F.png), seed 872101. WingerDuty, WingerRun, steering.v1.json, OverheadPitch, Foundation.uss, PitchTests and WingerDutyTests. Glasswater width 72 and press 55. Uses observed cover and mirrored phase targets. Position tick count grants no points. A multiline literal failed initial compilation and was corrected. scripts/unity.sh Compile, EditMode (32), PlayMode (4), PitchCapture (24), python tests/reference.py and dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false passed. Editor evidence only.

## TL002-G · DONE

SupportPlan.cs, SupportTests.cs and their metadata. Seed 872101. Five candidate kinds, stable duty, arrival and ID ordering, bounded steps and six-tick re-evaluation. Same-lane conflict caused complementary depth and retained the plan on the next check. scripts/unity.sh Compile, scripts/unity.sh EditMode (33), python tests/reference.py, git diff --check and dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false passed. Pure logic only. Live use follows in E.

## TL002-K · DONE

Assets/_Project/Simulation/MatchEngine/BreakChoice.cs and Tests/EditMode/ChoiceTests.cs (with metadata). GDD §16 fixed-point calibration, contact projection, optional marker evidence, directional rehearsal and sighting expiry. Six scores and three profiles, exact eight boundary, stale and unknown evidence, reversed rehearsal and late recognition passed. Ownership, friendship and repeated call counts are absent from ranking by construction. No live sensing or career persistence in this step.

Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode. Seed 71 preserved. Unity passed compilation, 35 EditMode and 4 PlayMode, 3 explicit captures excluded.

## TL002-E · DONE

Assets/_Project/Simulation/MatchEngine/BreakPlay.cs, Gameplay/Movement/WingerRun.cs, Presentation/UI/OverheadPitch.cs, data/steering.v1.json, tests/Headless/Program.cs and README. Branch feature/tl002-e-live. Movement, pressure, settle, carry, shot, pass, goalkeeper adjustment, support, outcome and retry. Only the marker response and space gain are measured here. Role credit is reserved for TL002-I. Fixed contact radii and creator profile are prototype choices. Initial runs over-intercepted and carried past goal. Applied the reference reaction interval and reduced predicted progress for carrying in shooting range.

Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode, scripts/unity.sh PitchCapture, scripts/unity.sh CityCapture and scripts/unity.sh Android. 35 EditMode, 4 PlayMode, both explicit captures passed. Right and left repeat hashes were E6816051DCBBEB75/F81C74D7B4894A1B received on 872101, EA8CBFB2BE289CFB/30AB9E841AB90681 goal on 872102, 0FB381EE6EE66D89/AFFAECA3C49ED829 goal and 327BEEC720A5044D/57C977C207596795 sprint interception on 872103. Seed 71 unchanged.

[Offline Android capture](captures/TL002-E.png) from adb -s emulator-5580 install Builds/Android/Touchline.apk on Android 15. Archived Builds/Android/Touchline-Legacy-Live-Break-arm64.apk SHA-256 15e6d77720c590b454ca0c53eb263d5b01903200da4af325d85b6ea2eab32c4a. This is a drill preview. No physical phone or current iOS validation.

## TL002-H · DONE

Assets/_Project/Simulation/MatchEngine/OfferLog.cs, BreakPlay.cs and Tests/EditMode/OfferTests.cs. One possession per break. Actual lanes sampled independently of perceived evidence. Seven explanations and a distinct received result. The first test setup put the defender behind a level ball and did not close the lane. Moved the marker onto the path and kept the assertion. Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode. Live hashes unchanged, compilation passed, 37 EditMode and 4 PlayMode passed with 3 capture tests excluded. Review data is in memory, outside the installed E build.

Additional E checks on Android 15 after retry and switching to Follow gave a [2–1 score](captures/TL002-E-goal.png). Cold restart showed an active AAudio session. [Music disabled](captures/Music-off.png) and [effects disabled](captures/Effects-off.png) changed independently. Emulator audio output was disabled, so speaker quality remains unverified.

## TL002-I · DONE

Assets/_Project/Simulation/MatchEngine/RoleReview.cs and BreakPlay.cs, Tests/EditMode/RoleReviewTests.cs, tests/Headless/Program.cs. Track initial, peak and final defender width, observed turn, usable finish and one strongest grade per lane, duty, phase and possession. Verified both flanks on 872102 credit the decoy exactly once. One unplayed perfect offer gets 85 before impact. Unrelated drift, outcome changes and duplicate submissions tested. This is a single-possession practice grade. It does not affect a career or enable a report screen. Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode. Corrected a source newline error before Unity checks. 41 EditMode and 4 PlayMode passed, 3 explicit captures excluded.

## TL003-A · DONE

Assets/_Project/Simulation/MatchEngine/ContactWindow.cs, BreakPlay.cs, Gameplay/Movement/WingerRun.cs, Tests/EditMode/WindowTests.cs and tests/Headless/Program.cs. 72 tick prediction, acceleration-limited changes of direction, possession/contact/phase and revision deduplication. The initial live test missed the clear forward carry when the return was screened. Added a forward space check and retained the assertion. Both flanks of 872101 now trigger once, routine and unreachable contacts do not. Revisions rearm once. Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode and scripts/unity.sh Validate. Compilation, validation, 43 EditMode, 4 PlayMode passed, 3 explicit captures excluded. Detection only. No view transition in this ticket.

## TL003-B · DONE

Assets/_Project/Presentation/UI/EyeView.cs, OverheadPitch.cs, FoundationScreen.cs, Foundation.uss, Resources/Stadium.shader, Tests/PlayMode/EyeTests.cs, scripts/unity.sh and README. Original simple geometry, fixed 1.68 m camera, horizontal look strip. [Right](captures/TL003-B-right.png) [return](captures/TL003-B-return-right.png) [left](captures/TL003-B-left.png) [return](captures/TL003-B-return-left.png). Seed 872101. Explicit Color tint resolved a compiler ambiguity. The synthetic pointer did not reach a window. EyeCapture drives the same forward intent on the Editor clock. Real device input remains unverified. No stamina state exists yet. Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode, scripts/unity.sh Validate, scripts/unity.sh EyeCapture, scripts/unity.sh PitchCapture. All passed, 43 EditMode and 4 regular PlayMode. Two of four separate captures run here.

## TL003-B2 · DONE

Assets/_Project/Simulation/MatchEngine/ScanMemory.cs, Tests/EditMode/ScanTests.cs, Presentation/UI/EyeView.cs, OverheadPitch.cs, Foundation.uss and Tests/PlayMode/EyeTests.cs. [Scan at 872101](captures/TL003-B2.png). Hold or toggle, preserve movement, optional fading last observation of No. 8. No targeting from hidden coordinates. Current drill stops at turnover, so an opposition possession needs the later defensive loop for live checks. No saved log or controls profile yet. Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture. All passed, 44 EditMode, 4 regular PlayMode, 2 separate captures. Both flanks retained the receiving view after releasing the glance.

## TL003-C · DONE

Branch feature/tl003-c-clock based on b665d0a, working tree uncommitted. Assets/_Project/Simulation/MatchEngine/DecisionClock.cs, Presentation/UI/OverheadPitch.cs, FoundationScreen.cs, Foundation.uss, Tests/EditMode/ClockTests.cs, Tests/PlayMode/EyeTests.cs, README and docs/Playtest.md. 9 ticks/s through 4 s, timed exit, Play on, untimed mode, early closure on contact. The earlier build showed inactive scan controls behind the result and the PlayMode scene change exposed a camera access after destruction. Fixed both, reran the suite and rebuilt. No new gameplay choices are implied by the timer.

Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture, scripts/unity.sh Validate and scripts/unity.sh Android. All passed. 48 EditMode, 4 regular PlayMode, 4 explicit tests excluded from that total. EyeCapture and PitchCapture separately passed. No missing asset metadata or duplicate GUIDs found.

On a read-only Android 15 ARM64 emulator with no active network, ran adb -s emulator-5580 install -r Builds/Android/Touchline-Legacy-Glasswater-Playtest-arm64.apk then adb -s emulator-5580 shell am start -W -n com.touchlinelegacy.game/com.unity3d.player.UnityPlayerActivity. Verified seed 872101 by dragging from (200,2080) to (200,1810), receiving at eye level, returning to overhead, pausing, returning to the menu and opening After Hours. No Unity or AndroidRuntime error-level messages in the final process. Debug messages reported absent AssetPackManager and a failed _burst_0_0 lookup. The generated Burst library is packaged. The previous build exited once at launch, then passed three more cold starts. Final APK cold launch passed. SHA-256 55e55d41fb47a30ab1c5047b5b8d00cc3acf934e7db058c05a8cc405609881d9. Physical device, speaker balance, new iOS build and external playtest remain unverified.

## After Hours art revision · 26 December 2026

Branch feature/after-hours-cel-art. Matched all 18 portraits and the banner to the No. 7 cel-shaded artwork. Changed West, Central, East, Staff, Squad and City PNGs in Assets/_Project/Art/Resources/Glasswater. Originals retained under docs/art-reference/Glasswater-original. See [art direction](Glasswater.md), [Android directory](captures/Cel-Android.png) and [Mei](captures/Cel-Mei-Android.png). No code, schema or gameplay changes. Existing profile case Mei, no decisions recorded. No random seed in this screen.

Passed python tests/reference.py, python tests/verify_specs.py, git diff --check, scripts/unity.sh Compile, scripts/unity.sh EditMode (48), scripts/unity.sh CityCapture and scripts/unity.sh Android. Confirmed 18 unique tile assignments and matching dimensions. Installed with adb -s emulator-5580 install Builds/Android/Touchline-Legacy-After-Hours-Cel-arm64.apk. Verified directory and encounter offline on Android 15, 1080 × 2400. No physical phone or iOS test. TL003-D remains next.

## Playtest feedback · Receive assist and portraits · 26 December 2026

Local branch feature/after-hours-receive-assist. Builds/Android/Touchline-Legacy-Receive-Assist-arm64.apk. [Lift thumb](captures/Friendly-Assist.png) · [Result](captures/Friendly-Result.png) · [Mei](captures/Everyday-Mei.png) · [Directory](captures/Everyday-Directory.png).

Updated WingerRun, BreakPlay, OverheadPitch, EyeView, WingerRunTests and tests/Headless/Program.cs. The practice UI enables pace assistance when a receiving window opens. Pausing allows manual mode. New drags override assistance. West, Central and East PNGs now show relaxed everyday portraits for ten residents. Prior versions preserved in docs/art-reference/Glasswater-matchday. No story or save changes.

Ran python tests/reference.py, python tests/verify_specs.py, git diff --check, dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false, scripts/unity.sh Compile, EditMode, PlayMode, EyeCapture, PitchCapture, CityCapture and Android. Passed 51 EditMode, 4 regular PlayMode and 3 separate captures. Seed 872101, four steering angles on each flank with immediate lift on opening. Manual received 0/8, assisted 8/8 for those scripted inputs only. Seed 872103 sprint interception and manual override remain possible. Installed with adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Receive-Assist-arm64.apk. Android 15 offline, down (200,2080), move (200,1810), lift one second later, received. Physical device feel, iOS and broader player outcomes remain unverified. TL003-D is next.
