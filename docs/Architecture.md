# Unity foundation

[GDD v1.0](Touchline-v1/Touchline_Legacy_GDD_v1.0.md) defines the Android and iOS game. [Engineering](Touchline-v1/Engineering.md) describes the target architecture. This page describes the current project.

## Runtime boundaries

All product assets live in `Assets/_Project`. Editor automation lives in `Assets/Editor`. The assembly definitions supply these direct dependencies.

| Area | Assembly | May reference |
|---|---|---|
| Core | Touchline.Domain | .NET only |
| Simulation | Touchline.Simulation | Domain |
| Gameplay | Touchline.Gameplay | Domain, Simulation |
| Presentation | Touchline.Presentation | Domain, Gameplay, Simulation (development diagnostics), Unity |
| Infrastructure | Touchline.Infrastructure | Domain, Unity |
| Editor | Touchline.Editor | Presentation, UnityEditor |
| Tests | Touchline.EditMode, Touchline.PlayMode | Domain, Simulation, Presentation and the test framework |

Core contains domain contracts, models, interfaces and utilities. Simulation holds the existing headless pass drill and the Glasswater break in MatchEngine. The headless runner and Unity EditMode tests deserialize data/glasswater.v1.json into GlasswaterFixture. Load selects a pressure variant and flank. GlasswaterBreak keeps an independent start snapshot for retries. Players, World, Clubs and Career are reserved. Gameplay and Infrastructure have assembly boundaries only. Keep persistence, configuration and serialization adapters in Infrastructure. Define interfaces for them in Core when needed. Art, Prefabs and Settings contain Unity resources. Keep .meta files alongside every asset and folder. Hidden .gitkeep files preserve empty folders across clones.

Domain, Simulation and Gameplay disable engine references. The standalone .NET Standard project compiles Core and Simulation from the same files. Keep replay state in integer units with stable IDs and ordered inputs. Preserve the seed and each stream's state separately. ReplayRandom v1 uses xorshift32 with a fixed nonzero fallback for zero. The existing seed-71 pass regression requires no random draws. Presentation must never consume a simulation stream.

## TL002-A mobile integration

The headless runner and Unity still compile the same PassDrill source. The development host calls the existing API directly. WingerSmokeBuild attaches WingerSmoke only to the development build copy of Bootstrap, embedding the live data/winger.json text. The adapter converts fixture metres to integer millimetres and keeps the runner’s ordinal defender IDs. No match code, authored scenes or fixtures are regenerated. No player-side file path, network or Python dependency is needed.

WingerSmoke checks the paired ticks on startup and logs the six final hashes. WingerHostTests pins those hashes to the pre-integration runner. Release builds omit the diagnostic. This does not implement the four-actor scenario.

## Scene flow

Build Settings defines one ordered scene list for the Editor and both players. Open `Assets/_Project/Scenes/Bootstrap.unity` and press Play. Bootstrap loads MainMenu asynchronously. Each menu button opens its named scene. The two match previews link to each other. All three previews return to the menu. CharacterCreator displays a placeholder only.

The portrait UI uses one shared PanelSettings asset, the runtime theme, a USS stylesheet and a UIDocument per screen. The Input System handles UI events. The pitch is decorative vector artwork. Safe-area padding and scrolling allow the menu to fit short screens. No network, save, microphone or external asset service is required.

These scene changes demonstrate navigation only. The future playable must keep one continuous simulation when changing the 2D and 3D views. Never reconstruct possession or decision state from a placeholder scene. Follow GDD §§3, 13 and 22 for the two-on-one before expanding the winger regression.

## Validation

Use [the command table](../README.md) with the interactive Editor closed. Compile verifies assembly loading and engine isolation. Validate checks the pinned Editor, required packages, Input System, portrait and the ordered scene assets. Both builds validate before invoking BuildPipeline. PlayMode exercises asynchronous scene transitions using UI Toolkit submit events. Test real touch input and mobile lifecycle separately on devices.

## Overhead break preview

GlasswaterBuild embeds data/glasswater.v1.json in the temporary Match2D build scene. The Editor reads the same source directly. FoundationScreen delegates Match2D to OverheadPitch, which selects an immutable starting picture by variant and flank, configures the orthographic camera and projects coordinates into the safe-area pitch. UI controls change the displayed start or navigate to the existing scenes. The scoreboard shows fixture time and score. See README for the PitchCapture regression.

## TL002-D
RunControls maps panel pointer events to quantised input. Gameplay/Movement/WingerRun owns the attempt and history in pure C#. GlasswaterBuild embeds the steering profile alongside the match data. The standalone runner compiles the same movement sources. Presentation projects only the resulting snapshot.

## Live break and receiving view

WingerRun consumes fixed-tick controls. BreakPlay uses observed sightings to score the passer's next contact. The post-hoc OfferLog and RoleReview consume snapshots independently. ContactWindow predicts a reachable touch over the next 72 ticks. EyeView renders a perspective camera into the existing HUD using the same BreakState in metres. Switching views does not load InteractiveMoment3D, move actors or run a second clock. The first-person stadium uses disposable original geometry. Keep the scene preview separate until its regression route is retired.

## Exhibition and scenario review

FullMatch is a separate pure C# match state under Simulation/MatchEngine. It owns 22 duty slots, identity changes at substitution, an integer clock, the seeded stream, possession and flight, offside candidates and the pending decision. No Unity collider decides possession. MatchScreen owns time scaling, a local fixture snapshot and the independent review checklist. EyeView projects both the original BreakState and the full squad. The new match flight and the earlier precision drill currently use separate tuning and collision implementations. Consolidation is pending.

FixtureTests drives the presentation with fixed steps for deterministic captures. FullMatchTests checks simulation and serialization. The console runner checks practice reachability and eight exhibition seeds. The offline review generator packages the recorded images with an in-memory form.

MatchControl extends FullMatch with directed deliveries, contested heavy touches and the referee state. Uncommitted selections stay in MatchScreen. Accepted actions, recovery timers and pending sanctions are stored in the fixture. The optional headless `--paired-matches` check compares 20 uninterrupted runs against twice-restored saves, including ball positions on every tick.

MatchPlayer builds original joint-local meshes once per player. The Stadium shader reads vertex colours for the kit. EyeView owns the shared material, camera, pose and mesh lifetime. Actor order maps back to formation slots. The older player FBX files remain available, while the ball, goals and terraces still use the source models.

PlayerPortrait.cs builds the facial features and layered hair as part of MatchPlayer. EyeView binds the head and ankle joints and samples the locomotion cycle. Player Studio reuses four of the match actors above the pitch behind a dedicated backdrop. MatchScreen runs the studio without starting a FullMatch or writing a fixture save. This viewer supplies no persistent character edits.
