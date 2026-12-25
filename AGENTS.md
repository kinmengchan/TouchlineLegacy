# Touchline Legacy • agent entry point

Read Touchline_Legacy_GDD.md, docs/Engineering.md and docs/Backlog.md. Start with TL01 only unless asked otherwise. The repository root is the Unity project. GDD v0.3 governs mobile delivery order.

Run python tests/reference.py from the root before and after changes. Use Python 3.10+ with no dependencies. Port the rules to pure C# tests. Python is a reference only, never a game runtime dependency. Do not change expectations to hide failures. Treat the GDD as design intent and data as prototype tuning. Record discrepancies in the delivery note.

Keep generated build folders, credentials, caches and paid services out of source control. Commit Unity .meta files with assets. Use original fictional brands and abstract placeholder geometry. Do not download external assets or run paid generation by default. Review any script that can modify a scene. Do not overwrite source art. Use a separate branch for each ticket.

For each ticket deliver changed paths, assumptions, exact verification commands, results and known gaps. Include a replay seed and a capture for visual changes. Clearly distinguish source inspection from execution. If Unity is unavailable continue with independent simulation work and identify unverified Editor steps.
