# Foundation decisions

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
