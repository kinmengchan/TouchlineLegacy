# Unity foundation

GDD v0.3 defines the Android and iOS game. [Engineering](Engineering.md) describes the target architecture. This page describes the current project.

## Runtime boundaries

All product assets live in `Assets/_Project`. Editor automation lives in `Assets/Editor`. The assembly definitions supply these direct dependencies.

| Area | Assembly | May reference |
|---|---|---|
| Core | Touchline.Domain | .NET only |
| Simulation | Touchline.Simulation | Domain |
| Gameplay | Touchline.Gameplay | Domain, Simulation |
| Presentation | Touchline.Presentation | Domain, Gameplay, Unity |
| Infrastructure | Touchline.Infrastructure | Domain, Unity |
| Editor | Touchline.Editor | Presentation, UnityEditor |
| Tests | Touchline.EditMode, Touchline.PlayMode | Domain, Simulation, test framework and Presentation in PlayMode |

Core contains domain contracts, models, interfaces and utilities. Simulation holds the existing headless pass drill in MatchEngine. Players, World, Clubs and Career are reserved. Gameplay and Infrastructure have assembly boundaries only. Keep persistence, configuration and serialization adapters in Infrastructure. Define interfaces for them in Core when needed. Art, Prefabs and Settings contain Unity resources. Keep .meta files alongside every asset and folder. Hidden .gitkeep files preserve empty folders across clones.

Domain, Simulation and Gameplay disable engine references. The standalone .NET Standard project compiles Core and Simulation from the same files. Keep replay state in integer units with stable IDs and ordered inputs. Preserve the seed and each stream's state separately. ReplayRandom v1 uses xorshift32 with a fixed nonzero fallback for zero. The existing seed-71 pass regression requires no random draws. Presentation must never consume a simulation stream.

## Scene flow

Build Settings defines one ordered scene list for the Editor and both players. Open `Assets/_Project/Scenes/Bootstrap.unity` and press Play. Bootstrap loads MainMenu asynchronously. Each menu button opens its named scene. The two match previews link to each other. All three previews return to the menu. CharacterCreator displays a placeholder only.

The portrait UI uses one shared PanelSettings asset, the runtime theme, a USS stylesheet and a UIDocument per screen. The Input System handles UI events. The pitch is decorative vector artwork. Safe-area padding and scrolling allow the menu to fit short screens. No network, save, microphone or external asset service is required.

These scene changes demonstrate navigation only. The future playable must keep one continuous simulation when changing the 2D and 3D views. Never reconstruct possession or decision state from a placeholder scene. Follow GDD §§3 and 13 for the two-on-one before expanding the winger regression.

## Validation

Use [the command table](../README.md) with the interactive Editor closed. Compile verifies assembly loading and engine isolation. Validate checks the pinned Editor, required packages, Input System, portrait and the ordered scene assets. Both builds validate before invoking BuildPipeline. PlayMode exercises asynchronous scene transitions using UI Toolkit submit events. Test real touch input and mobile lifecycle separately on devices.
