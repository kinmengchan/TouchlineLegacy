# Touchline Legacy • agent entry point

Read Touchline_Legacy_GDD.md, docs/Engineering.md and docs/Backlog.md. Read docs/Architecture.md and docs/DevelopmentStatus.md before choosing work. Stay within the requested ticket. The repository root is the Unity project. GDD v0.3 governs mobile delivery order.

Run python tests/reference.py from the root before and after changes. Use Python 3.10+ with no dependencies. Port the rules to pure C# tests. Python is a reference only, never a game runtime dependency. Do not change expectations to hide failures. Treat the GDD as design intent and data as prototype tuning. Record discrepancies in the delivery note.

Keep generated build folders, credentials, caches and paid services out of source control. Commit Unity .meta files with assets. Use original fictional brands and abstract placeholder geometry. Do not download external assets or run paid generation by default. Review any script that can modify a scene. Do not overwrite source art. Use a separate branch for each ticket.

For each ticket deliver changed paths, assumptions, exact verification commands, results and known gaps. Include a replay seed and a capture for visual changes. Clearly distinguish source inspection from execution. If Unity is unavailable continue with independent simulation work and identify unverified Editor steps.

Use the root Unity project and the pinned Editor. Keep product assets under Assets/_Project and tools under Assets/Editor. Preserve assembly boundaries and existing GUIDs. Keep seeded replay state separate from rendering. Bootstrap is the first enabled scene. Preview scenes are navigation checks only.

Use the README command table. With the Editor closed, run scripts/unity.sh Validate, Compile, EditMode and PlayMode as separate invocations. Use Capture for the portrait preview and Android or iOS for the appropriate player. Preserve ignored logs locally. Document missing device coverage. Commit locally when requested and never push without approval.
