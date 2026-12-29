"""Check and summarise a complete MatchLab export. Only used during development."""
import csv
from collections import Counter, defaultdict
from itertools import product
from pathlib import Path
from statistics import mean, stdev
from math import sqrt


def rows(path):
    with Path(path).open(encoding="utf-8-sig") as stream:
        for row in csv.DictReader(stream):
            yield {k: v if k in ("policy", "outcome") else int(v) for k, v in row.items()}


def rate(a, b):
    return f"{100*a/b:.1f}%" if b else "n/a"


def report(first, count, strikes, include_key=False):
    fixtures = list(rows("Logs/MatchLab.csv"))
    variants = ("cpu-off", "cpu-on", "script-on")
    if include_key:
        variants += ("key-on",)
    expected = set(product(range(first, first+count), (0, 1), variants))
    groups = defaultdict(list)
    for r in fixtures:
        variant = r["policy"] + ("-on" if r["support"] else "-off")
        key = (r["seed"], r["away"], variant)
        if key not in expected:
            raise ValueError(f"Unexpected or duplicate fixture {key}")
        expected.remove(key)
        groups[variant].append(r)
    if expected:
        raise ValueError(f"Missing {len(expected)} fixtures")
    print(f"{len(fixtures)} fixtures, seeds {first}–{first+count-1}. Totals per match except percentages.")
    for name in variants:
        games = groups[name]
        n = len(games)
        def total(key):
            return sum(g[key] for g in games)
        goals = total("homeGoals")+total("awayGoals")
        shots = total("homeShots")+total("awayShots")
        saves = total("catches")+total("parries")
        results = Counter((g["homeGoals"]>g["awayGoals"])-(g["homeGoals"]<g["awayGoals"]) for g in games)
        print(f"{name} ({n}) home W/D/L {results[1]}/{results[0]}/{results[-1]} "
              f"goals {goals/n:.2f} home {total('homeGoals')/n:.2f} away {total('awayGoals')/n:.2f} "
              f"shots {shots/n:.2f} projected on frame {total('projectedOnFrame')/n:.2f} "
              f"conversion {rate(goals,shots)} keeper saves/(saves+goals) {rate(saves,saves+goals)}")
        print(f"  passes {total('passes')/n:.1f} completed {rate(total('completed'),total('passes'))} "
              f"controlled minutes {(total('homePossessionTicks')+total('awayPossessionTicks'))/(n*3600):.2f} "
              f"home possession {rate(total('homePossessionTicks'),total('homePossessionTicks')+total('awayPossessionTicks'))}")
        print("  "+" ".join(f"{k} {total(k)/n:.2f}" for k in (
            "intercepted","tackles","fouls","bookings","dismissals","shirt7Possessions","attackWindows","defenceWindows"))
              +f" carry retention {rate(total('retained'),total('carries'))}")
    # Cluster the two venue orientations together, since they reuse a seed.
    differences = Counter()
    for name, sign in (("cpu-on", 1), ("cpu-off", -1)):
        for g in groups[name]:
            differences[g["seed"]] += sign*(g["homeGoals"]-g["awayGoals"])/2
    delta = mean(differences.values())
    uncertainty = f"{stdev(differences.values())/sqrt(count):.3f}" if count>1 else "n/a"
    print(f"Support on minus off, home goal difference per fixture {delta:+.3f} (seed-level SE {uncertainty})")
    outcomes = defaultdict(Counter)
    expected = set(product(range(first,first+strikes),(10,18,30),(35,65,90),(75,100),(-800,800),(0,1)))
    for r in rows("Logs/MatchStrikes.csv"):
        key = tuple(r[k] for k in ("seed","metres","finishing","power","side","pressed"))
        if key not in expected or r["outcome"] not in ("goal","caught","parried","miss","short","blocked"):
            raise ValueError(f"Invalid or duplicate shot {r}")
        expected.remove(key)
        outcomes[key[1:4]+key[5:]][r["outcome"]] += 1
    if expected:
        raise ValueError(f"Missing {len(expected)} strikes")
    print(f"Central shots, both sides pooled ({2*strikes} per cell). Columns are goal / save / other.")
    print("range rating power   open                      pressed")
    for m, rating, power in product((10,18,30),(35,65,90),(75,100)):
        cells = []
        for pressure in (0,1):
            c = outcomes[m,rating,power,pressure]
            goals, saves = c["goal"], c["caught"]+c["parried"]
            cells.append(" / ".join(rate(x,c.total()) for x in (goals,saves,c.total()-goals-saves)))
        print(f"{m:2d}m   {rating:2d}     {power:3d}     {cells[0]:26s}{cells[1]}")


if __name__ == "__main__":
    import os
    report(int(os.getenv("TL_FIRST","872101")), int(os.getenv("TL_PAIRS","5")), int(os.getenv("TL_STRIKES","200")),
           os.getenv("TL_KEYS")!="0")
