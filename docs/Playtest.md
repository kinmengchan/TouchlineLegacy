# Touchline Legacy · Glasswater preview

The offline Android playtest includes an 11v11 exhibition, a scenario review, the original guided drill and After Hours stories. The match is a prototype. The career, character editor and family succession are still in development.

## Academy Career

Choose a region, then a country. Review three club offers, exit and return to verify the same offers. Sign one and look for your club in the weekly header, league table and match result. See [World football](WorldFootball.md) for the Malaysia call-up route, cup schedule and league directory.

Start on Monday at 16, with 80 energy, 70 sharpness and 150 credits. Tap a booking to see its effect. Confirm to spend that slot. The evening forecast includes sleep. Repeat training earns half practice that day. Ten points raise a rating below 80. Mastery above 80 is pending.

- Try Monday recovery, the afternoon shirt invitation and an evening in After Hours. One conversation choice uses the evening. Career relationships are separate from the standalone preview. Dates require both characters to be adults. Check **My story** for visited locations and family collection progress. A completed exclusive choice closes its alternative.
- **Advance to next fixture** follows club duties and recovery, skipping optional invitations. Pick **Play key moments** or **Simulate match**. Pause a career fixture and return to the academy to resume later. A completed result updates the league and sends you to Saturday evening. Check **League table** for the next opponent. Check both home and away against every opponent. Malaysia has 22 fixtures, England starts with 46 and drops to 38 in D1.
- **Family** shows generation and age. At 18, evening family planning offers adoption and a biological child. On Sunday preview retirement, including an epilogue for a player with no child. Confirming replaces the active career. A local pre-handover checkpoint is written, with no in-game restore screen yet. The independent successor begins at 16 with a fresh balance and ratings. Years between generations are skipped in this preview.

## Season and individual honours

These are part of Academy Career. Match Review cannot earn practice, caps or awards.

- A completed match can award one practice point in each of two distinct skills. Scoring, completing a pass and making a tackle count, in that order. Monitor the academy record. Every four club appearances a coach review weighs role contribution, form, readiness and trust. Story callbacks refer to your previous choices. Read them in **My story**.
- **Career honours** tracks your form, goals, team results and competition level. The final league fixture settles the Golden Meridian and records the five finalists. 966 simulated standouts represent the 64 top divisions. Their club totals come from the season tables. Individual performances and remote international records are seeded approximations. This is an annual award with no permanent boost.
- To enter the world ballot, play at least ten club games with an average match rating of 7.5 or better across club and country. Outside D1 you must also win the World Pinnacle Cup, earn at least four caps that season and average 8.5 or better. A regional cup does not qualify a lower-division player. The separate Rising Star award requires age under 21, ten league appearances and an average of 7.5.
- Form contributes up to 40 points, calculated from the average rating above 5.0. First scale club wins and goals to a 14-game equivalent, rounding to the nearest whole number. Add international goals at full value. Each goal earns 1.5 points rounded down in aggregate, capped at 18. Team points include up to ten club wins, four caps, five points for a division title and seven for a regional or twelve for a world title. D1 contributes 7, 10 or 13 points by nation strength, D2 three, D3 zero. Equal totals use average rating, international goals and then name. Results live in the honours archive and family summaries.
- After the last league match, open **Compare next season’s offers**. Compare an extension, a permanent domestic move or a one-season loan. Review the club, division, projected minutes and weekly credits before signing. The window closes at the next season’s opening fixture. Skipping it keeps the club at the base allowance. Loan players return automatically after the loan club’s final league match, even if the parent club changes tier. Training and individual honours remain with the player.

## Match pressure

In Match Centre and career decisions, the closest active opponent sets the open-play window. At 1 m or closer you get 1.6 seconds. At 5.5 m you get 2.8 seconds. At 10 m or farther you get 4 seconds. Restarts get 4 seconds. The ticker turns red in the final second. Changing technique, camera or target does not renew time. With no choice, the player cushions, recovers defensively, or passes at a restart. A penalty or a selected shot that times out goes wide.

## Goal celebrations

Open **Play 11 v 11 → Player Studio → 07 → Celebrations**. Swipe on the model to rotate it. Use **Next** to check Double pump, Wings, Knee slide, Skyward, Jump punch, Salute, Side shuffle and Take a bow. Choose **Use for No. 7**, restart offline and check that the choice is marked Selected. **Rotate all eight** returns to automatic selection. Other featured players can preview the same moves.

Score in Penalty practice. Check that the scorer turns towards the camera, the goal remains on the scoreboard and **Skip** ends the two-second motion. In live play, skipping goes to kickoff. The delegated simulation and shootout have separate flows. Reduced motion holds the pose at tick 40. Check framing on a narrow phone and compare the planted feet against the grass.

## Run-ups

Try Finishing, Penalty, Free kick and Shootout in Match Centre. Aim, charge and release as before. The command locks on release. Watch No. 7 take the last stride in open play (0.4 s), approach the free kick (1.3 s) or run up to a penalty (1.4 s). The ball waits on the spot until the strike. The extra time is presentation only. Pause suspends the approach. Loading a saved match at the start of a shot restarts the approach with the same strike.

After the README capture command, export the silent 8.5-second review to an unused output path with `ffmpeg -loglevel error -n -framerate 30 -i Logs/RunUp/%03d.png -frames:v 255 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart Builds/Review/Touchline-RunUp.mp4`.

## Kick motion

Open **Play 11 v 11 → Finishing**. Compare a pass to feet and a full shot. Look for a lower balance arm on the side-foot pass, then watch the opposite hand sweep forward on the power kick. In Penalty, compare Normal and Power. The four takes share the existing contact and foot-plant constraints. The motion review shows both cameras at quarter speed. The match clip plays in real time.

The source is the owner-provided [Anderson Rohr Soccer MoCap Pack 05](https://andersonrohr.gumroad.com/l/mocap_pack5). The creator permits personal and commercial projects and prohibits standalone redistribution, resale or repackaging. Keep the ZIP, raw streams and FBX files outside the repository. The game contains a compact adaptation for its own rig. Rebuilding requires the matching ZIP and Blender, playing does not.

From the root in a fresh Blender process, run `/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup --disable-autoexec --python-exit-code 1 -P scripts/bake_kicks.py -- ../Mocap_Pack_05_Soccer.zip`. The script verifies the source checksum, samples only Rokoko Default takes 08–11 and writes Assets/_Project/Art/Resources/Match/KickMotion.json. Run the README capture command to inspect the results with FFmpeg.

## Player records and match animation

Open **Player Studio → 09 → Player record**. Browse back to Adi Lim to see his After Hours connection. Full fixtures count once when finished. Resume keeps the same fixture identifier. Practice scenarios do not advance the exhibition. One local season represents 14 fixtures against the current exhibition opponent.

For motion review, use **Review All**. Watch the planted foot in Finishing, the landing in Aerial Duel and the recovery in Interception. Hold the aim panel open briefly before striking. Release commits the action before the visible approach. The contact preview is a silent cut of five Unity situations.

## Player Studio

Choose **07 → Edit look**. Tap a feature to cycle through its labelled options. Preview a smile or blink and rotate the head. **Undo** restores the last choice, **Reset** previews the original, **Cancel** discards the draft and **Save look** stores it on this device. Check the result after restarting. The fixture has one local user profile. To check squad continuity, compare **09** before and after playing. A substitute has a separate identity.


Open **Play 11 v 11 → Player Studio**. Select Glasswater 07, 08 or 09, or Kilnbridge 04 or 01. Drag across the model to rotate, or use **Turn 90°**. **Full kit** and **Portrait** switch the camera distance. **Run** previews the match stride. Turn to a side view to inspect foot placement. **Stand** returns to a resting pose. Return to **Match centre** to play. This viewer leaves the fixture and review marks untouched.

## Review the match

From the main menu tap **Match review / 18 scenarios** to bypass the academy entirely. Pick any situation by name, or tap **Start all 18** for a fresh pass from situation 1. Use **II → All scenarios** to change drills. Flags and completion marks are on this device, separate from your player’s career. The alternate route below resumes from unfinished situations.

Open **Play 11 v 11 → Review All**. The sequence starts at the first unmarked situation. **Retry** repeats the same setup, **Flag** marks a problem and advances, and **OK** marks the situation reviewed and advances. You can move on without waiting for the whistle. **II → Match centre → Review notes** reopens the list. Tap a row to revisit it. Marks persist on the device. A completed list can be replayed from the start.

| No. | Situation | Try |
|---|---|---|
| 01 | One on one | Compare a finish with a square pass. |
| 02 | Through ball | Use Through to lead the runner. |
| 03 | Finishing | Pick a target, cycle the shot method and adjust power. |
| 04 | Cross | Compare Low, Loft and Cutback. |
| 05 | Aerial duel | Head the ball or cushion it. |
| 06 | Interception | Tackle immediately. Watch the missed step, then compare with 14. |
| 07 | Penalty | Shoot at a high corner. |
| 08 | Free kick | Shoot past the wall or lay off. |
| 09 | Corner | Try a low or lofted delivery. |
| 10 | Throw-in | Compare short and forward options. |
| 11 | Goal kick | Watch the keeper release the ball, then play as No. 7. |
| 12 | Shootout | Take alternating penalties. Watch for early resolution or sudden death. |
| 13 | Rebound | Follow No. 8’s shot, then finish the parry as No. 7. |
| 14 | Close down | Jockey, wait for the second decision, then Tackle. Follow the loose ball and start a counter. |
| 15 | Screen pass | Choose Screen to cut out the return to the keeper. Retry with Recover to cover your own goal instead. |
| 16 | Beat the press | Drag Touch diagonally up and left until it reads Push. Retry to the right, then compare a feint or a close touch. |
| 17 | Pick a runner | Choose Through, select No. 8 and hold to 100% before releasing. |
| 18 | Advantage | Try shooting high left immediately. Replay and take a touch before the whistle. |

### Dual-thumb controls

Full 90 min, Key moments and all 18 scenarios use the same pad. The game waits at each decision. No time limit applies while choosing, aiming or charging.

- **Run.** Use the left stick while play is live. Hold Sprint to accelerate and tap Call to ask for the ball. In the attacking 3D view, swipe the pitch to look or hold a shoulder arrow to glance.
- **Receive.** Use the stick to choose an exit and tap Touch, or drag Touch directly. A longer drag selects Push. Drag beyond the cancel threshold to abandon it. Push starts a race for the ball. Feint sells the opposite lane. Shield protects the ball for one beat.
- **Shoot.** Tap Shoot. Move the left stick and release it to lock the gold ring on the goal. Move each axis independently. A short diagonal aims inside the frame. Continue pulling to reach a corner. Red warns that the requested target is wide or above the bar. Choose Normal, Power, Finesse, Trivela, Chip or Low drive. Low drive limits the target height. Hold the large Shoot pad until the gauge reaches the desired percentage, then release. Selecting Shoot commits the action. Sliding off or pausing while charging releases at the current strength. The ring warns at 85%. Hold past 100% and the strike goes wide automatically. The starting 75% is a preview. A new hold charges from minimum to full in one second.
- **Deliver.** Pass, Through, Low, Loft, Cutback and Clear use the same hold and release. Aim the stick towards a teammate or tap their number. The selected marker turns mint. Prev and Next include offscreen teammates. Through leads the receiver by 5.2 m. A tap selects the target without committing the kick.
- **Aerial and defensive actions.** Header uses the same aim and charge gesture. Control cushions the ball. Jockey, Tackle, Screen and Recover start defensive actions. Steer during the challenge.

**Check shooting.** In Finishing, compare 75% and 100% at the same corner. Repeat in Free kick and from a wide angle in Cross. Above 80%, open-play shot error increases. Pressure, movement, technique, range and player ratings also matter. The gold ring marks your request. Look for the support foot to stay planted while the striking leg swings through. After release the decision is final, including during the short wind-up. Aiming near both edges leaves less margin. Play again in standalone practice advances the attempt seed within this Match Centre session. Review All → Retry, Restart and saved replay keep their seed. Identical inputs there reproduce the same strike.

The separate Wide Winger tutorial retains its original lesson controls.

**Half-time.** Choose Request substitution, then Watch second half to leave the pitch. The replacement has a separate identity. The match continues and the simulation button is available. The original No. 7 cannot return.

**Standing challenges.** The gap is measured in metres. Jockey slows a runner when you stay close and goal-side. Tackle makes a single attempt. A miss leaves you recovering for 0.7 seconds. Screen moves into the return lane. Recover sprints towards your own goal. Use the drag pad to adjust a run. When you regain possession, select a fresh attacking command. There is no sliding tackle.

**Quick comparison.** Open **Play 11 v 11 → Rebound** directly. On seed 872101 the keeper pushes the first shot away and the clock pauses when you win the ball. Tap **Shoot**, aim upper right and release Normal at 75%. Replay with the upper left to compare the keeper’s recovery. The defence can also win loose balls during a match.

For the current No. 7, tap **Face** in Player Studio. Watch the expression settle, rotate the model and cycle back to Neutral. Check for a natural blink and that the mouth returns to its original shape. The earlier face comparison is historical. To see it, run `python scripts/face_review.py` and open Builds/Review/Touchline-Face.html. Switch between the portrait and profile and drag the divider. This uses the checked captures from the face pass.

**One feedback file.** Open the standalone Touchline-Shot-Review.html in a browser. It opens on the backswing, contact and follow-through. Select Player records for No. 9 and the two record cards. Choose Match contact to compare a pass, finish and header. The other pages include squad portraits, movement, three frames per situation and three match views. Rebound shows the parry, your decision and the follow-up. Select a row, enter notes and use **Download all notes** before closing. The page uses a separate in-memory checklist. It does not fetch marks from the phone or send data.

## Exhibition

Both match modes use No. 7 and the same two halves with added time. **Key moments** advances faster and delegates quiet play. **Full 90 min** lets you respond to routine involvements too. The yellow ring identifies your player. Drag Run to steer, Call to request a pass, or tap the speed button. In an involvement use Wide or Back to compare cameras. Drag the 3D field to look around. During a shot select a square on the goal, adjust power, cycle the method and press Strike.

**Simulate to interval** delegates your actions. Choose Take control to resume. Half-time waits for Second half. The local match slot saves on decisions, at five-minute checkpoints, on pause and when leaving the fixture. A new fixture asks before replacing a saved one. Resume from Match centre. Exhibition results do not affect a career. Use **Explore demo** for the separate first-person receiving drill.

## Try the break

1. Open **Explore Demo**. You control No. 7. Tap **Start run** to dismiss the brief. The clock starts with your first movement, sprint or call.
2. In **Close**, drag the left pad up. When the view changes to first person, lift your thumb. **Receive assist** guides No. 7 towards the pass. A fresh steering drag takes over. Swipe across the open field to look around or use **Scan**. In Guided timing, wait for the gold **2 / Choose** prompt. The ball keeps travelling to its original target. A late change of direction can leave you short.
3. Try **Follow** with the same run. Watch No. 4 move and see what No. 8 does with the central space. Use **Switch** to play the other wing.
4. Try **Delay** with and without **Sprint**. **Call** requests the ball. The passer makes the final choice.
5. Use **Retry same start** for a repeatable comparison. Open **II** to switch off Receive assist, change the shoulder controls, enable the last-seen marker, select untimed practice or return to the menu.

## First touch

Try **Close** on the right wing. The default **Guided** setting offers up to three phases.

1. **Receive** plays the approach at half speed. Lift your thumb to let Receive assist guide the run. A defender can still intercept.
2. **Choose** pauses just before contact. Take as long as you need. Look around or switch cameras, then tap or drag **Pass**, **Shoot** or **Touch**. Releasing a valid action resumes play at full speed. Cancelling leaves the choice open.
3. **On Ball** appears only after a successful Touch in Guided. The clock waits again. Tap **Behind** for a view of No. 7 and the pitch. A first-time Pass or Shoot skips this phase.

In Pause, tap **Timing** to cycle through Guided, Standard and Untimed. Standard gives up to four seconds of slow motion. Untimed stops when the 3D window opens, earlier than Guided. In Standard and Untimed you can tap the timer to play on.

- **Touch** on the right cushions the ball. Drag from the pad to choose an exit and release to commit. A longer drag pushes it farther. The gold ring shows your request, with a relative direction cue if the landing point is offscreen. Looking during a drag preserves the original direction. Drag well beyond the pad to cancel.
- **L / Auto / R** chooses the receiving foot. Auto favours the near side. A late switch may leave too little time. Lift your thumb from the movement pad to let Receive Assist help you follow the touch.
- **Pass** taps a return to the last observed position of No. 8 with a small lead. Look at him first. Drag from Pass to choose a ground direction and weight. Try waiting for him to move into space.
- Tap **Behind** in the upper right during the receive window to see No. 7 from behind. Tap **1st person** to switch back.
- Drag from **Shoot** in two dimensions. Up aims high, down aims low. Drag diagonally for a corner. Release over **Cancel shot** to abandon the gesture.
- **Shot queued** confirms the request. A defender can still cut out the incoming pass. **Shot / In flight** confirms contact. A shot or pass can replace a queued touch.
- Tap **Watch shot** after contact to see a half-speed replay from behind. Switch views or tap **End replay**. Retry clears the recording. It stays in memory for this attempt only.
- **Aiming / Tap presets** in Pause adds direction and weight buttons. Cycle the options before tapping an action. In Guided the goal grid controls the shot target.

## On Ball

Try **Close → Touch → Shoot**, then retry with a different choice. [View the four controls](captures/OnBall.png).

- Tap **Dribble** to carry upfield or drag from it for a short move relative to the current view.
- Tap **Shield** to turn away from No. 4 and move the ball to the far side. A defender who gets to the ball first can still take it.
- Tap **Pass** to return to the last observed No. 8 or drag for a directional pass.
- Tap or drag **Shoot** to finish after controlling the ball. **Watch shot** includes the setup touch.

The drill ends after this move. Dribble and Shield each run for up to 36 ticks (0.6 seconds). Continuous steering, held shielding, further combinations and open-field target selection remain pending. Standard and Untimed still end at the first action.

## Visit Glasswater

**After Hours** has 18 residents, including the football circle. Pick a person and make two choices to see the consequences. Friendship and rivalry can coexist. Ten adult characters have optional relationship paths. This profile saves locally and is separate from a career.

## Sound

**Settings** has separate music and effects switches. The original theme plays in the menu. Listen for the tap, opening cue and call on the pitch. Settings are local. No internet access is required.

## What would be useful to hear

- When did you first understand why a teammate kept the ball?
- Did the eye-level change help you find the pass? Was the timing comfortable?
- Which resident would you revisit? Did their response fit your choices?
- Could you distinguish the call from the menu effects? Did the theme become tiring?

## Shooting

In Guided, try a first-time strike at **2 / Choose**, then retry after **Touch** at **3 / On Ball**.

1. Tap or slide on the small goal grid. The gold ring marks your target. Pick either upper corner to aim just below the bar.
2. Choose **Normal** for a straight finish, **Power** for a faster drive, **Finesse** for inside-foot bend or **Trivela** for outside-foot bend. Changing feet reverses the curve.
3. Adjust **− / +** from 25% to 100% in five-point steps. The starting value is 75%. The Power technique and this strength setting are independent.
4. Tap **Shoot** to use the selected target. Dragging from Shoot overrides that target. A tap with no selection aims at mid-height in the centre.
5. Use **Watch shot** to compare the flight. Try Finesse and Trivela from the same wing at the same strength and aim.

These are practice controls. They do not grant any career unlocks. Standard and Untimed retain the quicker Shoot gesture.
