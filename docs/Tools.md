# Workstation and automation

Use Apple Silicon, Git with Git LFS, Python 3.10+ (pyenv selection 3.11.4) and .NET SDK 8. Open the repository root with the Hub Editor pinned in ProjectSettings/ProjectVersion.txt. Install Android Build Support including SDK, NDK, OpenJDK and CMake, plus iOS Build Support and Xcode. Prefer the Editor's bundled toolchain over a separate Android Studio SDK. Do not commit licenses, signing keys, Library, Logs, Builds or generated IDE projects.

From the root on macOS check the installation with

```sh
git lfs install --local
git lfs fsck
python --version
dotnet --version
"/Applications/Unity Hub.app/Contents/Resources/unity" editors verify 6000.7.1f1
xcodebuild -version
xcrun --sdk iphoneos --show-sdk-version
```

For missing modules use Hub → Installs → Add modules or run the following interactively and review the presented terms.

```sh
"/Applications/Unity Hub.app/Contents/Resources/unity" install-modules --editor-version 6000.7.1f1 -m android ios --child-modules
```

When the bundled SDK is absent, the script detects the standard macOS Android Studio SDK with build-tools 36 and NDK r27c. For interactive builds on this configuration, select the same external SDK and NDK in Unity External Tools. With Unity Android support and OpenJDK installed, the following command uses those tools for one build and restores the Editor preferences afterward.

```sh
TOUCHLINE_ANDROID_SDK="$HOME/Library/Android/sdk" scripts/unity.sh Android
```

## Test and build

Run the README commands from the root. Set UNITY_EDITOR to the full executable path for a custom installation. Close the interactive project before batch runs. Keep asset .meta files and the package lock together with source. The scripts use batch mode directly. No scene modification bridge is required. Review scene-writing scripts before use.

Logs contains per-target logs and NUnit XML. The .NET console runner exits nonzero on a failed check. Android produces Builds/Android/MatchdayLegend.apk for development. iOS produces Builds/iOS. On the Mac verify an unsigned compile with

```sh
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -destination 'generic/platform=iOS' -derivedDataPath Builds/DerivedData CODE_SIGNING_ALLOWED=NO build
```

Use a development team and unique bundle ID for signed device tests. On both phones verify launch offline, suspend/resume and memory pressure. Once gameplay exists compare replay hashes, safe areas, input latency and thermal behaviour. An export alone does not establish these results.

GitHub Actions runs Python and .NET on pushes and pull requests. For a trusted manual dispatch only, provision an isolated licensed macOS ARM64 runner labelled unity with Git LFS, Python 3, Editor modules and Xcode. Set the repository variable UNITY_RUNNER_ENABLED to true. The job runs both Unity suites and development builds and retains test XML. Keep credentials and signing off the runner. No hosted runner or paid service is needed locally.

## Content workflow

Keep Blender sources outside Assets and use Git LFS for the binary formats in .gitattributes. Work in metres, apply transforms and validate a one-metre cube, contact marker, orientation, mirrored feet and planted foot before animation production. Use disposable copies for reviewed automation. Start with idle, jog, sprint, brake, inside pass, touch and recovery. Use original fictional marks and abstract proxies. Preserve replay evidence in-engine. External generation and paid integrations are optional and require separate approval.
