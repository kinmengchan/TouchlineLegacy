"""Build the offline Unity catalogue from the original fixture files."""
import argparse
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
target = root / "Assets/_Project/Art/Resources/Glasswater/Career.json"
parser = argparse.ArgumentParser()
parser.add_argument("--write", action="store_true", help="regenerate the runtime copy")
args = parser.parse_args()
catalogue = {
    name: json.loads((root / "data" / f"{name}.json").read_text(encoding="utf-8"))
    for name in ("events", "clubs", "nations", "turningPoints", "lifeEvents", "media")
}
media = catalogue["media"]
for key in ("reputationLimit", "passTarget", "passReward", "passPenalty", "goalReward", "goalPenalty"):
    if type(media.get(key)) is not int or media[key] <= 0:
        raise SystemExit(f"Invalid interview tuning for {key}")
for nation in catalogue["nations"]:
    sizes = nation["sizes"]
    if len(sizes) != len(nation["leagues"]) or any(type(n) is not int or not 8 <= n <= 30 for n in sizes):
        raise SystemExit(f"Invalid division sizes for {nation['code']}")
moments = catalogue["turningPoints"]
if not moments or len({event["id"] for event in moments}) != len(moments):
    raise SystemExit("Missing or duplicate career event")
objectives = {"passes", "goals", "wins", "points", "tackles", "film", "finishing", "crossing", "recovery", "dinner"}
for event in moments:
    if len(event["routes"]) != 2 or not all(event[key] for key in ("story", "title", "why")):
        raise SystemExit(f"Incomplete event {event['id']}")
    for route in event["routes"]:
        if route["stat"] not in objectives or route["target"] <= 0 or route["cost"] < 0:
            raise SystemExit(f"Invalid objective in {event['id']}")
        if not all(route[key] for key in ("choice", "kept", "missed")):
            raise SystemExit(f"Missing outcome in {event['id']}")
life = catalogue["lifeEvents"]
if not life or len({e["id"] for e in life}) != len(life):
    raise SystemExit("Missing or duplicate personal event")
for event in life:
    routes = event["routes"]
    if event.get("requires") not in (None, "keys", "win", "away", "child") or len(routes) != 2:
        raise SystemExit(f"Invalid personal event {event['id']}")
    if not any(r.get("cost", 0) == 0 for r in routes):
        raise SystemExit(f"No free choice for {event['id']}")
    for route in routes:
        if not route["name"] or not route["reply"] or route.get("cost", 0) < 0 or route.get("trip") not in (None, "town", "club", "film"):
            raise SystemExit(f"Invalid personal choice in {event['id']}")
if args.write:
    target.write_text(json.dumps(catalogue, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
if json.loads(target.read_text(encoding="utf-8")) != catalogue:
    raise SystemExit("Career data out of sync. Run python scripts/career_data.py --write")
print("PASS: career catalogue matches the event, club, nation and commitment fixtures")
