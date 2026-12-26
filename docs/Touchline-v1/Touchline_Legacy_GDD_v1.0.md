# Touchline Legacy
**Game design document  •  1.0  •  25 December 2026  •  Working title**

> Your parent is remembered for a goal in the cup final. On your debut the same chance falls to you. This time the keeper stays home and a teammate is free. Do you try to recreate the goal?

A single player football RPG about seeing the next pass and living with choices for generations. Play a footballer from academy selection through retirement. Take over as their child in the same evolving world. Each generation gets its own ambitions, position, abilities and rivals.

## How to use this edition

**Design baseline • 25 December 2026.** A player should be able to create the winning goal without receiving the pass. Test that outcome before expanding the career. The central question for the first build is whether the player can explain why No. 8 passed, held or finished. The design covers the intended game. Individual features still need implementation and validation.

| If you are deciding… | Read |
|---|---|
| What to build next | §§01, 13, 22 • the four-player break, delivery gates and test matrix |
| How a footballer plays | §§02–04 • opening, controls, reception, 1v1, passing, defending and shooting |
| Why a teammate made a choice | §§16–18 • observations, run recognition, chemistry, tactics and ratings |
| How a match feels | §§09–10, 19–20 • feedback, playtest, pacing, restarts and rules |
| What lasts across seasons | §§05–08, 11–12, 21 • progression, clubs, events, family and selection |
| How the game is built | §§14–15 • mobile runtime and player identity |

**Scope order.** §22 defines the next playable build. The family opening in §02 follows the larger winger drill. Full rules, the compact career and later expansion ideas have separate gates. Earlier version tags indicate where a feature first appeared. All tuning values are hypotheses.

## 01   What the first build must prove

**Design direction · 25 December 2026.** Build for Android and iOS in Unity. Use 3D for decisions and their consequences. The match runs in a single simulation throughout. The player controls one footballer across a career, then continues through the next generation.

**Prototype hypothesis.** Let players steer their footballer in a top-down 2D match and enter eye-level 3D when the ball comes within playing reach. The test is whether making the run feels as rewarding as choosing the finish. Portrait orientation, gesture layout and timing values remain open to playtesting.

A player can recognise pressure by looking over a shoulder, use that information in a split second, and understand the consequence at full speed. A second playthrough should demand a fresh read. A family story should change the meaning of the moment without deciding the correct football action.

| Decision | Proposed starting point | Expand when proven |
|---|---|---|
| Audience | Football fans and academy learners | Coach authored challenges |
| Platform | Offline Android and iOS, portrait touch prototype | Tablet layouts and optional controller support |
| Session | 3 minute drill or 10 minute match highlights | Full career seasons and extended matches |
| Presentation | Top-down 2D movement, stylised eye-level 3D decisions, illustrated city map | More grounds, weather and crowd variety |
| Prototype | Two attackers against a defender and keeper | Five attackers against four defenders and a keeper, then full pitch and 11v11 |
| Career test | A parent's final fixture and a child's trial | Full seasons and unlimited succession |

All numeric values are initial tuning proposals. Test enjoyment and understanding separately. Do not claim that scores predict real football ability.

## 02   A playable opening for the family milestone

Open in the 87th minute at Glasswater. The parent, a veteran right winger, hears the crowd rise. On the 2D pitch the midfielder turns forward. Steer the winger into space. In the larger fixture a quick look inside reveals a striker checking short. Hold width, come short or run diagonally. Play resumes immediately on commitment.

Check the inside shoulder before the midfielder releases the ball. As the pass approaches, enter or stay at eye level. Look over the shoulder while it travels. The nearest defender may follow, hesitate or screen the inside lane. Cushion it, let it run or release first time. If the fullback overlaps, choosing a pass immediately opens a second decision about where to run. If the defender cuts it out, recover or press. The whistle ends the career, even if the move failed.

At home, select one memory to share. A successful move becomes a film lesson. A mistake offers a chance to teach recovery. A generous off-ball run can earn a former teammate's introduction. Archive the actual replay and record who was involved.

Open the character creator (§15). Keep the suggested family resemblance or design the child from scratch. Choose the child's position, preferred foot and personal ambition. At the trial, the coach sets up a variation of the parent's final move. Reverse the defender's behaviour. Let the child recognise why copying the parent could fail. After the trial show the two clips side by side, with an option to hide family comparisons.

**Prototype shortcut.** A prepared family save has a 38 year old parent and a 16 year old child. The first playable trial uses a winger. Other positions unlock as their scenario sets are built.

## 03   Match language

### From movement to a decision

On the 2D pitch, highlight the controlled footballer, ball and direction of attack. AI controls teammates and opponents. A run affects passing lanes, marking, the chance of receiving a pass and the options available at contact. A call signals intent. The passer can still choose a better option. Track decoy runs and defensive cover even when the ball never arrives.

**When to enter a 3D decision automatically.** A voluntary shoulder check can precede this trigger. Each simulation tick, predict where the ball and footballer could meet using velocity, turning time and acceleration. Start with the existing 1.2 second receiving window. Use the following checks in order.

1. Can the footballer reach the ball or contest the next touch within the window? Count a pass, loose ball, rebound or opponent carrying into tackling reach. Ignore a fast pass cutting across the screen beyond reach.
2. Is there a meaningful choice? A forced routine touch stays in 2D. An open shooting lane, pressure from behind or a realistic interception can justify a window. Scripted restarts may enter directly.
3. Has this opportunity already been presented? Identify the possession, contact and phase. Suppress repeats while the ball stays close. Re-arm on a new contact or material change such as a deflection, turnover or newly open passing lane.

**At the switch.** Carry positions, velocities, facing, ball flight, match clock, stamina and current run into 3D on the same tick. Preserve the run while changing the camera. Require a fresh press for an action so a held movement input cannot shoot. Hide the overhead view during the decision. Teammates keep moving, so a shoulder check can reveal a change since the last overhead view.

**Return to play.** The simulation resolves the committed action once. Show the first consequence at full speed. Stay at eye level for an immediate follow-up, otherwise restore the 2D pitch centred on the footballer with the actual new possession and momentum. If a defender gets there first, cancel stale receiving options and offer a viable reaction or resume 2D. Never teleport players into a prepared formation.

During quiet stretches offer a jump to the next involvement with score, fatigue and tactical changes summarised. Keep a real time option. Never skip a developing run, defensive recovery or immediate consequence.

| Phase | Trigger | What the player controls | Exit |
|---|---|---|---|
| Read | Teammate gains forward access | Look, move, signal or wait | Movement intent or timeout |
| Receive | Ball predicted to arrive within 1.2 simulated seconds | Body angle, first touch, first time action | Contact, interception or miss |
| Exploit | A new lane opens or pressure changes | Carry, pass into space, cross, shoot or shield | Commit or lose control |
| React | Ball released, deflected or lost | Support, follow shot, press or recover | Stable possession or restart |
| Reflect | Sequence ends | Review, retry in practice or continue | Return to career |

**Touch controls to test.** In 2D, drag on the left to steer, release to slow, and use right-side sprint and call buttons. In 3D keep movement on the left, swipe right-side space to look and tap either shoulder control to glance. Show only feasible actions near the thumb. Tap a teammate to pass or choose shoot, carry, shield or a directed touch. Offer tap power presets, manual drag power, mirrored controls and adjustable sizes. Keep the ball and nearby defenders clear of the controls. Stay in one orientation through the transition.

### Receiving under pressure • v0.5

**Design decision.** Keep first person. Let the footballer shape the next action before receiving. Replace the generic Carry button during reception with a directional first touch. Controls and distances below are playtest proposals.

**Read and prepare.** Look over either shoulder independently of the hips. The left stick adjusts the approach and starting body shape. A winger checking towards the passer can protect a short layoff. A winger starting side-on can take the pass across the body and face forward. Turning takes time. Looking at goal alone never turns the body.

**Select a contact.** Drag from the right Touch pad towards the desired exit lane. Distance from the centre sets weight. Release queues the touch for actual contact. Capture the pitch direction relative to the view when the drag begins so glancing cannot redirect it. A tap cushions. Let players choose Auto, L or R before releasing. Auto uses the reachable foot with the least adjustment, favouring the preferred foot on ties. Disable an impossible foot with a short reason. Recheck reach at contact. A late change can cause a stretch or miss. Never teleport the ball.

| Intent | Starting target from contact | Trade-off |
|---|---|---|
| Cushion | Within 0.4 m | Set a return pass or protect the ball, at the cost of forward momentum |
| Set up | 0.5–1.5 m | Open a shooting angle or escape across the defender |
| Push into space | 1.5–3 m | Accelerate past a challenge but expose the ball to recovery |

Interpolate between bands. The gold landing mark shows the player's requested target while dragging. Hide it on release. It never predicts success or recommends a lane. Provide tap direction and weight presets in accessible practice.

**Play first time.** A committed Pass or Shoot command before contact replaces any queued touch. Pass towards the runner or their feet using the selected target. Aim the shot before striking. Resolve once at contact using the existing clock. If intercepted, discard the intent. Timeout defaults to a neutral cushion if possible. No extra countdown for selecting a foot.

**After contact.** Continue steering to carry. Offer a shield when the body can get between opponent and ball. Restore pass and shot as viable. A heavy touch creates a live race. Show the outcome at full speed before another decision. Add deliberate let-throughs, disguised touches and aerial controls after ground reception works.

**Execution.** Resolve the actual exit vector from incoming pace and angle, approach velocity, body orientation, selected foot, pressure, technique and requested weight. Use inside foot for cushioning or redirecting across the body and outside foot for a feasible same-side escape. Derive the contact animation from geometry. A hard pass to the wrong side may bobble. Opponents can win the next contact. Grade the lane and weight against options visible at commitment, then report execution separately.

### TL003 receiving checks

| Extension | Repeatable test |
|---|---|
| TL003-A/B | From the right wing, feed from inside. Scan during a drag. The requested world target and hip orientation remain stable without new movement input. |
| TL003-C/D | Tap, short drag and long drag give progressively longer touches on an uncontested ground feed. Queue touch then pass. Only the pass fires. Intercept before contact and neither fires. |
| TL003-E | Close the inside lane and give space down the line. Then block the line and leave space inside. Test both exits from each seed. Measure time to next controllable touch and whether the defender arrives first. Allow the early layoff in both. |
| TL003-F/G | Replay a well-chosen but overhit touch. Show requested and actual contact points, foot, next reachable actor and lost time. Retry from the same state. Ask what the player was setting up. |

**Playtest question.** Can players deliberately set up a shot, escape pressure or create a passing angle with their first touch? Compare Auto against manual foot selection. Keep Auto as the default while testing.

### Live 1v1 • v0.6

After the winger's first touch, let the duel breathe at full speed. The initial decision timer disappears. Keep the same camera and momentum. A defender extending a leg, shifting weight or backing off is the cue. Reference image Touchline_1v1.png shows the baseline controls with no specialist selected.

| Control | Football action | Cost of mistiming |
|---|---|---|
| Left stick | Steer and set pace. Small deflection keeps the ball close, full deflection accelerates as far as control permits. | Changing direction at speed takes longer. |
| Touch | Tap to settle. Drag and release to knock the ball into a chosen lane using the receiving weights above. | Pushing beyond the next reachable stride creates a race. |
| Shield | Hold to put the body between ball and challenger. Turn with the stick and release to exit. | Slower forward movement. Exposed ball remains tackleable. |
| Pass or Shoot | Use the passing controls below or drag from a shot button to aim. | A swinging leg or blocked lane can spoil the release. |
| Technique modifier | If an equipped move applies, show a small named tab by its parent control. Slide from control through tab and release toward target. Accessible mode uses select then tap. | Wind-up consumes real match time. Never stop play for a list. |

When two equipped techniques share a control, give each a distinct fixed slot. Crossing the selection threshold highlights the name. Return to centre to cancel before commitment. A normal tap always gives the base action. Hide impossible techniques and reject stale intents if reach changes. Keep the look gesture outside the controls. Retain untimed practice.

**Example.** The right winger receives wide. The fullback plants to cover the inside. A straight push down the line already works. If the defender stays balanced, show inside with a body feint, then push outside only if the defender shifts. If cover arrives, shield and return the pass. Credit the choice to release even with a specialist move equipped.

**Simulation contract.** Record stance, planted foot, momentum, ball velocity, contact tick and intended exit. The defender observes displayed movement with a reaction delay and chooses to contain, shift or tackle. Never read a queued exit direction. For a body feint the initial lean is opposite the selected exit. A lean alone moves the body only. At the next legal contact apply the requested touch. Use existing reach and earliest-contact rules for tackles. Shielding changes geometry. It grants no immunity. A defender who holds position can win. A heavy touch can still be recovered. Return to overhead on stable loss of involvement per §03. Never open a slow window on every stride.


### Passing and vision • v0.7

**Scan before receiving.** While a teammate has the ball, hold either shoulder button in overhead play to look from the winger’s eyes towards that shoulder. Steer with the other thumb. Release to restore overhead play. Provide toggle access. This voluntary glance runs at full speed and never consumes a decision window. The left stick keeps its original pitch mapping until lifted. Looking alone never changes hips, stride or run.

**Check again in flight.** If a reachable pass creates a receiving decision while looking, keep the current view and start the normal window exactly once. Releasing the glance now returns the view towards play at eye level. If the pass goes elsewhere, no slowdown occurs. Both shoulder controls stay available through reception and possession. An offscreen ball cue lets the player find the incoming pass again. Never require a scan button press to unlock a pass or award points for counting glances.

**What the winger knows.** A glance records timestamped visible positions and velocities inside the eye camera with occlusion checks. Do not populate that memory from the whole overhead roster. Stop updating a player when they leave sight. Only assisted mode shows fading last-seen markers for 1.5 simulated seconds. In Standard, aim from memory or select a visible return target during the incoming pass. A queued target survives turning the head. Freeze unseen estimates at the last observation and never redirect to an unseen player's current feet. A teammate who checks their run can leave the ball going into empty space.

| Gesture in a live receiving or possession phase | Intent |
|---|---|
| Tap a visible teammate | Pass to feet with contextual weight and minimal movement compensation. |
| Tap open grass | Deliver to the exact projected pitch point. No receiver lock. |
| Drag from a teammate and release | Highlight their number, then place a target in front, to the side or behind. Lock the intended receiver ID separately from the ground target. |
| Drag from Pass | Aim a ground direction relative to the camera at press. Radial length sets speed from soft to driven. A short dead zone cancels. Preview bearing and power only. |
| Tap Pass | Use the highlighted target at contextual weight. With no target, enter selection and wait for a fresh choice. |

**Prevent accidental passes.** Recognise a field tap on release only. A swipe on grass looks around. A drag starting on a selectable teammate places a pass. Reserve a clear right-edge strip for looking even across a player. When overlapping targets are ambiguous, present numbered choices before committing. Ignore sky taps, glance releases, held movement and UI touches. Before the receiving phase a pitch touch cannot commit an action. Provide tap-to-aim with soft, standard, firm and driven presets as an alternative to dragging. Use a dedicated cancel area for targeted passes.

**Flight and weight.** Estimate contextual speed from observed range, target motion and intended arrival time. Never optimise secretly against hidden opponents. Manual direction and speed override assistance. At the strike use body shape, foot, pressure and passing ability to resolve the outgoing velocity. Run ball travel, drag and swept contacts in the existing domain. No magnetic correction after release. A faster pass can beat an interception yet leave a harder first touch. Grade receiver choice, placement, weight and execution separately.

**Glasswater drill.** No. 8 carries centrally. Before he passes, check the inside shoulder for No. 4. As the ball travels, look again. If No. 4 closes the winger, tap No. 8 for a first-time return into his feet or drag ahead of his continuing run. If No. 4 blocks the return, push down the line. Mirror the pressure and repeat. Ask what changed between the two looks. The 2v1 tests return passes. Use the later winger fixture to test choosing between multiple runners.

| Proposed ticket | Acceptance |
|---|---|
| TL003-B2 • Early scan | Check either shoulder before release while maintaining the same run. Compare pass, ignored run and unreachable ball. Only the first opens a decision if meaningful. |
| TL003-D4 • First-time return | Queue pass in flight, glance away and strike once. Interception clears the queue. An unseen change of run never updates the target. |
| TL003-D5 • Targeting | Feet, grass and lead gestures produce distinct targets. Verify look, cancel, ambiguous targets and both thumb layouts. |
| TL003-E4 • Weight | Replay one lane with soft and firm passes. Measure defender arrival margin and receiver control. Identical intents and seed reproduce the outcome. |
| TL004-G • Review | Replay both scans, observed pressure, selected point and actual ball arrival. Reward the resulting decision independently of the number of scans. |


### Defending and transitions • v0.8

**Scan without possession.** Enable the same voluntary full-speed shoulder checks when opponents have the ball. Look between the carrier, a runner on the blind side and the space towards your own goal. Keep steering during a scan. If a challenge becomes playable, preserve the view and use the same reach and meaningful-choice gates. A nearby opponent alone cannot repeatedly open slow motion.

**On losing possession.** Clear stale attacking intents and require a fresh press for defensive actions. Preserve momentum and show the interception first. Stay at eye level only for an immediate playable contest. Otherwise restore overhead steering. The winger remains controlled throughout. Reverse the logic on regaining the ball and offer a directed first touch or immediate release when feasible.

| Read | Input | Consequence |
|---|---|---|
| Loose touch within reach | Steer to press and tap Tackle to poke the exposed ball | Missed timing leaves a recovery step. A clean poke can still leave a loose ball. |
| Carrier has close control | Hold Jockey and steer laterally | Face the carrier and contain at reduced speed. No automatic tackle. |
| Return pass or outlet is likely | Move into the lane and angle the body | Resolve interception by reach and arrival time. Allow a controlled touch or clearance. |
| Runner breaks behind or press is beaten | Release Jockey and sprint goal-side | Cover the dangerous lane or track the runner without switching player. |

**Simulation and feedback.** Resolve the earliest reachable contact. Distinguish clean ball contact, miss and illegal body contact. Treat foul adjudication as a separate implementation dependency before enabling sliding tackles. Grade delay, closing a lane and forcing a backwards pass independently of winning the ball. Record the pre-action danger and subsequent change. Never award repeated credit for standing still.

**Progression proposals.** Keep jockeying, covering, standing tackles and interceptions available from the beginning. A recovery-run coach challenge or a mentor review can open a trial for a controlled interception into space. A defensive training session or veteran lesson can open a trial for a timed block. Apply the same two-of-three demonstration and shared three-slot loadout. Never grant guaranteed possession.

| Proposed ticket | Acceptance |
|---|---|
| TL003-F5 • Turnover | Intercept the winger’s return. A held Pass never becomes Tackle. Compare pressing an exposed touch with recovering against a controlled touch. Regain play without a camera reset. |
| TL003-F6 • Contain | Mirror the carrier. Jockey, screen the outlet to the keeper and attempt a standing tackle. Verify a miss costs time and a loose ball stays live. |
| TL004-H • Defensive review | Show why a delayed counter can earn credit with zero tackles. Never award a second event for the same blocked lane. |
| Winger drill • Blind-side run | In the larger fixture, scan the second attacker before a pass, choose tracking or screening, and replay the movement from overhead. Do not add runners to the 2v1 drill. |


### Finishing and the next defensive action • v0.9

**Default • choose the shot with the first press.** On a clear chance, tap a point on the visible goal for an immediate standard finish. For more choice use one continuous thumb gesture. Start on Shoot, Curl or Chip, slide to aim and release to strike. No technique menu, charge delay, second confirmation or required foot selection. The standing pass gesture remains available on a teammate or open grass. Keep the team’s existing control layout stable during a touch. The shooting mockup isolates the shot controls for testing.

| Button | When to use it | Physical trade-off |
|---|---|---|
| Shoot | A clear lane or quick first-time strike | Direct travel. A defender on the line can block it. |
| Curl | Bend around a blocker into a visible corner | Inside-foot bend needs a suitable angle and preparation. |
| Chip | Keeper advances and leaves space behind | Lift buys clearance but gives a retreating keeper time. |

**Small movement, large target.** On press, highlight the button and place a hollow reticle at goal centre. Map a small relative thumb movement horizontally across the goal and vertically from grass to crossbar. For a first test, a 9 mm movement from centre reaches a post or the bar. Allow a little overshoot. The finger stays near the control, clear of the view. The initial button owns the gesture even when crossing an adjacent button. Release without moving aims centrally. Slide into a distinct cancel area below the arc to abort. Test sensitivity and handedness on devices. In accessible tap mode, tap the method and then the goal point. No timing penalty for opening a menu.

**Automatic setup.** Estimate power from range, ball speed and method. Infer practical striking foot and spin from ball position and selected technique. Never choose an open corner or read the keeper for the player. First-time is a timing choice. Commit before reception and the next reachable contact becomes the strike. Volley and header presentation can later depend on ball height. When the goal is offscreen, show the bearing cue and let the player look back or finish along the current facing with a directional drag. Never silently turn the avatar.

**Progression.** Shoot is permanent. The other two locations are fixed match shortcuts for learned, equipped shooting techniques from the shared three-slot loadout. Do not surface locked or unequipped moves during a match. Leave unavailable slots vacant. For this prototype allow at most two shooting specialists in the three-slot lineup and show that limit before kickoff. Use a practice preset with both Curl and Chip available to compare all three. A third technique slot could hold Body feint. Keep placement, passing and shielding available without specialist skills.

**Optional precision experiment.** Keep the earlier power ring, explicit foot preference and curve slider in a separate training preset. Lock the intended goal-plane point first, adjust power independently by dragging the Shoot pad, then release. Curve changes requested spin, never the endpoint marker. Offer manual foot selection before committing. Compare this preset only after testing the default. No auto-switch between schemes. Both use the same clock and physics.

**Preparation.** Carry over the receiving foot preference with Auto, L and R available in Precision. Display any extra setup step before commitment. A weak-foot shot now can beat a block that a stronger-foot adjustment invites. Early input queues one strike at the next reachable contact. Before commitment allow cancellation or switching to a pass. After commitment the wind-up is live. A tackle, missed contact or loss of possession can cancel the strike. Never queue a second shot automatically.

**Strike model.** Log desired target, speed fraction, foot, method and spin separately from the actual contact. Resolve balance, stride, ball height, pressure, technique and weak foot at contact. Calculate launch velocity and spin once. Simulate height, gravity, drag, curve, ground bounce and post or crossbar contacts in the fixed-tick domain. Substep or sweep for the earliest contact with feet, bodies, keeper or frame. A goal requires the whole ball across the line between posts under the bar. Stop the phase once. A deflection can still go in. Never pull the ball back towards the reticle.

**Keeper.** Position from angle, distance and visible touches. React to observed plant foot, approach and ball flight with finite reaction time, reach and recovery. Hidden target, power selection and queued action must not enter keeper AI. Compare a keeper who stays home with one who closes space. Catch, parry, miss and loose rebound are distinct outcomes. A catch prompts a recovery run. A parry is still a race.

### Defend the next action

The winger remains controlled. If a block drops to No. 4, read the next touch. A shot that goes in or out ends the current live sequence. The three defensive concepts illustrate a separate live turnover branch.

| Phase | What to read | Controls and consequence |
|---|---|---|
| Contain | No. 4 has close control. Scan the outlet and choose which side to protect. | Hold Jockey and angle the stick to screen inside. Keep sufficient distance to turn. Release and sprint goal-side if beaten. |
| Challenge | The ball separates from the boot. Compare both players' time to reach it. | Tap Tackle for a standing poke. Resolve reach, timing and body contact. A miss costs a recovery step. Incidental blocks depend on actual body position. |
| Regain | Has the ball settled, or can the opponent immediately contest it? | A loose poke stays live. At a playable contact offer Touch, Pass or Clear. Tap Clear for a safety-first clearance towards the near sideline or drag to choose a lane. A held tackle must never trigger a clearance. |

**Interception and emergency defending.** Move into a passing lane early. If there is time, direct the first touch away from pressure and play forward. If a shot is imminent, occupy its line and hold shape. An equipped timed block may extend reach with recovery cost. If beaten, sprint to protect the inside lane and scan for a runner. Use the larger winger drill for defending cutbacks and tracking a second attacker. Defer sliding tackles until foul and disciplinary rules are in place.

**Training and progression.** Keep ordinary placement, first-time strikes, jockeying, screening and standing challenges universal. Use §06 for the curled finish and chip routes. The timed block and controlled interception proposals in §03 use the same shared three technique slots. For the timed block trial, vary real shots and feints. Reward holding shape against a fake. For the interception trial, vary receiver and pressure. Require a safe exit after the regain. Two appropriate responses in three attempts unlock each move. Preserve practice-only retries.

### Playtest 01 • proposed additions

| Ticket | Repeatable check |
|---|---|
| TL003-D6 • Aim | Tap low left. Aim all three techniques high left from the same feed. Cross button boundaries without changing method. In optional training adjust power twice without moving the target. Cancel once. Test overlapping teammate, offscreen aim, mirrored HUD and a held finger across turnover. No unintended pass or shot. |
| TL003-E5 • Strike | Use §06 TL003-E3 for curve. Compare straight and curved flights from one seed. Sweep for blocks and test post, crossbar, partial line crossing, goal and first-time interception. Same tick inputs at 30 and 60 rendering fps give identical outcomes. |
| TL003-E6 • Keeper | Change only hidden target before any visible cue. Keeper states must match until observable evidence differs. Script catch, parry and rebound. |
| TL003-F7 • Regain | Extend F5 and F6. Play close control, exposed touch and failed poke from the same start. Verify no forced possession, no free second tackle and no stale clearance. Test a clean interception released to No. 8. |
| TL004-I • Replay | Show requested versus actual endpoint, shot speed and keeper’s first step. For a turnover show the exposure frame, defender decision and next possession. Score a sound decision separately from execution. |

**Owner test.** Repeat a square pass with the keeper shifting left or right. Test Shoot, Curl and Chip before showing the optional precision controls. Then add a blocker. Ask whether the extra preparation was worth it. Replay an intercepted return with a tight and a loose opposing touch. Ask when the player felt safe to challenge and why. Record accidental inputs, wrong target, lost view, and time from intended action to contact. For the first prototype use the single-gesture arc, a practice-only chip and the three defensive states. Test manual spin and offscreen controls separately before exposing them by default.


**Decision timing in 3D**

**Time.** Start at 15% speed for up to four real seconds. A window ends earlier if the football opportunity expires. At 15%, a pass arriving in 0.3 simulated seconds leaves two real seconds. Camera and input stay responsive. On commitment resume full speed in the next frame. Show at least the initial result before offering another window. Buffer an early input if the next contact is imminent. Timeout continues the current run or attempts a neutral cushion at contact. Never choose the highest rated action automatically.

**Information.** Show a small clock, score and ball direction when off screen. Hide tactical arrows in standard play. Assisted mode shows last seen positions fading over 1.5 simulated seconds, without updating unseen runs. No live radar during 3D play. Offer adjustable field of view, level horizon, reduced motion, high contrast kits, text cues and a practice pause. No forced head rotation or camera shake.

**Chaining.** A new window requires a different phase or materially changed opportunity. A rebound can return to finishing. Losing the ball creates a defensive branch. After four windows offer uninterrupted 2D control with routine actions handled by the simulation until the next possession change to avoid a series of interruptions. A useful decoy run counts even when the pass goes elsewhere.

## 04   How the game judges football

Evaluate feasible actions at commitment using the information available then. Store the evidence before resolving technical randomness. Report four independent measures.

| Measure | Evidence | Example |
|---|---|---|
| Decision | Lane, receiver pressure, expected danger and turnover exposure | Square pass to an open runner |
| Execution | Actual direction, speed and contact relative to intent | Underhit by two metres |
| Tactical contribution | Space created, cover, support and timing | Pulled a marker away from the scorer |
| Outcome | Events following the action | Defender intercepted |

For the first drill, score actions on a 0 to 100 scale using 35% chance creation, 25% retention, 20% forward progress and 20% protection against a counter. Normalise each input to 0–1. Treat options within 8 points of the best as equally strong. Mark uncertainty when a key defender was unseen. Report missed scanning opportunities separately. Use a different rubric for defensive actions, prioritising delay, cover and danger prevented. Coaches review scoring disagreements before tuning weights.

**Example review.** “You saw the fullback before receiving. Your pass beat the first defender but arrived behind the runner. Try aiming into the space ahead.” Replay at eye level, then overhead. Show the last scan, the decision frame and an alternative branch labelled as a possibility. Practice retries leave the career result untouched.

**Off the ball.** Compare the lane available at the start and end of a run. Credit a decoy only when the marker follows and a teammate gains usable space. Record an ignored open run. Do not penalise the player for an AI teammate choosing elsewhere. Cap repeated credit per possession.

## 05   The week between matches

Morning club duties, afternoon personal development, evening social or family time. Travel consumes a slot for distant locations. Show costs and likely fatigue before confirmation. Resolve time, expenses, stat changes and event history together. Rest and a free local activity are always available.

| Choice | Cost | Immediate effect | Longer consequence |
|---|---|---|---|
| Extra finishing | Afternoon, 18 energy | 2 finishing practice points | Coach may recommend a shooting trial |
| Combination session | Afternoon, 12 energy | 2 chemistry with one teammate | Earlier recognition of preferred runs |
| Family dinner | Evening | 3 family bond | Child can share their own goal |
| Film review | Evening, 4 energy | 1 tactical practice point | Unlock a replay challenge |
| Rest | Any free slot | Recover 20 energy | Protect next match readiness |

Start at 80 energy, clamp to 0–100, recover 25 overnight. Below 35 show heavy legs and slower repeated sprints. Below 20 offer recovery or limited minutes. Ten practice points improve the relevant rating by one up to 80. Above 80 require a specific mastery challenge. Repeating the same session in a day halves further practice gains. Technical stats affect contact, physical stats affect movement, composure affects variation under pressure. Scanning assistance never grants knowledge of an unseen defender.

**Sample week.** Monday recovery, Tuesday team shape and partner practice, Wednesday park visit, Thursday tactical review, Friday light training and dinner, Saturday fixture, Sunday rest or street football. A midweek cup game displaces optional sessions and gives advance warning.

**Money.** Use fictional credits. Start with 150 and a weekly academy allowance of 60. A 30 credit travel pass saves a distant travel slot once that week. A 120 credit camera opens home film review. A 500 credit apartment deposit shortens the commute while increasing weekly expenses by 20. Boots and wardrobe change appearance. Provide free club alternatives for essential drills. Preview recurring costs and allow cancellation. No purchased stat boosts.

**People.** Track personal bond, professional trust and tactical chemistry separately from 0–100. A teammate can dislike the protagonist and still make a sensible pass. Chemistry influences anticipation on close calls. Coach trust affects selection. An agent offers routes to clubs, with salary, expected minutes, role, tactical fit, contract duration and exit conditions shown together.

## 06   Encounters and skills

Evaluate events on arrival and at the start of each free slot. Filter by location, day, time, stage, relationship, prior choices and cooldown. Prioritise expiring story events, then personal arcs, then ambient encounters. Resolve ties by seeded draw. Offer one major event per slot. Postpone competing story beats to their next valid time. A declined invitation consumes no money unless explicitly stated.

| Encounter | Conditions | Choice and consequence |
|---|---|---|
| Floodlights | Wednesday evening at Lantern Court, energy at least 35 | Play a tight rondo for 15 energy or observe for a tactical point |
| Last bus | Friday evening at station, away match tomorrow | Help a teammate for 4 trust and lose 8 energy or go home |
| Empty stands | Sunday afternoon at a former family club | Request archive access to learn a parent move or decline publicity |
| A striker stays late | Training ground after three scoreless matches | Practise together for chemistry or preserve energy |
| Rival invitation | A rival club offers a trial | Attend for a new route and face supporter questions or request a private assessment |

Skills change available actions. Two successful rondos unlock a body feint trial. Beat a closing defender twice in three attempts to equip it. A parent can unlock the trial earlier. Everyone must demonstrate the move. Equip three techniques per fixture and swap freely in training. Record mastery and a practice hint for failed trials.

### Technique progression • v0.6

Basic control, angled first touches, pace changes, shielding, ordinary passes and standard shots are available immediately. Specialist moves add a contact method or trajectory. Ratings affect execution. A high rating alone never teaches a move.

**Discover → demonstrate → equip → refine.** Complete either training route or event route to open the same trial. Show a demonstration and three live attempts with changing cues. Pass two of three to learn the technique. A failed trial retains access and gives one specific correction. Use booked training slots for persistent results under §12. Free rehearsal never spends energy or grants unlocks. Provide equivalent accessible inputs for the same football decisions.

These are proposed hooks into existing sessions and stories. Training counts refer to successful booked objectives. Event hooks require the listed activity, not merely opening the event. Missing an event never blocks the training route.

| Technique | Training route | Event or mentor shortcut | Trial success and match use |
|---|---|---|---|
| Body feint | Two shoulder check rondos | Demonstrate the parent's move from Empty stands | Draw a closing defender and retain control beyond them. Touch modifier shows opposite the exit. |
| Drag-back | Two shield and pivot sessions | Lantern Court mentor after Floodlights | Pull away from a committed tackle and exit through a free gate. Requires close control at low speed. |
| Step-over | Three shield and pivot sessions | Play for the court practice | Wrong-foot a containing defender and accelerate beyond. Longer setup than a feint. |
| Curled finish | Two finishing sessions | Bend a shot with the mentor in A striker stays late | Bend around a blocker into the open corner. Shoot modifier trades pace for curve. |
| Chip | Three finishing sessions | Read a rushing keeper in The moving target | Lift over a committed keeper and land under the bar. A deep keeper can gather it. |
| Outside-foot pass | Two weak foot gates sessions | Practise a disguised release at The return fixture | Find a moving receiver around a screened lane. Requires access to the outer boot. |
| Driven cutback | Two partner crossing sessions | Rehearse Agree a delayed cutback | Pick out the delayed runner along the ground. Too early sends the ball behind the target. |
| Disguised first touch | Two receive across body sessions | Study The reverse angle with a mentor | Sell a return pass and take the ball through the opposite gate. Vulnerable to early contact. |

**Three techniques per fixture** across all categories. Show a clip, required stance and downside in the locker room. Allow free swaps during practice. Example winger selection is Body feint, Driven cutback and Curled finish. Base actions stay available. Never require a rare event to complete a match.

**Mastery and family.** Record a successful trial as Learned. After successful use in three distinct competitive fixtures, mark Reliable. After six and a mirrored pressure challenge, mark Mastered and allow a signature clip in the family archive. These proposed milestones unlock recognition and teaching opportunities without automatic success. The child may access an archived trial early and must demonstrate it independently. Save technique ID, discovery sources, trial result, distinct fixture IDs, mastery and loadout per player. Deduplicate event grants, save reloads and replay attempts.

### Implementation order and acceptance

| Proposed ticket | Acceptance |
|---|---|
| TL003-F3 • Carry and shield | Compare short and pushed touches from one seed. Defender wins an exposed touch but cannot reach through the body. No repeated slowdowns. |
| TL003-F4 • Body feint | Test committed and patient defenders. Both observe the same lean until exit. Mirror both flanks. A basic pass remains possible. |
| TL003-E3 • Curled finish | With identical target and origin compare straight versus slower curved flight. Test a blocker, an open corner and an early interception. Resolve swept contacts along the curve. |
| TL004-F • Technique review | Compare baseline and specialist from identical starts. Show defender reaction, contact and result separately. Ask why a move helped or wasted time. |
| TL006-S1 • Event discovery | Grant a trial once via training or event. Missing a story leaves training open. Reload after both routes with no duplicate grant. |
| TL007-S1 • Trial and loadout | One success fails, two pass. Verify free rehearsal, three-slot cap, cancelling selection, fatigue costs and persistence. |
| TL008-S1 • Family teaching | A new player gets trial access only. Verify no inherited mastery, equipped moves or appearance-dependent advantage. |

For Playtest 01 use a temporary practice preset with Body feint, Curled finish and Chip. Toggle each independently. Compare against no equipped techniques. Leave the career calendar and other moves for later tickets.

## 07   Career, clubs and seasons

Start the compact league with eight fictional clubs, home and away, 14 league matches per season. Award 3 points for a win, 1 for a draw. Break ties by goal difference, goals scored, then a playoff for a contested title. Add a knockout cup after the league works. Simulate remote fixtures from strength, availability, tactical matchups and a seeded chance model. One calendar drives every career.

Every four fixtures review selection using 35% role fulfilment, 25% recent form, 20% readiness and 20% coach trust. Display the two biggest reasons. Give reserves a training route back into the squad. At midseason and season end compare transfers, renewals, loans and staying. A star at a small club may get better development through minutes than a reserve at a wealthy club.

### Club identity guide

Build familiarity from football economics, city history, supporter expectations and tactical habits. Mix influences. Give each club an independent name, geometry, palette, ground and supporter ritual. No real badges, initials derived from a real team, sponsor marks, player likenesses or copied kit layouts. These names are provisional and need clearance before publication.

| Club | Culture and match behaviour | Original visual direction | Story hook |
|---|---|---|---|
| Glasswater Assembly | Wealthy canal city, patient triangles and cutbacks | Jade and apricot, stepped glass panes | Fans demand academy minutes |
| Kilnbridge Works | Industrial district, relentless press and fast restarts | Copper and ink, three kiln vents | Veterans resist a new coach |
| Tidevault Athletic | Harbour academy, wide rotations and late runners | Plum and seafoam, folded tide chart | Sell the captain or fund expansion |
| Highmere Accord | Capital institution, expensive creators and roaming forwards | Aubergine and gold, open arch | A record signing takes your role |
| Saltfen Rovers | Coastal underdog, compact block and long outlets | Ochre and petrol, leaning reed | A cup run saves the youth pitch |
| Orchard Row | Community ownership, overlapping backs and quick switches | Coral and pine, offset seed pair | Members vote on ground relocation |
| Vesper Foundry | Rail district, second balls and set plays | Periwinkle and charcoal, split wheel | The derby divides a family |
| Cloudstep Union | Hill town, defensive traps and vertical counters | Raspberry and sand, contour loops | A former rival becomes head coach |

Derbies pair Glasswater with Kilnbridge and Orchard with Vesper. Give supporters specific memories of transfers, finals and acts of loyalty. At season rollover replace retirees, promote prospects and update budgets. Separate enduring club values from a coach's tactics. A new coach can turn a familiar fixture into a different problem. Keep club IDs stable across centuries.

## 08   Succession and family memory

**Continuity rule.** Every retirement offers a playable child. Introduce a family planning screen during the adult career with biological or adopted child paths and an option to defer personal scenes. Both paths use identical progression rules. If retirement happens before a successor exists, offer an epilogue to establish a family and advance the world to the child's academy year. Never force a romance storyline.

| Child's stage at retirement | Resolution |
|---|---|
| Under 16 | Simulate missing seasons, show a yearly digest and enter at 16 |
| 16 to 18 | Start with a trial in the current season |
| Already a professional | Take over existing age, contract and form with an optional youth flashback |
| Several eligible children | Preview ambitions, choose one, keep siblings as independent people |
| No eligible successor | Offer a family epilogue and a future academy start, or archive the save |

Before changing control, show the year, any time jump, retained memories, new pressures and lost benefits. Save a separate checkpoint. Commit the handover once. The retired parent can mentor, scout, coach or step away. Age all relatives and retire active mentorship when unavailable. Preserve letters, records and film after the person leaves the simulation.

### Parent effects with limits

| Parent history | Child opportunity | Complication or escape |
|---|---|---|
| Club icon | Invitation to a trial | Higher attention at that club, choose an independent trial elsewhere |
| Trusted teammate | One introduction to a former colleague | Contact might have moved or retired, offer recorded advice instead |
| Technical specialist | Early access to one signature drill | Must pass the same mastery test |
| Controversial transfer | Rival fans remember the family | Earn trust through community appearances or play elsewhere |
| Strong family bond | Choose a private mentoring session | Scheduling competes with team training |
| Missed family commitments | Optional reconciliation storyline | Independent mentor is available immediately |
| Wealthy parent | One subsidised service worth at most 120 credits | Expires after the first season |
| Unfulfilled ambition | Optional quest to win a missed trophy | Child can choose an entirely new goal |

**Balance.** Generate fresh attributes from age, role and seed, independently of parent ratings. Pick one football opportunity and one social or material benefit. At most one active family pressure. No inherited starting place, skill mastery, bank balance or permanent attribute multiplier. Only the immediate parent can grant active perks. Earlier generations supply stories, records and optional challenges. Unused benefits expire after season one. An independent route removes both perks and pressure while retaining the archive.

**Pressure.** Initial attention equals half the parent's 0–100 local fame rounded down, capped at 40. Add 10 for accepting the famous shirt, subtract 15 for a private trial, clamp to 0–50. At 30 offer a media choice. At 45 trigger a conversation about expectations. Reduce by 5 after each completed fixture. Affect dialogue and goals only. Do not change contact accuracy or decision scores.

### Three generations in one world

1. **Ira, winger.** Leaves Glasswater for Kilnbridge, wins a cup and reconciles with a former teammate. Records the final assist.
2. **Ren, holding midfielder.** Declines the famous shirt. A former teammate invites Ren to Tidevault. Ren studies how the winger created space and learns to recognise that run from midfield. A season later the old invitation expires.
3. **Sol, goalkeeper.** Faces a Glasswater side coached by Ren's former captain. Ira's assist survives in the archive. Sol can attempt a keeper's version of the play, defending the cutback. Only Ren supplies current benefits.

**Persistence budget.** Preserve family summaries, honours, club records and the chosen heirloom moment per career. Keep detailed replay inputs for the current season and pin selected clips as compact snapshots with playback versions. Roll up unrelated retired characters into historical records. Test 100 handovers for duplicate IDs, impossible dates, missing references and stacking bonuses.

## 09   Screens and player feedback

Home shows next fixture, available energy, today's commitments and one pending relationship. The map previews opening hours and travel. The locker room shows role and coach objective. Select Edit appearance from the player card or locker room between fixtures. The match keeps the centre clear. Review offers one useful clip first. A season ledger links the contract, club history and household. The family archive lets players follow a shirt number, rivalry, goal or technique across generations.

Allow quick save between slots and automatic saves before fixtures and succession. Practice retries are separate from career outcomes. Explain every lasting change on the results screen. Let comparisons, press scenes and timed decisions be disabled independently.

## 10   Acceptance and playtesting

| Gate | Pass condition |
|---|---|
| Reading play | Mirror the defender's approach and observe a different sensible first touch |
| Consequence | A good pass can fail without losing decision credit |
| Flow | A run, touch, release and recovery play continuously with position, time and possession preserved through both view changes |
| Proximity | A reachable pass triggers once. An unreachable pass and a nearby ball with no choice trigger zero times |
| Movement | From the same start, holding width and cutting inside create different passing lanes |
| Fairness | A held movement touch never selects a 3D action. Turning off timed decisions preserves the same options |
| Replay | Identical seed and inputs produce the same result with rendering enabled or disabled |
| Agency | A player who never receives the pass can earn positive tactical credit |
| Identity | The same starting geometry produces recognisably different behaviour under two club policies |
| Customisation | Create a player, change their look and reload. The new look persists in the next match while the archived debut retains the original look |
| Legacy | A child's trial reflects the parent's career and permits an independent route |
| Continuity | Reloading before and after retirement never duplicates a benefit or season |

First test with five football fans and a coach. Run two unseen mirrored drills without arrows. Ask where pressure came from, which lane opened and why. Record confusion, unwanted slowdowns and camera discomfort. Target four of five explaining the changed cue and three requesting another try. Treat these as prototype gates, not statistical evidence. Test a new layout after coaching to distinguish understanding from memorisation.

**Production order.** Build one readable sequence, then mirrored variants, then the two generation opening. Expand the city and league only after those pass. Defer multiplayer, photoreal crowds, voice generation, external accounts and large scale content until the core is enjoyable.

## 11   Event collection, secrets and mutually exclusive routes

**Design commitment.** Let a player finish every available story in one career and still have something genuinely different to discover as their child. A decision can close a door permanently for this footballer. The journal explains the trade before commitment without revealing the hidden ending.

### Two completion meters

* Career stories count resolved milestones on the chosen path. Each launch arc has five milestones, including one slot shared by two alternatives. Eight arcs give 40 slots. Completing either branch fills the slot once. The unchosen branch never counts against this career. A permanently missed required milestone stays visible as missed. Show a recovery opportunity before it expires.
* Family collection counts every distinct authored event ID ever completed in the lineage, including both sides of choices, once each. The first catalogue has 48 entries. Completing all eight routes once gives 40/40 career and 40/48 family, or 83.3%. A child who takes all opposite routes can reach 48/48. The family record only follows committed saves. Do not merge abandoned reloads.
* Seen, offered, declined and failed attempts grant zero until a story resolution is recorded. An authored loss ending counts as resolved. Repeatable training and random flavour scenes contribute to neither denominator. Use integer counts as truth, display one decimal, reserve 100% for exact completion. Show an empty catalogue as unavailable.
* Freeze the catalogue version per career. New packs get their own meters. Retired content keeps its archived credit and a migration map. Publish a separate total for each edition so updates cannot erase an earned badge.

### Example journal after the first branch

| Entry | State | Hint |
|---|---|---|
| Floodlights | Complete | You joined the night game |
| The return fixture | Complete | The organiser trusted you with a place |
| Play for the court | Complete | You chose your local team |
| Attend the showcase | Closed this career | Same evening as the court final |
| The Monday review | Available | Return to the training ground |
| Final touch | Hidden | Resolve the review first |

This arc shows 3/5 career and 3/6 family. The global meters show 3/40 and 3/48 if nothing else has occurred. Show the branch pair on a single row in compact mode. Allow a spoiler toggle for explanations.

### Consistency rules

Every event has stable identity, location, time, prerequisites, exclusions and an effect. A completed event can suppress a later story even outside its own arc. Example: a public interview closes a private archive visit. In that case the public screening remains available and occupies the same milestone. A private visit also blocks a later exclusive disclosure. Never let an order of play strand both alternatives.

At offer time and again on commit, check the active career, current slot and all prerequisites. When two invitations conflict, preview which will close. Confirm once, apply effects, close incompatible entries and record collection progress in a single save transaction. Expired offers cannot award effects. Preserve the causal event ID for “Why locked?” and distinguish temporary locks from permanent exclusions.

Use character scope for collectible exclusions, season scope for repeatable competitions and family scope for historical facts. A family fact may alter dialogue or unlock an equivalent encounter. Never make a required family collectible permanently unreachable across all descendants. Practice, flashback and replay mode are read only.

### Keeping events rich

The starter catalogue contains eight connected storylines with different football, social and family stakes. Each has an invitation, complication, exclusive choice, consequence and playable test. Vary the featured teammate, venue, previous score, role and coach. Reuse a real recorded match incident in the review. Past choices should change who appears, what they ask and which drill follows. Surface a callback within two fixtures and another at the child's trial.

Reveal a location hint after two eligible missed visits. Rotate recurring invitations weekly and reserve a catch up week before planned retirement. Where a character has left the world, substitute their letter or successor. Show a pre-retirement summary of remaining stories and allow the player to delay voluntary retirement. The small catalogue is a design and data prototype. Full dialogue, bespoke animations and final balancing remain production work.

## 12   Training, development and recovery

The player is preparing for a particular match. Show the coach's expected role, next opponent, days left, likely minutes, energy and the opportunity cost of an extra session. Give one suggested plan and let the player replace any optional block. All physiology and progression numbers are fictional game balancing values.

### Player card

| Group | Persistent ratings, 1 to 99 | Where the difference appears |
|---|---|---|
| Technique | First touch, short pass, long pass, crossing, finishing, dribbling, tackling, heading, weak foot | Touch distance, pass weight, precision and available contact animations |
| Movement | Acceleration, speed, agility, balance, strength, stamina | Separation over five metres, turning radius, shielding and repeat sprint cost |
| Reading play | Anticipation, positioning, scanning, composure, communication | Assisted memory, off camera movement, coordination and contact consistency |
| Goalkeeping | Handling, reflexes, distribution, positioning in goal | Catch versus parry, reaction animation, release accuracy and angles |
| Temporary state | Energy, muscle fatigue, confidence, morale, sharpness, all 0 to 100 | Readiness, response to pressure, dialogue and match rhythm |
| Availability | Ready, managed minutes, unavailable, return session | Selection limits and permitted sessions |

Keep base rating, equipment, temporary modifiers and match outcome separate in the UI. A tired 75 rated winger still owns 75 acceleration. Show the effective value and its cause. Do not reduce human input speed, hide an obvious teammate or randomly ignore the chosen action.

### Training ground

The drill offers a demonstration, three attempts, one clip and a choice to repeat in practice or spend a calendar slot. At most one paid progression result per booked slot. A practice retry is free with no persistent effects. Simulate routine training at base gain. Manual play can earn one extra practice point for meeting the objective. Return the same maximum bonus through a weekly accessible coach challenge for players who prefer simulation.

| Session | Energy cost | Fatigue change | Base gain | Manual objective |
|---|---:|---:|---|---|
| Shoulder check rondo | 10 | +5 | Scanning 2 | Find the free exit in two of three changing layouts |
| Receive across body | 12 | +6 | First touch 2 | Escape pressure with the first touch twice |
| Partner crossing | 12 | +6 | Crossing 1, chemistry 2 | Hit two moving targets at different depths |
| Finishing | 18 | +10 | Finishing 2 | Recognise when the keeper leaves a corner open |
| Weak foot gates | 12 | +5 | Weak foot 2 | Complete two passes through the correct moving gate |
| Recovery run drill | 16 | +9 | Positioning 2 | Get goal side of a late runner twice |
| Short sprints | 22 | +16 | Acceleration 2 | Time three runs without going early |
| Shield and pivot | 16 | +10 | Balance 2 | Protect, scan and exit on the open side |
| Keeper distribution | 10 | +4 | Distribution 2 | Choose a safe throw or long release against a press |
| Film review | 4 | 0 | Anticipation 1 | Predict the next runner before revealing the clip |
| Active recovery | Gain 12 | −18 | No rating gain | Optional untimed walkthrough |
| Full rest | Gain 20 | −12 | No rating gain | Skip to next slot |

For each rating store practice points in half point units. Apply the same day repeat multiplier of 0.5 after the bonus. At 10 points raise a rating below 80 and carry the remainder. From 80 onward require 10 points and one new mastery result per level. At 99 stop accepting points and suggest a different focus. Skill trials unlock techniques separately. Match actions contribute at most two practice points per fixture, credited to distinct demonstrated skills. No reward for farming touches.

### Recovery calculation and selection

At slot end apply costs and clamp each state. Reject paid sessions when energy cannot cover the cost. Block intensive sessions costing 16 or more when fatigue is at least 70. A fixture costs one energy per two minutes played, rounded up, and one fatigue per three minutes rounded up. Add up to 10 extra fatigue for repeated sprints. Overnight add 25 energy and remove 15 fatigue. Late events explicitly replace that with 15 and 8. Advance the date once, clear daily repetition counters and consume the late flag.

Readiness is rounded half up from 0.60 × energy + 0.25 × (100 − fatigue) + 0.15 × sharpness. At 75 or more allow normal selection, 55–74 recommend up to 60 minutes, below 55 recommend up to 30. An unavailable status overrides this score. At energy below 35 apply a 10% repeat sprint penalty. At fatigue 70 or more reduce effective acceleration by 5%. Apply each once from base. No permanent rating loss from one tiring day.

**Worked decision.** Friday evening starts at energy 56, fatigue 48, sharpness 80. Extra finishing then sleep gives 63, 43, 80 and readiness 64. Active recovery then sleep gives 93, 15, 80 and readiness 89. Present both forecasts before the choice. The player can chase a finishing milestone at the cost of likely minutes.

**Sharpness and mood.** Start sharpness at 70. Add 4 after a team drill and 6 for playing at least 30 minutes, once each day. Lose 3 per inactive day after two inactive days. Recovery sessions preserve the inactivity count without advancing it. Successful personal goals add 3 confidence, a failed objective removes 2. Team wins add 2 morale and broken promises remove 4. Move confidence and morale one point toward 50 each weekly rollover. Use confidence for commentary and assisted composure cues, morale for conversations. Neither changes the recorded quality of a choice.

**Setbacks.** A scripted knock in the first slice sets unavailable for two calendar days. Permit rest, social activity and film review. On expiry require a return session, then cap the next appearance at 30 minutes. Restore normal availability after that appearance or an equivalent reserve drill. During forced absence extend expiring personal trials and exempt missed selection reviews. Later tune injury frequency against fun and downtime. Provide a reduced setbacks setting.

**Age and legacy.** For a first balance pass, academy players receive one bonus focus point per week, senior players gain access to leadership sessions and veterans can turn one match clip into a family lesson per season. At season end after age 32 reduce one of speed or acceleration by one, with a floor of 45 for this rule. Show the change in advance and offer a role conversion trial. Children inherit training stories and drill access only. Reset fatigue, recovery state, skill progress and daily limits with each new player.


## 13   First playable match and production sequence

**First test · 87th minute, 1–1.** A teammate carries centrally on a two against one break. Steer the winger wide to stretch the defender or cut inside to arrive closer to goal. If the defender follows the winger, the carrier may finish alone. Award credit for opening the lane and stay in 2D. If the defender closes the carrier, a square pass can trigger a 3D moment. Look up and read the keeper before committing.

| Choice | What to read | What can happen next |
|---|---|---|
| Shoot | Keeper position, shooting angle and pressure | Goal, save, block, miss or rebound |
| Return the pass | Runner timing and defender's reach | Open finish, interception or retained possession |
| Dribble | Defender momentum and space beyond | Better angle, forced wide or loss of possession |

Mirror the defender's starting side and change the keeper's movement. Record the run, available options, choice, execution and result separately. Ask players why the view changed and where they expected to regain control. Compare against automatic movement with the same starting conditions. Keep manual movement as the default only if players can explain how their run changed the chance and still read pressure in 3D.

| Stage | Deliverable | Exit check |
|---|---|---|
| Foundation | Headless C# replay and Android and iOS test builds | Same inputs reproduce the same match state |
| First playable | Two against one with both camera transitions | Pass the movement, proximity and flow checks in §10 |
| Winger drill | Existing five against four plus keeper fixture, mirrored pressure and recovery | Pass the reading and agency checks |
| Family opening | Parent's last fixture, memory and child's trial | Pass legacy and continuity checks |
| Full match | Simulated 90 minutes, highlights, ratings and automatic saves | Interrupt and resume without duplicating a decision |
| Career | Training, selection, relationships, clubs, seasons and succession | Validate recovery, event routes and save migration |

**Scenario priorities.** Reuse the first break for one-on-ones, through balls and shooting chances. Add a penalty as the first restart. Next test crosses, free kicks, interceptions and celebrations. Defer crowded corners, walkouts and trophy scenes. Vary geometry, timing, pressure and player attributes before adding cosmetic variations.

## 14   Mobile production decisions

| Area | Working implementation |
|---|---|
| Engine | Unity 6.7 LTS, pin the tested patch. Universal 3D project with URP. One mobile codebase |
| Simulation | Pure C# assemblies for world, career, match and decision rules. Fixed ticks, stable IDs, seeded randomness and replayable inputs. No Unity types in the domain |
| Presentation | UI Toolkit and USS for career screens, top-down pitch for movement, Input System for touch, Cinemachine for cameras, Animator and Timeline for short sequences |
| Content | ScriptableObjects for authored settings, JSON for portable fixtures, Addressables for reusable models and scenarios. Preload before kick-off and release after the fixture |
| Persistence | Local SQLite career saves with versioned migrations. Save the event ID, tick, pending choice, random state and committed result on suspension. Resume a pending choice or replay its recorded consequence once |
| Delivery | GitHub, Git LFS, tracked Unity metadata, assembly definitions, NUnit and Unity Test Framework. Automate replay, rules, save and mobile build checks |
| Devices | Apple Silicon development, Unity Hub Android modules and iOS support, Xcode for device builds. Start with Android, verify iOS in the first milestone |

**Performance targets to measure.** Aim for 30 fps in menus and the tactical view, up to 60 fps during interactive moments and a 30 fps battery option. Keep simulation timing independent of frame rate. Test small screens, a mid-range Android phone and an iPhone. Profile memory, heat and transition delays across a full match. Android 10 and iOS 16 are provisional minimums pending device testing.

**Scope.** The 3D scene displays the players relevant to each decision. Continuous 3D match rendering, a second physics-based result calculation, multiplayer and mandatory online accounts are outside the first release plan. Cloud saves can follow offline reliability.

**Revision note.** This mobile baseline supersedes the desktop-first platform and controls in version 0.1. The original winger fixture remains a regression test. The separate project kit's engineering brief and backlog still describe the earlier desktop camera sequence. Apply this mobile sequence when revising those implementation tickets.


## 15   Create your footballer

**Player choice.** Players can customise their own footballer at career creation and at every generational handover. The academy winger is a playable starting preset. A concept artist’s version of the character is one possible look.

### First visit on mobile

1. **Choose a starting look.** Start from a preset, randomise a new face or use a family resemblance when a parent is available. Quick start accepts the preview in one tap. The opening fixture can still begin immediately with the veteran preset.
2. **Make it yours.** Tap a category below the live 3D preview. Swipe the model to turn it, switch between face and full body, and compare kit and everyday clothing. Label colour swatches in text. Offer undo, reset and cancel before saving.
3. **Define the footballer.** Enter a display name and shirt name. Choose a preferred foot, available position and personal ambition separately from appearance. Explain the winger restriction in the first trial. Preview the shirt number subject to club availability.
4. **Confirm.** Show a player card and a match preview before saving. Carry the same identity into the academy trial, conversations, match highlights and family archive.

### Proposed scope

| Category | First playable creator | Later expansion |
|---|---|---|
| Face | Face presets, skin tone and eye colour | Eyes, jaw, cheeks, nose, freckles and complexion |
| Hair | Style, texture and colour | Facial hair and additional age variations |
| Physique | Age-appropriate build presets | Height and proportion sliders after animation testing |
| Match gear | Boots, sock length and wrist tape in club colours | Undershirts, accessories and celebrations |
| Everyday look | Casual outfit presets | Separate training, formal and leisure wardrobes |

**Editing during a career.** Between fixtures, reopen appearance settings for free. Preview changes on a temporary copy. Save updates the active player and future scenes. Cancel restores the last saved look. Club selection determines the official kit. Cosmetic edits never reroll attributes, change reach or speed, unlock techniques or alter the preferred foot.

**Growing older.** Preserve recognisable facial features as the academy player becomes a senior, veteran and retired parent. Age affects the underlying model. Keep player-selected styling wherever compatible. Record appearance at the time of each archived clip so a later haircut or age change cannot rewrite the debut.

**Family resemblance is optional.** Suggest a mix of visible traits such as eye shape, hair texture and face shape. Let players keep, change or replace every suggestion. A completely different look carries exactly the same family history, opportunities and pressures. Editing a child leaves the parent unchanged.

**Implementation and checks.** Store a versioned appearance record with stable identifiers for each player and snapshots for archived moments. Share rig and clothing slots across compatible models. On the 2D pitch, retain an accessible marker and shirt number even when teammates look similar. Test switching to 3D, saving offline, cancelling edits, ageing and succession. With identical match inputs and seed, changing cosmetic options must leave football results unchanged.

**Confirmed art direction · 25 December 2026.** Option B, cel shading. Use expressive illustrated portraits and matching stylised 3D players with clear silhouettes and distinct light and shadow bands. Keep the teal No. 7 as a reference preset. Preserve customisation and family resemblance. Check faces, team contrast and ball visibility at phone size in both views. The prototype palette and static models remain provisional.


## 16   How teammates read the game

**Player promise.** A well-timed run matters even when the ball goes elsewhere. A good passer usually rewards a clear opening. After a surprising decision, the replay must show what the passer knew, what they could do and what changed. Use the same rules for an AI winger and the human winger. Never feed a hidden user flag into teammate choice.

### The first minute to build

At 87:12 Glasswater No. 8 receives facing goal. You are No. 7 wide right. Look inside before deciding. If No. 4 closes the carrier, bend your run to stay behind the ball until release, then attack the space beyond. If No. 4 follows you wide, stay wide for another stride. The best contribution may be keeping that defender away from No. 8. If No. 4 delays between you, slow down and offer a square ball instead of outrunning the play.

Play the same break with the same runner and a different passer. A scanning midfielder may release first time. A hurried carrier might need a settling touch and miss the opening. A familiar partner might put the ball into your stride earlier. None can pass through a defender by virtue of their rating. Show one replay clip that makes the difference visible.

### One decision, three records

| Record | Can read | Cannot do |
|---|---|---|
| Match state | Positions, legal contacts, body geometry, referee state, current ball flight | Share hidden targets, future movement or unseen opponents with the chooser |
| Individual view | Observations, last sightings, audible calls, rehearsed patterns, public clock, instructions and own capabilities | Query hidden coordinates to evaluate a receiver or interception |
| Coach review | Frozen choice evidence and a separate retrospective view of the real opportunity | Change a decision grade after a goal, save, missed pass or turnover |

Use deterministic football rules for live decisions. Replays and coaching copy read stored reason codes. No online service is required. Keep the domain at 60 ticks per simulated second. Slow motion changes real time only. Each actor reads the previous snapshot. Update contacts and motion every tick. Reconsider a plan every six ticks, and immediately on a new touch, material lane change, turnover or fresh call. Immediate review does not erase physical reaction or preparation time.

### Seeing a run

1. **Look before the pass arrives.** Schedule looks while the ball travels to the carrier and on settled touches. Alternate likely targets, nearest danger and the far side. Pressure shortens safe glances. Use facing, head orientation, distance and occlusion in the simulation even with rendering off. A camera cut never grants vision.
2. **Keep a short memory.** Store observed ID, location, velocity, facing and last seen tick. Discard at age 90 ticks. Extrapolate observed movement for at most 30 ticks, then hold that estimate while uncertainty grows. A new look replaces it. A hidden stop or sprint cannot change the plan before fresh evidence. A blind pass can target remembered ground. It cannot home in on a player.
3. **Recognise intent.** Compare successive sightings for separation, lane, body opening, checking towards the ball or crossing a marker's shoulder. A stationary wide player can still be an outlet. Predict feet and one or two reachable lead points. A run can be recognised yet unavailable.
4. **Estimate the window.** For each target compare the passer’s earliest strike with the receiver's reachable path, defender interception and predicted offside at release. Include the incoming ball, settle time, turn, available foot and wind-up. Predict from observations. The referee uses actual positions at the relevant touch. Recheck before committing. An unseen defender can still intervene.
5. **Choose once.** Compare releasing, taking a preparation touch, carrying, holding, shooting and recycling. Keep a safe current plan until a materially better option opens. Break it immediately if it becomes infeasible. Once the strike starts, allow real disruption but never retarget a moving ball.
6. **Move again.** After passing, support, overlap, protect the centre or run beyond according to the space left by the receiver. On loss of possession the nearest suitable player pressures, the next covers and the far side narrows. Do not send every player to the ball.

### What attributes actually change

Use the existing §12 ratings. For AI only, let r = (rating − 1) / 98. Round proposed time budgets to whole ticks. Schedule from the last observation or action. Do not reroll the same choice every frame.

| Input | Starting behaviour to tune | Guardrail |
|---|---|---|
| Scanning | Plan a new optional head check every 54 − 30r ticks when safe. A forward-facing player continues to see the current field. | Poor scanning misses a blind-side run, never a permanently visible open player by random deletion. |
| Anticipation | New run recognition takes 18 − 12r ticks after a credible cue. Forecast likely movement into an observable gap. | No forecast from an unseen destination or future input. |
| First touch, agility, balance | Use actual settle and turn time to decide whether one-touch contact is feasible. | A body facing the wrong way costs time even for a playmaker. |
| Short pass, long pass, crossing, weak foot | Estimate reach and controllable pass weight for each technique. Apply execution variation only after commitment. | A technically poor pass can follow an excellent read. Never roll a second generic failure. |
| Composure | Under close pressure add up to 12 × (1 − r) preparation ticks when a settling action is needed. | Do not also invent a second panic penalty for this same delay. |
| Communication | A clear request directs the next safe look and identifies a preferred delivery. | Calls cannot change visibility, offside, reach or ball speed. |
| Positioning and anticipation | Predict cover, where the next pass will go and whether to hold width or attack a gap. | Defenders react to observable cues only. |
| Readiness and fatigue | Use §12 effective movement once. A late arrival changes the real passing window. | No hidden comeback bonus or artificial losing streak. |

For now, vision means scanning plus interpretation. Decision-making means evaluating known options under time pressure. Neither needs another permanent rating. Human-controlled players choose for themselves, including with academy attributes.

### Choosing the pass

Generate only plausible contacts. For the first ground pass predict where the runner can meet the ball at the expected strike plus flight time. Recalculate travel once after updating the target. Sample the lane every 0.5 m, including endpoints. Start with 15 m/s ball speed, 6 m/s defender speed and 0.2 s reaction for the reference test. For each sample use defender time to reachable contact minus ball arrival time, on the same time origin including preparation. The smallest value is the margin. Include current motion in the live version. A negative estimate signals risk, not a scripted interception. Distinguish a clear lane from a receiver who will immediately be tackled. If no defender was observed, mark uncertainty rather than claiming safety.

Use §04's base score for attack. Estimate each input over the next attacking action on a 0–1 scale. These are design estimates, not measured probabilities.

| Input | Low anchor | High anchor |
|---|---|---|
| Chance creation C | No next action towards goal | Clear finish or service to a free player in finishing range |
| Retention R | Opponent favoured to reach first | Comfortable controlled contact. For a shot use likelihood of retaining the attack after a non-goal, including a rebound. |
| Progress P | Trapped or forced away from play | Breaks last line or produces an immediate strike |
| Counter protection B | Loss exposes an unprotected central route | Cover behind play or opponent unable to counter directly |

Base = 35C + 25R + 20P + 20B. Use fixed-point values internally. For the slice author representative snapshots against these anchors, then interpolate using goal aperture, arrival margins, receiver pressure, lines beaten and cover. Record the component values. Calibrate shots against passes so recycling cannot systematically beat an open goal. Outside attack, use the phase-specific objectives in §17. Do not reuse an attacking score to judge a clearance.

**Clear-choice rule.** If the best feasible known action leads the runner-up by more than 8, take it. Otherwise retain only actions within 8 of the best. Apply the bounded preferences below only within this group. If the previous intention still ties within 2 adjusted points, keep it. Otherwise prefer less setup time on exact ties, then stable action and target IDs. Never let inertia preserve an unsafe plan. Freeze the grade using unadjusted evidence. The grade treats alternatives within 8 as equally sound.

**Scoring calibration.** For an immediately reachable uncontested finish against an exposed goal, assign chance and progress near 1. For safe recycling with no forward advantage, keep chance and progress near 0. If a shot is blocked before it can leave the foot, exclude that setup or rate the block risk before selection. Keep attempted clearances under a defensive rubric of 40% immediate danger removed, 25% cover kept, 20% delay gained and 15% quality of exit. Grade the choice from expected evidence, then record what actually happened separately.

### Personality without arbitrary mistakes

Give each player three continuous tendencies between −1 and +1. Use the action tags below, with opposite tags for the other end of the axis and zero for unrelated actions. Each tendency contributes up to two points. Clamp their combined effect to ±4. Club pattern and current instruction together add at most ±2. A credible call can add 1 to its matching option once. No extra chemistry points in this score.

| Axis | Negative end | Positive end | What the user should notice |
|---|---|---|---|
| Risk appetite | Secure feet or recycle | Pass through a narrow opening | Two equally useful lanes produce different choices. |
| Tempo | Draw the opponent before releasing | Play early before the line resets | An early passer rewards a run when both options are viable. |
| Initiative | Combine and move again | Carry or finish personally | A confident dribbler attacks isolated defenders but still squares an obvious tap-in. |

Personality influences close calls. Keep friendships, dressing-room disputes and coach trust out of receiver ranking. Persist tendencies across transfers. A new tactical role changes responsibilities. Never force a poor pass to serve a story beat.

**Three practice profiles.** Start with scanning, anticipation, composure and short pass at 75 for all three so only personality changes. In risk, tempo, initiative order use early creator (+0.5, +1, −1), patient carrier (0, −1, +1) and secure connector (−1, 0, −1). For the close example tag the lead pass (+1, +1, −1) and carry (0, −1, +1). With no other modifiers, the creator favours the lead, the carrier favours carrying. To isolate vision, hold tendencies fixed and vary scanning alone.

### Chemistry is shared timing

Use stable player pairs with a shared 0–100 chemistry value and directional familiarity for patterns such as No. 8 releasing No. 7 down the line. Start an unfamiliar pair at 20. Track pattern repetitions separately for each direction. A booked combination session grants the existing +2 once and one chosen rehearsal. A fixture grants +1 at most once for a coordinated action, including a timed run held because the lane closed. Credit matching movement and recognition, not just completions. Count at most one rehearsal per pattern per fixture. Free retries and duplicate saves add nothing.

For an observed, rehearsed cue only, reduce recognition time by round(6 × chemistry / 100 × min(1, rehearsals / 3)) ticks, with a floor of 3. Require matching movement, a familiar role pairing and a recent sighting. If the runner changes direction, discard the pattern prediction on seeing the change. Chemistry never increases ball accuracy or discloses hidden movement. Retain the pair record after transfer but require a fresh rehearsal after a role change. A successor has a new identity. A parent's connection can introduce the pair, never transfer their timing.

**Example.** Recognition normally costs 12 ticks. At chemistry 80 after three rehearsals it costs 7. If an outlet closes after 10 ticks and contact needs two more ticks, this pair can release in 9. An unfamiliar pairing needs 14. Both can see the same winger and make rational decisions. Log the actual timing difference before using a chemistry explanation.

### Communication

Tap Call to request the most natural option. Hold for Feet, Through or Return. Return appears after passing. Signal teammate ID, request and tick. Queue one request per caller. Replace rather than stack repeated requests, with a proposed 60-tick cooldown and 90-tick expiry. A call from behind supplies a bearing, not a target coordinate. If pressure prevents a glance, let it expire. Later add Man on and Cover after testing the three core requests.

### Three worked choices

These hand-authored numbers test the ranking rule. They are not outputs of the match simulation. Values are C, R, P, B.

| Cue | Pass | Alternative | Expected behaviour |
|---|---|---|---|
| Defender closes No. 8 | Square to No. 7 (0.90, 0.90, 0.85, 0.70) = 85 | Carry (0.45, 0.50, 0.40, 0.45) = 45.25 | Pass even with low chemistry and a direct carrier. |
| Defender follows No. 7 | Force pass (0.25, 0.30, 0.40, 0.40) = 32.25 | Shoot (0.95, 0.30, 1.00, 0.85) = 77.75 | Shoot. Credit the winger if the marker movement opened the lane. |
| Defender delays | Early lead (0.75, 0.70, 0.75, 0.65) = 71.75 | Carry (0.70, 0.80, 0.65, 0.70) = 71.50 | Both are sound. An early passer and a patient dribbler may differ. |

### Why a pass never came

Log one record per opportunity. Include possession, runner, passer, start and end tick, last observation, recognised tick, expected strike, lane margin, target, eligible options, component scores, chosen action, reason and eventual contact. Keep an observation trace in debug builds. Show one plain-language explanation at a stoppage, with an optional replay at the last useful moment.

| Classification | Evidence | Example feedback |
|---|---|---|
| Unseen | No usable sighting before the window closed | “You got free behind No. 4. No. 8 was looking down the other side.” |
| Seen too late | Observed but preparation ended after the window | “The lane closed while No. 8 was turning.” |
| Recognised but covered | Receiver open, route screened or receiver offside at expected release | “You escaped your marker. Their midfielder still covered the pass.” |
| Better option | Another action led by more than 8 | “Your run took No. 4 wide and opened the shot.” |
| Comparable choice | Within 8, another option selected | “Both moves were on. No. 8 carried to draw the keeper.” |
| Delivery missed | Pass attempted but misplaced, deflected or intercepted | “No. 8 saw the run. The pass was underhit.” |
| Unexplained miss | Known feasible clear winner ignored with no valid disruption | Flag a defect with seed and replay. Never invent a personality excuse. |

## 17   Team shape, roles and manager instructions

**The manager sets a problem. The player chooses a solution.** Before kick-off show the position, current role, two priorities in possession, one defensive duty and a reason. Example for Glasswater’s right winger against Kilnbridge: “Their fullback jumps early. Start wide, then either come short to draw him or run behind when our midfielder can face forward. On loss, protect the inside pass.”

### Where to stand

For full teams start with 4-3-3 in possession and 4-1-4-1 when settled without the ball. Use team-relative coordinates so both ends work identically. Divide width into two wings, two inside channels and the centre. Use ball, nearest lines of support, goal, phase and role to define possible positions. Treat a lane as an opportunity rather than a compulsory rectangle. Evaluate holding position alongside movement. Do not assign full formation duties to the four-actor drill.

| Phase | Team responsibility | Winger’s decision |
|---|---|---|
| Build from the back | Provide width, depth and a spare passing angle | Stay high if the fullback can progress. Check short if the carrier is trapped. |
| Progress through midfield | Create a forward option and a safe outlet | Watch the passer’s hips. Delay a run while the passer faces backwards. |
| Final third | Occupy different lanes and stagger arrivals | Attack the far post from the weak side or stay outside for a switch. |
| Possession loss | Protect the middle and decide whether to press | Counterpress only if close and covered. Otherwise get goal-side. |
| Settled defence | Keep the nearest line connected and screen central routes | Track the advancing fullback until a teammate can visibly take over. |
| Regain | Look forward, preserve control if no safe exit | Accelerate into space or offer feet to relieve pressure. |

For each teammate propose a short support option, a penetrating option, a width or cover option and a hold. Exclude unreachable targets. Prefer useful separation, a viable line to the ball and a playable next touch. Penalise duplicate runs at the same depth, leaving a dangerous area uncovered and unsustainable sprint cost. Resolve competing claims from the same snapshot using role duty, earliest arrival then stable ID. The other player supplies a different depth or protects behind. Hold assignments until the picture changes. If the human cuts inside, the AI adjusts at the next observable opportunity. Do not teleport a teammate to repair every mistake.

### Role cards

| Unit | In possession | On loss and without possession |
|---|---|---|
| Goalkeeper | Distributor offers a reset. Sweeper starts higher for through balls. | Protect the goal before racing out. Call when claiming. |
| Centre-back | Build through a free pivot or carry past the first press. | One engages, partner covers depth. Hold the line when stepping creates a larger gap. |
| Fullback or wingback | Overlap outside an inside runner, underlap a wide player or invert to protect midfield. | Recover inside first when the centre is exposed. Hand off runners explicitly. |
| Holding midfielder | Offer a diagonal behind the ball and switch play. | Screen the striker, collect second balls and protect vacated lanes. |
| Central midfielder | A creator scans early. A box-to-box runner arrives late. | Close the next pass or cover the player pressing. |
| Attacking midfielder | Receive between lines and combine with a third runner. | Screen their pivot. Recover if bypassed. |
| Wide midfielder | Support both the fullback and central midfielder at different heights. | Recover into the midfield line and follow overlaps. |
| Winger | See role variants below. | Press on cue or recover into shape. |
| Striker | Pin, check or run beyond. A false nine vacates space for a runner. | Curve the press to screen the easy exit. |

**Winger variants.** Traditional winger holds width for a one-on-one. Inverted winger receives wide then combines inside. Inside forward starts closer to the scoring lane. Wide playmaker checks between lines for a switch. Defensive winger prioritises the opposing fullback. A roaming winger can change lanes when the team still has width and cover. Use the traditional and inverted variants first. An overlapping fullback can justify an inside movement under either role.

### Defensive coordination and club identity

Close down on an exposed touch, a backwards-facing receiver with poor support or a pass towards the touchline. The first defender curves the approach to show play away from danger. Cover protects the route just vacated. A third player balances the far side. If the press is bypassed, recover instead of pursuing indefinitely. Do not trigger an offside trap from hidden pass intent. A goalkeeper’s advance depends on observed ball speed and realistic time to arrive.

Map existing club fields from 0–100. Starting press radius = 3 + 0.07 × press metres. Wide lane offset from centre = 12 + 0.17 × width metres, clamped to the pitch. Use directness and pattern within the two-point team preference budget only. Youth affects opportunities in career simulation. With identical cover and a loose touch at 8 m, Glasswater (55 → 6.85 m) normally contains while Kilnbridge (92 → 9.44 m) can step out. Neither chases an impossible challenge.

**Manager changes.** At a stoppage or safe break, show the trigger, new responsibility and duration. At 65 minutes while trailing, an overlapping back can release the winger inside. Protecting a lead can restore the wide recovery duty. Store a role revision tick. Apply it prospectively after the instruction is visible. Give one transition to adjust. Goals do not retroactively excuse abandoning a dangerous runner.

## 18   Recognition, ratings and coaching

### Reward the unplayed run

Track a contribution as an episode with a start, best opportunity and finish. Start on a material change of lane, marker response, new support angle or a held position becoming valuable. End on release, turnover, loss of that opportunity or a different tactical phase. Compare with the previous stable picture. Check the best moment as well as the end, so a window that briefly opened is not lost.

| Contribution | Evidence required | False credit to prevent |
|---|---|---|
| Offer to feet or in behind | Reachable receiving point, legal timing and a usable lane from a plausible release | Empty grass behind an opponent when the passer could never turn |
| Double movement or blind-side run | Initial check changes separation, second move frees a lane | Two separate rewards for the same escape |
| Decoy or overlap | Marker follows the run and frees a different useful outlet | Defender left independently to chase the ball |
| Hold width | Occupied defender cannot close the improving central lane | Constant rewards merely for standing near the line |
| Third-man or far-post arrival | Arrives at a different depth when service becomes possible | Crowding the striker before the delivery |
| Recovery, screen or cover | Opponent loses a dangerous option or must delay while support recovers | Credit for a sprint towards an already covered player |

Assess timing 20, offering an option 20, space 25, role fit 20 and realised impact 15. Each is weighted from 0 to 1. For a decoy replace offering an option with occupying a marker. For holding width use timing of maintaining or releasing the lane. For defensive cover use timely arrival, threat screened, danger reduced, role fit and outcome. Score the first four independently of the last. A perfect ignored offer earns 85/100 even when the pass never comes. For the role report show the 85-point process score normalised separately from the 15-point impact. If no opportunity existed, omit that assessment rather than awarding zero.

**Three tests before claiming creation.** Did the marker change direction after the movement? Did the change free a viable lane or shooting angle? Did another event better explain it? When evidence is weak say “held width” instead of claiming an assist. In review only, compare a short seeded replay with the runner holding their prior course. Label it a possible alternative. Never feed this branch into AI action choice.

Merge repeated credit by possession, role duty, affected lane and tactical phase. Keep the strongest episode for a duplicate. Re-arm on a new defender commitment or new team phase. Store a single primary rating category per contribution. A goal may appear in the record without also counting as a separate assist, shot and conversion bonus. Never pay practice points per sprint or scan.

### Role report

| Rating category | Winger | Holding midfielder |
|---|---:|---:|
| Movement and positioning | 20 | 20 |
| Attacking decisions and distribution | 15 | 15 |
| Technical execution and retention | 15 | 15 |
| Chance creation or transition support | 15 | 10 |
| Tactical discipline | 10 | 15 |
| Defensive contribution | 10 | 20 |
| Goals and assists | 15 | 5 |

Normalise by eligible opportunities rather than touches or minutes alone. For each active category blend the mean quality with two neutral observations at 50 to moderate tiny samples. For goals and assists use eligible finishing or final-ball opportunities, with no denominator when never offered one. Reweight over observed categories. Convert the weighted 0–100 result to a provisional match rating of 2 + 0.08 × score, rounded to one decimal. Under three independent episodes show “limited evidence” and individual clips only. Calibrate separately for defenders and keepers before enabling selection consequences for those roles. For §07 use role duty evidence for role fulfilment and the remaining form evidence for recent form. Avoid applying a single movement twice.

**Feedback.** During live play show at most one short cue per possession, with an off switch. At a stoppage show one relevant reason. At full time show the best movement, a missed opportunity and one next drill. For each passer report runs available, recognised, selected and reached. Show raw counts with small samples. Avoid a league table of who ignored the player. A player may be open while the ball carrier has a better finish.

## 19   Match pacing and agency

| Mode | Time target | What remains playable |
|---|---|---|
| Instant | Under 30 seconds | Explicit delegation to the footballer AI with a result and key clips |
| Key moments | 3–5 minutes | High leverage runs, chances, recoveries and late tactical duties |
| Standard, default | 8–12 minutes | A mix of build-up, off-ball positioning, technical play and defending |
| Extended | 20–30 minutes | Longer continuous phases. Optional continuous control without skips. |

These are targets to profile. Use the same domain rules for the controlled fixture. Simulated stretches delegate the player’s role to AI. This may change outcomes compared with manual play. Do not imply missed manual decisions were human mistakes. Log who controlled each phase. Distant fixtures retain §07's reduced simulation. If full instant simulation misses its time budget, show progress and permit resume. Do not force a result to hit a time target.

**When to hand back control.** Monitor observable cues such as a midfielder turning forward, a fullback leaving a lane, an impending switch, a cross being prepared or a turnover. Aim to restore 2D steering 3–6 simulated seconds before a likely decision when the cues allow. Trigger from opportunity, never from a known future pass. An unforeseen loose touch interrupts acceleration immediately. The existing 1.2-second reach test governs automatic first person separately. A voluntary scan stays available before that point.

**When to accelerate again.** Wait for a settled phase without a developing run, active scan, live decision, nearby rebound, pressing duel or exposed recovery. Show a short clock, score, fatigue and role summary for skipped time. A user request for control takes priority at the next tick. Display instructions before delegating a new duty. Allow longer sequences when play stays active. Never manufacture a turnover, suppress a run or discard defensive involvement to meet a duration.

**Match clock and interruptions.** Two 45-minute halves with a break, end changes and displayed added time in full fixtures. Play the active drill to a clear end. At half-time give one actionable adjustment and show planned minutes. On substitution end manual control of this player, show why and simulate or watch the remainder. Persist controller, role version, possession, pending input state, opportunity ledger, tactic revision, camera state, active timer and RNG on suspension. Discard stale physical touches on resume. An already committed strike resolves exactly once.

## 20   Completing the football match

These are rules for the fictional competition. Build them after the playable break unless a gate below explicitly needs them. A controlled footballer never takes over a teammate, including a goalkeeper, during a match.

| Situation | Human decision | AI obligation and exit |
|---|---|---|
| Cross | Aim for a runner or a near, far or cutback zone. Choose early service, low delivery or loft. | Near runner attacks first space, second staggers arrival, third covers clearance. Service can be blocked at source. |
| Aerial duel | Scan, move under the arrival point and choose cushion, head on, clear or finish at a reachable height. | Track flight and body position. Resolve contact once, then contest the second ball. No automatic win from height alone. |
| Goalkeeper | In field-player careers watch the keeper narrow angles, claim or distribute. Later keeper careers choose set, advance, claim, dive or release. | Require a separate keeper camera and handling test before offering the position. A parry does not end play. |
| Penalty | Taker chooses target and power. Others wait for the permitted rebound. | Keeper reads approach. Shootout attempts end without a follow-up. Alternate five attempts per side with early resolution then sudden death. |
| Free kick | Taker chooses direct attempt where allowed, layoff or delivery. Others time a run or hold cover. | Set distance, wall, marking and indirect status. Indirect goals require another touch. Restore live movement on restart. |
| Corner | Offer short, attack a lane or protect the counter. | Allocate goal-side marking, keeper claim and second-ball cover. Reopen the offside check after subsequent teammate contact. |
| Throw and goal kick | Move to receive or create an outlet. The thrower chooses a legal nearby target. Keeper chooses short buildup or long outlet. | Respect restart locations, throws and boundary direction. Resolve a contested second ball normally. |
| Full time | Review decisions, role evidence, fitness and next selection outlook. | Commit once to the world calendar. Practice never changes the standings. |

**Referee state.** Freeze potential offside at the relevant teammate touch. Test eligible body position in the attacking half relative to ball and second-last opponent. Level is onside. Penalise only active involvement, including interference or gaining advantage after a rebound or save. A direct receipt from a throw-in, corner or goal kick is exempt. Distinguish deliberate play from a deflection or save. Keep actual judgement separate from what the passer estimated. The break fixture must include the keeper and defender for this check. Use unambiguous behind-ball runs in initial tests.

**Contact and stoppages.** Model fair contact, careless challenge, reckless challenge and excessive force separately from whether the ball was touched. Select free kick or penalty from the offence and location. Apply warning, caution or dismissal as appropriate. A second caution removes the player. Record advantage and return to the offence if no benefit materialises during the short review. Queue disciplinary action for the next stoppage. Unit-test restart ownership, boundaries, offside interference and simultaneous contacts before league release. Exclude dangerous tackles from the prototype. Review competition rules separately before release.

**Fictional competition settings.** Five replacements in three in-play substitution windows plus half-time. Prioritise availability, planned minutes, position cover, score and form. No return after substitution. Schedule seven home and seven away league games per club. For the later single-elimination cup use a seeded eight-team draw and shootout after a regulation draw. At season end record titles, appearances, goals, assists, standout tactical performances and a player-selected memory. Make celebrations short and skippable. They never consume simulation time or influence the next contact.

## 21   The career between two generations

**A season should leave the player with a football story.** Offer a role ambition, a relationship goal and a personal project. Each has a visible next action and a fallback. A quiet match can advance a tactical goal. A missed trial can become a future opportunity. Show at most one major consequence at once. Avoid making a long career depend on perfect attendance.

| Stage | Player choice | Consequence and recovery route |
|---|---|---|
| Academy trial | Choose a supported role and demonstrate receiving, movement and recovery. | Grade three independent episodes. Two credible demonstrations invite a squad trial. Otherwise offer a targeted practice week and a fresh layout. No dead-end save. |
| First minutes | Accept an unfamiliar duty or build evidence with the reserve group. | Explain hierarchy and minutes. New players start with neutral form. Use §12 readiness for health limits. |
| Establish a partnership | Rehearse a preferred run with a teammate or focus on an individual weakness. | Show one before-and-after clip. On transfer the tactical knowledge remains personal, pair familiarity remains with that teammate. |
| Selection review | Ask for the strongest reason, agree a development objective or discuss a loan. | Apply §07 every four fixtures. If evidence is sparse, retain prior form or neutral baseline. Do not lower ratings for being unused. |
| Contract window | Compare staying, loan, transfer or renewal on the same screen. | Show weekly credits, term, supported role, likely minutes band, competition, tactical fit and recall date. Expected minutes are a forecast. Use stable person IDs and schedule a return once. |
| Career setback | Rest, review film, take a reduced role or complete a return session. | Keep a route back into contention. Never sell a recovery shortcut. |
| Veteran | Adapt role, mentor a younger teammate, record a technique or retire. | Use §08 and §12 for ageing, inherited opportunities, siblings and calendar continuity. Preview the last chance to archive a clip. |

**Club decisions.** Track a wage budget, available slots, position demand and coach preferences. Shortlist on fit, recent role evidence, availability and potential minutes. Exclude impossible registrations before making offers. On acceptance reserve budget and schedule the effective date. Revalidate at the window and retain the existing deal if a move falls through. For an out-of-contract player without a bid, always offer an open training or lower-tier trial route. Keep reserve and trial play abstract until their competitions exist.

**Life outside matches.** In the first career release use the existing credit ledger, travel, equipment, home, training and family choices. Give each major relationship one football opportunity and one non-football scene. Keep romance optional and adult-only. A coach can become a rival manager. A former strike partner can offer a family introduction. Use one public response after a meaningful story beat with private decline available. Public reactions can change opportunity or pressure, never a hidden on-pitch accuracy multiplier. A season recap lists commitments kept, a relationship change and the reason for the next invitation.

**Long-term scope.** The compact league, family archive, training, club moves and succession are the core career. International and continental competition, sponsorship negotiation, property portfolios, playable management and a separate social feed are future expansions. Their absence cannot block a technique, season or succession. The experience is designed to work offline without purchases, ads that alter outcomes or paid attribute boosts. Commercial packaging remains undecided.

**Modes and accessibility.** Choose guidance, timing and simulation difficulty independently. Academy can show role areas and last sightings. Standard uses contextual controls. Expert removes coaching overlays. Offer untimed practice, reduced camera movement, text equivalents to calls, scalable controls and distinct shapes in addition to kit colours. AI difficulty varies the opposition's observable skill mix and organisation, never grants hidden knowledge. Verify that disabling hints leaves the domain state unchanged for the same recorded intents.

## 22   Delivery decisions and test plan

### What ships in the next build

**Owner build.** Offline portrait Android break, iOS smoke test, original placeholder geometry, one controlled winger, one teammate, one defender and a goalkeeper. Include shoulder checks, a weighted directional touch, return pass, basic finish, one defensive recovery and one-tap same-seed retry. Support the no-pass ending and one replayable explanation before adding variety. A practice-only feint and curl come after the basic loop works. The chip and specialist controls are separate comparisons. No career screens are required for this gate.

**External test.** Add the mirrored break, automatic movement comparison, three AI profiles, simple replay, accessible control settings and local session log. Then apply §10. Do not present preset tuning as demonstrated improvement. Record build, configuration, seed, role revision and actual device. Use participant codes and no account. Delete session exports on request.

| Ticket | Deliverable and dependencies | Evidence to close |
|---|---|---|
| TL002-F / G | Role card and moving support, after B and D | Hold width, bend inside and check short create distinct lanes from the same start. |
| TL002-H / I | Detect offers and decoys, after F / G | One ignored run earns credit. Marker following without a freed lane earns no decoy claim. |
| TL002-K | Individual views, predicted meetings and commitment, alongside E | Pass, shoot, settle and interception replay with the same hashes. Save the candidate table. |
| TL002-J | Feet, Through and Return after K | One call directs attention. Repeating it produces no stacking and cannot compel delivery. |
| TL003-A to G | Core controls and continuation with §03 extensions | Operate at both frame rates. Camera and slow motion cannot alter perception. Retry clears transient intent. |
| TL004-J / K | Contribution ledger and two-view replay after H / I and K | Coach can distinguish unseen, late, covered, bypassed and missed delivery. |
| TL004-L / M | Role ratings and revised instructions | No retrospective penalty, no duplicate reward and no score for insufficient evidence. |
| TL005-A / B | Device candidate and moderated sessions | Apply §10, review the first failed case before expansion. |
| TL011-A to E | Handoff cues, acceleration, duration modes, shape changes and alternative replay | Restore control before an ignored opportunity. No skipped active incident. Profile alternative branches outside live play. |

The new IDs extend the Playtest 01 backlog. TL002-K supplies logic beneath E. F through I and K are part of the first useful run test. J can follow. TL011 is a separate pacing track and does not block the owner build. Preserve the five-against-four plus keeper fixture for the next stage. TL001 is recorded as complete by the project owner. Its C# implementation must be checked in the actual development repository.

### Acceptance matrix for football intelligence

| ID | Setup or perturbation | Expected result |
|---|---|---|
| AI01 | Visible square pass clearly superior, capable passer, stable contact | Select the pass before the window closes. Vary friendship, team ownership and call count independently. |
| AI02 | No. 4 follows the winger and opens a central finish | No. 8 can finish. No forced receiver. Credit the decoy once. |
| AI03 | Hide the winger behind the passer. Move the hidden target with identical observations. | Identical plan until a sighting or audible cue. Blind requests have no location lock. |
| AI04 | Observe a run, occlude it, then stop the runner | No target correction from hidden motion. Expire the observation at 90 ticks. |
| AI05 | Fast and slow readers see the same short opening | First can release. Second may be late. Separate missed recognition from an underhit delivery. |
| AI06 | Same close-call snapshot, change one tendency at a time | Close choices may reverse. A greater-than-eight-point winner stays fixed. Verify the exact eight boundary. |
| AI07 | Rehearsed pair versus strangers, then swap direction | Earlier read only for a matched, observed, practised cue. A changed run remains a risk. |
| AI08 | Same choice evidence, different execution seeds | Base choice grade unchanged even when the pass fails. |
| AI09 | Replace the human with an AI clone replaying identical movement | No change in the passer's score, selection or release tick for the same observed evidence. |
| AI10 | Repeat one empty sprint or spam Call | No extra score or stack. Holding width may still be productive. |
| AI11 | Mirror the flank, then run at 30 and 60 fps and resume mid-action | Mirrored intent with mirrored foot and observations, identical state hashes across rendering rates for the same side. |
| AI12 | 8 m loose touch with cover and different club press policies | Kilnbridge can press while Glasswater holds. Remove cover and reassess. |
| AI13 | Clear shot versus a safe backwards pass, then close the shooting lane | Take the clear chance. Re-evaluate when blocked. Log score inputs to detect retention bias. |
| AI14 | A run becomes viable but the carrier later recycles | Return control before the run in Standard. Do not wait for a pass event. |
| AI15 | Keeper parries, winger loses and regains | New contact can trigger once. Old intentions never cross possession boundaries. |
| AI16 | Transfer, rejoin, retire and take over as a child | Preserve the old relationship. Never copy the pair bonus to a new identity. |

### How to know the system feels fair

Use seed 71 for the supplied winger regression. Create a separate break fixture with mirrored variants and recorded seeds. For tuning, run 20 paired seeds per variant. Change one cause at a time and keep the other random streams fixed. Review disagreements at the last plausible release tick. These targets are provisional gates, not measured results.

- **Opportunity funnel.** Count once per distinct run. Report useful offers → observed → recognised before expiry → chosen → attempted → reached. Give both counts and denominators. Exclude decoys from pass-demand metrics. Record offside and impossible windows separately.
- **Independent coach check.** Have the coach label ten freeze frames before the outcome is visible. Include three clear passes, three clear alternatives, two close calls and two traps. Require correct clear choices and no fabricated information. If labels disagree, inspect the input evidence and revise the scenario or model before changing difficulty.
- **Fairness.** No unexplained misses in deterministic clear-winner tests. In varied play aim for at least 9 of 10 coach-labelled clear, observed, feasible passing windows to produce an attempt when no disruption intervenes. Gather at least ten such windows. Never target a universal completion rate.
- **Human understanding.** Add a no-touch goal and an ignored opportunity to §10. Ask “What did you change?”, “Why did the midfielder choose that?” and “What would you try next?” Aim for four of five fans to explain one contribution without reading the rating first.
- **Performance and persistence.** Compare debug logs off and on. Budget perception updates separately from rendering. Test a mid-window interruption, a recovery sprint, a new season and two handovers with reloaded saves. Keep detailed traces local and bounded.

### Design authority

This edition consolidates the mobile GDD through v0.9 and adds §§16–22. §03 owns touch behaviour, §04 the existing choice rubric, §06 technique access, §08 inheritance, §12 training economics and §16 individual AI decisions. §22 governs the next build when an earlier wish list is larger. Existing fixtures are inputs, not proof that the features exist. The kit's desktop instructions are historical. Only change verified implementation files in the active repository. Keep original art, reversible saves and stable data identifiers.
