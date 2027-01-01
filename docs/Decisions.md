# Foundation decisions

## ME-72 · Next fixture

Today, Schedule, Club and Week highlights show the next confirmed opponent. Use AcademyWeek.NextKickoffSlot for both the opponent and the countdown. Calculate days from calendar day boundaries so Friday evening reads Tomorrow for Saturday afternoon. Never infer a venue for a national fixture. Hours represent career periods. Today and Schedule move the same card between views to keep one source of information and one existing stadium action.

## ME-71 · A day in the career

Plan the day is an opt-in preview of the remaining periods up to the next morning. The default pauses for fixtures, medical clearance, pending evening promises and new football or personal messages. Every invitation also stops for city leads and street encounters. Existing optional invitations may expire as in manual play. The full skip to the next fixture stays available separately through Schedule.

The preview uses an isolated copy of AcademyWeek because Book resolves training, relationships, fatigue, missed opportunities and recovery together. Confirmation runs the same bookings on the live career. Inbox links are resolved again from that career. The pause preference applies to one plan. No schema or balance changes.

Weekly highlights use the stored match reports for that calendar week. The score, reaction and player totals come from those reports. The season panel uses the current table and campaign. No new simulated results or fictional messages are generated for these screens.

## ME-70 · Career time

Keep GDD §05 daily activities on the existing three periods per day. The displayed 08:00, 14:00 and 20:00 are representative times. Menus, previews and reading take no game time. Preserve save slots, training costs, recovery, fixture dates and the in-match clock.

Today uses the next confirmed league, cup or international fixture for both the countdown and the opponent panel. A pending call-up can change the next match during fast forward. Time and energy changes compare successive Today visits in the same open career. Reopening a save establishes a fresh baseline.

## ME-69 · Player identity and shirt numbers

Start Career and each empty slot share one player editor. Face changes stay in the draft until confirmation. Existing saves bypass creation. The first trial remains at right wing.

The shirt number travels in MatchStyle with the current player and replay snapshots. Missing values read as 7. Actor 7 stays the controlled footballer. A teammate wearing the chosen number swaps to 7, including a reserve. Opponents, squad identities and statistical indices retain their original values.

PlayerKitImport tags the original No. 7 decals on the two authored match kits during FBX import. MatchPlayer builds a reusable 128 × 128 single-channel texture from the squad digit masks. Stadium samples it in fabric UVs across the back seam. Custom shorts are unnumbered. Preserve the decal regions when updating the models and check both sleeves in Capture.

## ME-67 · Passing, close control, sound and substitutions

A pass preview and its launch share the intended pitch point. The narrow assistance cone preserves steering near a teammate. Actual contact can still introduce error. A carrier adjusts the approach to a rolling ball and blends the next impulse with stride direction. A sharp sprint cut can still lose possession. The UI reports the coach’s existing minute limit and uses the match simulation to finish after substitution. Rating is informational. The sound variations rotate in presentation without consuming simulation randomness.

## Matchday Legend

Use Matchday Legend as the public game name, superseding the GDD working title. Keep the repository name, company, mobile identifiers (com.touchlinelegacy.game), storage keys and namespaces stable for existing installations. The title is painted into MatchdayLegend.png. Preserve the original Matchday.png as source art.

## ME-66 · Lobs and crosses

Keep PASS and THROUGH available together. Use the existing wide channel and attacking run thresholds relative to the attacking end to switch LOB to CROSS. Keep the alternate under MORE. A floated cross arrives at heading height. A lob drops to feet. An early delivery leads the runner only with target assistance. Cross accuracy weights crossing, long passing and technique 3:1:1. Lob accuracy weights long passing and technique 4:1. These are initial tuning choices. Preserve weak-foot, pressure, scan and power modifiers and append new action IDs to preserve saves.

## ME-57 through ME-65 · Match polish

The simulation stores the position, pitch-space velocity, drag and contact tick of an open carry. The receiving touch, turns, slide responses and shielding keep their specialised controls. Dribbling skill and pressure shape each new impulse. If the runner overshoots, the existing loose-ball race resolves possession. Serialize the new fields with zero defaults. The visual pose and sound observe contact without drawing new random values. Poked balls keep their target and arrival tick but cover more ground early. Ground spin uses travel distance. The viewer uses optional manually timed effects and staged goal and save examples.

## ME-56 · First contact on a slide

Use the previous controlled ball position to decide whether a queued chop can begin. Keep the tackle live while the carrier catches up. The runner shortens the stride under a slide and the cutting boot meets the ball before the exit. A successful slide knocks it loose. The 1v1 drill starts 5.97 m apart to keep the contest close with the shorter stride. The simulation uses reach and timing. Rendering follows the result.

## ME-55 · Close control against a slide

Use the previous controlled ball position and the current runner position to limit ball travel during the chop. A second read during the same tick returns the recorded point. Defenders challenge the same path shown in the replay. Reduce the first exit touch according to dribbling, then restore the running stride gradually.

## ME-54 · Close slide challenge

The 1v1 chop drill starts with 6.7 m between players, down from 7.4 m. At this distance the tackle can finish before either player reaches full extension. Use the committed reach to vary the rate of extension for all slides, capped at 50–190 mm per tick. Rating 70 retains 135 mm per tick. The leading leg follows the committed line while the folded leg opens out. The review timing is scripted. Live flicks remain immediate inputs with the existing skill delay.

## ME-53 · Sideways and reverse chops

Measure the stick against the incoming run when the defender commits. The stronger component selects sideways or back, with ties going sideways. Save the reverse flag alongside the existing foot choice. Older slides default to sideways. Both exits persist after release. The defender keeps the committed path and cover can still win possession.

## ME-52 · Turn clearance

Separate the cutting and standing legs in depth. Advance the support boot, keep the moving knee on its own side and bring the cutting boot back to its own lane before returning to the run. Delay turning the facing direction on the Ronaldo chop and Cruyff turn. The Ronaldo chop contact point moves behind the support heel, so defenders challenge the same point that is rendered.

## ME-51 · Moving turns

Classify a moving cut against incoming velocity before braking. Latch its technique at the plant while allowing steering to keep adjusting the exit. At 140° and beyond use the reverse family. Keep the original 35% minimum and split stick reach at 60% and 85%. Career uses the existing Cut and Feint loadout. Without Cut, reverse turns fall back to a pullback and sideways moves use Feint if equipped. The first touch, slow steering and a committed slide retain their existing paths.

## ME-50 · Weight transfer and turn timing

During a moving cut, store the previous controlled ball point and interpolate through the turning foot before releasing into the new lane. Keep this in integer simulation space so ball rendering and challenge checks agree. The first flick from a standstill still redirects immediately. Load the fake side before pushing with the other boot on a stepover or inside cut. The change to the challenge point can affect possession outcomes.

## ME-49 · Close control

Drive the boot from FullMatch.TouchPoint in actor space. Keep the simulation authoritative for possession, challenge timing and steering. Use the existing plant and feint windows to blend balance and reach. Review the immediate change in ball direction separately before altering any control rules.

## ME-48 · Running and passing

Roll the ankle around the toe marker before forward push-off. Drive running arm direction from the shoulder and constrain the elbow to flexion. Lower only the post-contact ground pass arc around the hip, preserving boot orientation and the simulation clock.

## ME-47 · Balancing arm

Reduce support elbow flexion through the plant only. Restore the existing bend by contact to preserve the hand path through the follow-through.

## ME-46 · Strike posture

Use the same chest and kicking-leg targets in both shot layers so the blend carries the load through the plant. Mirror by striking foot. Use the three supplied photos for posture and retain the ball clock for timing.

## ME-45 · Penalty balance

Give the penalty taker a longer opposite-arm reach and a later kicking-side arm swing. Preserve the ME-44 hinge and all ball timings. The linked compilation supplied posture cues only. Timing is hand tuned.

## ME-44 · Shooting elbow stability

Steer the shot with shoulder rotation and hinge the elbow around local X. Keep full arm weight through the handoff to avoid idle roll. The broad sweep follows the two ME-42 video references. Joint angles are artistic choices.

## ME-43 · Weight transfer

Anchor the rear ankle relative to the strike during the set-piece load. Open the shoulder ahead of the hand so the elbow can flex. Preserve contact timing and the shorter open-play approach.

## ME-42 · Momentum into the plant

Offset the approach start and carry the extra distance into the final stride before the planted interval. Keep the existing 60 Hz release and shot result. Use the same arm targets across the approach and strike blends to avoid resetting the reach. Proportions are animation choices. The professional penalty recordings are qualitative references only.

## ME-41 · Anchor the support boot in strike space

Finish the turn before planting. Subtract the remaining approach displacement from the ankle target, then solve the hip and knee to absorb the final step. The dive uses the current ball, the recorded save offset and the existing recovery deadline. Delay release of the take-off leg and carry the body sideways into a separate brace and tuck. No change to shot accuracy, save probability, decision time or game clock.

## ME-40 · Keep presentation downstream of match decisions

Use the existing stride accumulator, strike clock and measured approach. The keeper reads the ball in local space and the simulation’s saved contact once available. Bank the legs around explicit ankle targets to keep the lower foot clear during landing. A presentation-only marker prevents playing the gather twice after a frozen setback. Append celebration IDs to preserve saved favourites. Export poses only during an opt-in test. Keep the 140k-vertex study and animation outside Assets. It is unsuitable as a direct replacement for 22 mobile characters.

## ME-39 · Player studio art study

Keep the connected ME-38 base intact. On a separate copy, use two shape keys for facial and athletic form. Project the existing KaiSkin atlas into the face and fade it out at the jaw and temples. Keep the finished high-resolution body separate from the editable shape controls for the inner-ear sculpt. Keep the hair and garment surfaces separate for silhouette review. The dressed study is a static high-detail source with fixed accessories. It needs deformation tests and a mobile budget before use in Unity.

## ME-38 · Separate body source

Use a connected quad body with detachable eyes, local selection groups and unapplied subdivision for sculpting. Keep the candidate outside Assets until shape and deformation review. Do not propagate shape changes to existing saves or squad meshes during this study.

## ME-37 · Fit the entire No. 7 model

In scripts/player_form.py apply the same Blender-space fit to cloth, trim and underlying limb before binding. Preserve rig pivots, contact points and morph identities. Match the taper of the rear scalp and hair and resample a narrow underlay from the skull to avoid a skin gap. Keep the procedural source and untextured views for reproducibility. Check the full kit and running silhouette alongside portraits before changing more characters.

## ME-36 · Independent eye surfaces for the full No. 7 model

The previous face compressed the iris with the eyelid. Cut an opening between the upper and lower margins and fit a curved patch using the existing atlas. Use the green and blue vertex channels on face geometry for the cornea and lash. Both remain in the existing skinned renderer. The five outfits use the same topology for each head, with no new gameplay code, saved attributes or material slots. The blink key retracts the inset surface slightly to keep it behind the closing lid. This is a mobile approximation with fixed gaze. Keep a reproducible neutral clay view in Blender as a separate check from the textured Unity result.

## ME-34 · No. 7 head and hair

Use authored anatomical sections in scripts/kai_head.py for the full player. Keep eyelid and mouth deformation on the textured mesh so expressions follow existing identity sliders. Blend the dedicated KaiSkin.png into the saved complexion at the sides. The original skin image was generated with OpenAI image generation for this fictional character. Curved hair strips share topology across cuts and sit over a cap to cover the crown in profile. Retain the existing rig and five asset GUIDs. Keep squad and story models separate pending visual review. This decision leaves simulation and save formats unchanged.

## ME-33 · Kai facial anatomy

Keep the No. 7 geometry separate from the squad and story cast. Model orbital depth, eyelid edges and the upper and lower lips on the shared facial surface. Retain both independent blinks, all identity channels and saved palette indices. A vertex alpha of 0.18 marks local skin reflectance. RGB modulates the saved skin tone to retain socket shading, cheek colour and jaw variation. UVs on the face anchor the surface detail when the head moves.

The sculpted hair locks share ring order between three shape keys. Use UV heights 2–3 for strand shading to avoid interpreting default UVs on the scalp as hair fibres. Removed separate highlight ribbons. The home mesh drops from 52,176 to 47,180 triangles before Unity import. Device timing is still needed to assess the shader cost.

## ME-32 · Kai Tan, No. 7

Use the approved turnaround as the design target for the full player rig. Keep the lightweight squad mesh separate for this review. Rebuild the five outfit exports from the same generator, with one facial surface, matching hair topology across Sweep, Crop and Quiff, and the existing expression and identity keys. Store the Kai 07 palette as a selectable preset using the existing Brown and Honey values. Preserve existing appearance codes and reset choices. Geometry changes apply to every appearance using the full player rig.

The captain's band and wrist tape follow the concept's left arm and right wrist. The studio uses a balanced standing pose. Running, contact and gameplay use the existing animation and simulation. Keep ME-31 as the comparison point. Profile the higher triangle count on physical hardware before considering wider use.

## ME-31 · Match cameras and tackle recovery

Blend the follow camera from central to wide settings over 18–26 metres from the pitch axis. Use distance rather than previous frame state so a replay seek or rapid cutback produces the same framing. The separate goal replay uses a low tracking shot, a lateral arc and more space near the goal line. Live input and time limits remain unchanged.

The standing challenge separates extension from knee recovery and arm counterbalance. Ease the opponent's stumble out using remaining recovery ticks. This is presentation only. No physics impulse or extra recovery delay.

The pitch shader positions tufts in world space with deterministic offsets and fades them by screen footprint and distance. Reuse the grass function under shadows. Painted roof shade and distance haze add depth without a second light or shadow map.

## ME-30 · Player detail and shoulder contact

Preserve facial identity and hairstyle shape keys. Use sculpted cheek, chin and lip planes, recessed shading and curved ridges along existing locks. Stagger the fingers in the resting mesh without adding hand bones. The full-size player gains 160 triangles, with no extra material or texture lookup. Crowd scarves, changing row spacing, lower-tier light and banner folds use the existing stadium shader.

A controlled touch uses one active outfield opponent for shoulder contact and shielding. Choose the nearest eligible marker, skipping dismissals, recovery and goalkeepers. Apply the contact direction separately in each local frame. Keep the planted legs, ball position, tackles, possession and match clock under their existing systems.

## ME-29 · Player motion and fabric

Use the same two-link leg solve for the studio run, moving outfield drill actors and live outfield strides. The fixture retains its simulation phase. Convert velocity into the facing frame before placing the boot. Cap inward steps to separate the feet and compensate the ankle for thigh roll. This prioritises a readable shuffle during a fast lateral press. It cannot guarantee world-space foot locking on sharp turns. Keep keeper poses and contact overrides separate.

Bake the shirt print around the torso in Blender with a rear UV seam. Rigid squad torsos use local coordinates. Filter the pattern with screen derivatives so detail fades at distance. Keep existing club dye, mesh readback settings, bones and face presets. The new export destination isolates ME-29 from the earlier player exports.

## ME-28 · Player identity and pitch readability

Preserve the nine saved appearance indices and all 14 facial and identity channels. Rebuild Crop and Lift from separate curves with the same vertex order as the sweep. Alter only player exports. Use the first six appearance indices to vary squad torso proportions, excluding complexion, iris and hair colour. Apply inverse scale at the head and keep leg length and match coordinates unchanged. No new rating effects.

Bake tonal fabric panels into reserved vertex alpha values 241–250 and decode them after club dye. Reuse the existing stand surfaces for dark pitch-side graphics, steps and supporters. Use local directions for off-ball attention. Compute ground roll from release distance and airborne spin from flight ticks. Spin is visual, with no change to trajectories, saves or shot accuracy. Player and ball rendering remain separate from simulation.

## ME-27 · Player anatomy and movement

Keep the cel shading and team colours from the GDD. Fit the updated facial mesh and all fourteen expression and identity shapes to the same neck pivot. Reserve vertex alpha between .23 and .46 for local face shading that survives changes of complexion. Leave the story portrait generator on its existing proportions.

Use a weighted shoulder cap, relaxed fingers and sculpted waist folds across the five playable outfits. Keep the lower-detail squad body in Unity. The shared head export has 7,071 vertices and 12,360 triangles in Blender. The short-sleeve player has 22,532 vertices and 40,096 triangles. Keep the existing captured kick, foot contact and distance-based running timing. Add wrist and arm follow-through, track the strike with the eyes through head rotation, and animate breathing against the replay clock.

The staging flag --players-only exports FBX to Builds/Art/Players27 without rendering or saving over source scenes. The six runtime FBX files retain their importer metadata and LFS tracking.

## ME-26 · Shared stadium and player rendering

Keep the GDD §15 cel-shaded look. Shape the light bands differently for skin and kit, reduce edge ink, and compress bright highlights without changing saved colours or mesh bindings. All lighting remains procedural. The stadium uses one pitch surface, distance-faded grass grain, a directional sky and soft ground patches under runners and the ball. The shadows approximate contact and do not project articulated player silhouettes.

The EyeView target increases from 720 pixels wide to 864 for portrait or 1080 for landscape content. Maximum portrait pixels rise 44% from 720 × 1440 to 864 × 1728. Keep the existing mobile render scale. Check cost on hardware before increasing quality further. No changes to match coordinates, decisions, camera input or the authored models.

## ME-25 · Repeat sprints

The controlled player has a short burst and a declining match ceiling. Stamina sets fresh seconds to 5 + 0.08 × rating. The ceiling declines linearly over 60 + 0.8 × rating minutes of effective work. Count six extra seconds per second of sprinting. This is tuning for playtesting, independent of the existing career energy charge and capped post-match SprintLoad.

Only moving efforts spend breath, including high-speed carries and heavy-touch races. Short debt recovers at one third speed. After exhaustion require release and at least one second available. Below a one-second ceiling the controlled player can still jog at up to 82% of current top speed. Half-time restores breath while retaining workload. Older saves default to rested breath and keep their existing clock and sprint ticks. AI players retain their existing distance fatigue model.

## ME-24 · Hidden placement error and directed control

Keep one seeded contact result. Remove the scatter preview and increase the technique cost of aiming high and wide. Taper the added cost to zero by 30 m because existing range error already dominates there.

Pass direction uses the camera basis at input. Save the world axis for first-time kicks. Assist within roughly 11.5 degrees of projected feet, otherwise play into space with 4 m plus 0.26 m per power point as the requested distance. Quick gestures use deflection. Holding for 0.18 s switches to timed charge. Keep neutral scan recall.

Carry retains a flick after release. Ball contact follows the lane immediately. A sharp turn plants for eight ticks with inertia from sprint, agility and balance. Keep the separate timed slide counter. New save fields default to neutral.

## ME-23 · Repeatable review

First time and Wide trap are practice variants. They share the match solver, replay their seed and stay outside the original 18-scenario review mask. Speed and simulation buttons hide during reception to leave room for the kick controls. The incoming receiver supplies the origin for directional targeting. While aiming a first-time kick the stick no longer pulls the runner away from the pass.

## ME-22 · Career squad differentiation

Derive individual specialties from a local draw keyed by identity. The existing style bonus sets the range. Use acceleration, strength, anticipation, agility, tackling, passing, finishing and keeper offsets while retaining the overall bases for pace, through passes and keeper ratings. A given identity retains its tendencies on transfer. Never refill registered players with exhibition defaults. Derive national profiles from the selection threshold and country/shirt where a world and country catalogue exist. These are fictional team profiles, not a simulated national selection pool. Existing saves without those profiles use their previous values.

## ME-21 · Opportunity review

Use §18 weights for winger and holding midfield, omit unobserved categories and blend two neutral samples per category. Keep the role report provisional alongside the established career result. The active No. 7 UI uses winger weights. No new selection consequence or goalkeeper grade. Passes migrate from distribution to creation or assists. Carries count on commitment, including lost possession. Missed pokes and missed chances enter their denominators. Discipline uses relevant offside and overlap episodes. Offered movement retains its independent process score.

Capture one transient episode when a viable central passing lane can change. Only offer a comparison after the live marker and lane tests confirm a decoy or defensive recovery. Re-simulate from the same snapshot with a fixed direction derived from the original velocity only when the comparison is opened. Stop at a possession change or decision. Never use the replay in planning. This is illustrative evidence, not proof of a unique cause. No replay is stored in the career save.

## ME-20 · First-time kicks and defensive scanning

A committed ground reception can specify one kick. Its explicit flag distinguishes a pass from a legacy default enum. Recheck actor identity and availability at contact. Invalid receivers leave normal control available. A defender winning the swept contact clears the order. Use the standard kick solver and the current loadout. The defence scan records visible opponents other than the carrier within 24 m, checks line of sight, limits recall by scan rating and keeps scan state out of simulation.

## ME-19 · Coordinated defending

Live user possession assigns one marker with a 900 mm retention margin and a goal-side preference. Cover protects the inside and only joins a wide trap when a central runner would not be abandoned. A covered screening defender stays upright. A live regain may launch a quick, onside outlet with a clear lane and receiving space. Existing contact, flight and offside checks resolve it. No simulation RNG is spent on assignment.

## ME-18 · Defender profiles

During a live manual carry, the nearest outfield defender within 8.5 m uses a style derived from persistent player identity. If unavailable, club and actor ID supply a repeatable fallback. Style selects risk preference independently of rating or match RNG. No new career schema is required. A saved drill retains its selected style. CPU simulation, existing practice fixtures and dedicated feint reactions keep their existing logic.

After six ticks, Press closes the visible touch, Screen shades the central route and Read projects the observed stride. The planner samples before replanning either side. A loose touch can draw any style out. Tackling and a caution change slide range. Anticipation controls projection, agility affects braking when beaten and pace caps the recovery run. Thresholds are prototype tuning. This first pass models individual on-ball marking, with existing team tactics handling cover.

## ME-17 · Physical duels

Manual possession uses the existing contact normal. Relative strength and carrier balance split both overlap and closing speed, with each player yielding 15–85%. Shield gives leverage only with the ball on the protected side. Exposed touches retain normal reach. Existing slide, recovery, animation and foul paths remain in place. A profile supplies individual strength by actor ID. Career opponents currently use overall as a proxy. Missing actor data defaults to 70.

Ground passes record travel in mm per tick before possession resets flight. First touch and balance reduce the effect of pace and pressure on the initial gap and acceleration during the first 12 ticks. Later decisions do not reapply the penalty. Cushion reserves space for the lateral boot offset. Agility affects hip rotation and combines with balance on cuts. Straight acceleration and sprint ceilings retain their own ratings. Additive V1 fields default to zero for old saves. These tuning values are provisional. No new timer, input or random draw.

## ME-16 · Committed slide and lateral chop

Slide is appended to MatchAction to retain saved enum values. It is a separate defensive action. A neutral stick targets the current ball. A directed input commits along the camera-relative stick. Standing tackle keeps its original rules. The tackler plants then glides for up to 23 ticks along a fixed line. Test the boot against the exposed ball each tick. A clean contact knocks it loose. Illegal body contact goes through Offence, including bookings for reckless contact from behind. Misses lock out the tackler longer. A different defender can still compete.

In manual play, check the visible stride on ticks 4–28 of a forward carry. Require an exposed ball, a goal-side outfield marker and a reachable straight or diagonal approach. The defender cannot read a later exit. Full-speed play continues. A lateral stick change after commitment requests a chop when Cut is available. Normal steering stays universal. The drill uses the existing Escape setup with a running start and a longer approach. Its replay button restores the same setup.

Dribbling, agility and balance feed the existing TechniqueSkill for a 2–10 tick contact delay. Agility and balance also affect lateral speed and dribbling changes ball separation. Tackling scales extension, anticipation changes plant time and agility affects recovery. Use the player profile and actor-indexed squad ratings. World squads only supply overall for AI players, so it stands in for the three defensive ratings. Earlier saves missing those arrays fall back to the existing default profile. No new progression unlock, injury roll or guaranteed win.

## ME-15 · Goal replay and reactions

The presentation layer buffers a rolling 90 ticks of ball coordinates, all 22 actor states and stride phases during a shot. Require at least four consecutive pre-goal samples plus a confirmed finish. A single detached render model per goal is populated from the recorded positions. Never step the copy. Input, score, RNG and saved career state stay with the live game. The local buffer is discarded on a new match, interruption or skip and is never persisted.

Play the finish for 0.64–1.55 seconds with a 120 ms end hold before the original two-second celebration. Preserve the normal Skip action. Omit automatic replays during practice, shootouts, delegated play, archive footage and reduced motion. Do not interrupt live rebounds. A miss within 500 mm of a post or crossbar gets a tighter view within the existing setback duration. The celebration widens to include the nearest outfield teammate within 5.5 m, then closes on the scorer. Exhibition stands now react without changing player kit identity.

## ME-14 · Match atmosphere

Use the existing offline Python synthesis workflow. Ten original mono 24 kHz PCM effects complement the terrace loop, supporters and menu audio. The match mix uses independent pitch, stand and reaction sources under the effects setting. No new music, network calls or licensed samples. Run scripts/match_sfx.py to regenerate these ten files. The preview script checks source levels and mixes an illustrative 12 seconds in Builds.

Observe the previous and current match states in presentation only. Sample accelerated steps individually and defer the user kick through the animation lead. Seed from the current snapshot, skip delegated play and archive films, and limit background touches to one per 240 ms. Reactions use the attacking side before a keeper claims the ball. A dangerous approach enters the central 44 m beyond 33.5 m of attacking depth. Limit swells to one every four presentation seconds and leave two seconds after a miss or save. Non-career and international full matches without a club profile use a neutral 75% crowd.

Shootouts, penalties and one-goal margins or draws from minute 82 use a brief pulse at the decision. The urgent clock remains reserved for the last second. No changes to decision time, accuracy or outcomes. Nearby teammates react within 18 m using current shirt identities. The nearest outfield teammate can respond to a setback and a recognised squad rival asks for the next ball. Preserve the initial verdict and existing favourite celebration. Reduced motion skips the extra gestures and follow-up text.

## ME-13 · Reading the winger

For manual league play, sample up to two seconds per carrier. The opposing fullback learns from lateral displacements of 1.8 m within 14 m, once per carrier. Two consecutive same-direction runs allow a 1.2 m positional guess on a subsequent run. A change of pattern, a replacement or 90 seconds of match time without reinforcement prevents that guess. This changes the target only. Press and cover take priority and the simulation consumes no extra random draws.

An inside run can release the fullback when the holding player is behind the ball. Use the current passer’s through-passing skill as a creator proxy (80+) and the career squad rivalry flag to set support depth at 10, 7.5 or 4.5 m ahead of play, limited by the offside line. Rivalry favours shorter competition for the ball. This is an experimental tactical distinction, never a forced refusal.

Check one initially legal progressive outlet per episode. For decoy feedback, require a marker changing direction to follow, moving at least 1.4 m and freeing a lane that their starting position would still block. For recovery feedback require a previously open lane, a 1.5 m goalward movement and no other blocker. Give one observation per carrier, without assists or extra XP. The comparison uses positions only, not a simulated alternative replay.

## ME-12 · Reward the unplayed run

For the controlled winger, sample movement every six ticks. After 1.2 m of displacement with stick input, require an onside projected outlet, space, an open lane and a plausible turn. A carrier facing away needs settling time and room. One carrier possession retains its best observation, including a brief opening. Recognition counts a candidate evaluated by the outlet or run logic or picked for a delivery. A direct receipt earns impact. Store the actor and pending pass across reloads.

Prototype §18 weights are 20 for early timing (12 after the usual release threshold), 20 for a usable option, up to 25 for separation at 5 m and 20 for staying wide or arriving high (10 elsewhere). Normalise process against 85 and blend two neutral observations. With three offers, this replaces one fifth of the existing winger duty estimate in the four-game coach review. Keep form, XP and finishing untouched. Show average impact separately. An offside cue identifies positioning only.

Use the club partner’s No. 9 actor for a forward one-two. Convert accumulated chemistry to a 20-point starting baseline plus earned chemistry, capped at 100. Reuse the rehearsal equation for up to six ticks earlier recognition, evaluated at AI planning ticks. No acceleration for a replacement, national duty or a blocked run. No changes to pass accuracy or randomness.

## ME-11 · Club and manager tactics

For the academy clubs use the v1.0 catalogue press, width, directness and pattern. The exhibition pair mirrors Glasswater and Kilnbridge, checked against the catalogue. In world competitions generate stable preferences from the team name with a separate deterministic stream. Save the manager focus at kickoff. A wide coach increases width, a transition coach moves the passing decision earlier and a pressing coach expands the press radius. Nations without a club coach retain the team profile only. Older fixtures use neutral defaults. No transfer, youth or player rating rules changed.

Apply GDD §17 press and width formulas. Pass preferences are capped at two points (2000 units in the outlet calculation). Close exposed receptions briefly before returning to containment. A carrier near the touchline turns inside when crowded. At a restart or quiet midfield possession from minute 65, use the current margin including the first leg for a return fixture. Change again from minute 82 for a final push or deeper recovery. Returning level restores the usual role. The revision tick and pending and active roles survive saving. Allow three seconds before applying each change to shape and passing tempo. Existing player input and immediate ball decisions have priority. The thresholds and three-second transition are initial tuning.

## ME-10 · Defending a through ball

For forward ground through balls in advanced play, start reading the travelled path after 12 ticks. One eligible outfielder can step out to meet a reachable crossing within 48 ticks. An additional defender within 13 m tracks the most threatening visible run along that line from the goal side. Acceleration, turn cost, fatigue and player pace limit recovery. Manual players, sent-off players and recovering players are excluded from automatic assignments. The initial read uses observed movement. The intended target and receiver do not determine the marker. The existing swept contact decides possession.

Apply seeded error once to open-play AI through balls beyond 14 m or under pressure within 3.5 m. The receiver initially runs to the requested point before adjusting to the delivery. The profile uses long passing by actor ID, with world overall as the career proxy and 70 as the fallback. Missing or short throughPassingV1 arrays expand on assignment. Existing rated human passing and drill rules remain separate. All distances and timings are initial tuning.

## ME-09 · Timing the final pass

In advanced open play the passer checks forward runners every half second after the first second. Keep existing one-twos, player calls, shooting and wide delivery priorities. Reject recovering and offside runners, screened routes and targets with insufficient room for the ball to beat cover. Estimate a 1.8–5.2 m lead from travel time and the receiver's planned stride. Preserve explicit human targets and current drill controls. A selected pass still travels through normal interception physics.

On the wing, hold the striker just behind the line before release. Send one late midfielder into the cutback lane behind the ball. Prefer receivers who have space and at least two shooting lanes. Recheck position and pressure after contact. A free AI receiver can shoot after 12–17 ticks. A human recipient in shooting territory gets a decision even in the Key Moments cooldown. The saved cutbackReceiptV1 flag defaults to false in older matches and resets on the next launch or possession change.

## ME-08 · Finishing and final passes

A settled AI ground shot with three clear lanes, a viable angle, at least 3 m of space and up to 11 m of goal-line depth uses 90% of the sampled height. It consumes the same draw. Keep user shot input, dispersion and ball travel intact. A weak keeper can start reacting after 13 ticks. No keeper reads the intended shot. Use the world player's overall as a proxy for the four goalkeeper attributes when building club squads. Explicit profiles and saves without keeper data keep their existing paths.

Credit the direct recipient's next shot as a chance created. If it scores, the chance includes an assist. Track recipient identity across saves and clear on another pass, possession change, rebound or restart. Exclude clearances. Replace routine completion credit with two rating tenths per unsuccessful chance (six tenths cap) or seven per assist. Existing goals remain nine tenths. The full GDD opportunity model remains open. Preserve award formulas. Keep separate club and international season totals. Old saves start those counters at zero.

## ME-07 · Recognising the controlled runner

Teammates check the projected target at the same 12-tick lead as the pass, including the extra 5.2 m for a through ball. Offside uses current positions. An open forward offer in the opposition half earns a modest selection bonus. Calls get a smaller bonus than before and only on a clear offer. A regular pass can still be attempted under pressure. Early passes require a forward stick input, actual forward movement, at least 3 m of projected progress, 2.4 m of room and a clear lane within 28 m. These initial thresholds are grouped in FullMatch. Preserve immediate combinations, wide delivery and central shooting priority. A delivery to a deliberate runner reuses readIncoming so a Key Moments cooldown cannot silently take the touch away. No extra random draws for recognition, new save fields or changes to delegated fixtures.

## ME-06 · Central runs and cover

For central open play between 16.5 and 40 m past halfway, assign complementary midfield runs when both midfielders are free and there is room before the offside line. The forward runner targets a 10.5 m channel up to 9.5 m ahead with a 0.9 m offside buffer. The opposite midfielder offers support 4.2 m behind. Preserve the existing wide attack, manual input and ball races. A free holding midfielder within 12 m shades inside and 2.2 m goal-side of the runner. Pressing and covering take priority.

Pace and acceleration determine run preference with a stable career ID adjustment of ±12 on the combined score. Career teammates currently use overall for both values. The adjustment is an initial tendency, independent of match randomness, and never changes speed. Anonymous rosters use ratings alone with a far-side tie break. No save fields added.

During a one-two only the known recipient in possession gets a left or right cue outside the player camera. No lane assessment is revealed. Scanning still provides that information.

## ME-05 · Continuous play

FullMatch.LinkedPlay keeps the camera and clock together through an active exchange, a loose ball and the tick between recovery and a decision. The run belongs to the intended outfield receiver. Old overlap saves default to slot 1. A pass up to 18 m or the existing wide overlap allows 1.2 seconds after expected arrival. After a third of a second the partner can respond to a forward run ahead of the ball or a fresh Call. A teammate in shooting range keeps the existing finishing logic. The projected lane must be open with 1.8 m of space and a 2–18 m pass to an onside player. These are initial tuning choices. Return passes use existing delivery and interception physics. A successful return can open the next decision during the Key Moments cooldown. The player still has to win a rebound and choose the next action.

## ME-04 · 29 December 2026

For open shots within 14 m of goal centre, update the keeper’s lateral step on each 60 Hz simulation tick once the reaction interval expires. Use observed ball positions to estimate where the ball crosses the keeper’s line. Save the difference between recent and average lateral travel in observedTurnV1. Older saves start at zero and refresh it on the next shot step. A changing path limits the step until the estimate settles. Use the existing seed and strike tick for readiness. Keep the penalty and longer-range response separate.

AI close finishes use the outfield lane mask and keeper location at release. Reuse the original aim draw for placement error and never change the target in flight. Blend ordinary short and long passing from 12 to 24 m. Through balls and clearances use long passing. Low crosses, lofted crosses and cutbacks use crossing. Sprinting, pressure and power above 80 increase rated delivery error. Preserve receiver identity, scan and home adjustments. Defenders who are still recovering do not contribute contact pressure to a pass or shot. These are playtest values.

## ME-03 · 29 December 2026

Reuse the current reading window for optional ground touches. The two thumb controls share WingerGestures.Touch with the winger drill. The stick chooses the lane and Touch controls weight. Save the resulting attack-relative vector with the current delivery. The default action in old saves does not prepare a touch. Resolve after actual ball contact through the existing Choose path. Interceptions, delegated play and restarts invalidate the instruction. Aerial arrivals retain the normal decision.

Keep the captured Scan control through an ordinary reception. Remember a visible marker’s side relative to the attack and distance at observation for the existing scan lifetime. Show this as a past observation in the match report line. No hidden position updates, automatic success or extra decision time. The pressure cue is transient and does not survive loading.

## ME-02 · 29 December 2026

Match committed and live on-ball speed at the same input magnitude after projection into pitch space. Use the existing dribbling rating to cap sprint speed with the ball at 94–98%. The curve preserves zero at rest, rewards a decisive pull and leaves a small cost to close control. Keep off-ball sprint, loose-ball races, stamina and acceleration separate. A pressing defender moving against the new chase direction above 60 mm per tick must brake before getting the low-speed pivot bonus. Reuse current velocity and avoid consulting a hidden future input. These are provisional tuning choices pending phone tests.

## Family film trial · 29 December 2026

Use the decision chosen at retirement. Capture the player, nearest eligible outfield marker and ball every two simulation ticks for up to 40 ticks following the decision. Rotate both axes for attacks in the second half. The child inherits a bounded location and the opposite defensive lane and movement tendency. The child keeps their own ratings, foot and academy scoring requirements. No extra trial or XP.

Save the two clips outside the family technique collection. A legacy snapshot provides a single observed frame. Do not reconstruct missing motion. Family comparison visibility belongs to the current career. The shared clock holds the last frame of a shorter recording.

## Retirement testimonial · 29 December 2026

Keep the existing retirement checkpoint and child choice. The optional exhibition starts after retirement confirmation and before summer simulation. It uses the parent’s team, current league opponent and match controls. Its own seed and result handler isolate competitive statistics. An unfinished testimonial blocks advancing the family calendar. Skipping before kick-off remains possible. Injury and mandatory clearance preclude the exhibition.

The provisional legend threshold comes from familyLife.json. Count completed season records with appearances, require a league title and pick the qualifying club with the most such records. Archive the club and testimonial result with the parent. Keep the existing family film by default when both films exist. Only a controllable possession can generate the alternative replay.

## Recovery and veteran years · 29 December 2026

GDD §§12 and 22 retain the two-day absence and mandatory clearance. The supervised reserve option uses existing combination training after clearance. It clears the return cap only. Injury count and latest note start with tracked knocks. Old saves keep their original medical restrictions.

Both the squad ledger and main career choose the higher pace attribute after age 32, breaking ties toward speed. The floor is 45. The season forecast reflects current ratings. The winger restriction remains in force. A reversible wide playmaker trial changes the default attacking support position, with steering, ball races and set pieces taking precedence. Mentoring selects the youngest eligible starting outfielder on the actual club roster, stores their identity and uses squad bond tuning. Each new career starts with fresh progression fields.

## Manager meetings · 29 December 2026

Reuse squad commitments and the existing manager turnover schedule. An office decision takes the current squad conversation and is available at most once per half-season at a club. Store the next window as a cumulative league game count to support different league sizes. Older saves default to no meeting. A new manager releases an unsettled tactical promise. Transfers clear the squad state.

The inside-run challenge judges a personal goal. Shared training uses the current coach drill. Both affect trust through the existing selection system. The GDD §07 weights and match controls stay unchanged. A transfer request extends a competing offer by up to three periods, costs two trust and never registers a player automatically.

## Press rivalry · 29 December 2026

Use the existing match report to settle the guarantee against the competition result and the player’s own goals. Bench games skip settlement. Record fan stakes when answering so later tuning cannot change a live promise. The optional versioned PressStanding value defaults to neutral in older saves. Older pending quotes keep their media stakes without retroactive fan consequences.

Fan support is separate from media reputation. It unlocks an endorsement counteroffer without directly altering match or selection calculations. Copy the personality-adjusted campaign before adding the fee, energy and publicity terms. Save the agreed quote in the existing booking.

## Fame follow-ups · 29 December 2026

The existing lifeSeen list stores stable choice IDs alongside event IDs. Legacy decisions can qualify through an exact retained journal entry. Missing evidence never selects a branch. Public outcomes reuse Spotlight feed posts, Adi messages and sponsor limits. Private outcomes stay in the journal. Preview copies isolate the story list and continuity memories so reading an offer cannot publish news or change attendance.

A separate turnout key per country and club preserves transfer grievances. The boost applies to home crowds only and respects the existing capacity cap. It does not affect shot, movement or score calculations.

## Off-pitch fame · 29 December 2026

Use the existing weekly outing selector, journal and saved event IDs. The separate fame catalogue keeps ordinary events intact. Match reactions take priority over general invitations. A one-week break after accepting or declining protects ordinary outings. Reuse the sponsor payment week, job count and ledger for a paid launch. Active partnerships exclude the independent shop. Public attention can trigger existing pressure stories. Football reputation gates access, so publicity alone cannot unlock the next tier. No save schema or match changes.

## Match crowds · 29 December 2026

Store stadium capacity, attendance, derby and hostile return flags alongside the active fixture and both film generations. A missing profile falls back to current career data. Use the GDD §07 pairs for Glasswater and Kilnbridge, Orchard and Vesper. In generated leagues, pair adjacent entries in the stable district list within one city. These pairs are a presentation convention and do not alter rivalry or transfer outcomes.

The initial presentation tuning ranges from 12,000 to 40,000 seats by ground motif. Fill starts at 54%, with up to 37 percentage points from player reputation, 18 for a derby, 6 for a club cup and 5 for a hostile return. Cap at capacity. The seat pattern is stable and independent of simulation randomness. Crowd size does not multiply the separate home support bonus.

Use the score on entry as a baseline. A score increase raises scarves in the scoring section and triggers one response. Visitors get their own cheer under home boos. Pause the two scene-owned crowd audio sources on pause and at the break. Keep the existing Effects setting. All new non-musical sounds are synthesized offline by scripts/crowd_audio.py using only the Python standard library.

## Home grounds and home support · 29 December 2026

Resolve the host from the recorded teams and awayFixture. The player remains on side zero in both legs. Use the home club's colours and motif for the tunnel, canopy, floodlights and terrace banners. A shared stadium material draws supporters and scarves without objects per spectator. Reduce Motion freezes the wave. International fixtures and drills retain the neutral presentation.

Read homeSupport in data/rotation.json with the rest of the club fixture rules. Snapshot it as homeSupportV1 for new signed league and club cup games. A missing snapshot means no bonus. Live hosts get 40 mm extra reception range on passes and crosses, excluding loose balls, keepers, tackles and shots. Reduce the controlled player's delivery error by 5% at home. Keep AI pass targeting, user shot placement, foul decisions, penalties, time and pace intact.

Remote fixtures and unused substitute scorelines use six draws per team. Add 8 to the host's threshold out of 256, equivalent to 0.1875 expected additional goals per match before sampling. Preserve the visitor threshold and number of draws. Reverse the host for second legs. This is an initial balancing choice. Measure full-length match results separately from instant scores. Previously stored results remain intact. Reconstructed remote tables can change under new tuning.

## Club colours · 29 December 2026

GDD §07 supplies eight authored palettes and badge motifs. Derive the other clubs from their full fictional names with stable arithmetic independent of match RNG, season, tier and slot. A future rename needs an alias. Reverse the colours for away fixtures. When brightness or hue is too close to the home shirt use a neutral change shirt with club trim. Only the visitor changes. Retain the keeper colours, player number contrast and personal accessories.

Reuse the existing winger mesh via material vectors and the procedural squad via vertex colours. Match replays use recorded team names and home status. New MilestoneLook entries include the optional club name, taken from the closed season or the departing club when a move is registered. Older records can recover a club from structured season data. Avoid guessing from formatted captions. No change to award ownership or simulation state.

## Historical outfits · 29 December 2026

Store versioned appearance values in AcademySave alongside recorded film. Compare completed outcomes at each save with counters initialised on read. Older records have no reliable face or clothing data, so leave them unmarked and use the existing fallback. Preserve a season award outfit by year, an international win by tournament year and ordinal, and each club cup by its original ledger position. Store the latest departure and retirement separately. Match kits share the existing shirt assets. Preserve their configurable trim, sleeve length and boots along with face, build and age.

At intake, copy earned ceremony captions and outfits to a family list before clearing the active album. Stable ceremony numbers let future builds interpret these records. Only the family view reads inherited prizes. Simulation, club registration, voting, stats and ownership are unchanged.

## Trophy presentations and farewells · 29 December 2026

Read completed season records directly. First place alone earns the Golden Meridian. League titles, international cup wins and Rising Star use their own flags. The national panel and club cup history use their existing trophy totals and records. Do not rescore a season, allocate XP, change ownership or consume match randomness during a replay.

Build the prize from original geometry under the portrait root. Solve both elbows against the handles after checking which shoulder is on each side in portrait space. Stop rendering after the held pose and discard props and materials when leaving. Archived season views derive age from the recorded year and use the current customised look. No historic kit or face snapshots were introduced.

A registered change of club supplies the departing club and destination. The Today card uses the registered season and opening rounds. Offer previews and deferred agreements cannot create a new departure. Retirement appears on the first handover screen, after confirmation and before advancing summers.

## Career matchday · 29 December 2026

A fresh playable career fixture requests a one-use walkout when crossing scenes. The saved fixture contains only football state. Simulating, resuming, replaying a memory and Reduce Motion bypass the tunnel. No live ticks, decision time or match randomness are consumed while walking out. The coach briefing sits on the stadium page so the player can launch immediately.

Reuse the registered match actors and kit bindings at both whistles. Read the score margin once per display using the same rules for the title and the reaction, including second legs and penalties. Bound the scrolling report independently of the tactical cue, substitution and continuation controls. The national coach uses a stable country-based appearance pending a national manager history.

## Football conversation settings · 29 December 2026

Select the location explicitly at the conversation call site. A ground visit can mean outdoor practice, a private dressing-room talk or a meeting in the manager’s office. Use static UI Toolkit drawings behind the existing transparent portrait and update the microphone only during the handoff. Drive the prop and head turns from the same presentation clock. All visible movement ends with the portrait, including the immediate final pose for Reduce Motion. Keep the existing simulation, costs, reply handlers and saved identities.

Use the academy coach Owen for the four playable drill previews. The separate weekly invitation keeps the current manager or registered No. 9. The locker numbers are set dressing, independent of selection and squad changes.

## Family portraits and reactions · 29 December 2026

Use birth order for the two sibling designs. Derive the current portrait from the selected child's birth year and the current season. Adoption has no visual marker. The two designs are independent of the playable successor editor and never restrict appearance choices. The shared family contact still represents the selected child, including when reading older mail. No historical model snapshot or save migration in this pass.

Present infants at ages 0–1, young children from 2 until the configured school age, juniors through 12, teens through 17 and adults thereafter. The school-age boundary also controls speech motion. Use an illustrated calendar memory in the text of child correspondence so the story works before the child can write. Keep the existing dinner and walk actions, costs and simulation outcomes.

## Two characters in conversation · 29 December 2026

Use After Hours IDs for named characters and venue roles for regular hosts. Teammates follow the squad registration, including the original lineup mapping. The coach follows the club and appointment year. No conversation changes the saved appearance or consumes simulation randomness.

The speaker and listener share one portrait camera. Keep separate materials and facial animation, stop the camera after settling and release the guest when the panel detaches. Keep unnamed child and narrative scenes solo. Generate original models with scripts/blender_speakers.py in Builds/Art/Modular, then copy the reviewed Story_*.fbx files into Assets/_Project/Art/Resources/Match while retaining existing .meta GUIDs.

## Career conversations · 29 December 2026

Stage each conversation over the existing venue art. Keep the speaker’s authored illustration where available and render the active player with their current age, face and wardrobe. Off-duty scenes use a coral tee for players without a saved identity or explicit wardrobe selection. This is a display fallback only.

Choose the reaction from the event state. The portrait animates from the rig's rest transforms, with no simulation random draws or save writes. The camera runs for the opening reaction and then holds the last frame. Reduce Motion starts at the settled pose. Text and actions remain independent of animation timing.

## Wardrobe · 29 December 2026

The optional Blender outfit export preserves the existing head, blend shapes, vertex tags and skeleton. Each scene loads one complete mesh for the winger. This avoids layering two bodies in the same pose at the cost of repeating head data in the packaged assets. Blender outputs stay in staging until promoted with separate GUIDs. No existing FBX was overwritten.

The match style snapshot includes sleeve length. New and older careers default to short sleeves and a training pullover for live drills. Academy trials wear match kit. Existing casual indices now select a tee with trousers and trainers. Ownership, credits and equipped jacket state remain in Lifestyle. Wardrobe may toggle a jacket already owned through Shop, with no purchase path. Drafts do not change simulation or progress.

## Football identity · 29 December 2026

Preferred foot is part of AcademyWeek. A missing preference preserves the original left-footed No. 7. New careers lock it on signing. An existing signed player without a stored preference can choose once on the first identity save. The trial, live lessons and fixtures use the same setup. The ball still determines the actual contact side. Loaded match state retains its existing foot.

Display and shirt names, ambition, build and colour choices are per-generation presentation data. Previous identity and match style snapshots are copied at handover. The three builds use modest torso width changes without changing the simulation. Pearl trim is cosmetic and equipped Tide boots have priority. Off-duty options reuse the kit geometry with two fabric palettes. Club number and position remain fixed in this trial.

## Career appearance · 29 December 2026

Keep the nine existing feature indices in each career's lookV1 field. A missing or invalid value uses the previous exhibition preference until the next career write. Each subsequent generation begins with the academy preset. Family features copy jaw, eye shape, brows, iris and skin by value. No simulation random numbers are consumed.

The current recorded decision and parent replay have separate appearance and age snapshots. Existing footage without that data falls back to the current look and age. Preview and match share FaceRig. Jaw maturation from 16 to 26 and a subtle silver tint from 30 to 44 are provisional art choices. Neither alters hitboxes, player ratings or the date.

## Career history and honours · 29 December 2026

Read the saved ballot for completed seasons. The current award race uses the simulation's eligibility and score properties and never runs a fresh vote. Show projected selection separately from a confirmed call-up. Keep past squad decisions labelled as historical. Group completed commitments by their recorded season. Family collection progress uses the catalogue size.

## Transfer and press presentation · 29 December 2026

Use the same weekly income calculation for domestic and international offers, manager previews and contract reviews. Show the difference from current weekly income separately from the fee paid between clubs. The transfer window and rival bid have separate deadlines. News draws the supporter reaction and performance figures from the displayed match. Interviews use the existing rules for eligibility, rewards and penalties.

## Career inbox · 29 December 2026

Derive both previews and the full list from current career state. The count reflects live actions, so opening a preview has no effect on a save. Preserve the nine phone apps and the existing calendar, offer eligibility, relationship and commitment rules. Reuse established portraits, venue art and club crests. Show deadlines only when supported by career data.

## Career preparation · 29 December 2026

Use one activity per eligible session. Several techniques share a session, so building a tile per technique would duplicate drills. The preview and stadium reuse the Today action bar. Its owner clears the buttons on navigation. The stadium uses the existing matchday rules and handlers for simulation, playing, recovery, rotation, bench and resume. Only the presentation changes.

## Career storage · 29 December 2026

Keep the original Offers.v1 key for slot 1. Suffix it with .slot2 or .slot3 for additional careers. Each loaded object retains its storage key outside the serialized payload. ActiveSlot selects the last saved career on launch. Preserve Glasswater and per-key handover backups. Preview copies undergo existing upgrade checks without writing. Disable unreadable entries. Browsing an empty slot alone does not change the last saved selection.

## Player profile · 29 December 2026

Put the current rating, club record and development action together. Keep the calendar in Today. The record strip opens detailed figures. Personal life and career settings have separate destinations. Reuse the existing title illustration until a career portrait is available. Preserve AcademyWeek spending rules and the save format.

## Finding the next day · 29 December 2026

Use one fixed action above the four career tabs. It names the next period and opens the same session preview as the schedule. The evening destination is the next weekday. Preview and confirmation stay separate because a session can consume energy or break a promise. A story card still opens its own event. Opening the stadium offers the existing match choices. A longer jump to the next fixture stays in Schedule.

Keep the regular career save as the sole start or continue action. Do not expose a second New Career action that could overwrite progress. Group exhibition, drills and standalone previews in Training Ground. Keep Today, Club, City and Player on the dock. Inbox opens the existing phone and its live items. Preserve the full schedule and prior eligibility rules. No simulation or save schema changes.

## Touch and execution · 29 December 2026

Preserve a held stick through reception and close control. Freeze the pitch basis when the gesture begins so a camera glance cannot change the lane. Use the incoming ball side or last directional touch for the striking foot. A centred ball and restarts use the preferred foot. Keep heading and throws separate. Stick and charge remain the playtest controls following player feedback.

Copy the relevant SquadRecords ratings into each new fixture. Outfield actions use the controlled player's 20 outfield attributes. Keep handling, reflexes, distribution and goal positioning with the keeper on each side. Legacy fixtures without a full profile keep the old exact delivery until the next match. Commit seeded execution errors once at release and preserve both intent and outcome. Previewing the spread never advances the random stream. Saturating the aim at the bar leaves little room for error. The goalkeeper reacts to observed ball travel.

A scan measures the last visible run and reduces pass error for that runner. Retain the estimated point even if the target moves out of view. Preserve the warning for a screened lane. An expired or substituted runner loses the assist. Pending decisions pause simulation ticks, and the decision countdown continues. No automatic completion, clearance of defenders or extension of decision time.

## Pending kick decisions

Keep the selected action, shot method, aim coordinates and runner slot in an additive saved draft alongside the existing decision clock. Check target eligibility and equipped methods on restore. Preserve the irreversible shot flag from earlier saves. Do not persist pointer IDs or let a player bank charged power. Restore the stick indicator from the same axes used by the gesture. Look up the shirt by actor ID while keeping receiver selection attached to the frozen player slot. Reuse the torso mesh and update the number only on identity changes.

## Breakthrough reactions

Freeze the player name and score at the final whistle. Public posts use the existing football feed. Keep promises and No. 14’s response private. A manager’s target waits through international duty and bench games. Clear it when changing clubs. One invitation per current club season bounds repetition.

## Earning a place on the right wing

Keep team selection with the coach. The player controls No. 7, decides how to train and plays for a place. Use the same No. 14 as the dressing-room shirt race. A reserve who is medically cleared can start for up to 30 minutes if No. 14 has reached the rotation threshold or is unavailable. A 7.0 performance earns the normal 30-minute role. On a fourth league appearance the GDD review takes precedence. Training recall remains independent. A post-match note and the dressing room retain the verdict.

Replace the shared workload proxy with a six-day record keyed by stable teammate identity at the current club. Count regulation minutes by starter and substitution time. Use a full 90 for each selected player when watching from the bench. A new club starts with an empty record. Existing saves have no invented past shifts. An old match resumed without a minutes array falls back to its starting XI.

One outfield starter can rotate with a fresh reserve. When the five-player bench has an injury, exclude that player and allow four substitutes. At 150 combined minutes the prototype gives outfield teammates a seeded 5% chance of a five-day absence, limited to one active absence. Reduced setbacks prevents new knocks. Availability returns automatically by calendar day. This is an approximation for the current small roster. No tactical or medical decisions are delegated to the protagonist.

## Fixture congestion and selection

Keep the GDD energy, fatigue, overnight recovery, readiness and return-session rules. The new tuning in data/rotation.json applies to signed careers and is a first balance pass. Store the player's actual minutes by absolute calendar day across club and national competitions. A six-day lookback excludes the previous Saturday from a normal Saturday match. Old saves start with no inferred minutes. An heir starts a fresh record.

At 90 recent minutes the coach caps the appearance at 60. At 150 the cap is 30. Medical and existing selection limits still take priority. In these club games one reserve starts in midfield. Rotate through shirts 12–16 and alternate the outgoing No. 8 or No. 10 by calendar day. The outgoing player joins the available substitutes. Keep faces, pace and shirts bound to the original actor IDs. This is a team selection heuristic based on the controlled player's schedule. Teammates have no individual medical histories yet.

For consecutive fixtures with at least 150 combined minutes and post-match fatigue at least 40, roll a seeded 15% chance of a two-day knock. Use a separate random stream keyed by fixture and slot. Reduced setbacks and the first managed return suppress the roll. Preserve the existing scripted assessment. A missed fixture can resolve while the return session is pending. No recovery purchases or permanent skill penalties.

## Club cups and qualification

Use the previous top-flight table leader for each regional place. A tied title remains tied in the league history and the existing standings order assigns the single berth. Save that club separately from the next season's roster, which can change through promotion, relegation and transfers. Reconstruct unvisited leagues with the seeded pyramid. Skip the inaugural continental draw and incomplete qualification records. Existing variable-length careers enter at a season opening. Legacy fixed-length calendars stay unchanged.

Use the existing three daily slots and match engine. Domestic draws include all divisions and a preliminary round with byes when necessary. Continental rounds swap venues and carry the first-leg goal difference into the return match. Resolve level deciding ties immediately on penalties with no away-goals rule. The final is single-leg. Keep club cups separate from league points, national caps and Golden Meridian campaign totals. An appearance still costs energy and awards experience. The club can earn a trophy while the player is on the bench.

These are prototype competition rules for the requested expansion. Remote ties use seeded goal rolls. Saved results cover the player's ties and the final. Cup histories are seasonal, with wins retained in the trophy list and carried to the family archive.

## Transfer fees, overseas registration and managers

A player retains their national team and can change domestic competitions before the first league match from age 18. Switching to a foreign roster changes league strength, membership, coach, schedule and award context. An overseas loan carries its parent competition through save and reload. At expiry the existing world simulation supplies the parent league’s next table. A first-club invitation can also cross borders.

The prototype prices a registration using overall, reputation and coach score. The club budget index funds transactions, with accumulated debits and credits carried across generations. Only weekly pay enters the player ledger. An accepted domestic pre-contract stores the quoted fee and blocks other registrations until settlement. Division, funds and wage limits are checked again. A release clause caps permanent midseason offers for the current one-season contract. It never compels a move.

The final three calendar slots switch overseas offers to a late buyer. Playing time is forecast. A club finishing bottom in an active division replaces its coach in summer, unless the scheduled handover is already due. Recorded appointments drive coach identity, trust, scouting and preferences. Earlier saves have no retroactive bills or dismissals. Existing AI swaps remain domestic.

## Scouting and recurring players

In the Unity career, country, academy club and intake year identify a player. Shirt numbers and match actor IDs remain local to each lineup. A domestic fixture stores 32 identity slots including reserves and keeps No. 7 under player control. Existing signed saves preserve incumbent preset references and begin exchanging players next summer. Older fixtures, international matches and standalone drills retain their existing registrations.

Each country reconstructs active cohorts in ordinal club order from the saved version and development curve. Each summer allows up to one same-age exchange if both managers improve their squad fit. Keeper, No. 7 and No. 9 slots stay on the existing succession schedule. The two exchanged players retire together. This keeps identity reconstruction bounded to the active cohorts through generation changes. Coach tenure follows the existing four-year schedule. Names are display labels and can repeat.

Career AI runners use current overall for acceleration and pace. Domestic simulated fixtures use a capped difference in starting strength while retaining the same random draw count. Foreign tables retain their historical scoring model. The Golden Meridian uses the strongest eligible starting squad member as each club’s simulated nominee and keeps the existing performance scoring. Encounter records follow opposing starters across transfers and are pruned after retirement. A successor inherits world rules and league history, with a fresh personal encounter record.

## The first shirt follows actual registrations

The first club is the first signed offer for this playable career. Older saves lacking that fact retain an unknown origin and keep their existing stories. Each successor records their own first signing. Track permanent departures at registration so loans and unfulfilled pre-contracts cannot create a betrayal. The old striker uses the club and intake year from the existing squad identity system. A new shirt holder cannot answer an earlier reunion.

Supporter memory already distinguishes a transfer from a broken promise. Quayside community shares each repair one step toward neutral, including any progress from the torn banner story. A donation preview copies the memory lists before changing them. An earned invitation offers a base-pay contract during a later opening window, subject to division, registration and selection checks. The ordinary offer list and its saved indexes remain intact. Manager departures follow the existing tenure calendar.

## Personality and career offers

A stable coach key selects a preferred personality without consuming match randomness. Matching the manager increases the trust earned for keeping a renewal promise. Club wage ceilings, transfer windows, brand exclusivity and reputation requirements still apply. These are prototype tuning choices in data/personality.json.

A campaign copies terms before changing its fee and entry requirements. Squad plans and transfer talks use existing value-type agreements. Offers reflect the leading trait before the decision, so a promise cannot change its own terms. No additional save fields or retroactive rewards are needed. Match AI and receiver ranking stay independent.

## Personality follows confirmed career choices

The latest eight eligible decisions determine a unique leader with at least three votes. Ties suspend invitations. The history stores up to sixteen codes so a future tuning change can expand the window. P means humble professional, S outspoken star, T loyal teammate and R controversial rival. The versioned value type and immutable string are safe to copy during session previews. Old saves start unclassified. A club move keeps the record while a successor starts their own.

One session per league season shares the normal booking, fatigue and contact rules. A new leading trait can change an unclaimed offer. Training with a rival adds respect without erasing the rivalry. Personality consumes no random draws and leaves match decisions alone.

## One reply per Terrace discussion

A match report or public bulletin owns its reply. A missing reply is unanswered (version zero). A confirmed v1 reply stores the words, reaction and effect summary so later tuning cannot change the record. An opening preview becomes a saved bulletin only after confirmation. Inner Circle posts remain private. A decision has no calendar or credit cost and never consumes an interview or sponsor performance target.

Use existing attention, active sponsor reputation, squad morale, Adi’s bond and Malik’s rivalry. A resolved personal rivalry stays resolved. The three-day window includes the event day. Matchday pauses input but does not extend the deadline. This is local fictional dialogue only.

## Offline football coverage

News and the Terrace read a single timeline. Keep the existing six match reports, including interviews, and a separate bounded list of twelve milestone bulletins. Merge by calendar slot, showing later events in the same slot first. Match reports remember whether Malik was a rival when the match happened. Rumours and provisional agreements stay separate from registration announcements. Competition and stage are captured before a knockout draw advances.

FootballMedia v2 upgrades v1 reports without inventing historical milestones. Older reports lack rivalry snapshots and use the teammate voice. Family and dressing-room posts are restricted to Inner Circle. Public stories carry a separate personal reply visible only there. Browsing does not advance the clock, change reputation, post externally or require a network connection.

## Career stories across seasons

Store the first qualifying incident of each kind in CareerCrises v1, a value type so calendar previews cannot commit events. Old saves begin empty and new incidents populate the history. A successor starts a fresh set. Keep the original 21 turning points intact. Merge the separate careerArcs catalogue into the same offer pool for live play. Apply existing priority, seeded ties, deferral, availability, cooldown and two-league-game rules.

The journal is the source of truth for the next chapter. A later season can offer one finale determined by the opening result. New promises snapshot their terms. Making peace changes the original club’s broken-word reaction only if it is still present. A correction repairs negative media reputation up to neutral. Afternoon recovery excludes routine morning sessions. None of these activities changes medical eligibility or replaces the separate family reconciliation conversation.

## Career correspondence

Use the first resolved conversation with Owen, Adi and Malik and the first kept or repaired personal evening as four independent story origins. Keep the original sender and club even when the player moves. A letter uses the existing city callback interval. A return needs both the interval and a season change since the reply. Replies cost no calendar time. The activity ending goes through the existing booking rules. A note closes the thread without rewards. Rivalry is attached to Malik, independent of the current squad shirt.

Version 1 keeps correspondence on the playable career. Older saves with resolved team conversations can start their letters on load. Do not infer a past club or date from the current team, or reconstruct an earlier personal evening without a reliable record. Children begin their own correspondence on succession.

## Local follow-ups belong to the current player

Each of Bea, Kit and Sol gets one two-visit story per player. An accepted first activity stores a path and slot. After the existing quiet period, a return waits for an available venue and drill. The seeded tie-breaker draws from eligible hosts without changing the world seed. The calendar charges exactly one session per accepted invitation. The second choice ends the arc, including when the player chooses a recovery walk. Ordinary visits can resume after the cooldown.

NeighbourHistory v1 uses value types so activity previews cannot modify the original save. A missing history starts empty. A new generation starts fresh. Nothing changes the relationship stage or spends credits. These are optional local activities outside the collectible event catalogue.

## Today uses the existing career schedule

The signed player's Today view presents a selection from the current slot. The schedule owns availability and action callbacks. Glasswater supplies venues, weather and encounters. Browsing changes a local index only. Entering the stadium keeps play, simulation and bench decisions explicit. No save field stores the card index. Reopening Today starts with the current priority.

This is a curated view. Keep the full schedule reachable for less frequent actions and preserve the non-gesture controls.

## One playable child per generation

Either child may be chosen, regardless of age order or adoption. The Family screen previews the intake year for each. A saved selection can change until retirement confirmation. Handover remembers the other child as the new player’s sibling by year and adoption status, separate from the new player’s children. That sibling ages with the calendar and cannot take over play. Pre-existing designations remain valid. Earlier completed handovers without structured sibling data keep their original archive.

## Family evenings and siblings

Use a deterministic weekly invitation among existing friends, committed partners and children. Romance and marriage stay on the existing adult After Hours route. Agreeing reserves a promise and does not spend the evening. Attending uses a free evening. A calendar advance across Friday's deadline applies one consequence and prioritises reconciliation the following week. Deep-copy the affected contact before applying trust changes so simulation previews cannot write to live relationship data.

Family planning remains available independently of relationships. The selected successor uses the existing birth-year and adoption fields. A second record can be swapped before retirement. Both paths use the same academy rules. Preserve the family story inside the retirement record. Three evenings with the children unlock one optional first-season film review with the immediate parent. It uses normal training time and costs. No inherited attributes or money. The sibling is archived and does not yet have a separately simulated career.

## Club dressing room

Keep the original first-season cast and conversations. The recurring club thread uses the roster member’s country, club and intake year, so replacing a teammate changes the relationship. Friendship and competitive rivalry are independent. Record confirmed relationship changes only at a club result. Training previews copy the pending plan by value.

GDD §12 gives morale a neutral value of 50, +2 per club win, −4 per broken commitment and a weekly step back towards neutral. Use it for dialogue and leadership readiness. It has no direct effect on match ratings, receiver ranking or coach selection weights. A voluntary passing challenge can earn coach trust. Captaincy is a career role with team talks and accountability. A change of club starts a fresh leadership record. Keep tuning in data/squadLife.json.

## Transfer window conversations

An optional conversation at midseason or season opening can improve renewal terms or open a fourth offer. Use a stable club, season and round hash to select a different current-division bidder. The existing offers and playable match RNG stay intact. Count calendar slots, including time advanced by skipping, with a hard stop at the next domestic kickoff. A signed pre-contract keeps the agreed terms after the bid deadline. The original wage and division checks still govern registration.

Record the manager’s identity at the conversation. Apply trust to that coach on registration, even if the club has changed manager. Preserve a club-specific supporter memory in the continuity store and show the latest reaction in Social. An unregistered bid or failed pre-contract creates no departure reaction. A loan is temporary and does not break a loyalty promise.

## Personal representation

Mara Vale is a single fictional representative available after club signing. The agent compares the existing projections, using wages to break ties in minutes and minutes to break ties in wages. Reviews are free. One confirmed counter per season and window type raises the weekly offer within the club’s room. The saved quote is keyed to the club and route. It cannot follow a replacement bidder or reduce a subsequent better offer. Pre-contracts still require end-of-season registration.

Agent trust is independent of coach trust. Derive it from completed paid jobs, registered agreements and settled sponsor targets. Older saves retain paid jobs and start the new counters at zero. The agent can propose a higher target for extra credits. Store whichever terms the player signs by value. Weekly bookings, standard deals and direct club signing remain available. No commission or real payments.

## Exclusive performance contracts

The owner requested sponsorships beyond the compact GDD scope. Retain optional weekly jobs and let a qualified player choose one exclusive brand. Store signed terms by value, keeping prior saves neutral with the default inactive partnership. Resolve only on accepted domestic player appearances, after the match report exists. Use the same personal goals and completed passes as the press system. Remaining appearances survive a club move. Bench and national results bypass the counter.

Keep sponsor reputation separate from interview results and cap its contribution before applying the existing overall limits. Cash posts once through the career ledger at the end of the term. No contract changes ball physics, player attributes or selection logic directly. Treat the gates and terms in data/lifestyle.json as prototype tuning. Brand names must stay stable for weekly exclusivity across saves.

## Lifestyle and paid appearances

Use the existing offline career ledger for fictional credits. The catalogue in data/lifestyle.json sets prices, driving age and campaign terms. Store the agreed terms with the weekly booking so later tuning cannot change the promised payout. The calendar advances only on attendance. A missed appearance expires unpaid at Monday rollover. A shared fee posts two entries for traceability.

Item indices are persistent save bits and atlas positions. Append or migrate explicitly before changing their order. Clothing changes presentation only. Vehicles affect event travel and rooms expose existing activities at home, preserving free alternatives. The age gate is game tuning.

## Football coverage and public promises

The offline phone uses the last six signed career fixtures. Record the opponents, score, competition, player contribution and bench status before promotion or a knockout redraw can change them. News uses existing offers for rumours. A signed pre-contract is reported as conditional until registration. The Terrace contains fictional comments generated locally from each result.

An appearance opens one interview for the next calendar slot. Answering is a free post-match action. Declining or letting it expire has no cost. A promise applies to the next club or international appearance and survives an unused-substitute fixture. The accepted target, reward, penalty and cap are saved so future tuning changes do not rewrite a promise. The bounded media contribution is included in the existing 70/30 national selection calculation through reputation. The separate press2 archive story is unaffected because no private footage is released.

FootballMedia v1 starts empty for existing saves and successors. Only the current player's recent reports are retained. Edit data/media.json and regenerate the offline catalogue with `python scripts/career_data.py --write`. The starting tuning is provisional.

## Glasswater weather and chance meetings

Weather uses the existing offer seed, week seed and calendar day. It can change at lunch. It never modifies match physics, activity costs or the random stream for other events. Visual motion uses unscaled display time, stops when the map is disabled, and stays static with reduced motion. Only outdoor views get atmospheric effects.

Chance meetings are optional afternoon activities. Matchdays, recovery gates and local windows take priority. A host or previously met resident can appear in a free district. A resident must be on their free day and outside the quiet period. Existing scheduled evening encounters are unchanged. The map uses a question mark for a discovery and an exclamation mark for scheduled events. Spontaneous meetings stay off the phone inbox.

The preview shows the normal activity and its costs. Confirmation checks the calendar again and books the underlying activity once. Walking away leaves the same meeting available until the slot changes. There is no extra relationship reward, save field or second time charge.

## Career phone

The phone overlays the current screen. Closing it restores the same view and map position. Opening a destination dismisses the overlay and uses existing career screens, eligibility checks and confirmation steps. The phone is available after signing, outside active matches, lessons, assessments and succession.

The live count is the number of available items in Messages. It comes from the same calendar slot, Glasswater guide and team conversations as Today. It is not an unread counter. The phone has no independent clock, save fields, network access or operating system notifications. Contacts use the existing relationship history. The calendar distinguishes the current invitation from tentative local plans later this week.

## Direct exploration of Glasswater

The Map tab opens the panorama at the current guide focus. Coordinates live on the illustration, so a landmark and its neighbourhood move together. The viewport clips the image and clamps travel at the edges. The thin bar shows horizontal position. The Guide retains the complete district list with all seven locations visible together.

A tap activates a target on release. Dragging, cancellation and a second contact suppress activation. Interior markers reuse enabled actions from the same activity list. Booking, event eligibility and fixture gates stay in their existing screens. Swiping to a neighbour is free browsing. No pan or zoom state enters the save.

## Local calendar and returning hosts

The seven weekly windows are ambient scenes tied to existing sessions. Booking the corresponding activity from any route counts, including an automatic timetable. Other choices that advance through the window close it. Inspecting a preview, declining without advancing or opening a conversation has no effect. Matchdays, medical restrictions and unavailable sessions suppress these scenes. Existing major invitations retain priority.

LocalHistory v1 is a value type on AcademyWeek, so preview copies cannot mutate the live host records. Each host remembers just the latest signed one-based slot. Positive means joined, negative means expired and zero means unknown. Absent history upgrades to an empty record. A successor starts fresh. The calendar uses no random draws and offers no additional rewards.

## Glasswater venue scenes

Each district uses a cell of one original two-column, four-row texture. Home selects the rented flat from the week’s existing housing flag. Rows run from the top of the painting, while Unity UV coordinates start at the bottom. Insets keep the adjacent painting out of the sample.

Local hosts give directions through existing career screens. They have no relationship scores or saved state. The scheduled resident takes priority at their district, and matchday retains its fixture gate. The city guide still owns routing. A district painting represents the neighbourhood, so a specific story may take place nearby.

## Glasswater city map

Today and Map build a read-only GlasswaterGuide for the current slot. It groups the existing story, personal and After Hours locations into seven districts. The saved calendar and encounter rules remain authoritative. The guide carries no saved location or additional random state. Selecting a district is free. Existing confirmation screens still apply the time, travel and credit costs. Only personal outings with a distant route use the existing travel rules.

Use the original Glasswater city panorama as the backdrop and label districts as schematic destinations. The home updates to a flat while renting. At the café the family table is the existing free evening dinner. Shops expose the existing budget, camera and housing options. Social characters appear through scheduled encounters. No extra purchases, relationship shortcuts or training bonuses are added.

## Personal plans and fictional credits

Use the signed player's existing calendar and credits. An optional afternoon outing can consume the evening for travel. Local plans, a one-use weekly pass, a home screening or a walk from the apartment preserve that evening. The travel rules apply to the personal events introduced here. Keep existing free club training available. A film screening goes through the normal film booking and practice limits. No purchase adds ratings directly.

Use the GDD prices. Treat the apartment deposit as refundable. If a player moves out after using the shorter commute before Monday, settle that week’s rent from the refund. Otherwise return the full deposit. This prevents repeated move-in and move-out from providing free travel. The camera and housing belong to one career. An older save starts with no purchases and its existing balance.

Keep the latest 24 ledger entries and 12 personal scenes, plus completion IDs for callbacks. A private decline closes the week's personal invitation without charging or using time. Preview copies isolate the ledger, journal and training effects. Selection uses the offer seed and week, independent of match random draws. The family move happens once. The school concert uses a prototype school-age window of 5–17. Event amounts outside the GDD are prototype tuning in data/lifeEvents.json.

## Career turning points across seasons

Reuse the existing two-appearance commitment, reward and journal system. The five new events use the original catalogue format with one optional truce flag on a route. The flag travels with the accepted terms so tuning changes cannot silently turn an unrelated target into reconciliation. Keep a short context string with the commitment and copy it to the outcome. Preserve independent After Hours decisions when ending a shirt contest.

Track only the most recent former club. Registration and returning from a loan change this field. A coach change comes from the tenure transition during a league rollover. A change of club clears the manager invitation. No retroactive club or manager history is guessed for old saves.

## Weekly club sessions and mentor changes

TL010-A rotates a single optional invitation over four calendar weeks, alternating the current No. 9 and the current head coach. Each answer checks the slot and the contact again. A decline closes only that week. A booking uses the normal afternoon activity, including fatigue, energy, selection, technique practice and outstanding promises. There is no additional relationship currency. The last drill per contact uses a separate invite/ key in the existing career continuity record. A returning contact can remember that session without giving their replacement the same history.

The prototype assigns the court technique contact to the coach tenure and the two striker contacts to the No. 9 cohort when each story is visited. The simulation can detect a changed contact, not why they left. In that case a letter introduces the usual live attempt with the same success rules. Older saves without an origin retain their original instructions. No origin is inferred from today's squad.

## Story decisions and match memories

Keep the 48 supplied events and all exclusions intact. Attach one optional session to each of the 16 branch IDs. A booking can satisfy more than one request for the same session. A preview never counts as a booking or a missed visit. Record missed opportunities by event ID and keep the catalogue out of saves. Show the location of an upcoming invitation after two missed slots when hints are on. During the optional retirement week, keep prerequisites, exclusions, medical restrictions and fixtures in force.

Resolve the request after the next domestic match. Allow one extra fixture for a bench appearance unless the season ends. Store a signed-off written memory for each branch even if the player simulated the match. Reuse existing training effects without adding XP for a story.

Keep one latest eligible attacking decision per player and one from the immediate parent. Store the live match state because intervening decisions change positions and possession even at the same seed. Restart the input clock for practice and stop at the next decision, stoppage, celebration or six seconds of match time. Practice bypasses career writes. The latest available film can predate the latest written memory, so show its own season, round, minute and opponent. No simulated decision is substituted for missing film.

## First-season dressing-room conversations

TL010-A adds optional, character-specific conversations outside the collectible catalogue. They keep a snapshot of the score, a recent match incident when available, the reply and an objective. Settle the promise once on the next domestic fixture, including a bench result. Training promises use actual bookings. A substitute cannot claim a replacement’s goals or passes. Practice previews copy pending conversations before predicting activity effects.

Team bonds and rivalry feed the existing After Hours relationships without consuming any of their scripted meetings. The guest session still costs time and energy. Keep one note at succession and leave first-season promises, trust and relationship progress with the parent. Relationship hints follow the player’s preference.

## Academy entrance trial

For TL009-B the academy signing flow opts new players into an assessment with three independent 3D episodes. Leave existing signed careers and generic league simulations alone. Store the intake version and episode in AcademyWeek and the live practice snapshot in the same save. Verify the slot, episode and seed before grading. Automatic timeout choices never earn credit.

The GDD specifies two successful episodes. Prototype minute caps are 30 for development, 60 for a squad trial and 90 for three passes. The opening assessment uses no calendar slot, XP or technique credits. Normal training costs apply to suggested practice. Mirror the layout and change the seed on retries. The first four-game review supersedes the trial, so a missed intake cannot block a career.

## Selection and agreements

TL009-B uses the GDD review weights. Prototype selection thresholds of 40, 50 and 60 grant 30, 60 and 90 minutes respectively. Lower scores send the player to open training. Two qualifying drills earn a recall. Guest sessions spend a standard session and are limited to one per four club fixtures. Coach trust follows a club and tenure. Rehearsals follow a specific teammate. Personal role practice stays with the footballer. Social standing unlocks training choices without adding selection points.

An unused substitute gets an abstract seeded team result without individual stats or experience. Domestic fixture count remains the calendar cursor and unused games are subtracted from appearances. Existing saves default to unrestricted selection until review. Selection state has its own version inside AcademyWeek.

A midseason deal reserves the single player’s next registration. The current squad finishes the home-and-away calendar. After promotions, validate the destination, division and weekly bonus before making any registration changes. The bonus cap is one eighth of the existing budget index. A failed move preserves the original club on base pay and reopens negotiations. This is a simplified wage model for one playable winger. A complete club payroll and AI bidding remain separate work.

## Season continuity and career saves

TL009-C keeps an independently versioned continuity record inside AcademyWeek. A pre-existing v3 save starts recording at its first new rollover. Never invent old title winners. Save domestic clubs after promotion and relegation, before repositioning the user's club. During retirement, finish the remaining fixtures on the existing table, then simulate complete seasons. Checkpoint the next year after every summer. Use the same operation for one year or the entire jump.

Club timing is a compact approximation. The number nine's club, nation and academy intake identify the partner. A return restores timing only for the same person. The successor receives club history, not the retired player's relationships. Prototype assumptions are a 16-person rotation with one replacement per year, four-year coaching cycles and a budget index moving halfway toward a finishing percentile scaled from 50 to 150. TL009-B now uses the latter two for offer terms and coach preferences. These models do not change match ratings, exhibition records or authored character appearances.

## Family technique archive

Save a bounded sample of actual mastery play in career data. Up to 182 frames per clip capture the player, marker or keeper, ball and height. Replay reads positions directly so later match tuning cannot change the historical result. Coach examples use a separate seeded practice session. Older mastery records create a written cue at succession if footage is unavailable.

In the successor’s first season, one immediate-parent lesson can open an ordinary trial. The alternative closes early family access while retaining all recordings. Neither path grants ratings, chemistry, mastery or equipment.

## Mentor invitations

Use journal IDs court2, partner0 and partner1 as evidence of a completed encounter. A one-attempt live session at the ordinary booking cost is the mentor demonstration. Success opens the same two-of-three trial as regular training. Failure preserves both options. Technique book version 2 adds the active mentor flag and an access mask, keeping version 1 training counts and equipped slots intact.

## Career technique progression

Keep a versioned technique book on each AcademyWeek. The existing story reward strings remain separate. An older career without a book starts with empty slots and keeps its stories and ratings. A new generation starts fresh. Old matches already underway keep their previous controls until the next kickoff.

Successful live bookings count towards discovery. Body feint requires two shoulder checks, Step-over three shield and pivot sessions, Curled finish two finishing sessions and Chip three. For the two extra dribble variants use two receive-across-body sessions for Cut and two shield and pivot sessions for Stop and go as provisional tuning. Simulated sessions preserve normal gains. A booking charges once up front and saves the active attempt. Resolve one result for the matching slot, session, technique, attempt and seed. Free practice has no progression path.

Each trial uses the existing 3D match controls. Two of three successful attempts teach the move. Measure separation along the actual dribble exit. A shot must score using the selected method. Snapshot up to three learned moves at kickoff. Finesse and Chip are the two shooting specialists. Ordinary shots, passes, carries and shielding remain available. A fixture credits each equipped move once on accepted completion. Three successful fixture slots earn Reliable. Six and a mirrored trial earn Mastered. Career slot numbers are unique within a player's calendar.

These six skills use a training route. The other catalogue entries, mentor shortcuts, family clips and separate accessible coach assessments remain open.

## Dribble training preset

Offer three moves on the existing Feint control during playable ground possession in training. Tapping still triggers the body feint. Sliding through a fixed tab selects a move, the stick supplies the exit, and returning to centre cancels. The timer keeps running. Training uses a temporary preset because the GDD reserves career techniques for earned loadout slots.

Use twice the current dribbling rating plus agility and balance, divided by four. This changes setup time, first-stride acceleration and ball separation. Cuts favour lateral movement, stepovers delay a diagonal release and stop-and-go has no false lean. The same marker read, tackle and recovery logic applies. No extra random roll or permanent unlock. Prototype tuning needs comparison on a phone.

## Reading a body feint

At 60 Hz the carrier shows a lean for 12 ticks. The nearest eligible outfield marker on the goal side reads the lean once after six ticks. Inside 2.75 m the marker steps towards an exposed ball within 970 mm, follows the lean when already travelling across towards it, or holds a goal-side lane. Use current body geometry, velocity and ball position. Never inspect queued exit or steer input. Store the marker slot, response and target until recovery. A change of nearest defender does not transfer commitment. Existing possession and foul rules still apply.

Neutral taps sell inside and leave outside unless within 2.5 m of that touchline. Explicit lateral input selects the exit. The lean keeps the ball close until the exit. These thresholds are prototype tuning. The additive fixture fields default to no commitment on legacy snapshots. There is no change to the career save envelope or random sequence for the read itself.

## Close duel visibility

Use distance to the nearest active opponent for a smooth camera lift during ground possession in the attacking view. Lift starts inside 2.6 m and peaks at 1.25 m above the normal camera with a 1.35 m lateral offset and 15° of compensation towards the carrier. Preserve the shoulder scan, broadcast, goal aiming, defensive camera and reduced-motion framing. Draw a passive ring at the projected ball when the sightline passes close to a player's body. A cylinder is a cheap approximation and can flag an open gap between legs.

During controlled touches use the boot sole’s heel and toe to correct the support leg vertically. Nearby defenders crouch and move a boot towards a reachable ball in front. This visual cue cannot win possession. The original simulation decides outcomes. No change to the save schema.

## Turning and shoulder contact

Drive the carrier’s facing from the existing accelerated velocity during manual close control. Cap rotation at roughly 7° per tick when running or 14° when planting. Use the preferred foot to break ties on an exact reversal. Looking around remains independent. The touch point follows this body direction, so the ball cannot instantly switch sides on a reversal.

Use an initial 540 mm separation target against opponents during active touches. Limit positional correction to 100 mm per pair per tick. Remove closing speed along the line between the players while keeping tangential speed. Split correction evenly unless shielding, when the carrier takes one third. Resolve in slot order without new random draws or save fields. These are tuning assumptions. This is a local duel rule and does not handle team-wide collisions.

## Footwork and manual possession

Keep the possession anchor for passes, shots and restarts. During manual close control, derive a separate point in millimetres from body facing, preferred foot, touch duration and stick weight. Use that point for defender reach and the 3D ball. A shield shortens reach only when the carrier stands between the marker and ball. This keeps a face-on challenge possible. The 320–1450 mm leads and 1550–2750 mm push distances are prototype tuning.

Store stride phase per player and lock the tackling leg and target at commitment. Unity blends poses from this state without feeding frame timing back into possession. Old snapshots can begin a new stride. Lane-only push commands retain their previous distances.

## Keeper movement and defensive contact

Read the travelled shot after 12 simulation ticks. During league play a set keeper has 650 mm of collision reach. Extension grows to 1260 mm over ten ticks, reduced for high contacts. Predict up to nine ticks of lateral movement and keep the staged drill horizon at six. Preserve contact height and lateral offset while the ball rebounds. The animation uses these readings to drive torso, hip, leg and glove placement. Each glove uses the rig’s two arm segments. A catch stays at chest height before distribution.

In league play an outfield block at 350 mm per tick or faster spills back into play. Lateral offset sets the deflection direction and the blocker needs 18 ticks to recover. Softer blocks stay controlled. Preserve offside eligibility and the original attacking team until the next touch. Reuse the loose-ball race and second-chance rules. Shot origin and contact time keep the camera behind the shooter until the rebound is claimed. The camera lift is disabled for reduced motion. If a defender collects a rebound from the player’s shot, the game shows the collection using a contact snapshot before returning overhead. Playback does not advance the simulation or grant time for another input. Added fields store contact observations, with no change to the GDD or player controls. Old saves lack the original contact geometry for a rebound already in progress.

## Finishing in traffic

In league open play, AI attackers sample three lines across goal. Active outfield defenders can close them. Keep the keeper in the save calculation and the nearest-player pressure check. Compare angle and room at the moment of release. Require at least two open lanes to shoot. A ball below 1.5 m can be settled or passed rather than forcing a header. When a shot is poor, check a nearby onside teammate with a clear route and better lanes or a more central position. Recheck the goal after controlling the ball. A blocked attack can recycle to trailing support.

This replaces the random open-play attempt gate. The seeded strike, save, manual shot selection and staged drills retain their separate rules. The optional FinishRead event records released AI decisions without adding serialized state. Position checks use the simulation snapshot. Full perception, individual decision tendencies and rehearsed movement are still separate work.

## Defending central space during delivery

Open-play coverage now uses the flank at release through the flight of a wide ball. Centre backs shade the near striker and far runner. Fullbacks follow inside runs and the holding midfielder stays with the late runner. Press and cover still take priority.

After 18 observed ticks, one available outfielder can break towards a reachable point on the projected path of a wide ground delivery or a forward ground pass into the central attacking area. Use the travelled line and a 30-tick horizon. Allow six ticks to turn when moving away. Normal movement, recovery, dismissals and swept ball contact determine the outcome. Keep the manual winger under player control. This planning adds no saved state, forced turnover or scoring limit. Practice scenarios retain their staged behaviour.

## Wide attacks and the second run

In open league play, the near fullback advances outside when the winger has the ball or is receiving it. The far winger keeps the back-post route. A midfielder trails the attack while the opposing holding midfielder shades the cutback lane. A pass from No. 7 into the outside run gives the player up to 72 ticks of real-time steering with the existing stick. The player can stay wide or cut inside. Without input the winger moves inside. The saved returnRunUntil tick defaults to zero on older saves and the live receiver and team must still match.

AI wide play checks the outside lane, pressure, depth, offside, the trailing lane and space around the striker. It can wait or pass out when there is no delivery. A ground cutback leads the chosen runner by 12 ticks, with a backward distance between 2.5 and 15.5 m. The automatic suggestion rejects screened runners. A player can override it and risk interception. Keep staged practice and dead-ball depth at 6.5 m. This covers the base action. The GDD's unlockable Driven cutback remains separate.

## Winger receptions and pressure

The overhead view stays active for routine league touches. In a full manual fixture, open a choice for pressure within 3.4 m at receipt, aerial balls, a run into the final 19 m, steering, a call, a requested reception, a rebound, a recovered push or a counter. A closing opponent within 1.25 m can turn a quiet touch into a duel. Existing explicit touch follow-ups keep their own timing. Outside the defensive third reduce passive defensive interruptions to goal-side approaches within 1.15 m. Active steering and deep defending retain 1.6 m. Recovering players must reach a shoulder to win a manual carry.

At 12×, the GDD's 1.2 s would otherwise last 100 ms. Stop accelerated stepping at 72 remaining ticks of an eligible targeted pass, keep the ball moving at real time and allow either shoulder to request a decision on contact. The saved readIncoming flag defaults to false for older fixtures. A glance requests control even when no runner is visible. A quick pass still needs a valid observation. Key moments retain their normal eligibility unless the player calls or actively reads a delivery. This first pass uses the assigned receiver and flight time. Prediction of reachable deflections and pre-contact foot selection remain open.

## Far-post movement

In league play the winger opposite a wide attack moves inside towards the back post, holding behind the offside line while the teammate on the ball is out wide. Manual steering remains in control. AI high deliveries can choose the far winger if onside, in position and free by at least a metre more than the striker, or if the striker is unavailable or offside. The actual ball flight and interception tests still apply.

## Defensive shape in league play

The closest outfielder when pressing tracks the carrier from 1.75 m goal-side, shading the inside route. Cover sits 5.2 m deeper and fullbacks track wide runners. Snapshot the incoming stride before moving either team so array order cannot give one side foresight. A short committed press depends on the seed and possession start. Controlled ground challenges require reach and a goal-side position, with at most one attempt per 72 ticks in that possession. The additive nextChallenge field defaults to zero on old saves. Earlier saves can resume but future results can differ after this change.

Closed passing lanes and unrequested immediate returns cost points when choosing an outlet. Under pressure AI carriers move sideways and favour cutbacks. Only the automated league decisions use this tuning. Practice and explicit tackle inputs keep their separate resolution. League defensive prompts require a goal-side approach within 1.6 m. No tackle quota applies. The [2024–25 team tackles won table](https://www.statmuse.com/fc/ask/team-with-most-tackles-won-premier-league-2024-2025) provides a rough scale. Provider definitions and this simulation's direct changes of possession differ.

## Shoulder checks and passing

Use the actual view, an eye-direction check and projected torso occlusion to capture observations. Display pressure and runs only while looking. Do not add success bonuses or reset the decision timer. The number on Pass identifies a selected receiver. A neutral pass within 90 simulation ticks uses the observed position plus the original 12-tick lead. Recheck identity, dismissal, expiry and possession before committing. Explicit directional input overrides the quick return. The drill retains its single observed return target. The full match still supports the existing nearest-player fallback and manual target selection.

## Shared winger inputs and visible outcomes

Use shared panel distances, joystick aim and charge timing for both 3D experiences. Retain the drill’s observed return pass, alternate presets and guided follow-up. Full matches select among eligible runners. Direct taps and holds share the pass pad. Specialist deliveries retain the picker. A long Touch drag explicitly requests a knock-on so full joystick travel still permits a controlled dribble.

Capture a presentation frame before a restart or change of owner can replace the play. Stop the presentation clock from advancing the match during the reaction. Display the committed result without replaying physics or drawing random numbers. The save records the real match state and omits the temporary reaction. Rebounds remain live. Tests compare the resulting state against a second run with no observer.

## Career level and match pace

Owner-requested extension to GDD §12. Award XP once at the accepted result boundary for competitive club and international games, including simulation. Progress is individual, with no retroactive backfill. A new generation starts fresh. Existing saves default to level one with zero XP through additive fields. The first result awards a one-off 100 XP bonus. League appearance, win and 7.0+ rating pools are 420, 140 and 140 per full season, distributed with integer remainders. International games pay 20 plus five each for a win and a 7.0+ rating. Each level grants one permanent outfield point. Thresholds rise from 100 by ten per level to 200. Preserve earned practice, require explicit confirmation and block spending from 80 onward pending mastery.

For live runs, resolve pace by actor ID including substitutes. Academy uses the career player's own attributes with squad templates for the other runners. Exhibition uses its saved roster. Old fixtures without pace data use neutral ratings until the next kickoff. The reference top speed of 145 mm per tick at 60 Hz is 8.7 m/s. Compare the [laser sprint study](https://pmc.ncbi.nlm.nih.gov/articles/PMC4327365/) for a scale check. Acceleration, distance fatigue and the 93% full carry ceiling are playtest tuning. The same acceleration budget pays for turning. A push locks the kicker out of contact during ball flight while preserving stride. Tactical formation movement and delegated play retain their own positional speeds.

## Turning points · TL010-A

Choose one eligible story from the saved career, with a seeded draw for ties. Store accepted terms on the week so content edits cannot change an outstanding promise. Only committed bookings and league results advance objectives. Settle before the coach review and season rollover so the next window can honour scout and renewal rewards. Save version 3 accepts versions 1 and 2 without inventing a history. Keep the original reference events and evening encounters separate.

## After Hours · event-led relationships

Keep the existing ordered friendship decisions, add personal chapters and calendar dates, and leave the preview save independent. The same resolver chooses and revalidates an evening offer. It uses story history, calendar, football context, cooldowns and a seeded tie draw independent of fixture randomness. A declined evening leaves the slot free. Choosing a platonic relationship prevents new dating offers from that person. The character record is read-only. A fresh protagonist inherits no relationships. See [Glasswater](Glasswater.md).


## Career load and match pacing · 27 December 2026

Preserve the GDD costs of booked sessions. Scale domestic match practice by 14 divided by the current season length, carrying fractional half-points per skill within the league year. This prevents extra league fixtures from multiplying the reward for a recurring action. Extra training weeks still provide more opportunities. Keep international rewards separate. Version 2 accepts version 1 careers as healthy, using the same storage keys.

A single Sunday assessment after four club appearances introduces the two-day scripted knock. Reduced setbacks suppresses that assessment. Training and match minutes remain separate. One point of extra load per 15 seconds of player-controlled sprinting is provisional. Match selection limits are enforced at the playing clock boundary. For this prototype a substitution happens immediately, including during live play.

The shared pressure clock gets one second to read the field plus 2.5 times the earlier pressure duration. Aim and power do not reset it. Match practice and the career use the same inputs. The career dock separates daily decisions, table, international football, story and long-term player progression. A saved fixture resumes through Today.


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
