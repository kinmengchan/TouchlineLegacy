# Foundation decisions

## Full league calendars · 27 December 2026

The owner requested a complete home and away calendar for each division. This extends the eight-club GDD §7 prototype for new signings. Store division sizes with the roster, keep lifetime games separate from completed seasons, and use one rotating fixture list for local and remote clubs. Reverse venues for the second leg. Preserve legacy tournament dates by translating the stored week to the active season. Use rates for domestic award contributions to compare unequal schedules. See [league references and exceptions](WorldFootball.md#full-league-seasons).

## Career honours and match review · 27 December 2026

Main menu Match review uses the existing scenario fixtures, review seed and flags. It bypasses career persistence. No career shortcut or simulated biography is exposed. Training, story decisions, club competition and international results remain in the career calendar.

Season records receive each finished fixture once through the normal commit path. International contributions use separate counters. The final league match finalises the annual award before tier movement. The ballot compares the player with one simulated standout from each of 966 top-flight clubs. Actual team totals constrain local player goals and wins. Selection uses the same season points for everyone. Below D1 only exceptional world champions can enter. Annual domestic contracts preserve the player’s personal ratings while resetting local chemistry on a move. A loan remembers the original club by its stable name and returns after season rollover. Rising Star has a separate age and performance test. Recognition survives retirement in summaries and never raises a successor's stats.


## Academy offers · 27 December 2026

A new player chooses a country before signing. Sample three different clubs from its lowest tier with a partial shuffle seeded per career and country. Persist the shortlist before confirmation. Changing country and returning cannot reroll it. The signing registers the existing national selection rules. Keep the player’s club at index zero in its division. On rollover use the actual league table in the domestic pyramid, exchange the top and bottom teams across each boundary and find the same club again. National dates never affect the club table. Keep pre-offer saves in Touchline.Academy.v1 and new careers in Touchline.Academy.Offers.v1.


## Optional international football · 27 December 2026

The owner requested the expansion described in GDD §21. Keep the compact league intact. A registered player has one national association, selected independently of the parent. The country and bracket are saved by code. A separate negative fixture seed and knockout flag prevent club results from being posted as international appearances. International dates occupy Wednesday slots. The competition does not gate club or family progression. Fictional strength bands set league depth and selection thresholds. These settings do not represent actual world rankings. Remote league tables are reconstructed on demand from stable country codes, the season and the round.


## Academy preview and decision clock · 26 December 2026

- One real-time window per pending decision. Measure from the controlled player to the closest opponent still on the pitch. The frozen match snapshot gives a stable distance. Keep the four-second ceiling from §03. The clock is independent of replay speed. This preview still freezes pending play, so it does not complete the 15% live decision model.
- Keep ordinary shots compatible through 100%. Mark an overhit once, target outside the posts and let existing collision and restart handling run. Flight remains deterministic. Feedback at 85% is a warning, not the miss threshold.
- Store the calendar and serialized active fixture together under Touchline.Academy.v1. A slot index guards stale bookings, and the fixture seed guards stale results. The separate preview save avoids modifying exhibition or city data. It does not replace the planned SQLite migration and recovery work.
- The eight-club schedule uses a rotating seven-club ring and a reversed second leg. The user remains team zero for camera and controls. Seed remote results independently. Resolve calendar branches against the supplied catalogue when confirming. A successor gets a fresh profile with archived summaries and collection IDs. The limited preview skips intervening seasons.


## TL002-A · 25 December 2026

- **Authority.** Follow the v1.0 GDD for design and §22 for scope, the bundled engineering rules for evidence, and the live v1.0 backlog for delivery. The earlier TL01 and TL-001 records describe the existing runner and host respectively. The owner requires sequential delivery of TL002-A before TL002-B.
- **Mobile integration.** Reuse the pinned portrait URP host. Reference Touchline.Simulation directly for a development-only startup check. Inject live fixture text into the build copy of Bootstrap so IL2CPP exercises the same drill offline without editing the saved scene or shipping test scaffolding in release builds.
- **Asset boundary.** The art handoff mentions TL002-A/C. The current ticket covers host integration and ART006 owns imports. Keep supplied visuals outside Assets until that work.

## TL-001 · 25 December 2026

- **Editor and rendering.** Retain the installed Unity 6.7 LTS 6000.7.1f1 and URP 17.7.0. Keep the package lock, Input System, UI Toolkit, Cinemachine, Timeline and Test Framework. Cinemachine and Timeline are available for future sequences. Portrait, Android 10 and iOS 16 remain prototype settings.
- **Shared source.** Preserve the existing assembly name Touchline.Domain for Core. Move PassDrill into Touchline.Simulation while retaining its public namespace and pinned hashes. Use versioned explicit random state for future deterministic draws.
- **One scene list.** Build both mobile players from the ordered enabled scenes. Bootstrap is first. Use asynchronous single-scene navigation for placeholders. Decide the lifetime of the shared match host before implementing real transitions.
- **Scope.** Use original UI Toolkit geometry. Defer Addressables, SQLite, character models and persistence until their features require them. No extra third-party dependencies.
- **Delivery.** Keep TL01 as the original replay milestone and TL-001 as this subsequent foundation ticket. Record the tested preview in docs. Ignore generated players, IDE files, build caches and logs. Use a separate local feature branch for each new ticket.

## TL-UI-001 · Matchday menu

Use the owner-selected Matchday illustration for MainMenu. The original generated poster combines the English wordmark, winger and stadium. Keep touch targets, text labels and vector button faces in UI Toolkit so the safe area and motion preference can vary independently. An alternate title will require new art. Menu motion uses local preferences and consumes no simulation state. Explore Demo links to the existing Match 2D preview. The other concepts remain references for later tickets.

## TL002-B · Reversible break starts

Keep the 2v1 plus keeper separate from the seed-71 winger drill. Each 60 Hz snapshot uses integer millimetres from halfway, positive Y toward goal, velocity in mm/tick and integer facing vectors. Mirror across X = 0, swapping feet while retaining IDs, teams, clock and seed. Value copies isolate reset state from subsequent changes. At release use the lesser Y of the two opponents, since either can be deepest. Level stays onside. The caller samples actual positions at contact independently of any AI prediction.

## TL002-C · Snapshot projection

Project the live four-actor fixture with the Match2D scene camera looking down the world Y axis. Positive simulation Y maps to world Z and the goal sits at the top. Use UI Toolkit vector proxies until ART006. The ball and carrier ring stay at their projected coordinates. The carrier number sits in a separate tab 17 panel units below its centre so it remains legible. Both teams use circles for outfield players. The defender uses a coral fill, a dark number and a contrasting double outline to distinguish sides without relying solely on colour. The controlled winger keeps the yellow selection ring and the goalkeeper keeps the square. No animation or input advances the simulation here.

## TL002-C · Pitch framing correction

The former 48 m camera width hid both touchlines and the renderer stopped drawing field lines at halfway. Use the fixture's ±34 m width and mirror its 52 m attacking half around midfield. Frame 76 m across including runoff. Keep the full centre circle visible and crop the defensive end on shorter screens. Move the attack indicator into the scoreboard to keep the corner clear. Rendered-line tests now supplement the snapshot position checks.

## TL002-D · Thumb controls
A captured pointer owns one control until release or cancellation. Pause or focus loss cancels all ownership and requires fresh presses. Use the active attempt's tick and monotonic sequence for ordering. Unscaled time drives a fixed 60 Hz accumulator. No camera input enters the movement calculations.

## After Hours preview
Keep the 18 additional stories outside the launch catalogue, using stable resident IDs and replayable choices. Personal bond, rivalry, trust and chemistry have separate counters. Romance requires both participants to be adults, opt-in and single. Preview preferences are separate from the planned SQLite migration path. No relationship value enters pass ranking. Original Sound audio is local, with separate music and effects switches.

## TL002-K and E · Glasswater intent and contact

The pure C# passer chooses among feasible options in hundredths of a point. A sighting contains a copy of actor state, expires after 90 ticks and stops extrapolating after 30 ticks. The live exercise uses the early creator profile. Rehearsal is available to the estimator but no career record is supplied in this practice drill. The marker reacts to a travelling ball after 12 ticks. At commitment the endpoint is fixed. Offside position is sampled at release and penalised on involvement. Movement and contact tuning live in data/steering.v1.json.

The original two-argument WingerRun remains an isolated movement regression. Match2D explicitly enables the four-actor simulation. The drill ends on the first contact or missed delivery until receiving and recovery are introduced.

## TL003-A to C · Receiving preview

Use the same scene for the overhead and first-person views. The stadium mesh proxies are cosmetic and the simulation remains in integer millimetres. The camera has no roll or bob. Field visibility and a short last-sighting memory are separate from AI ranking. The training clock consumes unscaled elapsed time in segments. Full speed runs at 60 ticks/s and decision speed at 9 ticks/s. Practice can hold a window open. Pausing does not spend its remaining time.

## Practice receiving · 26 December 2026

Releasing the stick on entry into first person used to brake the winger while the lead ball continued. Enable receiving assistance in the practice UI by default. When a reachable passing window opens, use the remaining flight time and committed target to pace No. 7 within the existing speed and acceleration limits. A fresh drag or sharp reversal restores manual control. No correction applies to ball motion or defender decisions. Keep manual steering as the default for existing headless replays. The pause setting lasts through retries in this drill.

## First contact input · 26 December 2026

Use the receiving layout from Touchline_First_Touch.png during a reachable service. Keep the current left stick and its pointer alive. A separate action pointer captures a pitch basis at press, independent of the look surface and shoulder controls. Touch, Pass and Shoot share one pending action. Only a first-time strike may replace a queued touch. A pass target is copied from the observation at press. Cancelling and lifting are distinct. Selection affects the current service only.

The interactive Glasswater screen enables FirstContact. Legacy drill callers still exercise the original first-outcome regression. Simulation uses millimetres and tick budgets from data/steering.v1.json. A committed ball travels independently of the camera. The current implementation uses ground trajectories, simplified preparation, a short contest and one result. Keep later full technique and post-contact tickets open.

## Glasswater shot review · 26 December 2026

Keep the GDD first-person default. Offer a rear camera during reception and start shot review behind No. 7 for visibility of foot contact. Keep release tick, aim and contact outcome in FirstContact. Store fixed-tick BreakState snapshots in the presentation layer until retry. Playing the snapshots at half speed leaves simulation time and scoring alone. No save format changes or video export.

## Guided reception · 26 December 2026

For this playtest, default to Guided timing. Run the approach at half speed. Stop when the ball is within three ball steps of contact range or one tick from the pass target. Hold the simulation before the first collision so a first-time pass or shot stays possible. A valid release resumes fixed steps. Avoid advancing any actor independently during the hold. Preserve Standard and Untimed for comparison. This is a practice setting. The GDD timing baseline remains unchanged.

## Guided follow-up · 26 December 2026

Open a single untimed On Ball decision in Guided after a controlled touch. Require No. 7 to own the ball, preserve the existing state and camera, and validate reach again on release. Replace the completed contact with a fresh input target. Preserve earlier positions in shot review. Pass and Shoot reuse existing ground trajectories. For this practice preview, Dribble is a directed carry and Shield is a tap to move away from pressure. Both use the receiving recovery duration and movement tuning. This is a limited preview of GDD §03. The live duel still requires continuous stick steering and held shielding.

## Guided finishing · 26 December 2026

The owner requested top corners, Finesse, Power, Trivela and adjustable strength. Offer them as a Guided practice comparison in both decision phases. Normal and Power are direct strikes. Finesse and Trivela bend in opposite directions for a given foot. The grid stores a target independently of effort and method. Dragging Shoot retains the quick gesture. Standard and Untimed keep the quick controls. Keep the GDD's match loadout and progression rules separate. The practice palette does not implement the proposed Chip or award skills.

Use millimetres and fixed ticks for ball positions. Calculate flight from launch position, chosen target, speed, signed bend and gravity. Sample height for blocks and saves, and carry it through replay. The simplified model has no aerodynamic drag, physical rebounds, frame ricochets or keeper dives. The live steering fixture contains provisional speed, bend and reach settings.

## 11v11 exhibition and review · 26 December 2026

Use the existing InteractiveMoment3D scene as a match centre. Keep the original Glasswater drill and tests independently runnable. FullMatch owns a 60 Hz integer-position simulation, seeded decisions, formation slots, restarts, clock and the state needed to continue a fixture. Speed changes the number of steps consumed, not the step size. MatchScreen maps user commands, pause, review and tactical rendering to that state. Take a separate local snapshot of the exhibition. Practice never replaces it. The new review marks are independent of the city profile.

Use the supplied FBX copies, with a shared URP banded shader, runtime hip, knee and shoulder pivots and goal geometry. Keep rendering poses separate from contact distances. The stadium crowd is procedural. The two teams use distinct solid circles on the tactical pitch. Review and exhibition are practice features while the full simulation and asset tickets remain open.

Key moments delegates routine play with a four-minute interval between ordinary prompts. Calls, restarts and active combinations may demand a quicker decision. Test this against the manual involvement setting. The 12 review starts, tuning, rule shortcuts and ratings are provisional.

## Exhibition keeper and rebounds · 26 December 2026

The keeper waits for the reaction window and estimates the incoming line from the observed ball displacement. The shot target stays in the flight calculation. Contact pace, height and lateral reach determine a catch or parry. The parry starts a new flight in the same 60 Hz simulation, retaining the offside snapshot until possession changes. The recovery timer and loose ball are serializable so reloading preserves the race. A shootout ends each kick on the save. The timing and reach thresholds are prototype tuning. The guided two-on-one drill still has its own keeper.

## Exhibition standing challenges · 26 December 2026

Use a single standing attempt over eight simulation ticks. Each tick tests the current distance. A miss consumes 42 recovery ticks and clears the old stride immediately. Jockey can open one further decision when goal-side and close. Screen targets the line to the keeper, allowing the regular flight simulation to decide interception. Keep pokes distinct from keeper parries so a defender recovering the ball gets an attacking choice without second-shot credit. Append new enum entries to retain earlier saved values and review flags. These timings are prototype tuning.

## Match controls and player meshes · 26 December 2026

Pass weight and target are independent inputs. The same simulation resolves interception for a selected runner and an AI delivery. A push is a recoverable loose ball with its own accounting. It earns neither a pass nor a keeper rebound. The referee keeps the original foul position for two seconds of advantage and applies deferred bookings at a stoppage. The values are playtest tuning.

Use original geometry generated in Unity for this review. Each articulated segment has one vertex-coloured mesh. Preserve all source models and separate the character silhouettes from simulation reach. This version has procedural joints and a small set of face and hair variations. Production skinning, age progression and motion capture remain outside this pass.

## Cel-shaded squad · 26 December 2026

Use the same runtime player meshes and poses for the studio, guided drill and match. The head pivots separately from the spine and each boot pivots around its ankle. Surface colour comes from the mesh, with a vertex alpha flag for the softer face lighting. The Stadium shader separates player shading, scenery and studio background by material. The outline uses the surface angle to the camera to avoid a second geometry pass. Keep the authoritative player position, reach, ball and clock in the domain assembly. Studio time drives only its preview pose.

## Smoother character geometry · 26 December 2026

Generate the skull, cheeks, chin, nose and sockets as one continuous surface. Evaluate the same surface for eyes and linework. Curve the hair sections and jersey graphics around the model. Cache one immutable portrait mesh per appearance within EyeView, with independent transforms for pose and gaze. Keep simulation contacts and camera distances unchanged. Check profile and front view together to catch floating details.

## Glasswater No. 7 skin · 26 December 2026

Author the prototype in Blender and keep its editable source outside Assets. Unity imports one vertex-coloured FBX with 12 bones. Binding the bones to the existing pivots once in rest pose preserves replay timing, camera framing and ball contacts. Knee offsets establish the forward axis during import. The shader and kit lighting are shared with the squad. The procedural player remains available if the asset or required bones are missing. This retains extra disabled geometry for one player. Assess memory, LODs and physical device frame times before expanding to all 22.

## Facial animation · 26 December 2026

Keep the second Glasswater portrait as the neutral mesh. Animate the eyelids, brows and mouth with independent FBX blend shapes. Each presentation update sets absolute channel weights from the studio clock or match tick. Exiting a preview or replay cannot add offsets to the base pose. No RNG calls, collision changes or save fields are required.

## Shared facial features and club identity · 26 December 2026

Use the same feature indices and named blend shapes for the detailed winger and a lighter shared squad head. Eye, jaw, nose, brow and mouth shape plus two hair channels are independent from the seven expression channels. Each actor owns its own weights and kit colours. The common geometry remains immutable.

Keep the current fixture's 32 starter and reserve presets stable. Bind the visible player from BreakActor.id, including after substitutions. A match slot and a printed shirt number are presentation details. For a permanent replacement the roster integration calls FootballerLook.RegisterReplacement with the fixture registration, a stable player GUID and an initial validated nine-character code. Remember that GUID's first face across departures and returns. Do not call the registration method on scene load. A separate local key stores the user's explicitly saved choices. The current exhibition has one user profile. Future career saves need their own namespace and clip snapshots before enabling live transfers.

## Exhibition records and animation · 26 December 2026

Use an isolated, versioned exhibition ledger. A stable identity resolves the original ratings and age. After Hours remains the sole owner of its connection decisions. Snapshot participating identities, ages and looks once per completed full fixture, using a fixture ID that survives resume. Store an active ID alongside existing match JSON so old saves can obtain an ID without changing the simulation format. Keep the records separate from eventual SQLite career saves. Current ratings are display data. The season count uses GDD §08's 14 league fixtures while the exhibition still has one opponent.

Sample contact poses from the existing simulation tick. Let the aim panel prepare a shot using presentation time. A strike starts immediately. The rig can adjust visual offsets without writing the simulated ball, random state or outcomes. Compare equal simulated times at 30 and 60 samples per second.

## Scorer presentation · 26 December 2026

Share one tick-based rig sampler between Player Studio and scored goals. The existing two-second frozen hold controls live playback. Practice uses a presentation clock because the domain is finished. Skip consumes only the remaining frozen steps in a live fixture. Store the favourite separately from roster identity and match state. These eight original solo routines are a provisional art selection under GDD §20.

## Dual-thumb match playtest · 26 December 2026

The owner selected staged left-stick aim and right-thumb charge for Match Centre. This experiments with a different input than the default single-gesture shot in GDD v1.0. Keep the existing decision hold and original Wide Winger drill for comparison. The first test mapped the circular rim to the goal rectangle. This saturated the corners too easily. Each axis now continues independently beyond the goal frame. Standalone practice advances its seed per attempt within a Match Centre session. Review mode retains a fixed seed. Project the reticle from the same goal-plane coordinates used by the simulation. Charge runs on unscaled presentation time. Send one command on a valid release. Keep technique IDs stable by appending Chip and LowDriven. These are trial choices, pending the career unlock system.

## Shot execution and plant foot · 26 December 2026

Keep the requested corner distinct from the launch resolved at contact. Sample seeded execution error once and store the resolved flight, including drag and any shortfall. Use the roster ratings for new games. The keeper follows observed flight, without reading the requested target. Test isolated shots separately from match conversion. The GDD strike model remains partially implemented.

The match waits through a short presentation wind-up after the user commits. The plant leg solves for a fixed ankle while the hips pass over it. The actor follows the ball after contact unless the user steers. Match outcomes never depend on rendered bone positions.

## Retargeted strike motion · 26 December 2026

Sample eight joint directions at 60 Hz from each of four owner-provided takes. Convert to a common right-foot orientation, then mirror in the actor frame at playback. The upper body uses shoulder and spine directions, with independent upper arm and forearm motion. Blend the kicking thigh and shin into the original game's contact constraint. Keep the existing support-leg solve and simulated trajectory. No source rig, root translation or clip event can advance gameplay. The original Blender meshes and interchangeable faces remain intact.

## Shot approaches · 26 December 2026

Keep the original restart type on a launched ball. The camera and player can then distinguish live free kicks and shootout penalties after the simulation clears its restart field. The adapted hip displacement is relative to impact and mirrored with the kicking foot. Use the placed penalty approach for both penalty techniques and blend to their separate strikes. Free kicks use the drive approach. Open play uses only its final stride so a close-range finish stays responsive. The simulation does not advance while the approach plays. A restored committed shot at flight zero replays the approach without rolling another outcome.
