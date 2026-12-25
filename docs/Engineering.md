# Engineering brief

## Runtime boundary

Use a Unity URP desktop host over a pure C# assembly. Keep engine types out of the domain. Use integer millimetres, ticks and stable IDs in the authoritative match. Map pitch (x,y) to Unity (x,height,z). Fixture coordinates are metres, +y attacks the goal. Use a flat ground ball and kinematic capsules first. Animate bodies toward authoritative contacts. A camera rig tracks the eye anchor with head bob disabled. Rotate view separately from the torso.

At 60 simulation ticks per second, accumulate real delta multiplied by the current speed. Input sampling and deadline use unscaled time. Log intent with its tick and sequence index. Each tick consumes inputs in order, computes AI intents from the previous snapshot, integrates motion, sweeps ball against contact radii, resolves earliest contact then lower stable ID, detects transitions and emits observations. Split the step at a deadline. Save the random algorithm version and independent streams for AI, execution, world and stories. No renderer randomness may consume a match stream.

For a pass evaluate the receiver's predicted location. Sample the segment every half metre. Compare arrival time of ball with defender reaction plus distance divided by reachable speed. Flag the minimum signed time margin. Positive indicates space. Recompute at commitment. For the first build use pass speed 15 m/s, defender speed 6 m/s, reaction 0.2 seconds. Test stationary, crossing and receding defenders. Never let a known future outcome affect the grade.

Club fields are 0–100 preferences. Press adjusts trigger distance from 3 to 10 metres. Width scales outside support lanes from 12 to 29 metres. Direct adds a forward pass preference when options have comparable risk. Youth changes minutes in remote youth development. Pattern breaks tactical ties. Clamp all targets inside the pitch.

## Contracts

* MatchSnapshot carries tick, seed streams, score, possession, actors, ball and active window. Intent carries actor, kind, world target, power, tick and input sequence.
* Observation carries observer, visible actor, position, velocity and lastSeenTick. Expire after 90 ticks. Filter by view cone and occlusion first.
* DecisionRecord carries pre-action snapshot reference, visible evidence, candidates, chosen action, decision grade, execution error and later outcome. Never mutate the original evidence.
* SaveRoot carries schemaVersion, catalogueVersion, revision, worldYear, season, activeCareerId, familyId, nextEntityId, world, careers, journal, archive and handover ledger. Keep personId independent of club and career.
* Commit slot changes to a temporary save, verify checksum and revision, atomically replace, retain last good backup. Reject unknown newer versions. Handover key is oldCareerId plus successorId. Retry returns the original result. A child already in a squad keeps that single roster entry.
* Simulate missing seasons one by one with transfers, ageing, retirements, promoted replacements, club finances and honours before the trial. Generate a digest. Break interrupted simulations into resumable yearly checkpoints.

## Data conventions

events.json uses local weekly availability. PM means evening, AM means morning, Any means next free slot at the location. Required story reviews reserve Monday morning in place of a team session. The two choice rows at slot 3 share a single offer. Empty requiresAny means a root. Otherwise require one listed ID. Any completed excludes ID wins. callbackFrom selects the completed branch for dialogue. Numeric effects are additive and capped. A mastery string grants a technique after the challenge succeeds. The shirt attention reward replaces the generic +3 with +10 for the famous family shirt. The sample catalogue covers eight arcs. Other GDD encounters are expansion concepts. The court invitation requires energy 35 and costs 15 when playing. Encode these bespoke conditions as typed data before implementing the calendar. The film arc uses a local historic clip in generation one.

The Python reference tests structural reachability and example recovery values only. Schedule access, art, dialogue, football balance, saves and runtime behaviour require additional tests. Training costs are positive for spending energy and negative for gaining it. Load is signed fatigue. Use the GDD for gains, caps and objective rules.
