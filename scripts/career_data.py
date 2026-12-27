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
    for name in ("events", "clubs", "nations")
}
for nation in catalogue["nations"]:
    sizes = nation["sizes"]
    if len(sizes) != len(nation["leagues"]) or any(type(n) is not int or not 8 <= n <= 30 for n in sizes):
        raise SystemExit(f"Invalid division sizes for {nation['code']}")
if args.write:
    target.write_text(json.dumps(catalogue, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
if json.loads(target.read_text(encoding="utf-8")) != catalogue:
    raise SystemExit("Career data out of sync. Run python scripts/career_data.py --write")
print("PASS: career catalogue matches the event, club and nation fixtures")
