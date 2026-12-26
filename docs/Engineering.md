# Historical engineering · v0.3

> Archived for context. Use [v1.0 Engineering](Touchline-v1/Engineering.md) and [GDD §22](Touchline-v1/Touchline_Legacy_GDD_v1.0.md) for all current work. The instructions below are superseded.

GDD v0.3 §§3, 10, 13–15 govern this target architecture. See DevelopmentStatus.md for current scope and TL01.md for the original regression baseline.

Use one offline Unity 6.7 LTS Universal 3D project for Android and iOS. Build Android first and verify iOS in the foundation milestone. Touchline.Domain is shared source between Unity and the headless runner. Split match, decision, career and world into pure assemblies as they grow. Unity adapters translate Input System touches to intents and snapshots to the top-down pitch or Cinemachine eye camera. UI Toolkit and USS present career screens. Animator and Timeline follow match events. Convert authored ScriptableObject settings to domain values. Preload reusable Addressables before kick-off and release after the fixture. JSON remains portable fixture data.

Start at 87 minutes, 1–1, with a central carrier, controlled winger, defender and keeper. Compare width with cutting inside and manual with automatic movement. Keep a useful decoy in 2D. Reserve the ten-player winger layout for regression and later expansion.

## View transitions

Each tick predict reach over 1.2 simulated seconds using velocity, turning and acceleration. Require a contestable touch, meaningful choice and a new possession/contact/phase or material change. Cover rebounds, loose balls and tackles. Suppress routine touches, unreachable passes and repeated prompts. Scripted restarts may enter directly.

Switch on the same tick, preserving run, facing, velocities, flight, stamina, clock and possession. Hide overhead information in 3D. Keep steering, require fresh action presses and allow independent shoulder checks. Commit once, resume full speed next frame and show the first consequence before chaining. Cancel stale options after interceptions. Offer reaction or recenter 2D on actual play. Offer continuous play after four windows until possession changes. Render only relevant players in 3D. Physics and animation never recompute a result.

Start with portrait, left steering and right look/actions. Test mirrored and resized controls, safe areas, untimed decisions, level horizon, reduced motion and high contrast. Layout, timing and orientation remain hypotheses. Target 30 fps in menus and tactical play, up to 60 in interactive moments and a 30 fps battery mode. Profile heat, memory and transition latency over a full match on small screens, mid-range Android and iPhone. Android 10 and iOS 16 are provisional floors.

## Simulation

Start a decision at 15% for up to four real seconds (36 ticks), ending earlier when the opportunity expires. Timeout continues the run or cushions neutrally. Keep an imminent-contact buffer. Keep engine types out of the domain. Use integer millimetres, ticks and stable IDs in the authoritative match. Map pitch (x,y) to Unity (x,height,z). Fixture coordinates are metres, +y attacks the goal. Use a flat ground ball and kinematic capsules first. Animate bodies toward authoritative contacts. A camera rig tracks the eye anchor with head bob disabled. Rotate view separately from the torso.

At 60 simulation ticks per second, accumulate real delta multiplied by the current speed. Input sampling and deadline use unscaled time. Log intent with its tick and sequence index. Each tick consumes inputs in order, computes AI intents from the previous snapshot, integrates motion, sweeps ball against contact radii, resolves earliest contact then lower stable ID, detects transitions and emits observations. Split the step at a deadline. Save the random algorithm version and independent streams for AI, execution, world and stories. No renderer randomness may consume a match stream.

For a pass evaluate the receiver's predicted location. Sample the segment every half metre. Compare arrival time of ball with defender reaction plus distance divided by reachable speed. Flag the minimum signed time margin. Positive indicates space. Recompute at commitment. For the first build use pass speed 15 m/s, defender speed 6 m/s, reaction 0.2 seconds. Test stationary, crossing and receding defenders. Never let a known future outcome affect the grade.

Club fields are 0–100 preferences. Press adjusts trigger distance from 3 to 10 metres. Width scales outside support lanes from 12 to 29 metres. Direct adds a forward pass preference when options have comparable risk. Youth changes minutes in remote youth development. Pattern breaks tactical ties. Clamp all targets inside the pitch.

## Contracts

* MatchSnapshot carries tick, seed streams, score, possession, actors, ball and active window. Intent carries actor, kind, world target, power, tick and input sequence.
* Observation carries observer, visible actor, position, velocity and lastSeenTick. Expire after 90 ticks. Filter by view cone and occlusion first.
* DecisionRecord carries pre-action snapshot reference, visible evidence, candidates, chosen action, decision grade, execution error and later outcome. Never mutate the original evidence.
* SaveRoot carries schemaVersion, catalogueVersion, revision, worldYear, season, activeCareerId, familyId, nextEntityId, world, careers, journal, archive and handover ledger. Keep personId independent of club and career.
* Persist locally in SQLite with versioned migrations. In one transaction check revision, apply costs and effects, record event ID, tick, random streams, pending choice and committed result. On suspension checkpoint the match including input sequence and remaining window. On resume restore the pending choice or present a recorded consequence once without reapplying effects. Verify backups before migration, fixtures and succession. Keep practice and flashback read-only. Reject unknown newer versions. Handover key is oldCareerId plus successorId. Retry returns the original result. A child already in a squad keeps that single roster entry.
* Simulate missing seasons one by one with transfers, ageing, retirements, promoted replacements, club finances and honours before the trial. Generate a digest. Break interrupted simulations into resumable yearly checkpoints.
* Store versioned appearance IDs separately from ratings and reach. Preview edits on a copy, cancel without writes and freeze archived looks. Preserve the marker and number in 2D. Changing appearance or family resemblance must preserve replay hashes.
* Compare choices using evidence at commitment. Keep decision, execution, tactical contribution and outcome separate. Credit an ignored run only on evidence of usable space, and record uncertainty for unseen pressure.

## Data conventions

events.json uses local weekly availability. PM means evening, AM means morning, Any means next free slot at the location. Required story reviews reserve Monday morning in place of a team session. The two choice rows at slot 3 share a single offer. Empty requiresAny means a root. Otherwise require one listed ID. Any completed excludes ID wins. callbackFrom selects the completed branch for dialogue. Numeric effects are additive and capped. A mastery string grants a technique after the challenge succeeds. The shirt attention reward replaces the generic +3 with +10 for the famous family shirt. The sample catalogue covers eight arcs. Other GDD encounters are expansion concepts. The court invitation requires energy 35 and costs 15 when playing. Encode these bespoke conditions as typed data before implementing the calendar. The film arc uses a local historic clip in generation one.

The Python reference tests structural reachability and example recovery values only. Schedule access, art, dialogue, football balance, saves and runtime behaviour require additional tests. Training costs are positive for spending energy and negative for gaining it. Load is signed fatigue. Use the GDD for gains, caps and objective rules.
