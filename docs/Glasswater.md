# Glasswater · People and places

## After Hours · an evening in a football career

**The player chooses a response to a situation.** Residents have their own places and free evenings. An invitation is an opportunity, never an obligation. No relationship is necessary for a successful career, family planning or succession.

[Tonight](captures/Nights-Tonight.png) · [Owen at the practice pitch](captures/Nights-Owen.png) · [Rina at the underpass](captures/Nights-Rina.png)

### A night in Glasswater

On a Saturday after scoring, you might find a photographer waiting in the North Stand with one exposure left. Do you bring back the substitute who started the move, or gather the squad for a celebration? The next time Mei is free, the photograph you helped create has a consequence. She might later need you at an exhibition when you have an away game. What you promise determines her callback. A friendship can end there as a satisfying story.

On a different save you might spend Wednesday at Lantern Court and end up rehearsing hand signals with Leela. The premise comes from the evening and the player’s condition. The choice belongs to the player.

### Where stories begin

| Opportunity | Opening condition in career |
|---|---|
| One last frame, North Stand | Score in Saturday’s league game |
| Dead air, Radio Booth | Win on Saturday |
| A different way home, River Bridge | Friday before an away match |
| A cold oven, Dawn Bakery | Play an international that Wednesday |
| A page torn out, Club Archive | Sunday after at least three games |
| Under the floodlights, Lantern Court | Wednesday with at least 35 energy |
| Fresh paint, East Underpass | Tuesday after the shirt story or with public attention |
| Fog on the pier, Harbour Pier | Saturday after travelling away |
| The garden above the pitch, Roof Garden | Sunday during recovery |
| Two teams, one court, Civic Arena | Thursday after training |
| The empty spot, Practice Pitch | Monday after four games |
| Read the run-up, Training Ground | Friday after finishing practice |
| Ten minutes left, Home Dugout | Saturday after a home game |
| The other dugout, Away Dugout | Saturday after travelling away |
| The missed square ball, Kit Room | Tuesday with positive chemistry |
| One place left, Locker Room | Thursday after two appearances |
| The long journey back, Station | Lose on Saturday |
| The last street final, Cycle Workshop | Monday with a story or club appearance |

Only one After Hours encounter can appear in an evening. A scoring moment takes priority, followed by time-sensitive opportunities, personal chapters, other introductions and reunions. A seeded draw resolves ties. Losing candidates wait for another eligible night. Some nights are quiet. **Not tonight** dismisses the offer without consuming a slot, money or relationship progress. Closing the screen keeps the offer. Answering spends one evening. Advancing directly to a fixture skips optional evenings. **Story** lists only people already met and never acts as a contact picker.

### Relationships over time

1. First meeting, outing, competing plans and a callback are social scenes for everyone. Follow-ups require the resident’s free weekday and minimum gaps of 4, 7 and 14 days. Support and competition can coexist. A rivalry can be resolved.
2. New romance requires a completed friendship, trust earned through cooperation, no unresolved rivalry, both people aged 18 or older, and a meaningful adult connection during the plan or a later reunion. Turning 18 alone never converts a teenage friendship into a date.
3. At least 21 days after the last scene a friend may ask for a date if the player is single. Ten people have distinct invitations, life dilemmas and domestic memories. Choosing friendship ends romantic invitations from that person. Dismissing the evening leaves the possibility open.
4. Dating is exclusive. A personal dilemma precedes any conversation about becoming a couple, at least four weeks after the first date. A shared day and at least eight weeks of commitment, crossing into a later season, precede a proposal. Staying together without marriage is a complete outcome. The first routine reunion takes at least 28 days. Later catch-ups with that person take at least 112 days. Marriage opens a fresh reunion chapter. Routine reunions across the whole circle are at least four days apart and favour people you have not seen recently. A new chapter or football event may still arrive sooner.
5. The home menu preview uses an independent adult save and a fictional weekly schedule. **Next evening** moves its calendar. The career uses actual match and training records. Existing decisions remain readable, including older courtships already in progress.

The thresholds are prototype tuning in Glasswater/AfterHours.json. The flags track availability, trust and shared history. The choice of responses does not simulate a full independent social life or independently scheduled jobs for every resident.

## World audit

GDD sections 05, 06, 08, 09, 11 and 21 specify an illustrated map, venue visits and changes across generations. The original data/events.json has 48 records at nine distinct labels. Training ground has 12, Practice pitch eight, and Lantern Court, Radio booth, Archive, Station, Kit room, Agent office and Family table each have four. These are event labels, not a fully scheduled map.

The original 40 career slots and 48 family entries stay separate. The live data has 32 Any values, eight Mon AM entries and eight more individual slots. PM is ambiguous. Floodlights at Lantern Court and Last bus at the station are evenings in the GDD. Empty stands is Sunday afternoon. Keep explicit exceptions with stable IDs and test impossible conflicts before shipping. Do not guess all PM entries are afternoons.

## Integration work

- TL006-A and TL006-B own the calendar, ledger and eligibility. Home, training, the locker room, city park, former club, street football and new venues need opening hours, distance and accessible labels. Reserve a slot for distant travel unless the pass applies. Preview fatigue and cost. Preserve a free nearby activity and rest.
- TL008-A and TL008-D own versioned saves and succession. Keep preview decisions isolated. Family planning and adoption remain independent of romance. Never transfer romantic state to the next protagonist.
- TL010-A and TL010-B own career callbacks, recap and the navigable map. ART015 covers venue art. The current events use named venues. Scheduled travel remains open. Rivalry is independent of bond and never applies a football accuracy modifier. Later career choices should allow a coach changing clubs or an opponent becoming a teammate without resetting their personal history.

## Evidence

The original city panorama and portrait atlases were generated for this project, as were the instrumental menu loop, tap, call and transition sounds. Resources and metadata live under Assets/_Project/Art/Resources/Glasswater and Assets/_Project/Presentation/Resources/Audio. CityStories, CityScreen, MatchdayMenu, FoundationScreen, MatchAudio, Foundation.uss, CityTests and CityViewTests implement and check the preview. Audio originals are retained locally outside the player. No paid assets or external recordings were imported.

Run python tests/reference.py, python tests/verify_specs.py and scripts/unity.sh with Compile, Validate, EditMode, PlayMode, CityCapture and Android. CityCapture opens two successive evening encounters and restores the preview profile. It checks the UI and audio assets. The menu transition and sound levels still need subjective phone review.

## Visual direction · 26 December 2026

Use the [No. 7 expression sheet](Touchline-v1/visuals/pack/Art/Winger.png) as the reference for new characters. Keep tapered dark outlines, angular hair highlights, clean two-tone shadows and simple facial features. Use stadium light for the football circle. Around Town portraits use relaxed expressions and everyday settings connected to each resident. Preserve individual skin tones, age cues, clothing and props. Check both the small directory crop and the [full encounter portrait](captures/Cel-Meet-owen.png).

The original six images are preserved in docs/art-reference/Glasswater-original outside the player. Five replacement sheets retain the tile order and pixel dimensions. The banner depicts Glasswater in daylight. The story catalogue, saves, main menu art and Unity GUIDs are unchanged. This preview does not cover ART014 family variants or multiple expressions per resident.
