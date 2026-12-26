# Touchline Legacy • Codex entry point

The live project root is Game. This folder belongs at Game/docs/Touchline-v1. It contains the current plan and reference assets. The owner has completed TL001. No source code or Unity project is supplied here.

## First Codex prompt

> Work in ~/Development/TouchlineLegacy/Game. TL001 is already complete. Start with TL002-A only. Read the repository instructions, docs/Touchline-v1/Engineering.md, Backlog.md, tickets/TL002-A.md and the referenced sections of Touchline_Legacy_GDD_v1.0.md in that folder. Use this mobile backlog instead of the old desktop plan. Locate and run the existing TL001 implementation first. Preserve its domain and tests, integrate the Unity mobile host, run the relevant checks and report actual results, unverified device steps and changed files. Update the ticket status in the backlog. Stop before TL002-B.

## Subsequent work

Use Backlog.md as the live status record. Individual cards and tickets.json capture the original baseline. Start the first open ticket whose dependencies have passed. Recheck existing work if another developer has made changes. A pending iOS smoke test does not block separate headless work. Do not claim cross-platform completion until verified.

Read the GDD by section number. §§16–18 cover reasoning and evaluation. §22 decides build scope. Visuals are design references. The optional PNGs and static FBX proxies are outside the Unity asset database. Do not import the entire docs folder into Assets. Use the repository's live fixtures where available and report any difference against reference/.
