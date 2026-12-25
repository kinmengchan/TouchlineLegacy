# Touchline Legacy • development kit

Begin with AGENTS.md and Touchline_Legacy_GDD.md. See docs/Tools.md for setup and docs/Engineering.md for runtime contracts. Run python tests/reference.py.

# Delivery order

| Ticket | Deliverable | Acceptance |
|---|---|---|
| TL01 | Headless C# drill and test project | Load winger.json, predict lane margins, step 600 ticks, replay same inputs twice with identical state hashes. Test both LB positions and a missed pass. |
| TL02 | Unity pitch and camera | Import the domain, place ten proxies and a ball. Look behind without turning the runner. No head bob. |
| TL03 | First decision chain | Run, receive, release and recover. Verify 36 simulated ticks over a full four second window, immediate resume, early interception and timeout. |
| TL04 | Coaching replay | Show eye and overhead perspectives. Force poor execution while preserving the decision grade. Credit an ignored run. |
| TL05 | Club variation | Replay identical geometry with two press policies, log different trigger distances and defender decisions. Run the five person test. |
| TL06 | Journal and calendar | Port eligibility and counters. Validate time, costs, missed windows, competing offers and stale commits. Prove all 48 entries have a playable calendar path. |
| TL07 | Training week | Implement all 12 sessions, preview Friday choices, test fatigue gates, daily repeats, recovery, interrupted trials and a capped return. |
| TL08 | Retirement slice | Archive final clip, choose perks, play altered trial, reload twice. Preserve world and family meter while resetting career progress. |
| TL09 | League simulation | Eight clubs, 56 fixtures, 14 per club. Simulate 100 handovers with no inherited perk stacking, missing squads or duplicate years. |
| TL10 | Content production | Write both consequences for every arc, playtest hints and accessible controls. Audit original brands, asset provenance and animation contacts. |

## First prompt to paste into a coding agent

Read AGENTS.md and implement TL01. Inspect the installed SDK first. Create a portable C# simulation library and a command line test runner compatible with the intended Unity host. Use the supplied JSON as fixtures. Keep initial movement deterministic and record your assumptions about the two defender variants. Demonstrate an intercepted pass and a safe release. Run the reference tests and your new tests. Report exact commands and unverified work. Stop before editor setup.
