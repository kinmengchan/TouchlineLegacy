# Glasswater · People and places

## What exists

After Hours is a self-contained, offline preview for a 25-year-old player. It has 18 illustrated residents and story locations, including two coaches, two managers, two Glasswater players, an opposing striker and a childhood friend. Each of the 18 has a football situation, a personal invitation, a second decision and callbacks from both choices. People can become friends, rivals or both. A truce can end rivalry. Ten adult characters have optional dates, becoming a couple and marriage by mutual agreement. Being single is valid. The preview stores only its own decision sequences under Touchline.AfterHours.Preview.v1. Replay resets the selected preview story after confirmation. It grants no career or lineage credit.

[People](captures/Everyday-Directory.png) · [Football circle](captures/Cel-Football.png) · [Photo assignment](captures/Everyday-Mei.png)

## World audit

GDD sections 05, 06, 08, 09, 11 and 21 specify an illustrated map, venue visits and changes across generations. The original data/events.json has 48 records at nine distinct labels. Training ground has 12, Practice pitch eight, and Lantern Court, Radio booth, Archive, Station, Kit room, Agent office and Family table each have four. These are event labels, not a fully scheduled map.

The original 40 career slots and 48 family entries stay separate. The live data has 32 Any values, eight Mon AM entries and eight more individual slots. PM is ambiguous. Floodlights at Lantern Court and Last bus at the station are evenings in the GDD. Empty stands is Sunday afternoon. Keep explicit exceptions with stable IDs and test impossible conflicts before shipping. Do not guess all PM entries are afternoons.

## Integration work

- TL006-A and TL006-B own the calendar, ledger and eligibility. Home, training, the locker room, city park, former club, street football and new venues need opening hours, distance and accessible labels. Reserve a slot for distant travel unless the pass applies. Preview fatigue and cost. Preserve a free nearby activity and rest.
- TL008-A and TL008-D own versioned saves and succession. Keep preview decisions isolated. Family planning and adoption remain independent of romance. Never transfer romantic state to the next protagonist.
- TL010-A and TL010-B own career callbacks, recap and the navigable map. ART015 covers venue art. This preview uses an illustrated directory, not scheduled travel. Rivalry is independent of bond and never applies a football accuracy modifier. Later career choices should allow a coach changing clubs or an opponent becoming a teammate without resetting their personal history.

## Evidence

The original city panorama and portrait atlases were generated for this project, as were the instrumental menu loop, tap, call and transition sounds. Resources and metadata live under Assets/_Project/Art/Resources/Glasswater and Assets/_Project/Presentation/Resources/Audio. CityStories, CityScreen, MatchdayMenu, FoundationScreen, MatchAudio, Foundation.uss, CityTests and CityViewTests implement and check the preview. Audio originals are retained locally outside the player. No paid assets or external recordings were imported.

Run python tests/reference.py, python tests/verify_specs.py and scripts/unity.sh with Compile, Validate, EditMode, PlayMode, CityCapture and Android. CityCapture selects characters without writing decisions. It checks the UI and audio assets. The menu transition and sound levels still need subjective phone review.

## Visual direction · 26 December 2026

Use the [No. 7 expression sheet](Touchline-v1/visuals/pack/Art/Winger.png) as the reference for new characters. Keep tapered dark outlines, angular hair highlights, clean two-tone shadows and simple facial features. Use stadium light for the football circle. Around Town portraits use relaxed expressions and everyday settings connected to each resident. Preserve individual skin tones, age cues, clothing and props. Check both the small directory crop and the [full encounter portrait](captures/Cel-Meet-owen.png).

The original six images are preserved in docs/art-reference/Glasswater-original outside the player. Five replacement sheets retain the tile order and pixel dimensions. The banner depicts Glasswater in daylight. The story catalogue, saves, main menu art and Unity GUIDs are unchanged. This preview does not cover ART014 family variants or multiple expressions per resident.
