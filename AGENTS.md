# Touchline Legacy • agent entry point

## Project identity

Touchline Legacy is a mobile-first, single-player, multigenerational football career RPG for Android and iOS. The game combines:

- Player-controlled 2D football positioning.
- Event-triggered 3D decision-making.
- Character customisation and ageing.
- Football training and development.
- Personal relationships and life events.
- Football career simulation.
- Family succession across generations.

## Permanent engineering and development rules

1. Read the current [GDD v1.0](docs/Touchline-v1/Touchline_Legacy_GDD_v1.0.md) before implementing features. It is authoritative for design. Read the sections referenced by the ticket. §22 governs build scope.
2. Start each session with [DevelopmentStatus](docs/DevelopmentStatus.md) and [START_HERE](docs/Touchline-v1/START_HERE.md). Follow [Engineering](docs/Touchline-v1/Engineering.md) for implementation and evidence and [Backlog](docs/Touchline-v1/Backlog.md) for dependencies, order and live status. Read [Architecture](docs/Architecture.md), the selected ticket and [Verification](docs/Touchline-v1/Verification.md) before work.
3. Preserve established game design decisions. Treat fixture data as prototype tuning and record discrepancies with the GDD in the delivery note.
4. Record significant technical decisions and their rationale in `docs/Decisions.md`.
5. Implement features incrementally. Stay within the requested ticket.
6. Separate simulation from rendering. Preserve assembly boundaries and keep seeded replay state independent of presentation.
7. Keep game logic independently testable in pure C#. Port reference rules to C# tests. Python is a reference only and must never become a game runtime dependency.
8. Run relevant automated tests after every change. Follow the verification workflow below.
9. Verify Unity compilation after every Unity code change with `scripts/unity.sh Compile`.
10. Never weaken tests or change expectations to hide failures.
11. Avoid hardcoded gameplay balancing values.
12. Prefer configurable, data-driven game systems. Keep tuning separate from the rules that consume it.
13. Design for mobile performance and touch input. Check both Android and iOS and document gaps in device coverage.
14. Use only original or properly licensed assets. Use original fictional brands and abstract placeholder geometry. Do not download external assets or run paid generation by default. Never overwrite source art.
15. Keep the game playable offline.
16. Preserve save-game compatibility when schemas evolve. Version schemas and test migrations against existing saves.
17. Keep source control clean. Use a separate branch for each ticket. Commit Unity `.meta` files with assets and preserve existing GUIDs. Keep generated build folders, caches, credentials and paid services out of source control.
18. Update documentation after meaningful changes, including `docs/DevelopmentStatus.md` when implementation status changes.
19. Never claim completion without verification. Clearly distinguish source inspection from executed checks and identify any unverified steps.
20. Commit locally when requested. Do not push, publish or purchase without explicit approval.

## Specification precedence and ticket boundaries

The three v1.0 specifications above supersede the root v0.3 GDD and legacy engineering and backlog instructions. Keep historical files for context. TL001 is the completed headless drill. TL-001 is the existing Unity foundation. Preserve both, including tests, APIs and the seed-71 regression. Never regenerate the project.

Use the first open ticket whose dependencies have passed unless the owner specifies a narrower scope. Stop at the ticket boundary. Record evidence and status in `docs/Touchline-v1/Backlog.md`. Use VERIFY for outstanding required checks. Leave the bundled GDD, ticket cards, tickets.json, reference fixtures and source art intact. Work in the live project and use its fixtures. Compare them with the bundled reference and report differences. Do not import the planning directory into Unity.

## Unity project and verification workflow

The repository root is the Unity project. Use the pinned Editor. Keep product assets under `Assets/_Project` and Editor tools under `Assets/Editor`. Review any script that can modify a scene before running it. Bootstrap is the first enabled scene. Preview scenes are navigation checks only.

Run `python tests/reference.py` from the repository root before and after changes. Use Python 3.10+ with no external dependencies.

Follow the command table in `README.md`. With the interactive Editor closed, run Unity checks as separate invocations:

- `scripts/unity.sh Validate`
- `scripts/unity.sh Compile`
- `scripts/unity.sh EditMode`
- `scripts/unity.sh PlayMode`

Use `scripts/unity.sh Capture` for the portrait preview and `scripts/unity.sh Android` or `scripts/unity.sh iOS` for the appropriate player. Preserve ignored logs locally. If Unity is unavailable, continue independent simulation work within scope and identify unverified Editor steps.

## Required report for every completed task

- **What was implemented** — describe the outcome and any assumptions.
- **Files changed** — list affected paths.
- **Tests executed** — provide exact test and verification commands.
- **Verification results** — report observed results and distinguish inspection from execution. Include a replay seed and a capture for visual changes.
- **Known limitations** — record failures, unverified steps, missing device coverage and any discrepancies with the GDD.
- **Recommended next task** — identify the next useful step within the delivery order.
