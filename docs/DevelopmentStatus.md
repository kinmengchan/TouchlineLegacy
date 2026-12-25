# TL-001 · Unity project foundation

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
