"""Check the installed v1.0 planning baseline against the live checkout."""
import json
import re
from graphlib import TopologicalSorter
from pathlib import Path

root = Path(__file__).resolve().parents[1]
spec = root / "docs/Touchline-v1"
gdd = (spec / "Touchline_Legacy_GDD_v1.0.md").read_text()
assert re.findall(r"^## (\d+)", gdd, re.M) == [f"{n:02}" for n in range(1, 23)]
for name in ("AGENTS", "START_HERE", "Engineering", "Verification", "Backlog"):
    assert (spec / f"{name}.md").read_text().strip(), name

rows = json.loads((spec / "tickets.json").read_text())
ids = {row["id"] for row in rows}
cards = {card.stem for card in (spec / "tickets").glob("*.md")}
assert len(rows) == len(ids) == 94 and ids == cards, ids ^ cards
order = TopologicalSorter({row["id"]: row["requires"] for row in rows}).static_order()
assert set(order) == ids, "Unknown prerequisite"
backlog = (spec / "Backlog.md").read_text()
links = re.findall(r"^\| \[([\w-]+)\]\(tickets/([\w-]+)\.md\) \|", backlog, re.M)
assert len(links) == len(ids) and set(links) == {(i, i) for i in ids}
for row in rows:
    card = (spec / "tickets" / (row["id"] + ".md")).read_text()
    for field in ("title", "work", "acceptance"):
        assert row[field] in card, (row["id"], field)
    # Status evolves in Backlog.md only. Never reset it to the snapshot in tickets.json.
for file in spec.rglob("*.md"):
    for link in re.findall(r"\]\(([^)]+)\)", file.read_text()):
        if not link.startswith(("http:", "https:")):
            assert (file.parent / link.split("#")[0]).exists(), (file, link)
for name in ("data/clubs.json", "data/events.json", "data/training.json",
             "data/winger.json", "tests/reference.py"):
    if (root / name).read_bytes() != (spec / "reference" / name).read_bytes():
        print(f"Review live fixture difference: {name}")
print("PASS: 22 GDD sections, 94 cards, baseline contents, prerequisites and local links")
