# ME-01 · Match simulation laboratory

## ME-25 · Repeat sprint checks

Seed 872101, league state at 85 minutes, full recovery between runs. Remaining capacity in seconds before further work, rounded to tenths. Actual duration is slightly shorter because time and sprint cost continue to accrue.

| Stamina | Fresh | 85th minute | 85th after 120 s sprinting |
|---|---:|---:|---:|
| 35 | 7.8 | Unavailable | Unavailable |
| 65 | 10.2 | 2.5 | 1.4 |
| 90 | 12.2 | 4.3 | 3.2 |

Measured using FullMatch.BurstTicks / 60 and CanSprint. A 35-rated controlled carry exhausted after 463 charged ticks. Holding for another 190 ticks left the total unchanged. After easing off and turning back into the pitch it rose to 480. These are initial gameplay settings, subject to phone testing.

## ME-24 · Corner finishing

Open 10 m shots, keeper reflexes 65, full charge, horizontal ±800 and height 900. Each row uses both sides for 200 seeds starting at 910201. Baseline from the ME-22 holdout contact sweep.

| Finishing | Earlier goals | Goals | Caught or parried | Misses |
|---|---:|---:|---:|---:|
| 35 | 60 | 46 | 126 | 228 |
| 65 | 90 | 60 | 110 | 230 |
| 90 | 190 | 116 | 66 | 218 |

All rows have 400 attempts. Lower finishing also produces more reachable shots. Miss counts alone need not increase at every rating. In the separate Power sweep, goals at 12 m fell from 32 to 25 per 200 and 40 m stayed at one. These isolated attempts do not predict goals per match.

## ME-23 · Follow-up checks

Across 20 holdout flank fixtures, 3,672 runs were available, 1,670 recognised, 1,060 selected and 1,001 reached. There were 40 recoveries, 41 overlaps and no confirmed decoys. The mirrored controlled case credited one decoy to No. 9 per half. Review frequency in live matches before loosening causal tests. The attacking sweep recorded 184 crosses and 184 shots across 20 fixtures.

Through-ball checks across 20 seeds per profile reached 1,273 of 1,388 at pace 55, 1,366 of 1,491 at 70 and 1,305 of 1,427 at 85. Completion remains around 92% in these selected final-third lanes. The profiles change several attributes, so these counts cannot isolate a pace effect.

## ME-22 · Career squads

Run `dotnet run --project tests/Headless -c Release -- --squad-sweep --holdout`. Simulate every scheduled home and away opponent with the starting squad and fixed player development. This is a fixture sweep, not a career progression simulation.

| League | Matches | Goals | Shots | Catches | Parries |
|---|---:|---:|---:|---:|---:|
| MAS | 22 | 52 | 508 | 129 | 72 |
| ENG | 46 | 106 | 1004 | 236 | 119 |
| FRA | 34 | 51 | 738 | 207 | 96 |
| USA | 46 | 94 | 1013 | 253 | 124 |
| SGP | 14 | 25 | 282 | 77 | 40 |

In four separate finals against France, Malaysia finished 2–2 before the shootout, Japan 1–2, England 1–0 and the USA 2–1. Each registered one cap and no club game. The separate three-season progression check uses controlled results, not these scores.

The open 10 m contact sweep scored 60, 90 and 190 of 400 attempts at finishing 35, 65 and 90 against reflexes 65. At finishing 65 the keeper reflex sweep allowed 108, 90 and 50 goals. In 20 manual duel fixtures there were 33 AI slides across 627 carries, 19 chops and 5 clean wins. A fixed drill produced 15, 19 and 22 successful timings out of 30 at skill 25, 65 and 95. These samples do not establish real-world scoring balance.

## ME-19 · Coordinated defending

Across seeds 910201–910220 (20 paired fixtures per policy), 40 scripted matches produced 52 handoffs, 80 double-team entries, 46 opponent slides and 1,213 quick outlets after losses. Fourteen outlets preceded an opposition shot inside ten seconds without an intervening recovery by our team or restart. The 40 key-moment matches produced 15 handoffs, zero double teams, 34 slides, 544 outlets and three such shots. These are phase counts, not causal claims. Test the wide trap manually with Shield near the line and a free central runner as a negative control.

Scripted scoring went from 94 to 69 combined goals, key moments from 78 to 73. All 80 CPU rows matched ME-18 on all historical columns. The five appended columns are handoffs, doubles, breaks, slides and breakShots. All isolated strikes were identical. The changes warrant human balance checks.

## ME-18 · Defender profiles

Run `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --defender-sweep --holdout`. Seed 910201 starts a single marker from the same coordinates for every run. At tick 30 (0.5 s) on a 45% forward carry, Press had committed to a slide. Screen was 263 mm farther inside and 208 mm deeper than Read. Neither had slid. On a full carry all three had committed by tick 30. Commitment does not establish who wins possession.

| Policy | Goals both teams ME-17 → ME-18 | Shots | Carries retained | Fouls |
|---|---|---|---|---|
| Scripted, 40 | 66 → 94 | 873 → 953 | 1169/1278 → 1079/1227 | 71 → 86 |
| Key moments, 40 | 74 → 78 | 853 → 901 | 289/299 → 263/287 | 98 → 100 |

Seeds 910201–910220. All 80 manual-policy rows changed. All 80 CPU rows and 14,400 isolated strikes matched exactly. Lower carry retention and higher combined scoring can coexist as lost possession changes the rest of the match. Review chances after turnovers, fouls and the frequency of slides on long touches before tuning difficulty. These fixtures do not measure human perception.

## ME-17 · Physical duels

Run `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --physical-sweep --holdout` for seed 910201. The first column changes one rating per experiment. Contact uses a strength 65 marker and equal opposing lateral strides. Positive velocity goes toward the marker. The separate 10 m reception uses the same prepared carry each time.

| Rating | Strength test, lateral mm/tick | First touch test, extra lead mm | First touch test, travel in 200 ms |
|---|---:|---:|---:|
| 30 | -13 | 137 | 234 mm |
| 65 | 0 | 76 | 252 mm |
| 90 | 10 | 32 | 252 mm |

At 65 and 90 the first 200 ms of forward travel tied. Ball separation still differed. The ratings do not guarantee possession.

Across seeds 910201–910220, all 80 CPU rows and 14,400 isolated strikes matched ME-16 exactly. All 40 scripted and 40 key-moment rows changed. Scripted goals went from 80 to 66 on 900 to 873 shots. Key-moment goals went from 84 to 74 on 922 to 853 shots. These are paired replay observations. Changed trajectories also affect subsequent decisions. Check human scoring and chance creation before further tuning.

## ME-16 · Slide and chop

For seed 872101, hold defender tackling and anticipation at 65 and try each flick tick from 6 through 35. Raising dribbling, agility and balance together from 25 to 65 to 95 produced 15, 19 and 22 retained chops out of 30 respectively. These counts measure a timing window, not a probability. Separate tests vary defender tackling, anticipation and recovery agility.

The first straight-only approach produced just one AI slide in 632 scripted carries. After allowing projected diagonal approaches, seeds 910201–910220 produced 653 carries, 60 slide commitments, 29 retained chop outcomes and 15 clean contacts. The remaining 16 include other outcomes or interrupted contests. The script flicks at a fixed delay. Human timing remains to be measured.

ME-15 → ME-16, same 160 fixtures. Both sides combined.

| Policy | Changed rows | Goals | Shots | Winger attack windows |
|---|---:|---:|---:|---:|
| CPU | 0/80 | 200 → 200 | 1760 → 1760 | 0 → 0 |
| Scripted | 29/40 | 74 → 80 | 909 → 900 | 3730 → 3835 |
| Key moments | 31/40 | 95 → 84 | 933 → 922 | 905 → 881 |

All 14,400 isolated strikes matched byte for byte. A slide can change subsequent possession and random draws in manual play. The observed score differences need a larger sample before tuning.

## ME-14 · Match atmosphere

Presentation-only changes. Seeds 910201–910220 reproduced the ME-13 fixture and strike CSVs byte for byte across 160 games and 14,400 strikes. The 20 paired checks passed. Unity PlayMode tests cover mute, new asset import, score context, saves, goal kicks, duplicate frames, a snapshot, delegated play and current teammate identity.

The deterministic source check regenerated all ten mono effects in a temporary directory. The 12-second scripted WAV reached 21,200 out of 32,767 peak. This checks headroom in the audition sequence only. Actual device loudness and crowd balance require listening tests.

## ME-13 · Flank behaviour

Seeds 910201–910220. The 160 baseline fixtures and 14,400 strikes matched ME-12 byte for byte. These baseline policies do not specifically probe lateral manual steering. Twenty paired matches also passed.

| Manual policy (20 games each) | Runs | Recognised | Selected | Received | Anticipations | Support plans | Recoveries | Decoys |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| ME-12 alternating carrier | 2395 | 1236 | 953 | 906 | 2009 | 5 | 0 | 0 |
| Change flank direction and recover | 3680 | 1629 | 1072 | 1006 | 628 | 37 | 36 | 0 |

ME-12 recorded 2,410 runs and 888 receipts on the first policy. Counts describe scripted input, including repeated runs on nearly every possession. Anticipation counts are assignments, not successful interceptions. The separate --decoy scenario uses a selected starting geometry and only outward steering thereafter. Exactly one route to No. 9 opened per half. Frequency in typical games remains unresolved.

## ME-12 · Movement

Seeds 910201–910220, alternating home and away. The movement sweep steers for the first 54 ticks on teammate possessions, alternating direction by carrier slot. All 20 games finished and reached the three-offer threshold. Of 2,410 offers, 1,235 were recognised, 940 selected and 888 received. All per-passer counts were ordered and reconciled. The 1,470 unselected offers retain process credit. This high-frequency script tests accounting, not typical player behaviour.

Separate ME-11 comparison with the existing policies produced identical fixture and strike CSVs across 160 fixtures and 14,400 strikes. These policies do not exercise the trained career partnership.

## ME-11 · Match personality

Same seeds 910201–910220 and policies as ME-10. Totals include both teams except individual attack windows.

| Policy | Fixtures | Shots | Goals | No. 7 attack windows |
|---|---:|---:|---:|---:|
| CPU | 80 | 1648 → 1760 | 187 → 200 | — |
| Full scripted | 40 | 812 → 909 | 71 → 74 | 3782 → 3730 |
| Key moments | 40 | 815 → 933 | 74 → 95 | 826 → 905 |

The 14,400 isolated shot rows matched byte for byte. A separate attacking winger policy produced 208 crosses and 221 shots over 20 matches, down from 331 and 256. Check whether the new approach narrows winger options too often. A separate full-match timeout policy produced 15 aerial choices for No. 7 across 10 of 20 fixtures. The comparisons measure the combined changes across these fixtures.

## ME-10 · Defensive intelligence

The 60-fixture creation sweep on seeds 910201–910220 now counts opponents who take possession directly after a delivery and separates other teammates from the intended receiver. Restarts and unresolved loose balls are excluded from those contact counts. Synthetic squads used ME-09 parameters.

| Through balls | ME-09 | ME-10 |
|---|---:|---:|
| Attempts | 4072 | 4071 |
| Intended player reached | 3898 (95.7%) | 3757 (92.3%) |
| Opponent took possession | 154 | 278 |
| Other teammate received | 19 | 32 |
| Direct shots | 537 | 472 |

Cutbacks led to 87 direct shots, down from 97. Total direct shots across the five pass types fell from 1239 to 1181. The separate 20-match attacking winger sweep increased from 303 crosses and 248 shots to 331 and 256.

| MatchLab policy | Fixtures | All shots | Goals | No. 7 attack windows |
|---|---:|---:|---:|---:|
| CPU | 80 | 1751 → 1648 | 199 → 187 | — |
| Full scripted | 40 | 888 → 812 | 90 → 71 | 3726 → 3782 |
| Key moments | 40 | 870 → 815 | 80 → 74 | 848 → 826 |
| Additional full scripted, seeds 930201–930240 | 80 | 1672 → 1592 | 148 → 152 | 7920 → 7522 |

The 14,400 isolated shot outcomes were unchanged. The additional paired check used the same pass and carry policy in a headless runner. Shot volume dropped in both scripted samples while the direction of scoring changed. Assess individual involvement and pressure across real career squads before further adjustments.

## ME-09 · Chance creation

Run `dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --creation-sweep --holdout`. The CSV counts open-play passes aimed beyond 17.5 m past halfway, targets offside at release, intended recipients reached and those recipients shooting before the next change of possession. The 60 delegated matches cover seeds 910201–910220 with team zero pace, acceleration and keeper skills set to 55, 70 or 85 against neutral opposition. These are synthetic profiles. Compare 04ecdf1 with the new engine using the same runner.

| Delivery | Attempts | Reached | Direct shots |
|---|---:|---:|---:|
| Pass | 27315 → 28156 | 23216 → 23362 | 838 → 429 |
| Through | 3299 → 4072 | 1699 → 3898 | 128 → 537 |
| Low | 1475 → 1516 | 230 → 425 | 63 → 71 |
| Loft | 705 → 633 | 621 → 545 | 137 → 105 |
| Cutback | 1434 → 2192 | 971 → 1587 | 0 → 97 |

Total direct shots rose from 1166 to 1239. Much of the increase for through balls displaced regular passes. Offside through targets fell from eight to zero. Selected through balls reached 95.7% of targets. Test defender reactions and passer error before accepting this as balanced.

Separate MatchLab run, same seeds and policies as ME-08. Totals are for both teams.

| Policy | Fixtures | Shots | Goals | No. 7 attack windows |
|---|---:|---:|---:|---:|
| CPU | 80 | 1580 → 1751 | 164 → 199 | — |
| Full scripted | 40 | 696 → 888 | 71 → 90 | 3754 → 3726 |
| Key moments | 40 | 815 → 870 | 78 → 80 | 877 → 848 |

The 14,400 isolated shot rows were byte-identical. The attacking winger sweep returned 303 crosses and 248 shots in 20 matches, previously 309 and 243. More shots for both teams did not translate to more individual decision windows.

## ME-08 · Final passes and keeper balance

Seeds 910201–910220, same policies as ME-07. Totals across 80 CPU and 40 fixtures per interactive policy.

| Policy | Goals ME-07 → ME-08 | Shots | Projected on frame | Saves |
|---|---|---|---|---|
| CPU | 166 → 164 | 1577 → 1580 | 774 → 770 | 503 → 508 |
| Full scripted | 71 → 71 | 696 → 696 | 332 → 332 | 236 → 236 |
| Key moments | 75 → 78 | 812 → 815 | 425 → 433 | 247 → 246 |

The scripted policy passes or carries in open play. Its drop from ME-06 involved both fewer shots (770 → 696) and lower conversion (11.3% → 10.2%). ME-08 did not restore those goals. No season-wide inference. The separate 20-game attacking winger test returned 309 crosses both times and 240 → 243 shots.

The 14,400 default player strikes matched byte for byte. In the 3,600-strike keeper sweep, against 90 finishing the 35-reflex keeper saved 0 → 12 of 400 full-power corner shots from 10 m. Goals fell from 228 to 216. The 65 and 90 reflex profiles kept their previous outcomes. World squad keeper ratings are tested separately from the generic fixture roster.

## ME-07 · Player involvement

Compared 70099c2 with ME-07 on seeds 910201–910220, home and away. Numbers are totals. Each interactive policy covers 40 fixtures.

| Policy | No. 7 possessions | Attack decisions | All goals | Pass completion |
|---|---|---|---|---|
| Full scripted | 3866 → 4047 | 3539 → 3754 | 87 → 71 | 84.42% → 84.34% |
| Key moments | 2908 → 3049 | 870 → 877 | 77 → 75 | 85.62% → 85.79% |

Possessions increased in 27 full and 22 key fixtures. All 80 delegated rows and 14,400 isolated strikes were unchanged. In a separate 20-fixture winger sweep that attempts to shoot inside and cross out wide, controlled open-play shots rose from 202 to 240 and crosses from 288 to 309. Both simulations leave joystick steering neutral. The scripted passes and carries generated fewer total goals, so check scoring with other teams and policies before broader balancing. The EditMode tests exercise actual steering inputs and the receiving decision. See DevelopmentStatus for reproduction commands.

Use the project’s pinned Unity Editor with the interactive project closed. From the repository root run one of these commands.

```sh
scripts/unity.sh MatchLab
TL_FIRST=872101 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab
TL_FIRST=872101 TL_PAIRS=170 TL_STRIKES=200 TL_KEYS=0 scripts/unity.sh MatchLab
TL_FIRST=910201 TL_PAIRS=20 TL_STRIKES=200 scripts/unity.sh MatchLab
```

The default is five seeds, two host orientations per seed and four variants per orientation. Each seed uses full regulation time and added time. Set TL_KEYS=0 to omit the Key Moments variant for larger batches. TL_PAIRS and TL_STRIKES accept 1 through 10000. TL_FIRST accepts 1 through 2000000000 and is the first seed for both batches. The wrapper launches Unity separately for groups of up to 40 seeds to stay within the test runner timeout. Only the first batch contributes the shooting grid. Reserve 910201 onward for independent checks after tuning. A single-seed replay takes TL_PAIRS=1 and TL_FIRST set to the seed in the CSV. This replays fixed decisions without loading a career or changing a save.

The command runs an explicit Unity EditMode test and a Python 3.10+ standard-library reporting script. Outputs in Logs are local and replaced on each run. Save copies before comparing revisions. Trust the summary only on a zero exit status. The report rejects missing or duplicate combinations. Re-run the Python stage with the same environment variables and `python3 scripts/match_lab.py`.

## MatchLab.csv

Each row is one match. Both teams use the default FullMatch lineups, without a career roster, progression or pre-match fatigue. The engine still applies in-match fatigue, substitutions, changes of ends and stoppages.

- **cpu-off** delegates both teams. The host kicks off and receives no support modifiers.
- **cpu-on** keeps the same seed and kickoff. The live Glasswater career catalogue supplies home support. The support column is the extra receiving radius in millimetres. The engine also reads the pass-error reduction. The separate season score generator is outside this experiment.
- **script-on** controls No. 7 in full mode. The script tackles in defensive windows, shoots penalties, attempts a forward carry on every third attacking prompt starting at one if open play permits, and passes otherwise.
- **key-on** applies the same policy to Key Moments. A single encounter may contain several prompts. The script responds immediately without scanning or steering. Prompt counts measure decisions, not camera transitions or real time.

Pair home goal difference within each seed and kickoff, then average the two orientations before computing the standard error across seeds. A small difference can reflect sampling noise. The lab never adjusts a score or requires a home win.

### Reading the metrics

- The engine supplies goals, shot attempts, passes, catches, parries and controlled possession ticks. Projected on frame counts intended endpoints after execution error inside the engine’s goal bounds, including blocked shots. It is distinct from official shots on target. The keeper ratio uses catches plus parries divided by those contacts plus goals. A keeper can touch a shot travelling wide.
- Pass completions and interceptions track the first live recipient after a pass. Restarts and loose balls end tracking. Attempts include deliveries from restarts. Tackles measure direct open-play changes of carrier between teams. A poke into a loose ball is excluded.
- Fouls count new advantages and immediate free kicks or penalties. A recalled advantage is counted once. Bookings and dismissals measure observed card state changes, with second yellows counted as dismissals. A booking followed by substitution in the same step can be missed.
- Shirt 7 possessions count entries into controlled open play. Carry retention measures reaching another decision still owning the ball. It does not establish that a player beat a marker. The final random state provides another replay check.

## MatchStrikes.csv

Each seed produces 72 normal shot attempts. Start stationary in the centre at 10, 18 or 30 metres of depth. Use finishing 35, 65 or 90, power 75 or 100 and aim (±800, 900). Use the league goalkeeper. Move outfield opponents away from the lane for the unpressured control. In the pressure variant place one live opponent a metre behind the shooter. Both sides reuse each seed, so the two attempts are correlated. Each outcome stops at the first shot resolution, excluding rebound goals.

The table pools left and right. Save combines caught and parried. Other combines short, blocked and missed attempts. Use the individual CSV rows to check asymmetry. These controlled attempts do not estimate general match scoring odds. Compare the same inputs before and after changes. Keep the existing .NET winger, attribute, shot and save-resume checks alongside this report.

## Baseline · 29 December 2026

The engine at `352a951` is unchanged. MatchLab reads the same simulation used by the game. This baseline uses seeds 872101–872270 with both kickoff orientations and three variants, plus a separate Key Moments comparison for the first 20 seeds.

| Per match | CPU without support | CPU with support | Full control script |
|---|---:|---:|---:|
| Matches | 340 | 340 | 340 |
| Home wins / draws / away wins | 109 / 105 / 126 | 115 / 90 / 135 | 112 / 129 / 99 |
| Goals | 2.47 | 2.45 | 1.82 |
| Shots | 19.94 | 19.99 | 17.45 |
| Projected on frame | 7.84 | 7.82 | 6.76 |
| Conversion | 12.4% | 12.3% | 10.4% |
| Keeper saves / (saves + goals) | 49.8% | 50.5% | 57.6% |
| Passes | 1,139.1 | 1,138.7 | 1,162.7 |
| Completion | 86.0% | 86.0% | 84.2% |
| Controlled minutes | 74.36 | 74.37 | 74.17 |
| Home possession | 49.9% | 50.0% | 50.0% |
| Direct tackles | 16.78 | 16.70 | 18.58 |
| Observed fouls | 2.67 | 2.58 | 2.45 |

With support, hosts scored 411 and conceded 422. Without it, hosts scored 407 and conceded 432. The paired improvement in home goal difference was 0.041 per fixture with a seed-level standard error of 0.130. This sample cannot establish a reliable home advantage. Preserve the existing rules while checking whether better reception and passing create extra chances. Avoid a guaranteed goal or winner.

The supported AI attempted more passes but attempted fewer shots than the external reference would suggest. The engine counts about 74 controlled minutes before including ball flight and has a one-second hold for many restarts. Investigate how much match time restarts consume, how quickly defenders close lanes and how often attacks recycle before increasing shot accuracy.

### Prompts and shooting

On the same 40 fixtures per mode, full control gave 86–241 prompts (mean 131.48) and Key Moments gave 18–31 (mean 23.75). These are simulation decision counts. Count consecutive actions in a single 3D sequence separately when evaluating interruptions on device.

| Full power, open lane | Finishing 35 | Finishing 65 | Finishing 90 |
|---|---:|---:|---:|
| 10 m | 33.5% | 41.5% | 63.5% |
| 18 m | 4.0% | 6.5% | 15.5% |
| 30 m | 1.5% | 1.5% | 3.0% |

Each cell uses 200 seeds and both corners. Of 400 full-power attempts from 10 m by the 90 finisher, 254 scored, 146 missed and none were saved. At 18 m the same shooter had 102 attempts saved. Inspect goalkeeper reach and preparation at close range, alongside the shot animation and aim coordinates on a phone. The long-range top-corner exploit did not reproduce in this specific setup.

## External reference

For context, the [Premier League’s retrospective tables](https://www.premierleague.com/en/news/4271974) report 906 passes, 25.3 shots and 2.85 goals per game in 2022/23, and 941 passes, 27.6 shots and 3.28 goals in 2023/24. These are completed seasons. The 2024/25 column in that article covers only 289 fixtures.

The reference league includes unequal squads and different tactical styles. The laboratory uses a synthetic matchup. Match attempts may count different restart deliveries. Controlled minutes exclude ball flight, so they are a lower bound on time in play. Use this comparison to investigate tempo and chance creation before adjusting finishing. These figures are context, not pass conditions or targets for every division.

## Chasing a winger

```sh
dotnet run --project tests/Headless --configuration Release -p:UseSharedCompilation=false -- --chase-sweep
```

The chase isolates two runners in league movement using the Escape starting state, with other actors excluded. No. 7 starts 4.5 m ahead of a 70 acceleration, 70 pace defender. The winger repeats a forward Carry from rest for two seconds, applying either the queued vector alone or the equivalent world-space live stick. The sweep changes acceleration and pace independently and checks identical distances and strides when attacking in the opposite direction. The three gaps are in millimetres at ticks 40, 80 and 120. Stride uses millimetres per tick. This probe begins at simulation input and does not test finger tracking or camera projection.

### Observed baseline at seed 872101

| Winger acceleration / pace | Input | Queued lead at 2 s | Live lead at 2 s |
|---|---|---|---|
| 70 / 70 | 85% | 3.224 m | 2.621 m |
| 70 / 70 | 100% | 3.901 m | 3.901 m |
| 70 / 85 | 100% | 4.396 m | 4.396 m |
| 85 / 85 | 100% | 4.864 m | 4.864 m |

In FullMatch.Plan the queued carry scales speed from 43% to 93%. Live steering scales linearly from zero to 93% while in possession. That difference explains why a nearly full stick can lose ground. A winger with pace 85 and acceleration 70 still runs at 143 mm per tick after two seconds, against 145 for the defender. Raising acceleration to 85 lets the same winger earn a lead early, even though the defender still has the higher final speed.

For ME-02 test matched input curves, deliberate close control at low stick magnitude, and separation after a wrong-footed defender turns. Preserve the cost of carrying the ball and test a genuinely faster defender as the counterexample.

## ME-02 movement check

The same 120-tick chase with a 4.5 m starting lead now gives the following results. The .NET sweep asserts agreement between queued and live inputs as well as between halves. Seeds 872101 and 910201 passed.

| Acceleration / pace against 70 / 70 | Pull | Queued and live lead |
|---|---:|---:|
| 70 / 70 | 85% | 3.352 m |
| 70 / 55 | 100% | 3.657 m |
| 70 / 70 | 100% | 4.176 m |
| 70 / 85 | 100% | 4.598 m |
| 85 / 85 | 100% | 5.096 m |

[Replay instructions and Android evidence](DevelopmentStatus.md). The 603 mm discrepancy at 85% disappeared in this comparison. The faster defender still closes the gap. This measures a straight chase, with a separate EditMode check for a reversing marker in both halves.

## ME-04 finishing

Use `dotnet run --project tests/Headless --configuration Release -- --contact-sweep` and repeat with `--holdout` appended. Each row covers 400 open shots at 10 m, normal style, both high corners, power 100. The first 200 seeds start at 872101. The independent batch starts at 910201. The release tick cycles modulo six. Movement times below refer to the first lateral step after release.

| Keeper reflexes | Before, first step | After, first step | Goals against 90 finishing | Saves | Misses |
|---|---|---|---:|---:|---:|
| 35 | 16–21 | 15 | 254 | 0 | 146 |
| 65 | 14–19 | 13 | 216 | 40 | 144 |
| 90 | 12–17 | 11 | 138 | 142 | 120 |

The 65 keeper saved 38 of 400 in the independent batch. Contact counts include balls that might otherwise go wide. The weak keeper still made no saves against these elite corner shots in either sample.

The standard Unity lab fixes the release tick instead of varying it. At 10 m, rating 90, open lane and full power, the baseline was 254 goals, zero saves and 146 misses. ME-04 produced 224 goals, 32 saves and 144 misses. With a defender one metre behind, 192 scored. All 9,600 shot rows from 18 and 30 m reproduced the previous build exactly.

Across the same 20 seeds in both venue orientations, AI-only goals per match fell from 2.54 to 2.11 across 80 fixtures. Supported AI games averaged 2.27, against 2.38 previously. Full-control scripted games averaged 1.75 and Key Moments 1.85. The first keeper-only trial averaged 1.40 without support. Using visible lanes for aim raised that figure to 1.95. Test a larger range of squads before treating the scoring rate as settled. Check crossing under pressure with live controls as well as the targeted EditMode tests.
