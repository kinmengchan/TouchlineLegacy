# ME-72 · Next fixture

[Tuesday](captures/NextFixture72.png) · [Kickoff](captures/Kickoff72.png) · [After full time](captures/AfterMatch72.png)

The card shows the confirmed opponent above the activity art. It follows the user into Schedule and appears on Club and Week highlights. It shows the club venue, competition, day, time and countdown. International games show the national opponent without assuming a venue. The career period clock and saves are unchanged.

Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerToday.cs,CareerDay.cs,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and the linked captures.

Review 1 checked Saturday morning, switching to kickoff and the home and away labels. Review 2 fixed a style specificity issue in the first render, added Schedule coverage and checked the revised portrait captures. Replay seed 872101, Malaysia, first offer, staged 2–1 result.

Verification from the repository root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
scripts/unity.sh Compile
scripts/unity.sh PlayMode
TOUCHLINE_CAPTURE=1 /Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath "$PWD" -logFile "$PWD/Logs/Fixture72.log" -runTests -testPlatform PlayMode -testResults "$PWD/Logs/Fixture72.xml" -testFilter SceneFlowTests.CaptureMenu
scripts/unity.sh Validate
scripts/unity.sh EditMode
scripts/unity.sh Android
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
~/Library/Android/sdk/build-tools/36.0.0/apksigner verify --verbose Builds/Android/MatchdayLegend.apk
```

Python checks, compilation, validation, separate CaptureMenu and APK signature v2 passed. EditMode 619 passed and 1 skipped. PlayMode 39 passed and 7 skipped. No test failures.

Review 3 used a read-only Medium_Phone_API_35 emulator at 720 × 1600. After boot completed the APK installed successfully. Started a fresh Malaysian career with Seraya Dale Athletic and checked [Monday on Android](captures/AndroidFixture72.png), Schedule and Club. All displayed Seraya Bridge United at home in five days, Saturday 14:00. Physical phones, iOS, cup and international screens still need visual checks. No save changes.

# ME-71 · A day in the career

[Morning](captures/Briefing71.png) · [Day plan](captures/Planner71.png) · [Every invitation](captures/EveryInvite71.png) · [Radio story](captures/Arrival71.png) · [Full time](captures/Result71.png) · [Weekly highlights](captures/Highlights71.png)

Morning briefings link to messages. Plan the day previews the remaining routine and stops for a fixture or a new decision. The optional invitation filter includes city and street events. Saturday’s match card shows competition context. Recent match reports feed the reaction card and weekly summary. Sunday mornings and Schedule both lead to highlights. The season panel uses the current standings and club record. The existing full fixture skip remains separate.

Source paths under Assets/_Project include Presentation/UI/{AcademyHub.cs,CareerDay.cs,CareerDay.cs.meta,CareerToday.cs,Foundation.uss}, Simulation/Career/AcademyWeek.cs and Tests/PlayMode/SceneFlowTests.cs. Documentation paths include docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and linked files in docs/captures.

Review rounds

1. An initial regression test exposed a missing planner when morning duties left one valid activity. Fixed it and verified the planned Saturday stops before kickoff. Compared energy, fatigue and practice against manual bookings. Checked cancel, both pause settings and a pending evening promise.
2. On the first visual pass the planner promised an interview and arrived at an unrelated street encounter. Fixed the landing card and asserted the exact headline. The Unity capture uses MAS, first offer, seed 872101. The match result is a staged 2–1 test fixture with one player goal and 17 passes.
3. On an offline Android API 35 emulator, 720 × 1600, created a new career, signed for a Malaysian club, simulated Monday through to Tuesday and stopped at the radio interview. The first preview showed a fatigue reduction on zero fatigue. Changed the planner to apply the same limits as booking and separate the overnight change.

Verification from the project root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
dotnet run --project tests/Headless --configuration Release --no-restore -p:UseSharedCompilation=false
scripts/unity.sh Compile
scripts/unity.sh Validate
scripts/unity.sh PlayMode
scripts/unity.sh Android
scripts/unity.sh EditMode
scripts/unity.sh Capture
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
~/Library/Android/sdk/build-tools/36.0.0/apksigner verify --verbose Builds/Android/MatchdayLegend.apk
```

Verified Python fixtures, headless regression, Unity compilation and validation, 619 EditMode passed (1 skipped), 39 PlayMode passed (7 skipped), separate Capture and signed Android build. [Corrected Android preview](captures/FinalPlan71.png) · [Radio invitation on Android](captures/FinalEvent71.png). Updated the app over the existing career and resumed Tuesday evening with 88 energy and 6 fatigue. Started a second career, verified zero fatigue reduction when already rested, checked the predicted next morning (100 energy, 0 fatigue) and chose every invitation to stop at the radio story. No Unity or AndroidRuntime errors in the sampled emulator log.

The final wording-only build labels the season totals as Appearances, Goals and Assists. Verified in Unity and checked the packaged metadata and v2 signature. APK SHA-256 331f63368af0e76ac584d1bc41ab117f0ed3889432bcc75365f0ab44b247b6ca. The Android playthrough preceded this wording change. Physical phone, iOS, and a whole season of manual play remain unverified. Next check pacing through a transfer window and the end-of-season transition.
Two direct-graphics batch runs returned passing XML but produced corrupt lettering. The inspected default-graphics run had readable text. The intermittent batch issue is unresolved. Rerun the fallback with

```sh
TOUCHLINE_CAPTURE=1 /Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath "$PWD" -logFile "$PWD/Logs/MenuMetal71.log" -runTests -testPlatform PlayMode -testResults "$PWD/Logs/MenuMetal71.xml" -testFilter SceneFlowTests.CaptureMenu
```

# ME-70 · Career time

[Afternoon](captures/Today70.png) · [Elapsed time](captures/Change70.png) · [Evening](captures/Evening70.png) · [Matchday](captures/Fixture70.png) · Offer seed 872101, MAS, first offer.

Today shows the year, week and a seven-day timeline. Each day has three periods with display times of 08:00, 14:00 and 20:00. The next confirmed fixture drives the opponent and countdown. The activity preview shows where the clock will land. Returning to Today after time advances briefly shows elapsed time and net energy. It never blocks input and respects reduced motion. New sessions and resumes start without an arrival overlay. The time display is an interpretation of GDD §05. No new dates, game balance, save fields or in-match time rules.

Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerToday.cs,Foundation.uss}, Assets/_Project/Simulation/Career/WorldFootball.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests.cs,PlayMode/SceneFlowTests.cs}, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the captures above.

Verification from the repository root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
dotnet run --project tests/Headless --configuration Release --no-restore -p:UseSharedCompilation=false
scripts/unity.sh Compile
scripts/unity.sh Validate
scripts/unity.sh PlayMode
scripts/unity.sh Capture
scripts/unity.sh EditMode
scripts/unity.sh Android
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
~/Library/Android/sdk/build-tools/36.0.0/apksigner verify --verbose Builds/Android/MatchdayLegend.apk
```

All checks above passed. EditMode 619 passed, 1 skipped. PlayMode 38 passed, 7 skipped. Capture passed separately and all four linked screens were visually reviewed. Android v2 signature verified, SHA-256 7e8d5edf80b9ac3dd3ae93911d3b07e06a7cf49a87930eeee1f89f55dd876255. Device pacing and iOS remain unverified. Next play through one full week on a phone, especially the move from a match into recovery.

# ME-69 · Create a player

[Start Career](captures/CreatePlayer69.png) · [Long sleeves, No. 29](captures/Shirt69.png)

Every empty slot opens the editor. Player identity includes a display name, shirt name and number (1–99), preferred foot, ambition, build, trim, outfit, face and hair. Choose nation confirms the draft. Use defaults discards edits. Existing careers continue normally. See Decisions and Playtest for kit handling and manual checks. These screens precede the random club draw and do not depend on a match seed. Headless regression seed 872101.

Changed Assets/Editor/PlayerKitImport.cs and its meta, Assets/_Project/Presentation/Resources/Stadium.shader and Presentation/UI/{AcademyHub,AppearanceStudio,CareerPhone,EyeView,FootballerLook,MatchPad,MatchPlayer,MatchScreen,MatchdayMenu,MatchdaySequence,PhoneFeed,PlayerIdentity,PlayerProfile,ShoulderScan,SquadRoomScreen,Wardrobe,WorldScouting}.cs, Tests/PlayMode/SceneFlowTests.cs under Assets/_Project, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and linked captures.

Run from the repository root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
dotnet run --project tests/Headless --configuration Release --no-restore -p:UseSharedCompilation=false
scripts/unity.sh Compile
scripts/unity.sh Validate
scripts/unity.sh PlayMode
scripts/unity.sh Capture
scripts/unity.sh EditMode
scripts/unity.sh Android
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
~/Library/Android/sdk/build-tools/36.0.0/apksigner verify --verbose Builds/Android/MatchdayLegend.apk
```

All above passed. EditMode 618 passed, 1 skipped. PlayMode 38 passed, 7 skipped. Explicit Capture passed separately. One batch capture had corrupted text. A repeat showed readable labels and the custom back number on both sleeves. An early version computing digits in the shader repeatedly crashed the Android emulator opening the player editor. The previous APK opened the same editor. The revised build uses a cached texture.

[Android creator](captures/AndroidShirt69.png) · Android API 35, 720 × 1600 offline, Medium_Phone_API_35 in read-only mode with SwiftShader. The host GPU configuration quit while initializing graphics. The updated APK installed and opened Start Career with SwiftShader. Entered Arif, changed number to 29, edited hair, saved appearance and rotated the preview to verify 29. No physical phone, phone speaker or iOS test. APK v2 signature verified. SHA-256 66b96cef4a2d7083827fae4c88383117f6c7a4b8aadf1961c980b77dbcfd4987.

After a forced app restart, Continue Career resumed at nation selection. [Reopening Player identity](captures/AndroidReload69.png) showed Arif, ARIF and 29. Next verify the keyboard and match sound on a physical phone.

# ME-68 · Football contact Foley

Original generated football Foley in ArtSource/FootballContacts.wav. Run python scripts/contact_sfx.py then python scripts/match_sfx_preview.py to rebuild and audition first touch, inside/outside dribble, pass and challenge. Unity Validate, PlayMode (37 passed, 7 explicit skipped) and Android passed. Phone speaker mix awaits review.

# ME-67 · Matchday Legend playtest

[Stick aim](captures/PassAim67.png) · [Planned exit](captures/Rating67.png) · [Bench](captures/Off67.png) · [Interception](captures/Interception67.png) · Seed 872101

MatchPad, EyeView, MatchScreen and Foundation.uss show the pass lane, rating and exit plan. FullMatch, MatchControl and MatchDribble handle targeting and carrying. GoalReplay stores up to 180 samples. The flight plays for 1.35–2.65 seconds and holds for 0.35 seconds. A complete player shot includes the final approach. Setbacks play over 1.65 seconds with reduced motion unchanged. MatchAudio rotates three contact samples and separates navigation clicks from ball actions.

Verify from the repository root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
python scripts/contact_sfx.py
python scripts/match_sfx_preview.py
dotnet run --project tests/Headless --configuration Release --no-restore -p:UseSharedCompilation=false
scripts/unity.sh Compile
scripts/unity.sh Validate
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Android
git diff --check
```

The six-second Builds/MatchdayLegend-Contacts.wav is a scripted audition. Listen on phone speakers and check two-thumb timing, skip after a requested half-time change and the career return on a physical device. During the unopposed 45-degree steering probe, losses fell from 62/270 to 0/270. Sharp sprint changes can still cause a heavy touch. The result skip uses the normal simulation and retains the actual substitution minute.

# Matchday Legend · Mobile title

[Unity menu capture](captures/MatchdayLegend.png) · The static menu needs no seed. The career capture uses offer seed 872101. The APK is now Builds/Android/MatchdayLegend.apk. Check the application label with `aapt dump badging Builds/Android/MatchdayLegend.apk` and iOS with `/usr/libexec/PlistBuddy -c 'Print :CFBundleDisplayName' Builds/iOS/Info.plist`. Both report Matchday Legend. Mobile package identifiers and the Android development signing certificate match the previous builds. Save loading after an upgrade still needs a device check.

Run `scripts/unity.sh Compile`, `scripts/unity.sh Validate`, `scripts/unity.sh Capture`, `scripts/unity.sh PlayMode`, `scripts/unity.sh Android` and `scripts/unity.sh iOS`. The capture checks both the white club title and lime overall score on the player card. Regenerate review files with `python scripts/review.py` and `python scripts/review.py --star`.

# Mobile launcher artwork

[Number 7 under floodlights](../Assets/_Project/Art/Textures/LegacyIcon.png) is the default and iOS icon. Original generated artwork uses the match palette without a title. The launcher and menu use Matchday Legend. Android uses LegacyIconPlayer and LegacyIconStadium in the adaptive slots. Keep the face and ball central when revising either layer.

Verified with `python tests/reference.py`, `scripts/unity.sh Validate`, `scripts/unity.sh Android` and `scripts/unity.sh iOS`. Check `aapt dump badging Builds/Android/Touchline.apk` and `unzip -l Builds/Android/Touchline.apk` for the adaptive XML and six foreground/background pairs. Legacy slots alone left the Unity logo in the APK. Checked 19 RGB entries in the exported Xcode icon set. Static artwork has no replay seed. Physical launcher masks remain to be checked.

# ME-66 · Lobs and crosses

[Unity screen review](ME66.html) · Seed 872101 · feature/me-66-lob-cross

MatchPad, MatchScreen and Foundation.uss now put aerial and through deliveries within thumb reach. FullMatch and MatchControl distinguish flight, lead and accuracy. FullMatchTests and FixtureTests cover power, manual aim, skill and six direct releases. See Decisions, Playtest and the v1 backlog for tuning and device checks. First-time passes on incoming balls remain ground passes. Throws and penalties retain their restrictions.

Run from the project root

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
scripts/unity.sh Compile
scripts/unity.sh Validate
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
git diff --check
```

Compilation and validation passed. EditMode 607 passed and 1 skipped. PlayMode 35 passed and 7 skipped. MatchCapture passed separately. Check reach and balance on actual phones before signing off.

# ME-57 through ME-65 · Match polish

[Match room](ME65.html) · [Silent MP4](captures/ME65.mp4) · Seed 872101 except Jockey, which uses 910201. Use the combined branch feature/me-65-match-polish. The intermediate pose checkpoints are cumulative and the compiler name collision from ME-58 is fixed on the combined branch.

| Work | What changed |
|---|---|
| ME-57 | The first six ticks settle the ball. In open carries each further push sets velocity and drag. Pressure shortens the push. A heavy touch beyond reach or behind the runner can become a loose ball. |
| ME-58–60 | A screening defender bends the outside leg when braking. Feints redirect the head before the torso. Contact loads the outside leg and stumbles have a second recovery step. |
| ME-61–63 | Power, finesse and outside strikes differ after impact. Low and lofted passes have different shoulder motion. The receiving ankle yields on a cushion. A diving keeper absorbs weight through the lower glove and hip. |
| ME-64–65 | Ground rotation follows travel, bending shots spin and a poked ball slows. Touch audio follows the contact tick and suppresses duplicates. The goal camera lifts for the teammate reaction and the scorer dips before celebrating. |

Under Assets/_Project, Simulation/MatchEngine/{MatchDribble.cs and its meta, MatchFootwork.cs, FullMatch.cs} contain the rules. Presentation/UI/{MatchMotion,EyeView,MatchScreen,MatchSoundscape}.cs present them. Tests/EditMode/FullMatchTests.cs covers rolling, restore and overshoot. Tests/PlayMode/{SceneFlowTests,FixtureTests}.cs cover sound events and the capture.

Compilation, validation, 604 EditMode and 35 PlayMode cases passed. Eight cases were skipped in the standard runs. Both explicit capture runs passed. The video decoded through all 663 frames.

The initial roll prevented a pressing defender from committing. The revised acceleration term restored the original defender test. Compare the two sprint ratings with initial velocity 130 mm/tick and full stick. Overrun steers at tick 10. Goal and Parry are staged, including a synthetic keeper trajectory. The footage uses 39 frames per clip at 15 fps. Goal samples every second simulation tick. Sound cues use the existing WAVs on a manual schedule. The control test uses stub media elements. Exact mesh contact, audio balance, device performance and phone input remain unverified.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
TOUCHLINE_POLISH_REVIEW=1 scripts/unity.sh MatchCapture
TOUCHLINE_CHOP_REVIEW=1 scripts/unity.sh MatchCapture
scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -y -framerate 15 -i Logs/ME57/%03d.png -vf "crop=780:990:0:'if(between(n,585,623),280,350)'" -frames:v 663 -g 13 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME65-review.mp4 && ffmpeg -v error -xerror -i Logs/ME65-review.mp4 -f null - && ffprobe -v error -show_entries stream=duration,nb_frames Logs/ME65-review.mp4
node scripts/verify_match_room.js
```

# ME-56 · First contact on a slide

[Review](ME56.html) · [MP4](captures/ME56.mp4) · ChopDrill seed 872101, ticks 11–44. The first three clips use a tick 24 flick. Late repeats Right at tick 25. On tick 27 of the successful cuts the attacking toe was 0.147 m from the ball centre. The defending toe was 0.405 m left, 0.382 m right and 0.372 m back. These are rig landmarks. Exact mesh collision, other camera angles and phone input remain unverified.

Under Assets/_Project, Simulation/MatchEngine/MatchSlide.cs defers an out-of-reach chop, MatchFootwork.cs shortens the approach, and Presentation/UI/MatchMotion.cs poses the cutting boot before the exit. Tests/EditMode/FullMatchTests.cs restores the exposed ME-55 touch offsets and checks for a defender poke. Tests/PlayMode/FixtureTests.cs checks the attacker and defender toe positions, keeps the swept clearance checks for escapes and verifies a late tackle.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
TOUCHLINE_CHOP_REVIEW=1 scripts/unity.sh MatchCapture
scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Compile && scripts/unity.sh EditMode
ffmpeg -v error -nostdin -y -framerate 15 -i Logs/ME56/%03d.png -vf 'crop=780:990:0:350' -frames:v 136 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME56-review.mp4 && ffmpeg -v error -xerror -i Logs/ME56-review.mp4 -f null - && ffprobe -v error -show_entries stream=duration,nb_frames Logs/ME56-review.mp4
```

# ME-55 · Close control against a slide

[Review](ME55.html) · [MP4](captures/ME55.mp4) · ChopDrill seed 872101. Same opponent and flick at tick 24 as ME-54. Ticks 11–44, viewed from the side. No change to the gameplay camera.

Under Assets/_Project, Simulation/MatchEngine/MatchFootwork.cs gathers the last stride and limits the exit. Simulation/MatchEngine/MatchSlide.cs caps world-space travel during the cut and shortens the dribbling-dependent lead. Tests/EditMode/FullMatchTests.cs checks movement per tick and the first exit touch. Tests/PlayMode/FixtureTests.cs measures the ball centre against four points along each boot and interpolates relative movement between samples. Minimum distances from ball centre to sampled boot points were 0.324 m left, 0.316 m right and 0.347 m back. This approximates clearance. Exact mesh collision and phone playback remain unverified.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
TOUCHLINE_CHOP_REVIEW=1 scripts/unity.sh MatchCapture
scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -y -framerate 15 -i Logs/ME55/%03d.png -vf 'crop=780:990:0:350' -frames:v 102 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME55-review.mp4 && ffmpeg -v error -xerror -i Logs/ME55-review.mp4 -f null - && ffprobe -v error -show_entries stream=duration,nb_frames Logs/ME55-review.mp4
```

# ME-54 · Close slide challenge

[Review](ME54.html) · [MP4](captures/ME54.mp4) · ChopDrill seed 872101. Three clips at ticks 11–44 with the flick on tick 24. At tick 27 Unity measured leading toe to ball centre at 0.268 m left, 0.256 m right and 0.277 m back. These are rendered landmarks, not collision radii. The camera angle and scripted timing apply only to the capture.

Under Assets/_Project, Simulation/MatchEngine/MatchSlide.cs closes the drill gap and varies early reach for all slides. Presentation/UI/MatchMotion.cs aligns the reaching leg. Tests/EditMode/FullMatchTests.cs checks late escapes against the committed defender. Tests/PlayMode/FixtureTests.cs checks the leading toe. A fixed extension speed initially erased the rating difference in this setup. The original profile assertions are unchanged. Phone feel and wider match balance remain unverified.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
TOUCHLINE_CHOP_REVIEW=1 scripts/unity.sh MatchCapture
scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -y -framerate 15 -i Logs/ME54/%03d.png -vf 'crop=780:990:0:350' -frames:v 102 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME54-review.mp4 && ffmpeg -v error -xerror -i Logs/ME54-review.mp4 -f null - && ffprobe -v error -show_entries stream=duration,nb_frames Logs/ME54-review.mp4
```

# ME-53 · Sideways and reverse chops

[Review](ME53.html) · [MP4](captures/ME53.mp4) · ChopDrill seed 872101. Flick left, right or back at tick 13. Review clips end at tick 33. In a separate one-tick backward flick replay, slot 18 took possession at tick 40 after slot 14 missed. The isolated regression keeps cover away to test the sliding defender alone. No change to the rules for winning possession.

Under Assets/_Project, Simulation/MatchEngine/{MatchSlide,MatchFootwork}.cs handle the exit and pivot. Presentation/UI/{MatchMotion,MatchScreen}.cs animate the reverse chop and update the hint. Tests/EditMode/FullMatchTests.cs checks both halves and reload. Tests/PlayMode/FixtureTests.cs records the three exits. Review camera only. Phone controls remain unverified.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh EditMode
TOUCHLINE_CHOP_REVIEW=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -framerate 15 -i Logs/ME53/%03d.png -vf 'crop=780:990:0:430' -frames:v 102 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME53-review.mp4 && ffmpeg -v error -xerror -i Logs/ME53-review.mp4 -f null - && ffprobe -v error -show_entries stream=duration,nb_frames Logs/ME53-review.mp4
```

# ME-52 · Turn clearance

[Review](ME52.html) · [MP4](captures/ME52.mp4) · Escape seed 872101. Previous, revised and elevated side views. Same five input sequences as ME-51. The pullback provides a control.

MatchMotion.cs increases the false step and separates the hook from the standing boot. MatchFootwork.cs delays hip rotation and redirects the Ronaldo chop behind the plant. FixtureTests.cs samples four points along each boot, knee spacing, the false-side shift and the ball behind the support foot. The optional overhead camera uses an oblique angle to keep both boots visible. These are checks of rig landmarks. Mesh clipping, device performance and challenge balance still need phone review.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_TURN_OVERHEAD=1 TOUCHLINE_DRIBBLE_REVIEW=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -i docs/captures/ME51.mp4 -framerate 15 -start_number 272 -i Logs/ME49/%03d.png -framerate 15 -i Logs/ME52/%03d.png -filter_complex "[0:v]scale=520:660[a];[1:v]crop=780:990:0:430,scale=520:660[b];[2:v]crop=780:990:0:430,scale=520:660[c];[a][b][c]hstack=inputs=3:shortest=1,drawbox=x=519:y=0:w=2:h=660:c=0x50e3ce:t=fill,drawbox=x=1039:y=0:w=2:h=660:c=0x50e3ce:t=fill[out]" -map "[out]" -frames:v 170 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME52-review.mp4
ffmpeg -v error -xerror -i Logs/ME52-review.mp4 -f null -
```

# ME-51 · Moving turns

[Five turn clips](ME51.html) · [MP4](captures/ME51.mp4) · Escape seed 872101. The last five clips of the extended ME-49 harness use the same incoming forward run and a stick change at tick 10. The review camera and isolated opponents are for inspection. No phone checks yet.

MatchFootwork.cs selects and stores the turn, adjusts body facing and shapes the touch path. EyeView.cs and MatchMotion.cs animate the planting foot, strike fake, step and exit. FullMatchTests.cs covers stick thresholds and mid-turn restoration. FixtureTests.cs verifies the active technique and visible ball. See Playtest.md for controls.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_DRIBBLE_REVIEW=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -framerate 15 -start_number 272 -i Logs/ME49/%03d.png -vf 'crop=780:990:0:430' -frames:v 170 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME51-review.mp4
ffmpeg -v error -xerror -i Logs/ME51-review.mp4 -f null -
```

# ME-50 · Weight transfer and turn timing

[Before and after](ME50.html) · [MP4](captures/ME50.mp4) · Seed 872101. The left side is ME-49. Focus on the 180° cutback, stepover and inside cut. Straight dribbling and the slide drill are comparison controls.

Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchFootwork,ShotContact}.cs preserve the previous carry point, shape the ball path during moving turns and switch skill feet. Assets/_Project/Presentation/UI/MatchMotion.cs changes knee bend, foot placement, torso lean and recovery. Assets/_Project/Tests/EditMode/FullMatchTests.cs exercises mirrored exits, both halves and mid-turn restoration. New integer snapshot fields default to inactive for older saves. Physical device checks, older save imports and competitive balance under pressure remain unverified.

Movement cues came from sampled preview stills of the Sikana and Decathlon [drag-back](https://www.youtube.com/watch?v=AWRSGd6uWQg) and [stepover](https://www.youtube.com/watch?v=NSI7k7EcjUU), plus [Online Soccer Academy](https://www.onlinesocceracademy.com/soccer-training-videos/dribbling/how-to-do-a-step-over-in-soccer) and [inside cut coaching notes](https://www.scotlandboysclub.org/wp-content/uploads/2011/01/Fast-Feet-Inside-Cut.pdf). The timing is hand tuned. No reference assets are bundled.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_DRIBBLE_REVIEW=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -i docs/captures/ME49.mp4 -framerate 15 -i Logs/ME49/%03d.png -filter_complex "[1:v]crop=780:990:0:430[b];[0:v][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=990:c=0x50e3ce:t=fill[out]" -map "[out]" -frames:v 272 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME50-review.mp4
ffmpeg -v error -xerror -i Logs/ME50-review.mp4 -f null -
```

# ME-49 · Close control

[Loop eight moves](ME49.html) · [MP4](captures/ME49.mp4) · Seed 872101. Seven isolated Escape samples and one ChopDrill sample. Each clip lasts 34 simulation ticks, shown at quarter speed by default.

Assets/_Project/Presentation/UI/MatchMotion.cs solves the boot position against the existing touch point, adds weight transfer and separates the skill poses. EyeView.cs selects the dummy foot and leaves the lean to the pose. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks unchanged match state, ball position, planted turns, skill clearance and a chop against a slide. The dedicated review camera follows the player. Other defenders are moved away for the seven isolated samples. A 180° flick can move the simulated touch point behind the runner in one tick. Physical phone testing pending.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_DRIBBLE_REVIEW=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -framerate 15 -i Logs/ME49/%03d.png -vf 'crop=780:990:0:430' -frames:v 272 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME49-review.mp4
ffmpeg -v error -xerror -i Logs/ME49-review.mp4 -f null -
```

# ME-48 · Running and passing

[Motion comparison](ME48.html) · [MP4](captures/ME48.mp4) · Studio run at speed 84, then Finish seed 872101, normal pass power 70. Both clips display 60 Hz poses at 20 fps.

Assets/_Project/Presentation/UI/MatchMotion.cs adds forward heel roll, running elbow flexion and lower ground pass follow-through. EyeView.cs selects MatchAction.Pass. Assets/_Project/Tests/PlayMode/FixtureTests.cs verifies running toe clearance, push-off, elbow alignment and pass height on both feet. Peak ankle height through tick 12 fell from 37.8 to 26.2 cm. Keeper and celebration samples matched ME-47. Shot samples first differ on return to running at tick 20 for the penalty and 24 for open play. Phone checks pending.

For the baseline, run MatchCapture with the ME-48 capture harness on ME-47 presentation code before adding the new assertions. Copy Logs/ME48 to a fresh Logs/ME48Baseline. Run the following on ME-48.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_MOVEMENT_REVIEW=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -v error -nostdin -n -framerate 20 -i Logs/ME48Baseline/%03d.png -framerate 20 -i Logs/ME48/%03d.png -filter_complex "[0:v]crop=780:1000:0:'if(lt(n,60),175,385)'[a];[1:v]crop=780:1000:0:'if(lt(n,60),175,385)'[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=1000:c=0x50e3ce:t=fill[out]" -map '[out]' -frames:v 93 -r 20 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME48-review.mp4
ffmpeg -v error -xerror -i Logs/ME48-review.mp4 -f null -
```

# ME-47 · Balancing arm

[Compare with ME-46](ME47.html) · [MP4](captures/ME47.mp4) · Seed 872101. Select At plant, then step forward three frames to contact.

Assets/_Project/Presentation/UI/MatchMotion.cs straightens the balancing elbow through the plant. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks both feet for a 7–13° bend on finishes, penalties and free kicks. The captured open-play bend fell from 14.43° to 8.43° and the penalty bend from 17.43° to 12.43°. Across 973 trace rows only the support elbow rotation before contact changed. Device review pending.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_REVERSE_SHOT=1 TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -i docs/captures/ME46.mp4 -framerate 15 -start_number 132 -i Logs/ME43/%03d.png -filter_complex "[0:v]crop=780:840:780:0[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill[out]" -map "[out]" -frames:v 138 -r 15 -g 12 -crf 17 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME47-review.mp4
ffmpeg -v error -xerror -i Logs/ME47-review.mp4 -f null -
```

# ME-46 · Strike posture

[Two-angle review](ME46.html) · [MP4](captures/ME46.mp4) · Seed 872101. Select At plant, then advance three frames to contact.

Assets/_Project/Presentation/UI/MatchMotion.cs coordinates the opposite arm, forward lean, shoulder rotation and wider heel recovery. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks ankle height relative to the knee, lateral knee position, support wrist height and head position on both feet for finishes, penalties and free kicks. At tick −6 the penalty ankle moved from 18 cm below the knee to 10 cm above. Keeper, run, pass and celebration samples matched ME-45. The shared free-kick approach can also appear before a free-kick delivery. Phone review pending.

Posture follows the three provided stills. The [Adidas technique guide](https://www.adidas.co.uk/blog/949467-how-to-shoot-a-football-step-by-step) informed the plant and follow-through review. Timing remains hand tuned.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_REVERSE_SHOT=1 TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -framerate 30 -start_number 132 -i Logs/ME41/%03d.png -framerate 30 -start_number 132 -i Logs/ME43/%03d.png -filter_complex "[0:v]crop=780:840:0:420[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill,setpts=2*PTS[out]" -map "[out]" -frames:v 138 -r 15 -g 12 -crf 17 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME46-review.mp4
ffmpeg -v error -xerror -i Logs/ME46-review.mp4 -f null -
```

# ME-45 · Penalty balance

[Compare with ME-44](ME45.html) · [MP4](captures/ME45.mp4) · Seed 872101. Frames 36, 39, 42 and 47 show reach, plant, contact and follow-through.

Assets/_Project/Presentation/UI/MatchMotion.cs gives penalties distinct arm paths. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks support elbow flexion, hand height separation and trailing hand position at plant for both shooting feet. Support elbow flexion at plant changed from 35.4° to 18.1°. Other sampled motions matched ME-44. Only five-second preview stills were available from the [penalty compilation](https://www.youtube.com/watch?v=-fg8VMmzzU0). No reference media included. Phone review pending.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_REVERSE_SHOT=1 TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -i docs/captures/ME44.mp4 -framerate 15 -start_number 159 -i Logs/ME43/%03d.png -filter_complex "[0:v]trim=start_frame=27:end_frame=84,setpts=PTS-STARTPTS,crop=780:840:780:0[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill[out]" -map "[out]" -frames:v 57 -r 15 -g 5 -crf 16 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME45-review.mp4
ffmpeg -v error -xerror -i Logs/ME45-review.mp4 -f null -
```

# ME-44 · Shooting elbow stability

[Frame review](ME44.html) · [MP4](captures/ME44.mp4) · Seed 872101. Select At plant, then advance three frames to contact.

Assets/_Project/Presentation/UI/MatchMotion.cs puts elbow flexion on local X during the strike. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks both elbows on left and right foot finishes, penalties and free kicks for sideways rotation and jumps from −20 through contact. Maximum deviation between upper and lower arm X axes in the penalty trace fell from 71.4° to under 0.01°. This measures rig alignment, not an anatomical angle. Running, pass, goal and keeper samples matched ME-43. Rechecked both linked ME-42 reference clips locally with FFmpeg. No footage bundled.

Unity compilation, validation and capture passed. EditMode 570 passed and 1 skipped. PlayMode 34 passed and 7 skipped. Python checks passed. Inspected frames and checked review navigation with mocked video controls. No phone build or device check.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_REVERSE_SHOT=1 TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture && scripts/unity.sh Compile && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -framerate 30 -start_number 132 -i Logs/ME41/%03d.png -framerate 30 -start_number 132 -i Logs/ME43/%03d.png -filter_complex "[0:v]crop=780:840:0:420[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill,setpts=2*PTS[out]" -map "[out]" -frames:v 138 -r 15 -g 12 -crf 17 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME44-review.mp4
ffmpeg -v error -xerror -i Logs/ME44-review.mp4 -f null -
```

# ME-43 · Shooting rhythm

[Review both angles](ME43.html) · [Half-speed MP4](captures/ME43.mp4) · Seed 872101

Assets/_Project/Presentation/UI/MatchMotion.cs grounds the setup step and staggers the shoulder, elbow and hand through the final stride. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks both feet for crossover and push-off stability and adds a second capture camera.

Compared with ME-42, maximum penalty rear ankle travel relative to the ball from tick −28 through −23 fell from 69.64 to 3.50 mm. The final stride measured 1.50 m in open play and 1.64 m on penalties. Support ankle drift stayed at 1.58 mm over ticks −6 to 0. Keeper, pass, celebration and running traces matched. No phone verification or APK build.

Validation, compilation, capture and Python checks passed. EditMode 570 passed, 1 skipped. PlayMode 34 passed, 7 skipped. Decoded 138 frames at 15 fps. Reproduce with a fresh output path.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_REVERSE_SHOT=1 TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -framerate 30 -start_number 132 -i Logs/ME41/%03d.png -framerate 30 -start_number 132 -i Logs/ME43/%03d.png -filter_complex "[0:v]crop=780:840:0:420[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill,setpts=2*PTS[out]" -map "[out]" -frames:v 138 -r 15 -g 12 -crf 17 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME43-review.mp4
ffmpeg -v error -xerror -i Logs/ME43-review.mp4 -f null -
```

# ME-42 · Final shooting stride

[Compare](ME42.html) · [Half-speed MP4](captures/ME42.mp4) · Unity 6000.7.1f1 · Seed 872101

Assets/_Project/Presentation/UI/MatchMotion.cs lengthens the last step, rolls the rear boot off the turf and opens the opposite arm before planting. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks the step, wrist position, toe height and plant stability on both feet in Finish, Penalty and FreeKick. Compared with 75bec6e. The distance between rear ankle at tick −20 and support ankle at −6 in the ball-relative trace rose from 1.10 to 1.51 m for Finish and 1.25 to 1.66 m for Penalty. Maximum support ankle displacement from contact over ticks −6 to 0 stayed at 1.58 mm. Keeper, pass, celebration and running samples matched the previous export exactly.

Studied silent match footage locally using FFmpeg, including [Lincoln at 1.8–2.2 s](https://commons.wikimedia.org/wiki/File:Lincoln-Penalty_kick_out.ogv) and [Saša Viciknez at 3.5–4.4 s](https://commons.wikimedia.org/wiki/File:Sa%C5%A1a_Viciknez_scoring_a_goal.ogv). Distance and framing limit arm detail. No reference footage included in the game or comparison.

Passed Unity validation, compilation, MatchCapture, 570 EditMode and 34 PlayMode tests. Standard runs skipped one and seven respectively. Python checks passed. FFmpeg decoded all 138 comparison frames. Checked button timing and speed with mock video controls in Node. VERIFY hardware playback, fast releases and close pressure. No APK. Reproduce using a new output path.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -i docs/captures/ME41.mp4 -framerate 30 -start_number 132 -i Logs/ME41/%03d.png -filter_complex "[0:v]trim=start_frame=132:end_frame=270,setpts=PTS-STARTPTS,crop=780:840:0:420[a];[1:v]crop=780:840:0:420[b];[a][b]hstack=inputs=2:shortest=1,drawbox=x=778:y=0:w=4:h=840:c=0x50e3ce:t=fill,setpts=2*PTS[out]" -map "[out]" -frames:v 138 -r 15 -g 12 -crf 17 -pix_fmt yuv420p -c:v libx264 -movflags +faststart Logs/ME42-review.mp4
```

# ME-41 · Plant and dive

[Interactive Unity review](ME41.html) · [MP4](captures/ME41.mp4) · Seed 872101 · Unity 6000.7.1f1

Assets/_Project/Presentation/UI/{MatchMotion,EyeView}.cs adjusts the final approach, support leg, penalty arm and keeper movement. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks both shooting feet, the keeper’s dip, glove contact, take-off, lateral carry, ankle clearance and recovery. The high save first failed the dip check. Added height-dependent loading and retested. No changes to simulation, save data or the Blender study. Also updated Decisions, Playtest and the live backlog.

Compared the ME-40 trace from 3dcd251 to the new one. Maximum support ankle distance from its impact position relative to the stationary ball, ticks −6 to 0, fell from 82.38 to 1.58 mm in Finish and 111.84 to 1.58 mm in Penalty. Absolute lateral spine displacement from contact to tick 15 in the mid-height parry increased from 1.0 to 16.2 cm. Values apply to these fixtures only.

Passed validation and compilation, EditMode 570 passed and one skipped, PlayMode 34 passed and seven skipped, MatchCapture and EyeCapture each passed separately. Python checks passed. FFmpeg decoded 270 frames at 30 fps. Tested cue times, speed, restart and stepping with mock video controls in Node. Reproduce to a fresh output file.

```sh
python tests/reference.py
python tests/kai_head_test.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_FOOTWORK_MOVIE=1 TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/ME41/%03d.png -frames:v 270 -c:v libx264 -g 15 -crf 17 -pix_fmt yuv420p -movflags +faststart Logs/ME41-review.mp4 && ffprobe -v error -show_entries stream=duration,nb_frames,width,height Logs/ME41-review.mp4 && ffmpeg -v error -xerror -i Logs/ME41-review.mp4 -f null -
```

VERIFY device playback, reaction to angled rebounds and second saves. Keeper trajectories in this review are staged. No physical phone run or new APK.

# ME-40 · Football movement

[Loop clips](ME40.html) · [Reel](captures/ME40.mp4) · [Blender study](../ArtSource/Kai-Motion-ME40.blend) · [Unity contact](captures/ME40GloveContact.png) · [Landing](captures/ME40KeeperLanding.png)

Seed 872101. Assets/_Project/Presentation/UI/{MatchMotion,EyeView,MatchScreen}.cs changes support timing, heel return, arm counter-swing, approach translation, strike release, keeper positioning and the 12-move rotation. The old eight favourites retain their indices. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks distinct poses, mirrored saves, both gloves on a low catch, ankle height and recovery. It exports an optional 60 Hz joint trace for scripts/kai_motion.py. No simulation tuning, save schema or GDD changes.

Reference work sampled the owner-supplied Soccer pack takes 01, 09 and 12–17 in Blender. Timing and posture cues only for new gestures. No broadcast footage used. See [kick mechanics](https://pmc.ncbi.nlm.nih.gov/articles/PMC3786235/) and [keeper stance research](https://pubmed.ncbi.nlm.nih.gov/33344939/). Contact timing stays on the existing game clock. A first inspection found the gloves above a scoop and an ankle below ground. Those cases now pass, with both palm centres within 15 cm of the ball centre in the low fixture.

Unity 6000.7.1f1 passed Validate and Compile, 570 EditMode and 34 PlayMode tests, no failures. One and seven tests respectively skipped by the standard runs. Explicit MatchCapture and EyeCapture passed separately. Python reference, nine head tests, specifications and catalogue passed. Blender 5.3.1 reopened 12 bones, 973 samples and ten markers. FFmpeg decoded 325 frames at 20 fps. Checked local links and ten cue buttons, speed and restart using mock controls in Node. Reproduce on a clean output path.

```sh
python tests/reference.py
python tests/kai_head_test.py
python tests/verify_specs.py
python scripts/career_data.py
TOUCHLINE_RIG_STUDY=1 scripts/unity.sh MatchCapture
scripts/unity.sh EyeCapture
scripts/unity.sh Validate
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Studio-ME39G.blend --python-exit-code 1 -P scripts/kai_motion.py -- --movie
ffmpeg -nostdin -v error -n -framerate 20 -i Builds/Review/ME40/Frames/%04d.png -frames:v 325 -c:v libx264 -g 10 -crf 16 -pix_fmt yuv420p -movflags +faststart Builds/Review/ME40/review.mp4 && ffprobe -v error -show_entries stream=duration,nb_frames,width,height Builds/Review/ME40/review.mp4 && ffmpeg -v error -xerror -i Builds/Review/ME40/review.mp4 -f null -
```

VERIFY phone performance, sleeve and shoulder weights under raised arms, hands, cloth clearance, diving transitions and high shots. The Blender study is actor-relative and uses staged keeper paths. Its outfield kit is a stand-in for checking the skeleton. It is not the runtime mesh. The Unity screenshots use the existing mobile characters. No APK, physical device, or mobile browser validation. Next refine shoulder weights and create a mobile mesh budget before integrating the selected kit.

# ME-39G · Selected kit

[Front, side and back](ME39.html) · [Blender](../ArtSource/Kai-Studio-ME39G.blend). Retain the ME39 shirt and captain’s band with the longer, wider ME39F shorts. Prior sources preserved. Static studio pose, no replay seed. Next test sprint and kick clearance on the rig.

Repeat the ME-39F commands below with ME39G in the output path. Verify evaluated vertex positions, polygon indices and material slots with this command.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec Builds/Review/ME39G/Kai-Studio.blend --python-exit-code 1 -P scripts/kai_turntable.py --python-expr 'import bpy, os
def snapshot(name):
 o=bpy.data.objects[name].evaluated_get(bpy.context.evaluated_depsgraph_get())
 return [tuple(v.co) for v in o.data.vertices],[(tuple(p.vertices),p.material_index) for p in o.data.polygons]
current={name:snapshot(name) for name in ("No. 7 • top","Captain","No. 7 • shorts")}
for suffix,names in [("",["No. 7 • top","Captain"]),("F",["No. 7 • shorts"])]:
 bpy.ops.wm.open_mainfile(filepath=os.path.abspath("ArtSource/Kai-Studio-ME39"+suffix+".blend"),use_scripts=False)
 for name in names:
  assert snapshot(name)==current[name],name
  print("Exact match",name,len(current[name][0]))' -- --check-only
```

# ME-39F · Relaxed match kit

[Fit comparisons](ME39.html) · [Blender](../ArtSource/Kai-Studio-ME39F.blend). Preserve the earlier ME39 study below at de150a8. Scripts at c6fa8a8 target ME39F. The earlier movie and archive show the previous fit.

Wider sleeves, lower shirt hem, longer shorts and more space at the outer seams. Evaluated garment widths in 20 mm slices centred at 1.08 m and 0.74 m increased from 302 to 336 mm at the waist and 342 to 367 mm across both legs. Checked front, side and back in the static pose. No simulation seed needed. Sprint and kick clearance remain unverified.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Base-ME38.blend --python-exit-code 1 -P scripts/kai_study.py -- --review
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec Builds/Review/ME39F/Kai-Studio.blend --python-exit-code 1 -P scripts/kai_turntable.py -- --check-only
python tests/reference.py
python tests/kai_head_test.py
python tests/verify_specs.py
python scripts/career_data.py
```

# ME-39 · Kai studio study · 30 December 2026

[Gallery](ME39.html) · [Portrait](captures/ME39Portrait.png) · [Profile](captures/ME39Profile.png) · [Kit](captures/ME39Kit.png) · [Clay](captures/ME39Clay.png)

Local feature/me-39-art-study. ArtSource/Kai-Studio-ME39.blend contains a script-authored character study using the existing ArtSource/Kai-Base-ME38.blend, with separate body and face shape keys, packed KaiSkin, layered swept hair, inset eyes and a Glasswater kit. The rendered body is the separate Kai • finished surface object. Select it for direct sculpting. To edit the control cage, isolate the wireframe parent and use Object Data Properties → Shape Keys. The values are saved at 1. The original geometry remains at the basis. The detailed surface, hair, lids, trim and kit are fitted to the saved values. They do not follow slider changes. The neutral figure and clay captures use the sculpt keys before dressing.

scripts/kai_study.py generates the Blender study and ten current views in Builds/Review/ME39E. scripts/kai_turntable.py verifies the file and renders the camera orbit. docs/ME39.html references the ten docs/captures/ME39 PNG files and the Blender source. The gallery also includes earlier views of the front, profile, ear and back. Fifteen unique local links checked. Blender reopened the saved source with both shape controls and packed texture. The base body is connected with 8,789 quads and no detected non-adjacent intersections in the evaluated body. The first sleeve band fit missed the cloth surface. The final band uses the sleeve topology.

The lower hairline and rounded cranial vault lower the highest skull vertex by about 27 mm from the base. The ear refit uses the existing seven loops. The anterior rim merges progressively into the temple and cheek. The previous outline is visible in the [ear comparison](ME39.html). The first attempt intersected near the rim. Final [inner ear details](captures/ME39Ear.png) use continuous displacement on the evaluated surface. Both body versions passed the non-adjacent face check. This test excludes hair, clothing and eyes. The lean build reduces the span across the upper arms from 622 to 474 mm in the base pose, measured over vertices between 1.28 and 1.40 m high. This includes arm position. The shirt has extra space in the sleeves and waist and a dropped hem. [Earlier rear view](captures/ME39EarlierBack.png) · [Revised](captures/ME39Back.png) · [Earlier profile](captures/ME39EarlierProfile.png) · [Revised](captures/ME39Profile.png).

VERIFY art direction. The hair strands remain stylised, especially in profile. The skin uses a frontal projection and boots are simplified. Static Blender study only. No rig, mobile optimisation, animation tests, Unity changes or new APK. No replay seed required for the deterministic studio scene. Retain fixture seed 872101 for later match comparison. Next check the shoulder, hip and neck in a full sprint and strike. Reproduction uses fresh local review paths.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Base-ME38.blend --python-exit-code 1 -P scripts/kai_study.py -- --review
set -e
cp -n Builds/Review/ME39E/Kai-Studio.blend ArtSource/Kai-Studio-ME39.blend
cmp Builds/Review/ME39E/Kai-Studio.blend ArtSource/Kai-Studio-ME39.blend
for view in Front Profile Portrait Kit Side Back Clay ClaySide Figure Ear; do
  cp -n "Builds/Review/ME39E/$view.png" "docs/captures/ME39$view.png"
done
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Studio-ME39.blend --python-exit-code 1 -P scripts/kai_turntable.py -- --check-only
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Studio-ME39.blend --python-exit-code 1 --python-expr 'import bpy; k=bpy.context.view_layer.objects.active.data.shape_keys.key_blocks; z=lambda key:max(v.co.z for v in key.data); print("Crown delta mm",1000*(z(k[0])-z(k[1]))); width=lambda key:max(abs(v.co.x) for v in key.data if 1.28<v.co.z<1.4)*2000; print("Upper arm envelope mm",width(k[0]),width(k[2])); assert width(k[2])<width(k[0]); assert all(a.co==b.co for a,b in zip(k[0].data,k[1].data) if a.co.z<1.51); assert all(a.co==b.co for a,b in zip(k[0].data,k[2].data) if a.co.z>1.51)'
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec Builds/Review/ME39E/Kai-Studio.blend --python-exit-code 1 -P scripts/kai_turntable.py
(cd Builds/Review/ME39E && ffmpeg -nostdin -v error -n -framerate 18 -i Spin/%03d.png -frames:v 144 -c:v libx264 -crf 16 -pix_fmt yuv420p -movflags +faststart Kai.mp4 && ffprobe -v error -show_entries stream=nb_frames,width,height,duration Kai.mp4 && ffmpeg -nostdin -v error -xerror -i Kai.mp4 -f null -)
(cd Builds/Review/ME39E && zip -q ../Kai-Studio-ME39.zip Kai-Studio.blend Kai.mp4 Ear.png Front.png Portrait.png Profile.png Kit.png Side.png Back.png Figure.png Clay.png ClaySide.png && unzip -t ../Kai-Studio-ME39.zip | tail -1)
python tests/kai_head_test.py
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
```

# ME-38 · Standalone athlete base · 30 December 2026

Local feature/me-38-base-mesh. [Front](captures/ME38Front.png) · [Side](captures/ME38Side.png) · [Back](captures/ME38Back.png) · [Three-quarter](captures/ME38Quarter.png) · [Portrait](captures/ME38Portrait.png) · [Profile](captures/ME38Profile.png) · [Face cage](captures/ME38Cage.png) · [Body cage](captures/ME38BodyCage.png).

ArtSource/Kai-Base-ME38.blend contains an original procedural adult A-pose in metres, with separate eyes, a single connected body and a live subdivision modifier. The shorts are a material region. Feet are simplified for boots. scripts/athlete_base.py and scripts/figure_studio.py generate geometry and neutral views. The review archive Builds/Review/Kai-Base-ME38.zip contains the Blender file, the Y-up body-only quad OBJ and nine stills. No downloaded assets or existing game meshes were used.

Blender 5.3.1 reported 8,791 vertices and 8,789 quads on the body, one connected component, no non-manifold or inconsistently wound edges. Early checks detected collisions at the shoulders and fingers. Final BVH tests found no intersections between faces without shared vertices on the cage or level-two surface. This excludes eye objects and does not check rig deformation. tests/verify_athlete_blender.py reopened the file, checked the selections, eyes and subdivision, and compared every OBJ face and coordinate. ZIP integrity passed.

VERIFY anatomy and art direction. This is a script-built base for sculpting, not an artist-finished asset. No hair, UV unwrap, rig, facial controls or Unity integration. No runtime changes, Unity tests or APK. No random inputs or replay seed used in the studio views. Retain match seed 872101 for comparison after integration. Next review cheeks, jaw and nape from the side, then test shoulder, hip and knee deformation on a duplicate.

Run from the repo root using fresh review paths. Preserve the existing ArtSource file when iterating.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --disable-autoexec --python-exit-code 1 -P scripts/athlete_base.py -- --check-only
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --disable-autoexec --python-exit-code 1 -P scripts/athlete_base.py
set -e
cp -n Builds/Review/ME38/Kai-Base.blend ArtSource/Kai-Base-ME38.blend
cmp Builds/Review/ME38/Kai-Base.blend ArtSource/Kai-Base-ME38.blend
for view in Front Side Back Quarter Face Profile Portrait Cage BodyCage; do
  cp -n "Builds/Review/ME38/$view.png" "docs/captures/ME38$view.png"
done
/Applications/Blender.app/Contents/MacOS/Blender -b --disable-autoexec ArtSource/Kai-Base-ME38.blend --python-exit-code 1 -P tests/verify_athlete_blender.py
(cd Builds/Review/ME38 && zip -q ../Kai-Base-ME38.zip Kai-Base.blend Kai-Cage.obj *.png && unzip -t ../Kai-Base-ME38.zip | tail -1)
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
```

# ME-37 · Full figure review · 30 December 2026

Local feature/me-37-player-silhouette · [Review page](ME37.html) · [Route](Playtest.md#me-37--full-figure-review) · Replay seed 872101

[Front](captures/ME37Front.png) · [Side](captures/ME37KaiSide.png) · [Rear](captures/ME37Back07.png) · [Run](captures/ME37Run.png) · [Portrait](captures/ME37Face.png) · [Profile](captures/ME37Profile.png)

scripts/player_form.py and scripts/blender_winger.py adjust posture, shoulders, arm carriage, kit fit, legs, head placement and hair silhouette. scripts/kai_head.py softens the cheek and nose. Assets/_Project/Presentation/Resources/Stadium.shader adjusts the shirt and hair response to light. Rebuilt Glasswater07, Sleeves07, Drill07, Street07 and Varsity07 under Assets/_Project/Art/Resources/Match. All use the same No. 7 base. Gameplay, animations, saved identities, squad and story meshes are unchanged. The shader changes may also affect characters using the same material tags.

The first capture exposed a scalp gap, waist clipping and corrupted UI text. Adjusted the underlay and garment fit. Final sampled frames showed continuous coverage and readable labels. Intermittent capture text corruption remains unexplained. The procedural model still has simplified ears, distinct hair strips and visible sleeve joins. Next check motion and side views on physical hardware before expanding to the squad. No physical phone or iOS verification.

tests/kai_head_test.py passed nine tests. Compilation, validation and MatchCapture passed. EditMode passed 570 with one skipped, PlayMode passed 34 with seven skipped. Reopened Builds/Art/Players34/Kai-ME37.blend with an armature and 14 neutral shape controls. Home export 27,138 vertices, 47,144 triangles. Builds/Review/Touchline-ME37-Kai.mp4 decoded at 780 × 1688, 804 frames, 26.8 seconds. Android ARM64 APK 136,748,197 bytes with verified v2 signature and SHA-256 b6f048b91c6589ac981d7277e9d74e8ed6c12241428a63998e57f02543ba2ffd. Verified the [portrait](captures/ME37Kai.png) and [running pose](captures/ME37AndroidRun.png) after installing and saving Kai offline on an API 35 emulator. Local zsh commands assume fresh output filenames and a 1080 × 2400 AVD.

```sh
set -e
python tests/kai_head_test.py
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only --clay > Logs/ME37-clay.log 2>&1 && cp Builds/Art/Players34/Clay*.png Logs/
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME37-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME37-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players34/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
TOUCHLINE_MOTION_MOVIE=1 TOUCHLINE_FACE_MOVIE=1 scripts/unity.sh MatchCapture
for check in Compile Validate EditMode PlayMode; do scripts/unity.sh "$check"; done
/Applications/Blender.app/Contents/MacOS/Blender -b Builds/Art/Players34/Kai-ME37.blend --python-exit-code 1 --python-expr 'import bpy; m=bpy.data.objects["Winger"]; keys=m.data.shape_keys.key_blocks; assert len(keys)==15 and not any(k.value for k in keys); print(len(m.data.vertices),len(keys),m.parent.type)'
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME37-Kai.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/ME29Stride/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFace.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiProfile.png -loop 1 -framerate 30 -t 1.6 -i Logs/Kit07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiSide.png -loop 1 -framerate 30 -t 1.6 -i Logs/Back07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFocus.png -filter_complex '[5:v][6:v][7:v][1:v][0:v][3:v][4:v][8:v][2:v]concat=n=9:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME37-Kai-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME37-Kai-arm64.apk && shasum -a 256 Touchline-Legacy-ME37-Kai-arm64.apk | tee Touchline-Legacy-ME37-Kai-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME37-Kai-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME37-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
set -e
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME37-Kai-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME37Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME37Android.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 540 2155 540 2155 230; sleep 3; input swipe 540 2285 540 2285 230; sleep 3'
device exec-out screencap -p > Logs/ME37Edit.png
device shell 'input swipe 890 2285 890 2285 230; sleep 4'
device exec-out screencap -p > Logs/ME37Kai.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME37AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
```

# ME-36 · No. 7 portrait and eyelids · 30 December 2026

Local feature/me-36-portrait-sculpt · [Review route](Playtest.md#me-36--kai-geometry-review) · Fixture seed 872101

[Previous](captures/ME35Face.png) · [Portrait](captures/ME36Face.png) · [Profile](captures/ME36Profile.png) · [Focus](captures/ME36Focus.png) · [Smile](captures/ME36Smile.png) · [Blink](captures/ME36FaceBlink.png) · [Wink](captures/ME36FaceWink.png) · [Kit](captures/ME36Front.png) · [Run](captures/ME36Run.png)

Blender neutral views · [Front](captures/ME36ClayFront.png) · [Three-quarter](captures/ME36ClayThreeQuarter.png) · [Side](captures/ME36ClaySide.png)

The Blender model is generated from authored geometry in scripts/kai_head.py and scripts/blender_winger.py. This is a procedural sculpt, not a hand-sculpted likeness. Reshaped facial planes, lips, nose, hair guides, ears and neck. Upper and lower lid loops surround separate curved eye patches. The original blink leaked the iris and stretched the brow. The corrected version spreads the moving lid over the eye and retracts the cornea during closure. Early clay renders had combined shape keys. The final inspection scene explicitly zeros them. Assets/_Project/Presentation/Resources/Stadium.shader uses two face colour channels for the lashes and corneal highlight. Updated Glasswater07, Street07, Varsity07, Drill07 and Sleeves07 under Assets/_Project/Art/Resources/Match. The home model has 26,765 vertices and 46,472 triangles before import. The shared No. 7 base affects custom looks. Squad, story, save codes and gameplay are unchanged.

Six tests passed in tests/kai_head_test.py including aperture coverage and lid closure. Reopened Builds/Art/Players34/Kai-ME36.blend with the armature and all 14 neutral controls. Unity compilation, validation and MatchCapture passed. EditMode 570 passed, one skipped. PlayMode 34 passed, seven skipped. Builds/Review/Touchline-ME36-Kai.mp4 decoded successfully, 522 frames at 780 × 1688. A preliminary Unity capture had missing button labels. The final sampled views have readable text.

The development APK is 133,661,726 bytes. SHA-256 ce983adb2eddf5be93f77bbe9a22b1e45ef6ba49ca7b5a88cff06e49a3173cec and v2 signature verified. Offline emulator install, launch and preset save passed. [Android portrait](captures/ME36Kai.png) · [Run](captures/ME36AndroidRun.png). No Unity or AndroidRuntime errors were printed in the filtered log. Physical hardware and iOS remain unverified. Eye direction is fixed. The hair reads in broad strips and the open mouth still uses a dark seam. Next review side hair and facial proportions against the concept before expanding to other players. Commands assume fresh local output names and the same 1080 × 2400 AVD.

```sh
set -e
python tests/kai_head_test.py
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only --clay > Logs/ME36-clay.log 2>&1 && cp Builds/Art/Players34/Clay*.png Logs/
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME36-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME36-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players34/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
TOUCHLINE_FACE_MOVIE=1 scripts/unity.sh MatchCapture
for check in Compile Validate EditMode PlayMode; do scripts/unity.sh "$check"; done
/Applications/Blender.app/Contents/MacOS/Blender -b Builds/Art/Players34/Kai-ME36.blend --python-exit-code 1 --python-expr 'import bpy; m=bpy.data.objects["Winger"]; keys=m.data.shape_keys.key_blocks; assert len(keys)==15 and not any(k.value for k in keys); print(len(m.data.vertices),len(keys),m.parent.type)'
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME36-Kai.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.8 -i Logs/KaiFace.png -loop 1 -framerate 30 -t 1.8 -i Logs/KaiFocus.png -loop 1 -framerate 30 -t 1.8 -i Logs/KaiProfile.png -loop 1 -framerate 30 -t 1.8 -i Logs/Kit07.png -loop 1 -framerate 30 -t 1.8 -i Logs/Run07.png -filter_complex '[1:v][2:v][3:v][4:v][5:v][0:v]concat=n=6:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 16 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME36-Kai-Head-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME36-Kai-Head-arm64.apk && shasum -a 256 Touchline-Legacy-ME36-Kai-Head-arm64.apk | tee Touchline-Legacy-ME36-Kai-Head-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME36-Kai-Head-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME36-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
set -e
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME36-Kai-Head-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME36Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME36Android.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 540 2155 540 2155 230; sleep 3; input swipe 540 2285 540 2285 230; sleep 3'
device exec-out screencap -p > Logs/ME36Edit.png
device shell 'input swipe 890 2285 890 2285 230; sleep 4'
device exec-out screencap -p > Logs/ME36Kai.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME36AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
```

# ME-35 · No. 7 facial proportions · 30 December 2026

Local feature/me-35-face-proportions. Visual review pending. Replay seed 872101. [Prior face](captures/ME34Face.png) · [New face](captures/ME35Face.png) · [Profile](captures/ME35Profile.png) · [Focus](captures/ME35Focus.png) · [Smile](captures/ME35Smile.png) · [Full kit](captures/ME35Front.png) · [Run](captures/ME35Run.png)

In scripts/kai_head.py the jaw now narrows progressively below the cheek even when fully widened. Reduced the brow and cheek ridges and shortened the chin. In scripts/blender_winger.py reduced skull size around eye height, lifted the rear jaw and extended the neck into the skull. Updated the Glasswater07, Drill07, Sleeves07, Street07 and Varsity07 exports in Assets/_Project/Art/Resources/Match. This changes the common base for all No. 7 looks. The rig, texture, camera, save codes, teammates and story models are unchanged. tests/kai_head_test.py guards the taper across both extremes of the jaw slider.

Review in Training Ground → Play 11 v 11 → Player Studio → No. 7 → Edit look → Kai 07. Compare at portrait and full-kit distances. Hair clumps and texture-based eyes still limit realism. Next compare an artist-sculpted head using the same lighting before rolling out to teammates. No new APK or device check for this visual iteration.

Unity compilation, validation, MatchCapture and four geometry checks passed. EditMode 570 passed and one skipped. PlayMode 34 passed and seven skipped.

```sh
set -e
python tests/kai_head_test.py
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME35-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME35-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players34/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
scripts/unity.sh MatchCapture
for check in Compile Validate EditMode PlayMode; do scripts/unity.sh "$check"; done
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
```

# ME-34 · Kai head and expressions · 30 December 2026

Local feature/me-34-kai-head · [Review route](Playtest.md#me-34--kai-face-review) · Match fixture seed 872101

[Previous](captures/ME33Face.png) · [Portrait](captures/ME34Face.png) · [Profile](captures/ME34Profile.png) · [Focus](captures/ME34Focus.png) · [Smile](captures/ME34Smile.png) · [Kit](captures/ME34Front.png) · [Run](captures/ME34Run.png)

The full No. 7 model uses authored cross-sections in scripts/kai_head.py and layered hair cards in scripts/blender_winger.py. A rear cap covers the scalp gap found during profile review. The home export has 26,167 vertices and 45,464 triangles before Unity import. Rebuilt Glasswater07, Sleeves07, Street07, Varsity07 and Drill07 in Assets/_Project/Art/Resources/Match with the existing rig and asset identities. This applies to custom looks using that base head. Squad and story assets remain separate.

Under Assets/_Project/Presentation, UI/AppearanceStudio.cs and UI/EyeView.cs bind Resources/KaiSkin.png to Resources/Stadium.shader. The texture was generated for Kai using OpenAI image generation. The shader blends toward saved skin colour along the jaw and temples. The iris is textured and does not track independently. Check extreme expressions, hair edges and complexion variations on a phone. Next review neck and shoulder anatomy and lighting alongside the new face. Art approval, performance on physical devices and iOS remain open.

Unity compilation and validation passed. EditMode 570 passed, 1 skipped. PlayMode 34 passed, 7 skipped. MatchCapture checks material binding in Assets/_Project/Tests/PlayMode/FixtureTests.cs. EyeCapture, MatchCapture and MatchdayCapture passed separately. An earlier Tunnel12 button coverage reading of 0.01139 fell below 0.012. The unchanged rerun and final run passed. Earlier capture text corruption did not appear in sampled final frames. No test thresholds changed. Three tests in tests/kai_head_test.py passed. Local review film Builds/Review/Touchline-ME34-Kai-Head.mp4 decoded successfully at 780 × 1688, 804 frames, 26.8 seconds.

Android ARM64 development APK 132,352,454 bytes, SHA-256 d59a7f78ab3cbcc95386b2c2cb53369a53dd1e52074248f4b45e3b0dce5c5e2a. Checksum and v2 signature verified. Installed and launched offline on a temporary API 35 emulator. Selected Kai and saved the look. [Android portrait](captures/ME34Kai.png) · [Running](captures/ME34AndroidRun.png). No Unity or AndroidRuntime errors in the filtered log. Local zsh commands below assume fresh output paths and the same 1080 × 2400 emulator layout.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
python tests/kai_head_test.py
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME34-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME34-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players34/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre34-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_REPLAY_MOVIE=1 TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME34-Kai-Head.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/ME29Stride/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFace.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiProfile.png -loop 1 -framerate 30 -t 1.6 -i Logs/Kit07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiSide.png -loop 1 -framerate 30 -t 1.6 -i Logs/Back07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFocus.png -filter_complex '[3:v][8:v][4:v][5:v][6:v][7:v][1:v][0:v][2:v]concat=n=9:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME34-Kai-Head-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME34-Kai-Head-arm64.apk && shasum -a 256 Touchline-Legacy-ME34-Kai-Head-arm64.apk | tee Touchline-Legacy-ME34-Kai-Head-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME34-Kai-Head-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME34-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME34-Kai-Head-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME34Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME34Android.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 540 2155 540 2155 230; sleep 3; input swipe 540 2285 540 2285 230; sleep 3'
device exec-out screencap -p > Logs/ME34Edit.png
device shell 'input swipe 890 2285 890 2285 230; sleep 4'
device exec-out screencap -p > Logs/ME34Kai.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME34AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-33 · Kai facial sculpt · 30 December 2026

Local feature/me-33-kai-sculpt. [Review route](Playtest.md#me-33--kai-close-up-review) · [ME-32](captures/ME32Face.png) · [New face](captures/ME33Face.png) · [Focus](captures/ME33Focus.png) · [Profile](captures/ME33Profile.png) · [Full kit](captures/ME33Front.png) · [Run](captures/ME33Run.png). Match fixture seed 872101. The goal remains a semi-realistic interpretation of the approved Kai concept with GDD §15 stylised shading. Hair still has visible clumps, the skin is smoother than the concept and the eyelids use fitted patches. No other squad character was remodelled.

Changed scripts/blender_winger.py and Assets/_Project/Art/Resources/Match/{Glasswater07,Sleeves07,Street07,Varsity07,Drill07}.fbx. Revised the skull, eye sockets and lids, lips, jaw, ears, neck, shoulders and hair geometry. Assets/_Project/Presentation/Resources/Stadium.shader uses bind-space skin and strand shading. Assets/_Project/Tests/PlayMode/FixtureTests.cs verifies the preset retains its identity while the brow animation engages and releases. Updated docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME33*.png. Source art, simulation, saves and importer metadata unchanged.

Reference, spec and career checks passed. Blender exported five outfits. The home model has 26,288 vertices and 47,180 triangles before import. Resolved visible hairline banding during iteration. Unity compiled and validated. EditMode 570 passed, 1 skipped. PlayMode 34 passed, 7 skipped. EyeCapture, MatchCapture and MatchdayCapture passed separately. Reviewed samples and decoded the 804-frame, 26.8 s local video. The last expression sequence uses the original palette. Android arm64 development build, signature and checksum passed. Installed offline on the API 35 emulator and reviewed [Kai](captures/ME33Kai.png) and [running](captures/ME33AndroidRun.png). No Unity or AndroidRuntime errors in the filtered log. APK size 133,905,442 bytes, up 4,019,336 bytes from ME-32. Physical Android, sustained performance, iOS and exhaustive customisation combinations remain unverified. Next review the head against the concept and profile asset memory and size before broader use.

Run in zsh from the repository root. Use fresh filenames for another video encode and APK export. Emulator taps assume the isolated 1080×2400 AVD.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME33-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME33-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players33/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre33-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_REPLAY_MOVIE=1 TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME33-Kai-Sculpt.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/ME29Stride/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFace.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiProfile.png -loop 1 -framerate 30 -t 1.6 -i Logs/Kit07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiSide.png -loop 1 -framerate 30 -t 1.6 -i Logs/Back07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFocus.png -filter_complex '[3:v][8:v][4:v][5:v][6:v][7:v][1:v][0:v][2:v]concat=n=9:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk && shasum -a 256 Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk | tee Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME33-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME33-Kai-Sculpt-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME33Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME33Android.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 540 2155 540 2155 230; sleep 3; input swipe 540 2285 540 2285 230; sleep 3'
device exec-out screencap -p > Logs/ME33Edit.png
device shell 'input swipe 890 2285 890 2285 230; sleep 4'
device exec-out screencap -p > Logs/ME33Kai.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME33AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-32 · Kai Tan model review · 30 December 2026

Local feature/me-32-kai. [Review instructions](Playtest.md#me-32--kai-tan-model-review) · [Before](captures/ME32Before.png) · [Kai](captures/ME32Face.png) · [Profile](captures/ME32Profile.png) · [Front](captures/ME32Front.png) · [Side](captures/ME32Side.png) · [Rear](captures/ME32Back.png) · [Running](captures/ME32Run.png). Match fixture seed 872101. Compare with the approved artwork in Builds/Review/Kai-Tan-07-Concept-01.png on this machine. The source artwork has not been edited. This is a stylised approximation. Hair mass, facial shading and fabric detail still differ from the illustration.

Changed scripts/blender_winger.py and Assets/_Project/Art/Resources/Match/{Glasswater07,Sleeves07,Street07,Varsity07,Drill07}.fbx. The home mesh has 29,164 vertices and 52,176 triangles before import, up from 41,516 triangles. Preserved the rig, blend shape names and .meta files. Under Assets/_Project/Presentation/UI, FootballerLook.cs, AppearanceStudio.cs, MatchScreen.cs and Foundation.uss expose an optional Kai 07 preset using existing Brown and Honey indices. EyeView.cs adjusts the studio pose and camera. Assets/_Project/Tests/PlayMode/FixtureTests.cs checks preset persistence and captures the turnaround. Updated docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME32*.png.

Blender exported five outfits. Unity compiled and validated. EditMode 570 passed, 1 skipped. PlayMode 34 passed, 7 skipped. After the last lower-lip adjustment the first EyeCapture rerun failed to detect the Shoot label. An unchanged retry passed and the label was visible on inspection. Root cause unconfirmed. MatchCapture, MatchdayCapture, validation, reference, specs and career checks passed. Reviewed sample frames and decoded all 756 frames of the 25.2 s video. The expressions section uses the original palette. Verified Android development APK checksum and signature. Installed offline on the API 35 emulator, selected [Kai 07](captures/ME32Edit.png), saved the [portrait](captures/ME32Kai.png) and checked [running](captures/ME32AndroidRun.png). No Unity or AndroidRuntime errors in the filtered log.

The development APK is 129,886,106 bytes, up 24,641,344 bytes over ME-31. Physical Android performance, iOS, every outfit and all custom combinations remain unverified. Next compare the silhouette with the target on a phone and profile mesh and blend shape storage before extending the style.

Commands run from the project root in zsh. Use fresh output filenames when repeating the video and APK exports. The emulator taps assume the temporary 1080×2400 AVD.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME32-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME32-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players32/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre32-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_REPLAY_MOVIE=1 TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME32-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME32-$name.log"
done
set -e
for name in Glasswater07 Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players32/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
scripts/unity.sh Compile && scripts/unity.sh EyeCapture && TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && scripts/unity.sh MatchdayCapture && scripts/unity.sh Validate
scripts/unity.sh EyeCapture && TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && scripts/unity.sh MatchdayCapture && scripts/unity.sh Validate
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME32-Kai.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/ME29Stride/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiFace.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiProfile.png -loop 1 -framerate 30 -t 1.6 -i Logs/Kit07.png -loop 1 -framerate 30 -t 1.6 -i Logs/KaiSide.png -loop 1 -framerate 30 -t 1.6 -i Logs/Back07.png -filter_complex '[3:v][4:v][5:v][6:v][7:v][1:v][0:v][2:v]concat=n=8:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME32-Kai-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME32-Kai-arm64.apk && shasum -a 256 Touchline-Legacy-ME32-Kai-arm64.apk | tee Touchline-Legacy-ME32-Kai-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME32-Kai-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME32-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME32-Kai-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME32Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME32Android.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 540 2155 540 2155 230; sleep 3; input swipe 540 2285 540 2285 230; sleep 3'
device exec-out screencap -p > Logs/ME32Edit.png
device shell 'input swipe 890 2285 890 2285 230; sleep 4'
device exec-out screencap -p > Logs/ME32Kai.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME32AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-31 · Match presentation · 30 December 2026

Local feature/me-31-match-presentation. [Review route](Playtest.md#me-31--match-presentation) · [Before](captures/ME31Before.png) · [Pitch](captures/ME31Pitch.png) · [Standing challenge](captures/ME31Tackle.png) · [Goal replay](captures/ME31Replay.png). Seed 872101, Escape, Press and second-half goal fixture. Kept the GDD cel shading, match simulation, controls and replay state unchanged.

Changed Assets/_Project/Presentation/UI/EyeView.cs for gradual wing framing and a separate arcing replay shot. Presentation/UI/MatchMotion.cs separates tackle reach from recovery and eases the opponent back into balance. Presentation/Resources/Stadium.shader draws scattered grass tufts, roof support shadows and stand depth. Tests/PlayMode/FixtureTests.cs checks a two-centimetre crossing on both wings for position, angle, lens and unchanged replay state. Documentation includes docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME31*.png.

Reference, specification and career checks passed. Unity compiled and validated. EditMode 570 passed and 1 skipped. PlayMode 34 passed and 7 skipped. EyeCapture, MatchCapture and MatchdayCapture passed separately and again after varying tuft positions. Reviewed samples and verified all 418 frames of the 13.93 s local video decode, including stills for the tunnel and two duels. Android arm64 APK built and verified by signature and checksum. Installed and launched offline on the API 35 emulator and opened [Finishing](captures/ME31Android.png). No Unity or AndroidRuntime errors in the filtered log. No physical device, sustained frame rate or iOS checks. Next measure a full match on hardware and review extreme-angle goals and wing tracking.

Commands run from the project root in zsh. The emulator taps use the temporary 1080×2400 AVD. Choose fresh output filenames when repeating the video and APK exports.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre31-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_REPLAY_MOVIE=1 TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
scripts/unity.sh Compile && scripts/unity.sh EyeCapture && TOUCHLINE_REPLAY_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && scripts/unity.sh MatchdayCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME31-Match-Presentation.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/ME15Film/%03d.png -loop 1 -framerate 30 -t 1.4 -i Logs/DuelTackle.png -loop 1 -framerate 30 -t 1.4 -i Logs/ShoulderDuel.png -loop 1 -framerate 30 -t 1.4 -i Logs/MatchdayTunnel49.png -filter_complex '[4:v][0:v][2:v][3:v][1:v]concat=n=5:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME31-Match-Presentation-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME31-Match-Presentation-arm64.apk && shasum -a 256 Touchline-Legacy-ME31-Match-Presentation-arm64.apk | tee Touchline-Legacy-ME31-Match-Presentation-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME31-Match-Presentation-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME31-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME31-Match-Presentation-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME31Live.png
device shell 'input swipe 920 500 920 500 230; sleep 3; input swipe 282 1870 282 1870 230; sleep 3'
device exec-out screencap -p > Logs/ME31Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-30 · Player detail and contact · 30 December 2026

Local feature/me-30-player-detail. [Review route](Playtest.md#me-30--player-detail-and-contact) · [ME-29 portrait](captures/ME30Before.png) · [Current portrait](captures/ME30Face.png) · [Shoulder duel](captures/ME30Duel.png) · [Half-time](captures/ME30Half.png). Escape and matchday seed 872101. The goal is more natural detail within GDD §15 cel shading. Retained customisation, saved identities, original reference fixtures and simulation rules.

Changed scripts/blender_winger.py and Assets/_Project/Art/Resources/Match/{Glasswater07,SquadHead,Sleeves07,Street07,Varsity07,Drill07}.fbx for cheek, lip and jaw definition, fluted hair locks and relaxed finger poses on full bodies. Under Assets/_Project, Presentation/Resources/Stadium.shader updates crowd and banner shading, Presentation/UI/MatchMotion.cs applies a paired brace and Tests/PlayMode/FixtureTests.cs checks that adding a second marker leaves the carrier's torso rotation unchanged. Updated docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME30*.png.

Reference tests, career data, specification and Git checks passed. Blender exported six models. Unity compiled and validated. EditMode 570 passed and 1 skipped. PlayMode 34 passed and 7 skipped. EyeCapture, MatchCapture and MatchdayCapture passed separately. Recompiled and reran MatchCapture with the additional contact assertion. Inspected sample frames and decoded all 804 frames of the 26.8 s review video, including stills of the duels. Android arm64 development APK built, signature and checksum verified. Installed and launched offline on the API 35 emulator. [Android portrait](captures/ME30Android.png) · [Running pose](captures/ME30AndroidRun.png). No Unity or AndroidRuntime errors in the filtered log. Physical devices and iOS unverified. Fingers have a fixed curl. Contact is a visual pose and does not prevent all limb overlap. Next profile a full match on a phone and review close shielding from multiple angles.

Commands run from the repository root in zsh. The input sequence uses a temporary 1080×2400 emulator. The extra studio captures dismiss Android's immersive tutorial when present. Use fresh filenames for another encode and APK.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME30-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME30-$name.log"
done
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players30/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre30-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
scripts/unity.sh Compile && scripts/unity.sh MatchCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME30-Player-Detail.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayAwayBreak49.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player04.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player09.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayTunnel49.png -framerate 30 -i Logs/ME29Stride/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/ShoulderDuel.png -loop 1 -framerate 30 -t 1.6 -i Logs/ME17Shoulder.png -filter_complex '[2:v][4:v][3:v][5:v][6:v][7:v][8:v][0:v][1:v]concat=n=9:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME30-Player-Detail-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME30-Player-Detail-arm64.apk && shasum -a 256 Touchline-Legacy-ME30-Player-Detail-arm64.apk | tee Touchline-Legacy-ME30-Player-Detail-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME30-Player-Detail-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME30-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME30-Player-Detail-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME30Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME30Android.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME30AndroidRun.png
device shell 'input tap 920 500; sleep 2'
device exec-out screencap -p > Logs/ME30AndroidRun.png
device shell 'input swipe 540 1995 540 1995 230; sleep 2; input swipe 880 1995 880 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME30Android.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME30AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-29 · Player motion and fabric · 30 December 2026

Local feature/me-29-player-movement. [Review route](Playtest.md#me-29--player-motion-review) · [Before](captures/ME29Before.png) · [Run](captures/ME29Run.png) · [Kit](captures/ME29Kit.png) · [Strike](captures/ME29Contact.png) · [Half-time](captures/ME29Half.png). Matchday replay seed 872101, Malaysia, first offer. Retain stylised shading and saved identities. Motion changes are visual only. The studio uses 84 mm per tick for the running preview.

Changed scripts/blender_winger.py and Assets/_Project/Art/Resources/Match/{Glasswater07,SquadHead,Drill07,Sleeves07,Street07,Varsity07}.fbx. The full bodies have revised limb contours and skin weights. SquadHead was regenerated with the batch. Under Assets/_Project, Presentation/Resources/Stadium.shader filters the jersey print, Presentation/UI/{EyeView,MatchMotion}.cs share the direction-aware running pose and Tests/PlayMode/FixtureTests.cs checks the shirt UV channel and ankle travel over 120 ticks. Updated docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME29*.png.

Reference, specification and career checks passed. Blender exported six models. Unity compiled and validated. EditMode 570 passed, 1 skipped. PlayMode 34 passed, 7 skipped. EyeCapture, MatchCapture and MatchdayCapture passed separately. Fixed an initial test variable collision and replaced a failed CPU read of the non-readable mesh with a vertex attribute check. No importer changes. Reviewed sampled frames and decoded all 708 frames of the 23.6 s local review video. Android arm64 build, checksum and signature passed. Installed and opened offline on an API 35 emulator. Reviewed the [Android portrait](captures/ME29Android.png) and [running pose](captures/ME29AndroidRun.png). No Unity or AndroidRuntime errors in the filtered log. Physical Android and iOS unverified. Next check sustained performance and measure foot drift on rapid changes of direction. The studio ankle test measures vertical travel only.

Run from the repository root in zsh. The emulator route assumes the 1080×2400 test AVD and a fresh launch. Use a fresh review filename for another encode.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME29-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME29-$name.log"
done
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players29/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre29-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME29-Player-Motion.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayAwayBreak49.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player04.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player09.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayTunnel49.png -framerate 30 -i Logs/ME29Stride/%03d.png -filter_complex '[2:v][4:v][3:v][5:v][6:v][0:v][1:v]concat=n=7:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME29-Player-Motion-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME29-Player-Motion-arm64.apk && shasum -a 256 Touchline-Legacy-ME29-Player-Motion-arm64.apk | tee Touchline-Legacy-ME29-Player-Motion-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME29-Player-Motion-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME29-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME29-Player-Motion-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME29Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME29Android.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME29AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-28 · Football art · 30 December 2026

Local feature/me-28-football-art. [Player and match comparison](Playtest.md#me-28--football-art-review) · [Design choices](Decisions.md) · [No. 7](captures/ME28Face.png) · [Wide drill](captures/ME28Winger.png) · [Tunnel](captures/ME28Tunnel.png). Matchday seed 872101, Malaysia and first offer. Preserved the GDD cel shading, source art, appearance codes, importer metadata and simulation rules.

Changed scripts/blender_winger.py and Assets/_Project/Art/Resources/Match/{Glasswater07,SquadHead,Drill07,Sleeves07,Street07,Varsity07}.fbx for the new hairstyle curves and facial features. Under Assets/_Project, Presentation/Resources/Stadium.shader and Presentation/UI/{EyeView,FootballerLook,MatchPlayer,MatchMotion,MatchdaySequence}.cs update squad builds, ball rotation, off-ball gaze, team talk, kit panels, venue and shadows. Tests/PlayMode/FixtureTests.cs verifies the ball stays still through the approach and rotates after launch. Documentation includes docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME28*.png.

Blender 5.3.1 generated six models. The existing use_nodes deprecation warning was nonfatal. Unity compiled and validated. EditMode 570 passed with one explicit skipped. PlayMode 34 passed with seven explicit skipped. EyeCapture, MatchCapture and MatchdayCapture passed separately. The first wide drill render after the final shader edit had corrupt text despite a passing test. Reran EyeCapture unchanged and inspected both camera views with clean final text. The intermittent batch text issue remains open. Python reference before and after, spec links, career fixtures and diff checks passed. Verified decoding of a 21.6 s silent local MP4 with 648 frames at 30 fps. Four 1.6 s Unity stills precede motion and expression footage.

Android development build passed checksum and v2 verification, installed offline and displayed [One on one](captures/ME28Android.png) on a read-only API 35 emulator. Verify sustained performance and appearance consistency after substitutions on physical phones next. iOS, thermal load and frame time unverified. Stadium seating and shadows remain procedural.

### Verification commands

Use a clean checkout for regenerating runtime models. The copy step updates six tracked assets. Use fresh build and preview paths on subsequent runs. Emulator assumes a free port, a 1080 × 2400 screen and the full-screen prompt. Wait for each screen before continuing.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME28-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME28-$name.log"
done
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players28/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre28-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
scripts/unity.sh EyeCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME28-Football-Art.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayAwayBreak49.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player04.png -loop 1 -framerate 30 -t 1.6 -i Logs/Player09.png -loop 1 -framerate 30 -t 1.6 -i Logs/MatchdayTunnel49.png -filter_complex '[2:v][4:v][3:v][5:v][0:v][1:v]concat=n=6:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME28-Football-Art-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME28-Football-Art-arm64.apk && shasum -a 256 Touchline-Legacy-ME28-Football-Art-arm64.apk | tee Touchline-Legacy-ME28-Football-Art-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME28-Football-Art-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME28-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME28-Football-Art-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 14'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME28Live.png
device shell 'input swipe 280 1725 280 1725 240; sleep 3'
device exec-out screencap -p > Logs/ME28Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-27 · Semi-realistic footballers · 30 December 2026

Branch feature/me-27-player-art. [Before and after, controls and captures](Playtest.md#me-27--semi-realistic-players) · [Decisions](Decisions.md). Replay seed 872101. Preserved registrations, importer metadata, matching appearance channels, career saves and simulation rules. This changes the shared player models and movement while retaining the GDD cel shading. No new external art. The source Blender scenes and non-player story cast were left intact.

Changed scripts/blender_winger.py, Assets/_Project/Art/Resources/Match/{Glasswater07,SquadHead,Sleeves07,Drill07,Street07,Varsity07}.fbx and Assets/_Project/Presentation/{Resources/Stadium.shader,UI/EyeView.cs,UI/MatchMotion.cs,UI/MatchPlayer.cs}. Documentation includes docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME27*.png.

Blender 5.3.1 exported six files with a nonfatal Material.use_nodes deprecation notice. Corrected mouth occlusion, neck and shirt trim after viewing the first pass. Python reference before and after, catalogue, specs, Unity compilation and validation passed. EditMode 570 passed, one explicit skipped. PlayMode 34 passed, seven explicit skipped. EyeCapture, MatchdayCapture and MatchCapture passed separately. Two earlier MatchdayCapture runs failed caption checks and one early MatchCapture had corrupted text. The final rerun passed with unchanged assertions. The intermittent batch glyph problem remains open. Inspected sample stills including expressions, shirt detail, home and away teams, running and contact. Silent review video verified by decoding 456 frames at 30 fps (15.2 seconds), comprising 204 frames of match action and 252 frames in the player studio.

ARM64 APK checksum and v2 signature verified. Offline API 35 emulator launched the [portrait](captures/ME27Android.png) and [running preview](captures/ME27AndroidRun.png). Physical devices and iOS unverified. Next profile a full 11v11 match on a phone, with attention to sustained frame time and the more detailed squad head. Check hands and shirt intersections during fast turns.

### Reproduction

Run the model refresh only on a clean checkout. The copy step replaces generated runtime FBX files. Use fresh APK and video names for repeat runs. The emulator commands expect an unused port and 1080 × 2400 screen. Wait for each screen before tapping.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  case "$name" in
    Glasswater07) flags=() ;;
    SquadHead) flags=(--squad-head) ;;
    *) flags=(--outfit "$name") ;;
  esac
  /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --players-only "${flags[@]}" > "Logs/ME27-$name.log" 2>&1
  grep 'vertices.*triangles' "Logs/ME27-$name.log"
done
set -e
for name in Glasswater07 SquadHead Sleeves07 Street07 Varsity07 Drill07; do
  src="Builds/Art/Players27/$name.fbx"
  dst="Assets/_Project/Art/Resources/Match/$name.fbx"
  test -s "$src" && test -f "$dst.meta" && cp "$src" "$dst" && cmp "$src" "$dst" || exit 1
done
set -e
for dir in Motion Expressions; do if test -d "Logs/$dir"; then mv "Logs/$dir" "Logs/$dir-pre27-$(date +%s)"; fi; done
scripts/unity.sh Compile
scripts/unity.sh EyeCapture
TOUCHLINE_FACE_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
scripts/unity.sh MatchdayCapture
mkdir -p Builds/Review
clip=Builds/Review/Touchline-ME27-Players.mp4
ffmpeg -nostdin -v error -n -framerate 30 -i Logs/Motion/%03d.png -framerate 30 -i Logs/Expressions/%03d.png -filter_complex '[0:v][1:v]concat=n=2:v=1:a=0,format=yuv420p[v]' -map '[v]' -c:v libx264 -crf 17 -preset veryfast -movflags +faststart "$clip" && ffprobe -v error -show_entries stream=nb_frames,width,height,duration "$clip" && ffmpeg -nostdin -v error -xerror -i "$clip" -f null -
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME27-Players-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME27-Players-arm64.apk && shasum -a 256 Touchline-Legacy-ME27-Players-arm64.apk | tee Touchline-Legacy-ME27-Players-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME27-Players-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME27-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME27-Players-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 7'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME27Live.png
device shell 'input swipe 540 1315 540 1315 240; sleep 5'
device exec-out screencap -p > Logs/ME27Android.png
device shell 'input swipe 880 1995 880 1995 230; sleep 2; input swipe 540 1995 540 1995 230; sleep 2'
device exec-out screencap -p > Logs/ME27AndroidRun.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-26 · Shared 3D graphics · 30 December 2026

Local feature/me-26-match-visuals. [Before and after](Playtest.md#me-26--3d-graphics-comparison) · [Lighting and resolution choices](Decisions.md). Career seed 872101, Malaysia and first offer. Preserved the cel-shading decision in GDD §15, saved appearances, source models and football systems.

Under Assets/_Project/Presentation, Resources/Stadium.shader updates light bands on kits and skin, contact shadows, grass, sky, stands, roof and floodlights. UI/EyeView.cs builds the surfaces, positions the ball shadow and increases the 3D target size. UI/MatchdaySequence.cs adjusts framing, breathing, head turns and arm poses. Documentation changes include docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME26*.png.

Python reference before and after, specs, career fixtures and diff checks passed. Unity compilation, validation, EditMode (570 passed, one explicit skipped), PlayMode (34 passed, seven explicit skipped) and separate EyeCapture, MatchCapture and MatchdayCapture passed. The first matchday rerun failed a kit material assertion, then passed unchanged. A Metal shader error during shadow development was fixed by calculating world position before the shadow offset. Final graphics checks passed without relaxing assertions. Reviewed drill, first-person, finishing, pass, tunnel and home and away break captures. Other users of the player shader include AppearanceStudio and ConversationSpeaker. Visual coverage is sampled.

ARM64 development APK checksum and v2 signature verified. Installed offline on a read-only API 35 emulator and inspected [One on one](captures/ME26Android.png). No Unity or Android runtime errors in the filtered log. Physical device performance, battery use and iOS remain unverified. Next test sustained frame time, then refine shoulder deformation, hands, facial anatomy and cloth on the shared models.

### Verification commands

Use a fresh filename for a subsequent build. Emulator commands assume 1080 × 2400 on port 5580. Wait for the launcher prompt and each screen before tapping.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EyeCapture && scripts/unity.sh MatchCapture && scripts/unity.sh MatchdayCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME26-Match-Visuals-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME26-Match-Visuals-arm64.apk && shasum -a 256 Touchline-Legacy-ME26-Match-Visuals-arm64.apk | tee Touchline-Legacy-ME26-Match-Visuals-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME26-Match-Visuals-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME26-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME26-Match-Visuals-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 7'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME26Live.png
device shell 'input swipe 280 1725 280 1725 240; sleep 3'
device exec-out screencap -p > Logs/ME26Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-25 · Sprint energy · 30 December 2026

Local feature/me-25-sprint-energy. [How to play](Playtest.md#me-25--sprint-energy) · [Capacity measurements](MatchLab.md#me-25--repeat-sprint-checks) · [Tuning](Decisions.md). Replay seed 872101. [Fresh](captures/ME25Sprint.png) · [Rest](captures/ME25Rest.png) · [Late match](captures/ME25Tired.png). The last two images exercise forced states in Unity.

Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchFootwork}.cs, Presentation/UI/{MatchPad.cs,Foundation.uss} and Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs under Assets/_Project. Updated docs/{Decisions,DevelopmentStatus,Playtest,MatchLab,Touchline-v1/Backlog}.md and docs/captures/ME25*.png. The controlled player now has recoverable sprint energy and match fatigue. Holding cannot repeatedly restart a spent burst. AI and separate reference drills keep existing movement. No changes to design data.

Python reference before and after, spec and catalogue checks, 20 paired fixtures and both shot sweeps passed. Nonfatal CSSM_ModuleLoad warning. Unity compilation and validation passed. EditMode passed 570 with one explicit skipped. PlayMode passed 34 with seven explicit skipped. MatchCapture passed separately and again after the exhausted control colour correction. The first recovery test reached the end line, so the final test turns back onto the pitch and verifies speed direction before measuring renewed sprint cost. Signed ARM64 development APK passed checksum and v2 verification. [API 35 offline launch](captures/ME25Android.png) reached First time. Next check two-thumb control and late-match balance on a phone. Physical devices and iOS unverified.

### Verification commands

Use a fresh APK copy name for repeat builds. Emulator steps assume a disposable read-only API 35 session on port 5580 at 1080 × 2400. Wait for each screen before tapping.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep --holdout > Logs/ME25-shot.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --contact-sweep --holdout > Logs/ME25-contact.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME25-paired.log && grep -c "^Paired " Logs/ME25-paired.log
scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
scripts/unity.sh MatchCapture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME25-Sprint-Energy-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME25-Sprint-Energy-arm64.apk && shasum -a 256 Touchline-Legacy-ME25-Sprint-Energy-arm64.apk | tee Touchline-Legacy-ME25-Sprint-Energy-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME25-Sprint-Energy-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME25-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME25-Sprint-Energy-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 7'
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME25Live.png
device shell 'input swipe 280 1017 280 1017 230; sleep 2'
device exec-out screencap -p > Logs/ME25Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-24 · Directional match controls · 30 December 2026

Local feature/me-24-touch-controls. [Controls](Playtest.md#me-24--direction-and-weight) · [Measured outcomes](MatchLab.md#me-24--corner-finishing) · [Tuning assumptions](Decisions.md). Replay seed 872101. [Aim](captures/ME24Aim.png) · [Pass](captures/ME24Pass.png) · [Reverse](captures/ME24Cut.png) · [Offline Android](captures/ME24Android.png).

Shot uncertainty stays in simulation. Quick pass pull selects weight, hold charges by time, free lanes target space and Touch can reverse the ball before the body turns. No design or data edits. The standalone winger exercise keeps its own reference rules.

Changed paths under Assets/_Project include Presentation/UI/{Foundation.uss,MatchPad.cs,MatchScreen.cs,MatchdaySequence.cs,ReceiveControls.cs,WingerGestures.cs}, Simulation/MatchEngine/{FullMatch,MatchControl,MatchFootwork,ShotContact}.cs and Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs. Documentation includes docs/{DevelopmentStatus,Decisions,Playtest,MatchLab,Touchline-v1/Backlog}.md and docs/captures/ME24{Aim,Pass,Cut,Android}.png.

Python reference before and after, specs, career data, diff checks, 20 paired fixtures and both shot sweeps passed with a nonfatal CSSM_ModuleLoad warning. Revised sprint braking and long shot falloff after regression failures. Fixed a duplicate local in the new input test. Unity 6000.7.1f1 compiled and validated. EditMode 568 passed and one explicit skipped. MatchCapture passed separately with clean final captures after an earlier distorted batch render. Eight headless PlayMode tests initially failed with RenderTexture.Create errors. After Android target selection PlayMode passed 34 with seven explicit skipped. Cause on the previous target remains unconfirmed.

ARM64 development APK verified by checksum and v2 signature. Retried ADB after Unity exited. API 35 read-only emulator launched offline through Training Ground → Play 11 v 11 → First time. Next check simultaneous thumb control and charge transition on a phone. Physical devices and iOS unverified here.

### Reproduction

Run the Android package copy with a fresh output name on subsequent builds. Wait for the main menu before tapping. Coordinates assume 1080 × 2400 and an unused emulator port.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep --holdout > Logs/ME24-shot.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --contact-sweep --holdout > Logs/ME24-contact.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME24-paired.log && grep -c "^Paired " Logs/ME24-paired.log
scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME24-Touch-Controls-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME24-Touch-Controls-arm64.apk && shasum -a 256 Touchline-Legacy-ME24-Touch-Controls-arm64.apk | tee Touchline-Legacy-ME24-Touch-Controls-arm64.apk.sha256)
scripts/unity.sh Validate && scripts/unity.sh PlayMode
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME24-Touch-Controls-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME24-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME24-Touch-Controls-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 522 2132 522 2132 230; sleep 5; input swipe 530 1680 530 1680 240; sleep 5'
device exec-out screencap -p > Logs/ME24Live.png
device shell 'input swipe 280 1017 280 1017 230; sleep 2'
device exec-out screencap -p > Logs/ME24Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-19 through ME-23 · Match review · 29 December 2026

[Playtest route](Playtest.md#me-23--match-review-build) · [Android menu](captures/ME23Menu.png) · [Wide trap](captures/ME23Android.png) · [Measurements](MatchLab.md) · [Engineering choices](Decisions.md)

Local sequential branches start at ME-18 99b488b. The tip of feature/me-23-duel-review includes all five tickets. No push. No changes to the GDD, original fixtures or source art.

| Work | Result | Evidence |
|---|---|---|
| ME-19 · 076541f | Cover, handoffs, touchline pressure and early counter passes | [160 matches and 14,400 isolated shot comparisons](MatchLab.md#me-19--coordinated-defending) against the saved ME-18 baseline |
| ME-20 · 681bb57 | Queue a first-time pass or shot and scan in defence | [Controls and images](Playtest.md#me-20--first-time-kicks-and-defensive-scanning), seed 872101 |
| ME-21 · 4f3004d | Provisional role scores and review-only branch | [Comparison](captures/ME21Review.png), seed 872101. The live snapshot was identical after opening review. |
| ME-22 · f0c6225 | Registered profiles survive roster loading, stable strengths, AI passing, finishing and keeper offsets | [162 league fixtures, four finals and profile comparisons](MatchLab.md#me-22--career-squads) |
| ME-23 | First time and Wide trap practice variants with repeatable starts | [Reception](captures/ME23Receive.png) and [Shield](captures/ME23Trap.png), seed 872101 |

## Verification and limits

Pinned Unity 6000.7.1f1 compilation and validation passed. Final EditMode 564 passed, one explicit skipped. PlayMode 34 passed, seven explicit skipped. Graphics MatchCapture passed separately. MatchLab ran on ME-19. Later tickets used the separate headless sweeps and regression tests. Python reference before and after, specs, career catalogue, .NET build and 20 paired fixtures passed. CSSM_ModuleLoad warning was nonfatal. Corrected the first graphics failure by moving simulation controls out of the receiving window and capturing Shoot before button handling. Fixed a Color32 conversion and a local variable collision, then reran. Changed the clipped inline comparison to its own view.

Android development arm64 APK SHA-256 e00579aa97e6fee850b25d4ab599384eb0b27bec9fa66d551880e563f6dfac74, v2 signature and offline API 35 emulator install, menu and Wide trap entry passed. The ADB daemon restarted during Unity export. Retried after reconnection. No filtered runtime errors. The previous ignored iOS project is preserved in Builds/iOS-before-ME23. Unity iOS export and Xcode 26.5 unsigned Debug build passed. No connected physical phone, iOS launch or signed distribution test. Android First time input was tested through the Unity pointer harness, not physical thumbs.

The GDD role report remains provisional. The playable role uses winger weights. Holding-midfield weights are tested in isolation. Defender and keeper selection consequences remain disabled. National profiles use nation and shirt as temporary identities. Comparison clips are transient and only appear for qualifying runs. The controlled decoy passes but no decoys were credited in the 20-match flank sweep. Key Moments produced no double teams in the ME-19 comparison. Selected through balls completed about 92%. Further tuning needs human evidence. Next prioritise on-device two-thumb controls, defensive readability, passing, role grades, crowd and effect balance, camera framing and scoring across squads.

## Changed files

Under Assets/_Project, Simulation/MatchEngine/{FullMatch,MatchControl,MatchDefence,MatchFlank,MatchMovement,MatchReview,MatchSlide,MatchTechniques}.cs, Simulation/Career/{AcademyWeek,WorldCareer}.cs, Presentation/UI/{AcademyHub,EyeView,MatchPad,MatchScreen,RunComparison,ShoulderScan}.cs, MatchReview.cs.meta and RunComparison.cs.meta in their respective folders, Tests/EditMode/{CareerHonoursTests,FullMatchTests,MatchLabTests}.cs and Tests/PlayMode/FixtureTests.cs. Also tests/Headless/Program.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md, docs/captures/ME20{Incoming,Scan,Strike}.png, ME21Review.png and ME23{Menu,Android,Receive,Trap}.png.

## Commands

Use the saved baseline or copy the ME-18 logs once before running the ME-19 comparison. Do not replace the baseline with current results. Run each group from the repository root. The iOS backup command was a one-time preservation step. Use a new backup name for another existing export. Emulator coordinates assume 1080 × 2400 and a loaded menu.

```sh
python tests/reference.py
cp -n Logs/MatchLab.csv Logs/ME19-before.csv && cp -n Logs/MatchStrikes.csv Logs/ME19-before-strikes.csv
TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME19-holdout.log
python - <<'PY'
import csv
before,after=[list(csv.DictReader(open('Logs/'+f+'.csv'))) for f in ('ME19-before','MatchLab')]
assert len(before)==len(after)==160
for p in ('cpu','script','key'):
    pairs=[(a,b) for a,b in zip(before,after) if a['policy']==p]
    print(p,len(pairs),sum(any(a[k]!=b[k] for k in a) for a,b in pairs),'different')
    if p=='cpu': assert all(all(a[k]==b[k] for k in a) for a,b in pairs)
PY
cmp Logs/ME19-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME19-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
python - <<'PY'
import csv
for name in ('MatchLab',):
 rows=list(csv.DictReader(open('Logs/'+name+'.csv')))
 for mode in ('script','key'):
  print(name,mode,{f:sum(int(r[f]) for r in rows if r['policy']==mode) for f in ('carries','retained','tackles','fouls','bookings','slides','handoffs','doubles','breaks','breakShots')})
PY
scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --squad-sweep --holdout
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet build tests/Headless -c Release -p:UseSharedCompilation=false
for suite in paired-matches contact-sweep chase-sweep creation-sweep slide-sweep movement-sweep defence-sweep winger-sweep physical-sweep defender-sweep decoy season-sweep; do
  dotnet run --project tests/Headless --configuration Release --no-build -- --"$suite" --holdout > "Logs/ME22-$suite.log"
  echo "$suite $(wc -l < Logs/ME22-$suite.log)"
done
set -e
dotnet run --project tests/Headless -c Release --no-build -- --movement-sweep --flank --holdout > Logs/ME23-flank.log
dotnet run --project tests/Headless -c Release --no-build -- --winger-sweep --attack --holdout > Logs/ME23-attack.log
tail -2 Logs/ME23-flank.log
tail -2 Logs/ME23-attack.log
python - <<'PY'
import csv
rows=list(csv.DictReader(open("Logs/ME22-creation-sweep.log")))
for pace in ('55','70','85'):
 print(pace,[sum(int(r[key]) for r in rows if r['delivery']=='Through' and r['pace']==pace) for key in ('attempts','reached','intercepted','shots')])
PY
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME23-paired.log && grep -c "^Paired " Logs/ME23-paired.log
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME23-Match-Review-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME23-Match-Review-arm64.apk && shasum -a 256 Touchline-Legacy-ME23-Match-Review-arm64.apk | tee Touchline-Legacy-ME23-Match-Review-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME23-Match-Review-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME23-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME23-Match-Review-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME23Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME23Live.png

device shell 'input swipe 789 1020 789 1020 240; sleep 1'
device exec-out screencap -p > Logs/ME23Android.png
device exec-out screencap -p > Logs/ME23TrapLive.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
test ! -e Builds/iOS-before-ME23 && mv Builds/iOS Builds/iOS-before-ME23 && scripts/unity.sh iOS && xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -list > Logs/ME23-Xcode.log && head -18 Logs/ME23-Xcode.log
(xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -sdk iphoneos -destination 'generic/platform=iOS' -derivedDataPath "$PWD/Builds/ME23Derived" -jobs 4 CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO build > Logs/ME23-iOS-build.log 2>&1; result=$?; tail -6 Logs/ME23-iOS-build.log; exit "$result")
```

# ME-18 · Defender profiles · 29 December 2026

[Menu](captures/ME18Scroll.png) · [Android](captures/ME18Android.png) · [Screen at tick 30, seed 910201](captures/ME18Screen.png) · [Results](MatchLab.md#me-18--defender-profiles) · [Playtest](Playtest.md#me-18--defender-profiles)

Branch feature/me-18-defender-profiles. Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchDefence,MatchSlide}.cs and MatchDefence.cs.meta, Assets/_Project/Presentation/UI/MatchScreen.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, tests/Headless/Program.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME18{Scroll,Screen,Android}.png. See Decisions for identity and manual carry scope. Initial sweep showed all styles sliding on moderate touches. Added exposure thresholds and reran. Full touches still drew three slides in this setup.

Unity 6000.7.1f1 compiled and validated. EditMode 553 passed and 1 skipped. PlayMode 34 passed and 7 skipped. MatchCapture and MatchLab ran separately. Python reference before and after, specs, career data, headless build, 20 paired matches and defender sweep passed. Nonfatal CSSM_ModuleLoad warning. Combined scripted and key goals rose from 140 to 172. Next investigate turnovers and slide frequency before tuning.

Android arm64 v2 signature and SHA-256 84b79e14d4a7f32a8299172bc0cc136c0476fd3359d9c1305bd777027ff21263 verified. An unrelated Android Messages dialog interrupted launch on the API 35 emulator. After selecting Wait, offline navigation and Screen entry passed. No filtered runtime errors. Physical device timing, human perception and iOS unverified.

Copy baseline once with ME-17 holdout files present. Emulator commands assume the temporary 1080 × 2400 profile and loaded menu.

```sh
cp -n Logs/MatchLab.csv Logs/ME18-before.csv && cp -n Logs/MatchStrikes.csv Logs/ME18-before-strikes.csv
dotnet build tests/Headless -c Release -p:UseSharedCompilation=false
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME18-paired.log && grep -c "^Paired " Logs/ME18-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defender-sweep --holdout
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME18-holdout.log
python - <<'PY'
import csv
before,after=[list(csv.DictReader(open('Logs/'+f+'.csv'))) for f in ('ME18-before','MatchLab')]
assert len(before)==len(after)==160
for p in ('cpu','script','key'):
    pairs=[(a,b) for a,b in zip(before,after) if a['policy']==p]
    print(p,len(pairs),sum(a!=b for a,b in pairs),'different')
    if p=='cpu': assert all(a==b for a,b in pairs)
PY
cmp Logs/ME18-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME18-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
python - <<'PY'
import csv
for name in ('ME18-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+name+'.csv')))
 for mode in ('script','key'):
  print(name,mode,{f:sum(int(r[f]) for r in rows if r['policy']==mode) for f in ('carries','retained','tackles','fouls','bookings')})
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME18-Defenders-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME18-Defenders-arm64.apk && shasum -a 256 Touchline-Legacy-ME18-Defenders-arm64.apk | tee Touchline-Legacy-ME18-Defenders-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME18-Defenders-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME18-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME18-Defenders-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME18Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME18Live.png

device shell 'input swipe 530 2110 530 700 520; sleep 2'
device exec-out screencap -p > Logs/ME18Scroll.png
device shell 'input swipe 539 2115 539 2115 230; sleep 2'
device exec-out screencap -p > Logs/ME18Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-17 · Physical duels · 29 December 2026

[Shield, seed 872101](captures/ME17Shoulder.png) · [Offline Android](captures/ME17Android.png) · [Playtest](Playtest.md#me-17--physical-duels) · [Results](MatchLab.md#me-17--physical-duels)

Branch feature/me-17-physical-duels. Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchControl,MatchFootwork}.cs, Assets/_Project/Simulation/Career/WorldCareer.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, tests/Headless/Program.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME17{Shoulder,Android}.png. See Decisions for contact, reception and turning rules. Existing presentation and controls retained. Career marker strength uses overall.

Fixed a duplicate settling constant after the first .NET build and separated incoming deliveries from outgoing assist tracking. Python checks passed before (reference) and after. Headless build, 20 paired matches and physical sweep passed with nonfatal CSSM_ModuleLoad warning. Unity 6000.7.1f1 compiled and validated. EditMode 550 passed and 1 skipped. PlayMode 34 passed and 7 skipped. MatchCapture and MatchLab ran separately. Scripted and key-moment scoring fell from 164 to 140 goals combined. CPU and isolated strike comparisons unchanged.

Android arm64 SHA-256 51d6c5382f15dc29d3992366358fc17f11af542d46c0e782745b5a30cd5e8b39 and v2 signature verified. API 35 offline launch and Beat the press entry passed after repeating navigation once the menu loaded. No filtered runtime errors. Physical multitouch, iOS and human timing unverified. Next compare chance creation and shield retention across human playtests before changing difficulty.

Run baseline copies once with ME-16 holdout files present. Emulator coordinates assume the temporary 1080 × 2400 profile and a loaded menu.

```sh
cp -n Logs/MatchLab.csv Logs/ME17-before.csv && cp -n Logs/MatchStrikes.csv Logs/ME17-before-strikes.csv
dotnet build tests/Headless -c Release -p:UseSharedCompilation=false
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME17-paired.log && grep -c "^Paired " Logs/ME17-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --physical-sweep --holdout
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME17-holdout.log
python - <<'PY'
import csv
before,after=[list(csv.DictReader(open('Logs/'+f+'.csv'))) for f in ('ME17-before','MatchLab')]
assert len(before)==len(after)==160
for p in ('cpu','script','key'):
    pairs=[(a,b) for a,b in zip(before,after) if a['policy']==p]
    print(p,len(pairs),sum(a!=b for a,b in pairs),'different')
    if p=='cpu': assert all(a==b for a,b in pairs)
PY
cmp Logs/ME17-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME17-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME17-Physical-Duels-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME17-Physical-Duels-arm64.apk && shasum -a 256 Touchline-Legacy-ME17-Physical-Duels-arm64.apk | tee Touchline-Legacy-ME17-Physical-Duels-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME17-Physical-Duels-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME17-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME17-Physical-Duels-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME17Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME17Live.png

device shell 'input swipe 530 2110 530 700 520; sleep 2'
device exec-out screencap -p > Logs/ME17Scroll.png
device shell 'input swipe 780 1975 780 1975 220; sleep 2'
device exec-out screencap -p > Logs/ME17Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-16 · Slide and chop · 29 December 2026

[Playtest and captures](Playtest.md#me-16--slide-and-chop) · [Android drill](captures/ME16Android.png) · [Comparison](MatchLab.md#me-16--slide-and-chop) · seed 872101

Branch feature/me-16-slide-chop. Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchSlide,MatchControl,MatchFootwork}.cs and MatchSlide.cs.meta, Simulation/Career/WorldCareer.cs, Presentation/UI/{EyeView,MatchMotion,MatchPad,MatchScreen,MatchSoundscape}.cs and Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs under Assets/_Project. Updated tests/Headless/Program.cs, docs/{Decisions,DevelopmentStatus,Playtest,MatchLab,Touchline-v1/Backlog}.md and captures/ME16{Android,Chop,Defend,Exit,Read,Slide}.png. See Decisions for input, loadout, attribute mapping and AI assumptions.

Unity 6000.7.1f1 compiled and validated. EditMode 545 passed, 1 explicit skipped. PlayMode 34 passed, 7 explicit skipped. MatchCapture and MatchLab passed separately. Corrected a missing local function return and brace in the test. The mouse adapter lost stick capture to Touch, so the graphics test presses the stick again before the lateral gesture. After correcting the timer label, repeated compile, PlayMode and capture. The 78-frame preview shows the scripted drill and tackle at 24 fps with contact effects mixed separately. Python checks, 20 paired matches and a 20-game slide sweep passed with nonfatal CSSM_ModuleLoad warning. Manual match outcomes changed. CPU fixtures and isolated strikes matched ME-15.

Android arm64 v2 verified SHA-256 a0aabfc4192d71c2d2ee9f36e7b73be3a818b02ca7a575dedb1baf42af8699d8. Offline API 35 emulator launch, navigation and drill entry passed after waiting for menu startup. No filtered errors. Physical phone timing, simultaneous fingers, audio balance and iOS unverified. Next compare human timing across ratings and tune early and late slide cues.

Start with ME-15 holdout outputs. Wait for the menu before navigating.

```sh
cp Logs/MatchLab.csv Logs/ME16-before.csv && cp Logs/MatchStrikes.csv Logs/ME16-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME16-paired.log && grep -c "^Paired " Logs/ME16-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --slide-sweep --holdout
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TOUCHLINE_DUEL_MOVIE=1 scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME16-holdout.log
python - <<'PY'
import csv
before,after=[list(csv.DictReader(open('Logs/'+f+'.csv'))) for f in ('ME16-before','MatchLab')]
assert len(before)==len(after)==160
for p in ('cpu','script','key'):
    pairs=[(a,b) for a,b in zip(before,after) if a['policy']==p]
    print(p,len(pairs),sum(a!=b for a,b in pairs),'different')
    if p=='cpu': assert all(a==b for a,b in pairs)
PY
cmp Logs/ME16-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME16-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
A=Assets/_Project/Presentation/Resources/Audio
ffmpeg -v error -y -framerate 24 -start_number 0 -i Logs/ME16Film/%03d.png -i "$A/FirstTouch.wav" -i "$A/Challenge.wav" -filter_complex "[1:a]volume=0.39,adelay=833[t];[2:a]volume=0.52,adelay=2417,apad=whole_dur=3.25[c];[t][c]amix=inputs=2:normalize=0[a]" -map 0:v -map "[a]" -frames:v 78 -t 3.25 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart -c:a aac -b:a 96k Builds/ME16-Slide-Chop.mp4 && ffprobe -v error -show_entries stream=codec_name,width,height,nb_frames,duration Builds/ME16-Slide-Chop.mp4
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME16-Slide-Chop-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME16-Slide-Chop-arm64.apk && shasum -a 256 Touchline-Legacy-ME16-Slide-Chop-arm64.apk | tee Touchline-Legacy-ME16-Slide-Chop-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME16-Slide-Chop-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME16-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME16-Slide-Chop-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME16Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME16Live.png

device shell 'input swipe 525 1017 525 1017 220; sleep 1'
device exec-out screencap -p > Logs/ME16Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-15 · Cinematic match · 29 December 2026

[Playtest and captures](Playtest.md#me-15--cinematic-goal-review) · [Android](captures/ME15Android.png) · seed 872101

Branch feature/me-15-cinematic-match. Changed Assets/_Project/Presentation/UI/{GoalReplay,EyeView,MatchMotion,MatchScreen}.cs, GoalReplay.cs.meta, Presentation/Resources/Stadium.shader and Tests/PlayMode/{FixtureTests,SceneFlowTests}.cs. Updated docs/{DevelopmentStatus,Playtest,Decisions,Touchline-v1/Backlog}.md and captures/ME15{Android,Replay,Team,Close}.png. See Decisions for replay, camera and near-miss assumptions.

Unity 6000.7.1f1 compiled and validated. EditMode 532 passed, 1 explicit skipped. PlayMode 34 passed, 7 explicit skipped. MatchCapture passed with a staged 87th-minute goal. Confirmed the live game stayed unchanged during playback and Skip produced a single goal and kickoff. Tightened camera framing after the first capture. Corrected the staging fixture to switch ends before the shot and reran capture. Builds/ME15-Replay.mp4 contains 88 Unity frames at 30 fps with local crowd effects mixed separately. The review buttons belong to the capture harness.

Python checks and 20 paired matches passed with nonfatal CSSM_ModuleLoad warning. MatchLab produced identical ME-14 and ME-15 outputs across 160 fixtures and 14,400 strikes before the final presentation-only camera and stadium adjustments.

Android arm64 SHA-256 717c2bce4a5cf0cba60edac1537776bc81a4b1dcb43f834c40687dd8574a0505. Signature v2 verified. Streaming install failed. Non-streaming retry installed offline. API 35 emulator launch, full fixture and pause passed with no filtered errors. No physical phone, Android replay timing, audio or iOS test. Next profile goal-frame allocations and check close and angled shots on hardware.

Start with ME-14 holdout outputs. Wait for the menu before navigation.

```sh
cp Logs/MatchLab.csv Logs/ME15-before.csv && cp Logs/MatchStrikes.csv Logs/ME15-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME15-paired.log && grep -c "^Paired " Logs/ME15-paired.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME15-holdout.log
cmp Logs/ME15-before.csv Logs/MatchLab.csv
cmp Logs/ME15-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME15-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TOUCHLINE_REPLAY_MOVIE=1 scripts/unity.sh MatchCapture
A=Assets/_Project/Presentation/Resources/Audio
ffmpeg -v error -y -framerate 30 -start_number 0 -i Logs/ME15Film/%03d.png -i "$A/Roar.wav" -i "$A/Terrace.wav" -filter_complex "[1:a]volume=0.71[r];[2:a]volume=0.12[t];[r][t]amix=inputs=2:normalize=0,afade=t=out:st=2.54:d=0.38[a]" -map 0:v -map "[a]" -t 2.933333 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart -c:a aac -b:a 96k Builds/ME15-Replay.mp4 && ffprobe -v error -show_entries stream=codec_name,width,height,nb_frames,duration Builds/ME15-Replay.mp4
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME15-Cinematic-Match-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME15-Cinematic-Match-arm64.apk && shasum -a 256 Touchline-Legacy-ME15-Cinematic-Match-arm64.apk | tee Touchline-Legacy-ME15-Cinematic-Match-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME15-Cinematic-Match-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME15-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install --no-streaming -r Builds/Android/Touchline-Legacy-ME15-Cinematic-Match-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME15Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME15Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME15Match.png

device shell 'input swipe 74 73 74 73 230; sleep 1'
device exec-out screencap -p > Logs/ME15Android.png

device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-14 · Match atmosphere · 29 December 2026

[Playtest](Playtest.md#me-14--match-atmosphere) · [Evidence](MatchLab.md#me-14--match-atmosphere) · [Staged late goal](captures/ME14Goal.png) · [Offline emulator](captures/ME14Android.png) · seed 872101

Branch feature/me-14-match-atmosphere. Changed Assets/_Project/Presentation/UI/{EyeView,MatchAudio,MatchCrowd,MatchMotion,MatchScreen,MatchSoundscape,MatchdaySequence}.cs and MatchSoundscape.cs.meta. Added Presentation/Resources/Audio/{BootDrive,BootPass,Challenge,FinalWhistle,FirstTouch,Glove,Groan,Pulse,Surge,Whistle}.wav and corresponding metadata. Updated Tests/PlayMode/{FixtureTests,SceneFlowTests}.cs under Assets/_Project, scripts/{crowd_audio,match_sfx,match_sfx_preview}.py, docs/{DevelopmentStatus,Decisions,Playtest,MatchLab,Touchline-v1/Backlog}.md and both captures above. See Decisions for assumptions. The offline audition combines new effects with existing terrace and roar assets. Existing music unchanged.

Unity 6000.7.1f1 compiled and validated. EditMode 532 passed, 1 explicit skipped. PlayMode 31 passed, 7 explicit skipped. MatchCapture and MatchLab passed separately. Two new tests initially omitted the flight between a goal kick and a save. Added the flight without changing assertions. MatchCapture then caught an early urgency flag on penalties. Restored the final-second rule and reran all Unity checks. Python checks, deterministic audio generation and 20 paired matches passed. Nonfatal CSSM_ModuleLoad warning. Baseline CSVs matched ME-13.

Android arm64 v2 verified SHA-256 20e15178962f48ee9d4cd4d22ca0d24a68f0d2549cf2774d5aaff7e5014df4f1. Offline API 35 emulator install, launch, full match and pause passed after retrying navigation once startup completed. No filtered errors. Emulator audio disabled. No live listening, physical handset or iOS checks. The goal frame does not show the adjacent teammate gestures. Next verify mix and camera framing in human play.

Start with ME-13 holdouts. Wait for the main menu before navigation.

```sh
cp Logs/MatchLab.csv Logs/ME14-before.csv && cp Logs/MatchStrikes.csv Logs/ME14-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
python scripts/match_sfx_preview.py && PYTHONPATH=scripts python - <<'PY'
import crowd_audio, runpy, tempfile
from pathlib import Path
original = crowd_audio.ROOT
with tempfile.TemporaryDirectory() as folder:
    crowd_audio.ROOT = Path(folder)
    runpy.run_path('scripts/match_sfx.py', run_name='__main__')
    files = list(Path(folder).glob('*.wav'))
    assert len(files)==10
    for path in files:
        assert path.read_bytes()==(original/path.name).read_bytes(), path
    print('PASS: 10 deterministic PCM effects')
PY
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME14-paired.log && grep -c "^Paired " Logs/ME14-paired.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME14-holdout.log
cmp Logs/ME14-before.csv Logs/MatchLab.csv
cmp Logs/ME14-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME14-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk && shasum -a 256 Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk | tee Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME14-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME14-Match-Atmosphere-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME14Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME14Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME14Match.png

device shell 'input swipe 74 73 74 73 230; sleep 1'
device exec-out screencap -p > Logs/ME14Android.png

device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-13 · Football intelligence · 29 December 2026

[Playtest](Playtest.md#me-13--reading-the-winger) · [Results](MatchLab.md#me-13--flank-behaviour) · [Staged feedback](captures/ME13Flank.png) · [Live emulator pause](captures/ME13Android.png) · seed 872101

Branch feature/me-13-football-intelligence. Under Assets/_Project changed Simulation/MatchEngine/{FullMatch,MatchMovement,MatchFlank}.cs and MatchFlank.cs.meta, Simulation/Career/AcademyWeek.cs, Presentation/UI/MatchScreen.cs, Tests/EditMode/FullMatchTests.cs and Tests/PlayMode/FixtureTests.cs. Also changed tests/Headless/Program.cs, docs/{DevelopmentStatus,Decisions,Playtest,MatchLab,Touchline-v1/Backlog}.md and both captures. See Decisions for prototype distances, time limits and the passing skill and rivalry assumptions.

Unity 6000.7.1f1 compiled and validated. EditMode 532 passed, 1 explicit skipped. PlayMode 27 passed, 7 explicit skipped. MatchCapture and MatchLab passed separately. Three initial decoy cases started with an already outward-moving defender. Changed the starting shape to require a turn and added a negative case. Python checks, 20 paired fixtures, both 20-game movement sweeps and the two-half decoy probe passed. Nonfatal CSSM_ModuleLoad warning. Both ME-12 baseline CSVs matched exactly. No decoys appeared in the broad sweeps. The dedicated setup exercises that path.

Android arm64 v2 verified SHA-256 e6d526f74b5b079e1aaa143176b4cd1cd97719404ce09b068f3b4af51f595699. Offline API 35 emulator install, launch, full match and pause confirmed. No filtered errors. The new feedback was staged in Unity. No physical phone, iOS or human career playtest. Next measure defender anticipation frequency and decoy opportunities during typical play.

Start with ME-12 holdout outputs and wait for the Android menu before navigation.

```sh
cp Logs/MatchLab.csv Logs/ME13-before.csv && cp Logs/MatchStrikes.csv Logs/ME13-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME13-paired.log && grep -c "^Paired " Logs/ME13-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --movement-sweep --holdout > Logs/ME13-movement.log && tail -2 Logs/ME13-movement.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --movement-sweep --holdout --flank > Logs/ME13-flank.log && tail -2 Logs/ME13-flank.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --decoy
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME13-holdout.log
cmp Logs/ME13-before.csv Logs/MatchLab.csv
cmp Logs/ME13-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME13-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME13-Football-Intelligence-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME13-Football-Intelligence-arm64.apk && shasum -a 256 Touchline-Legacy-ME13-Football-Intelligence-arm64.apk | tee Touchline-Legacy-ME13-Football-Intelligence-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME13-Football-Intelligence-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME13-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME13-Football-Intelligence-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME13Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME13Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME13Match.png

device shell 'input swipe 188 2110 280 1950 5000; input swipe 74 73 74 73 230; sleep 1'
device exec-out screencap -p > Logs/ME13Android.png

device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-12 · Football star · 29 December 2026

[Playtest](Playtest.md#me-12--off-the-ball) · [Live offline Android run without a pass](captures/ME12Back.png) · [Staged Unity report](captures/ME12Movement.png) · [Results](MatchLab.md#me-12--movement) · replay seed 872101

Branch feature/me-12-football-star. Under Assets/_Project changed Simulation/MatchEngine/{FullMatch,MatchControl,BreakChoice,MatchMovement}.cs and MatchMovement.cs.meta, Simulation/Career/{AcademyWeek,CareerHonours}.cs, Presentation/UI/MatchScreen.cs, Tests/EditMode/{FullMatchTests,CareerHonoursTests}.cs and Tests/PlayMode/FixtureTests.cs. Also changed tests/Headless/Program.cs, docs/{DevelopmentStatus,Decisions,Playtest,MatchLab,Touchline-v1/Backlog}.md and the two captures above.

Manager review now includes manual winger offers and the rehearsed club one-two. See Decisions for scoring and pairing assumptions. This covers direct passing options only. No inference of decoys, defensive cover, counterfactual clips or full role scoring.

Unity 6000.7.1f1 initially rejected malformed line endings in the new meta file. Corrected and recompiled successfully. Validation passed. EditMode 521 passed, 1 explicit skipped. PlayMode 27 passed, 7 explicit skipped. MatchCapture and MatchLab passed separately. Python checks, 20 paired matches and 20 movement probes passed despite a nonfatal CSSM_ModuleLoad warning. Both ME-11 baseline CSVs matched exactly.

Android arm64 v2 signature verified, SHA-256 c45488ccb316873f28bb974453417f89c7f6d107b1bbf9e68414662c99235ef9. API 35 emulator offline install, launch, full match, joystick, pause and unplayed offer confirmed. No filtered error lines. Physical phones and iOS unverified. Next test carrier recognition and the return window across career squads.

Start with ME-11 holdout outputs. Wait for the menu before navigation. Live input timing can vary.

```sh
cp Logs/MatchLab.csv Logs/ME12-before.csv && cp Logs/MatchStrikes.csv Logs/ME12-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME12-paired.log && grep -c "^Paired " Logs/ME12-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --movement-sweep --holdout > Logs/ME12-movement.log && tail -1 Logs/ME12-movement.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME12-holdout.log
cmp Logs/ME12-before.csv Logs/MatchLab.csv
cmp Logs/ME12-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME12-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME12-Football-Star-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME12-Football-Star-arm64.apk && shasum -a 256 Touchline-Legacy-ME12-Football-Star-arm64.apk | tee Touchline-Legacy-ME12-Football-Star-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME12-Football-Star-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME12-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME12-Football-Star-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME12Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME12Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME12Match.png

device shell 'input swipe 74 73 74 73 230; sleep 1'
device exec-out screencap -p > Logs/ME12Android.png

device shell 'input tap 535 2132; input swipe 188 2110 265 1975 5600; input tap 74 73; sleep 1'
device exec-out screencap -p > Logs/ME12Stick.png
device shell 'input tap 535 2132; input swipe 188 2110 110 2260 12500; input tap 74 73; sleep 1'
device exec-out screencap -p > Logs/ME12Back.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-11 · Match personality · 29 December 2026

[Results](MatchLab.md#me-11--match-personality) · [Playtest](Playtest.md#me-11--match-personality) · [Live Android](captures/ME11Android.png) · [Staged late cue](captures/ME11Push.png) · [Staged plans](captures/ME11Plans.png) · seed 872101

Branch feature/me-11-match-personality. Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchTactics}.cs and MatchTactics.cs.meta, Simulation/Career/{AcademySeason,AcademyWeek,WorldCareer,WorldSquads}.cs, Presentation/UI/{AcademyHub,MatchScreen}.cs, Tests/EditMode/{FullMatchTests,CareerHonoursTests}.cs and Tests/PlayMode/{FixtureTests,SceneFlowTests}.cs under Assets/_Project. Updated docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and the three captures above. See Decisions for assumptions, including generated club preferences, coach effects, the 82nd minute threshold and transition duration.

Unity 6000.7.1f1 compiled and validated. 514 EditMode and 27 PlayMode passed with 1 and 7 explicit tests skipped in the standard runs. MatchCapture and MatchLab passed separately. Python checks, 20 paired save checks and attacking winger sweeps passed. Nonfatal CSSM_ModuleLoad warning. An early touchline press loop generated 1855 prompts in seed 872103. Limiting the initial press and turning inward near the boundary reduced this to 85 under the unchanged regression limit. Aerial replay initially failed to find a cross during the scripted career match. The test now starts at a repeatable byline possession, asserts AI selection and actual aerial contact, then checks replay and career isolation. An independent check found 15 natural aerial decisions over 20 matches.

Android arm64 SHA-256 066cdc39af703db0ff7a38aa45a4b19b1d268285e6e79941c2126a6e0581fa27. Verified v2 signature, offline install and pause styles in a live API 35 emulator fixture. No filtered Unity or AndroidRuntime errors. Late cue verified in Unity. Physical phones and iOS unverified. Next compare individual chances across club and manager profiles, particularly the drop in winger crosses.

Start with the ME-10 holdout CSVs. Wait for the menu before Android navigation.

```sh
cp Logs/MatchLab.csv Logs/ME11-before.csv && cp Logs/MatchStrikes.csv Logs/ME11-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME11-paired.log && grep -c "^Paired " Logs/ME11-paired.log
mkdir -p Logs/ME11-control && git archive b32a65e tests/Headless tests/Domain Assets/_Project/Core Assets/_Project/Simulation Assets/_Project/Gameplay/Movement Assets/_Project/Art/Resources/Glasswater/AfterHours.json data | tar -x -C Logs/ME11-control
for src in Logs/ME11-control .; do
  name=after; if [ "$src" != . ]; then name=before; fi
  if [ "$name" = before ]; then cp tests/Headless/{CreationSweep,Program}.cs "$src/tests/Headless/"; fi
  dotnet run --project "$src/tests/Headless" --configuration Release -p:UseSharedCompilation=false -- --winger-sweep --attack --holdout > "Logs/ME11-$name.txt" || exit 1
  tail -2 "Logs/ME11-$name.txt"
done
mkdir -p Logs/ME11-air
cp Logs/Probe6/Probe.csproj Logs/ME11-air/
cat > Logs/ME11-air/Program.cs <<'EOF'
using Touchline.Domain;
int chances=0,fixtures=0;
for(int seed=910201; seed<910221; seed++)
{
 var g=FullMatch.Start(seed,awayFixture:seed%2==0);
 int count=0;
 for(int step=0;!g.finished;step++){
  if(step>FullMatch.Half*3) throw new Exception();
  if(g.interval)g.NextHalf();
  if(g.pending){
   if(!g.defending && g.owner==FullMatch.User && g.inAir && g.restart==Restart.None)count++;
   g.Timeout();
  }
  g.Step();
 }
 if(count>0)fixtures++;
 chances+=count;
}
Console.WriteLine($"{chances} aerial decisions in {fixtures} of 20 matches");
EOF
dotnet run --project Logs/ME11-air -c Release -p:UseSharedCompilation=false
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME11-holdout.log
cmp Logs/ME11-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME11-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME11-Match-Personality-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME11-Match-Personality-arm64.apk && shasum -a 256 Touchline-Legacy-ME11-Match-Personality-arm64.apk | tee Touchline-Legacy-ME11-Match-Personality-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME11-Match-Personality-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME11-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME11-Match-Personality-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME11Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME11Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME11Match.png

device shell 'input swipe 74 73 74 73 230; sleep 1'
device exec-out screencap -p > Logs/ME11Android.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-10 · Defensive intelligence · 29 December 2026

[Results](MatchLab.md#me-10--defensive-intelligence) · [Playtest](Playtest.md#me-10--defending-a-through-ball) · [Android Full Match](captures/ME10Match.png)

Branch feature/me-10-defensive-intelligence. Changed Assets/_Project/Simulation/{MatchEngine/FullMatch,MatchEngine/MatchControl,Career/WorldCareer}.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, tests/Headless/CreationSweep.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and the Android capture. No presentation code changes. See Decisions for recovery rules, passing assumptions and save defaults. Focused seed 872101.

Unity 6000.7.1f1 compiled and validated. 504 EditMode and 27 PlayMode passed with 1 and 7 explicit tests skipped. MatchLab ran separately. Fixed two failures when Unity restored a missing passing profile as an empty array. The original unattended aerial replay no longer reached an aerial choice. A headless probe confirmed that calling every 30 simulated seconds when a teammate has possession created a real reception at tick 114675. Added this input to the aerial test, retaining contact and career isolation assertions. Python checks, paired headless checks and winger and creation sweeps passed. Nonfatal CSSM_ModuleLoad warning. See MatchLab for the additional 80 matches.

Android arm64 SHA-256 e844f0bbee9644644afcb4d5ea077848dbf17b759385e30de999bd3e66e724ae. Verified v2 signature, offline installation and live Full Match on a temporary API 35 emulator. No filtered Unity or AndroidRuntime errors. Tactical outcomes verified in simulation. Physical phone and iOS unverified. Next evaluate opportunity quality and shot volume in career squads before further balance tuning.

Start with the ME-09 holdout CSVs. Use c36bdd8 as the control with the same reporting columns. Wait for the menu before Android navigation.

```sh
cp Logs/MatchLab.csv Logs/ME10-before.csv && cp Logs/MatchStrikes.csv Logs/ME10-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME10-paired.log && grep -c "^Paired " Logs/ME10-paired.log
mkdir -p Logs/ME10-control && git archive c36bdd8 tests/Headless tests/Domain Assets/_Project/Core Assets/_Project/Simulation Assets/_Project/Gameplay/Movement Assets/_Project/Art/Resources/Glasswater/AfterHours.json data | tar -x -C Logs/ME10-control
for src in Logs/ME10-control .; do
  name=after; if [ "$src" != . ]; then name=before; fi
  if [ "$name" = before ]; then cp tests/Headless/{CreationSweep,Program}.cs "$src/tests/Headless/"; fi
  dotnet run --project "$src/tests/Headless" --configuration Release -p:UseSharedCompilation=false -- --winger-sweep --attack --holdout > "Logs/ME10-$name.txt" || exit 1
  tail -2 "Logs/ME10-$name.txt"
done
dotnet run --project Logs/ME10-control/tests/Headless --configuration Release -p:UseSharedCompilation=false -- --creation-sweep --holdout > Logs/ME10-before-creation.csv && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --creation-sweep --holdout > Logs/ME10-after-creation.csv
python - <<'PY'
import csv,collections,glob
for f in sorted(glob.glob('Logs/ME10-*-creation.csv')):
 t=collections.defaultdict(lambda:[0]*6); ids=set()
 for r in csv.DictReader(open(f)):
  ids.add((r["seed"],r["pace"]))
  for j,k in enumerate(('attempts','offsideTarget','reached','shots','intercepted','otherTeammate')): t[r['delivery']][j]+=int(r[k])
 print(f,len(ids),dict(t))
PY
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME10-holdout.log
cmp Logs/ME10-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME10-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
for variant in before after; do
  root=../..
  if [ "$variant" = before ]; then root=../ME10-control; fi
  dir=Logs/ME10-check-$variant
  mkdir -p "$dir"
  echo "<Project Sdk='Microsoft.NET.Sdk'><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup><ItemGroup><ProjectReference Include='$root/tests/Domain/Touchline.Domain.csproj'/></ItemGroup></Project>" > "$dir/check.csproj"
  cat > "$dir/Program.cs" <<'EOF'
using Touchline.Domain;
using System.Text.Json;
var pack=JsonSerializer.Deserialize<AcademyCatalogue>(File.ReadAllText("Assets/_Project/Art/Resources/Glasswater/Career.json"),new JsonSerializerOptions{IncludeFields=true});
int shots=0,goals=0,windows=0;
for(int seed=930201;seed<=930240;seed++)
foreach(bool away in new[]{true,false}){
 var g=FullMatch.Start(seed,Situation.League,away);
 g.homeSupportV1=pack.rotation.homeSupport;
 int attack=0;
 for(int n=0;!g.finished;n++){
  if(n>FullMatch.Half*3)throw new Exception();
  if(g.interval){g.NextHalf();continue;}
  if(g.pending){
   if(!g.defending) attack++;
   bool carry=!g.defending && g.restart==Restart.None && attack%3==1;
   var move=g.defending?MatchAction.Tackle:g.restart==Restart.Penalty?MatchAction.Shoot:carry?MatchAction.Carry:MatchAction.Pass;
   if(!g.Choose(move,0,carry?1000:0))throw new Exception();
  }
  g.Step();
 }
 shots+=g.shots.Sum();goals+=g.goals.Sum();windows+=attack;
}
Console.WriteLine($"shots {shots} goals {goals} windows {windows}");
EOF
  echo "$variant"
  dotnet run --project "$dir" -c Release -p:UseSharedCompilation=false || exit 1
done
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk && shasum -a 256 Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk | tee Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME10-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME10-Defensive-Intelligence-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME10Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME10Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME10Match.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-09 · Chance creation · 29 December 2026

[Results](MatchLab.md#me-09--chance-creation) · [Playtest](Playtest.md#me-09--chance-creation) · [Offline Android](captures/ME09Match.png)

Branch feature/me-09-chance-creation. Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/{Program,CreationSweep}.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and the Android capture. No presentation changes. See Decisions for the onside line, lead estimates, cutback timing and save compatibility. Focused replay seed 872101. Paired fixtures use seeds 910201–910220.

Unity 6000.7.1f1 compiled and validated. 496 EditMode and 27 PlayMode passed. One and seven explicit tests respectively skipped in standard runs. MatchLab ran separately. Python checks, 20 paired save checks, winger and creation sweeps passed. Nonfatal CSSM_ModuleLoad warning. The 60-match comparison uses synthetic ratings. Total direct shots rose from 1166 to 1239 but No. 7 had slightly fewer decisions in MatchLab. Next check defensive reactions and pass error against 95.7% through-ball completion.

Android arm64 SHA-256 24d7993c6d4752fe552050d83abcd181e9592e05ca5be3b9e989171f45756de8. Verified v2 signature, offline installation and live Full Match on temporary API 35 emulator after retrying menu navigation. No filtered Unity or AndroidRuntime errors. Tactical outcomes verified in simulation. Physical devices and iOS unverified.

Start with the ME-08 holdout CSVs from 04ecdf1. The comparison below copies only the new runner into the archived baseline. Wait for the Android menu before tapping.

```sh
cp Logs/MatchLab.csv Logs/ME09-before.csv && cp Logs/MatchStrikes.csv Logs/ME09-before-strikes.csv
mkdir -p Logs/ME09-control && git archive 04ecdf1 tests/Headless tests/Domain Assets/_Project/Core Assets/_Project/Simulation Assets/_Project/Gameplay/Movement Assets/_Project/Art/Resources/Glasswater/AfterHours.json data | tar -x -C Logs/ME09-control
for src in Logs/ME09-control .; do
  name=after; if [ "$src" != . ]; then name=before; fi
  if [ "$name" = before ]; then cp tests/Headless/{CreationSweep,Program}.cs "$src/tests/Headless/"; fi
  dotnet run --project "$src/tests/Headless" --configuration Release -p:UseSharedCompilation=false -- --winger-sweep --attack --holdout > "Logs/ME09-$name.txt" || exit 1
  tail -2 "Logs/ME09-$name.txt"
done
dotnet run --project Logs/ME09-control/tests/Headless --configuration Release -p:UseSharedCompilation=false -- --creation-sweep --holdout > Logs/ME09-before-creation.csv
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --creation-sweep --holdout > Logs/ME09-after-creation.csv
python - <<'PY'
import csv,collections,glob
for f in sorted(glob.glob('Logs/ME09-*-creation.csv')):
 t=collections.defaultdict(lambda:[0]*4); ids=set()
 for r in csv.DictReader(open(f)):
  ids.add((r["seed"],r["pace"]))
  for j,k in enumerate(('attempts','offsideTarget','reached','shots')): t[r['delivery']][j]+=int(r[k])
 print(f,len(ids),dict(t))
PY
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME09-paired.log && grep -c "^Paired " Logs/ME09-paired.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME09-holdout.log
cmp Logs/ME09-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME09-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME09-Chance-Creation-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME09-Chance-Creation-arm64.apk && shasum -a 256 Touchline-Legacy-ME09-Chance-Creation-arm64.apk | tee Touchline-Legacy-ME09-Chance-Creation-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME09-Chance-Creation-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME09-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME09-Chance-Creation-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME09Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME09Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME09Match.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-08 · Match balance · 29 December 2026

[Results](MatchLab.md#me-08--final-passes-and-keeper-balance) · [Playtest](Playtest.md#me-08--finishing-and-assists) · [Staged Unity report](captures/ME08Creation.png) · seed 872101

Branch feature/me-08-match-balance. Changed Assets/_Project/Simulation/{MatchEngine/FullMatch,Career/CareerHonours,Career/WorldCareer}.cs, Assets/_Project/Presentation/UI/{MatchScreen,CareerLegacyUI}.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,EditMode/CareerHonoursTests,PlayMode/FixtureTests}.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and the report capture. See Decisions for direct assist credit, keeper proxies, default save values and the remaining opportunity-based rating gap.

Unity 6000.7.1f1 compiled and validated. 486 EditMode and 27 PlayMode passed with 1 and 7 explicit tests skipped. MatchCapture and MatchLab passed separately. Python checks, 20 paired headless checks and both contact and winger sweeps passed. Nonfatal CSSM_ModuleLoad warning. Results use seeds 910201–910220 for fixtures. The scripted scoring gap remains. Next investigate final-third passes that fail to produce a shot across more squad strengths.

Android arm64 SHA-256 436f206f39bbe7a6685dfa26e2e20e101a158ccfc8484290dd33b0f64cf0ca02. Verified v2 signature, offline installation and live Full Match on temporary API 35 emulator. No filtered Unity or AndroidRuntime errors. International assist totals, season screen appearance, physical devices and iOS remain unverified.

Use the first two commands on a94ae7c after regenerating the ME-07 holdout CSVs. The older ME07-holdout-before.csv for historical context comes from ME-06. Run the rest on ME-08.

```sh
cp Logs/MatchLab.csv Logs/ME08-before.csv && cp Logs/MatchStrikes.csv Logs/ME08-before-strikes.csv
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --contact-sweep --holdout > Logs/ME08-keepers-before.txt
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME08-paired.log && grep -c "^Paired " Logs/ME08-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --contact-sweep --holdout > Logs/ME08-keepers-after.txt
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME08-holdout.log
cmp Logs/ME08-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for path in ('ME07-holdout-before','ME08-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+path+'.csv')))
 assert len(rows)==160
 for p in ('cpu','script','key'):
  def n(*fields): return sum(int(r[f]) for r in rows if r['policy']==p for f in fields)
  print(path,p,n('homeGoals','awayGoals'),n('homeShots','awayShots'),n('projectedOnFrame'),n('parries','catches'),n('attackWindows'))
PY
mkdir -p Logs/ME08-control && git archive a94ae7c tests/Headless tests/Domain Assets/_Project/Core Assets/_Project/Simulation Assets/_Project/Gameplay/Movement Assets/_Project/Art/Resources/Glasswater/AfterHours.json data | tar -x -C Logs/ME08-control
for src in Logs/ME08-control .; do
  name=after; if [ "$src" != . ]; then name=before; fi
  dotnet run --project "$src/tests/Headless" --configuration Release -p:UseSharedCompilation=false -- --winger-sweep --attack --holdout > "Logs/ME08-$name.txt" || exit 1
  tail -2 "Logs/ME08-$name.txt"
done
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME08-Match-Balance-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME08-Match-Balance-arm64.apk && shasum -a 256 Touchline-Legacy-ME08-Match-Balance-arm64.apk | tee Touchline-Legacy-ME08-Match-Balance-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME08-Match-Balance-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME08-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME08-Match-Balance-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME08Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME08Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME08Match.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-07 · Player involvement · 29 December 2026

[Playtest](Playtest.md#me-07--player-involvement) · [Paired results](MatchLab.md#me-07--player-involvement) · [Offline Android](captures/ME07Match.png)

Branch feature/me-07-player-involvement. Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and docs/captures/ME07Match.png. Initial tuning in Decisions. No UI or save schema changes. Reproduce timed runs in both halves with seed 872101. Comparison seeds 910201–910220.

Unity 6000.7.1f1 compiled and validated. 482 EditMode and 27 PlayMode passed with 1 and 7 explicit tests skipped. MatchLab ran separately. Python checks, 20 paired headless checks and both winger sweeps passed. Nonfatal CSSM_ModuleLoad warning. Full scripted and Key Moments possessions increased, but the Key Moments attack window count barely changed. Next test scoring across more squads and check repeated forward runs against human play.

Android arm64 SHA-256 9e26e19c492178752129a37bd0867bab49714a5a39d4c463cf1f8bb22de4eb81. Signature v2 verified. Offline API 35 emulator installed and reached Full Match after dismissing the Android immersive prompt and repeating navigation. No filtered Unity or AndroidRuntime errors. Deliberate forward input tested in simulation only. Physical phone and iOS unverified.

Run the first command on 70099c2 before switching to this version. Allow the Android menu to load before tapping.

```sh
TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME07-baseline.log && cp Logs/MatchLab.csv Logs/ME07-holdout-before.csv && cp Logs/MatchStrikes.csv Logs/ME07-holdout-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME07-paired.log && grep -c "^Paired " Logs/ME07-paired.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME07-holdout.log
cmp Logs/ME07-holdout-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
def load(f):
 with open('Logs/'+f+'.csv') as data:
  return {(r['seed'],r['away'],r['support'],r['policy']):r for r in csv.DictReader(data)}
a,b=load('ME07-holdout-before'),load('MatchLab')
assert a.keys()==b.keys() and len(a)==160
assert all(a[k]==b[k] for k in a if k[-1]=='cpu')
for policy in ('cpu','key','script'):
 keys=[k for k in a if k[-1]==policy]
 for src in (a,b):
  def n(*fields): return sum(int(src[k][f]) for k in keys for f in fields)
  print(policy,len(keys),n('shirt7Possessions'),n('attackWindows'),n('defenceWindows'),n('homeGoals','awayGoals'),round(100*n('completed')/n('passes'),2))
 print('more possessions',sum(int(b[k]['shirt7Possessions'])>int(a[k]['shirt7Possessions']) for k in keys))
PY
mkdir -p Logs/ME07-control && git archive 70099c2 tests/Headless tests/Domain Assets/_Project/Core Assets/_Project/Simulation Assets/_Project/Gameplay/Movement Assets/_Project/Art/Resources/Glasswater/AfterHours.json data | tar -x -C Logs/ME07-control
for src in Logs/ME07-control .; do
  name=after; if [ "$src" != . ]; then name=before; fi
  dotnet run --project "$src/tests/Headless" --configuration Release -p:UseSharedCompilation=false -- --winger-sweep --attack --holdout > "Logs/ME07-$name.txt" || exit 1
  tail -2 "Logs/ME07-$name.txt"
done
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME07-Player-Involvement-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME07-Player-Involvement-arm64.apk && shasum -a 256 Touchline-Legacy-ME07-Player-Involvement-arm64.apk | tee Touchline-Legacy-ME07-Player-Involvement-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME07-Player-Involvement-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME07-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME07-Player-Involvement-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME07Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME07Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME07Match.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-06 · Tactical intelligence · 29 December 2026

[Playtest](Playtest.md#me-06--tactical-intelligence) · [Unity cue](captures/ME06Offscreen.png) · [Android 11v11](captures/ME06Match.png) · fixture seed 872101

Branch feature/me-06-tactical-intelligence. Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/MatchScreen.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, Assets/_Project/Tests/PlayMode/{FixtureTests,SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the two captures above. Decisions records the assumed midfield tendencies and limits. The off-screen cue covers the one-two partner in possession only.

Unity 6000.7.1f1 compiled and validated. 474 EditMode and 27 PlayMode passed with 1 and 7 explicit tests skipped. Capture and MatchLab passed separately. The original league replay assumed a ground touch. A temporary headless probe reproduced an aerial receipt at tick 2078 and ground decision at 2093. Both replay paths now verify career isolation. Python checks and 20 headless paired checks passed with a CSSM_ModuleLoad warning.

MatchLab seeds 872101–872120 compared with ME-05. 160 matches including 80 CPU, 40 key and 40 scripted. Goals rose from 313 to 344, shots from 3064 to 3133. No. 7 possessions fell from 13744 to 12762 and Key Moments attack windows from 846 to 829. The 14,400 isolated strike rows matched exactly. Next measure winger involvement on fresh seeds before tuning. These fixtures do not establish season balance.

Android arm64 SHA-256 4f376077a3509e79e12226ed309fa7444ca867bc67f30039e3efa97637246104. Signature v2 verified. Installed offline on a temporary API 35 emulator and opened Full Match. No filtered Unity or AndroidRuntime errors. Cue verified separately in Unity. Physical phone controls and iOS unverified.

```sh
cp Logs/MatchLab.csv Logs/ME06-before.csv && cp Logs/MatchStrikes.csv Logs/ME06-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME06-paired.log && grep -c "^Paired " Logs/ME06-paired.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME06-lab.log
cmp Logs/ME06-before-strikes.csv Logs/MatchStrikes.csv && python - <<'PY'
import csv
for file in ('ME06-before','MatchLab'):
 rows=list(csv.DictReader(open('Logs/'+file+'.csv')))
 for policy in sorted(set(r['policy'] for r in rows)):
  subset=[r for r in rows if r['policy']==policy]
  def total(*keys): return sum(int(r[k]) for k in keys for r in subset)
  print(file,policy,len(subset),total('homeGoals','awayGoals'),total('homeShots','awayShots'),round(100*total('completed')/total('passes'),2),total('shirt7Possessions'))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME06-Tactics-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME06-Tactics-arm64.apk && shasum -a 256 Touchline-Legacy-ME06-Tactics-arm64.apk | tee Touchline-Legacy-ME06-Tactics-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME06-Tactics-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME06-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME06-Tactics-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2'
device exec-out screencap -p > Logs/ME06Menu.png
device shell 'input swipe 530 1680 530 1680 240; sleep 3'
device exec-out screencap -p > Logs/ME06Live.png
device shell 'input swipe 790 865 790 865 230; sleep 3'
device exec-out screencap -p > Logs/ME06Match.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-05 · Continuous play · 29 December 2026

[Playtest](Playtest.md#me-05--continuous-play) · [Run](captures/OneTwoRun.png) · [Return](captures/OneTwoReturn.png) · [Android rebound](captures/ME05Rebound.png) · seed 872101

Branch feature/me-05-continuous-play. Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/MatchScreen.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the three captures above. Short passes extend the existing overlap. The camera and clock stay linked through a return or rebound. See Decisions for initial distances and timing.

Unity 6000.7.1f1 compilation and validation passed. 469 EditMode and 26 PlayMode passed, with 1 and 7 explicit tests skipped respectively. Corrected an offside fixture that left the runner level with the ball. MatchCapture passed including Call and camera checks. Repeated capture after missing text in the first render. MatchLab passed with 160 matches and 14,400 strikes byte-identical to the previous CSVs. Python checks and 20 paired headless checks passed. CSSM_ModuleLoad warning during dotnet execution.

Android arm64 APK SHA-256 6db99c16658e72d6ad142cd2aef47a5f281e830c4ca311f327910bbc12e556a9. Verified v2 signature, offline install, launch and Rebound prompt on a temporary API 35 emulator. No filtered Unity or AndroidRuntime errors. One-two verified in Unity only. Physical two-thumb timing and iOS unverified. The partner can be outside the view on a lateral pass. Next check off-screen teammate awareness and pressure tuning.

```sh
cp Logs/MatchLab.csv Logs/ME05-before.csv; cp Logs/MatchStrikes.csv Logs/ME05-before-strikes.csv
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh MatchCapture && TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME05-lab.log
cmp Logs/ME05-before.csv Logs/MatchLab.csv && cmp Logs/ME05-before-strikes.csv Logs/MatchStrikes.csv
scripts/unity.sh MatchCapture
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME05-paired.log && grep -c "^Paired " Logs/ME05-paired.log
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME05-Linked-Play-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME05-Linked-Play-arm64.apk && shasum -a 256 Touchline-Legacy-ME05-Linked-Play-arm64.apk | tee Touchline-Legacy-ME05-Linked-Play-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME05-Linked-Play-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME05-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME05-Linked-Play-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2; input swipe 522 1529 522 1529 240; sleep 3; input swipe 533 2112 533 875 500; sleep 2'
device exec-out screencap -p > Logs/ME05Menu.png
device shell 'input swipe 280 1530 280 1530 230; sleep 1.3'
device exec-out screencap -p > Logs/ME05Rebound.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-04 · Finishing, passing and crossing · 29 December 2026

[Results](MatchLab.md#me-04-finishing) · [Playtest](Playtest.md#me-04--finishing) · [Goal](captures/ME04Result.png) · [Save](captures/ME04Central.png) · seed 872101

Branch feature/me-04-finishing. Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchControl,ShotContact}.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/{Program,ContactSweep}.cs, README.md, docs/{Decisions,DevelopmentStatus,MatchLab,Playtest,Touchline-v1/Backlog}.md and both captures. Keeper response, AI shot selection, delivery error and recovery checks are documented in Decisions. Existing joystick and charge controls retained per owner preference. No gameplay assets or roster changes.

Unity 6000.7.1f1 compiled and validated. 463 EditMode and 26 PlayMode passed. One explicit EditMode and seven explicit PlayMode tests skipped in standard runs. MatchCapture and MatchLab passed separately. The first keeper change broke the existing curl trial. Observed lateral changes now limit adjustment steps and the unmodified academy test passed. BootstrapAndMenuRoundTrip timed out during an interrupted run with a large clock jump. The unchanged PlayMode suite passed on rerun. Python checks, 24 attribute probes, shooting, placement and two contact sweeps and 20 paired save checks passed. The .NET build emitted a CSSM_ModuleLoad warning and completed successfully.

Signed arm64 Android APK SHA-256 c203ef4c5cc937e89b23ee94f4cbf517db65b8cafad930d952b9f74a582601a2. Verified v2 signature, offline installation, launch, aimed goal and central save on a temporary API 35 emulator. No filtered Unity or AndroidRuntime errors. Device controls, iOS, rated crosses on a phone and full-season scoring balance remain unverified. Monitor the lower AI scoring rate and weak keeper results. Next ME-05 should let the player continue a saved shot or return pass without losing the camera or steering.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --contact-sweep > Logs/ME04-after.csv && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --contact-sweep --holdout > Logs/ME04-contact-sweep.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --attribute-sweep > Logs/ME04-attribute-sweep.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --shot-sweep > Logs/ME04-shot-sweep.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --placement-sweep > Logs/ME04-placement-sweep.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --paired-matches > Logs/ME04-paired-matches.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
scripts/unity.sh MatchCapture
TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab
# Uses ME-02 lab CSV copies saved before the new run
python3 - <<'PY'
import csv
def load(name):
    with open("Logs/"+name+".csv") as f: return list(csv.DictReader(f))
a=load("ME04-reference-strikes")
b=load("MatchStrikes")
assert len(a)==len(b)==14400
assert [r for r in a if r['metres']!='10']==[r for r in b if r['metres']!='10']
print("All 9600 attempts beyond the close range unchanged")
for rows in (load("ME04-reference"),load("MatchLab")):
    for mode in ['cpu','script','key']:
        data=[r for r in rows if r['policy']==mode]
        print(mode,len(data), sum(int(r['homeGoals'])+int(r['awayGoals']) for r in data)/len(data))
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME04-Finishing-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME04-Finishing-arm64.apk && shasum -a 256 Touchline-Legacy-ME04-Finishing-arm64.apk | tee Touchline-Legacy-ME04-Finishing-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME04-Finishing-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME04-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME04-Finishing-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 4; device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2; input swipe 522 1529 522 1529 240; sleep 3; input swipe 268 880 268 880 220; sleep 1.5'
device exec-out screencap -p > Logs/ME04One.png
device shell 'input swipe 182 2313 182 2313 220; sleep 1.25; input swipe 959 1736 959 1736 225; sleep .5; input swipe 186 1956 284 1870 235; sleep .4; input swipe 895 1954 895 1954 790; sleep 1.5'
device exec-out screencap -p > Logs/ME04Result.png
device shell 'input swipe 182 2313 182 2313 220; sleep 1.25; input swipe 959 1736 959 1736 225; sleep .7; input swipe 895 1954 895 1954 720; sleep 1.6'
device exec-out screencap -p > Logs/ME04Central.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-03 · First touch and pressure · 29 December 2026

[How to play](Playtest.md#me-03--first-touch-and-pressure) · [Prepared carry](captures/PreparedTouch.png) · [Pressure and passing option](captures/LastPressure.png) · [Android scan](captures/ME03LongVerified.png)

On feature/me-03-first-touch changed Assets/_Project/Presentation/UI/{MatchPad,MatchScreen,ShoulderScan}.cs, Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and the three captures above. Seed 872101. Ground touch commands apply only after winning the incoming delivery. No change to the normal unqueued decision, live rating rules or the separate winger drill. This pass covers Touch and scan continuity. First-time pass and shot queuing in league play, manual foot selection, defensive scanning and physical two-thumb testing remain outside this change.

Unity 6000.7.1f1 compiled and validated. 451 EditMode and 26 PlayMode passed. One explicit EditMode and seven explicit PlayMode checks skipped in standard runs. MatchCapture passed separately. Confirmed replacement, reload, interception, delegation, held Scan through reception and the near pressure cue after a longer glance. Some Metal batch captures had oversized glyphs, including with direct graphics. Kept the original command and verified the final clean images visually. Headless checks and 20 paired saves passed. Chase CSV matched ME-02. The .NET tool emitted its CSSM_ModuleLoad warning and succeeded. Reference, specs and catalogue passed.

A first Android build showed a 13.6 m marker replacing the nearer threat. Fixed and retested with the second APK below. SHA-256 941e2345b915026d1df80413aa75755f4ced6dd061322a39eb58d99cac7343e7 and v2 signature verified. Both 230 ms and 650 ms right scans on Beat the Press reported the 2.2 m marker on an offline Android API 35 emulator. Filtered AndroidRuntime and Unity error check was empty. Incoming contact verified in Unity. No physical device or iOS verification. Next ME-04 should investigate close-range saves, pass weight and crosses.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/ME03-paired.log && grep -c "^Paired " Logs/ME03-paired.log && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --chase-sweep > Logs/ME03-chase.csv && cmp Logs/ME02-chase.csv Logs/ME03-chase.csv
scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME03-Touch-Scan-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME03-Touch-Scan-arm64.apk && shasum -a 256 Touchline-Legacy-ME03-Touch-Scan-arm64.apk | tee Touchline-Legacy-ME03-Touch-Scan-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME03-Touch-Scan-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME03-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME03-Touch-Scan-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device shell 'input swipe 920 500 920 500 230; sleep 1; input swipe 522 2132 522 2132 230; sleep 2; input swipe 522 1529 522 1529 240; sleep 3; input swipe 533 2112 533 875 500; sleep 2'
device shell 'input swipe 836 1870 836 1870 230; sleep 2; input swipe 949 449 949 449 650; sleep .8'
device exec-out screencap -p > Logs/ME03LongVerified.png
device shell 'input swipe 170 2313 170 2313 280; sleep 1.4; input swipe 950 448 950 448 230; sleep .75'
device exec-out screencap -p > Logs/ME03QuickVerified.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-02 · Movement and defending · 29 December 2026

[Android training capture](captures/ME02Touch.png) · seed 872101 · Training Ground → Match review → 16 Beat the Press. Steer into the space on the left and tap Touch. Compare a short movement with full stick. The capture shows the next decision on a temporary Android API 35 emulator in airplane mode. Physical two-thumb input, perceived difficulty and iOS remain unverified.

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/ChaseSweep.cs, docs/{DevelopmentStatus,Decisions,MatchLab,Touchline-v1/Backlog}.md and docs/captures/ME02Touch.png. Shared speed curve, dribbling-based carry ceiling and a braking phase for a reversing marker. No save schema or random stream additions. See [movement evidence](MatchLab.md#me-02-movement-check).

Five new cases failed on the previous engine. Isolated the input comparison from other markers. After the change Unity 6000.7.1f1 compiled and validated, 447 EditMode and 26 PlayMode passed, one explicit EditMode and seven explicit PlayMode checks skipped in the standard suites. Separate MatchLab export passed. All 80 CPU rows and 14,400 controlled shots matched the earlier run, while the other 80 scripted matches responded to the movement change. Full-control carry retention was 86.7% (previously 85.8%) and Key Moments retention was 96.5% (95.8%). The small sample does not establish balance. Reference, specs, catalogue, both chase seeds, 24 attribute columns, headless checks and 20 paired saves passed. The .NET build emitted a CSSM_ModuleLoad warning but succeeded.

Android build, SHA-256 and v2 signature passed. Local APK checksum b7e5c7420a8fadaf4ea5b21b846d74d43a1130e46163b17744594cf5e2123b04. No Unity or AndroidRuntime errors in the filtered check. The first drag did not demonstrate movement in its capture. The repeated stick then Touch sequence advanced to the next decision. Next ME-03 should check first touches, aim and scan cues across drills and matches.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --chase-sweep > Logs/ME02-chase.csv
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --chase-sweep --holdout > Logs/ME02-holdout.csv && dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --paired-matches > Logs/ME02-paired.log && grep -c "^Paired " Logs/ME02-paired.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --attribute-sweep
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab > Logs/ME02-lab.log
# Comparison requires the archived ME-01 CSVs in Logs
cmp Logs/ME01-strikes.csv Logs/MatchStrikes.csv && python3 - <<'PY'
import csv
def read(path):
    with open(path) as f:
        return {(a["seed"],a["away"],a["policy"],a["support"]):a for a in csv.DictReader(f)}
before=read("Logs/ME01-key.csv")
after=read("Logs/MatchLab.csv")
assert before.keys()==after.keys()
cpu=[k for k in before if k[2]=='cpu']
assert len(cpu)==80 and all(before[k]==after[k] for k in cpu)
print("All 80 CPU fixtures identical")
PY
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ME02-Movement-arm64.apk && cmp Touchline.apk Touchline-Legacy-ME02-Movement-arm64.apk && shasum -a 256 Touchline-Legacy-ME02-Movement-arm64.apk | tee Touchline-Legacy-ME02-Movement-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ME02-Movement-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ME02-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ME02-Movement-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 522 2132 522 2132 230; sleep .85'
device exec-out screencap -p > Logs/ME02Training.png
sleep 1
device exec-out screencap -p > Logs/ME02Menu.png
device shell input swipe 522 1529 522 1529 240; sleep 3
device exec-out screencap -p > Logs/ME02Review.png
device shell input swipe 533 2112 533 875 500; sleep 2
device exec-out screencap -p > Logs/ME02Choices.png
device shell input swipe 836 1870 836 1870 230; sleep 1.3
device exec-out screencap -p > Logs/ME02Press.png
device shell 'input swipe 170 2313 170 2313 250; sleep 1.4; input swipe 900 1989 590 1560 310; sleep 1.2'
device exec-out screencap -p > Logs/ME02Carry.png
device shell 'input swipe 170 2313 170 2313 280; sleep 1.4; input swipe 191 1950 97 1810 440; input swipe 905 1970 905 1970 230; sleep 2'
device exec-out screencap -p > Logs/ME02Touch.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# ME-01 · Match laboratory · 29 December 2026

[Lab instructions and results](MatchLab.md) · GDD §§03, 04 and 22 · engine baseline 352a951 · feature/me-01-match-lab

Added reproducible Unity match and strike exports with validated reporting, and a .NET chase comparison. No simulation behaviour, UI, progression, game data or save schema changed. The live career catalogue supplies support modifiers. The bundled reference and live story checks agreed. The default lineups and scripted controls isolate specific interactions. A full league balance assessment, touch feel and animation need further work.

Changed paths include Assets/_Project/Tests/EditMode/MatchLabTests.cs and its .meta, scripts/{unity.sh,match_lab.py}, tests/Headless/{Program,ChaseSweep}.cs, README.md and docs/{MatchLab,DevelopmentStatus,Touchline-v1/Backlog}.md. No visual change, device build or screenshot. Editor 6000.7.1f1 compiled and validated. 440 EditMode passed and one explicit export skipped in that suite. 26 PlayMode passed and seven explicit tests skipped. The export passed separately. Both Python reference checks, specifications, catalogue, headless regression, 20 save/resume pairs, attribute and shot sweeps and both chase sweeps passed. The .NET tool emitted a CSSM_ModuleLoad warning but exited successfully and the default regression output matched the earlier run. Invalid settings were rejected. Removing or duplicating a fixture or shot caused the reporter to reject the data.

A single 1,020-match NUnit export wrote complete files but failed its 180-second timeout. The corrected wrapper ran the same inputs in five bounded batches with the original timeout. The combined 1,020 fixtures and 14,400 shot rows matched the first files byte for byte. A separate 160-fixture comparison included Key Moments. The 120 overlapping fixtures and repeated strike grid matched exactly. The lab does not include simulated seasons outside FullMatch, human decision delays, iOS or Android playtests.

Next ME-02 should test the two carry curves against the 603 mm difference at 85% input, then evaluate defender reaction after a turn. Revisit the weak home signal, match tempo and keeper contact in later phases. No balancing changes are implied by the diagnostic counts.

```sh
python tests/reference.py
(cd docs/Touchline-v1/reference && python3 tests/reference.py)
python tests/verify_specs.py
python scripts/career_data.py
bash -n scripts/unity.sh
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Validate
TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab
TL_KEYS=0 TL_FIRST=872101 TL_PAIRS=170 TL_STRIKES=200 scripts/unity.sh MatchLab
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --paired-matches
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --attribute-sweep
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --shot-sweep
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --chase-sweep
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false --no-build -- --chase-sweep --holdout
git diff --check
```

# Family film trial · 29 December 2026

[Playtest](Playtest.md#family-film-trial) · [Two generations](captures/TwoGenerations.png)

GDD §02. The child’s second drill adapts the inherited decision to the opposite shoulder and pressure. Older snapshots supply one frame. Missing footage leaves the standard trial intact. Club → Journal → Match memories stays available with a comparison alone.

Under Assets/_Project changed Simulation/Career/{AcademyEntrance,FamilyTeaching}.cs, Simulation/MatchEngine/FullMatch.cs, Presentation/UI/{AcademyHub,MatchScreen,StoryRoutes,TechniqueReplay}.cs and Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the capture above.

Unity 6000.7.1f1 compiled and validated. 439 EditMode and 26 PlayMode passed. Seven explicit tests skipped in the standard run. Capture passed separately with Malaysia first offer seed 872101. Fixed a duplicate test variable and a missing Journal link exposed by the initial runs. Reference, specs and catalogue passed.

Android API 35 emulator signed with Seraya Port Rovers offline. No Unity or AndroidRuntime errors in filtered check. Verified APK v2 signature and SHA-256 cfd4dbe3254435eb89fe9c32d71ca9b540347882c253a42679f36c7aab044d75. Comparison tested in Unity only. Physical devices, iOS and a full multi-season testimonial through the child trial remain unverified.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Two-Generations-arm64.apk && cmp Touchline.apk Touchline-Legacy-Two-Generations-arm64.apk && shasum -a 256 Touchline-Legacy-Two-Generations-arm64.apk | tee Touchline-Legacy-Two-Generations-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Two-Generations-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TwoGenerations-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Two-Generations-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 6; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/MirrorLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/MirrorSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Retirement testimonial · 29 December 2026

[Playtest](Playtest.md#retirement-testimonial) · [One last run](captures/LastRun.png) · [Career tribute](captures/TestimonialTribute.png)

GDD §§02, 08 and 22. data/familyLife.json, scripts/career_data.py and Assets/_Project/Art/Resources/Glasswater/Career.json add the provisional three-season legend threshold. Under Assets/_Project changed Simulation/Career/{AcademySeason,AcademyWeek,FamilyLife,SeasonContinuity}.cs, Simulation/MatchEngine/FullMatch.cs, Presentation/UI/{AcademyHub,MatchScreen,MatchdaySequence}.cs and Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and captures above. Retirement uses the existing celebration and child choice. The optional final match and club recognition are archived independently of competitive statistics.

Unity 6000.7.1f1 compiled and validated. 437 EditMode and 26 PlayMode passed. Seven explicit tests skipped in the standard run. Capture passed separately. Malaysia first offer seed 872101. The younger family fixture previews the match and skips to the selected successor. The veteran fixture stages three season records, age 33 and 137 goals, then runs through the final whistle. Separate tests cover actual scene exit and resume, duplicate prevention, unavailable parents, record isolation and sibling continuity. Reference, specification and catalogue checks passed.

Android API 35 emulator signed at Seraya Park Stars offline. No Unity or AndroidRuntime errors in the filtered check. Verified APK signature and SHA-256 2c1f4a60ec594a2459e8d596da059e19f09eb87222f487aff99abb44453d9deb. Retirement tested in Unity only. Physical devices, iOS, natural full-career pacing and an end-to-end manual film choice remain unverified. A mirrored academy trial and side-by-side film comparison are future work.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Last-Run-arm64.apk && cmp Touchline.apk Touchline-Legacy-Last-Run-arm64.apk && shasum -a 256 Touchline-Legacy-Last-Run-arm64.apk | tee Touchline-Legacy-Last-Run-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Last-Run-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/LastRun-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Last-Run-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 6; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/FarewellLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/FarewellSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Veteran career · 29 December 2026

[Playtest](Playtest.md#veteran-career) · [Veteran screen](captures/VeteranPath.png)

GDD §§12 and 22. Under Assets/_Project changed Simulation/Career/{AcademySeason,AcademyWeek,CareerProgression,FixtureRotation}.cs, Simulation/MatchEngine/FullMatch.cs, Simulation/Players/SquadLedger.cs, Presentation/UI/{AcademyHub,CareerToday,PlayerProfile}.cs and Tests/{EditMode/CareerHonoursTests,EditMode/FullMatchTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the capture above. Tracks knock count and latest recovery, with the existing two-day absence. The role trial stays within the playable right wing. No other position scenario sets or injury types added.

Unity 6000.7.1f1 compiled and validated. Final run 435 EditMode and 25 PlayMode passed. Seven explicit tests skipped in the standard run. Capture passed separately. Malaysia seed 872101, first offer, age 33 staged with 17 completed seasons. First capture revealed an unnecessary rehab reminder. Corrected the condition and rechecked. Tests cover league rollover, pace floor, one younger teammate per season, reserve rehab, player role switching and off-ball movement versus manual steering in both halves. Reference, specs and catalogue passed.

Android API 35 emulator installed the signed APK and signed at Seraya Gate Sporting offline. No Unity or AndroidRuntime errors in the filtered check. Verified signature and SHA-256 95d12b3247a67f258453bcc7a9d9be4b5a78c431e736430ae348780541a5d736. Veteran and rehabilitation paths tested in Unity only. Full natural career progression, physical devices and iOS remain unverified.

```sh
python tests/reference.py
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Veteran-Career-arm64.apk && cmp Touchline.apk Touchline-Legacy-Veteran-Career-arm64.apk && shasum -a 256 Touchline-Legacy-Veteran-Career-arm64.apk | tee Touchline-Legacy-Veteran-Career-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Veteran-Career-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/VeteranCareer-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Veteran-Career-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 6; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/VeteranLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/VeteranSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Manager meetings · 29 December 2026

[Playtest](Playtest.md#manager-meetings) · [Manager’s office](captures/ManagerOffice.png)

data/squadLife.json, scripts/career_data.py and Assets/_Project/Art/Resources/Glasswater/Career.json configure trust and request terms. Under Assets/_Project changed Simulation/Career/{SquadLife,TransferSaga,WorldFootball}.cs, Presentation/UI/{SquadRoomScreen,TransferScreen}.cs and Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the capture above. The existing managerial turnover and selection formulas remain in place. A tactical challenge changes trust through league results. No forced start, in-match positioning change or automatic transfer.

Unity 6000.7.1f1 compiled and validated. 427 EditMode and 25 PlayMode passed. Seven explicit tests skipped in the standard run. Capture passed separately. Malaysia first offer, seed 872101, league debut slot 16. The phone route opened the meeting and saved the inside-run challenge. Scroll for transfer terms. Simulation tests cover personal goals, bench deferral, loyalty to the new manager’s drill, No. 14 rivalry, loans and the longer bid deadline. Reference, spec and catalogue checks passed.

Android API 35 emulator installed the signed APK and signed at Seraya Gate Sporting offline. No Unity or AndroidRuntime errors in the filtered check. Verified signature and SHA-256 1bf16c9fb8ab361737ce6a78805206e6d2f822636fc851ce65155508dd7528ce. Manager meetings tested in Unity only. Physical devices, iOS and a full managerial transition playthrough remain unverified.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Manager-Meetings-arm64.apk && cmp Touchline.apk Touchline-Legacy-Manager-Meetings-arm64.apk && shasum -a 256 Touchline-Legacy-Manager-Meetings-arm64.apk | tee Touchline-Legacy-Manager-Meetings-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Manager-Meetings-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ManagerMeetings-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Manager-Meetings-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/OfficeLaunch.png
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/OfficeSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Press rivalry · 29 December 2026

[Playtest](Playtest.md#press-rivalry) · [Interview](captures/PressRival.png)

data/{media,lifestyle}.json, scripts/career_data.py and Assets/_Project/Art/Resources/Glasswater/Career.json tune interview stakes and sponsor terms. Under Assets/_Project changed Simulation/Career/{FootballMedia,Lifestyle}.cs, Presentation/UI/{CareerPhone,AcademyHub,LifestyleScreen}.cs and Tests/{EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the capture above. One columnist, a goal-and-win guarantee, passing redemption and an optional fan Q&A. Prototype fan points range from −10 to +10.

Unity 6000.7.1f1 compiled and validated. 423 EditMode and 25 PlayMode passed. Seven explicit tests skipped in the standard run. Capture passed twice. Initial batch image had oversized overlapping text. Unchanged rerun was readable. Scroll to see the full guarantee. Malaysia seed 872101 first offer, staged debut at slot 16. Simulation tests cover bench deferral, the two conditions, redemption, agreed sponsor terms and payment across reloads. Reference, specs and catalogue checks passed.

Android API 35 emulator signed at Seraya Vale United offline. No Unity or AndroidRuntime errors in the filtered check. APK signature and SHA-256 be61d4da679f371c2b7c18507771147aed5493a9504661a98184b193446fa1c7 verified. New interview and sponsor consequences tested in Unity only. Full-season balance, physical devices and iOS remain unverified.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Press-Rivalry-arm64.apk && cmp Touchline.apk Touchline-Legacy-Press-Rivalry-arm64.apk && shasum -a 256 Touchline-Legacy-Press-Rivalry-arm64.apk | tee Touchline-Legacy-Press-Rivalry-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Press-Rivalry-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/PressRivalry-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Press-Rivalry-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/PressLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/PressSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Fame follow-ups · 29 December 2026

[Playtest](Playtest.md#fame-follow-ups) · [The shirt returns](captures/ShirtReturns.png)

data/{fameEvents,fameReturns}.json and scripts/career_data.py define and check 12 branches. Assets/_Project/Art/Resources/Glasswater/Career.json packages the offline data. Changes under Assets/_Project include Simulation/Career/{AcademySeason,FootballFeed,PersonalLife}.cs, Presentation/UI/{LifeScreen,MatchCrowd}.cs and Tests/{EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs. Updated docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the capture above. One follow-up per opening choice. Older saves qualify only while the exact original journal entry remains. Attendance tuning is provisional.

Unity 6000.7.1f1 compile and validation passed. 420 EditMode and 25 PlayMode passed, seven explicit tests skipped by the standard run. Capture passed twice. First run showed overlapping glyphs in batch captures. An unchanged rerun rendered both invitations clearly. Cause unresolved. Malaysia seed 872101 first offer, staged slots 22 and 64. Checked saved choice, keeper clinic, +2 percentage points at home and unchanged away attendance. Reference, specs and catalogue passed.

Android API 35 emulator signed at Seraya Bridge United offline with no Unity or AndroidRuntime errors in the filtered log. Verified APK signature and SHA-256 82deb50a41178afd8c99b74638a19f79fcc0f7f8ddb3e2c52e321a238bb61bf1. Follow-ups tested in Unity only. Physical phone, iOS and season pacing remain unverified.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Fame-Followups-arm64.apk && cmp Touchline.apk Touchline-Legacy-Fame-Followups-arm64.apk && shasum -a 256 Touchline-Legacy-Fame-Followups-arm64.apk | tee Touchline-Legacy-Fame-Followups-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Fame-Followups-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FameFollowups-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Fame-Followups-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/FollowupLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/FollowupSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Off-pitch fame · 29 December 2026

[Playtest](Playtest.md#off-pitch-fame) · [First autograph](captures/FirstAutograph.png)

Six optional spotlight stories in data/fameEvents.json. scripts/career_data.py validates and packages them in Assets/_Project/Art/Resources/Glasswater/Career.json. Under Assets/_Project, Simulation/Career/{AcademySeason,GlasswaterGuide,PersonalLife}.cs and Presentation/UI/LifeScreen.cs share one offer across Today, Messages and the city. Existing outing saves track decisions including permanent declines. The weekly decline label refers to the outing slot. An ignored offer can recur. Updated Tests/EditMode/WorldFootballTests.cs, Tests/PlayMode/SceneFlowTests.cs and docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md. REP thresholds and effects are prototype tuning.

Unity 6000.7.1f1 compilation and validation passed. 419 EditMode, 25 PlayMode passed, seven explicit tests skipped in the standard run. Capture passed separately with Malaysia seed 872101, offer 0, slot 22, one appearance and trust 2. Checked the phone invitation, both previews on screen and saved response. The initial age fixture failed because the starting year moves with the calendar. Fixed the fixture to advance completed seasons. Reference, specification and catalogue checks passed.

Android API 35 emulator installed and launched the verified arm64 APK offline and signed at Seraya Gate Sporting. No Unity or AndroidRuntime errors in the filtered check. SHA-256 b40ccc7b3a51f03f40a782bf3f1cbde0d77e1401764c0d2d2a4c7c72bab66b03. Fame interaction verified in Unity only. Physical devices, iOS and full-season pacing remain unverified.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Off-Pitch-Fame-arm64.apk && cmp Touchline.apk Touchline-Legacy-Off-Pitch-Fame-arm64.apk && shasum -a 256 Touchline-Legacy-Off-Pitch-Fame-arm64.apk | tee Touchline-Legacy-Off-Pitch-Fame-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Off-Pitch-Fame-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/OffPitchFame-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Off-Pitch-Fame-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 3; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/FameLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/FameSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Dynamic match crowds · 29 December 2026

[Playtest](Playtest.md#match-crowds) · [Home goal](captures/CrowdHomeRoar.png) · [Away goal](captures/CrowdAwayRoar.png) · [Home walkout](captures/CrowdTunnel12.png) · [Away walkout](captures/CrowdAwayTunnel12.png) · [Home crowd](captures/CrowdBreak12.png) · [Away crowd](captures/CrowdAwayBreak12.png)

GDD §07. Assets/_Project/Presentation/UI/{AcademyHub,EyeView,FoundationScreen,MatchAudio,MatchCrowd,MatchScreen,MatchdaySequence}.cs, MatchCrowd.cs.meta, Presentation/Resources/Stadium.shader and Resources/Audio/{Terrace,Roar,Jeer}.wav with metadata implement turnout, goal reactions and crowd audio. Assets/_Project/Simulation/Career/WorldFootball.cs identifies local derbies. No match physics or scoring changes. Updated Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/crowd_audio.py, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and captures above.

Unity 6000.7.1f1 compiled and validated. 417 EditMode and 25 PlayMode passed, seven explicit graphics tests skipped in the standard run. MatchdayCapture passed separately. Malaysia seed 872101, first offer, slots 16 and 37. First home game drew 10,800 of 20,000. Staging 34 career goals raised turnout to 25,480 of 28,000 away. Both goal sequences were staged. The film test initially attempted to record a kickoff. Fixed the setup to enter open play. Tests cover attendance, derby pairings, hostile returns, film retention, audio asset loading, reaction decay, side changes and duplicate suppression.

The nine-second preview mixes the generated effects offline. It is not captured gameplay. The peak was −4.4 dB. In-game sound on device speakers, iOS and performance on physical devices are unverified. Old saves without crowd profiles fall back to current career data.

ARM64 development APK checksum, signature and ZIP integrity passed. A disposable API 35 emulator in airplane mode reached career signing and the opening week. No errors appeared in the filtered runtime logs. For the preview and APK copy, use fresh output paths.

```sh
python scripts/crowd_audio.py
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh MatchdayCapture && scripts/unity.sh PlayMode && scripts/unity.sh EditMode && scripts/unity.sh Validate
a=Assets/_Project/Presentation/Resources/Audio
ffmpeg -v error -n -stream_loop 1 -i "$a/Terrace.wav" -i "$a/Roar.wav" -i "$a/Jeer.wav" -filter_complex '[0:a]volume=0.14,afade=t=out:st=8:d=1[bed];[1:a]asplit=2[h][v];[h]volume=0.74,adelay=1250[home];[v]volume=0.26,adelay=5400[away];[2:a]volume=0.40,adelay=5400[boos];[bed][home][away][boos]amix=inputs=4:normalize=0' -t 9 Builds/Review/Stadium-Preview.wav
ffmpeg -hide_banner -i Builds/Review/Stadium-Preview.wav -af volumedetect -f null - 2>&1 | grep -E 'duration|mean_volume|max_volume'
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Match-Crowds-arm64.apk && cmp Touchline.apk Touchline-Legacy-Match-Crowds-arm64.apk && shasum -a 256 Touchline-Legacy-Match-Crowds-arm64.apk | tee Touchline-Legacy-Match-Crowds-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Match-Crowds-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/MatchCrowds-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Match-Crowds-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 3; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/CrowdLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/CrowdSigned.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Home grounds · 29 December 2026

[Playtest](Playtest.md#home-grounds) · [Home arrival](captures/GroundArrival.png) · [Away arrival](captures/GroundAwayArrival.png) · [Home tunnel](captures/GroundTunnel12.png) · [Away tunnel](captures/GroundAwayTunnel12.png) · [Home stands](captures/GroundBreak12.png) · [Away stands](captures/GroundAwayBreak12.png) · [Victory](captures/GroundWin12.png)

GDD §07. Under Assets/_Project, Presentation/UI/{AcademyHub,ClubStrip,EyeView,MatchScreen,MatchdaySequence}.cs and Presentation/Resources/Stadium.shader own the stadium presentation. Simulation/MatchEngine/{FullMatch,MatchControl}.cs and Simulation/Career/{AcademySeason,AcademyWeek,ClubCups,ClubSelection,FixtureRotation,WorldFootball}.cs implement home support. Tuning lives in data/rotation.json, checked by scripts/career_data.py and copied to Assets/_Project/Art/Resources/Glasswater/Career.json. Tests/EditMode/WorldFootballTests.cs and Tests/PlayMode/SceneFlowTests.cs provide the regression checks. Updated docs/Decisions.md, GameExperience.md, Playtest.md, DevelopmentStatus.md, Touchline-v1/Backlog.md and linked captures.

Unity 6000.7.1f1 compiled and validated. EditMode 417 passed, PlayMode 21 passed and seven explicit graphics checks skipped. MatchdayCapture passed separately. Malaysia 872101, first offer, slots 16 and 37. Checked Seraya Heights Pier and Seraya Cove Marsh, including staged half-time scenes. A controlled pass at 670 mm was collected only by the host in both halves after reload. Across 933 paired remote fixtures from Malaysia, England and Germany, hosts gained 199 goals in total, away goals were unchanged and visitors won 296 games. This does not measure live win rates. Review longer careers before locking the balance. The simulator can rebuild unsaved remote results differently. No new audio assets. Physical devices and iOS unverified.

ARM64 development APK checksum and signature passed. Offline API 35 emulator reached career signing and training, with no filtered runtime errors. Stadium visuals checked in Editor. Use fresh output names and a disposable 1080 × 2400 emulator.

```sh
python tests/reference.py
python scripts/career_data.py --write
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh MatchdayCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Home-Grounds-arm64.apk && cmp Touchline.apk Touchline-Legacy-Home-Grounds-arm64.apk && shasum -a 256 Touchline-Legacy-Home-Grounds-arm64.apk | tee Touchline-Legacy-Home-Grounds-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Home-Grounds-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/HomeGrounds-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Home-Grounds-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 4; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/GroundLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/GroundSigned.png
device shell 'input swipe 515 2140 515 2140 230; sleep .85; input swipe 515 2140 515 2140 230; sleep .85; input swipe 515 2140 515 2140 230; sleep .85'
device exec-out screencap -p > Logs/GroundDays.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Club colours · 29 December 2026

[Playtest](Playtest.md#club-colours) · [Home](captures/ClubColoursMatchdayHomeStrip.png) · [Away](captures/ClubColoursMatchdayAwayStrip.png) · [Badges](captures/ClubColoursMatchdayArrival.png) · [Clash shirts](captures/ClubColoursMatchdayTunnel12.png) · [Family](captures/ClubColoursFamilyLeague33.png)

GDD §§07, 08 and 15, ART014 partial. Stable club colours and badges in Assets/_Project/Presentation/UI/ClubStrip.cs and meta, AcademyHub.cs, AppearanceStudio.cs, Wardrobe.cs, PlayerIdentity.cs and CareerConversation.cs. MatchPlayer.cs, EyeView.cs, MatchScreen.cs and Presentation/Resources/Stadium.shader apply fixture colours. MilestoneAlbum.cs, MilestoneStage.cs, CareerLegacyUI.cs and ClubStoryScreen.cs retain club context. Updated Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/unity.sh, docs/Decisions.md, GameExperience.md, Playtest.md, Touchline-v1/Backlog.md, DevelopmentStatus.md and linked captures.

Unity 6000.7.1f1, Malaysia seed 872101, first offer, slot 16. Preview both shirts, cancel and verify save stability. Check the club colours in the tunnel and compare with the staged league celebration. The first fixture was green against pale mint. Added a hue test alongside brightness and corrected the dark fallback after the all-pairs test found a clash. The shader now explicitly exposes the colour vectors for test inspection. Compilation and validation passed after correcting a colour type ambiguity. 414 EditMode and 21 PlayMode passed with seven explicit captures skipped in the standard run. MatchdayCapture, MilestoneCapture and Capture passed separately. Reference, spec and catalogue checks passed.

UI badges use eight original motifs. Shirt meshes keep their existing small chest emblems, shared cut and trim shapes. Generated teams can share motifs. National teams, keepers and training pullovers retain their prior colours. Old records without structured club information retain the legacy palette. Physical devices and iOS unverified.

Offline Android API 35 emulator, random first Malaysia offer. Verified the signed ARM64 development APK and checksum. [Offer](captures/ClubColoursKitOffer.png) · [Signed](captures/ClubColoursKitSigned.png) · [Home](captures/ClubColoursKitWardrobe.png) · [Away](captures/ClubColoursKitAway.png). No filtered runtime errors. Earlier Editor batch captures intermittently showed missing or corrupt text, including one tunnel assertion failure and one navigation run that passed despite unreadable offer text. Inspected readable repeats and Android screens. The Editor issue remains open. Use a fresh output name and disposable emulator for these commands.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
bash -n scripts/unity.sh
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchdayCapture && scripts/unity.sh MilestoneCapture && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Club-Colours-arm64.apk && cmp Touchline.apk Touchline-Legacy-Club-Colours-arm64.apk && shasum -a 256 Touchline-Legacy-Club-Colours-arm64.apk | tee Touchline-Legacy-Club-Colours-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Club-Colours-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
scripts/unity.sh Capture
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ClubColours-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Club-Colours-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 4; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/KitLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85'
device exec-out screencap -p > Logs/KitOffer.png
device shell 'input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/KitSigned.png
device shell 'input swipe 935 2310 935 2310 230; sleep .85; input swipe 882 2020 882 2020 230; sleep .85; input swipe 862 510 862 510 230; sleep .85'
device exec-out screencap -p > Logs/KitWardrobe.png
device shell 'input swipe 515 1300 515 1300 230; sleep .85'
device exec-out screencap -p > Logs/KitAway.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Historical outfits and family milestones · 29 December 2026

[Playtest](Playtest.md#career-milestones) · [Player’s award](captures/HistoricalMeridian.png) · [Family league replay](captures/FamilyLeague33.png) · [Family Rising Star](captures/FamilyRisingStar33.png)

ART014 and TL010-B partial. In Assets/_Project/Presentation/UI, MilestoneAlbum.cs and its meta add per-save outfit history. AcademyHub.cs, CareerLegacyUI.cs, CupScreen.cs, ClubStoryScreen.cs and MilestoneStage.cs record and replay earned outfits and expose the family album. Changed Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/unity.sh, docs/Decisions.md, GameExperience.md, Playtest.md, Touchline-v1/Backlog.md, this log and the captures above. No simulation changes.

Malaysia seed 872101, first offer. Stage the first season with a custom face, long sleeves and pearl trim. Restore the default look, save and reopen. Check the portrait material, cycle the awards, then view the old league and Rising Star wins as generation two. The graphics fixture stages awards and a successor. Standard tests separately cover legacy saves, independent international and league outfits, multiple club cups, a confirmed transfer, repeated stores, reload and the child's empty honours. The transfer fixture initially attempted a move before the window opened. Advanced it to the season boundary.

The archive uses the current shared shirt assets and stores the available personal options. Only the most recent club departure per player is retained. Pre-update wins still use fallback visuals and cannot supply historical outfits for the family album. Real device and iOS review remain open.

Unity 6000.7.1f1 compilation and validation passed. EditMode 414 passed, PlayMode 20 passed and 7 explicit tests skipped. MilestoneCapture and Capture passed separately. Metal batch runs initially showed missing or oversized text. Both capture commands now use direct graphics mode and passed with unchanged pixel assertions. A running shell invocation encountered an EOF when the script changed during execution. Syntax check and fresh runs passed. ARM64 APK checksum and v2 signature verified. API 35 emulator installed and launched offline, created a career and reached Player → Honours with zero wins. Family replays were tested in Unity. Use a fresh output path and disposable emulator for the commands below.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MilestoneCapture && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh Capture
bash -n scripts/unity.sh
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Family-Album-arm64.apk && cmp Touchline.apk Touchline-Legacy-Family-Album-arm64.apk && shasum -a 256 Touchline-Legacy-Family-Album-arm64.apk | tee Touchline-Legacy-Family-Album-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Family-Album-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FamilyAlbum-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Family-Album-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/AlbumLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 935 2310 935 2310 230; sleep .85; input swipe 767 1460 767 1460 230; sleep .85'
device exec-out screencap -p > Logs/AlbumFresh.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career milestones · 29 December 2026

[Playtest](Playtest.md#career-milestones) · [Golden Meridian](captures/PrizeMeridian33.png) · [League](captures/PrizeLeague33.png) · [Club](captures/PrizeClubCup.png) · [International](captures/PrizeInternational33.png) · [Rising Star](captures/PrizeRisingStar33.png) · [Transfer](captures/PrizeTransfer33.png) · [Retirement](captures/PrizeRetirement33.png) · [Android](captures/MilestoneAndroid.png)

ART014 and TL010-B partial. Assets/_Project/Presentation/UI/MilestoneStage.cs and its meta, AcademyHub.cs, CareerLegacyUI.cs, CareerToday.cs, ClubStoryScreen.cs, CupScreen.cs and Foundation.uss add trophy lifts, award replays and farewells. No changes to simulation, award rules or saves. See Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/unity.sh, docs/Decisions.md, GameExperience.md, Playtest.md, Touchline-v1/Backlog.md and captures above.

CaptureMilestones uses Malaysia seed 872101 and the first offer. Stage four honours in year one, then rank two with no other wins, accept offer 1 and begin handover after 17 seasons. This checks presentation and replay integrity. It does not test voting. Replays use recorded age and current appearance. Historical faces and kits are not archived.

Unity 6000.7.1f1 compiled and validated. 414 EditMode and 19 PlayMode passed. Seven explicit graphics tests skipped in the normal run. MilestoneCapture, Capture and CityCapture passed separately. Corrected the rig arm mapping after seeing crossed arms. Intermittent missing Editor glyphs were absent in final captures. Review video contains 210 distinct frames across 10.5 seconds. ARM64 APK checksum and v2 signature verified. Offline API 35 emulator reached Player → Honours with all counters zero on a fresh career. No Unity or Android runtime errors logged in the filtered check. Earned ceremonies verified in Unity only. Physical Android and iOS untested.

Run from root with fresh output paths and a disposable emulator. Tap coordinates assume 1080 × 2400 and first launch.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && TOUCHLINE_MILESTONE_CLIP=1 scripts/unity.sh MilestoneCapture && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh CityCapture
ffmpeg -loglevel error -n -framerate 20 -i Logs/PrizeMeridian%02d.png -framerate 20 -i Logs/PrizeLeague%02d.png -framerate 20 -i Logs/PrizeRetirement%02d.png -filter_complex '[0:v][1:v][2:v]concat=n=3:v=1:a=0' -frames:v 210 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Milestones.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Milestones.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Milestones.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Milestones-arm64.apk && cmp Touchline.apk Touchline-Legacy-Milestones-arm64.apk && shasum -a 256 Touchline-Legacy-Milestones-arm64.apk | tee Touchline-Legacy-Milestones-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Milestones-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Milestones-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Milestones-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 5; device wait-for-device; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/MilestoneLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 935 2310 935 2310 230; sleep .85'
device exec-out screencap -p > Logs/MilestonePlayer.png
device shell 'input swipe 767 1460 767 1460 230; sleep .85'
device exec-out screencap -p > Logs/MilestoneAndroid.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career matchday · 29 December 2026

[Playtest](Playtest.md#career-matchday) · [Arrival](captures/MatchdayArrival.png) · [Tunnel](captures/MatchdayTunnel12.png) · [Half-time](captures/MatchdayBreak12.png) · [Win](captures/MatchdayWin12.png) · [Draw](captures/MatchdayDraw.png) · [Defeat](captures/MatchdayLoss.png)

ART014 and TL010-B remain partial. Changed Assets/_Project/Presentation/UI/{AcademyHub,MatchScreen,MatchdaySequence}.cs, MatchdaySequence.cs.meta and Foundation.uss, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/unity.sh, docs/{DevelopmentStatus,Decisions,Playtest,GameExperience,Touchline-v1/Backlog}.md and docs/captures/Matchday*.png. No simulation or save schema changes. The arrival is a manager briefing at the stadium. The tunnel stages six registered actors and the whistle shots focus on up to three. National coaches are country-based presentation presets. No new voice recordings or trophy ceremonies.

Unity 6000.7.1f1. CaptureMatchday uses Malaysia, seed 872101, first offer, slot 16. A new career match launches from the stadium. Check zero ticks after skipping, pause and resume without replaying the tunnel. Inject a report one tick before each whistle to exercise the real transitions with a 0–1 interval and 2–1 win. Validate changing the substitution request, one recorded result, draw, defeat, second-leg outcomes, shootout and reduced-motion bypass. This is staged test footage, not a full played fixture. The first graphics run showed an intermittent corrupted font despite passing input checks. It recurred on a later capture. Added checks for button text coverage, glyph spill and report overlap. Final checks and visual review passed. Root cause remains unresolved. Clip includes 180 gameplay frames over nine seconds.

Compile, Validate, 414 EditMode and 19 PlayMode passed. Six explicit graphics tests skipped headless. Matchday, menu and city graphics runs passed separately. Additional outcome assertions verified in a second compilation and MatchdayCapture run. Reference, specification and catalogue checks passed.

The signed development APK passed checksum and signature verification. Android API 35 offline emulator reached [arrival](captures/WalkoutStadium.png), [walkout](captures/WalkoutAndroid.png) and [automatic kickoff into a live duel](captures/WalkoutLive.png). No Unity or AndroidRuntime errors in filtered log. Whistle outcomes were checked in Unity. Physical devices and iOS untested. The final change after the APK build only expanded the Editor graphics assertions. Reproduce with fresh export filenames and a clean 1080 × 2400 emulator with the full-screen prompt.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && TOUCHLINE_MATCHDAY_CLIP=1 scripts/unity.sh MatchdayCapture && scripts/unity.sh Validate && scripts/unity.sh PlayMode && scripts/unity.sh EditMode && scripts/unity.sh Capture && scripts/unity.sh CityCapture
ffmpeg -loglevel error -n -framerate 20 -i Logs/MatchdayTunnel%02d.png -framerate 20 -i Logs/MatchdayBreak%02d.png -framerate 20 -i Logs/MatchdayWin%02d.png -filter_complex '[0:v][1:v][2:v]concat=n=3:v=1:a=0' -frames:v 180 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Matchday.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Matchday.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Matchday.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
scripts/unity.sh Compile && scripts/unity.sh MatchdayCapture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Walkout-arm64.apk && cmp Touchline.apk Touchline-Legacy-Walkout-arm64.apk && shasum -a 256 Touchline-Legacy-Walkout-arm64.apk | tee Touchline-Legacy-Walkout-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Walkout-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Walkout-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Walkout-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/WalkoutHome.png
device shell 'input swipe 545 73 545 73 210; sleep .6; input swipe 524 1980 524 301 290; sleep 1.2'
device exec-out screencap -p > Logs/WalkoutSchedule.png
device shell 'input swipe 530 1554 530 1554 230; sleep .85'
device exec-out screencap -p > Logs/WalkoutAdvance.png
device shell 'input swipe 532 881 532 881 230; sleep .85; input swipe 531 2142 531 2142 230; sleep .85'
device exec-out screencap -p > Logs/WalkoutStadium.png
device shell 'input swipe 548 2010 548 2010 210; sleep 1.8'
device exec-out screencap -p > Logs/WalkoutAndroid.png
device shell 'sleep 1'
device exec-out screencap -p > Logs/WalkoutLive.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Football conversations · 29 December 2026

[Playtest](Playtest.md#football-conversations) · [Training](captures/FootballTrainingTake18.png) · [Squad](captures/FootballSquadLife.png) · [Coach](captures/FootballLockersTake16.png) · [Question](captures/FootballInterviewTake17.png) · [Reply](captures/FootballInterviewTake63.png)

ART014 and TL010-B partial. Changed Assets/_Project/Presentation/UI/{AcademyHub,CareerConversation,CareerPhone,ConversationSpeaker,FootballScenes,SquadRoomScreen}.cs, FootballScenes.cs.meta and Foundation.uss, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{DevelopmentStatus,Decisions,Playtest,GameExperience,Touchline-v1/Backlog}.md and docs/captures/Football*.png. Original drawn settings and upper-body gestures reuse the existing rigs. No simulation or save schema changes. The microphone is a foreground graphic. No voice or full-body motion. Long conversations can require scrolling.

Unity 6000.7.1f1, CaptureMenu, Malaysia offer seed 872101, free afternoon slot 1 and post-match fixtures. Verified all four playable preview routes, immediate action availability and unchanged save data during each performance. First graphics run failed the existing Identity glyph check. The unchanged test passed on retry and after final layout changes. Intermittent missing text on that first run remains unexplained. Final compilation, validation, 414 EditMode and 19 PlayMode cases passed. Five graphics cases skipped headless. Separate menu and city runs passed. Review clip 780 × 1688 at 20 fps, 192 frames. Python reference, specifications and catalogue checks passed.

Android ARM64 checksum and signature verified. Installed offline on API 35 and opened the [weekly invitation](captures/FootballVisit.png) after signing in Malaysia. No Unity or AndroidRuntime error output in the filtered log. The interview and locker scenes were checked in Unity. Physical devices and iOS remain unverified. Use fresh export names and a clean 1080 × 2400 emulator for the taps below.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && TOUCHLINE_FOOTBALL_CLIP=1 scripts/unity.sh Capture && scripts/unity.sh Validate && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh CityCapture
ffmpeg -loglevel error -n -framerate 20 -i Logs/TrainingTake%02d.png -framerate 20 -i Logs/LockersTake%02d.png -framerate 20 -i Logs/InterviewTake%02d.png -filter_complex '[0:v][1:v][2:v]concat=n=3:v=1:a=0' -frames:v 192 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Football-Scenes.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Football-Scenes.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Football-Scenes.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FootballScenes-arm64.apk && cmp Touchline.apk Touchline-Legacy-FootballScenes-arm64.apk && shasum -a 256 Touchline-Legacy-FootballScenes-arm64.apk | tee Touchline-Legacy-FootballScenes-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FootballScenes-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FootballScenes-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-FootballScenes-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 7; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/FootLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 900 68 900 68 230; sleep .85; input swipe 530 745 530 745 230; sleep .85'
device exec-out screencap -p > Logs/FootballVisit.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Growing family · 29 December 2026

[Playtest](Playtest.md#growing-family) · [Infant](captures/FamilyInfant.png) · [Keepsake](captures/FamilyKeepsake.png) · [Little](captures/FamilyLittle.png) · [Junior](captures/FamilyJunior.png) · [Sibling](captures/FamilyJuniorSibling.png) · [Teen](captures/FamilyTeen.png) · [Adult](captures/FamilyGrown.png)

ART014 and TL010-B remain partial. Changed Assets/_Project/Presentation/UI/{CareerConversation,ConversationSpeaker,FamilyLifeScreen,LetterScreen}.cs, Simulation/Career/FamilyLife.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs and Art/Resources/Match/Story_{Infant,Little,Junior,Teen,Grown}{,Sibling}.fbx and metadata under Assets/_Project. Also changed scripts/{blender_speakers,blender_winger}.py, docs/{Decisions,DevelopmentStatus,Playtest,GameExperience,Touchline-v1/Backlog}.md and family captures.

Replay in CaptureMenu with Malaysia seed 872101, slot 2, seasons completed equal to the selected child's age plus four, no other contacts, and the teenager's missed promise set. At age five, switch birth order for the alternate sibling. For the newborn, save and keep the evening then open the home letter at slot 44. The initial test compile needed a qualified System.Array. Review caught adult eye proportions and a newborn's scrapbook report. The revised portraits and reports follow the selected age. No save schema, event rewards or family scheduling changes. Existing saved letter text stays intact.

The two designs are presets. Family mail uses the current successor portrait and preserves the original evening text. Childhood portraits do not constrain the editable playable successor. Performances are silent upper-body movements. Physical Android and iOS devices untested.

Unity 6000.7.1f1 compilation and validation passed. 414 EditMode and 19 PlayMode passed. Five graphics cases skipped in headless mode. Menu and city captures passed separately. Verified 36 speaker rigs, invitation previews, age-specific reports across save and reload, letter continuity and guest disposal. Exported 128 frames at 20 fps, 780 × 1688. Python reference, specification and catalogue checks passed. Android arm64 APK signature and checksum verified, startup and [No. 9](captures/ReactionsClub.png) checked on a disposable offline API 35 emulator. Family progression tested in Unity only.

Reproduce from the project root in zsh with fresh export names and a fresh emulator. Blender stages files only. Review the models before reimporting and retain the tracked metadata.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_speakers.py -- --family-only > Logs/FamilyCast.log 2>&1 || { tail -15 Logs/FamilyCast.log; exit 1; }; ls Builds/Art/Modular/Story_[A-Z]*.fbx | wc -l
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TOUCHLINE_FAMILY_CLIP=1 scripts/unity.sh Capture && scripts/unity.sh CityCapture
ffmpeg -loglevel error -n -framerate 20 -i Logs/InfantShot%02d.png -framerate 20 -i Logs/TeenShot%02d.png -filter_complex '[0:v][1:v]concat=n=2:v=1:a=0' -frames:v 128 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Growing-Family.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Growing-Family.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Growing-Family.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FamilyReactions-arm64.apk && cmp Touchline.apk Touchline-Legacy-FamilyReactions-arm64.apk && shasum -a 256 Touchline-Legacy-FamilyReactions-arm64.apk | tee Touchline-Legacy-FamilyReactions-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FamilyReactions-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FamilyReactions-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-FamilyReactions-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 8; device shell input swipe 920 500 920 500 230; sleep 1
device exec-out screencap -p > Logs/ReactionsLaunch.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 900 68 900 68 230; sleep .85; input swipe 530 745 530 745 230; sleep .85'
device exec-out screencap -p > Logs/ReactionsClub.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Two-character conversations · 29 December 2026

[Playtest](Playtest.md#two-character-conversations) · [Mei](captures/DuoFamilyEvening.png) · [Owen](captures/DuoDressingRoom.png) · [No. 9](captures/DuoSquadLife.png) · [Manager](captures/DuoManagerMeeting.png) · [Press](captures/DuoPressRoom.png) · [Bea](captures/DuoGlasswaterChance.png) · [Response](captures/DuoStreetResponse.png)

ART014 and TL010-B partial. Changed Assets/_Project/Presentation/UI/{ConversationSpeaker.cs and meta,AcademyHub.cs,AppearanceStudio.cs,CareerConversation.cs,CareerPhone.cs,CityAtmosphere.cs,Foundation.uss,SquadRoomScreen.cs,TransferScreen.cs,VenueArt.cs}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, scripts/{blender_speakers,blender_winger}.py, Assets/_Project/Art/Resources/Match/Story_*.fbx and metadata, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and docs/captures/Duo*.png. No save or simulation changes.

Replay CaptureMenu with Malaysia seed 872101, three completed seasons, slot 2, married to Mei Tan. The first test expected an empty stage after accepting her invitation. The acceptance opens a confirmation with Mei. The corrected test checks destruction of the original model, presence on confirmation and cleanup after exit. Verified immediate replies, guest mouth movement, camera stop, unchanged preview save and Reduce Motion. Blender generated 26 original characters. All passed rig and expression checks. Silent, procedural upper-body performances with shared gestures. Child-only and narrative beats still show the player alone. Physical devices and iOS untested.

Unity 6000.7.1f1 compilation and validation passed, 407 EditMode and 19 PlayMode passed, five graphics tests skipped in headless mode. Menu and city graphics captures passed separately. Exported a 64-frame, 3.2-second review clip at 780 × 1688. Reference, specification and catalogue checks passed.

Android arm64 development APK checksum and signature verified. On the offline API 35 emulator, Malaysia first offer, [No. 9 in Two cones](captures/DuoNine.png) had identical settled face pixels before and after a forced restart and Continue. No Unity or AndroidRuntime errors in the filtered log. The taps assume a fresh 1080 × 2400 emulator with the fullscreen prompt. Use a fresh filename for each new APK or video export.

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_speakers.py > Logs/StoryCast.log 2>&1 || { tail -15 Logs/StoryCast.log; exit 1; }; ls Builds/Art/Modular/Story_*.fbx | wc -l
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TOUCHLINE_CONVERSATION_CLIP=1 scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
ffmpeg -loglevel error -n -framerate 20 -i Logs/EveningShot%02d.png -frames:v 64 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Two-Characters.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Two-Characters.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Two-Characters.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TwoShot-arm64.apk && cmp Touchline.apk Touchline-Legacy-TwoShot-arm64.apk && shasum -a 256 Touchline-Legacy-TwoShot-arm64.apk | tee Touchline-Legacy-TwoShot-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TwoShot-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TwoShot-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-TwoShot-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 900 68 900 68 230; sleep .85'
device exec-out screencap -p > Logs/DuoInbox.png
device shell 'input swipe 530 745 530 745 230; sleep 4'
device exec-out screencap -p > Logs/DuoNine.png
device shell am force-stop com.touchlinelegacy.game && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1; sleep 12; device shell 'input swipe 525 1810 525 1810 230; sleep 1; input swipe 900 68 900 68 230; sleep .9; input swipe 530 745 530 745 230; sleep 4'
device exec-out screencap -p > Logs/DuoRestored.png
for f in Nine Restored; do ffmpeg -v error -i Logs/Duo$f.png -vf crop=292:280:155:430 -f md5 -; done
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career conversations · 29 December 2026

[Playtest](Playtest.md#career-conversations) · [Family](captures/ConversationFamilyEvening.png) · [Letter](captures/ConversationHomeLetter.png) · [Chance meeting](captures/ConversationGlasswaterChance.png) · [Reply](captures/ConversationStreetResponse.png) · [Coach](captures/ConversationDressingRoom.png) · [Manager](captures/ConversationManagerMeeting.png) · [Press](captures/ConversationPressRoom.png) · [Squad](captures/ConversationSquadLife.png) · [Turning point](captures/ConversationTurningPoint.png)

ART014 and TL010-B partial. Changed Assets/_Project/Presentation/UI/{CareerConversation.cs,CareerConversation.cs.meta,AcademyHub.cs,AppearanceStudio.cs,CareerPhone.cs,CityAtmosphere.cs,FamilyLifeScreen.cs,Foundation.uss,LetterScreen.cs,SquadRoomScreen.cs,TransferScreen.cs}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the linked captures. No simulation, data, source art or save schema changes. Existing NPC portraits are still illustrations. The 3D reaction uses the active player's age and look. Off-duty conversations without a deliberate outfit or identity use a temporary coral tee.

Reproduce the evening invitation with CaptureMenu, Malaysia seed 872101, Mei Tan married, three seasons completed, slot 2. Initial screenshots showed a default club shirt in personal events and little headroom. Updated the fallback and framing. Verified active camera movement, automatic stop, immediate choice availability, save neutrality and reduced motion. The optional 780×1688 silent clip uses 64 actual Unity UI samples at 20 fps. Python checks, compilation, validation, 18 PlayMode and both menu and city captures passed. Five graphics cases skipped in the headless PlayMode run. Next check expression readability on small physical phones and expand speaker poses. Physical Android and iOS unverified.

All 407 EditMode tests passed. The Android ARM64 APK passed SHA-256 and v2 signature verification. Offline API 35 emulator, 1080×2400. Opened the [first decision](captures/TalkDecision.png), chose Feed the forwards, verified removal from [the inbox](captures/TalkPledge.png), then inspected the [club invitation](captures/TalkRoom.png) and [dressing room](captures/TalkSquad.png). No Unity or AndroidRuntime errors in the filtered log. Replay on a disposable emulator with the full-screen notice. Offers vary. Use unused output filenames when repeating local exports.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && TOUCHLINE_CONVERSATION_CLIP=1 scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
ffmpeg -loglevel error -n -framerate 20 -i Logs/EveningShot%02d.png -frames:v 64 -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart Builds/Review/Touchline-Evening-Plans.mp4 && ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration Builds/Review/Touchline-Evening-Plans.mp4 && ffmpeg -v error -i Builds/Review/Touchline-Evening-Plans.mp4 -f framemd5 - | awk '!/^#/ {print $NF}' | sort -u | wc -l
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Conversations-arm64.apk && cmp Touchline.apk Touchline-Legacy-Conversations-arm64.apk && shasum -a 256 Touchline-Legacy-Conversations-arm64.apk | tee Touchline-Legacy-Conversations-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Conversations-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Conversations-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Conversations-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85'
device exec-out screencap -p > Logs/TalkToday.png
device shell 'input swipe 900 68 900 68 230; sleep .85'
device exec-out screencap -p > Logs/TalkInbox.png
device shell 'input swipe 530 512 530 512 230; sleep .85'
device exec-out screencap -p > Logs/TalkDecision.png
device shell 'input swipe 530 1563 530 1563 230; sleep .85; input swipe 897 67 897 67 230; sleep .85'
device exec-out screencap -p > Logs/TalkPledge.png
device shell 'input swipe 533 516 533 516 230; sleep .85'
device exec-out screencap -p > Logs/TalkRoom.png
device shell 'input swipe 413 2315 413 2315 230; sleep .85'
device exec-out screencap -p > Logs/TalkClub.png
device shell 'input swipe 251 1264 251 1264 230; sleep .85'
device exec-out screencap -p > Logs/TalkSquad.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Wardrobe · 29 December 2026

[Playtest](Playtest.md#wardrobe) · [Off duty](captures/KitWardrobe.png) · [Jacket](captures/KitVarsity.png) · [Sage](captures/KitSage.png) · [Pullover](captures/KitWearTraining.png) · [Matchday](captures/KitLongKit.png) · [Trial](captures/KitIntakeTrial.png) · [Story](captures/KitTurningPoint.png) · [Card](captures/KitPlayerTab.png)

TL008-B partial. Changed scripts/blender_winger.py, Assets/_Project/Art/Resources/Match/{Street07,Varsity07,Drill07,Sleeves07}.fbx with importer metadata, Assets/_Project/Presentation/UI/{AcademyHub,AppearanceStudio,EyeView,FamilyLifeScreen,MatchScreen,PlayerIdentity,PlayerProfile,Wardrobe}.cs, Wardrobe.cs.meta, Foundation.uss, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and linked captures. Original models preserved. Each variant uses the original rig and face channels. Blender 5.3.1 generated the new meshes, with a material use_nodes deprecation warning.

Unity 6000.7.1f1 compile and validation passed. 407 EditMode and 18 PlayMode passed. Five explicit graphics tests skipped in headless mode. The first menu capture lost all font glyphs on Identity. Repeating the same capture without changing the assertion passed. Menu and city captures passed separately. The cause of intermittent Editor glyph loss remains unverified. Added stronger PlayMode assertions after those captures and repeated compile, PlayMode and validation. Confirmed long sleeves in the academy trial and the pullover in a resumed lesson. Verified cancellation, jacket ownership and credits, slot reload and identical complete match output after cosmetic edits with seed 872101 and first Malaysian offer. The illustrated capture career uses a random first offer. Python reference, specifications and catalogue checks passed.

The jacket is wearable after the in-game Lifestyle purchase. Club kit remains the default off-duty selection for legacy saves without casual wear. Independent sock length, wrist tape and 3D lettering remain open. Next check garment clearance during full-speed animation on smaller Android and iOS handsets. Physical devices not tested.

ARM64 APK passed checksum and v2 signature verification. Offline API 35 emulator, 1080×2400. [Jacket](captures/KitJacket.png) · [Practice](captures/KitPractice.png) · [Selection](captures/KitSelected.png) · [Signed](captures/KitSigned.png) · [Restored tee](captures/KitRestored.png) · [Restored match kit](captures/KitRestoredMatch.png). Signed for Seraya Park Stars and verified both selections after a cold restart. No Unity or AndroidRuntime errors in the filtered log. Replay on a disposable emulator with the fullscreen notice. Blender stages assets under Builds/Art/Modular. The one-time import below assumes the new files do not already exist. Use the committed FBX and metadata for normal builds.

```sh
for name in Street07 Varsity07 Drill07 Sleeves07; do /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --python-exit-code 1 -P scripts/blender_winger.py -- --outfit "$name" > "Logs/$name.log" 2>&1 || { tail -12 "Logs/$name.log"; exit 1; }; ls -lh "Builds/Art/Modular/$name.fbx"; done
# One-time import on a checkout without the four wardrobe assets
python - <<'PY'
from pathlib import Path
u=Path('Assets/_Project/Presentation/UI')
import uuid,shutil
d=u.parents[1]/"Art/Resources/Match"
for name in ["Street07","Varsity07","Drill07","Sleeves07"]:
 dest=d/(name+".fbx")
 assert not dest.exists()
 shutil.copyfile(Path("Builds/Art/Modular")/dest.name,dest)
 lines=(d/"Glasswater07.fbx.meta").read_text().splitlines()
 lines[1]="guid: "+uuid.uuid4().hex
 Path(str(dest)+".meta").write_text("\n".join(lines)+"\n")
PY
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Wardrobe-arm64.apk && cmp Touchline.apk Touchline-Legacy-Wardrobe-arm64.apk && shasum -a 256 Touchline-Legacy-Wardrobe-arm64.apk | tee Touchline-Legacy-Wardrobe-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Wardrobe-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Wardrobe-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Wardrobe-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 880 1510 880 1510 230; sleep .85'
device exec-out screencap -p > Logs/KitMobile.png
device shell 'input swipe 460 1528 460 1528 230; sleep .9; input swipe 450 700 580 700 470; sleep .8'
device exec-out screencap -p > Logs/KitJacket.png
device shell 'input swipe 450 1402 450 1402 230; sleep .85; input swipe 540 341 540 341 230; sleep .85'
device exec-out screencap -p > Logs/KitPractice.png
device shell 'input swipe 876 340 876 340 230; sleep .85; input swipe 541 1360 541 1360 230; sleep .85; input swipe 533 1521 533 1521 230; sleep .85'
device exec-out screencap -p > Logs/KitSelected.png
device shell 'input swipe 775 1685 775 1685 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 540 816 540 816 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85'
device exec-out screencap -p > Logs/KitSigned.png
device shell am force-stop com.touchlinelegacy.game && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1; sleep 13; device shell 'input swipe 515 1810 515 1810 230; sleep 1; input swipe 943 2324 943 2324 230; sleep .9; input swipe 870 2030 870 2030 230; sleep 1'
device exec-out screencap -p > Logs/KitRestored.png
device shell 'input swipe 865 380 865 380 230; sleep .85'
device exec-out screencap -p > Logs/KitRestoredMatch.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Football identity · 29 December 2026

[Playtest](Playtest.md#football-identity) · [Trial kit](captures/ProfileIdentity.png) · [Everyday](captures/ProfileEveryday.png) · [Player](captures/ProfilePlayerTab.png) · [Presets](captures/ProfileCareerStudio.png)

TL008-B partial. Changed Assets/_Project/Presentation/UI/{PlayerIdentity.cs,PlayerIdentity.cs.meta,AcademyHub.cs,AppearanceStudio.cs,EyeView.cs,FootballerLook.cs,Foundation.uss,MatchScreen.cs,MatchdayMenu.cs,PlayerProfile.cs}, Presentation/Resources/Stadium.shader, Simulation/Career/{AcademyWeek,AcademyEntrance,CareerTechniques}.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs under Assets/_Project, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and linked captures. No source art or balance data changes.

Replay AppearanceIsLocalAndCosmetic with offer seed 872101, Malaysia first offer. The full fixture state is identical after changing physique, trim, clothing and face. ThreeIndependentCareersAndLastPlayed checks cancellation, accented text, markup filtering, foot lock and slot isolation. PreferredFootAppliesToTrialAndMatch covers unset, left and right. The menu capture starts a fresh career as Kai Azlan. Clubs vary. The first compile caught an unsupported TextField property. The first capture had broken glyphs and failed on a missing academy title. Using the existing title style fixed the missing title. Final captures were inspected visually.

The trial remains RW 07. The veteran preset changes features only. Casual wear shares the football mesh, physique uses torso width, and shirt lettering is shown on the card and reports only. Ambitions use existing records without rewards. No physical device or iOS verification. Next check player model clearance during close contact and test name entry on smaller phones.

Unity 6000.7.1f1 compile and validation passed. 407 EditMode and 14 PlayMode tests passed. Five graphics tests skipped in headless mode. Menu and city captures passed separately. Python reference, specs and catalogue checks passed. Android build passed SHA-256 and v2 signature verification. API 35 emulator in airplane mode, 1080×2400. [Keyboard](captures/ProKeyboard.png) · [Custom player](captures/ProDressed.png) · [Signing](captures/ProOffer.png) · [Player card](captures/ProCard.png) · [Slots](captures/ProSlots.png) · [Restored](captures/ProReload.png). Kai Azlan joined Seraya Park Stars, then retained both names, locked right foot, captaincy goal, build and clothing after a cold start. No Unity or AndroidRuntime errors in the filtered emulator log. Replay on a disposable emulator with the fullscreen notice and standard keyboard.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ProProfile-arm64.apk && cmp Touchline.apk Touchline-Legacy-ProProfile-arm64.apk && shasum -a 256 Touchline-Legacy-ProProfile-arm64.apk | tee Touchline-Legacy-ProProfile-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ProProfile-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ProProfile-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-ProProfile-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 250 1510 250 1510 230; sleep .85'
device exec-out screencap -p > Logs/ProCreate.png
device shell 'input tap 235 1060; sleep 1; input text Kai%sAzlan; sleep 1'
device exec-out screencap -p > Logs/ProKeyboard.png
device shell 'input tap 978 1430; sleep 1; input tap 727 1060; sleep 1; input text Azlan; sleep .8; input tap 978 1430; sleep 1; input swipe 241 1222 241 1222 230; sleep .8; input swipe 770 1222 770 1222 230; sleep .8; input swipe 183 1375 183 1375 230; sleep .8; input swipe 554 1375 554 1375 230; sleep .8; input swipe 844 1375 844 1375 230; sleep .9'
device exec-out screencap -p > Logs/ProDressed.png
device shell 'input swipe 770 1530 770 1530 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85'
device exec-out screencap -p > Logs/ProOffer.png
device shell 'input swipe 540 816 540 816 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85'
device exec-out screencap -p > Logs/ProCard.png
device shell am force-stop com.touchlinelegacy.game && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1; sleep 12; device shell 'input swipe 515 1990 515 1990 230; sleep 1'
device exec-out screencap -p > Logs/ProSlots.png
device shell 'input swipe 510 1624 510 1624 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85; input swipe 269 2087 269 2087 230; sleep .85'
device exec-out screencap -p > Logs/ProReload.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career appearance and family · 29 December 2026

[Playtest](Playtest.md#appearance-and-succession) · [Creator](captures/IdentityCareerStudio.png) · [Choice](captures/IdentitySuccessorChoice.png) · [Retirement](captures/IdentityRetirementPreview.png) · [Sibling](captures/IdentitySiblingRecord.png)

TL008-B and TL010-B partial. Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,AppearanceStudio.cs,AppearanceStudio.cs.meta,EyeView.cs,FamilyLifeScreen.cs,FootballerLook.cs,Foundation.uss,FoundationScreen.cs,MatchScreen.cs,PlayerProfile.cs}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the linked captures. Save fields are additive. Older saves inherit the exhibition look on first write. No historical age or appearance can be recovered for clips saved before this change.

Seed 872101, Malaysia first offer. Fixed a captured variable compile error, portrait clipping and an imported expression. A second Unity launch encountered a busy project and was rerun after the first closed. The match equivalence test initially compared an unregistered squad with a registered squad. With the normal world, market and rotation setup on both sides, full match JSON is identical across the edit. Cancel, undo, save, reload, family features, age snapshot, sibling selection and parent preservation passed. Unity 6000.7.1f1 compilation and validation passed, 404 EditMode and 14 PlayMode passed. Five graphics cases skipped in headless mode. Menu and city capture suites passed separately. Reference, spec and career fixture checks passed.

The ageing pass covers jaw and hair only. Name, shirt, physique, clothing, preferred foot and ambition setup remain open. Next test identity across the full trial and archived highlights on a physical handset. Physical Android and iOS unverified.

ARM64 APK verified by SHA-256 and APK Signature Scheme v2. API 35 emulator in airplane mode, 1080×2400. [Rotated age preview](captures/IdentityAge.png), [signed player](captures/IdentityCard.png), [restored appearance after cold launch](captures/IdentityRestored.png), [full body](captures/IdentityBody.png). Chestnut saved while previewing age 38, then restored at the correct career age of 16. No Unity or AndroidRuntime errors in the filtered log. Replay these commands on a disposable emulator with the initial full-screen notice. Offers vary.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Identity-arm64.apk && cmp Touchline.apk Touchline-Legacy-Identity-arm64.apk && shasum -a 256 Touchline-Legacy-Identity-arm64.apk | tee Touchline-Legacy-Identity-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Identity-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Identity-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Identity-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85'
device exec-out screencap -p > Logs/IdentityStart.png
device shell 'input swipe 547 1510 547 1510 230; sleep .85'
device exec-out screencap -p > Logs/IdentityStudio.png
device shell 'input swipe 200 1640 200 1640 210; sleep .7; input swipe 760 975 760 975 220; sleep .7; input swipe 760 975 760 975 220; sleep .7; input swipe 460 531 606 531 460; sleep 1'
device exec-out screencap -p > Logs/IdentityAge.png
device shell 'input swipe 800 1800 800 1800 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 545 760 545 760 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85'
device exec-out screencap -p > Logs/IdentityCard.png
device shell am force-stop com.touchlinelegacy.game && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1; sleep 11
device exec-out screencap -p > Logs/IdentityResume.png
device shell 'input swipe 525 1810 525 1810 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85; input swipe 540 2039 540 2039 230; sleep .85'
device exec-out screencap -p > Logs/IdentityRestored.png
device shell 'input swipe 270 1020 270 1020 230; sleep .85'
device exec-out screencap -p > Logs/IdentityBody.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career history and awards · 29 December 2026

[Playtest](Playtest.md#career-history-and-awards) · [Timeline](captures/LegacyTimeline.png) · [Vote](captures/LegacyVote.png) · [Trophy room](captures/LegacyHonours.png) · [Selection](captures/LegacySelection.png) · [New player](captures/HonoursNew.png) · [Award race](captures/HonoursRace.png) · [My story](captures/HonoursStory.png) · [First season](captures/HonoursFirst.png)

TL010-B partial. Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerLegacyUI.cs,CareerLegacyUI.cs.meta,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the eight linked PNGs. No simulation or save schema changes.

Initial tests caught a changed journal return destination and split family readout. Restored both. Final compilation, validation, reference, catalogue and specs passed. EditMode 404 passed. PlayMode 13 passed, 5 skipped. Capture and CityCapture passed separately. CaptureMenu uses seed 872101 and Malaysia first offer. A synthetic completed season with 22 wins, 22 goals and 9.0 average ran the real vote, won Rising Star and placed third in the world. Reading history preserved the save. Intermittent missing letters occurred in the initial Editor capture. Final inspected captures rendered correctly. Root cause unverified.

The ARM64 APK passed checksum and signature checks. Offline API 35 emulator opened the new career trophy room, award race, national selection, journal and first season. Selection showed 48 of 52. Completed seasons verified in Editor only. Physical Android and iOS unverified. Next check long careers on smaller screens.

Replay on a disposable 1080×2400 emulator with the fullscreen notice. Allow time for boot and launch. New offers vary.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Honours-arm64.apk && cmp Touchline.apk Touchline-Legacy-Honours-arm64.apk && shasum -a 256 Touchline-Legacy-Honours-arm64.apk | tee Touchline-Legacy-Honours-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Honours-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Honours-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Honours-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1810 525 1810 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 545 760 545 760 230; sleep .85; input swipe 943 2324 943 2324 230; sleep .85; input swipe 802 1449 802 1449 230; sleep .85'
device exec-out screencap -p > Logs/HonoursNew.png
device shell 'input swipe 520 1755 520 1755 230; sleep .85'
device exec-out screencap -p > Logs/HonoursRace.png
device shell 'input swipe 530 224 530 224 230; sleep .85; input swipe 796 1010 796 1010 230; sleep .85'
device exec-out screencap -p > Logs/HonoursNation.png
device shell 'input swipe 406 2309 406 2309 230; sleep .85; input swipe 479 1482 479 1482 230; sleep .85'
device exec-out screencap -p > Logs/HonoursStory.png
device shell 'input swipe 524 868 524 868 230; sleep .85'
device exec-out screencap -p > Logs/HonoursFirst.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Transfers, negotiations and press · 29 December 2026

[Playtest](Playtest.md#transfer-and-media-review) · [Offers](captures/MarketComparison.png) · [Manager](captures/MarketMeeting.png) · [Review](captures/MarketReview.png) · [Agent](captures/MarketCounter.png) · [Overseas](captures/MarketAbroad.png) · [News](captures/PostMatchNews.png) · [Press](captures/PostMatchPress.png)

TL010-B partial. Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,AgentScreen.cs,CareerPhone.cs,Foundation.uss,MarketScreen.cs,PhoneFeed.cs,TransferScreen.cs}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the eleven linked PNGs. Total weekly income includes the base allowance. No changes to negotiation rules, match outcomes or save schema.

Compilation, validation, reference, catalogue and specs passed. EditMode passed 404. PlayMode passed 13 with 5 skipped. Capture and CityCapture each passed separately. Replay CaptureMenu with Malaysia first offer, seed 872101. Midseason coach score 70. Tested transfer shortcut, matching rival pay, read-only comparison, manager responses, agent counter, signing, news and interview.

Offline Android API 35 simulator, signed ARM64 development APK, checksum verified. [Full time](captures/MarketResult.png) showed a 1–0 win and 12 of 14 passes. [Article](captures/MarketArticle.png) and fan reaction matched. [Interview](captures/MarketQuestion.png) produced [a public promise](captures/MarketPromise.png). Transfer flows were verified in the Unity Editor only. Physical phones and iOS unverified. Check the window on a short phone next.

Android replay assumes a fresh disposable 1080×2400 emulator with fullscreen notice. Allow time for boot, launch and simulation. Offers and results can vary.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TransferMedia-arm64.apk && cmp Touchline.apk Touchline-Legacy-TransferMedia-arm64.apk && shasum -a 256 Touchline-Legacy-TransferMedia-arm64.apk | tee Touchline-Legacy-TransferMedia-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TransferMedia-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TransferMedia-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-TransferMedia-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep 1.6; input swipe 525 1810 525 1810 230; sleep 1.6; input swipe 790 796 790 796 230; sleep 1.6; input swipe 537 747 537 747 230; sleep 1.6; input swipe 540 728 540 728 230; sleep 1.6; input swipe 545 760 545 760 230; sleep 1.6; input swipe 526 76 526 76 230; sleep 1.6'
device exec-out screencap -p > Logs/MarketSchedule.png
device shell 'input swipe 525 1550 525 1550 230; sleep .85; input swipe 530 877 530 877 230; sleep .85; input swipe 540 2155 540 2155 230; sleep .85; input swipe 540 2155 540 2155 230; sleep .85'
device exec-out screencap -p > Logs/MarketMatch.png
sleep 22
device exec-out screencap -p > Logs/MarketResult.png
device shell 'input swipe 533 2285 533 2285 230; sleep 1.6; input swipe 918 75 918 75 230; sleep 1.6; input swipe 874 1190 874 1190 230; sleep 1.6'
device exec-out screencap -p > Logs/MarketArticle.png
device shell 'input swipe 535 1660 535 1660 230; sleep .85'
device exec-out screencap -p > Logs/MarketQuestion.png
device shell 'input swipe 525 1745 525 1745 230; sleep .85; input swipe 905 74 905 74 230; sleep .85; input swipe 874 1190 874 1190 230; sleep .85'
device exec-out screencap -p > Logs/MarketPromise.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career inbox · 29 December 2026

[Playtest](Playtest.md#career-inbox) · [Inbox](captures/InboxHome.png) · [List](captures/InboxList.png) · [Event](captures/InboxDecision.png) · [After accepting](captures/InboxAfter.png) · [Coach](captures/InboxCoach.png) · [Letter](captures/InboxLetter.png)

TL010-B partial. Updated Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerPhone.cs,CityAtmosphere.cs,FamilyLifeScreen.cs,Foundation.uss,LetterScreen.cs}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{DevelopmentStatus,Decisions,GameExperience,Playtest,Touchline-v1/Backlog}.md and the six linked images. Presentation of existing events only. No new save fields, events or progression rules.

Compilation, validation, reference, catalogue and specs passed. EditMode 404 passed. PlayMode 13 passed with 5 skipped. Capture and CityCapture passed separately. InboxPreviewsDoNotSpendTimeAndPledgesPersist uses Malaysia, first offer, seed 872101. CaptureMenu verified priority of a pending evening promise. One Editor run showed missing letters despite passing assertions. Inspected fresh captures after a rerun. The cause remains open. Prioritise repeatable text-render checks.

ARM64 signature and SHA-256 passed. On an offline Android API 35 emulator, two Monday morning invitations became one after choosing Feed the forwards. Two cones remained. Physical devices and iOS unverified. Android steps assume a fresh disposable 1080×2400 emulator and fullscreen prompt. Offers vary.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Inbox-arm64.apk && cmp Touchline.apk Touchline-Legacy-Inbox-arm64.apk && shasum -a 256 Touchline-Legacy-Inbox-arm64.apk | tee Touchline-Legacy-Inbox-arm64.apk.sha256) && scripts/unity.sh Capture
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Inbox-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Inbox-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
device wait-for-device
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Inbox-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep 1.6; input swipe 525 1810 525 1810 230; sleep 1.6; input swipe 790 796 790 796 230; sleep 1.6; input swipe 537 747 537 747 230; sleep 1.6; input swipe 540 728 540 728 230; sleep 1.6; input swipe 545 760 545 760 230; sleep 1.6; input swipe 916 76 916 76 230; sleep 1.6'
device exec-out screencap -p > Logs/InboxHome.png
device shell 'input swipe 520 503 520 503 230; sleep .85'
device exec-out screencap -p > Logs/InboxDecision.png
device shell 'input swipe 529 1393 529 1393 230; sleep .85; input swipe 922 73 922 73 230; sleep .85; input swipe 560 723 560 723 230; sleep .85'
device exec-out screencap -p > Logs/InboxAfter.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Career preparation · 29 December 2026

[Playtest](Playtest.md#preparing-for-a-match) · [Drills](captures/PrepChoice.png) · [Preview](captures/PrepFinishing.png) · [Squad](captures/PrepRoom.png) · [Commitment](captures/RoomPreparation.png) · [Matchday](captures/MatchPreparation.png) · [Rotation](captures/RotationPreparation.png) · [Switch](captures/PrepSwitch.png) · [Resume](captures/PrepResume.png)

TL010-B partial. Updated Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerToday.cs,CityMap.cs,SquadRoomScreen.cs,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{DevelopmentStatus,Decisions,GameExperience,Playtest,Touchline-v1/Backlog}.md and the eight linked captures. No change to simulation or save schema.

Compilation, validation, reference, specs and catalogue passed. EditMode 404 passed. PlayMode 12 passed, 5 skipped. Separate Capture and CityCapture each passed. First Editor capture showed corrupted lettering even on unrelated pages. A fresh run rendered correctly on visual inspection. Root cause unconfirmed. Replay the signed Malaysia fixture with seed 872101 and first offer in CaptureMenu for the drill and matchday tests.

The signed ARM64 build passed checksum and signature checks. Offline API 35 emulator exercised Monday recovery, squad, drill preview and reselection, simulated Finishing, matchday fast-forward, kickoff, pause, new slot 2 and return to the same slot 1 fixture. Energy fell from 92 to 74 and fatigue rose from 0 to 10 as forecast. No check of exact animation frame continuity. Physical Android, iOS and international matchday layouts unverified. Prioritise small-screen and long competition name checks next.

Android replay targets a fresh 1080×2400 disposable emulator with the fullscreen prompt. Allow time for boot and launch. Offers and live match timing vary.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Preparation-arm64.apk && cmp Touchline.apk Touchline-Legacy-Preparation-arm64.apk && shasum -a 256 Touchline-Legacy-Preparation-arm64.apk | tee Touchline-Legacy-Preparation-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Preparation-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Preparation-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Preparation-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep 1.6; input swipe 525 1810 525 1810 230; sleep 1.6; input swipe 790 796 790 796 230; sleep 1.6; input swipe 537 747 537 747 230; sleep 1.6; input swipe 540 728 540 728 230; sleep 1.6; input swipe 545 760 545 760 230; sleep 1.6; input swipe 400 2310 400 2310 230; sleep 1.6; input swipe 275 1210 275 1210 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepRoom.png
device shell 'input swipe 130 2320 130 2320 230; sleep .85; input swipe 521 2077 521 2077 230; sleep .85'
device exec-out screencap -p > Logs/PrepMorning.png
device shell 'input swipe 514 2150 514 2150 230; sleep .85; input swipe 535 2160 535 2160 230; sleep .85'
device exec-out screencap -p > Logs/PrepChoice.png
device shell 'input swipe 294 1060 294 1060 230; sleep .85'
device exec-out screencap -p > Logs/PrepFinishing.png
device shell 'input swipe 540 1490 540 1490 230; sleep .85; input swipe 259 1065 259 1065 230; sleep .85; input swipe 519 2157 519 2157 230; sleep .85'
device exec-out screencap -p > Logs/PrepEvening.png
device shell 'input swipe 516 75 516 75 230; sleep .85'
device exec-out screencap -p > Logs/PrepSchedule.png
device shell 'input swipe 516 1870 516 1870 230; sleep .85'
device exec-out screencap -p > Logs/PrepAdvance.png
device shell 'input swipe 505 875 505 875 230; sleep 1.6; input swipe 536 2135 536 2135 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepStadium.png
device shell 'input swipe 542 2011 542 2011 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepKickoff.png
device shell 'input swipe 74 75 74 75 230; sleep .85'
device exec-out screencap -p > Logs/PrepPause.png
device shell 'input swipe 534 2280 534 2280 230; sleep 1.6; input swipe 542 2150 542 2150 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepResume.png
device shell 'input swipe 156 68 156 68 230; sleep 1.6; input swipe 489 1983 489 1983 230; sleep 1.6; input swipe 498 1840 498 1840 230; sleep 1.6; input swipe 790 796 790 796 230; sleep 1.6; input swipe 537 747 537 747 230; sleep 1.6; input swipe 540 728 540 728 230; sleep 1.6; input swipe 545 760 545 760 230; sleep 1.6; input swipe 158 72 158 72 230; sleep 1.6; input swipe 508 1975 508 1975 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepSwitch.png
device shell 'input swipe 503 1637 503 1637 230; sleep 1.6; input swipe 545 2130 545 2130 230; sleep 1.6; input swipe 548 2140 548 2140 230; sleep 1.6'
device exec-out screencap -p > Logs/PrepRestart.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Club, City and three careers · 29 December 2026

[Career slots](captures/TwoCareers.png) · [Club](captures/ClubSlots.png) · [City](captures/CitySlots.png)

Main menu → Career slots opens three local careers. Choosing an empty slot opens nation selection. Choosing a nation saves the shortlist. Occupied slots resume. Continue uses the last selected saved career. Existing nation careers occupy slot 1. Classic Glasswater remains separate. No delete or overwrite action.

Club shows the upcoming fixture and league form. City arrows browse destinations. Visit enters the selected location and City Guide follows the selection.

Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,MatchdayMenu.cs,CityExplore.cs,PlayerProfile.cs,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{DevelopmentStatus,Decisions,GameExperience,Playtest,Touchline-v1/Backlog}.md and the three linked PNGs.

Compile and validation passed. EditMode passed 404 before the final presentation polish. Final PlayMode passed 12 with 5 skipped. Capture and CityCapture passed separately. ThreeIndependentCareersAndLastPlayed checks all three saves, reload, City selection, calendar isolation and unreadable data. For repeatable signed-career coverage use the 872101 Malaysia first-offer fixture in SceneFlowTests. New career offers in the UI are random.

APK signature and checksum passed. Offline API 35 emulator preserved Seraya Gate Sporting, age 16, overall 69 from the prior APK. Slot 2 retained Seraya Cove City after a cold restart. The first emulator installation failed during startup and succeeded on retry. Physical Android, iOS, switching during suspended matches and multigenerational handovers across slots remain unverified. Test those next.

Run Android commands only on a disposable 1080×2400 emulator with the previous APK available. Allow boot and launch to finish before tapping.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh EditMode && scripts/unity.sh Validate && scripts/unity.sh Capture && scripts/unity.sh CityCapture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Careers-arm64.apk && cmp Touchline.apk Touchline-Legacy-Careers-arm64.apk && shasum -a 256 Touchline-Legacy-Careers-arm64.apk | tee Touchline-Legacy-Careers-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Careers-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Careers-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-PlayerProfile-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1960 525 1960 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 545 760 545 760 230; sleep .85; input swipe 940 2325 940 2325 230; sleep .85'
device exec-out screencap -p > Logs/BeforeSlots.png
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Careers-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell input tap 451 1980; sleep 2
device exec-out screencap -p > Logs/PickSlots.png
device shell 'input swipe 510 1630 510 1630 230; sleep 1.6; input swipe 944 2325 944 2325 230; sleep 1.6'
device exec-out screencap -p > Logs/AfterSlots.png
device shell 'input swipe 397 2310 397 2310 230; sleep 1.6'
device exec-out screencap -p > Logs/ClubSlots.png
device shell 'input swipe 678 2310 678 2310 230; sleep 1.6'
device exec-out screencap -p > Logs/CitySlots.png
device shell 'input swipe 150 74 150 74 230; sleep 1.6; input swipe 520 1970 520 1970 230; sleep 1.6; input swipe 504 1845 504 1845 230; sleep 1.6; input swipe 790 796 790 796 230; sleep 1.6; input swipe 537 747 537 747 230; sleep 1.6; input swipe 540 728 540 728 230; sleep 1.6; input swipe 545 760 545 760 230; sleep 1.6; input swipe 160 73 160 73 230; sleep 1.6; input swipe 530 1972 530 1972 230; sleep 1.6'
device exec-out screencap -p > Logs/TwoCareers.png
device shell am force-stop com.touchlinelegacy.game
device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 9
device shell 'input swipe 540 1810 540 1810 230; sleep 1.6; input swipe 940 2320 940 2320 230; sleep 1.6'
device exec-out screencap -p > Logs/ColdPlayer.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Player profile · 29 December 2026

TL010-B partial · [Player](captures/PlayerAndroid.png) · [Attributes](captures/AttributesAndroid.png) · [Playtest](Playtest.md#player-profile)

Player now leads with the club, rating, record and XP. Tap the record for national and practice details. Upgrade attributes appears when points are spendable. Off the pitch contains Family, lifestyle and budget. The illustration is shared title art. No simulation or save schema changes.

Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,PlayerProfile.cs,PlayerProfile.cs.meta,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,GameExperience,Playtest,Touchline-v1/Backlog}.md and the two captures above.

Reference, specs, catalogue, compilation and validation passed. PlayMode passed 11, skipped 5. Capture passed separately (1). PlayerUpgradesOnlyAfterConfirmation uses offer seed 872101, Malaysia, first offer, one point. It checks the mastery lock, cancel, confirm, reload and unchanged calendar. Android development build, checksum and signature passed. Offline API 35 emulator opened the profile, attributes, family and record using random offers. Physical devices and iOS unverified. Check short screens and long club names next. Replay taps assume a fresh 1080×2400 emulator with the fullscreen notice.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-PlayerProfile-arm64.apk && cmp Touchline.apk Touchline-Legacy-PlayerProfile-arm64.apk && shasum -a 256 Touchline-Legacy-PlayerProfile-arm64.apk | tee Touchline-Legacy-PlayerProfile-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-PlayerProfile-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/PlayerProfile-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-PlayerProfile-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1960 525 1960 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 545 760 545 760 230; sleep .85; input swipe 940 2325 940 2325 230; sleep .85'
device exec-out screencap -p > Logs/PlayerAndroid.png
device shell 'input swipe 535 1270 535 1270 230; sleep .85'
device exec-out screencap -p > Logs/AttributesAndroid.png
device shell 'input swipe 200 770 200 770 230; sleep .85; input swipe 865 770 865 770 230; sleep .85'
device exec-out screencap -p > Logs/MentalAndroid.png
device shell 'input swipe 530 220 530 220 230; sleep .85; input swipe 770 1690 770 1690 230; sleep .85'
device exec-out screencap -p > Logs/LifeProfileAndroid.png
device shell 'input swipe 515 876 515 876 230; sleep .85'
device exec-out screencap -p > Logs/ProfileFamily.png
device shell 'input swipe 945 2325 945 2325 230; sleep .85; input swipe 530 922 530 922 230; sleep .85'
device exec-out screencap -p > Logs/ProfileRecord.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Daily career navigation · 29 December 2026

TL010-B partial · [Playtest steps](Playtest.md#today) · [Menu](captures/CareerMenu.png) · [Today](captures/TodayPeriod.png) · [Club](captures/ClubNavigation.png) · [Stadium](captures/TodayStadium.png).

Time advances through the existing activity booking. The pinned Continue button opens a preview and names the next period, including tomorrow morning. Players may choose another activity when one is available. A match sends them to the stadium. Schedule exposes the complete week and longer skip. The phone now opens from Inbox. Club groups league, world football, story and dressing room. Start Career changes to Continue Career for a saved slot. Standalone activities moved to Training Ground.

Changed Assets/_Project/Presentation/UI/{AcademyHub,CareerPhone,CareerToday,MatchdayMenu}.cs and Foundation.uss, Assets/_Project/Tests/PlayMode/{CityViewTests,SceneFlowTests}.cs, README.md, docs/{DevelopmentStatus,Decisions,GameExperience,Playtest,Touchline-v1/Backlog}.md and docs/captures/{CareerMenu,ClubNavigation,TodayPeriod,TodayStadium,DaySecondEvening,DayWednesday,DayPlan}.png.

Replay seed 872101, Malaysia first offer. AdvanceMondayFromTodayWithoutSkippingPlans checks that Schedule toggles, cancelling a preview and browsing Club leave the save unchanged, choosing an alternative works, each confirmation advances one slot and the saved day is Tuesday after reopening. A local variable collision failed the first compilation and was corrected. Compilation, validation, ten standard PlayMode tests and Python checks passed. Five graphics tests are skipped by the regular command. Capture and CityCapture ran separately before the final plan artwork pass. The other three graphics suites and iOS were outside this check.

Android API 35 offline emulator, 1080×2400. Verified the development APK signature and checksum. Selected Asia, Malaysia and the first offer. Advanced through Monday, exited and reopened Tuesday. Updated the APK in place with the final [preview](captures/DayPlan.png). Tuesday persisted. Advanced to [Tuesday evening](captures/DaySecondEvening.png) and confirmed overnight recovery. Reopened [Wednesday morning](captures/DayWednesday.png). No filtered Unity or AndroidRuntime errors. Android draws fresh offers. The seeded test above is the deterministic replay. Next observe a first-time player on a physical phone without walking them through the buttons.

Verification commands follow. Use unused APK filenames for rebuilds. The first APK was built before polishing the plan screen. Both build commands now use the current source. Wait for the Android menu before each tap sequence and dismiss the initial fullscreen prompt only when present.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh Validate
scripts/unity.sh Capture && scripts/unity.sh CityCapture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerDay-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerDay-arm64.apk && shasum -a 256 Touchline-Legacy-CareerDay-arm64.apk | tee Touchline-Legacy-CareerDay-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerDay-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Today-arm64.apk && cmp Touchline.apk Touchline-Legacy-Today-arm64.apk && shasum -a 256 Touchline-Legacy-Today-arm64.apk | tee Touchline-Legacy-Today-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Today-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CareerDay-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-CareerDay-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 920 500 920 500 230; sleep .85; input swipe 525 1960 525 1960 230; sleep .85; input swipe 790 796 790 796 230; sleep .85; input swipe 537 747 537 747 230; sleep .85; input swipe 540 728 540 728 230; sleep .85; input swipe 545 760 545 760 230; sleep .85'
device exec-out screencap -p > Logs/DayMonday.png
device shell 'input swipe 530 2140 530 2140 230; sleep .85'
device exec-out screencap -p > Logs/DayConfirm.png
device shell 'input swipe 533 2140 533 2140 230; sleep .85; input swipe 538 2060 538 2060 230; sleep .85'
device exec-out screencap -p > Logs/DayAfternoon.png
device shell 'input swipe 540 2140 540 2140 230; sleep .85'
device exec-out screencap -p > Logs/DayEvening.png
device shell 'input swipe 531 2010 531 2010 230; sleep .85; input swipe 542 2142 542 2142 230; sleep .85; input swipe 140 78 140 78 230; sleep .85'
device exec-out screencap -p > Logs/DayReturn.png
device shell 'input swipe 520 1955 520 1955 230; sleep .85'
device exec-out screencap -p > Logs/DayTuesday.png
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-Today-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 14
device shell 'input swipe 520 1960 520 1960 230; sleep .85'
device exec-out screencap -p > Logs/DayResumed.png
device shell 'input swipe 526 2010 526 2010 230; sleep .85'
device exec-out screencap -p > Logs/DayPlan.png
device shell 'input swipe 540 2140 540 2140 230; sleep .85; input swipe 540 2010 540 2010 230; sleep .85; input swipe 540 2140 540 2140 230; sleep .85'
device exec-out screencap -p > Logs/DaySecondEvening.png
device shell 'input swipe 535 2012 535 2012 230; sleep .85; input swipe 538 2140 538 2140 230; sleep .85; input swipe 130 82 130 82 230; sleep .85; input swipe 530 1960 530 1960 230; sleep .85'
device exec-out screencap -p > Logs/DayWednesday.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Player controls and attribute checks · 29 December 2026

[Playtest guide](Playtest.md#touch-scanning-and-finishing) · seed 872101 · [Scan](captures/ScanAssist.png) · [Placement](captures/ShotArea.png). In the 18 FullMatch scenarios and playable fixtures, Touch now follows the stick in camera space. The right thumb supplies weight. Shots and passes use ball side and retain the striking foot in the animation. The amber area previews typical execution error. A remembered runner improves pass placement. Profiles now apply in matches, academy assessments and lessons. The separate original winger prototype shares the stick priority fix and retains its own FirstContact model.

Each of 24 single-column checks changed its measurement when moving from 35 to 90. First touch and dribbling affect ball separation. Short pass, long pass, crossing and heading affect placement. Finishing, balance, composure and weak foot affect the strike. Acceleration, speed, agility, stamina and strength affect movement, technique and shoulder duels. Tackling, positioning and anticipation change poke, contain and interception reach. Communication changes how long a call lasts. Scanning changes pass accuracy and memory duration. Keeper handling, reflexes, distribution and goal positioning affect catching, reaction delay, release and movement. These are isolated checks of effects, not a human balance assessment. The tests use the appropriate position for keeper ratings.

Normal shots, unmarked, 12 m, 75% power, aim (800,900), seeds 872101–872300. Each row totals 200.

| Finishing | Goals | Saves | Misses |
|---|---:|---:|---:|
| 35 | 38 | 41 | 121 |
| 55 | 50 | 35 | 115 |
| 75 | 77 | 21 | 102 |
| 90 | 137 | 3 | 60 |

During development the old exact penalty and scan targets conflicted with the requested dispersion. The technique test retains exact coordinates with a synthetic clean strike. Scan tests verify exact projected intent and bounded actual error. A rebound regression and a penalty drill hanging after a parry were corrected and retested. Unity compilation, validation, 404 EditMode tests, nine standard PlayMode tests, MatchCapture (18 situations) and EyeCapture passed. Five graphics suites were skipped in the regular PlayMode run. Only the two relevant graphics suites were rerun explicitly. Python checks, headless sweeps including holdout fixtures and paired match replays passed.

Changed paths under Assets/_Project include Presentation/UI/{AcademyHub,EyeView,MatchPad,MatchScreen,ReceiveControls,ShoulderScan,WingerGestures}.cs, Presentation/UI/Foundation.uss, Simulation/Career/{AcademyEntrance,AcademyWeek,CareerTechniques}.cs, Simulation/MatchEngine/{FullMatch,MatchControl,MatchFootwork,ShotContact}.cs and Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs. Also tests/Headless/Program.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/{ShotArea,ScanAssist}.png.

Android development build passed SHA-256 and APK signature verification. Installed offline on a temporary Android API 35 emulator. Drill 01, opposite drag after steering, [left](captures/TouchLeft.png) and [right](captures/TouchRight.png). Both new images are in docs/captures. These were sequential touch injections. Next verify simultaneous two-thumb play and balance on physical hardware. iOS untested. Replay commands assume 1080×2400 and a fresh emulator. Dismiss the fullscreen prompt only if present and wait for the menu. Use a fresh APK filename when rebuilding.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/TouchAccuracyRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/TouchAccuracy-$mode.log
tail -1 Logs/TouchAccuracy-$mode.log
done

dotnet run --project tests/Headless -c Release -p:UseSharedCompilation=false -- --placement-sweep

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/TouchAccuracy-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/TouchAccuracyHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/TouchAccuracyHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/TouchAccuracyHold-attack.log

dotnet run --project tests/Headless -c Release -p:UseSharedCompilation=false -- --attribute-sweep
scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TouchAccuracy-arm64.apk && cmp Touchline.apk Touchline-Legacy-TouchAccuracy-arm64.apk && shasum -a 256 Touchline-Legacy-TouchAccuracy-arm64.apk | tee Touchline-Legacy-TouchAccuracy-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TouchAccuracy-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TouchAccuracy-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-TouchAccuracy-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell input swipe 920 508 920 508 350; sleep 1.5
device shell input swipe 530 1530 530 1530 350; sleep 1.5
device shell 'input swipe 270 880 270 880 200; sleep 1.2; input swipe 188 1957 44 1957 280; sleep .2; screencap -p /data/local/tmp/Stick.png; input swipe 910 1978 989 1950 215; sleep 1.1; screencap -p /data/local/tmp/Carry.png; input swipe 910 1734 910 1734 170; sleep .55; input swipe 188 1957 352 1780 270; sleep .35'
sleep 12
device shell 'input swipe 180 2280 180 2280 200; sleep 1; input swipe 188 1957 44 1957 280; input swipe 910 1978 989 1950 215; sleep 1.2; input swipe 910 1734 910 1734 170; sleep .5; screencap -p /data/local/tmp/Left.png; input swipe 180 2280 180 2280 200; sleep 1; input swipe 188 1957 337 1957 280; input swipe 910 1978 832 1950 215; sleep 1.2; input swipe 910 1734 910 1734 170; sleep .5; screencap -p /data/local/tmp/Right.png'
device pull /data/local/tmp/Left.png Logs/TouchLeft.png; device pull /data/local/tmp/Right.png Logs/TouchRight.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Match control review · 28 December 2026

TL011-B partial · [Playtest route](Playtest.md#star-review) · seed 872101. Pause and resume preserve [aim, method](captures/ResumeAim.png), receiver and remaining decision time. Shirt numbers follow substitutions. HOLD distinguishes an idle pad from active charging. A shot stays committed. A high penalty previously showed Over the bar in flight and Shot wide after the goal kick. Both now use height at the line.

Changed Assets/_Project/Presentation/UI/{EyeView,MatchPad,MatchPlayer,MatchScreen,WingerGestures}.cs, Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, scripts/review.py, README.md, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/{ResumeAim,StarVerdict}.png.

Unity compiled and validated. 397 EditMode and nine regular PlayMode tests passed. Five skipped graphics tests passed separately including the 18-situation review. Earlier CityCapture and EyeCapture text checks failed intermittently and passed on rerun. Some Editor captures had garbled lettering. The offline review uses saved readable career captures. Checked 34 sections and 102 embedded images plus navigation and export in a simulated DOM. Python checks, 20 paired replays and headless sweeps passed. Normal shots scored 100/200 at 12 m, 10/200 at 25 m and 0/200 at 40 m in the controlled sweep. The shot sweep matched the prior log. These samples do not establish human difficulty.

[Android penalty result](captures/StarVerdict.png) · signed development APK verified via v2 and SHA-256, installed on an offline API 35 emulator. Drill 07, outside top left, Power, 680 ms hold. Both messages read Over the bar. No Unity or AndroidRuntime errors appeared in the filtered log. Next test simultaneous aiming and charging on hardware. iOS, external playtesting and release readiness remain open.

Commands below include the earlier graphics run (retry individual targets if interrupted) and the final verdict regression run. Use a fresh output name for another APK. Emulator coordinates assume 1080×2400 with the Android fullscreen prompt dismissed. Wait for the main menu before tapping.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/StarReviewRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/StarReview-$mode.log
tail -1 Logs/StarReview-$mode.log
done

cmp Logs/SeasonSweep.log Logs/StarReview-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/StarReview-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/StarReviewHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/StarReviewHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/StarReviewHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh CityCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate
python scripts/review.py --star
python - <<'PY'
from pathlib import Path
import json,base64,struct
text=Path('Builds/Review/Touchline-Star-Review.html').read_text()
rows=json.loads(text.split('const items=',1)[1].split(', el=id=>',1)[0])
assert len(rows)==34 and len({row[0] for row in rows})==34
for title,action,prompt,images in rows:
    assert title and action and prompt and len(images)==3
    for image in images:
        prefix,payload=image.split(',',1)
        data=base64.b64decode(payload, validate=True)
        assert prefix=='data:image/png;base64' and data.startswith(b'\x89PNG') and b'IEND' in data[-12:]
print(len(rows),'review sections,',sum(len(row[3]) for row in rows),'embedded PNGs')
PY
node <<'JS'
const page=require('fs').readFileSync('Builds/Review/Touchline-Star-Review.html','utf8')
const nodes=new Map()
let downloaded=''
function element(){return {add(){},append(){},click(){downloaded=this.download},replaceChildren(...frames){this.frames=frames}}}
const document={createElement:element,getElementById(key){if(!nodes.has(key))nodes.set(key,element());return nodes.get(key)}}
const {strict:assert}=require('assert')
const code=page.split('<script>')[1].split('</script>')[0]
new Function('document','Image','Option',code)(document,element,element)
assert.equal(nodes.get('title').textContent,'Match decisions')
nodes.get('note').oninput({target:{value:'Test feedback'}})
nodes.get('flag').onclick()
nodes.get('next').onclick()
assert.equal(nodes.get('title').textContent,'One on one')
nodes.get('prev').onclick()
assert.equal(nodes.get('note').value,'Test feedback')
assert.equal(nodes.get('state').textContent,'Flag')
nodes.get('save').onclick()
assert.equal(downloaded,'Touchline-review.txt')
console.log('PASS navigation, marking, notes and export handler in simulated DOM')
JS
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-StarPlaytest-arm64.apk && cmp Touchline.apk Touchline-Legacy-StarPlaytest-arm64.apk && shasum -a 256 Touchline-Legacy-StarPlaytest-arm64.apk | tee Touchline-Legacy-StarPlaytest-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-StarPlaytest-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/StarReview-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install -r Builds/Android/Touchline-Legacy-StarPlaytest-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell input swipe 530 1530 530 1530 350; sleep 2
device shell 'input swipe 293 1880 293 1880 200; sleep 1; input swipe 910 1734 910 1734 160; sleep .55; input swipe 188 1957 60 1820 310; input swipe 777 1652 777 1652 160; sleep .4; screencap -p /data/local/tmp/FinalPower.png; input swipe 887 1978 887 1978 680; sleep 6'
device exec-out screencap -p > Logs/FinalVerdict.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# After the whistle · 28 December 2026

TL010-B partial · [Coach and teammate](captures/Breakthrough.png). Seed 872101, Malaysia first offer, 30-minute start in place of No. 14, ten passes and a controlled 0–0 score. A 7.0 wing opportunity or an 8.0 club appearance can trigger one conversation per club season. A player can share the credit or promise a pass target. News and supporter reactions are public. Private follow-up waits for the next club appearance. Terms use the existing squad rules and personality modifiers. Transfer clears the old club conversation. Existing saves start without a conversation.

Changed data/rotation.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{Breakthrough,AcademyWeek,ClubCups,FixtureRotation,SquadLife}.cs and Breakthrough.cs.meta, Assets/_Project/Presentation/UI/{AcademyHub,CareerToday,CareerPhone,SquadRoomScreen}.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/Breakthrough.png.

Unity compilation, validation, portrait capture and 393 EditMode tests passed. Nine PlayMode tests passed and five visual tests were skipped by that command. Python and headless checks passed. Physical devices and long career frequency remain open. Next check player controls across reloads.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/StarReviewRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/StarReview-$mode.log
tail -1 Logs/StarReview-$mode.log
done

cmp Logs/SeasonSweep.log Logs/StarReview-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/StarReview-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/StarReviewHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/StarReviewHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/StarReviewHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
```

# Earning your place · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#earning-your-place) · [Coach invitation](captures/WingPlace.png)

The career follows No. 7. The coach handles lineups. The player can earn a place on the right when No. 14 is fatigued or unavailable. A 7.0 rating earns rotation minutes unless the full four-game review is due. The normal training recall and medical restrictions remain in force. Teammate availability uses stable club identities, a six-day window and automatic calendar recovery. See [selection rules](Decisions.md#earning-a-place-on-the-right-wing).

Changed data/rotation.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademyWeek,ClubCups,ClubSelection,FixtureRotation,SquadLife,WingPlace}.cs and WingPlace.cs.meta, Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/{AcademyHub,CareerToday,MatchScreen,SquadRoomScreen}.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/WingPlace.png.

Seed 872101. Malaysia first offer with a controlled two-day absence for No. 14, England with a midweek cup and Saturday league start. Controlled 6.9 and 7.0 ratings isolate the threshold. The initial 6.9 test unexpectedly earned recall through automatic training. Separated the rest-only case and asserted both outcomes. Checked the fourth review, clearance, forced teammate knock, recovery, reduced setbacks, missing starter or substitute and 990 regulation minutes after match reload. Unity compilation and validation passed, EditMode 390 passed, PlayMode 9 passed and five skipped, CaptureMenu separately passed. The other four capture suites were not run. Python reference, catalogue, specifications and .NET sweeps passed, including the shot baseline comparison.

Prototype limits include one simultaneous teammate injury, automatic recovery, full-game starter estimates for fixtures watched from the bench and no adjustment to teammate minutes on dismissal. No individual records for opponents. Physical phones, iOS, extended selection balance and alternate inputs remain unverified. Next, make a breakthrough feel personal with a post-match coach conversation and a reaction from the teammate competing for the position.

ARM64 APK passed SHA-256 and Android v2 signature checks. ADB reconnected after an initial startup miss. The API 35 emulator installed and launched the APK in airplane mode, signed a Malaysia offer and opened League. The filtered Unity and AndroidRuntime error log was empty. The opportunity itself was exercised in Unity. The taps assume 1080×2400 and the initial menu.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/WingPlaceRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/WingPlace-$mode.log
tail -1 Logs/WingPlace-$mode.log
done

cmp Logs/SeasonSweep.log Logs/WingPlace-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/WingPlace-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/WingPlaceHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/WingPlaceHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/WingPlaceHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-WingPlace-arm64.apk && cmp Touchline.apk Touchline-Legacy-WingPlace-arm64.apk && shasum -a 256 Touchline-Legacy-WingPlace-arm64.apk | tee Touchline-Legacy-WingPlace-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-WingPlace-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/WingPlace-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-WingPlace-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 534 2317 534 2317 350; sleep 1.5'
device exec-out screencap -p > Logs/WingAndroid.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Fixture rotation · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#fixture-rotation) · [Stadium](captures/Rotation.png)

The signed career tracks minutes across all competitions. After 90 minutes in the previous six days the coach allows up to 60, and after 150 up to 30. A club midfielder rotates with a reserve on limited dates. Choose a shorter shift or sit out a crowded club game. The energy and fatigue forecast includes a range for sprint effects. The first tuning pass uses a 15% seeded knock chance only at 150 combined minutes and at least 40 post-match fatigue, with reduced setbacks and managed returns exempt. See [decisions](Decisions.md#fixture-congestion-and-selection). Existing saves start without inferred load.

Changed data/rotation.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,ClubCups,ClubSelection,FixtureRotation,WorldFootball}.cs and FixtureRotation.cs.meta, Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/{AcademyHub,CareerToday,MatchScreen}.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/Rotation.png.

Seed 872101. The England run used controlled scores and auto recovery over 46 league rounds, with 52 starts and six rotation limits including cup play. A separate forced 100% risk fixture tests the return path and reduced setbacks. Match tests reload the rotated XI and advance to substitution windows. The Malaysia capture supplies 90 prior minutes and verifies that the confirmed rest records one unused game. Unity compiled and validated. EditMode 383 passed, PlayMode 9 passed with five capture tests skipped, CaptureMenu passed separately. Python checks, .NET headless sweeps and the shot baseline comparison passed. The four other visual suites were not run.

The club rotation uses a shared schedule proxy. The next step is to track individual teammate minutes and compare selection and downtime across seasons. Physical phones, iOS, alternate inputs and a full interactive season remain unverified.

Android ARM64 development build passed SHA-256 and v2 signature checks. A temporary API 35 emulator at 1080×2400 installed and launched it offline. Selected Malaysia, signed the first offer and opened League. No Unity or AndroidRuntime errors appeared in the filtered log. The emulator smoke check stops before rotation. Taps assume the test resolution and starting menu.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/RotationRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Rotation-$mode.log
tail -1 Logs/Rotation-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Rotation-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Rotation-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/RotationHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/RotationHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/RotationHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FixtureRotation-arm64.apk && cmp Touchline.apk Touchline-Legacy-FixtureRotation-arm64.apk && shasum -a 256 Touchline-Legacy-FixtureRotation-arm64.apk | tee Touchline-Legacy-FixtureRotation-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FixtureRotation-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FixtureRotation-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-FixtureRotation-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 534 2317 534 2317 350; sleep 1.5'
device exec-out screencap -p > Logs/RotationAndroid.png
device shell cmd connectivity airplane-mode; device logcat -d -s Unity:E AndroidRuntime:E|tail -6; device emu kill
```

# Club cups · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#club-cups) · [Draw](captures/CupDraw.png) · [Trophy lift](captures/CupLift.png)

Domestic draws include every division. Continental places go to the previous top-flight leader of each country in the region. Home and away legs use aggregate goals with no away-goals rule, followed by a single final. Deciding draws go directly to penalties. Only league fixtures advance the standings. Club cup games have their own appearance and goal totals. Automatic draws start in the career hub in round zero. Midseason upgrades wait until next season. Fixed-length legacy calendars remain unchanged.

Changed Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerProgression,ClubCups,ClubSelection,FootballMedia,SeasonContinuity,WorldCareer}.cs, Simulation/MatchEngine/FullMatch.cs, Presentation/UI/{AcademyHub,CareerPhone,CareerToday,CityMap,CupScreen,MatchScreen}.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs under the same project root, new script metadata, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/{CupDraw,CupLift,CupsAndroid}.png.

Seed 872101, Malaysia first offer for the opening draw and a controlled 2–1 final. Singapore's 14 league wins and three cup wins use controlled scores. Return-leg tests reload between fixtures and advance the match clock to stoppage time. The all-country test supplies a prior qualifier and checks fixture dates. The first test run exposed missing squad setup in the Singapore fixture. Enabled the same world rules as the hub, retaining the opponent identity assertion.

Unity compilation and validation passed. EditMode 376 passed. PlayMode 9 passed, 5 capture tests skipped. CaptureMenu separately passed twice. The first Editor render had overlapping text across several screens. The repeat produced legible images with the same code. The other four visual suites were not run. Python checks and .NET headless sweeps passed, including the shot baseline comparison. Physical phones, iOS, multi-decade cup balance, and a full interactive continental run remain unverified. Next, play through a congested season and tune the effect on fatigue and squad selection.

The Android ARM64 development APK passed SHA-256 and v2 signature checks. The temporary API 35 emulator reconnected after an initial ADB startup miss. In airplane mode at 1080×2400, signed the first Malaysia offer and opened [League → Club cups](captures/CupsAndroid.png). The Unity and AndroidRuntime error filter returned no entries. Emulator career seeds vary. The scripted taps below apply to this screen size and initial menu state.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ClubCupsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/ClubCups-$mode.log
tail -1 Logs/ClubCups-$mode.log
done

cmp Logs/SeasonSweep.log Logs/ClubCups-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/ClubCups-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/ClubCupsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/ClubCupsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/ClubCupsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ClubCups-arm64.apk && cmp Touchline.apk Touchline-Legacy-ClubCups-arm64.apk && shasum -a 256 Touchline-Legacy-ClubCups-arm64.apk | tee Touchline-Legacy-ClubCups-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ClubCups-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/ClubCups-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-ClubCups-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 12
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 534 2317 534 2317 350; sleep 1.5'
device shell input swipe 531 567 531 567 350; sleep 1.5
device exec-out screencap -p > Logs/CupsAndroid.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Transfer market · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#transfer-market) · [Deadline day](captures/OverseasOffers.png) · [Contract](captures/OverseasReview.png) · [New league](captures/OverseasLeague.png)

Assumptions for this increment are opening-window overseas player contracts at age 18+, one-season terms, a lower midseason fee ceiling for a flexible deal and a late buyer in the last three calendar slots. Club debits and credits stay separate from wages. The active pyramid replaces bottom managers unless a planned appointment is already due. International AI trades, long-term financial balancing, physical devices, alternate inputs and iOS remain unverified or open.

Changed data/market.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerHonours,ClubInvitations,ClubJourney,ClubSelection,SeasonContinuity,SquadLife,TransferMarket,TransferSaga,WorldCareer,WorldFootball,WorldSquads}.cs, Assets/_Project/Presentation/UI/{AcademyHub,AgentScreen,CareerPhone,CareerToday,ClubStoryScreen,MarketScreen,WorldScouting}.cs, both new script metadata files, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and portrait captures.

Unity compiled and validated. EditMode 370 passed including saved overseas deals, a loan season with controlled results through the return fixture boundary, club account conservation, manager dismissal and a cross-border homecoming. PlayMode 9 passed and 5 skipped. Explicit capture 1 passed using seed 872101, first Malaysia offer, controlled fourth-season deadline checkpoint and French contract. It confirmed the national team after reload. Reference, specification, catalogue, headless and holdout regressions passed including unchanged shot-sweep output. The new market paths were exercised in Unity.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/TransferMarketRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/TransferMarket-$mode.log
tail -1 Logs/TransferMarket-$mode.log
done

cmp Logs/SeasonSweep.log Logs/TransferMarket-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/TransferMarket-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/TransferMarketHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/TransferMarketHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/TransferMarketHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TransferMarket-arm64.apk && cmp Touchline.apk Touchline-Legacy-TransferMarket-arm64.apk && shasum -a 256 Touchline-Legacy-TransferMarket-arm64.apk | tee Touchline-Legacy-TransferMarket-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TransferMarket-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android ARM64 checksum and APK v2 signature passed. A fresh offline Malaysia career on a temporary API 35 emulator showed [Mara Vale’s market estimate](captures/MarketAgent.png) of 690 CR and a 63 CR weekly target. The filtered AndroidRuntime and Unity error log was empty. The emulator test covered the agent screen. The international move and loan were verified in Unity.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TransferMarket-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-TransferMarket-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'; device shell 'input swipe 539 1168 539 1168 350; sleep 1.5'
device shell input swipe 516 612 516 612 350
sleep 1.5
device exec-out screencap -p > Logs/MarketAgent.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# World scouting · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#world-scouting) · [Summer report](captures/WorldScouting.png) · [Next opponent](captures/WorldSquad.png)

All 64 countries can be scouted. One possible same-age domestic exchange per summer and country, excluding 1, 7 and 9. The existing 16-shirt cycle means players arrive at 16 and retire at 32. Manager names and preferences follow the four-year cycle. The active domestic pyramid applies a capped strength difference in simulated results. Other nations keep their established results model. Global award nominees now come from the top-flight squads. A player’s personal memories cover opposing starters in completed domestic appearances, including transfers. Existing signed careers begin trading the following summer.

Changed data/worldPlayers.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerHonours,SeasonContinuity,SquadLife,WorldCareer,WorldFootball,WorldSquads}.cs, Simulation/MatchEngine/FullMatch.cs, Presentation/UI/{AcademyHub,EyeView,FootballerLook,WorldScouting}.cs, Tests/EditMode/{CareerHonoursTests,FootballerLookTests}.cs and Tests/PlayMode/SceneFlowTests.cs under Assets/_Project, new script metadata and docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md with captures.

Unity compilation and validation passed. EditMode 364 passed including 20 England seasons of roster uniqueness and order independence, an exchange retaining its face code, saved rematches, incumbent face mapping and the 64-nation ballot after reload. PlayMode 9 passed and 5 skipped. Explicit capture passed 1 with a controlled Malaysia first offer at seed 872101, season four. Python reference, specification and catalogue checks and the existing headless regression and holdout runs passed. Headless regressions use the original fixture settings. New squad rules were tested in Unity. Physical devices, iOS, a long uninterrupted playthrough, visual comparison of a transferred actor in two live 3D games, performance across many generations and balance remain open.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/LivingWorldRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/LivingWorld-$mode.log
tail -1 Logs/LivingWorld-$mode.log
done

cmp Logs/SeasonSweep.log Logs/LivingWorld-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/LivingWorld-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/LivingWorldHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/LivingWorldHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/LivingWorldHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-LivingWorld-arm64.apk && cmp Touchline.apk Touchline-Legacy-LivingWorld-arm64.apk && shasum -a 256 Touchline-Legacy-LivingWorld-arm64.apk | tee Touchline-Legacy-LivingWorld-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-LivingWorld-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

ARM64 Android APK passed SHA-256 and v2 signature verification. A new offline Malaysia career on an API 35 emulator showed the [2026 transfer wire](captures/LivingScouting.png) and [Seraya Bridge United lineup](captures/LivingOpponent.png), matching the first scheduled opponent. The filtered Unity and AndroidRuntime error log was empty.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/LivingWorld-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-LivingWorld-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 534 2317 534 2317 350; sleep 1.5'
device shell input swipe 540 567 540 567 350
sleep 1.5
device exec-out screencap -p > Logs/LivingScouting.png
device shell input swipe 534 999 534 999 350
sleep 1.5
device exec-out screencap -p > Logs/LivingOpponent.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# The first shirt · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#the-first-shirt) · [Broken promise](captures/FirstShirt.png) · [Homecoming](captures/Homecoming.png)

The first signed club stands in for the childhood academy. The former teammate is its No. 9, tracked by squad identity. A normal permanent departure needs one shared Quayside fee to restore supporter trust. A broken promise needs two without prior reconciliation. Homecoming offers start in later opening windows at base pay for the same division or lower. Older saves without a verified origin retain manager changes but cannot replay a first-club storyline. These are playtest decisions, with no edits to the GDD or reference data.

Changed Assets/_Project/Simulation/Career/{AcademyWeek,ClubJourney,Lifestyle,SeasonContinuity,TransferSaga,WorldFootball}.cs, Assets/_Project/Presentation/UI/{AcademyHub,CareerToday,ClubStoryScreen,LifestyleScreen}.cs, both new script metadata files, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and captures.

Unity compiled and validated. EditMode 360 passed including season progression to a manager departure, both reunion choices, replacement shirt holders, saved invitations, preview isolation and registration. PlayMode 9 passed and 5 skipped. First capture attempt failed when all Asia picker text disappeared. The same assertion passed on rerun and the corrected picker and two story captures were inspected. Intermittent Editor text rendering remains a risk. Explicit capture passed 1. Seed 872101, first Malaysia offer. The capture uses controlled season checkpoints for the departure and return, with the actual promise, registration, community shares and final confirmation. Python reference, specs, catalogue, headless and holdout runs passed including the baseline shot comparison. Physical devices, iOS, full uninterrupted multi-season user play and alternate inputs remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FirstShirtRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/FirstShirt-$mode.log
tail -1 Logs/FirstShirt-$mode.log
done

cmp Logs/SeasonSweep.log Logs/FirstShirt-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/FirstShirt-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FirstShirtHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FirstShirtHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FirstShirtHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FirstShirt-arm64.apk && cmp Touchline.apk Touchline-Legacy-FirstShirt-arm64.apk && shasum -a 256 Touchline-Legacy-FirstShirt-arm64.apk | tee Touchline-Legacy-FirstShirt-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FirstShirt-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

The ARM64 APK passed checksum and v2 signature checks. A fresh offline Malaysia career reached [Seraya Bridge United’s first shirt](captures/JourneyAndroid.png) through Story on a temporary API 35 emulator. The filtered Unity and AndroidRuntime log returned no errors. Later story chapters were tested in Unity.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FirstShirt-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-FirstShirt-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 806 2320 806 2320 350; sleep 1.5'
device shell input swipe 510 585 510 585 350
sleep 1.5
device exec-out screencap -p > Logs/JourneyAndroid.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Personality consequences · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#personality-consequences) · [Manager](captures/PersonalityManager.png) · [Sponsor](captures/PersonalitySponsor.png) · [Squad](captures/PersonalitySquad.png)

Prototype assumptions are one preference per coach tenure, extra trust only on a kept renewal, weekly campaign incentives and differences in squad bond, risk and pass targets. No change to match receiver ranking, wage ceilings or exclusive partnership eligibility. Old agreements keep their saved terms. Long-term tuning, a complete offline season with accessible inputs, iOS and physical device coverage remain open.

Changed data/personality.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{CareerPersonality,Lifestyle}.cs, Assets/_Project/Presentation/UI/{LifestyleScreen,SquadRoomScreen,TransferScreen}.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the three captures above.

Unity compilation and validation passed. EditMode 354 passed. PlayMode 9 passed and 5 skipped. Explicit Capture passed. Malaysia first offer seed 872101, controlled histories SPTRTT for the first afternoon, RRR after debut and three matching choices at the midseason meeting. Unity verified the campaign booking, squad target and manager promise. Reference, specifications, catalogue, headless and holdout runs passed including the unchanged shot sweep.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CareerImpactRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CareerImpact-$mode.log
tail -1 Logs/CareerImpact-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CareerImpact-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CareerImpact-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CareerImpactHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CareerImpactHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CareerImpactHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerImpact-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerImpact-arm64.apk && shasum -a 256 Touchline-Legacy-CareerImpact-arm64.apk | tee Touchline-Legacy-CareerImpact-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerImpact-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android ARM64 checksum and v2 signature passed. [Fresh career](captures/ImpactNeutral.png) verified the standard 55 CR Quayside offer and Northlight requirements on the offline API 35 emulator. Filtered log showed no Unity or AndroidRuntime errors. Modified offers were exercised in Unity only.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CareerImpact-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-CareerImpact-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'
for point in "858 1170" "510 1000" "510 906"; do device shell input swipe $point $point 350; sleep 1.5; done
device exec-out screencap -p > Logs/ImpactNeutral.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Career personality · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#personality) · [Invitation](captures/Personality.png)

Assumptions for testing are a clear lead of at least three matching decisions among the latest eight, one visit per player per league season and a fresh identity at succession. Existing saves start without retroactive choices. Silence on the Terrace is neutral. Declining a post-match interview counts toward humble professional. Long-term balance, physical devices and iOS remain unverified.

Changed data/personality.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Simulation/Career/{CareerPersonality,AcademySeason,AcademyWeek,FootballMedia,SquadLife,TerraceReplies}.cs, Presentation/UI/{AcademyHub,CareerToday,CareerPhone,PersonalityScreen}.cs and Foundation.uss, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs under Assets/_Project, new script metadata, Decisions, Playtest, DevelopmentStatus, captures and the v1 backlog.

Unity 6000.7.1f1 compiled and validated. EditMode passed 351, PlayMode passed 9 with 5 skipped, explicit capture passed 1. Capture used Malaysia first offer, seed 872101, slot 1 and injected SPTRTT history. It verifies message width and saved visit after accepting Adi’s invitation. Reference, specs, catalogue and headless sweeps passed. Shot sweep matched the baseline.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/PersonalityRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Personality-$mode.log
tail -1 Logs/Personality-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Personality-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Personality-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/PersonalityHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/PersonalityHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/PersonalityHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Personality-arm64.apk && cmp Touchline.apk Touchline-Legacy-Personality-arm64.apk && shasum -a 256 Touchline-Legacy-Personality-arm64.apk | tee Touchline-Legacy-Personality-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Personality-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android arm64-v8a development APK passed SHA-256 and v2 signature checks. A temporary read-only Medium_Phone_API_35 emulator in airplane mode opened Malaysia → first club → phone → Player → Personality. [Fresh profile](captures/PersonalityFresh.png) showed zero counts. No Unity or AndroidRuntime errors appeared in the filtered log. The invitation was exercised in Unity only.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Personality-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-Personality-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Once the menu is visible
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'
device shell 'input swipe 215 1440 215 1440 350; sleep 1.5'
device shell input swipe 510 700 510 700 350
sleep 1.5
device exec-out screencap -p > Logs/PersonalityFresh.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Interactive Terrace · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#terrace-replies) · [Challenge preview](captures/TerraceDraft.png) · [Public reply](captures/TerracePosted.png) · [Adi’s reaction](captures/TerracePrivate.png)

Four optional decisions per eligible post, one confirmation. Assumptions include a three-day window, existing attention as the measure of publicity and sponsor REP changes only during active partnerships. A challenge cannot undo a resolved personal dispute. Confirmation stores the v1 reply with its original discussion. Unanswered legacy records need no fabricated history. Silence has no public reaction. No external posting or real-time services.

Changed data/terrace.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademySeason,FootballFeed,FootballMedia,TerraceReplies}.cs and TerraceReplies.cs.meta, Assets/_Project/Presentation/UI/{CareerPhone.cs,PhoneFeed.cs,Foundation.uss}, Assets/_Project/Tests/{EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the captures above.

Seed 872101, Malaysia first offer, 1–0 debut, passing interview. Previewed a challenge, backed out, supported Adi, checked the private reply and reopened the same discussion after reload. Reference, specifications, catalogue, headless regression sweeps, Unity compilation and validation passed. 346 EditMode tests and nine standard PlayMode tests passed. Five explicit captures excluded from the standard run. Capture ran separately and the screenshots were inspected. Effects on active partnerships tested in simulation.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/TerraceRepliesRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/TerraceReplies-$mode.log
tail -1 Logs/TerraceReplies-$mode.log
done

cmp Logs/SeasonSweep.log Logs/TerraceReplies-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/TerraceReplies-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/TerraceRepliesHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/TerraceRepliesHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/TerraceRepliesHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TerraceReplies-arm64.apk && cmp Touchline.apk Touchline-Legacy-TerraceReplies-arm64.apk && shasum -a 256 Touchline-Legacy-TerraceReplies-arm64.apk | tee Touchline-Legacy-TerraceReplies-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TerraceReplies-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android ARM64 development APK passed SHA-256 and v2 signature verification. On an offline API 35 emulator at 1080×2400, signed the first Malaysia offer, opened News, [challenged Malik](captures/ReplyMalik.png) and [reopened the thread after a cold restart](captures/ReplyReload.png). Attention +3, morale −2, rivalry +35, still Monday morning with no second response offered. No Unity or AndroidRuntime errors in the filtered log. Full-season balance, physical devices and iOS remain unverified. Tap coordinates depend on club name length.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/TerraceReplies-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-TerraceReplies-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'; device shell 'input swipe 860 902 860 902 350; sleep 1.5'
for point in "432 1468" "544 606" "249 951" "507 1596"; do device shell input swipe $point $point 350; sleep 1.5; done
device shell am force-stop com.touchlinelegacy.game && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1; sleep 8
device shell 'input swipe 527 1363 527 1363 350; sleep 2; input swipe 510 2140 510 1370 400; sleep 1; input swipe 860 902 860 902 350; sleep 1.5; input swipe 432 1468 432 1468 350; sleep 1.5'
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Football feed · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#football-feed) · [Front page](captures/FeedNews.png) · [The Terrace](captures/FeedTerrace.png) · [Discussion](captures/FeedDiscussion.png) · [Inner Circle](captures/FeedCircle.png)

The phone opens with a preview of the next fixture, then builds a timeline of six reports and twelve other events. Private messages cover family and dressing-room events as well as personal responses to football news. All reactions are local scripted dialogue. Reading them is free. Public statements still use the existing interview and reputation rules. Old reports without a stored rivalry use Adi’s voice. Prior milestones are not inferred.

Changed Assets/_Project/Presentation/UI/{CareerPhone.cs,PhoneFeed.cs and its .meta,Foundation.uss}, Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerHonours,CareerMoments,FootballFeed,FootballMedia,SquadLife,TransferSaga}.cs and FootballFeed.cs.meta, Assets/_Project/Tests/{EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and captures above.

Seed 872101, Malaysia first offer. Controlled 1–0 club debut, five completed passes, then the Create interview. Four international regressions exposed a dependency on a club report for unsigned players. Capture competition and stage before resolving the national draw. Added shootout, save migration, privacy, navigation, transfer and bounded history checks. Python and headless regressions passed. Unity compilation, 341 EditMode and nine standard PlayMode tests passed. Five explicit captures are excluded from the standard run. Capture ran separately. Earlier captures had intermittent Editor glyph distortion. Root cause remains unresolved.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FootballFeedRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/FootballFeed-$mode.log
tail -1 Logs/FootballFeed-$mode.log
done

cmp Logs/SeasonSweep.log Logs/FootballFeed-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/FootballFeed-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FootballFeedHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FootballFeedHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FootballFeedHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FootballFeed-arm64.apk && cmp Touchline.apk Touchline-Legacy-FootballFeed-arm64.apk && shasum -a 256 Touchline-Legacy-FootballFeed-arm64.apk | tee Touchline-Legacy-FootballFeed-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FootballFeed-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Repeated Unity capture and visually verified the four screenshots. Android ARM64 build passed SHA-256 and APK v2 verification. Fresh first Malaysia offer, offline API 35 emulator, 1080×2400. Verified [News](captures/FeedAndroid.png), [Discussion](captures/FeedAndroidThread.png), back navigation and [Inner Circle](captures/FeedAndroidCircle.png). No Unity or AndroidRuntime errors in the filtered log. Post-match flow tested in Unity. Full Android career, physical devices and iOS remain unverified.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/FootballFeed-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-FootballFeed-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'; device shell 'input swipe 860 902 860 902 350; sleep 1.5'
for point in "437 1550" "174 114" "174 114" "549 1445" "777 610"; do device shell input swipe $point $point 350; sleep 1.5; done
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Career stories across seasons · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#career-stories) · [The empty chair](captures/EmptyChair.png) · [A second place setting](captures/SecondPlace.png)

Five incident-driven arcs, each with an opening and two alternative later-season chapters. One arc per incident type per player. The journal remembers the decision and outcome. The separate careerArcs pool joins the 21 original turning points at runtime. Assumptions include no retroactive incidents on old saves, existing offer cooldowns, and no change to medical restrictions, the family apology or international eligibility.

Changed data/careerArcs.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerMoments,FamilyLife,FootballMedia,SquadLife,TransferSaga}.cs, Assets/_Project/Presentation/UI/{AcademyHub,CareerToday}.cs, Assets/_Project/Tests/{EditMode/CareerHonoursTests,EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs, tests/Headless/MomentSweep.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the two captures above.

Reference, specification, catalogue, headless regressions, compilation, validation, 339 EditMode and nine standard PlayMode tests passed. Five explicit captures excluded from standard PlayMode. Capture ran separately and both new portraits were inspected. Seed 872101. The England sweep checks 36 turning points, both routes and success or failure for 144 outcomes. Controlled press tests complete a league season and check the exclusive later branches. The UI case uses Malaysia, first offer, a missed evening with Mei in season four and a staged season-five chapter. These fixtures do not measure natural story frequency.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CareerArcsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CareerArcs-$mode.log
tail -1 Logs/CareerArcs-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CareerArcs-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CareerArcs-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CareerArcsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CareerArcsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CareerArcsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerArcs-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerArcs-arm64.apk && shasum -a 256 Touchline-Legacy-CareerArcs-arm64.apk | tee Touchline-Legacy-CareerArcs-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerArcs-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android ARM64 APK passed SHA-256 and v2 signature checks. Offline Medium_Phone_API_35 emulator at 1080×2400. Fresh Malaysia signing, opening the original debut story, accepting Feed the forwards and seeing 0/6 completed passes with two league games left passed. No Unity or AndroidRuntime errors in the filtered log. New multi-season branches on Android, physical devices and iOS remain unverified.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CareerArcs-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-CareerArcs-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 770 1930 770 390 900; sleep 2'
device shell input swipe 475 1515 475 1515 350
sleep 1.5
device shell 'input swipe 510 1350 510 1350 350; sleep 1.5; input swipe 770 1930 770 390 900; sleep 2'
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Career letters · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#career-letters) · [Mei’s letter](captures/HomeLetter.png) · [Later season](captures/HomeReturn.png)

One thread per role per playable career. The first settled conversation with each of Owen, Adi and Malik, and the first kept or repaired personal evening, unlock optional correspondence. Replies shape eight later activity routes. Activity endings use the calendar and can change bonds or rivalry. A closing note without an activity has no bonus. Older resolved team talks start their wait on load. A prior personal evening cannot be reconstructed reliably. No fixture data or design spec changed.

Changed Assets/_Project/Simulation/Career/{CareerLetters.cs and its .meta,AcademyWeek.cs,DressingRoom.cs,FamilyLife.cs}, Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerPhone.cs,CareerToday.cs,LetterScreen.cs and its .meta}, Assets/_Project/Tests/{EditMode/CareerHonoursTests.cs,PlayMode/SceneFlowTests.cs}, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the two captures above.

Seed 872101. The England first-offer tests settle league fixtures with controlled results and exercise the summer transition. Four games without recovery exhausted the initial fixture. Added explicit exhausted-player checks and recovery for the successful bookings. The separate Malaysia UI fixture advances the saved calendar to slots 44 and 107 and increments the season to test Mei’s dinner by phone and Today. Python checks, headless sweeps, Unity compilation, validation, 336 EditMode and nine standard PlayMode tests passed. Five explicit captures are excluded from the standard run. Ran Capture separately twice. First render had intermittent Editor glyph corruption. Inspected clean repeat captures. Root cause remains unresolved.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CareerLettersRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CareerLetters-$mode.log
tail -1 Logs/CareerLetters-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CareerLetters-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CareerLetters-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CareerLettersHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CareerLettersHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CareerLettersHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerLetters-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerLetters-arm64.apk && shasum -a 256 Touchline-Legacy-CareerLetters-arm64.apk | tee Touchline-Legacy-CareerLetters-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerLetters-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

Android ARM64 APK passed checksum and v2 signature checks. Medium_Phone_API_35 in airplane mode at 1080×2400. Fresh Malaysia signing, swipe to phone, Messages and story journal checked. No Unity or AndroidRuntime errors in the filtered log. Multi-season Android playthrough, physical devices and iOS remain unverified.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CareerLetters-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-CareerLetters-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'; device shell 'input swipe 510 2140 510 1370 400; sleep 1'
device shell input swipe 211 904 211 904 350
sleep 1.5
device shell input swipe 280 880 280 880 350
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Recurring neighbours · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#neighbours) · [Choice](captures/BeaChoice.png) · [Reply](captures/BeaReply.png) · [Return](captures/BeaReturn.png)

Bea, Sol and Kit remember an afternoon and offer different activities when they return. Assumption for this slice is one branching story per host per player, followed by ordinary meetings. These are optional activities, separate from the 48 collectible events. The supplied catalogue, relationship progression and football tuning are unchanged. NeighbourHistory v1 defaults to empty for old saves.

Changed Assets/_Project/Simulation/Career/{AcademyWeek.cs,GlasswaterGuide.cs,NeighbourHistory.cs and its .meta}, Presentation/UI/{CityAtmosphere,CareerToday}.cs, Tests/{EditMode/CityTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/Bea{Choice,Reply,Return}.png.

Reference, specification, catalogue, headless regressions, compilation, validation, 334 EditMode and nine standard PlayMode tests passed. Five explicit captures are excluded from standard PlayMode. Capture ran separately. Initial testing found Kit absent across 140 sampled afternoons. A seeded tie-breaker for available outdoor locations fixed it. The first passing capture had corrupt text. The second run rendered cleanly on inspection. The intermittent Editor issue remains unresolved. The invitation screenshot uses 872103 and the two-stage save uses 872101, first Malaysia offer, slots 1 and 22. The test advances the saved slot directly for the second scene. Physical devices and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/NeighboursRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Neighbours-$mode.log
tail -1 Logs/Neighbours-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Neighbours-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Neighbours-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/NeighboursHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/NeighboursHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/NeighboursHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Neighbours-arm64.apk && cmp Touchline.apk Touchline-Legacy-Neighbours-arm64.apk && shasum -a 256 Touchline-Legacy-Neighbours-arm64.apk | tee Touchline-Legacy-Neighbours-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Neighbours-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

[Android choice](captures/NeighbourChoice.png) · [Reply](captures/NeighbourReply.png) · [Evening](captures/NeighbourEvening.png). APK checksum and v2 signature passed. Fresh signing on a temporary offline API 35 emulator at 1080×2400. Active recovery, then helping Bea, advanced Monday afternoon to evening with energy 92 → 100, credits unchanged at 150 and no Unity or AndroidRuntime errors in the filtered log. The random signing can change the order of cards. Select the café invitation when available.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Neighbours-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-Neighbours-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766" "938 1020" "510 466" "503 1210"; do input swipe $point $point 350; sleep 1.3; done'
for point in "938 1020" "510 466" "523 1410" "522 910"; do device shell input swipe $point $point 350; sleep 1.5; done
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# A day in Glasswater · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#today) · [Monday afternoon](captures/CareerToday.png) · [Saturday kickoff](captures/TodayFixture.png)

Signed careers open with a swipeable illustrated plan. The slot, training offers, promises, city encounters and fixture determine the choices. A session preview warns when booking would break a promise due now. The full schedule and phone are still available. Browsing is temporary. There are no new save fields, encounter odds, or simulation changes.

Changed Assets/_Project/Presentation/UI/{AcademyHub.cs,CareerToday.cs and its .meta,CityMap.cs,Foundation.uss}, Assets/_Project/Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/{CareerToday,TodayFixture}.png. Replay seed 872101, first Malaysia offer, slots 1 and 16. The family route uses the season four Mei fixture.

Reference, specification, career data and headless regression checks passed. The initial compilation caught a callback initialization error. PlayMode and Capture caught a shortened week label and a missing shared title class. Fixed all three in the UI. Unity passed compilation, 333 EditMode tests, nine standard PlayMode tests and project validation. Five explicit captures are excluded from the standard run. Ran Capture separately and checked the images. The screen tests cover browsing without save changes, opening the family plan and entering the stadium. Physical devices and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CareerTodayRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CareerToday-$mode.log
tail -1 Logs/CareerToday-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CareerToday-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CareerToday-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CareerTodayHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CareerTodayHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CareerTodayHold-attack.log

scripts/unity.sh EditMode
scripts/unity.sh Compile && scripts/unity.sh Capture && scripts/unity.sh PlayMode && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerToday-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerToday-arm64.apk && shasum -a 256 Touchline-Legacy-CareerToday-arm64.apk | tee Touchline-Legacy-CareerToday-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerToday-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

[Offline Android](captures/TodayAndroid.png) · [Swipe](captures/TodaySwipe.png) · [Tap](captures/TodayTap.png). APK SHA-256 and v2 signature verified. Temporary Medium_Phone_API_35 at 1080×2400, airplane mode enabled. Fresh Malaysia signing, first offer. Monday trial → active recovery → preview, 80 energy and 150 CR unchanged. No Unity or AndroidRuntime errors in the filtered log. Android captures use a fresh draw independent of the seeded Editor test.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CareerToday-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-CareerToday-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
sleep 10
device shell 'input swipe 922 505 922 505 300; sleep 4; for point in "525 1370" "800 810" "500 743" "500 720" "500 766"; do input swipe $point $point 350; sleep 1.3; done'
device exec-out screencap -p > Logs/TodayAndroid.png
device shell 'input swipe 900 515 200 515 450; sleep 2'
device exec-out screencap -p > Logs/TodaySwipe.png
device shell input swipe 510 466 510 466 350
sleep 1.5
device exec-out screencap -p > Logs/TodayTap.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Choosing a successor · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#family-evenings) · [Choose a child](captures/SuccessorChoice.png) · [Sibling after handover](captures/SiblingRecord.png)

Choose either of the two children in Family, see both academy years and revise the choice before confirming retirement. After handover the other child remains visible as an ageing sibling without a control switch. Earlier completed handovers with only a text archive retain that history. No sibling career simulation was added.

Changed Assets/_Project/Simulation/Career/{AcademySeason,FamilyLife}.cs, Presentation/UI/{AcademyHub,FamilyLifeScreen}.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and linked captures.

Replay seed 872101, Malaysia first offer, 2029. The younger child enters in 2045. The older child enters in 2044 with a 15-year-old adopted sibling. Unity compilation and 333 EditMode tests passed, including both choices, save reloads and the handover lock. PlayMode passed 9 with 5 explicit skips. Python and .NET checks passed with unchanged shot results. CaptureMenu and validation passed. The Android ARM64 build passed SHA-256 and APK v2 signature checks. The handover was exercised in Unity, not on a device. iOS remains unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/SiblingsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Siblings-$mode.log
tail -1 Logs/Siblings-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Siblings-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Siblings-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/SiblingsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/SiblingsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/SiblingsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Siblings-arm64.apk && cmp Touchline.apk Touchline-Legacy-Siblings-arm64.apk && shasum -a 256 Touchline-Legacy-Siblings-arm64.apk | tee Touchline-Legacy-Siblings-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Siblings-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Family evenings · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#family-evenings) · [Evening](captures/FamilyEvening.png) · [Sibling selection](captures/FamilyChoice.png)

Friend, partner, marriage and child plans appear through the career phone. Friday is the default deadline. Invites can be declined freely. A missed promise reduces morale and personal trust or family bond and opens a repair conversation. The family can welcome a second child in a later year. Both paths share progression. Three evenings with the children open one optional first-season parent film session for the selected successor. Tuning is in data/familyLife.json. The other sibling stays in the retirement archive. Independent sibling careers, more than two children and older successor entry remain outstanding.

Changed Assets/_Project/Core/Models/CityStories.cs, Simulation/Career/{AcademySeason,AcademyWeek,FamilyLife}.cs, Presentation/UI/{AcademyHub,CareerPhone,FamilyLifeScreen}.cs, new script metadata, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Art/Resources/Glasswater/Career.json, data/familyLife.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and captures.

Replay seed 872101, first Malaysia club, Monday evening, season four, married Mei. The first archive implementation counted an extra entry. Family memories now share the retirement record and the unchanged 100-generation regression passes. Unity 6000.7.1f1 compilation, 330 EditMode and 9 PlayMode tests passed with 5 explicit cases skipped by normal PlayMode. Python reference, specification and catalogue checks and .NET simulation sweeps passed. Shot results matched baseline. Unity validation and CaptureMenu passed. The first capture had missing letters across multiple menus. Repeating scripts/unity.sh Capture produced legible images without code changes. The intermittent Editor rendering issue remains unresolved. ARM64 development build passed, including SHA-256 and APK v2 signature verification. [Android 15 offline check](captures/FamilyAndroid.png) showed the correct age gate from Phone → People → Family with no filtered Unity or AndroidRuntime errors. Adult scenes were checked in Unity only. Physical devices, iOS and long-term balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FamilyLifeRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/FamilyLife-$mode.log
tail -1 Logs/FamilyLife-$mode.log
done

cmp Logs/SeasonSweep.log Logs/FamilyLife-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/FamilyLife-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FamilyLifeHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FamilyLifeHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FamilyLifeHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FamilyLife-arm64.apk && cmp Touchline.apk Touchline-Legacy-FamilyLife-arm64.apk && shasum -a 256 Touchline-Legacy-FamilyLife-arm64.apk | tee Touchline-Legacy-FamilyLife-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FamilyLife-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Squad life · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#squad-life) · [Dressing room](captures/SquadLife.png)

Phone → Club opens a recurring dressing room. Messages surfaces invitations after league games and Today tracks commitments. No. 9, No. 14 and No. 6 are identified by their academy intake. The original named cast still has its own conversations. The rules in data/squadLife.json are prototype tuning. Four appearances and two shared sessions qualify a selected player at neutral or higher morale for captaincy. Two missed squad commitments while captain cost the role. Captaincy affects career conversations and accountability. No new 3D armband, AI targeting changes or guaranteed playing time.

Changed Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,CareerHonours,CareerMoments,ClubSelection,DressingRoom,SquadLife}.cs, Presentation/UI/{AcademyHub,CareerPhone,SquadRoomScreen}.cs, Foundation.uss, new .meta files, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Art/Resources/Glasswater/Career.json, data/squadLife.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and linked captures.

Seed 872101, first Malaysia offer, 1–0 debut and five passes. Unity 6000.7.1f1 compilation and 326 EditMode tests passed. Python reference, specification and catalogue checks and .NET regression sweeps passed. Shot results matched baseline. PlayMode passed 9 with 5 explicit skips. CaptureMenu passed separately with a saved No. 9 promise and Owen conversation. Validation and ARM64 build passed, including APK v2 and SHA-256 checks. The [Android 15 emulator](captures/SquadLifeAndroid.png) reached Phone → Club → Dressing room offline, showing 50 morale and the captaincy criteria for a fresh career, with no filtered Unity or AndroidRuntime errors. Captaincy progression was exercised in EditMode. Physical devices, iOS and long-term relationship balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/SquadLifeRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/SquadLife-$mode.log
tail -1 Logs/SquadLife-$mode.log
done

cmp Logs/SeasonSweep.log Logs/SquadLife-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/SquadLife-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/SquadLifeHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/SquadLifeHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/SquadLifeHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-SquadLife-arm64.apk && cmp Touchline.apk Touchline-Legacy-SquadLife-arm64.apk && shasum -a 256 Touchline-Legacy-SquadLife-arm64.apk | tee Touchline-Legacy-SquadLife-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-SquadLife-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Transfer sagas · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#transfer-sagas) · [Manager](captures/ManagerMeeting.png) · [Competing offer](captures/RivalBid.png)

A private conversation opens a loyalty route or one additional same-division offer. Prototype values in data/lifestyle.json set a six-slot limit capped at the next club kickoff, two extra weekly credits over the original transfer before budget limits, up to three extra on renewal, +3 coach trust for keeping a renewal promise and −4 for a permanent departure after giving your word. Trust is tied to the manager who heard the promise. Loans are neutral. The last registered reaction appears in Social, with opponent-specific memories in Today.

Changed Assets/_Project/Simulation/Career/{AcademyWeek,CareerHonours,ClubSelection,Lifestyle,PersonalAgent,TransferSaga}.cs, Presentation/UI/{AcademyHub,CareerPhone,TransferScreen}.cs, new .meta files, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Art/Resources/Glasswater/Career.json, data/lifestyle.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and linked captures.

Seed 872101, first Malaysia offer at midseason with coach score 70. England tests cover a separate promoted bidder after an initial success fixture inadvertently promoted the buyer. The revised cases passed including same-tier registration and rejection for wages or promotion. Unity 6000.7.1f1 compilation and 323 EditMode tests passed. Python reference, specification and catalogue checks and .NET regression sweeps passed. Shot results matched baseline. PlayMode passed 9 with 5 explicit skips. CaptureMenu passed separately through the meeting, fourth offer, reload and Messages. Validation and ARM64 build passed, including APK v2 and SHA-256 checks. An Android 15 emulator in airplane mode reached a fresh career inbox with no premature transfer notices or filtered Unity or AndroidRuntime errors. The midseason scenario was exercised in Unity only. Physical devices, iOS and long-term balancing remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/TransferSagaRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/TransferSaga-$mode.log
tail -1 Logs/TransferSaga-$mode.log
done

cmp Logs/SeasonSweep.log Logs/TransferSaga-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/TransferSaga-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/TransferSagaHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/TransferSagaHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/TransferSagaHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-TransferSaga-arm64.apk && cmp Touchline.apk Touchline-Legacy-TransferSaga-arm64.apk && shasum -a 256 Touchline-Legacy-TransferSaga-arm64.apk | tee Touchline-Legacy-TransferSaga-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-TransferSaga-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Personal agent · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#personal-agent) · [Agent](captures/PersonalAgent.png) · [Negotiation](captures/AgentCounter.png)

Mara Vale is the single representative for signed players, reachable from People or the market. Trust starts at 30 plus credit for previous paid jobs. At 36 the maximum weekly counter increases from 2 to 4 CR within the club budget and optional tougher sponsor offers unlock. One confirmed counter per window. Projected minutes remain subject to the coach. This is prototype tuning. No fees, agent switching or freeform negotiation.

Changed Assets/_Project/Simulation/Career/{PersonalAgent,AcademyWeek,CareerHonours,ClubSelection,Lifestyle}.cs, Presentation/UI/{AgentScreen,AcademyHub,CareerPhone,CityMap,LifestyleScreen}.cs, new script metadata, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Art/Resources/Glasswater/Career.json, data/lifestyle.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and captures.

Replay seed 872101, Malaysia first offer, coach score 70 at midseason. Unity 6000.7.1f1 compilation and 317 EditMode tests passed. Python reference, specification and catalogue checks and .NET regression sweeps passed. Shot results matched the baseline. PlayMode passed 9 with 5 explicit skips. CaptureMenu passed separately including counter cancellation, confirmation, reload and choosing a competing offer. Validation and Android ARM64 build passed. APK checksum and v2 signature verified. [Android 15 emulator](captures/AgentAndroid.png) opened Mara from People offline after a fresh club signing. No Unity or AndroidRuntime errors in filtered logcat. Midseason negotiation was tested in Unity. Physical devices, iOS and long-term economy balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/AgentRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Agent-$mode.log
tail -1 Logs/Agent-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Agent-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Agent-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/AgentHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/AgentHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/AgentHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Agent-arm64.apk && cmp Touchline.apk Touchline-Legacy-Agent-arm64.apk && shasum -a 256 Touchline-Legacy-Agent-arm64.apk | tee Touchline-Legacy-Agent-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Agent-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Exclusive sponsor contracts · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#sponsor-contracts) · [Offers](captures/SponsorOffers.png)

Owner-requested extension beyond the compact v1 sponsorship scope. Prototype tuning requires two completed jobs, 12 REP and a free booking week. Quayside targets nine completed passes over three club appearances for 180 CR and +2 sponsor REP or −1 for missing. Northlight targets two goals over four for 420 CR and +4 or −3. Sponsor REP is capped at ±10. Both offers are optional and exclusive for the full term. No early exit or renegotiation. Review on Today after a match, Wallet while active, Social after settlement.

Changed Assets/_Project/Simulation/Career/{AcademyWeek,FootballMedia,Lifestyle,WorldFootball}.cs, Presentation/UI/{AcademyHub,CareerPhone,LifestyleScreen}.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Art/Resources/Glasswater/Career.json, data/lifestyle.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and captures.

Seed 872101, Malaysia first offer at slot 1 with two jobs and trust 20 for the qualified comparison. Unity 6000.7.1f1 compilation, 313 EditMode, 9 PlayMode passed. Five explicit cases skipped by normal PlayMode. Python reference, specification, catalogue checks and .NET regression sweeps passed. Shot results matched the baseline. CaptureMenu passed separately, including signing, reloading and exclusivity. Validation and ARM64 build passed. APK v2 signature and SHA-256 verified. [Android 15 emulator](captures/ContractAndroid.png) in airplane mode showed the locked offers for a fresh career through Phone → Wallet → Lifestyle. No Unity or AndroidRuntime errors appeared in filtered logcat. Physical devices, iOS and multi-season sponsor economy balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ContractsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Contracts-$mode.log
tail -1 Logs/Contracts-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Contracts-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Contracts-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/ContractsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/ContractsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/ContractsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Contracts-arm64.apk && cmp Touchline.apk Touchline-Legacy-Contracts-arm64.apk && shasum -a 256 Touchline-Legacy-Contracts-arm64.apk | tee Touchline-Legacy-Contracts-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Contracts-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Lifestyle and endorsements · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#lifestyle-and-endorsements) · [Collection](captures/Lifestyle.png) · [Appearance](captures/Sponsor.png)

Six items, two weekly sponsor offers and a choice to share earnings with the community. Wallet, budget, market and player profile lead to the collection. Campaigns spend a free afternoon and energy, affect fatigue and attention and can improve family and squad bonds. Age 18 for the car, prices and sponsor thresholds are prototype tuning. Jacket art appears on the player record. Cyan trim is requested on the career match kit and shares the gold material tag with the armband. Neither affects football ability.

Changed Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,PersonalLife,Lifestyle}.cs and Simulation/MatchEngine/MatchTechniques.cs, Presentation/UI/{AcademyHub,CareerPhone,CityMap,EyeView,LifeScreen,LifestyleScreen}.cs and Foundation.uss, Presentation/Resources/Stadium.shader, Art/Resources/Glasswater/{Career.json,Lifestyle.png}, new asset metadata, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, data/lifestyle.json, scripts/career_data.py, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and both linked captures.

Seed 872101, Malaysia first offer, slot 1. CaptureMenu opens the collection from Wallet, buys boots, books Quayside and shares the fee. Unity 6000.7.1f1 compile, validate, 307 EditMode tests and 9 PlayMode tests passed, with 5 explicit cases skipped by the regular run and CaptureMenu passed separately. Python checks and .NET sweeps passed, including identical shot results. The ARM64 development APK passed v2 signature and SHA-256 checks. [Android 15 offline purchase](captures/LifestyleAndroid.png) shows a new career at Seraya Gate Sporting with boots equipped and 75 CR left. No Unity or AndroidRuntime errors appeared in filtered logcat. Physical devices, iOS, visible 3D trim and long-term economy balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/LifestyleRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Lifestyle-$mode.log
tail -1 Logs/Lifestyle-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Lifestyle-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Lifestyle-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/LifestyleHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/LifestyleHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/LifestyleHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Lifestyle-arm64.apk && cmp Touchline.apk Touchline-Legacy-Lifestyle-arm64.apk && shasum -a 256 Touchline-Legacy-Lifestyle-arm64.apk | tee Touchline-Legacy-Lifestyle-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Lifestyle-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Football media · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#football-media) · [News](captures/FootballNews.png) · [Interview](captures/PressRoom.png) · [Social](captures/FanFeed.png) · [Rumours](captures/TransferWindow.png)

The Glasswater Post and The Terrace use six recent signed career fixtures, including national teams and unused-substitute results. The phone has a ninth app, Social. Interviews offer two public promises and a neutral decline. Answering costs no slot. Consequences affect reputation and the existing selection calculation. Transfer speculation comes from the player's live bids only. All feed content is fictional and local. The configurable ±6 cap and scoring rules are prototype tuning.

Changed Assets/_Project/Simulation/Career/{AcademySeason,AcademyWeek,ClubSelection,FootballMedia,WorldFootball}.cs, FootballMedia.cs.meta, Presentation/UI/{AcademyHub,CareerPhone}.cs, Foundation.uss, Tests/{EditMode/WorldFootballTests,PlayMode/SceneFlowTests}.cs, data/media.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and the linked captures.

CaptureMenu replay seed 872101, first Malaysia offer, club debut at slot 16, 1–0 win with five passes. Open News, promise three passes and reload Social. The midseason case opens a live transfer rumour and checks it disappears on signing. EditMode cases cover a missing media section, stale and duplicate interviews, missed and kept targets, no comment, bench persistence, national shootout and six-report retention across leagues. Python reference before and after, specs, catalogue and headless sweeps passed. Nonfatal macOS CSSM_ModuleLoad and pre-existing Unity warnings remain.

Unity 6000.7.1f1 compiled and validated. EditMode-83103 passed 304. PlayMode-83694 passed nine, with five explicit captures skipped. Capture-83902 passed separately. The transfer-window test advances the fixture counter directly to midseason, so its last saved headline is still the debut.

Android arm64 development APK v2 signing and SHA-256 verified (d5b3ff740fac61caae69a8455887f5e8bfdd66c21428627306d1daba4f114a5c). On an API 35 emulator in airplane mode, signed with Seraya Hill Rovers in Malaysia, advanced to matchday, simulated a 1–3 loss and scored once. Chose the scoring promise in the [interview](captures/PressAndroid.png) and checked the [fan feed](captures/SocialAndroid.png) and [newspaper](captures/NewsAndroid.png). No Unity or AndroidRuntime errors logged. Physical hardware, iOS and long-term interview balance remain unverified.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FootballMediaRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/FootballMedia-$mode.log
tail -1 Logs/FootballMedia-$mode.log
done

cmp Logs/SeasonSweep.log Logs/FootballMedia-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/FootballMedia-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FootballMediaHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FootballMediaHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FootballMediaHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FootballMedia-arm64.apk && cmp Touchline.apk Touchline-Legacy-FootballMedia-arm64.apk && shasum -a 256 Touchline-Legacy-FootballMedia-arm64.apk | tee Touchline-Legacy-FootballMedia-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FootballMedia-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Living Glasswater · 28 December 2026

ART015 partial · [Playtest](Playtest.md#living-glasswater) · [Rain](captures/GlasswaterRain.png) · [Meeting](captures/GlasswaterChance.png) · [Evening visitor](captures/GlasswaterVisitor.png)

The panorama and district guide reflect clear skies, a sea breeze, harbour mist or showers. The phone calendar shares the forecast. Outdoor effects include gulls, moving reflections, mist and rain. Residents appear as portraits at the district and inside the venue. Question marks lead to optional one-slot activity previews. A confirmed meeting uses existing film, recovery or weak-foot training rules. No bonus relationship points, random match effects, save schema changes or real weather services.

Changed Assets/_Project/Simulation/Career/GlasswaterGuide.cs, Presentation/UI/{CityAtmosphere,CityExplore,CityMap,CareerPhone}.cs, CityAtmosphere.cs.meta, Foundation.uss, Tests/{EditMode/CityTests,PlayMode/SceneFlowTests}.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/Glasswater{Rain,Chance,Visitor}.png.

CaptureMenu replay uses Malaysia and the first club offer with seed 872101. Set offerSeed to 872103 at slot 1 for rain and a chance meeting. Slot 17 with the original seed, one match played and one goal shows a scheduled visitor. CityTests checks four weather states over 84 slots, encounter availability, save replay, resident cooldown, duplicate booking and recovery. Python reference before and after, specs, career catalogue and headless sweeps passed. Nonfatal macOS CSSM_ModuleLoad warnings and existing Unity warnings remain.

Unity 6000.7.1f1 compiled and validated. EditMode-73115 passed 298. PlayMode-73590 passed nine with five explicit captures skipped. Capture-73798 passed separately, including a rendered frame comparison with normal and reduced motion.

Android ARM64 development APK v2 signature and SHA-256 verified (929d9f1e9225b235f02c2bf00e5f06ce2489b79d7af15bdbf4d25f412411f9f2). Read-only API 35 emulator, airplane mode, signed in Malaysia. [Rain on the map](captures/LivingAndroid.png) and [phone calendar](captures/LivingCalendar.png) agreed. Tapping the café through the rain opened its interior. No Unity or AndroidRuntime errors logged. These two Android captures are additional evidence. Physical phone performance and iOS remain unverified. Residents use portraits, with no walking character models.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/LivingCityRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/LivingCity-$mode.log
tail -1 Logs/LivingCity-$mode.log
done

cmp Logs/SeasonSweep.log Logs/LivingCity-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/LivingCity-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/LivingCityHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/LivingCityHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/LivingCityHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-LivingCity-arm64.apk && cmp Touchline.apk Touchline-Legacy-LivingCity-arm64.apk && shasum -a 256 Touchline-Legacy-LivingCity-arm64.apk | tee Touchline-Legacy-LivingCity-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-LivingCity-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Swipe-up career phone · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#career-phone) · [Home](captures/CareerPhone.png) · [Messages](captures/PhoneMessages.png)

Tap the phone strip or swipe up from the bottom dock after signing. The phone shows current invitations, a weekly schedule, football results and fixtures, club updates, existing connections, budget, player development and city shortcuts. News uses local simulated data. The live count tracks available invitations and match notices. No operating system notifications or new saved data. This pass does not include free-text messaging or a public social feed.

Changed Assets/_Project/Presentation/UI/{AcademyHub,CareerPhone,CityExplore}.cs, CareerPhone.cs.meta, Foundation.uss, Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md and docs/captures/{CareerPhone,PhoneMessages,PhoneAndroidCalendar}.png.

Replay CaptureMenu using seed 872101, first Malaysian offer. Slot 1 checks all eight apps, map restoration, unchanged save and a personal outing preview. Slot 2 opens the local supper through Calendar. Slot 17 checks an After Hours invitation disappears from Messages on decline. Python reference before and after, specs, catalogue and headless sweeps passed with nonfatal macOS CSSM_ModuleLoad warnings. Existing Unity package and style warnings remain.

Unity 6000.7.1f1 compiled and validated. EditMode-63098 passed 297. PlayMode-63785 passed nine with five explicit tests skipped. Capture-64064 passed separately. Initial compile issues with callback order and icon colours were corrected. The first APK opened by tap only in Android testing. Capturing on the strip before the button handles touch fixed the swipe.

Use Touchline-Legacy-PhoneSwipe-arm64.apk, v2 signing and SHA-256 verified (4efbbdc418c6f1e00a229f77a4b4255cad6279547a87b4470cc7f7bfa19752ae). API 35 emulator in airplane mode, 1080×2400, retained a signed Malaysian career on update. Tested swipe from Map, close to same map, tap and [Calendar](captures/PhoneAndroidCalendar.png). No Unity or AndroidRuntime errors logged. Physical phone, iOS and full season checks remain open.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/PhoneRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Phone-$mode.log
tail -1 Logs/Phone-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Phone-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Phone-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/PhoneHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/PhoneHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/PhoneHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-PhoneSwipe-arm64.apk && cmp Touchline.apk Touchline-Legacy-PhoneSwipe-arm64.apk && shasum -a 256 Touchline-Legacy-PhoneSwipe-arm64.apk | tee Touchline-Legacy-PhoneSwipe-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-PhoneSwipe-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Direct city exploration · 28 December 2026

ART015 partial · [Playtest](Playtest.md#explore-glasswater) · [City](captures/ExploreCity.png) · [Shop](captures/ExploreShop.png)

Map opens a pannable panorama centred on the current district. Drag, pinch, zoom controls and district arrows share one viewport. Tap a marker to enter, swipe across a painting to visit the next district or pull down on the painting to return. Enabled markers reuse existing career actions. Guide opens the compact map. The original paintings are static. No changes to the save schema, time, purchase flow or simulation.

Changed Assets/_Project/Presentation/UI/{AcademyHub,CityMap,CityExplore}.cs, CityExplore.cs.meta, Foundation.uss, Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,Playtest,DevelopmentStatus,Touchline-v1/Backlog}.md and docs/captures/Explore*.png.

CaptureMenu replay seed 872101, first Malaysian offer, Monday slot 1. Verifies landmark sizes and separation, zoom movement, entry and return for all seven venues, shop navigation, unchanged save and the existing compact guide regressions. Python reference before and after, specs, catalogue and headless sweeps passed with nonfatal CSSM_ModuleLoad warnings.

Unity 6000.7.1f1 compile and validation passed. EditMode-31543 passed 297, PlayMode-32108 passed nine with five explicit skips. Capture-32474 passed separately. Android development arm64 v2 signature and SHA-256 verified, 3aaf36a01aca1c36b40b094cbe2be3dc519c7b76a266d75eeef096653c25cf00.

API 35 read-only emulator in airplane mode, 1080×2400. Dragging from Café panned without activating it. Tapping entered the [café](captures/ExploreRoom.png), swiping left opened [Training](captures/ExploreNeighbour.png), pulling down returned to town and the café Talk marker opened Bea’s dialogue. No Unity or AndroidRuntime errors logged. Two-finger pinch, physical device accessibility and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ExploreRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Explore-$mode.log
tail -1 Logs/Explore-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Explore-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Explore-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/ExploreHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/ExploreHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/ExploreHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Explore-arm64.apk && cmp Touchline.apk Touchline-Legacy-Explore-arm64.apk && shasum -a 256 Touchline-Legacy-Explore-arm64.apk | tee Touchline-Legacy-Explore-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Explore-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Glasswater calendar · 28 December 2026

ART015 partial · [Returning hosts](Playtest.md#returning-hosts) · [Monday supper](captures/LocalSupper.png)

Seven local windows across three districts, time-of-day colour on district images, booking preview warnings and one remembered outcome per host. Existing activities resolve attendance from any route, including automatic schedules. These are recurring scenes, with no additional relationship points or new major invitations. LocalHistory v1 starts empty on older saves. Other story deadlines and individual landmark artwork are outside this pass.

Changed Assets/_Project/Simulation/Career/{AcademyWeek,GlasswaterGuide}.cs, Presentation/UI/{AcademyHub,CityMap,CityScreen,VenueArt}.cs, Tests/{EditMode/CityTests,PlayMode/SceneFlowTests}.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/LocalSupper.png.

Seed 872101, Malaysia, first offer, Monday slot 2. Unity 6000.7.1f1 compilation and validation passed. EditMode-17288 passed 297, PlayMode-18035 passed nine with five explicit captures skipped, Capture-18347 passed separately. CityTests exercised each window, previews, stale bookings, upgrade, JSON reload and recovery. Python reference before and after, specs, catalogue and headless sweeps passed. Nonfatal CSSM_ModuleLoad warnings from .NET.

Android arm64 development APK v2 signature and SHA-256 verified, 69ac262f4e76d0fba54793ee3aa597e67f387e485573ea63b7b4c29d2c1e49ff. API 35 emulator in airplane mode showed [Monday morning’s supper notice](captures/UpcomingAndroid.png) after signing. No Unity or AndroidRuntime errors in the smoke test. Longer device playthroughs, physical phones and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/LocalEventsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/LocalEvents-$mode.log
tail -1 Logs/LocalEvents-$mode.log
done

cmp Logs/SeasonSweep.log Logs/LocalEvents-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/LocalEvents-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/LocalEventsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/LocalEventsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/LocalEventsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-LocalEvents-arm64.apk && cmp Touchline.apk Touchline-Legacy-LocalEvents-arm64.apk && shasum -a 256 Touchline-Legacy-LocalEvents-arm64.apk | tee Touchline-Legacy-LocalEvents-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-LocalEvents-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Illustrated Glasswater venues · 28 December 2026

ART015 partial · [Playtest](Playtest.md#illustrated-venues) · [Café](captures/VenueCafe.png) · [Scheduled evening](captures/VenueEvening.png)

Academy → Map now shows a painting and local conversation for each district. A rented flat replaces the family kitchen. Hosts give advice based on the current week and link to existing actions. Scheduled residents take precedence. The original imagegen atlas imported through Unity as a non-readable texture. The scenes are still illustrations with fixed lighting per district. Nearby venues share a district illustration. Local conversations do not add relationship progression. No save schema or simulation changes.

Changed Assets/_Project/Art/Resources/Glasswater/Venues.png, Presentation/UI/{AcademyHub,CityMap,CityScreen,LifeScreen,VenueArt}.cs, new asset metadata, Tests/PlayMode/SceneFlowTests.cs, docs/{Decisions,DevelopmentStatus,Playtest}.md, docs/Touchline-v1/Backlog.md and docs/captures/Venue*.png.

Replay CaptureMenu with offerSeed 872101, first Malaysian offer, slot 1 for district browsing and slot 17 after scoring for the evening. The capture checks seven distinct UV regions, host navigation, unchanged save and existing calendar actions. Unity 6000.7.1f1 compiled and validated. EditMode-7314 passed 296, PlayMode-8387 passed nine with five explicit captures skipped. Capture-8675 passed separately. Python reference ran before and after. Specs, catalogue, headless regression and sweeps passed with nonfatal macOS CSSM_ModuleLoad warnings.

Android arm64 development APK Touchline-Legacy-Venues-arm64.apk passed v2 signing and SHA-256 (8e52cba1a6c936a51334584d97e7d9b0bc652325292ff20c2d99654b7adb85e4). API 35 read-only emulator, 1080×2400, airplane mode enabled. Signed in Malaysia, checked [Training](captures/VenueAndroid.png) → Café → Cook Bea → Visit family. Generation 1 opened. No Unity or AndroidRuntime errors logged.

Physical phone, iOS, flat transition and screen reader checks remain open. Next add event landmarks and expired plans to the calendar.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/VenuesRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Venues-$mode.log
tail -1 Logs/Venues-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Venues-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Venues-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/VenuesHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/VenuesHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/VenuesHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Venues-arm64.apk && cmp Touchline.apk Touchline-Legacy-Venues-arm64.apk && shasum -a 256 Touchline-Legacy-Venues-arm64.apk | tee Touchline-Legacy-Venues-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Venues-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Interactive Glasswater map · 28 December 2026

TL010-B partial · [Playtest](Playtest.md#interactive-glasswater-map) · [Afternoon](captures/GlasswaterMap.png) · [Evening](captures/CityEveningMap.png)

The new Map tab places seven selectable districts on the original Glasswater city illustration. It shares the calendar, events, travel, training and fixture actions with Today. Tapping a pin only inspects the district. Eligible After Hours encounters open at their assigned district. Reduced motion disables the alert pulse. The game does not store a second map position. The locations are schematic, and travel charges apply to existing distant personal outings. The café uses family dinner. There is no separate restaurant or clothing inventory in this change.

Changed Assets/_Project/Presentation/UI/{AcademyHub,CityMap}.cs, Foundation.uss, Simulation/Career/GlasswaterGuide.cs, metadata for both new scripts, Tests/{EditMode/CityTests,PlayMode/SceneFlowTests}.cs and docs/{Decisions,Playtest,DevelopmentStatus,Touchline-v1/Backlog}.md plus screenshots.

Seed 872101, first Malaysia offer. The portrait test inspects all seven pins, checks overlap and save equality, previews activities, books family supper, declines a scheduled encounter and checks the matchday redirect. The evening capture uses a controlled goal after the first game. Initial compilation exposed a Color32 conversion in the map tint. Fixed it with an explicit Color intermediate. Unity still reports pre-existing scale syntax warnings for three match controls. Python reference, specifications, catalogue and headless simulations passed including 84 commitment outcomes. macOS .NET emitted CSSM_ModuleLoad warnings and returned success.

Unity compiled and validated. Logs/EditMode-67956.xml reports 296 passed. Logs/PlayMode-69371.xml reports nine regular cases passed, five explicit captures skipped. Logs/Capture-69697.xml passed separately. APK v2 signing and SHA-256 verified. Android arm64 development build SHA-256 534a9d201c6e48355638de564ba3b044a188690c8464b83fce148d2b02a4c0f2.

Airplane mode on a disposable API 35 emulator, 1080 × 2400. Signed for Seraya Bridge United. Opened the home family screen. Booked recovery at the training ground. From the [afternoon map](captures/CityMapAndroid.png) used the station to open The locked gate and called the caretaker. Booked [family dinner](captures/CityCafeAndroid.png) through the café. Reopening the academy showed Tuesday morning, 150 CR, 100 energy and 3 family bond, matching the preview. No Unity or AndroidRuntime errors in filtered log. Physical devices, smaller resolutions, a full offline season through the map and iOS remain unverified.

Commands assume a fresh APK destination and free emulator port 5580.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CityMapRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CityMap-$mode.log
tail -1 Logs/CityMap-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CityMap-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CityMap-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CityMapHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CityMapHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CityMapHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CityMap-arm64.apk && cmp Touchline.apk Touchline-Legacy-CityMap-arm64.apk && shasum -a 256 Touchline-Legacy-CityMap-arm64.apk | tee Touchline-Legacy-CityMap-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CityMap-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/CityMap-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-CityMap-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Follow the map steps in Playtest.md. The outing varies with the offer seed.
device exec-out screencap -p > Logs/CityMapAndroid.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Off the pitch · 28 December 2026

TL006-A partial · [Playtest](Playtest.md#off-the-pitch) · [Afternoon choice](captures/PersonalLife.png) · [Budget](captures/LifeBudget.png)

Seven personal scenes with two options each use free afternoon slots. The original 48 collectibles and 21 turning points remain intact. A travel pass, apartment or camera can preserve evening time. Costs, outcomes and next-slot forecasts feed the existing career. See Decisions.md for restrictions and prototype choices. A personal event is optional. The travel feature applies to these outings and does not retrofit the existing city map. Production save recovery and TL008-A remain open.

Changed data/lifeEvents.json, scripts/career_data.py, Assets/_Project/Art/Resources/Glasswater/Career.json, Presentation/UI/{AcademyHub,LifeScreen}.cs, Simulation/Career/{AcademySeason,AcademyWeek,CareerMoments,PersonalLife}.cs, both new Unity metadata files, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs and docs/{Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md with captures.

Seed 872101. Editor tests cover all 14 personal routes, preview isolation, duplicate confirmations, weekly billing, cancellation after a commute, a displaced midweek slot and two simulated seasons without purchases. The initial rotation rule removed the only eligible cinema visit in a controlled test. The scheduler now gives a repeat the lowest priority instead of suppressing it. The final run passed 294 EditMode tests. Reference, spec, data and .NET sweep checks passed including all 84 commitment outcomes. The .NET runtime emitted macOS CSSM_ModuleLoad warnings and returned success.

Unity compilation and validation passed. Logs/EditMode-28312.xml, Logs/PlayMode-29729.xml (nine passed and five explicit skips) and Logs/Capture-30301.xml (separate menu capture passed) include the final results. Android development build, SHA-256 and v2 signature passed. SHA-256 a117513a22dec86d2a2aa2fc98579d2eacf92f1a29287abe6d46402d17a5e76e.

On a disposable API 35 emulator in airplane mode I signed for Seraya Gate Sporting and booked recovery. The [family move](captures/LifeAndroid.png) offered carrying boxes or hiring a van. Buying a 30 CR pass changed the [forecast](captures/LifePassAndroid.png). Carrying boxes and reopening the academy from the main menu showed [Monday evening](captures/LifeReturnAndroid.png) with 120 CR, 78 energy and 8 fatigue. No Unity or AndroidRuntime errors in the filtered log. Other choices were tested in Unity. No physical phone or iOS check.

Commands assume a fresh APK destination and emulator port 5580.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/PersonalLifeRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/PersonalLife-$mode.log
tail -1 Logs/PersonalLife-$mode.log
done

cmp Logs/SeasonSweep.log Logs/PersonalLife-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/PersonalLife-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/PersonalLifeHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/PersonalLifeHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/PersonalLifeHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-PersonalLife-arm64.apk && cmp Touchline.apk Touchline-Legacy-PersonalLife-arm64.apk && shasum -a 256 Touchline-Legacy-PersonalLife-arm64.apk | tee Touchline-Legacy-PersonalLife-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-PersonalLife-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/PersonalLife-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-PersonalLife-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Follow the travel pass flow above. The offer varies by new career.
device exec-out screencap -p > Logs/LifeReturnAndroid.png
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Career turning points across seasons · 28 December 2026

TL010-A · [Playtest](Playtest.md#career-turning-points-across-seasons) · [Editor capture](captures/ShirtContest.png)

Five events add ten choices to the existing 16 turning points. A former-club meeting, change of manager, broken dressing-room promise, ongoing shirt rivalry and a later collaboration use the saved two-appearance commitment system. See [Career events](CareerEvents.md) for eligibility and [Decisions](Decisions.md) for the scope of the truce and club memory. Events can be skipped when other commitments are active. The 48 collectible stories remain unchanged.

Changed data/turningPoints.json and its runtime copy Assets/_Project/Art/Resources/Glasswater/Career.json, Simulation/Career/{CareerHonours,CareerMoments,ClubSelection,WorldFootball}.cs, Presentation/UI/AcademyHub.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, tests/Headless/MomentSweep.cs and docs/{CareerEvents,Decisions,DevelopmentStatus,Playtest,Touchline-v1/Backlog}.md plus the capture.

Seed 872101. The Malaysia Editor capture uses a controlled second-season rivalry and verifies accepting the truce and reopening the save. EditMode checks include registration failure, actual manager turnover, the timing of a former club meeting, a missed dressing-room promise, an unsuccessful truce, a rematch and collaboration. The catalogue test checks all 21 IDs including the previous 16. Logs/EditMode-1065.xml shows 289 passed, Logs/PlayMode-1654.xml shows nine regular tests passed and five explicit skips. Logs/Capture-1910.xml is the separate portrait case. Compilation and validation passed. Python reference, spec, catalogue checks and headless sweeps passed, including 84 controlled outcomes. macOS .NET emitted CSSM_ModuleLoad warnings and exited successfully.

Android arm64 development build and v2 signature passed. SHA-256 b5411c8d065080bc450bcba1600427f5a0ba76779db16abdcb56e56341301abe. On a disposable API 35 emulator in airplane mode the first launch reached the main menu. The same process continued through three league games with Seraya Park Stars. After a 3–1 win I promised Adi combination play, advanced without optional training and lost 1–2. The next advance preview opened [The empty seat](captures/EmptySeatAndroid.png) with the correct promise and both routes. No filtered Unity or AndroidRuntime errors appeared. One launch does not establish the cause of the previous build’s signal 9. The remaining new events were covered by automated checks. Physical devices, iOS and full multi-season Android play remain unverified.

Commands assume a new APK destination, free emulator port 5580 and a disposable read-only emulator.

```sh
python scripts/career_data.py --write
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CrossroadsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Crossroads-$mode.log
tail -1 Logs/Crossroads-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Crossroads-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Crossroads-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CrossroadsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CrossroadsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CrossroadsHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Crossroads-arm64.apk && cmp Touchline.apk Touchline-Legacy-Crossroads-arm64.apk && shasum -a 256 Touchline-Legacy-Crossroads-arm64.apk | tee Touchline-Legacy-Crossroads-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Crossroads-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Crossroads-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-Crossroads-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Play the three matches described above and open the promise follow-up.
device exec-out screencap -p > Logs/EmptySeatAndroid.png
device shell cmd connectivity airplane-mode
device shell pidof com.touchlinelegacy.game
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Weekly club invitations · 28 December 2026

TL010-A · [Playtest](Playtest.md#weekly-club-invitations) · [Editor capture](captures/WeeklyClub.png)

Four calendar weeks alternate the coach and No. 9. Previous sessions change later invitations, including a role reversal after crossing. One normal afternoon booking or a private pass closes the week. The Story tab records the latest session. Stepover, Curl and Chip now retain the mentor identity from their unlock event. Changed contacts leave written instructions. The prototype uses the current coach for court mentoring and the current striker for the finishing routes. Older unlocks without stored identities keep their previous cues. No explicit retirement cause or individual mentor name is inferred.

Changed Assets/_Project/Simulation/Career/{AcademySeason,CareerTechniques,ClubInvitations}.cs, ClubInvitations.cs.meta, Presentation/UI/AcademyHub.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs and docs/{Decisions,Playtest,DevelopmentStatus,Touchline-v1/Backlog}.md with capture evidence.

Malaysia offer seed 872101, week two slot 22. Unity compilation and validation passed. Logs/EditMode-90742.xml reports 283 passed, Logs/PlayMode-91438.xml reports 9 passed and five explicit skips. Logs/Capture-91757.xml passed separately, including booking and reopening the journal. Python reference, specifications, fixtures and headless simulations including holdouts passed. The macOS .NET process emitted CSSM_ModuleLoad warnings. Android arm64 development build, v2 signature and checksum passed. SHA-256 b8c3fdcb1ea33898618fe532abc1751ada743d88b3d36a39fa2974e3e5f58513.

On a disposable API 35 emulator the first process exited with signal 9 during launch. Android exit-info gave no cause. After relaunch in airplane mode I signed with Seraya Bay Olympic, took morning recovery and booked [Partner crossing with No. 9](captures/WeeklyClubAndroid.png). The [Story tab recorded the choice](captures/ClubNoteAndroid.png). No Unity or AndroidRuntime error was present in the filtered log. Cold-start reliability, physical phones and iOS remain unverified. The mentor regression advances the cohort year directly to isolate turnover. No full multi-season device run was performed.

Commands assume a new APK destination, a free port 5580 and a disposable read-only emulator.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/WeeklyClubRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/WeeklyClub-$mode.log
tail -1 Logs/WeeklyClub-$mode.log
done

cmp Logs/SeasonSweep.log Logs/WeeklyClub-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/WeeklyClub-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/WeeklyClubHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/WeeklyClubHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/WeeklyClubHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-WeeklyClub-arm64.apk && cmp Touchline.apk Touchline-Legacy-WeeklyClub-arm64.apk && shasum -a 256 Touchline-Legacy-WeeklyClub-arm64.apk | tee Touchline-Legacy-WeeklyClub-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-WeeklyClub-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/WeeklyClub-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-WeeklyClub-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell dumpsys activity exit-info com.touchlinelegacy.game
# For this run the first process exited. Relaunch and follow the playtest above.
device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# Story paths and match memories · 28 December 2026

TL010-A partial · [Playtest](Playtest.md#story-paths-and-match-memories) · [Editor capture](captures/Story-Memories.png)

All 16 choices across the eight original arcs now request a session and return a written review with a match result. The session unlocks a personal response. The optional extra week opens free slots without removing exclusions. Future location hints count skipped eligible slots, including fast-forward. The Academy journal retains one playable attacking decision and one parent decision, separate from written records. Missing or simulated footage falls back to text. Existing saves start tracking new choices and misses after upgrade. No invented retrospective incidents. See Decisions.md for the storage and replay limits.

Changed Assets/_Project/Presentation/UI/{AcademyHub,StoryRoutes,MatchScreen,MatchPad}.cs, Simulation/Career/{AcademyWeek,AcademySeason,StoryCallbacks,ClubSelection}.cs, both new .meta files and Tests/{EditMode/AcademyTests,EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs. Updated Decisions.md, Playtest.md, DevelopmentStatus.md, Touchline-v1/Backlog.md and the capture.

Malaysia seed 872101. The Editor capture uses a controlled 1–0 score and a booked combination session. The PlayMode test obtains a genuine decision from the league engine, suspends and resumes through the academy, then supplies completed scores to reach succession. It checks the archive at intake and compares saves before and after both generations’ practice. The initial bench test advanced one slot too many after the first fixture. Fixed its calendar setup without changing fixture eligibility.

Unity compilation and validation passed. 280 EditMode and 9 regular PlayMode tests passed. Five explicit captures were skipped in the normal run and the separate menu capture passed. Python reference, spec, fixture, headless and sweep checks passed. The macOS .NET process also printed CSSM_ModuleLoad warnings. Final reports are Logs/EditMode-81337.xml, Logs/PlayMode-80885.xml and Logs/Capture-82341.xml.

Android development build passed. SHA-256 0d3d012d0790e92d5e91474beeca0395fc326ccbf26d3f6f6b786d9573c0e0a6. APK signature v2 verified. In a disposable API 35 phone emulator in airplane mode I signed for Seraya Dale Athletic and verified the [eight paths](captures/StoryRoutesAndroid.png) and [hidden hints after reopening](captures/StoryHintsAndroid.png). No Unity or AndroidRuntime error entries appeared in the filtered log. Physical hardware, iOS and full offline season play were not tested. Named mentor departures and weekly invitation rotation remain open. The current archive letter works independently of mentor availability.

Verification commands from the repository root follow. The named APK copy assumes a fresh destination. Use a new filename for another build.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/StoryRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Story-$mode.log
tail -1 Logs/Story-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Story-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Story-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/StoryHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/StoryHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/StoryHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh EditMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Story-arm64.apk && cmp Touchline.apk Touchline-Legacy-Story-arm64.apk && shasum -a 256 Touchline-Legacy-Story-arm64.apk | tee Touchline-Legacy-Story-arm64.apk.sha256)
(cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Story-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:')
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/Story-emulator.log 2>&1 &
A="$HOME/Library/Android/sdk/platform-tools/adb"
device() { "$A" -s emulator-5580 "$@"; }
for i in {1..25}; do [[ "$(device shell getprop sys.boot_completed)" == 1 ]] && break; sleep 2; done
device shell getprop sys.boot_completed
device shell cmd connectivity airplane-mode enable && device shell svc wifi disable && device shell svc data disable
device shell cmd connectivity airplane-mode
device shell wm size
device shell cmd connectivity airplane-mode | grep -x enabled && device install Builds/Android/Touchline-Legacy-Story-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Follow the Story paths steps in Playtest.md before stopping the temporary emulator.
device shell cmd connectivity airplane-mode
device logcat -d -s Unity:E AndroidRuntime:E | tail -6
device emu kill
```

# First-season dressing room · 28 December 2026

TL010-A partial · [Playtest](Playtest.md#first-season-dressing-room) · [Editor briefing](captures/DressingRoom.png)

Eight optional first-season scenes with Owen, Adi and Malik use the existing portraits, recent domestic result and available match incidents. The Editor screenshot uses a controlled Malaysia career with offer seed 872101 and a supplied 68th-minute save. Promises settle after the next domestic match. Relationship choices affect coach trust, team bonds, rivalry and opportunities for extra practice. Story now includes a recap and a relationship hint preference. A written note follows the parent into the next academy trial. See Decisions.md for the scope and Touchline-v1/Backlog.md for remaining work.

Changed Assets/_Project/Core/Models/CityStories.cs, Presentation/UI/{AcademyHub,CityScreen}.cs, Simulation/Career/{AcademySeason,AcademyWeek,CareerMoments,ClubSelection,DressingRoom}.cs, DressingRoom.cs.meta and Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs plus the documentation and captures.

Unity compiled and validated. 276 EditMode tests passed including both response paths across all eight conversations, private decline, expiration, a missed goal, save reloads, non-mutating previews, After Hours identity and family memory. Eight regular PlayMode cases passed, five explicit cases skipped by default. The separate Capture case passed with conversation entry, answer, reload and hint toggle. Reference, specification, fixture and headless runs passed. Shot, defence, winger and attack outputs matched the Intake build byte for byte.

The Android arm64 development APK passed checksum and signing checks. Offline on an API 35 emulator, Seraya Heights Wanderers lost 1–3 with a goal by the player. [Owen recognised the goal](captures/DressingAndroid.png). The accepted [shoulder-check promise](captures/DressingPromise.png) was fulfilled during scheduled club duties. A 1–0 away win led to [Owen’s reply, +1 trust and Adi’s invitation](captures/DressingCallback.png). No Unity or Android runtime errors were logged.

Physical phone and iOS checks remain open. The eight dressing-room conversations are separate from the eight collectible storylines. The follow-up uses text, not playable match recordings. Next extend the original storylines with recorded match callbacks and pre-retirement catch-up.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/DressingRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Dressing-$mode.log
tail -1 Logs/Dressing-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Dressing-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Dressing-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/DressingHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/DressingHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/DressingHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Dressing-arm64.apk && cmp Touchline.apk Touchline-Legacy-Dressing-arm64.apk && shasum -a 256 Touchline-Legacy-Dressing-arm64.apk | tee Touchline-Legacy-Dressing-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Dressing-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Academy entrance · 28 December 2026

TL009-B VERIFY · [Playtest](Playtest.md#academy-entrance-trial) · [Editor trial briefing](captures/Academy-Entrance.png)

The first intake at slot zero uses replay seeds 872203, 872204 and 872205. A new right-wing signing can settle a short pass, carry forward one metre and recover goal-side. Two successes earn a squad trial. A timeout cannot earn a pass. The selected minute caps and weekly retry schedule are prototype choices documented in Decisions.md. Existing signed careers keep their selection.

Changed Assets/_Project/Simulation/Career/{AcademyEntrance,AcademyWeek}.cs with metadata for the new file, Simulation/MatchEngine/{FullMatch,MatchTechniques}.cs, Presentation/UI/{AcademyHub,MatchScreen}.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs, Decisions.md, Playtest.md and Touchline-v1/Backlog.md.

Unity compiled and validated. 273 EditMode tests passed including all eight results, stale submissions, health caps and reloads. Eight PlayMode tests passed, five explicit cases skipped in the regular run. The new UI test used a tap, drag and Recover, leaving and resuming the movement episode before earning 3/3. The separate portrait capture passed. Reference, specifications, catalogue, headless and holdout checks passed. Shot, defence, winger and attack logs matched the preceding build byte for byte.

The Android arm64 APK passed signing and checksum verification. With airplane mode enabled on an API 35 emulator I signed for Seraya Crest City in Malaysia, opened the [briefing](captures/TrialAndroid.png), passed [Receive](captures/TrialReceive.png), [Move](captures/TrialMove.png) and [Recover](captures/TrialRecover.png), then returned to the [coach report](captures/TrialReport.png) showing 3/3 and a 90-minute cap. No Unity or Android runtime errors were logged.

Physical phones and iOS remain unverified. The playable role is right winger. Next check first-team selection and coach feedback under real touch conditions.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/IntakeRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Intake-$mode.log
tail -1 Logs/Intake-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Intake-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Intake-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/IntakeHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/IntakeHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/IntakeHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Intake-arm64.apk && cmp Touchline.apk Touchline-Legacy-Intake-arm64.apk && shasum -a 256 Touchline-Legacy-Intake-arm64.apk | tee Touchline-Legacy-Intake-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Intake-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Club selection and contracts · 28 December 2026

TL009-B VERIFY · [Playtest](Playtest.md#earn-your-place) · [Midseason offers](captures/Selection-Contracts.png)

Seed 872101, Malaysia at round 11 of 22. The portrait check loads a controlled offer window, reviews the transfer, signs and checks that the comparison closes. Visual inspection caught overlapping crests and an intermittent Editor glyph issue. The final image is legible. All three buttons now have a crest position assertion.

Changed Simulation/Career/{ClubSelection,AcademySeason,AcademyWeek,CareerHonours,WorldFootball}.cs and ClubSelection.cs.meta, Presentation/UI/AcademyHub.cs, Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs under Assets/_Project, Decisions.md, Playtest.md and Touchline-v1/Backlog.md. Selection v1 is additive to existing saves. Budget and role thresholds are prototype values documented in Decisions.md.

Unity 6000.7.1f1 compiled and validated. 265 EditMode tests passed. Seven regular PlayMode cases passed, five explicit cases skipped by default. Capture passed separately after the final button adjustment. Reference, specifications, career fixtures, headless and holdout checks passed. Shot, defence, winger and attack outputs matched Continuity byte for byte. Coverage includes both settlement outcomes, coach and partner continuity, review weights, substitute accounting, open training, health limits, contact requirements and cooldown reloads.

The arm64 development APK passed SHA-256 and signature checks. On an API 35 emulator in airplane mode I selected Asia, Malaysia and Seraya Vale United and reached [the first week](captures/Selection-Android.png). No Unity or Android runtime errors were logged. The Android check did not reach midseason. No physical phone or iOS check.

Known gaps include the three-episode academy trial, broader positional demand and competing AI signings. Transfers remain domestic. The no-bid fallback retains training at the current club. No separate free-agent economy. Bench scores use an abstract seeded result. Next complete the academy trial with receiving, movement and recovery challenges and feedback.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/SelectionRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Selection-$mode.log
tail -1 Logs/Selection-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Selection-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Selection-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/SelectionHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/SelectionHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/SelectionHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Compile && scripts/unity.sh Capture && scripts/unity.sh PlayMode && scripts/unity.sh Validate
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Selection-arm64.apk && cmp Touchline.apk Touchline-Legacy-Selection-arm64.apk && shasum -a 256 Touchline-Legacy-Selection-arm64.apk | tee Touchline-Legacy-Selection-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Selection-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Season continuity · 28 December 2026

TL009-C VERIFY · [Playtest](Playtest.md#follow-the-summers) · [Android league](captures/Continuity-League.png) · [Editor handover](captures/Continuity-Summer.png)

Seed 872101, Malaysia. The new EditMode test completes two domestic calendars with supplied scores and simulates 16 intervening summers per generation. Across 100 signed handovers it checks 1,800 consecutive title years, reloads, unique offers, roster rotation, fixture order and fresh chemistry. Separate tests cover a forced transfer reunion, an interrupted promotion season and archive stability. These are calendar tests, not 1,800 seasons of real-time match play.

Changed Simulation/Career/{SeasonContinuity,AcademySeason,AcademyWeek,CareerHonours,WorldFootball}.cs, SeasonContinuity.cs.meta, Presentation/UI/AcademyHub.cs and Tests/{EditMode/CareerHonoursTests,PlayMode/SceneFlowTests}.cs under Assets/_Project. See Decisions.md for prototype assumptions and Touchline-v1/Backlog.md for dependencies.

Unity compilation, 258 EditMode tests and seven regular PlayMode tests passed. Five explicit cases were skipped by default. Reference, fixture, specification and headless checks passed. Shot, defence, winger and attack logs match the FamilyFilm build. An initial failure exposed sorting of zero-round tables. Saved fixture order now survives. The division assertion was also corrected to read the division field.

Android arm64 development build verified by checksum and signature. Offline API 35 emulator reached Asia → Malaysia → sign → League and showed 22 fixtures, budget, coach and teammate intake. No Unity or Android runtime errors were logged. The first Editor capture succeeded, then one rerun showed an empty text layer at StartAsia. Final isolated Capture and Validate passed. Asia and the five-year retirement digest were visually checked. The transient Editor rendering failure remains unexplained.

The rotation is a compact club model. Coach and budget changes do not yet drive tactics or contract terms. Timing currently tracks the number nine. Full named squad histories, other post-retirement family roles and hardware checks on Android and iOS remain open. Next verify contract and relationship behaviour with named squad members.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ContinuityRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Continuity-$mode.log
tail -1 Logs/Continuity-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Continuity-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Continuity-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/ContinuityHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/ContinuityHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/ContinuityHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh Validate
scripts/unity.sh Validate && scripts/unity.sh Capture
(scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-Continuity-arm64.apk && cmp Touchline.apk Touchline-Legacy-Continuity-arm64.apk && shasum -a 256 Touchline-Legacy-Continuity-arm64.apk | tee Touchline-Legacy-Continuity-arm64.apk.sha256)
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-Continuity-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Family teaching · 28 December 2026

[Playtest](Playtest.md#family-film-room) · [Android locker](captures/Family-Locker.png) · [Android demo](captures/Family-Android.png) · [Editor demo](captures/Family-CoachDemo.png)

TL008-S1 VERIFY. Six coach demos and the family archive use positional 2D replays. Seed 872104, slot 1, ratings 64. A successor can study one immediate-parent technique during season one or train independently. No inherited equipment, mastery, chemistry or stat increase. Saves without footage retain cues. See Decisions.md and Touchline-v1/Backlog.md.

Changed Simulation/Career/{AcademyWeek,AcademySeason,CareerTechniques,FamilyTeaching}.cs, Simulation/MatchEngine/MatchTechniques.cs, Presentation/UI/{AcademyHub,TechniqueReplay}.cs and Tests/{EditMode/AcademyTests,PlayMode/SceneFlowTests}.cs under Assets/_Project, including metadata for new scripts.

Unity compiled and validated. 255 EditMode tests passed including two reloads and all six demos. Seven ordinary PlayMode tests passed, five explicit cases skipped by default. Capture and MatchCapture passed separately. The first menu capture had distorted text despite passing its pixel check. An isolated repeat rendered correctly. Reference, specifications, catalogue, headless and holdout runs passed. Shot, defence, winger and attack logs matched the preceding technique build.

Android arm64 development APK passed SHA-256 and signature verification. API 35 emulator in airplane mode reached Malaysia → first offer → Techniques → Step-over → Pause replay with no Unity or Android runtime errors logged. Physical devices, iOS and a full succession via touch remain unverified. Check those next.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FamilyFilmRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/FamilyFilm-$mode.log
tail -1 Logs/FamilyFilm-$mode.log
done

cmp Logs/SeasonSweep.log Logs/FamilyFilm-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/FamilyFilm-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FamilyFilmHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FamilyFilmHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FamilyFilmHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FamilyFilm-arm64.apk && cmp Touchline.apk Touchline-Legacy-FamilyFilm-arm64.apk && shasum -a 256 Touchline-Legacy-FamilyFilm-arm64.apk | tee Touchline-Legacy-FamilyFilm-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FamilyFilm-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Mentor discovery · 28 December 2026

Three journal events open [mentor sessions](Playtest.md#meet-a-mentor). Changed AcademyHub, MatchScreen, AcademyWeek, CareerTechniques, MatchTechniques, AcademyTests and SceneFlowTests. Seed 872104 at slot 1 with ratings 64. Unity compilation, 253 EditMode tests and seven regular PlayMode tests passed. The new tests exercise successful introductions, a failed attempt, save reload and both discovery routes. Free practice remains separate.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
```

# Career techniques · 28 December 2026

Local feature/career-techniques includes earlier uncommitted work. [Playtest](Playtest.md#build-a-career-kit) · [Decision](Decisions.md#career-technique-progression) · [Locker](captures/CareerTechniques.png)

Changed Assets/_Project/Simulation/Career/{AcademyWeek,CareerTechniques}.cs, Simulation/MatchEngine/{FullMatch,MatchFootwork,MatchTechniques}.cs and the two new technique script metadata files, Presentation/UI/{AcademyHub,MatchScreen,MatchPad}.cs, Tests/{EditMode/AcademyTests,PlayMode/SceneFlowTests}.cs and Presentation/UI/Foundation.uss under Assets/_Project. Updated docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and linked captures.

Booked trial replay seed 872104 at calendar slot 1 with ratings 64. The first probe showed that measuring only forward progress rejected lateral exits. The tests now check real trial outcomes using the exit direction. The new versioned book keeps historical story rewards separate. New career fixtures enforce equipped specialists. Existing in-progress fixture snapshots keep prior controls for that match.

All 249 EditMode tests and seven regular PlayMode tests passed, including pause and resume across scenes and the mirrored mastery challenge. Five explicit tests were excluded from regular PlayMode. Headless, specification, catalogue and Python regression checks passed. The four comparable sweeps were byte-identical to the previous build.

The six techniques are Body feint, Step-over, Directional cut, Stop and go, Curled finish and Chip. The cut and stop-and-go training routes are provisional. Event and mentor shortcuts, other technique categories, accessible coach trials and family clips remain outside this pass. Physical Android hardware and iOS were not verified.

Unity compilation and validation passed. One Editor Capture run missed the Asia title. A subsequent automated pass had visibly distorted text across menu and match captures. With the emulator closed, both Capture and MatchCapture passed again and the inspected text was readable. The exact cause remains unconfirmed. Check images in addition to the bright-pixel test.

CareerTechniques ARM64 passed SHA-256 and v2 signature verification. On a temporary API 35 emulator in airplane mode the [Asia list](captures/KitAsia.png), locker and [booking preview](captures/KitBook.png) rendered correctly. A Malaysian career reached the [first Shield and pivot attempt](captures/KitAttempt.png). The sampled Unity and AndroidRuntime error log was empty.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/CareerKitRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/CareerKit-$mode.log
tail -1 Logs/CareerKit-$mode.log
done

cmp Logs/SeasonSweep.log Logs/CareerKit-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/CareerKit-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/CareerKitHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/CareerKitHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/CareerKitHold-attack.log

for s in shot-sweep defence-sweep winger-sweep attack; do cmp Logs/Skills-$s.log Logs/CareerKit-$s.log; done
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-CareerTechniques-arm64.apk && cmp Touchline.apk Touchline-Legacy-CareerTechniques-arm64.apk && shasum -a 256 Touchline-Legacy-CareerTechniques-arm64.apk | tee Touchline-Legacy-CareerTechniques-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-CareerTechniques-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Dribble training preset · 27 December 2026

Local feature/dribble-techniques retains earlier uncommitted work. [Playtest](Playtest.md#try-the-dribble-preset) · [Decision](Decisions.md#dribble-training-preset)

Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchFootwork}.cs, Assets/_Project/Presentation/UI/{MatchMotion,MatchPad,MatchScreen}.cs, Assets/_Project/Presentation/UI/Foundation.uss, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and linked captures.

Seed 872101 in Beat the press · [Selection](captures/TechniqueSelector.png) · [Body feint](captures/TechniqueBodyFeint.png) · [Cut](captures/TechniqueCut.png) · [Stepover](captures/TechniqueStepover.png) · [Stop and go](captures/TechniqueStopGo.png). Practice-only preset. Career training, equipment and dedicated accessible select-then-tap mode are still open. These are procedural poses and may clip or look similar from behind. Review execution timing and thumb reach on a phone.

The first build found a duplicate local name for exit depth, corrected before running the final suites. Compilation, validation, 237 EditMode tests, six regular PlayMode tests and separate MatchCapture passed. Five explicit tests were skipped in regular PlayMode. Captures used pointer events for cancellation, base tap and the three gestures. Tests check mirrored cuts, rating-dependent setup and touch distance, mid-move restoration and commitment guards. Reference, specification, catalogue and headless checks passed. The four comparable sweeps matched the previous build byte for byte.

FootSkills ARM64 passed SHA-256 and APK v2 verification. A temporary API 35 emulator in airplane mode reached Beat the press. An upward swipe from Feint [highlighted Step Over](captures/SkillsTab.png). The next sampled frame showed [another decision in possession](captures/SkillsExit.png). The capture missed the intervening animation on Android. Physical Android and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/SkillsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Skills-$mode.log
tail -1 Logs/Skills-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Skills-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Skills-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/SkillsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/SkillsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/SkillsHold-attack.log

for s in shot-sweep defence-sweep winger-sweep attack; do cmp Logs/Reads-$s.log Logs/Skills-$s.log; done
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FootSkills-arm64.apk && cmp Touchline.apk Touchline-Legacy-FootSkills-arm64.apk && shasum -a 256 Touchline-Legacy-FootSkills-arm64.apk | tee Touchline-Legacy-FootSkills-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FootSkills-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Reading a body feint · 27 December 2026

Local feature/duel-reads retains earlier uncommitted work. [Playtest](Playtest.md#read-the-fullback) · [Decision](Decisions.md#reading-a-body-feint)

Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchFootwork}.cs, Assets/_Project/Presentation/UI/{MatchMotion,MatchScreen}.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and linked captures.

Seed 872101 in Beat the press · [Shift](captures/ReadShift.png) · [Hold](captures/ReadHold.png) · [Step](captures/ReadStep.png). The third sample puts a defender directly ahead. Some body overlap is visible. The HUD names the reaction during the existing 40-tick control window. Check whether this is legible on a phone. Skill gating and the technique modifier are separate work.

The first compile found a duplicate local name in the pose loop. A stationary-cover fixture initially inherited movement. Renamed the local, set the stationary input explicitly and added a moving-cover case. The final Unity run passed compilation, validation, 232 EditMode tests, six regular PlayMode tests and the separate MatchCapture. Five explicit tests were skipped in regular PlayMode. Tests include mirrored reads, delayed commitment, changing a hidden exit without changing the reaction, early dispossession, and save restoration mid-feint. A prior-version save was not exercised. Reference, spec, catalogue and headless checks passed. The four comparable sweeps matched the preceding build byte for byte.

DuelReads ARM64 passed SHA-256 and v2 signature verification. In airplane mode on a temporary API 35 emulator, Play 11 v 11 → Beat the press → neutral Feint displayed [BITES](captures/ReadsAndroid.png) and returned to [the next decision](captures/ReadsNext.png) in possession. The sampled Unity and AndroidRuntime error log was empty. Physical Android devices and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ReadsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Reads-$mode.log
tail -1 Logs/Reads-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Reads-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Reads-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/ReadsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/ReadsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/ReadsHold-attack.log

for s in shot-sweep defence-sweep winger-sweep attack; do cmp Logs/Vision-$s.log Logs/Reads-$s.log; done
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-DuelReads-arm64.apk && cmp Touchline.apk Touchline-Legacy-DuelReads-arm64.apk && shasum -a 256 Touchline-Legacy-DuelReads-arm64.apk | tee Touchline-Legacy-DuelReads-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-DuelReads-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Close duel visibility · 27 December 2026

Local feature/duel-camera retains previous uncommitted changes. [Playtest](Playtest.md#read-the-ball-in-a-duel) · [Decision](Decisions.md#close-duel-visibility)

Changed Assets/_Project/Presentation/UI/{EyeView,MatchMotion,MatchScreen,FoundationScreen}.cs, Assets/_Project/Presentation/UI/Foundation.uss, Assets/_Project/Tests/PlayMode/FixtureTests.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and the linked captures. The two screen wrappers only extend the Editor test hook. Simulation, tuning data and saves remain unchanged.

Seed 872101 · [Before](captures/ShoulderDuel.png) · [Pressure](captures/Vision-ShoulderDuel.png) · [Clear](captures/Vision-DuelClear.png) · [Shield](captures/Vision-DuelShield.png)

The first capture failed because the carrier triggered a ring in open space. A narrower sightline check for the carrier removed it. Moving sideways as the camera lifts reveals more of the ball. The projection check is approximate and the ball can still be partially obscured. Boot height correction is vertical and bounded. Sliding during turns and crowding remain for phone review.

Headless suites passed and the four comparable simulation logs matched the previous build byte for byte. Python reference, specification and catalogue checks passed.

Unity compilation and validation passed. All 224 EditMode and six regular PlayMode tests passed. Five explicit tests were excluded from the regular run. MatchCapture passed separately, including projected ring alignment, clearing, reduced-motion stability, boot clearance in the staged contact, defender stance and simulation state preservation.

DuelVision ARM64 passed SHA-256 and APK v2 signature verification. A temporary API 35 emulator in airplane mode reached [Beat the press](captures/VisionDrill.png). The ring can appear around a visible ball between the boots. The sampled Unity and AndroidRuntime error log was empty. This checks offline entry, not touch feel. Physical devices and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/VisionRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Vision-$mode.log
tail -1 Logs/Vision-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Vision-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Vision-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/VisionHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/VisionHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/VisionHold-attack.log

for s in shot-sweep defence-sweep winger-sweep attack; do cmp Logs/Turns-$s.log Logs/Vision-$s.log; done
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-DuelVision-arm64.apk && cmp Touchline.apk Touchline-Legacy-DuelVision-arm64.apk && shasum -a 256 Touchline-Legacy-DuelVision-arm64.apk | tee Touchline-Legacy-DuelVision-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-DuelVision-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Turning and shoulder contact · 27 December 2026

Branch `feature/contact-turns` retains earlier uncommitted work. [Decision](Decisions.md#turning-and-shoulder-contact) · [Playtest](Playtest.md#cut-back-under-pressure)

Changed Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchFootwork}.cs, Assets/_Project/Presentation/UI/MatchMotion.cs, Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, docs/{DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and the linked captures.

Seed 872101 · [Shoulder contact](captures/ShoulderDuel.png) · [Turn](captures/CarryTurn.png). These Editor samples stage incoming velocities and positions in Beat the press. A nearby marker can still obscure the ball. Check crowded situations and sideline behaviour on hardware. The response applies to opponents during manual close control. It does not simulate collisions for the entire team or guarantee separation in crowds. The GDD sets the intent for turning and shielding. Rotation limits and distances are prototype assumptions.

Unity compilation, 224 EditMode tests, six regular PlayMode tests, separate MatchCapture and validation passed. Five explicit tests were skipped by the regular PlayMode run. Both mirrored tests preserved 76 mm/tick forward travel and stopped lateral closing. Restore remained deterministic. Headless runs passed. Shot, defence, winger and aggressive attack sweep logs matched the prior DuelStep runs byte for byte.

ContactTurns ARM64 passed checksum and v2 signature verification. A temporary Android API 35 emulator in airplane mode reached [Beat the press](captures/TurnsDrill.png). Android's Digital Wellbeing service briefly stopped responding. The sampled Unity and AndroidRuntime error logs were empty. Verified entry and controls only. Physical Android, multi-touch feel and iOS remain unverified.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/TurnsRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Turns-$mode.log
tail -1 Logs/Turns-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Turns-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Turns-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/TurnsHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/TurnsHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/TurnsHold-attack.log

for s in shot-sweep defence-sweep winger-sweep attack; do cmp Logs/Turns-$s.log Logs/DuelStep-$s.log; done
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-ContactTurns-arm64.apk && cmp Touchline.apk Touchline-Legacy-ContactTurns-arm64.apk && shasum -a 256 Touchline-Legacy-ContactTurns-arm64.apk | tee Touchline-Legacy-ContactTurns-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-ContactTurns-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Movement and close control · 27 December 2026

Local branch `feature/duel-movement` includes earlier uncommitted changes. [Playtest](Playtest.md#turn-away-from-pressure) · [Decision](Decisions.md#footwork-and-manual-possession)

Changed under Assets/_Project, Simulation/MatchEngine/{FullMatch,MatchControl,MatchFootwork}.cs and MatchFootwork.cs.meta, Presentation/UI/{EyeView,MatchMotion,MatchPad,MatchScreen}.cs and Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs. Updated docs/{Decisions,Playtest,DevelopmentStatus,Touchline-v1/Backlog}.md and added the linked captures.

Seed 872101 · [Shield](captures/DuelShield.png) · [Carry](captures/DuelCarry.png) · [Tackle](captures/DuelTackle.png)

Stride phase advances with movement. The tackle locks a leg at commitment and a successful poke shows a stumble. Touch weight affects ball reach and push distance. Facing the marker exposes the ball during a shield. Initial captures revealed a CALL prompt while carrying. Only a teammate in possession can now trigger that prompt.

Passed reference, specifications, catalogue, headless runs and baseline shot comparison. Unity compilation, validation, 221 EditMode tests, six regular PlayMode tests and MatchCapture passed. Five explicit tests were excluded from regular PlayMode. DuelControl ARM64 passed SHA-256 and APK v2 verification and launched offline on a temporary API 35 emulator. [Close down](captures/DuelPress.png) displayed the four defensive actions. No Unity or AndroidRuntime errors appeared in the sampled log. This verifies entry only.

The close-control point is used for challenges and 3D placement. The simulation still launches passes and shots from the possession anchor. These are procedural poses and do not resolve all body intersections. The tests check controlled samples, including save and restore, and cannot judge how continuous movement feels on hardware. Check on a phone before closing VERIFY. No physical Android device or iOS test.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/DuelStepRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/DuelStep-$mode.log
tail -1 Logs/DuelStep-$mode.log
done

cmp Logs/SeasonSweep.log Logs/DuelStep-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/DuelStep-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/DuelHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/DuelHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/DuelHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-DuelControl-arm64.apk && cmp Touchline.apk Touchline-Legacy-DuelControl-arm64.apk && shasum -a 256 Touchline-Legacy-DuelControl-arm64.apk | tee Touchline-Legacy-DuelControl-arm64.apk.sha256
export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-DuelControl-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
```

# Keeper reactions and blocks · 27 December 2026

Local feature/keeper-reactions retains earlier uncommitted work. [Playtest](Playtest.md#follow-a-save-or-block) · [Decision](Decisions.md#keeper-movement-and-defensive-contact).

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/{EyeView,MatchMotion,MatchScreen}.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, Assets/_Project/Tests/PlayMode/FixtureTests.cs, tests/Headless/Program.cs, docs/Decisions.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, this file and the five listed Editor captures and docs/captures/Keeper-Android.png.

[Glove contact](captures/Keeper-GloveContact.png) · [Landing](captures/Keeper-KeeperLanding.png) · [Catch](captures/Keeper-AfterSaved.png) · [Outfield block](captures/Keeper-ShotBlock.png) · [Recovery](captures/Keeper-BlockRace.png)

The final KeeperRebounds ARM64 development build passed checksum and signature verification. On the temporary read-only API 35 emulator with airplane mode enabled, Play 11 v 11 → Rebound reached the [second-chance decision](captures/Keeper-Android.png). The sampled log contained no Unity or AndroidRuntime error entries.

Compilation and validation passed. All 218 EditMode tests and six regular PlayMode tests passed. Five explicit tests were excluded from the regular run. MatchCapture passed separately. A defender collecting a deflected user shot now stays visible before the game returns overhead. The capture verifies that the simulation tick holds during this reaction.

Two groups of 20 fully simulated matches, alternating home and away. Rebounds include keeper parries and outfield deflections. Count the next controlled contact with no restart. These are game tuning observations.

| Measure | 872101–872120 | 910201–910220 |
|---|---:|---:|
| Caught | 24 | 27 |
| Parried | 22 | 19 |
| Hard blocks deflected | 89 | 83 |
| Recovered by attacking side | 71 | 67 |
| Recovered by defending side | 40 | 35 |
| Shots per match | 20.60 | 18.15 |
| Goals per match | 2.45 | 2.05 |

Review attacking recovery frequency and keeper contact on a phone. The separate aggressive shooting script averaged 33.25 and 33.75 shots per match, with 4.10 and 3.90 goals. Pressure and rebound balance remain open. Android hardware and iOS remain unverified. Older mid-rebound saves lack contact pose history.

Seed 872101. The Editor fixture stages a 480 mm per tick shot to test keeper and outfield contact. The first captures showed the shooter's head in front of the contact. The updated camera lifts only after release and retains the original angle with reduced motion. The review harness adds a bottom review bar.

Headless fixture summaries matched byte for byte on repeat for both seed groups in all three modes. Existing isolated shot results were unchanged. Automated checks cover mirrored parries, contact before extension, strong and soft blocks, save restoration, restart rules and a second finish after a live parry.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/LiveRaceRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/LiveRace-$mode.log
tail -1 Logs/LiveRace-$mode.log
done

cmp Logs/SeasonSweep.log Logs/LiveRace-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/LiveRace-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/LiveRaceHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/LiveRaceHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/LiveRaceHold-attack.log

scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android && cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-KeeperRebounds-arm64.apk && cmp Touchline.apk Touchline-Legacy-KeeperRebounds-arm64.apk && shasum -a 256 Touchline-Legacy-KeeperRebounds-arm64.apk | tee Touchline-Legacy-KeeperRebounds-arm64.apk.sha256
```

From the root, verify this build and use the read-only API 35 emulator setup below.

```sh
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-KeeperRebounds-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
device install Builds/Android/Touchline-Legacy-KeeperRebounds-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Select Play 11 v 11 and Rebound
device exec-out screencap -p > Logs/KRChance.png
device logcat -d -s Unity:E AndroidRuntime:E
device emu kill
```

# Finishing decisions · 27 December 2026

Local feature/finishing-decisions retains prior uncommitted work. [Playtest](Playtest.md#finish-or-square-the-ball) · [Decision](Decisions.md#finishing-in-traffic).

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/Program.cs, docs/Decisions.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, docs/captures/FinishDecisionMatch.png and this file. Manual shooting, practice scenarios and the GDD are unchanged.

Seeds 872101–872120 and a second group 910201–910220 were run with three policies. All averages are per match across both sides. The attacking winger script shoots from central positions and lofts every wide chance in its attacking zone. Its previous shot averages were 36.15 and 36.00.

| Policy | Shots | Goals | Second group shots | Second group goals |
|---|---:|---:|---:|---:|
| Simulated | 19.80 | 1.80 | 19.45 | 2.25 |
| Pass first | 17.75 | 1.85 | 17.70 | 1.40 |
| Aggressive | 31.35 | 3.35 | 30.70 | 3.10 |

The original aggressive group produced 128 AI headers, down from 292. There were 398 square passes from finishing decisions. Check whether attacks recycle too often and whether the 1.5 m threshold misses plausible headers. Simulated teams retained 313 of 472 and 278 of 418 wide cutbacks. Physical Android and iOS still need review.

Unity compilation and validation passed. Six regular PlayMode tests passed, with five explicit cases excluded. MatchCapture ran separately and passed. The older Finishing APK was preserved after the no-overwrite copy stopped. The new FinishingDecisions APK matched the build output and passed checksum and signature verification. The API 35 read-only emulator entered [Full Match offline](captures/FinishDecisionMatch.png) with no Unity or AndroidRuntime errors in the sampled log. The Android check confirms launch and match entry. AI choices were verified in the headless and Unity tests.

An early tuning attempt failed the shot-volume regression. Requiring positive forward movement excluded viable sideways finishes. Removing that condition and checking actual cover, room and angle restored shot volume without changing existing expectations. All 210 EditMode tests passed, including clear and covered approaches in both directions, a low contact, an offside option and a restored fixture. Decision logging reproduced the same match summaries byte for byte.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/FinishingRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Finishing-$mode.log
tail -1 Logs/Finishing-$mode.log
done

cmp Logs/SeasonSweep.log Logs/Finishing-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/Finishing-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/FinishHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/FinishHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/FinishHold-attack.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack --trace-finishes > Logs/FinTrace.log 2> Logs/FinTrace-details.log
cmp Logs/FinTrace.log Logs/Finishing-attack.log
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Android
(cd Builds/Android && cp -n Touchline.apk Touchline-Legacy-FinishingDecisions-arm64.apk && cmp Touchline.apk Touchline-Legacy-FinishingDecisions-arm64.apk && shasum -a 256 Touchline-Legacy-FinishingDecisions-arm64.apk | tee Touchline-Legacy-FinishingDecisions-arm64.apk.sha256)
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-FinishingDecisions-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
```

After the read-only emulator setup below, with airplane mode enabled, use

```sh
device install Builds/Android/Touchline-Legacy-FinishingDecisions-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# Open Play 11 v 11 and Full Match
device exec-out screencap -p > Logs/FinishDecisionMatch.png
device logcat -d -s Unity:E AndroidRuntime:E
device emu kill
```

# Box coverage · 27 December 2026

Local feature/box-coverage retains earlier uncommitted work. [Decision](Decisions.md#defending-central-space-during-delivery) · [Playtest](Playtest.md#beat-the-box-defence).

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/Program.cs, docs/Decisions.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, docs/captures/BoxLive.png and this file.

The development APK passed checksum and APK v2 signature checks. [Live 11 v 11](captures/BoxLive.png) was captured on a temporary API 35 emulator in airplane mode. The sampled log had no Unity or AndroidRuntime errors. The emulator check covers launch and match entry only. All three original sweep logs matched their repeat runs byte for byte. No change to the GDD, save format, practice drills or manual shot controls.

The first 20 matches use seeds 872101–872120. The separate holdout uses 910201–910220. Each alternates home and away. Retention counts a teammate gaining control of a wide open-play cutback. Shot and goal means include both teams. The attack script shoots at every central opportunity in its attacking zone and lofts every wide ball there.

| Metric | Earlier build | Box coverage | Holdout |
|---|---:|---:|---:|
| AI cutbacks retained | 439/452 | 272/412 | 263/404 |
| AI shots per match | 32.25 | 21.70 | 24.05 |
| AI goals per match | 2.30 | 2.60 | 1.75 |
| AI direct tackle wins | 25.65 | 13.55 | 12.70 |
| Aggressive script shots per match | 45.10 | 36.15 | 36.00 |
| Aggressive script goals per match | 5.35 | 4.10 | 3.65 |

Watch for fewer direct tackles as interceptions increase. The aggressive script still yields many shots while the pass-first script averages 18.10 shots and 0.90 goals in the original group. Human pacing, physical Android and iOS remain unverified. The thresholds in the sweep are regression checks, not calibrated real-world rates.

Unity compiled and validated, 203 EditMode tests and six regular PlayMode tests passed. Five explicit tests were excluded from the regular run. MatchCapture passed separately. The new tests use seed 872101 for mirrored contacts, saved flight, an absent recovering marker, loft exclusion and delayed reaction.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/BoxCoverageRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/BoxCoverage-$mode.log
tail -1 Logs/BoxCoverage-$mode.log
done

cmp Logs/SeasonSweep.log Logs/BoxCoverage-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/BoxCoverage-attack.log
set -e
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defence-sweep --holdout > Logs/BoxHold-defence-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --holdout > Logs/BoxHold-winger-sweep.log
dotnet run --project tests/Headless --configuration Release --no-build -- --winger-sweep --attack --holdout > Logs/BoxHold-attack.log

scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Android
(
cd Builds/Android
apk=Touchline-Legacy-BoxCoverage-arm64.apk
cp -n Touchline.apk "$apk" && cmp Touchline.apk "$apk" && shasum -a 256 "$apk" > "$apk.sha256"
)
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-BoxCoverage-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
```

Use the read-only emulator setup in Winger involvement below with this build. After enabling airplane mode, launch the app and open Full Match.

```sh
device install Builds/Android/Touchline-Legacy-BoxCoverage-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
device exec-out screencap -p > Logs/BoxLive.png
device logcat -d -s Unity:E AndroidRuntime:E
device emu kill
```

# Wide attacks · 27 December 2026

Local feature/wide-attacks retains earlier uncommitted work. [Playtest](Playtest.md#combine-on-the-wing) · [Decision](Decisions.md#wide-attacks-and-the-second-run).

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/{MatchPad,MatchScreen}.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, Assets/_Project/Tests/PlayMode/FixtureTests.cs, tests/Headless/Program.cs, docs/Decisions.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, docs/captures/{OutsideRun,WideMatch}.png and this file.

Unity compiled, validated and passed MatchCapture. [Staged overlap at seed 872101](captures/OutsideRun.png) includes Editor review controls. The ARM64 APK passed checksum and v2 signature verification. A disposable API 35 emulator in airplane mode reached [live 11 v 11](captures/WideMatch.png) without Unity or AndroidRuntime errors in the sampled log. Brief injected menu taps did not consistently register. A 180 ms press worked. Physical Android, iOS and a live overlap on a phone remain unverified.

The defence sweep tracks releases from open play more than 33.7 m upfield and 16.2 m wide of centre. The totals below cover both sides in 20 delegated matches, seeds 872101–872120. An overlap counts a forward, outside pass from the winger to the same-side fullback. Counts record releases, not completed passes.

| Wide release | Earlier | Current |
|---|---:|---:|
| Low cross | 336 | 628 |
| Lofted cross | 353 | 320 |
| Cutback | 1251 | 452 |
| Overlap | 0 | 186 |
| Other | 0 | 43 |

A teammate controlled 439 of 452 cutbacks. Check the high retention and volume of low crosses. Delegated fixtures averaged 25.65 tackles won, 32.25 shots and 2.30 goals. The manual attack stress test deliberately shoots from central positions and lofts every wide ball in its attacking zone. It produced 307 crosses, 216 shots by the winger and 5.35 goals per fixture across both sides. The separate pass-first script averaged 1.25 goals and 90.6 decisions. These scripts expose sensitivity to user choices. The team should review defensive coverage before treating the balance as final.

The first test expected the pre-planning velocity. The release occurs on tick 48, when the runner changes direction. The updated assertion checks the actual 12-tick lead on both axes and the mirrored absolute coordinates. All 197 EditMode tests and six regular PlayMode tests passed. Five explicit tests were excluded from the regular run. Headless and reference checks passed, including save and resume, the season, the shot baseline and the wide release checks.

```sh
set -e
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/WidePlayRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/WidePlay-$mode.log
tail -1 Logs/WidePlay-$mode.log
done

cmp Logs/SeasonSweep.log Logs/WidePlay-shot-sweep.log

dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack > Logs/WidePlay-attack.log
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Android
(
cd Builds/Android
apk=Touchline-Legacy-WidePlay-arm64.apk
cp -n Touchline.apk "$apk" && cmp Touchline.apk "$apk" && shasum -a 256 "$apk" > "$apk.sha256"
)
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-WidePlay-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
```

For the emulator use the Winger involvement procedure below with the WidePlay APK. After boot and airplane mode, the commands for this build were

```sh
device install Builds/Android/Touchline-Legacy-WidePlay-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# From the main menu at 1080 × 2400
device shell input swipe 525 1680 525 1680 180
# After Match Centre loads
device shell input swipe 792 871 792 871 180
device logcat -d -s AndroidRuntime:E Unity:E
device exec-out screencap -p > Logs/WideMatch.png
device emu kill
```

# Winger involvement · 27 December 2026

Local feature/winger-involvement carries forward the existing defensive-shape and earlier work. [Playtest](Playtest.md#read-a-winger-pass) · [Decision](Decisions.md#winger-receptions-and-pressure) · [Incoming pass](captures/IncomingPass.png). The capture is a staged seed 872101 delivery inside the Editor review harness. Its bottom review buttons are specific to that harness.

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Presentation/UI/MatchScreen.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, Assets/_Project/Tests/PlayMode/FixtureTests.cs, tests/Headless/Program.cs, docs/Decisions.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, docs/captures/{IncomingPass,WingerFull}.png and this file.

Twenty full manual matches from 872101 through 872120 alternate home and away. The script contains on defence, shoots penalties and passes every other time. These averages describe that script only. Choices change later possessions, so the two runs do not have identical reception counts.

| Per match | Earlier build | Winger runs |
|---|---:|---:|
| Winger possession gains | 103.20 | 89.35 |
| On-ball decisions | 103.20 | 49.45 |
| Defensive decisions including follow-ups | 70.15 | 31.75 |
| Open decisions with at least 6 m of space | 46.25 | 2.30 |
| Decisions beyond 35 m from halfway towards goal | 19.15 | 9.65 |
| Both teams' passes | 1182.45 | 1128.85 |

This script produced 1.30 goals per match. The separate attack script crosses from outside 14 m of the centre line and shoots from inside that width when beyond 33 m from halfway. With the new reading window alone it attempted 455 crosses and two shots in open play over 20 matches. Adding far-post runs and alternative high targets changed that to 426 crosses and 37 shots. The attacking script produced 4.10 total goals per match. This is a stress test, not a forecast of human scoring. Check the high crossing frequency and availability of cutbacks on a phone.

The fully delegated sweep now averages 18.85 tackle wins, 28.45 shots and 2.65 goals across both teams. The isolated shot sweep is unchanged. No physical Android or iOS playtest. The window follows targeted passes and does not predict every reachable deflection.

Unity compilation, validation and Android development packaging passed. The final WingerRuns ARM64 APK passed checksum and APK v2 verification. On a read-only API 35 emulator with airplane mode enabled and Wi-Fi disabled, launched Play 11 v 11 → Full Match and reached [live play](captures/WingerFull.png) with no Unity or AndroidRuntime errors observed. The scan interaction was tested in the Editor.

Passed 189 EditMode tests, six regular PlayMode tests (five explicit excluded), separate MatchCapture including 12× to 1× switching, shoulder press and receipt, the headless runs below, reference, specs and career data checks.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep winger-sweep; do
  dotnet run --no-build --project tests/Headless --configuration Release -- --$mode
done
dotnet run --no-build --project tests/Headless --configuration Release -- --winger-sweep --attack
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Android
(
cd Builds/Android
apk=Touchline-Legacy-WingerRuns-arm64.apk
cp -n Touchline.apk "$apk" && cmp Touchline.apk "$apk" && shasum -a 256 "$apk" > "$apk.sha256"
)
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-WingerRuns-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
```

Local emulator smoke commands, with the emulator running in a separate terminal and boot complete before installation.

```sh
~/Library/Android/sdk/emulator/emulator -avd Medium_Phone_API_35 -port 5580 -read-only -no-snapshot -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -camera-back none -camera-front none > Logs/WingerRuns-emulator.log 2>&1
device() { "$HOME/Library/Android/sdk/platform-tools/adb" -s emulator-5580 "$@"; }
device shell cmd connectivity airplane-mode enable
device shell svc wifi disable
device shell svc data disable
device shell cmd connectivity airplane-mode
device install Builds/Android/Touchline-Legacy-WingerRuns-arm64.apk && device shell monkey -p com.touchlinelegacy.game -c android.intent.category.LAUNCHER 1
# After opening Full Match in the app
device exec-out screencap -p > Logs/WingerFull.png
device logcat -d -s Unity:E AndroidRuntime:E
device emu kill
```

# League defensive shape · 27 December 2026

Local feature/defensive-shape carries forward the existing shoulder-scan work. [Playtest](Playtest.md#check-defensive-shape) · [Decision](Decisions.md#defensive-shape-in-league-play).

Changed Assets/_Project/Simulation/MatchEngine/FullMatch.cs, Assets/_Project/Tests/EditMode/FullMatchTests.cs, tests/Headless/Program.cs, this file, docs/Decisions.md, docs/Playtest.md and docs/Touchline-v1/Backlog.md.

Delegated league fixtures, seeds 872101–872120, alternating home and away. Values are per fixture. A repeat counts another direct tackle win within two seconds, regardless of team.

| Measure | Before | After |
|---|---:|---:|
| Direct tackle wins across both teams | 1436.05 | 21.80 |
| Winger tackles | 56.85 | 0.40 |
| Repeat tackles | 147.40 | 0.15 |
| Shots | 26.80 | 25.80 |
| Goals | 4.35 | 2.15 |

Seed 872101 went from 47 winger tackles to one. The maximum was two across the final sweep. Check whether the winger now sees too few challenges. The model still produces many passes and few bookings. Manual full-fixture prompt tests produced 220–226 decisions and key moments produced 16–18. These are scripted choices. Phone feel and iOS remain unverified.

Unity compilation and validation passed. Six regular PlayMode tests passed with five explicit tests excluded. MatchCapture passed separately (Logs/Eleven.png). The Android development build passed checksum and APK v2 verification, ARM64, minimum API 29. No device launch for this build.

The first mirrored tests exposed a stride read during planning. Both halves now pass using a snapshot. All 180 EditMode tests, reference, specs, data, headless checks and sweeps passed. Paired replay matched within this version and the isolated shot sweep matched the earlier baseline.

```sh
python tests/reference.py
python tests/verify_specs.py
python scripts/career_data.py
git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false
for mode in moments season-sweep paired-matches shot-sweep city-sweep defence-sweep; do
  dotnet run --no-build --project tests/Headless --configuration Release -- --$mode
done
scripts/unity.sh Compile
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture
scripts/unity.sh Validate
scripts/unity.sh Android
(
cd Builds/Android && export JAVA_HOME=/Applications/Unity/Hub/Editor/6000.7.1f1/PlaybackEngines/AndroidPlayer/OpenJDK
tools="$HOME/Library/Android/sdk/build-tools/36.0.0"
apk=Touchline-Legacy-DefensiveShape-arm64.apk
shasum -a 256 -c "$apk.sha256" && "$tools/apksigner" verify --verbose "$apk" && "$tools/aapt" dump badging "$apk" | grep -E 'package:|native-code:|sdkVersion:'
)
```

# Shared controls, outcomes and shoulder checks · 27 December 2026

Local feature/shoulder-scan carries forward feature/shared-winger-controls and the earlier uncommitted career work. [Screenshots](GameExperience.md#looking-acting-and-reading-the-outcome) · [Playtest](Playtest.md#scan-before-you-receive).

- Under Assets/_Project/Presentation/UI, WingerGestures.cs and ShoulderScan.cs with metadata, MatchPad.cs, ReceiveControls.cs, Foundation.uss, EyeView.cs, MatchMotion.cs, OverheadPitch.cs and MatchScreen.cs implement shared gesture interpretation, shoulder observations, visible consequences and recovery poses. FoundationScreen.cs adds editor-only test access.
- Simulation/MatchEngine/{FirstContact,FullMatch,MatchControl,ScanMemory}.cs handle contact, transient outcome snapshots and passes from observations. Tests/EditMode/{FullMatchTests,ScanTests}.cs and Tests/PlayMode/{EyeTests,FixtureTests}.cs cover saved results, hidden movement, occlusion, charges, passes, shield, cushion, the 18-scenario route and five controlled setbacks.
- Updated Playtest, GameExperience, Decisions, DevelopmentStatus and the active backlog. Replay seed 872101. ShoulderRead places a visible runner and a closing defender in the left channel of Beat the press. The fixture moves the runner after release and verifies that the pass stays on the observed line. The five outcome checks compare states with and without the observer and verify that the match tick holds during the reaction.

The first contact regression caught a full dribble interpreted as a knock-on. Only an explicit long drag now requests a push. The pointer test also needed to wait for the rebuilt pad to finish layout. All 177 EditMode and six regular PlayMode tests passed. Five explicit tests were excluded from the regular run. EyeCapture and MatchCapture passed separately. Unity compiled and validated. Reference fixtures, spec checks, career data, the headless run and all sweeps passed. Paired match and shot logs matched their baselines.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/ShoulderRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep; do
    dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Shoulder-$mode.log
done
cmp Logs/SeasonPairs.log Logs/Shoulder-paired-matches.log
cmp Logs/SeasonSweep.log Logs/Shoulder-shot-sweep.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh EyeCapture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android
```

The arm64 development APK Touchline-Legacy-ShoulderScan-arm64.apk passed its checksum check and launched offline on a disposable Android API 35 emulator. Match Review → 03 Finishing showed [a left scan](captures/Shared-AndroidScanLeft.png) and [the retained No. 8 selection](captures/Shared-AndroidScanRelease.png). A retry followed by a left scan and a single Pass tap [committed the pass](captures/Shared-AndroidScanPass.png). No Unity or AndroidRuntime errors were logged during the check. The other rendered scenarios were exercised in Unity.

Limits include simple torso occlusion and short procedural reactions. The nearest-runner fallback and explicit target picker still use squad positions. The drill retains guided presets and a single return option. Free grass targeting and mirrored input remain open. Test gesture comfort on physical phones next, especially when switching from holding a shoulder to passing.

# Career levels, running pace and turning points · 27 December 2026

Local work on feature/career-levels carries forward feature/match-running-pace and feature/career-turning-points, including the preceding unpushed work. [Playtest](Playtest.md) · [Tuning](Decisions.md) · [16 events](CareerEvents.md).

- Under Assets/_Project/Simulation/Career, CareerMoments.cs, CareerProgression.cs and their metadata, AcademySeason.cs, AcademyWeek.cs and CareerHonours.cs implement saved objectives, deal effects, XP and stat allocation. data/turningPoints.json and scripts/career_data.py feed Art/Resources/Glasswater/Career.json. No previous reference events were replaced.
- Simulation/MatchEngine/FullMatch.cs and MatchControl.cs use pace, acceleration, momentum and fatigue in live chases. Presentation/UI/AcademyHub.cs, MatchScreen.cs and Foundation.uss connect roster ratings and the new screens.
- Tests/EditMode/{AcademyTests,CareerHonoursTests,FullMatchTests}.cs, Tests/PlayMode/SceneFlowTests.cs and tests/Headless/{Program,MomentSweep}.cs cover career, migration, replay and chase behaviour. README, backlog, decisions and playtest notes describe the changes.

Replay seed 872101, Situation.Escape. At 40 ticks from a 1.70 m lead, sprint/acceleration pairs 85 against 55, 70 against 70 and 55 against 85 left 2.145, 1.700 and 1.255 m. With acceleration held at 70, a 4.5 m lead after two seconds became 4.885, 3.901 and 2.972 m respectively. These are controlled straight-line runs. A defender with a shorter route can still win.

The 64 event outcomes use controlled conditions, covering success and failure on each response. Ten three-season runs compare 14 to 54 game leagues, with 560 club XP per season for identical wins at 6.9, plus international and first-match XP. The 200 city runs use controlled choices. Paired-match and shot sweep outputs matched the pre-change baselines.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false > Logs/PaceRun.log
for mode in moments season-sweep paired-matches shot-sweep city-sweep; do
    dotnet run --no-build --project tests/Headless --configuration Release -- --$mode > Logs/Pace-$mode.log
done
cmp Logs/SeasonPairs.log Logs/Pace-paired-matches.log
cmp Logs/SeasonSweep.log Logs/Pace-shot-sweep.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh Validate && scripts/unity.sh Android
```

Unity 6000.7.1f1 compiled and validated. 170 EditMode and six regular PlayMode tests passed. Five explicit captures excluded from regular PlayMode, with Capture run separately. Earlier runs caught a misplaced Today prompt and incomplete editor text rendering. The latest [offer](captures/TurningPoint.png), [tracker](captures/Commitment.png) and [stats](captures/Growth.png) were inspected.

Android arm64 APK Touchline-Legacy-CareerXP-arm64.apk verified with SHA-256 and installed offline on a disposable API 35 emulator. Malaysia, first offer, Feed the forwards, advance and simulate. A 1–1 draw awarded 119 XP, level two and one point, plus the kept commitment. [Result](captures/XPLevel.png) · [Confirm](captures/XPConfirm.png) · [Reopened career](captures/XPReload.png). Acceleration remained 76 after leaving and re-entering. The emulator reported 47 tackles for the winger in one match. Audit possession and tackle frequency next. Physical phone feel, iOS, full mastery and narrative replay clips remain unverified or unfinished.

# After Hours · event-led relationships · 27 December 2026

Local feature/after-hours-events builds on the unpushed match presentation and balance updates. [Glasswater](Glasswater.md) documents triggers and pacing. The preview and Academy Career now present situations. A player cannot browse unintroduced characters. Use **Story** for known contacts. Evening invitations are optional. The standalone preview is a separate adult profile.

- Under Assets/_Project, Core/Models/CityStories.cs preserves legacy decisions and stores additional personal chapters and calendar history. Simulation/Career/CityEncounters.cs and its meta implement seeded selection and validation. AcademyWeek.cs and AcademySeason.cs record football context and protect career actions. Art/Resources/Glasswater/AfterHours.json adds triggers, free weekdays, invitations, dilemmas and reunion scenes. Presentation/UI/{CityScreen,AcademyHub}.cs replace the directory and show history.
- Tests/EditMode/CityTests.cs and Tests/PlayMode/{CityViewTests,SceneFlowTests}.cs check time, decline, save boundaries, all residents, previews and career navigation. tests/Headless/{Headless.csproj,Program.cs} adds the full-calendar sweep. Updated README, docs/{GameExperience,Glasswater,Playtest,Decisions,DevelopmentStatus}.md and Touchline-v1/Backlog.md.
- A first run caught a test naming collision and a deterministic tie that crowded out a Sunday scene. Replaced comparisons of raw name hashes with seeded reservoir draws. Accepting all opportunities initially produced 609–611 scenes per six seasons. A longer global gap made a Friday story unreachable. The final spacing uses longer individual cooldowns and a shorter shared quiet period.
- 200 controlled six-season Malaysia careers covered seeds 872101–872120 and ten possible relationship paths. Each run exercised all 18 residents and a single marriage. Runs accepted available scenes, deliberately chose friendship on other routes, varied match results and used a seeded shirt story. They produced 199–223 scenes over 924 evenings each. These are reachability tests, not estimates of typical player behaviour.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --city-sweep
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --season-sweep
dotnet run --no-build --project tests/Headless --configuration Release -- --paired-matches > Logs/CityNightsPairs.log
cmp Logs/SeasonPairs.log Logs/CityNightsPairs.log
dotnet run --no-build --project tests/Headless --configuration Release -- --shot-sweep > Logs/CityNightsShots.log
cmp Logs/SeasonSweep.log Logs/CityNightsShots.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate && scripts/unity.sh Android
```

Unity compiled and validated. 154 EditMode tests and 6 regular PlayMode tests passed. Five explicit captures were excluded from the regular run. Capture and CityCapture passed separately. The season sweep, paired matches, shot comparisons, Python checks and Git whitespace checks passed. Verify the Android development build with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-CityNights-arm64.apk.sha256)`. On the offline Android API 35 emulator, opened [Owen’s first evening](captures/NightsPreview.png), answered, exited and reopened [Rina’s second evening](captures/NightsReturn.png) with Owen’s earlier encounter recorded. No Unity or AndroidRuntime error entries during the smoke test.

Limits include a shared city across countries, authored scenes with finite repeat dialogue, no independent jobs or travel simulation, and no physical phone or iOS run. Existing courtships keep their previous decisions. Next expand contextual friendship and rivalry follow-ups after a transfer or a missed promise.

# Match experience and calendar balance · 27 December 2026

GitHub checkpoint b2b9453 on feature/full-league-seasons. New local work on feature/match-experience includes the season-balance working tree. [Rendered screen tour and navigation](GameExperience.md) and [playtest routes](Playtest.md). Replay 872101. Captures use generated offer seeds. Academy fixtures are independent of review.

- Under Assets/_Project, Presentation/UI/{AcademyHub.cs,MatchScreen.cs,MatchPad.cs,Foundation.uss} implement the five-tab career dock, club badges, region cards, readiness meters, challenge grid, scoreboard, pressure bar, thumb controls and compact drill results. The home poster remains unchanged.
- Simulation/Career/{AcademyWeek,AcademySeason,CareerHonours}.cs and Simulation/MatchEngine/FullMatch.cs implement version 2 load handling, scripted recovery, managed substitutions, fatigue, youth focus, scaled league practice and 5–11 second decisions. Changed Tests/EditMode/{AcademyTests,WorldFootballTests,FullMatchTests}.cs, Tests/PlayMode/{FixtureTests,SceneFlowTests}.cs and tests/Headless/Program.cs. Updated README, Decisions, Playtest, WorldFootball, Touchline-v1/Backlog and this report.
- Unity 6000.7.1f1 compiled. 150 EditMode and 6 regular PlayMode passed with 5 explicit captures excluded from the regular run. Capture and MatchCapture passed separately. The first MatchCapture caught a missing flagged class. Restored the class and scoped the old Finish overlay to the winger screen. Inspected the resulting captures, including all drill slots in Match Centre, a flagged scenario and the one-on-one result.
- Headless control group and intensive training each ran for three seasons in Singapore, Malaysia, France, England and the US. Controlled goals each match yielded 42 finishing practice points in every career across 42–162 league games. The recovery group had one managed return each. Intensive schedules produced 19–27 limited appearances each. These are controlled career inputs. Separate Unity tests played the return matches through full time for club and country. Twenty paired replays and the shot sweep matched the prior local baselines byte for byte.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --season-sweep > Logs/ExperienceSeasons.log
dotnet run --no-build --project tests/Headless --configuration Release -- --paired-matches > Logs/ExperiencePairs.log
cmp Logs/SeasonPairs.log Logs/ExperiencePairs.log
dotnet run --no-build --project tests/Headless --configuration Release -- --shot-sweep > Logs/ExperienceShots.log
cmp Logs/SeasonSweep.log Logs/ExperienceShots.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android
```

Unity validation and the Android ARM64 development build passed. Verify locally with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-MatchdayUX-arm64.apk.sha256)`. On a read-only API 35 emulator offline, installed the APK, opened [drills](captures/UXCards.png), chose Shoot and reached [aim](captures/UXAim.png), retried and paused. Returned via All scenarios → Main menu, signed for Seraya Cove City in Malaysia, opened [Player](captures/UXPlayer.png) and [League](captures/UXTable.png), then exited and reopened [Today](captures/UXToday.png) with the signing intact. No Unity or AndroidRuntime error entries during the check. Emulator shut down.

Limits include one scripted setback, coaching limits enforced on live ticks, provisional sprint tuning and no mastery progression past 80. Booked weekly training still gives more opportunities over longer seasons. Full TL007-A, city and editor redesign, physical phone ergonomics and iOS remain outstanding. Next measure missed decisions on physical phones and review the transition from full time into an evening story.

# Full league seasons · 27 December 2026

Local branch `feature/full-league-seasons` carries the existing career and match changes. [Malaysia table](captures/Season-Malaysia.png) shows 12 clubs and 22 fixtures. [Directory and fact checks](WorldFootball.md#full-league-seasons) distinguish verified references from fictional settings. Replay seed 872101. The previous report below describes the earlier 14-match build.

- Changed data/nations.json, scripts/career_data.py and Assets/_Project/Art/Resources/Glasswater/Career.json. The 64 nations have 102 divisions, 1,630 clubs and 26,286 league fixtures. Counts represent a fictional setting based on selected 2026/27 league sources. Each opponent visits once and hosts once. International duty is extra.
- Under Assets/_Project, Simulation/Career/{AcademySeason,AcademyWeek,WorldFootball,CareerHonours}.cs, Simulation/MatchEngine/FullMatch.cs and Presentation/UI/{AcademyHub,MatchScreen}.cs handle the schedule, venue, table, season rollover, loans and ballot. The 966 top-flight candidates use club wins and goals scaled by games played. Match Review remains independent.
- Tests/EditMode/{CareerHonoursTests,WorldFootballTests}.cs and tests/Headless/Program.cs verify results. Documentation in README, WorldFootball, Decisions, Playtest, Touchline-v1/Backlog and this report.
- Unity 6000.7.1f1 compiled and validated. EditMode passed 140. PlayMode passed 6 with 5 explicit tests excluded. Capture and MatchCapture passed separately. The initial run exposed invalid loan tiers and ambiguous club codes. Both were corrected before this run. Checked each directed pairing across all 102 divisions plus odd test sizes. Malaysia played a complete season with reloads, international selection and a transfer. Controlled England results covered promotion, relegation and a world call-up after the schedule changed.
- Reference, catalogue and spec checks passed. All 20 paired match replays passed. The shot sweep matched the prior local baseline. On 24 seeded seasons per standardised profile, world wins were 0 third-tier champion, 1 developing champion, 0 elite starter, 18 elite champion and 22 exceptional elite champion. Simulated profiles are balance probes.

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py && git diff --check
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/SeasonPairs.log
dotnet run --no-build --project tests/Headless --configuration Release -- --shot-sweep > Logs/SeasonSweep.log
cmp Logs/AcademySweep.log Logs/SeasonSweep.log
dotnet run --no-build --project tests/Headless --configuration Release -- --award-sweep
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android
```

Android development APK `Builds/Android/Touchline-Legacy-Season-arm64.apk` installed offline on the isolated API 35 emulator. Verified [Match Review](captures/SeasonReview.png), [Start all 18](captures/Season01.png) and [Retry](captures/SeasonRetry.png) on the first scenario. No Unity or AndroidRuntime error entries at shutdown. Verify with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Season-arm64.apk.sha256)`.

Existing eight-club saves keep their calendar. Start a new player for the new sizes. No per-country playoffs, international transfers, real calendar breaks or physical device and iOS verification. Next check multi-season growth and fatigue across different calendar lengths.

# Academy signings, honours and Match Review · 27 December 2026

Local `feature/career-honours` includes the earlier `feature/academy-offers` working tree. [Main menu](captures/Meridian-MainMenu.png), [Malaysia offers](captures/Meridian-StartMAS.png), [signed career](captures/Meridian-SignClub.png). Match review seed 872101. The offer tests use 872101 and 7239. The UI chooses a new seed per career and stores the offers when a country is selected.

- Under Assets/_Project, Simulation/Career/{AcademyWeek,AcademySeason,WorldFootball,CareerHonours}.cs now handle three distinct offers from the lowest division, tier movement, actual club results in the local pyramid, match practice, coach reviews, domestic agreements, a world ballot and inherited honours. Simulation/MatchEngine/FullMatch.cs identifies clubs on the scoreboard. CareerHonours.cs includes Unity metadata.
- Presentation/UI/{AcademyHub,MatchdayMenu,MatchScreen}.cs expose country selection, signing, club tables, story callbacks, season records and agreements in the career. Use [Match Review](Playtest.md#review-the-match) directly from home for mechanics only. The original Glasswater profile remains under its previous key. [World football](WorldFootball.md) and [honours](Playtest.md#season-and-individual-honours) describe the assumptions.
- Tests/EditMode/{WorldFootballTests,CareerHonoursTests}.cs and Tests/PlayMode/SceneFlowTests.cs include new checks. Updated README, Decisions, Playtest, WorldFootball, Touchline-v1/Backlog and this report.

Verification from Game

```sh
python tests/reference.py && python scripts/career_data.py && python tests/verify_specs.py
dotnet build tests/Domain -c Release -p:UseSharedCompilation=false
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches > Logs/MeridianPairs.log
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep > Logs/MeridianSweep.log
cmp Logs/AcademySweep.log Logs/MeridianSweep.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android
git diff --check
```

Unity compiled and validated. 135 EditMode and 6 regular PlayMode passed. Five explicit tests skipped in the regular suite. Menu and MatchCapture passed separately, including all 18 scenarios. Passed 20 paired matches, unchanged local shot sweep and all reference checks. A simulated season ran from a Malaysia offer through 14 full club fixtures, international duty, the 512-player comparison and next-season transfer. Separate controlled fixtures checked wins, losses, repeat submissions, promotion and relegation, loan return and the lower-division exclusion.

Limits include seeded rival performance estimates, generic opponent models, simplified minutes and contract terms, no cross-border or midyear moves, shared Glasswater locations, no live world electorate, and no migration to SQLite. Entry as a winger and the 14-game season are prototype assumptions. Physical devices and iOS remain unverified for this revision. Next step is a multi-season balance audit of finalist rates across division strengths.

# National teams and league pyramids · 27 December 2026

Local branch `feature/international-football`, including earlier uncommitted academy work. [Competition directory and selection rules](WorldFootball.md). Start seed 872101, choose Malaysia in week 1 and advance through six club fixtures. The 2026 Eastern Lantern Cup pairs Australia and Malaysia in week 7. International fixture seed −872107. The roster decision depends on overall and reputation. [Android home](captures/WorldAndroid.png), [Malaysia](captures/MalaysiaAndroid.png), [selection](captures/CallupAndroid.png), [draw](captures/DrawAndroid.png).

- New data/nations.json, scripts/career_data.py and Assets/_Project/Art/Resources/Glasswater/Career.json cover 64 countries and 102 fictional divisions. Thirty-three countries have a single tier including Malaysia, 24 have two and seven have three.
- Under Assets/_Project, Simulation/Career/{AcademyWeek,AcademySeason,WorldFootball}.cs, Simulation/MatchEngine/FullMatch.cs and Presentation/UI/{AcademyHub,MatchScreen}.cs implement the optional international career, scheduled midweek tournaments, shootouts and browsable domestic tables. Tests/EditMode/WorldFootballTests.cs and Tests/PlayMode/SceneFlowTests.cs cover promotion, registration, ability and reputation, bracket progression, save restore, the debut and return to club play. Added Unity metadata. Updated README, Playtest, Decisions, WorldFootball and Touchline-v1/Backlog.
- Strength bands and cutoffs are prototype tuning. The national sides reuse existing footballer models, attributes and kits. The draw simulates other knockout ties as seeded picks and resolves the remaining tournament immediately on elimination. There are no qualifying campaigns, national roster selection for teammates, foreign transfers or playable foreign domestic clubs yet. The 14-match Glasswater season remains intact. Country choice is permanent per player. Competitions are optional per GDD §21.

Verification from Game

```sh
python tests/reference.py && python scripts/career_data.py && python tests/verify_specs.py
dotnet build tests/Domain -c Release -p:UseSharedCompilation=false
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh Capture && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android
(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-World-arm64.apk.sha256)
git diff --check
```

Passed 125 EditMode and 5 regular PlayMode tests, 5 explicit skipped in the regular run. Menu and match capture ran separately. Passed 20 paired fixtures, reference, data, specifications, compilation and validation. Corrected a missing second tier for Iran after the first catalogue test. The first menu capture showed distorted text despite passing, and a repeat lacked labels. Added real-time settling, render target restoration and title pixel checks. Recompiled, reran Capture and PlayMode, and visually verified readable Editor output. Only the test changed after the APK build. The offline API 35 emulator showed readable text. Installed with `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-World-arm64.apk` and launched with `adb -s emulator-5580 shell am start -W -n com.touchlinelegacy.game/com.unity3d.player.UnityPlayerActivity`. Browsed Asia, confirmed Malaysia, checked the one-tier table and draw. No Unity or AndroidRuntime errors in filtered logcat. Physical devices and iOS not verified for this update. Next check is selection balance over several seasons.

# Academy career preview and match deadlines · 26 December 2026

Local `feature/academy-week` includes `feature/match-countdown` and prior uncommitted work. Replay from week 1 with seed 872101. [Menu](captures/Academy-MainMenu.png), [dashboard](captures/Academy-Academy.png), [last second](captures/Academy-Countdown.png), [automatic miss](captures/Academy-OverhitResult.png). [Playtest walkthrough](Playtest.md#academy-career).

- Under Assets/_Project, Simulation/Career/{AcademyWeek,AcademySeason}.cs and Presentation/UI/{AcademyHub,MatchdayMenu,CityScreen,MatchScreen}.cs connect three daily slots, training, invitations, evening relationships, family planning, Saturday key moments or simulation, league standings and an independent successor. Art/Resources/Glasswater/Career.json packages all 48 prototype entries and eight clubs. Keep the originals authoritative. Rebuild with `python scripts/career_data.py --write`.
- Simulation/MatchEngine/FullMatch.cs and Presentation/UI/{MatchScreen,MatchPad}.cs and Foundation.uss add a nearest-opponent deadline, charge warning and a committed wide attempt past full power. Selecting Shoot locks the route. Cancelling a pointer releases the existing charge. Regular power through 100% preserves the previous results. The standalone guided drill is separate.
- Tests/EditMode/{AcademyTests,FullMatchTests}.cs and Tests/PlayMode/{SceneFlowTests,FixtureTests}.cs cover story branches, handovers, training, resume, timed shooting, automatic misses and capture. Updated README, Decisions, Playtest and Touchline-v1/Backlog. New Unity files include metadata.

Verification from Game

```sh
python tests/reference.py && python tests/verify_specs.py && python scripts/career_data.py
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep > Logs/AcademySweep.log
cmp Logs/RunUpSweep.log Logs/AcademySweep.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
scripts/unity.sh MatchCapture && scripts/unity.sh CityCapture && scripts/unity.sh Capture
scripts/unity.sh Validate && scripts/unity.sh Android
(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Academy-r2-arm64.apk.sha256)
scripts/unity.sh iOS
xcodebuild -list -project Builds/iOS/Unity-iPhone.xcodeproj
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -destination 'generic/platform=iOS' -derivedDataPath "$PWD/Builds/AcademyDerivedData" CODE_SIGNING_ALLOWED=NO build > Logs/AcademyXcode.log 2>&1
git diff --check
```

Unity compiled and validated. 120 EditMode and 5 regular PlayMode passed. Five explicit tests skipped in the regular run. Match, City and Menu capture passed separately. 20 paired matches passed. The 2,400-shot sweep matched the earlier local baseline. Two calendar routes covered 40 stories each and 48 combined using simulated completion markers. Separate tests ran two full fixtures and 100 synthetic handovers. The Android build is a development APK.

### Android and iOS

Built the corrected 84 MiB Android development APK locally. SHA-256 `0b38b129ef6f04a5def6ea290ae9c046ec0e3c5f50bcb22d66ea0b31ef58e318`. Unity logged a TLS certificate warning during SDK detection and a WingerSmoke preprocessor deprecation. The build finished with the installed tools. No TLS settings were changed.

On a disposable API 35 emulator, disabled connectivity, verified no default network, then ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Academy-r2-arm64.apk` and `adb -s emulator-5580 shell am start -W -n com.touchlinelegacy.game/com.unity3d.player.UnityPlayerActivity`. Advanced to [Saturday](captures/Academy-AndroidSaturday.png), simulated a [1–1 draw](captures/Academy-AndroidResult.png), returned to the week, ran `adb -s emulator-5580 shell am force-stop com.touchlinelegacy.game`, relaunched and opened the career. [Saturday evening](captures/Academy-AndroidReload.png) retained 55 energy, 30 fatigue, 88 sharpness and the same score. No Unity or AndroidRuntime errors appeared in the filtered log. The emulator logged a graphics buffer warning. The first build exposed an extra resume button at full time. Revision 2 removes it and verifies that a completed career game offers neither resume nor replay.

Unity generated the iOS project and Xcode 26.5 listed the schemes and built an unsigned Debug app for generic iOS. Signing, installation and iPhone testing remain open. The previous export is retained in Builds/iOS-before-Academy.

## Open v1.0 scope

- The current match freezes on decisions. Pressure is measured at the window, with no live 15% approach during the decision. Readiness minutes are recommendations. Sprint modifiers, full training trials, mastery, injuries and managed returns remain open.
- This preview uses local JSON in PlayerPrefs. SQLite, save migration, recovery UI and crash tests remain open. The independent route archives summaries and skips intervening years. Siblings, multiple succession routes, a persistent evolving world and ageing art are unfinished. The same winger visuals and generic opponent squad are reused.
- Home and away determine schedule labels. Remote scores are provisional seeded draws. A tied title is flagged. Playoffs, cup, contracts, transfers, club-specific AI, recurring expenses, purchases and travel still need work. Visits use prototype text and fixed slot gates. Consequence writing and location handling are partial. The After Hours preview remains independent.
- Physical Android and iOS, balance, full campaign endurance and release acceptance remain unverified. Next priority is durable career saves and recovery before further progression.

# Shot run-ups · 26 December 2026

Branch `feature/shot-run-up` includes previous uncommitted match work. Match Centre seed 872101. [Open play](captures/RunUp-000.png), [penalty stance](captures/RunUp-042.png), [stride](captures/RunUp-063.png), [contact](captures/RunUp-084.png), [free kick](captures/RunUp-114.png), [approach](captures/RunUp-134.png), [shootout](captures/RunUp-183.png).

- Extended `scripts/bake_kicks.py` and rebaked `Assets/_Project/Art/Resources/Match/KickMotion.json` from the supplied soccer pack. The rig uses captured hip travel and leg directions with constrained feet. The final plant blends into the existing strike.
- Under `Assets/_Project`, changed `Presentation/UI/{EyeView,MatchMotion,MatchPad,MatchScreen}.cs`, `Simulation/MatchEngine/FullMatch.cs` and `Tests/PlayMode/FixtureTests.cs`. Release locks the shot. Open play uses a 24-tick stride, free kicks use 78 ticks and penalties including shootouts use 84. The saved restart type lets the presentation replay the approach on a load at contact time zero. Normal and power penalties share the approach. The guided Wide Winger drill is unchanged.
- Updated `scripts/review_kicks.sh`, README, Playtest, Decisions and Touchline-v1/Backlog. [Review instructions and movie export](Playtest.md#run-ups). Check foot sliding and responsiveness on a physical phone. The recorded camera and ball checks do not measure perceived responsiveness.

Verification from the Game root

```sh
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --disable-autoexec --python-exit-code 1 -P scripts/bake_kicks.py -- ../Mocap_Pack_05_Soccer.zip
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep > Logs/RunUpSweep.log
cmp Logs/FinalSweep.log Logs/RunUpSweep.log
scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode
TOUCHLINE_RUNUP_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture
scripts/unity.sh Validate && scripts/unity.sh Android
python tests/reference.py && python tests/verify_specs.py && git diff --check
```

Passed 20 paired matches and matched the previous local 2,400-shot sweep byte for byte. Unity compiled and validated. 110 EditMode and 4 regular PlayMode tests passed, 5 explicit tests skipped in the regular run. MatchCapture passed separately across 18 scenarios, including checks for early movement and launch after contact. Captured 255 run-up and 204 motion frames. Built and checksum-verified the local Android arm64 APK. Installed with `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-RunUp-arm64.apk` on the offline API 35 emulator. [Power penalty aimed high left](captures/RunUpAim.png) reached a [1–0 result](captures/RunUpResult.png). No Unity or AndroidRuntime errors in logcat.

# Motion capture for kicks · 26 December 2026

Local feature/mocap-kicks includes the existing uncommitted dual-thumb and strike work. Seed 872101. [Pass](captures/Mocap-014.png), [backswing](captures/Mocap-086.png), [contact](captures/Mocap-092.png), [follow-through](captures/Mocap-100.png), [placed penalty](captures/Mocap-215.png), [power penalty](captures/Mocap-298.png).

- Imported four takes from Anderson Rohr's Soccer pack supplied locally. [Source, terms and bake command](Playtest.md#kick-motion). The archive contained 63 FBX files across three skeleton formats. Used only the Rokoko Default set. The 60 Hz contact frames are 84, 156, 394 and 294, estimated from toe travel relative to the planted foot. No source models were replaced. No new marketplace purchases or downloads.
- scripts/bake_kicks.py writes Assets/_Project/Art/Resources/Match/KickMotion.json with Unity metadata. Two independent Blender 5.3.1 runs produced identical SHA-256 hashes. Assets/_Project/Presentation/UI/{MatchMotion,EyeView}.cs apply captured spine, shoulder, arm and kicking leg directions around a constrained ball contact. The plant leg, wrist shape, head direction and boot details still use the game rig. Open-play finishes share a drive take. Passes and crosses share the side-foot take. Penalties have two variants. No change to the shot solver, control phases or saved games for this task.
- Assets/_Project/Presentation/UI/{FoundationScreen,MatchScreen}.cs and Assets/_Project/Tests/PlayMode/FixtureTests.cs add editor review and wrist checks on both sides. The first side camera clipped the boot. Reframed the camera, then ran `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && TOUCHLINE_KICK_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed 110 EditMode, four regular PlayMode and the 18-situation capture. Five explicit captures skipped by the ordinary PlayMode run. Verified support-side wrist motion and the existing plant-foot and sample-rate tests.
- Ran `bash scripts/review_kicks.sh` to export Builds/Review/Touchline-Kicks-Slow.mp4 (synchronised cameras, 156 frames, 10.4 seconds at quarter speed) and Touchline-Kicks-Match.mp4 (164 frames at 30 fps). Checked selected frames and ffprobe. Updated README.md, docs/{Playtest,DevelopmentStatus,Decisions,Touchline-v1/Backlog}.md and docs/captures/Mocap-*.png.
- Next check the movement on a physical phone before adapting dribbling, defensive actions or keeper saves. The other 17 takes are unused. No iOS test in this pass.
- Verified checksum and ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Mocap-arm64.apk` on a read-only Android API 35 emulator without an active network. Opened Penalty, selected Power, aimed high left and charged. Result was 1–0 with no Unity or AndroidRuntime errors in filtered logcat. Closed the emulator. Android checks covered the gameplay flow. Detailed arm and leg checks were in Unity. Also passed `python tests/reference.py && python tests/verify_specs.py && git diff --check`.

# Shot execution and match animation · 26 December 2026

Local branch feature/shot-realism carries the previous dual-thumb worktree. See [wind-up](captures/Strike-LoadShot.png), [contact](captures/Strike-BallStrike.png) and [follow-through](captures/Strike-FollowShot.png). Review seed 872101. The phases are unchanged. The aim axes now move independently and warn in red outside the frame. Play again advances the practice seed within one Match Centre session. Review retries stay reproducible. Completed fixtures advance the next league seed.

- Assets/_Project/Simulation/MatchEngine/{ShotContact,FullMatch}.cs and the new Unity metadata separate the target from the actual strike. Seeded contact dispersion accounts for distance, lateral position, overcharge, pressure, movement and No. 7's finishing, composure and balance. A delivery can run out of range. The keeper has variable lateral movement and reduced reach on high shots. After shooting the winger follows play until manual steering overrides. Existing flight saves without these new fields have no extra drag.
- Assets/_Project/Presentation/UI/{MatchMotion,EyeView,MatchScreen,MatchPad}.cs add a speed-based running gait, fixed plant ankle during the strike, a brief backswing after commitment, keeper reach, a more stable shooting camera and high-power warning. Presentation holds the committed pose sequence for 14 simulation-frame equivalents on shots or 10 on passes. Saved matches already have the command committed.
- Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs and tests/Headless/Program.cs exercise dispersion, underhit shots, restart and replay behaviour, support-foot drift at 30 and 60 fps and follow-through. Initial tuning failed the low-drive, advantage or close rebound tests. Adjusted the low-drive launch limit, mirrored lateral error by striking foot and scaled movement and pressure error with distance. Preserved test expectations.
- Ran `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --shot-sweep` against one keeper without outfield defenders. 200 seeds from 872101 per distance and method. Full-power upper-right Power goals at 12, 18, 25, 32, 40 and 55 metres were 92, 54, 20, 4, 2 and 0. The pre-change probe returned 200, 200, 200, 0, 0 and 0. This is a repeatable balance diagnostic. It does not measure real match conversion.
- Passed `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, the same headless command with `--paired-matches` (20 pairs), `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture && scripts/unity.sh Validate`. 110 EditMode, four regular PlayMode, five explicit tests skipped in the ordinary suite, separate MatchCapture covered 18 situations.
- README.md, docs/{Playtest,Decisions,DevelopmentStatus,Touchline-v1/Backlog}.md and scripts/review.py updated. `python scripts/review.py` produced Builds/Review/Touchline-Shot-Review.html. Checked 96 frames and JavaScript syntax. Created a 164-frame silent Unity review with `ffmpeg -loglevel error -framerate 30 -i Logs/Motion/%03d.png -frames:v 164 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart Builds/Review/Touchline-StrikeControl.mp4`.
- Limitations include approximate drag and ground contact, no new post collision or bounce solver, no motion-captured clips, and procedural transitions that can still look stiff. This pass focuses on controlled foot shots. Headers and the separate tutorial retain their existing shot resolution. Next review on physical hardware, then tune running turns and dedicated recovery animations.
- Ran `scripts/unity.sh Android`, verified the APK checksum and ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-StrikeControl-arm64.apk` on an offline read-only API 35 emulator. In Free kick, selected Power, dragged [outside](captures/Strike-AndroidOutside.png), returned [inside](captures/Strike-AndroidInside.png) the top-right corner, then held for 1.3 seconds. [Shot wide](captures/Strike-AndroidOutcome.png). The same input after Play again also missed. The counter increment was verified in source. Different seeds can give the same outcome. Filtered Unity and AndroidRuntime error log was empty. Closed the test emulator. Physical multi-touch and iOS remain unverified.

# Dual-thumb match controls · 26 December 2026

Local branch feature/dual-thumb-match. Seed 872101. [Choose](captures/Thumb-Review01.png), [aim](captures/Thumb-Aimed01.png), [penalty](captures/Thumb-PlaceKick.png), [free kick](captures/Thumb-Aimed08.png), [shootout](captures/Thumb-Aimed12.png), [target selection](captures/Thumb-Targets.png), [exit direction](captures/Thumb-Lanes.png), [full match](captures/Thumb-Eleven.png). [Control guide](Playtest.md#dual-thumb-controls).

- Assets/_Project/Presentation/UI/{MatchScreen,MatchPad,EyeView}.cs, MatchPad.cs.meta and Foundation.uss replace Match Centre's shot grid, power increments and touch lane menu with a floating pad. All 18 situations and both live fixture modes share the same pending-decision and charge code. The clock waits during decisions. The original Wide Winger tutorial is unchanged.
- Assets/_Project/Simulation/MatchEngine/{FirstContact,FullMatch,MatchControl}.cs add Chip and LowDriven IDs, shot height mapping, weighted deliveries, directed pushes and sprint. Charge time, gesture thresholds, launch tuning and the six available techniques are playtest defaults. Analogue passes select a teammate. Shot power sets ball speed. Career attributes, technique unlocks and additional accuracy penalties for maximum power are not simulated here.
- Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs cover flight, save restoration, delivery, staged release, cancellation, a dragged touch, selected runner, visibility and high-right reticle movement on shooting scenarios. The existing 18-situation route samples one primary decision per case, not every possible combination. Initial captures showed lower buttons covering the ball. Moved secondary actions above play and adjusted camera distance.
- Verification used `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` (20 pairs), `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. 107 EditMode, four regular PlayMode and the explicit MatchCapture passed. Five graphics tests are skipped in the regular PlayMode run. Other dedicated capture suites were not rerun.
- Updated README.md, docs/{Playtest,DevelopmentStatus,Decisions,Touchline-v1/Backlog}.md and scripts/review.py. `python scripts/review.py` produced Builds/Review/Touchline-DualThumb-Review.html with 93 embedded frames. Checked image count and JavaScript syntax. Historical celebration frames are retained.
- Built and checked Builds/Android/Touchline-Legacy-DualThumb-arm64.apk. In a read-only API 35 emulator with no default network, ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-DualThumb-arm64.apk`. From Penalty, tapped Shoot, used `adb -s emulator-5580 shell input swipe 187 2110 92 2015 420`, selected Power and checked [locked aim](captures/Thumb-AndroidAim.png). Ran `adb -s emulator-5580 shell input swipe 900 2130 900 2130 780`. [Result](captures/Thumb-AndroidGoal.png) showed one goal and the celebration. No Unity or AndroidRuntime errors in filtered logcat. Closed the temporary emulator.
- Next check simultaneous thumbs, reach, charging speed and camera readability on physical phones. Android emulator input was sequential. iOS, simultaneous device input and an entire manually played 90-minute match were not verified.

# Exhibition records and in-match animation · 26 December 2026

Work started on feature/player-records and continued with the same local worktree on feature/match-contact-animation. Fixture seed 872101. See [Ezra Cole](captures/Motion-Player09.png), [forward card](captures/Motion-Record09.png), [Adi Lim](captures/Motion-Record08.png), [wind-up](captures/Motion-PlaceKick.png), [pass](captures/Motion-Contact02.png), [finish](captures/Motion-Contact03.png), [header](captures/Motion-Contact05.png) and [challenge](captures/Motion-Contact06.png).

- Assets/_Project/Art/Resources/Glasswater/SquadRecords.json contains 32 fictional exhibition profiles with 24 prototype ratings. Matched Adi to No. 8, assigned Malik to No. 11 and Theo to the opposing striker. Kai Tan is the provisional user name. Their relationship data comes from the existing After Hours session. Only linked contacts have dynamic relationships. Other players display their club connection. Signed replacements without authored names have provisional identity labels.
- Assets/_Project/Simulation/Players/SquadLedger.cs and Presentation/UI/{SquadRecords,CityScreen,FootballerLook,MatchScreen}.cs add player cards, full fixture history, reserve participation, saved age and appearance snapshots and 14-fixture season progression. The isolated exhibition ledger uses versioned local JSON. The only current league opponent is Kilnbridge. No new career SQLite database, visual ageing, training effects, retirement or live transfer simulation. Display ratings do not yet tune match behaviour. After Hours remains an independent adult preview.
- Presentation/UI/{MatchMotion,EyeView,FoundationScreen}.cs add procedural shot preparation, foot-specific passing and striking, header, tackle recovery and goal reactions. Tests/EditMode/SquadLedgerTests.cs and Tests/PlayMode/FixtureTests.cs cover identity, ageing, duplicates, substitutions, player cards and rendering at 30 and 60 samples per second. New Unity files have metadata. Updated scripts/review.py, README.md, docs/{Playtest,Decisions,DevelopmentStatus}.md, docs/Touchline-v1/Backlog.md and docs/captures/Motion-*.png.
- Passed `python tests/reference.py && python tests/verify_specs.py && git diff --check` and `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` (20 pairs). Ran `scripts/unity.sh Compile`, `TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture`, `scripts/unity.sh EditMode` (105), `scripts/unity.sh PlayMode` (four regular), `scripts/unity.sh EyeCapture`, `scripts/unity.sh CityCapture`, `scripts/unity.sh Validate` and `scripts/unity.sh Android`. All passed. The first recording had intermittent Editor text corruption. Reran MatchCapture and visually inspected the replacement frames. Menu and pitch explicit captures were not rerun.
- `python scripts/review.py` generated Builds/Review/Touchline-Records-Review.html with 87 embedded images. Checked count and JavaScript syntax. The motion preview contains 164 frames from Unity, including passes, shots, a header, a tackle and a penalty. Create a fresh output via `ffmpeg -loglevel error -framerate 30 -i Logs/Motion/%03d.png -frames:v 164 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart Builds/Review/Touchline-Contacts.mp4`.
- Added eight provisional solo celebrations to the same presentation rig. See [double pump](captures/Celebration-0.png), [wings](captures/Celebration-1.png), [knee slide](captures/Celebration-2.png), [skyward](captures/Celebration-3.png), [jump punch](captures/Celebration-4.png), [salute](captures/Celebration-5.png), [side shuffle](captures/Celebration-6.png), [bow](captures/Celebration-7.png) and [penalty result](captures/Celebration-Goal.png). The offline review uses these saved frames. MatchCapture samples eight distinct spine poses and checks favourite selection, rotation, skip on a scored penalty and skip on a resumed live goal hold. The latter checks kickoff, score and both clocks. The ordinary PlayMode run skips five explicit capture tests.
- First recording had blank text. Switched the Editor to StandaloneOSX, adjusted the salute, reran `TOUCHLINE_GOAL_MOVIE=1 scripts/unity.sh MatchCapture` and inspected the new recording. Exported 480 frames with `ffmpeg -loglevel error -framerate 30 -i Logs/Goals/%03d.png -frames:v 480 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart Builds/Review/Touchline-Celebrations.mp4`. The video is silent, 16 seconds at 30 fps. Ran `scripts/unity.sh Compile && scripts/unity.sh MatchCapture && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh Validate && scripts/unity.sh Android` after adding the live skip test.
- The moves are procedural. No group choreography, finger animation or shootout sequences yet. Reduced motion uses a held pose, pending a separate accessibility playtest. Next work is foot planting, contact transitions and group reactions. Physical phone performance and iOS remain unverified for this change.
- Android development build passed. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Celebrations-arm64.apk and checked with cmp and shasum. On a read-only Medium_Phone_API_35 AVD with no active network, ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Celebrations-arm64.apk` and `adb -s emulator-5580 shell am start -W -n com.touchlinelegacy.game/com.unity3d.player.UnityPlayerActivity`. [Selected knee slide for No. 7](captures/Celebration-Selected.png) in Player Studio, then shot high left in Penalty practice. [Result 1–0](captures/Celebration-Android.png) showed the selected routine. No Unity or AndroidRuntime errors in filtered logcat. Shut down the test emulator. Cold restart persistence of the celebration preference has not been checked.

# Player looks and squad continuity · 26 December 2026

Local branch feature/blender-winger. Reviewed seed 872101 in Player Studio, exhibition and scene reload. Compare [No. 9](captures/Squad-Player09.png) with [No. 9 after reload](captures/Squad-Player09Reload.png). Also see the [editor](captures/Squad-LookPreview.png), [No. 7](captures/Squad-Player07.png), [No. 8](captures/Squad-Player08.png), [defender](captures/Squad-Player04.png) and [keeper](captures/Squad-Player01.png).

- scripts/blender_winger.py, ArtSource/{Glasswater07-Modular,SquadHead}.blend and Assets/_Project/Art/Resources/Match/{Glasswater07,SquadHead}.fbx with Unity metadata. The original neutral configuration remains available. The squad head has 6,343 vertices and 10,944 triangles before import. Use the two Blender commands in README.md. Both exported models matched the staged files via cmp.
- Assets/_Project/Presentation/UI/{FootballerLook,MatchPlayer,EyeView,MatchScreen}.cs, Foundation.uss and Presentation/Resources/Stadium.shader. Added preview, undo, reset, cancel, offline saving and fixed NPC identities with independent expressions. No match logic or fixture schema changes. The roster registration API is available for future transfers. No live signing or departure simulation was introduced.
- Assets/_Project/Tests/EditMode/FootballerLookTests.cs and Tests/PlayMode/FixtureTests.cs with metadata, README.md, docs/{Playtest,Decisions,DevelopmentStatus}.md, docs/Touchline-v1/Backlog.md, docs/captures/Squad-*.png and scripts/review.py.
- The first render showed reversed squad heads and an overflowing save button. Fixed both and inspected the result. A scene reload caught invalid camera dimensions before layout. Fixed the initial frame guard and verified the same seven identity weights and three palette vectors across studio, match and a full scene reload. Tests cover feature cycles, substitutes, saved registrations and players returning to another registration.
- Passed `python tests/reference.py && python tests/verify_specs.py && git diff --check`, `scripts/unity.sh Compile`, `scripts/unity.sh MatchCapture`, `scripts/unity.sh EditMode` (102), `scripts/unity.sh PlayMode` (four regular tests), `scripts/unity.sh Validate` and `scripts/unity.sh Android`. Only MatchCapture among the explicit graphics suites was run. `python scripts/review.py` built Builds/Review/Touchline-Squad-Review.html. Checked 72 embedded images and JavaScript syntax.
- Verified `cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Squad-arm64.apk.sha256`. Installed via `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Squad-arm64.apk` in the repository root.

Offline Android API 35 test after force-stopping and relaunching the app. Compare No. 7 [saved](captures/Squad-AndroidSaved.png) and [restored](captures/Squad-AndroidRestored.png) and No. 9 [before](captures/Squad-AndroidNine.png) and [after](captures/Squad-AndroidNineAgain.png). The emulator logged a ColorBuffer lookup error at startup. No Unity or AndroidRuntime errors appeared in the filtered log. Physical devices and iOS remain unverified. Next profile the full squad on mobile and connect permanent registrations to the career roster when the transfer workflow exists.

# Glasswater No. 7 expressions · 26 December 2026

ART007, feature/blender-winger, fixture seed 872101. [Neutral](captures/Expressions-Player07.png), [focus](captures/Expressions-FaceFocus.png), [smile](captures/Expressions-FaceSmile.png), [surprise](captures/Expressions-FaceSurprise.png), [frustration](captures/Expressions-FaceFrustration.png), [wink](captures/Expressions-FaceWink.png) and [blink](captures/Expressions-FaceBlink.png). The third face is archived. Blender comparison confirmed all 21,588 neutral vertex positions, polygon indices and colours match Glasswater07-Refined.blend. The taller studio footer slightly changes framing.

- scripts/blender_winger.py, ArtSource/Glasswater07-Expressions.blend and Assets/_Project/Art/Resources/Match/Glasswater07.fbx add seven shape keys to the previous neutral face. Assets/_Project/Presentation/Resources/Stadium.shader restores the earlier lighting. The FBX GUID and skeleton are unchanged.
- Assets/_Project/Presentation/UI/{EyeView,MatchScreen}.cs animate the face and add the Face control for No. 7. Timed blinks and studio transitions use presentation time. Possession, decisions and goal reactions use match state. No other squad models, rules or saves changed.
- Assets/_Project/Tests/PlayMode/FixtureTests.cs checks channel import, intermediate weights, expressions, independent eyelids, automatic blinking and neutral reset. Updated README.md, docs/{Playtest,DevelopmentStatus,Decisions}.md, docs/Touchline-v1/Backlog.md and docs/captures/Expressions-*.png.
- Ran the Blender command in README.md, `python tests/reference.py && python tests/verify_specs.py && git diff --check`, `scripts/unity.sh Compile`, `TOUCHLINE_FACE_MOVIE=1 scripts/unity.sh MatchCapture`, `scripts/unity.sh EditMode`, `scripts/unity.sh PlayMode` and `scripts/unity.sh Validate`. Passed the fixture, 99 EditMode and four regular PlayMode tests. Earlier Editor text corruption occurred on the first run. Inspected readable captures from the final run. Recreate the silent 252-frame preview in a fresh output path using `ffmpeg -loglevel error -framerate 30 -i Logs/Expressions/%03d.png -frames:v 252 -vf crop=680:832:50:134 -c:v libx264 -pix_fmt yuv420p -crf 16 -movflags +faststart Builds/Review/Glasswater07-Expressions.mp4`.

- `scripts/unity.sh Android` passed. Verified `cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Expressions-arm64.apk.sha256` and installed from root using `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Expressions-arm64.apk`. Confirmed [neutral](captures/Expressions-AndroidFront.png) and [smile](captures/Expressions-AndroidSmile.png) offline on API 35. Physical devices, iOS and close-up match goal reactions remain unverified. Review motion before extending to the squad.

# Glasswater No. 7 face study · 26 December 2026

ART007 continues on feature/blender-winger. Compare [previous](captures/Refined-Player07.png), [new](captures/Face-Player07.png), [profile](captures/Face-Profile07.png) and [match](captures/Face-Action03.png) at fixture seed 872101. The expression is fixed. Hair, kit, contact anchors and simulation are unchanged. Next evaluate the portrait in motion before authoring expressions.

- scripts/blender_winger.py reshapes the jaw, cheek, nose and ears and clips iris layers to the eyelids. Vertical subdivisions keep the highlights visible across the curved eye socket. ArtSource/Glasswater07-Face.blend retains the new source alongside both previous versions. Assets/_Project/Art/Resources/Match/Glasswater07.fbx uses the same GUID and skeleton. Assets/_Project/Presentation/Resources/Stadium.shader uses vertex alpha 0.2 for the new facial surface only. Blender reports 37,716 triangles.
- Updated README.md, docs/Playtest.md, docs/DevelopmentStatus.md, docs/Touchline-v1/Backlog.md and docs/captures/Face-*.png. Run `python scripts/face_review.py` to build Builds/Review/Touchline-Face.html. Checked its profile and slider logic in Node with a simulated DOM.
- Ran the Blender command in README.md and `python tests/reference.py && python tests/verify_specs.py && git diff --check`. Passed `scripts/unity.sh Compile`, `scripts/unity.sh MatchCapture`, `scripts/unity.sh EditMode` (99), `scripts/unity.sh PlayMode` (4 regular), `scripts/unity.sh Validate` and `scripts/unity.sh Android`. Only MatchCapture among the five explicit graphics tests was run. The Editor text corruption recurred intermittently even with the Mac target and reduced graphics concurrency. Passing fixture assertions do not check label pixels. The face comparison uses manually inspected frames from the clean run. The previous 69-frame gallery is historical.
- Verified `cd Builds/Android && shasum -a 256 -c Touchline-Legacy-WingerFace-arm64.apk.sha256`. Installed via `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-WingerFace-arm64.apk`. Offline API 35 screenshots show readable [portrait](captures/Face-AndroidFront.png) and [profile](captures/Face-AndroidSide.png) labels. Physical devices and iOS remain unverified.

# No. 7 art refinement · 26 December 2026

Continuing ART007 on feature/blender-winger. Compare [first portrait](captures/Blender-Player07.png) with [new portrait](captures/Refined-Player07.png), [profile](captures/Refined-Profile07.png), [run](captures/Refined-Run07.png), [kit](captures/Refined-Kit07.png), [back](captures/Refined-Back07.png) and [finish](captures/Refined-Action03.png). Replay seed 872101.

- scripts/blender_winger.py now sweeps the hair along curves and reshapes the jaw, eyes, ears, hands, kit and boot laces. Reduced tessellation on shirt graphics and the face. Blender reported 21,588 vertices and 38,232 triangles before Unity import, down from 38,268 triangles. This is a geometry count only. No performance claim.
- Added ArtSource/Glasswater07-Refined.blend alongside the first source. Reimported Assets/_Project/Art/Resources/Match/Glasswater07.fbx using the same GUID and 12 joints. No simulation, animator, shader or other player changes.
- Updated scripts/review.py, README.md, docs/Playtest.md, docs/Touchline-v1/Backlog.md, docs/DevelopmentStatus.md and docs/captures/Refined-*.png.
- Ran the Blender command in README.md, `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check` and `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` (20 pairs). Unity checks passed with `scripts/unity.sh Compile`, `scripts/unity.sh MatchCapture`, `scripts/unity.sh Validate` and `scripts/unity.sh Android`. The broader suites below belong to the previous version.
- Two Editor captures had scrambled UI text despite passing the fixture assertions. Clean captures followed `/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity -batchmode -buildTarget StandaloneOSX -projectPath "$PWD" -quit -logFile "$PWD/Logs/StudioTarget.log"` then `scripts/unity.sh MatchCapture`. Run that sequence before `python scripts/review.py` when switching back from Android. Verified 69 embedded frames and JavaScript syntax in Builds/Review/Touchline-Winger-Review.html.
- Built Builds/Android/Touchline-Legacy-WingerV2-arm64.apk. Verified with `cd Builds/Android && shasum -a 256 -c Touchline-Legacy-WingerV2-arm64.apk.sha256`. Installed via `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-WingerV2-arm64.apk`. Offline API 35 captures confirmed readable labels in [portrait](captures/Refined-AndroidFront.png), [profile](captures/Refined-AndroidSide.png) and [Beat the press](captures/Refined-AndroidMatch.png). Physical Android and iOS profiling and other player variants remain open.

# Blender winger preview · 26 December 2026

Local branch feature/blender-winger retains earlier uncommitted work. In **Play 11 v 11 → Player Studio**, compare [previous No. 7](captures/Sculpt-Player07.png) with [front](captures/Blender-Player07.png), [profile](captures/Blender-Profile07.png), [kit](captures/Blender-Kit07.png), [back](captures/Blender-Back07.png), [run](captures/Blender-Run07.png) and [shot](captures/Blender-Action03.png). Fixture seed 872101. Only Glasswater No. 7 uses the Blender skin. Match rules, saves and the GDD are unchanged.

- Added scripts/blender_winger.py, ArtSource/Glasswater07.blend and Assets/_Project/Art/Resources/Match/Glasswater07.fbx with its Unity metadata. Blender 5.3.1 generated 21,288 vertices and 38,268 triangles before Unity import. Blender uses studio lighting. Judge cel shading in Unity.
- Updated Assets/_Project/Presentation/UI/EyeView.cs and Assets/_Project/Tests/PlayMode/FixtureTests.cs. The graphics regression checks the imported skin, 12 bones, hip binding and size. The initial new height assertion measured FBX depth. It now measures along the actor's up axis. Profile and run captures exposed a hair gap, a shorts seam and a reversed 7. Reviewed revised views after correction.
- Updated scripts/review.py, README.md, docs/{Decisions,DevelopmentStatus,Playtest}.md, docs/Touchline-v1/Backlog.md and docs/captures/Blender-*.png.

Verification from the repository root

- `/Applications/Blender.app/Contents/MacOS/Blender --background --factory-startup --python-exit-code 1 --python scripts/blender_winger.py` exported and rendered successfully. Blender warns that Material.use_nodes is deprecated for 6.0. Use Blender 5.3.1 for this generator.
- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed. `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` passed 20 pairs.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate` passed on Unity 6000.7.1f1. 99 EditMode, four regular PlayMode and five explicit graphics tests passed.
- `python scripts/review.py` created Builds/Review/Touchline-Blender-Review.html. Verified 69 embedded images and JavaScript syntax.
- `scripts/unity.sh Android` passed. Verified the ARM64 development build with `cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Blender-arm64.apk.sha256`. Installed with `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Blender-arm64.apk` from the root. Offline API 35 emulator captures show [front](captures/Blender-AndroidFront.png), [profile](captures/Blender-AndroidSide.png) and [Beat the press](captures/Blender-AndroidMatch.png). Emulator reported a ColorBuffer lookup error during startup. No Unity or AndroidRuntime errors appeared in the filtered log.

Physical Android and iOS performance, all animation extremes and squad variants remain unverified. Next review No. 7 in motion and profile real hardware before building lower-detail versions.

# Smoother player models · 26 December 2026

Local branch feature/character-sculpt preserves the previous uncommitted work. Compare No. 7 [before](captures/Studio-Player07.png), [after](captures/Sculpt-Player07.png) and [in profile](captures/Sculpt-Profile07.png). Check the [full kit](captures/Sculpt-Kit07.png), [stride](captures/Sculpt-Run07.png) and [match view](captures/Sculpt-Review16.png) at seed 872101.

The old face used a separate angular nose, straight hair sections and flat eye details. The revised face uses curved sections and integrated facial contours. The first attempt partially hid the irises under the whites. Adjusted the surface offsets and checked the updated portraits of [08](captures/Sculpt-Player08.png), [04](captures/Sculpt-Player04.png) and [01](captures/Sculpt-Player01.png). Rounded the shoulders, thighs and socks, split cap normals and wrapped the shirt graphics around the torso. Matching face presets share immutable mesh data. Animation transforms stay independent.

Changed since the previous studio

- Assets/_Project/Presentation/UI/{PlayerPortrait,MatchPlayer,EyeView}.cs and Assets/_Project/Presentation/Resources/Stadium.shader. No changes to simulation, contacts, saved state, GDD or original FBX files.
- Assets/_Project/Tests/PlayMode/FixtureTests.cs, scripts/review.py, README.md, docs/{Decisions,DevelopmentStatus,Playtest}.md, docs/Touchline-v1/Backlog.md and docs/captures/Sculpt-*.png.

Verification

- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed. 192 story paths and 94 specification records checked.
- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` passed all 20 paired simulations.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate` on Unity 6000.7.1f1. 99 EditMode tests, four regular PlayMode tests and all five selected graphics checks passed. The match capture checks shared geometry and independent transforms and renders all 18 scenarios.
- `python scripts/review.py` generated Builds/Review/Touchline-Player-Refinement.html. Ran `node --check Logs/SculptReview.js` on the extracted script. Counted 69 embedded images. A temporary headless Chrome copy verified the comparison landing view, 23 entries, notes and flags.
- `scripts/unity.sh Android` succeeded. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Refined-arm64.apk. Verified with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Refined-arm64.apk.sha256)`.
- `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Refined-arm64.apk` installed offline on a read-only API 35 emulator. Tested [portrait](captures/Sculpt-AndroidFront.png), [Turn 90°](captures/Sculpt-AndroidProfile.png) and [Beat the press → Carry → Push left](captures/Sculpt-AndroidMatch.png). No errors appeared in `adb -s emulator-5580 logcat -d -s Unity:E AndroidRuntime:E`.

Limitations

These are stylised procedural players. Hair tips, some joint transitions and close-up clothing edges can still look angular. The higher mesh density requires profiling at full squad scale on a physical phone. iOS and sustained thermal behaviour are unverified. Next measure rendering cost on device and select lower-detail geometry for distant players if needed.

# Cel-shaded players and Player Studio · 26 December 2026

Branch feature/cel-player-art carries the existing uncommitted match work. Open **Play 11 v 11 → Player Studio** to [inspect No. 7](captures/Studio-Player07.png), [turn the kit](captures/Studio-Back07.png) and [watch the stride](captures/Studio-Run07.png). Other views include [08](captures/Studio-Player08.png), [04](captures/Studio-Player04.png) and [01](captures/Studio-Player01.png). Compare Beat the press, seed 872101, [before](captures/Studio-Previous16.png) and [after](captures/Studio-Review16.png).

Changed in Assets/_Project/Presentation

- UI/MatchPlayer.cs, UI/PlayerPortrait.cs and its metadata for the shared head and ankle rig, hair, eyes, facial geometry, kit panels, crests, hands, boots and armband.
- Resources/Stadium.shader for cel bands, face lighting, edge darkening, rim light and the studio backdrop.
- UI/EyeView.cs for the new poses, ball tracking, strike follow-through, studio and camera. UI/MatchScreen.cs and UI/Foundation.uss for player selection, drag, rotation, framing and run preview.

Also updated Assets/_Project/Tests/PlayMode/FixtureTests.cs, scripts/review.py, README.md, docs/{Architecture,Decisions,DevelopmentStatus,Playtest}.md, docs/Touchline-v1/Backlog.md and docs/captures/Studio-*.png. No design files, source FBX models or match rules changed during this pass.

Checks

- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed 192 story paths, 94 tickets and whitespace checks.
- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` passed, including 20 paired saves.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate` on Unity 6000.7.1f1. A missing boot array initially prevented compilation. Fixed and restarted the suite. 99 EditMode tests, four ordinary PlayMode tests and five explicit graphics tests passed. MatchCapture asserts movement at thigh and ankle and visits all 18 scenarios after leaving the studio.
- `python scripts/review.py` generated Builds/Review/Touchline-Player-Studio.html with 66 embedded frames. Ran `node --check Logs/StudioReview.js` on the extracted script. A temporary offline Chrome copy verified the initial view, all 22 entries, navigation and in-memory notes.
- `scripts/unity.sh Android` built the ARM64 player. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Player-Studio-arm64.apk. Verified with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Player-Studio-arm64.apk.sha256)`.
- `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Player-Studio-arm64.apk` installed offline on a read-only API 35 emulator. Verified [portrait](captures/Studio-AndroidPortrait.png), [drag rotation](captures/Studio-AndroidRotate.png), [stride A](captures/Studio-AndroidMoveA.png), [stride B](captures/Studio-AndroidMoveB.png), [switching players](captures/Studio-AndroidAway.png) and [return to the match](captures/Studio-AndroidMatch.png). No errors appeared in `adb -s emulator-5580 logcat -d -s Unity:E AndroidRuntime:E`.

Limits and follow-up

This is an original stylised rig with segmented joints and fixed appearance presets. There can be visible seams, hair intersections and foot sliding. The studio previews four players and does not save character edits. Ageing, expression animation, full skin deformation and separate life-scene wardrobes remain open. The current lighting is material based. Test sustained frame time, heat and memory on physical mobile hardware next. iOS remains unverified.

# Combined match and player review · 26 December 2026

Local branches feature/match-control and feature/match-player-remodel. The working files carry forward the preceding exhibition preview. Open [Review All](Playtest.md#review-the-match) for 18 situations. Seed 872101 starts [Beat the press](captures/Remodel-Touch.png) with a defender to the right. Pushing left recovers possession, pushing right loses the race. [Pick a runner](captures/Remodel-Targets.png) shows the pass weight, projected targets and a numbered list. Advantage starts with a deferred booking. The [new kit and silhouette](captures/Remodel-Finishing.png) render through the same camera as the rest of the match.

Changed since the standing challenge preview

- Assets/_Project/Simulation/MatchEngine/{FullMatch,MatchControl}.cs for ball control, passes, fouls, restarts, sanctions, player attribution and the half-time change.
- Assets/_Project/Presentation/UI/{EyeView,MatchPlayer,MatchScreen}.cs, Foundation.uss and Presentation/Resources/Stadium.shader for the new original meshes, poses, kit, camera and input. New scripts include metadata. Source art and GDD preserved.
- Assets/_Project/Tests/{EditMode/FullMatchTests,PlayMode/FixtureTests}.cs, tests/Headless/Program.cs and scripts/review.py for regression coverage and the offline review.
- README.md, docs/{Playtest,Architecture,Decisions,DevelopmentStatus}.md, docs/Touchline-v1/Backlog.md and docs/captures/Remodel-*.png.

Reproduction and evidence

- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed. 192 story paths and 94 specification records checked.
- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --paired-matches` passed all 18 starts, eight full fixtures and 20 pairs of delegated matches. In each pair the second run was serialized and restored twice. Every tick matched on ball coordinates, possession side, clock and goals. Final serialized states matched. Unattended 872101 ended 1–1 with 12 shots each. These are regression cases, not balance evidence.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate` passed with Unity 6000.7.1f1. 99 EditMode, four ordinary PlayMode and five separately invoked graphics tests passed. MatchCapture selects the projected No. 8 target and records the review sequence.
- `python scripts/review.py` built Builds/Review/Touchline-Match-Review.html with 57 embedded frames. Ran `node --check Logs/MatchReview.js` on the extracted script and verified navigation and flag and note retention in a temporary headless Chrome copy.
- `scripts/unity.sh Android` produced the ARM64 build. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Match-Review-arm64.apk and verified identical bytes. `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Match-Review-arm64.apk.sha256)` passed.
- `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Match-Review-arm64.apk` installed offline on the read-only API 35 emulator. Touch input verified [Carry](captures/Remodel-AndroidLanes.png) → [Push left and recover](captures/Remodel-AndroidExit.png), [Through](captures/Remodel-AndroidRunner.png) → Driven → [No. 8 and one pass recorded](captures/Remodel-AndroidPass.png), and [a goal with one deferred booking](captures/Remodel-AndroidAdvantage.png) in Advantage. `adb -s emulator-5580 logcat -d -s Unity:E AndroidRuntime:E` returned no error lines.

Remaining scope

The exhibition controls are guided presets. Free aiming at grass, full pre-contact queuing, referee edge cases including interference and simultaneous fouls, detailed AI roles, career result integration and final ratings balance remain incomplete. The models are original articulated meshes with a few fixed appearance variants. Full facial customization, ageing, continuous skin deformation, production contact clips and dive animations remain open. No physical-phone thermal, battery or iOS verification. Next exercise first-time reception and referee decisions against varied pressure and assess the new rigs on physical hardware.

# Standing challenges · 26 December 2026

Local branch feature/standing-challenges. The exhibition and [review guide](Playtest.md#review-the-match) now include 15 practice situations. Seed 872101 uses the same 2.4 m gap in 06 and 14. An immediate tackle misses. [Jockeying](captures/Defence-Contained.png) closes to 1.3 m on tick 30. A fresh tackle then [pokes the ball loose](captures/Defence-Poke.png) on tick 33. The next decision is a counterattack on tick 59. In 15, [screening](captures/Defence-Screen.png) intercepts a scripted pass to the keeper. Recover covers the goal instead.

Changed since the keeper preview under Assets/_Project

- Simulation/MatchEngine/FullMatch.cs for contact, recovery, cover, timing, turnover and serialized state.
- Presentation/UI/MatchScreen.cs and EyeView.cs for decision controls, gap feedback and a steady oblique view through recovery.
- Tests/EditMode/FullMatchTests.cs and Tests/PlayMode/FixtureTests.cs for the two flanks, recovery, shield, rear foul, reload, screening and the full review path.
- Also scripts/review.py, README.md, docs/{DevelopmentStatus,Decisions,Playtest}.md, docs/Touchline-v1/Backlog.md and docs/captures/Defence-*.png. No model or GDD changes.

Verification

- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false` completed all practice cases and eight 90-minute simulations. Seed 872101 ended 1–3. The initial recovery test found 312 mm of drift during a miss. Clearing residual velocity on recovery fixed it. An initial close camera obscured the ball, so the revised camera holds a higher angle across the regain.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture` passed 88 EditMode, four regular PlayMode tests and the 15-situation graphics pass.
- `python scripts/review.py` produced Builds/Review/Touchline-Defence-Review.html. Counted 48 embedded images, ran `node --check Logs/DefenceReview.js` on the inline script and used a headless Chrome test copy to confirm notes and flags survive navigation between 14 and 15. Export notes before closing.
- `scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate && scripts/unity.sh Android` passed the other four graphics checks, validation and ARM64 build. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Defence-arm64.apk. Verified with `(cd Builds/Android && shasum -a 256 -c Touchline-Legacy-Defence-arm64.apk.sha256)`.
- `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Defence-arm64.apk` on a read-only API 35 emulator with no active network. Touch input confirmed [Jockey → Tackle → counter](captures/Defence-AndroidCounter.png) and [Screen → interception](captures/Defence-AndroidScreen.png). The pause screen showed one delay and one tackle. No Unity or AndroidRuntime errors appeared in `adb -s emulator-5580 logcat -d -s Unity:E AndroidRuntime:E`.
- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed 192 story paths, 94 specification records and whitespace checks.

This is an exhibition preview of TL003-F5/F6. Jockey is a guided tap. Shielding and rear fouls use simplified contact rules. Full refereeing, continuous hold controls, guided-drill parity, production models, physical-device performance and iOS remain open. Next test first-touch weight and directed exits against active pressure.

# Keeper and second balls · 26 December 2026

On feature/keeper-rebounds, try **Play 11 v 11 → Rebound** or review item 13. Seed 872101 starts with No. 8 shooting. The [parry](captures/Keeper-Parry.png) is live until someone wins possession. No. 7 gets a [second decision](captures/Keeper-Decision.png) on tick 53 in this setup. Moving the defender closer and No. 7 further away gives the clearance to the defence. The original setup put a defender within blocking range of both corners, so the final drill gives the runner more space.

Changes since the 11v11 preview under Assets/_Project include Simulation/MatchEngine/FullMatch.cs, Presentation/UI/{EyeView,MatchScreen}.cs, Tests/EditMode/FullMatchTests.cs and Tests/PlayMode/FixtureTests.cs. Also updated tests/Headless/Program.cs, scripts/review.py, README.md, docs/{Playtest,DevelopmentStatus,Decisions}.md, docs/Touchline-v1/Backlog.md and docs/captures/Keeper-*.png. The GDD and source models are unchanged.

Checks for the exhibition preview

- `python tests/reference.py && python tests/verify_specs.py && git diff --check` passed. 192 paths and 94 ticket records checked.
- `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false` passed all 13 practice setups and eight full matches. Seed 872101 ended 1–3, shots 11–18, passes 553–555.
- `scripts/unity.sh EditMode && scripts/unity.sh Compile && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Validate` passed. 81 EditMode, four regular PlayMode and three separately selected graphics tests passed. The initial wide-shot test hit the manual aim clamp. The final test injects a wide flight directly, leaving player aim unchanged.
- `python scripts/review.py` generated Builds/Review/Touchline-Keeper-Review.html with 42 embedded frames. Ran `node --check Logs/KeeperReview.js` on the extracted script. A headless Chrome copy verified navigation, flag and note retention on item 13.
- `scripts/unity.sh Android` succeeded. Copied Builds/Android/Touchline.apk to Builds/Android/Touchline-Legacy-Keeper-arm64.apk and verified identical bytes. Ran `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Keeper-arm64.apk` after confirming no default network on an API 35 read-only emulator. Played Rebound twice at Normal 75% via touch. The [upper right scored](captures/Keeper-Right.png) and the [upper left was caught](captures/Keeper-Left.png). Both registered two shots and one parry. No errors appeared in `adb -s emulator-5580 logcat -d -s Unity:E AndroidRuntime:E`.

Scope remains limited to the exhibition and practice menu. The separate guided drill, production dive animations, final tuning, physical devices and iOS still need work or verification. Next compare keeper timing under different approaches and pressure in the guided drill once the shot dependency is ready.

# 11v11 and scenario review · 26 December 2026

[Guide](Playtest.md#review-the-match) · [Android centre](captures/FullMatch-CentreAndroid.png) · [One on one](captures/FullMatch-Match1.png) · [Tactical](captures/FullMatch-Eleven.png) · [Broadcast](captures/FullMatch-Broadcast.png) · [Penalty](captures/FullMatch-Review07.png) · [Corner](captures/FullMatch-Review09.png)

Local branch feature/full-match includes the preceding uncommitted precision changes. This is an integrated exhibition playtest. The Unity project now includes a 60 Hz, 22-player C# fixture with formation changes, ball flight, active possession, interceptions, restarts, substitution slots, end changes, added time, ratings and a resumable local match. Two control frequencies plus accelerated delegation are available. Review All provides an ordered 12-situation path with retry, device-local flags and a summary. The independent HTML contact sheet embeds 39 captures and provides a notes export.

Changed under Assets/_Project
- Simulation/MatchEngine/FullMatch.cs and Tests/EditMode/FullMatchTests.cs
- Presentation/UI/{FoundationScreen,MatchScreen,MatchdayMenu,OverheadPitch,EyeView}.cs, Foundation.uss and Presentation/Resources/Stadium.shader
- Art/Resources/Match copies of the eight supplied FBX files, alongside Unity metadata
- Tests/PlayMode/FixtureTests.cs

Also changed scripts/unity.sh, scripts/review.py, tests/Headless/Program.cs, README.md, docs/{Architecture,DevelopmentStatus,Decisions,Playtest,Touchline-v1/Backlog}.md and docs/captures/FullMatch-*.png.

## Verification

Ran `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh MatchCapture && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Capture && scripts/unity.sh CityCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed 75 EditMode tests, four regular PlayMode tests and all five separately invoked graphics tests. The initial Metal shader failed to compile with half precision. Fixed with float calculations. The initial capture depended on wall-clock frame rate. The graphics test now drives deterministic ticks. The original 192 story paths passed. Eight match seeds (872101–872108) reached full time. The unattended 872101 fixture finished 1–2 with 10 and 12 shots. The four Key Moments runs gave 11–15 prompts, and the other three manual runs gave 119–129. These are test inputs, not a claim of statistical balance. Earlier runs exposed repetitive turnover loops that were corrected before packaging.

Ran `python scripts/review.py` and `node --check Logs/review.js` on the extracted inline script. Verified all 39 images are embedded. A temporary headless Chrome page tested navigation, in-session comments and the export link. The downloaded file was not reopened. The HTML form keeps notes in the current page only. The Android checklist is independent.

Build `Builds/Android/Touchline-Legacy-Eleven-arm64.apk` · SHA-256 a0dcd60a3108dfdfbfc0f87cd33ace966ce301f853b45f4bd45ed74a48079ec3. Android 15 read-only emulator at 1080 × 2400, no default network. Installed via `adb -s emulator-5580 install Builds/Android/Touchline-Legacy-Eleven-arm64.apk`. Tested Review All, Flag, Retry, OK, [finishing](captures/FullMatch-Match3.png), [a save](captures/FullMatch-ElevenResult.png) and navigation through all 12 entries to [Review Notes](captures/FullMatch-Marks.png). The flags shown are test inputs. Unity exercised an action in every situation. The emulator did not manually play all twelve outcomes.

The Android 90-minute fixture reached [half-time](captures/FullMatch-Half.png) and [full-time](captures/FullMatch-Whistle.png) using Simulate to interval. It matched the unattended 872101 headless result of 1–2, shots 10–12 and passes 546–553. No Unity or AndroidRuntime errors were reported during the emulator checks.

## Outstanding work

This covers the 12 listed match practice situations. It does not complete every GDD scenario or career ticket. Production character likenesses, skinned rigs, full contact clips, keeper dives, referee advantage and disciplinary sequencing, interference on offside, set-piece marking, legal restart distances, input history replay, career calendar integration and final balance remain incomplete. The rendering uses supplied static models with animated joints and a custom URP shader. The eight FBX copies were compared with their source files and include metadata. Separate physics for the drill and exhibition remain. Physical phone performance, battery usage and iOS are unverified. Next use the flagged reviews to prioritise pressure, ball contact and pace tuning.

# Guided finishing · 26 December 2026

[Controls](Playtest.md#shooting) · [First-time Finesse](captures/FinishingFinesse.png) · [Trivela after Touch](captures/FinishingTrivela.png)

Local branch feature/precision-finishing. Added a two-dimensional shot target and independent 25–100% strength to both Guided choices. Normal and Power go straight. Finesse and Trivela bend in opposite directions according to contact foot. The ball has simulated height in play and replay. UI aim stops inside the posts. Keeper and defender reach use simplified height thresholds. This preview does not include frame rebounds, aerodynamic drag, keeper dives, chip shots, shot error from pressure, or career progression. Next test physical touch sensitivity and tune keeper reach against the same feed before expanding the duel.

Changed Assets/_Project/Simulation/MatchEngine/{FirstContact,GlasswaterBreak}.cs, Assets/_Project/Presentation/UI/{ReceiveControls,EyeView,OverheadPitch}.cs, Foundation.uss, Assets/_Project/Tests/{EditMode/FirstContactTests,PlayMode/EyeTests}.cs, data/steering.v1.json, README.md, docs/{Playtest,DevelopmentStatus,Decisions,Touchline-v1/Backlog}.md and captures.

Seed 872101, Close. EyeCapture tested a high right Finesse at 85% and a high left Trivela at 70% on the mirrored wing. EditMode covered four clear corners, shot speed, foot and curve direction. Ran `python tests/reference.py`, `python tests/verify_specs.py`, `git diff --check`, `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false`, `scripts/unity.sh Compile && scripts/unity.sh EditMode && scripts/unity.sh PlayMode && scripts/unity.sh EyeCapture && scripts/unity.sh PitchCapture && scripts/unity.sh Validate && scripts/unity.sh Android`. Passed 192 headless paths, 67 EditMode, four regular PlayMode and two explicit graphics checks. Two other explicit suites, physical phones and iOS unverified.

Build `Builds/Android/Touchline-Legacy-Finishing-arm64.apk`, SHA-256 ab7cfd44875c79d8a5de343dad3298998c7bf71db2ce0757dd369cc5331245f2. Offline Android 15 emulator at 1080 × 2400. Close right wing, Behind, Touch. Ran `adb -s emulator-5580 shell 'input tap 305 430; input tap 665 659; input tap 355 318; sleep 1; input tap 725 318; input tap 725 318; sleep 1; input tap 800 2030'` with screenshots between adjustments. Finesse retained the upper-left target at [70%](captures/Finishing70.png) and [80%](captures/Finishing80.png). [Result](captures/FinishingGoal.png) confirmed a left-footed 26.1 m high-left goal at 80%. No Unity or AndroidRuntime errors in logcat.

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
