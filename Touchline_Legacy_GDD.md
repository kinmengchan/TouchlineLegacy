# Touchline Legacy
**Game design document  •  0.3  •  25 December 2026  •  Working title**

> Your parent is remembered for a goal in the cup final. On your debut the same chance falls to you. This time the keeper stays home and a teammate is free. Do you try to recreate the goal?

A single player football RPG about seeing the next pass and living with choices for generations. Play a footballer from academy selection through retirement. Take over as their child in the same evolving world. Each generation gets its own ambitions, position, abilities and rivals.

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

## 02   A playable opening

Open in the 87th minute at Glasswater. The parent, a veteran right winger, hears the crowd rise. On the 2D pitch the midfielder turns forward. Steer the winger into space. A quick look inside reveals a striker checking short. Hold width, come short or run diagonally. Play resumes immediately on commitment.

As the pass approaches, the view drops to eye level. Look over the shoulder while it travels. The nearest defender may follow, hesitate or screen the inside lane. Cushion it, let it run or release first time. If the fullback overlaps, choosing a pass immediately opens a second decision about where to run. If the defender cuts it out, recover or press. The whistle ends the career, even if the move failed.

At home, select one memory to share. A successful move becomes a film lesson. A mistake offers a chance to teach recovery. A generous off-ball run can earn a former teammate's introduction. Archive the actual replay and record who was involved.

Open the character creator (§15). Keep the suggested family resemblance or design the child from scratch. Choose the child's position, preferred foot and personal ambition. At the trial, the coach sets up a variation of the parent's final move. Reverse the defender's behaviour. Let the child recognise why copying the parent could fail. After the trial show the two clips side by side, with an option to hide family comparisons.

**Prototype shortcut.** A prepared family save has a 38 year old parent and a 16 year old child. The first playable trial uses a winger. Other positions unlock as their scenario sets are built.

## 03   Match language

### From movement to a decision

On the 2D pitch, highlight the controlled footballer, ball and direction of attack. AI controls teammates and opponents. A run affects passing lanes, marking, the chance of receiving a pass and the options available at contact. A call signals intent. The passer can still choose a better option. Track decoy runs and defensive cover even when the ball never arrives.

**When to enter 3D.** Each simulation tick, predict where the ball and footballer could meet using velocity, turning time and acceleration. Start with the existing 1.2 second receiving window. Use the following checks in order.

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

**Touch controls to test.** In 2D, drag on the left to steer, release to slow, and use right-side sprint and call buttons. In 3D keep movement on the left, swipe right-side space to look and tap either shoulder control to glance. Show only feasible actions near the thumb. Tap a teammate to pass or choose shoot, carry, shield or a directed touch. Offer tap power presets, optional hold for power, mirrored controls and adjustable sizes. Keep the ball and nearby defenders clear of the controls. Stay in one orientation through the transition.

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

**Revision note.** Version 0.2 supersedes the desktop-first platform and controls in version 0.1. The original winger fixture remains a regression test. The separate project kit's engineering brief and backlog still describe the earlier desktop camera sequence. Apply this mobile sequence when revising those implementation tickets.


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

**Art direction to test.** Compare stylised semi-realistic, cel-shaded, animated feature and simplified low-poly versions of the same academy winger and veteran parent. Keep pose, kit, camera and lighting consistent. Check family resemblance, facial expression and readability at phone size before selecting a style.
