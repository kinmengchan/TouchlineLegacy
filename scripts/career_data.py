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
    for name in ("events", "clubs", "nations", "turningPoints", "careerArcs", "lifeEvents", "fameEvents", "fameReturns", "media", "market", "rotation", "worldPlayers", "terrace", "personality", "lifestyle", "squadLife", "familyLife")
}
style = catalogue["lifestyle"]
if len(style["prices"]) != 6 or any(type(price) is not int or price <= 0 for price in style["prices"]):
    raise SystemExit("Invalid lifestyle prices")
if type(style["drivingAge"]) is not int or style["drivingAge"] <= 0 or len(style["campaigns"]) != 2:
    raise SystemExit("Invalid lifestyle catalogue")
def positive(record, key):
    return type(record.get(key)) is int and record[key] > 0


if not all(positive(style, key) for key in ("partnershipJobs", "partnershipRep", "repLimit")) or len(style["contracts"]) != 2:
    raise SystemExit("Invalid partnership rules")
if not all(positive(style["transfers"], key) for key in (
    "bidSlots", "bidPremium", "renewalPremium", "keptTrust", "brokenTrust"
)):
    raise SystemExit("Invalid transfer window rules")
family = catalogue["familyLife"]
if not all(positive(family, key) for key in ("deadlineDay", "familyGain", "familyLoss", "trustLoss", "mentorVisits", "schoolAge", "legendSeasons")) or family["deadlineDay"] > 4:
    raise SystemExit("Invalid family calendar")
squad = catalogue["squadLife"]
if not all(positive(squad, key) for key in (
    "friendAt", "bondGain", "bondLoss", "captainGames", "captainPromises", "captainMisses", "passTarget", "coachGain",
    "officeTrust", "requestCost", "requestSlots"
)) or squad["friendAt"] > 100:
    raise SystemExit("Invalid squad relationships")
agent = style["agent"]
if not agent["name"] or not all(positive(agent, key) for key in (
    "startingTrust", "jobTrust", "clubTrust", "hitTrust", "missTrust", "trusted", "raise", "trustedRaise"
)) or not agent["startingTrust"] < agent["trusted"] <= 100 or agent["raise"] >= agent["trustedRaise"]:
    raise SystemExit("Invalid agent terms")
for key in ("extraTargets", "extraBonus"):
    if len(agent[key]) != len(style["contracts"]) or any(type(n) is not int or n <= 0 for n in agent[key]):
        raise SystemExit("Invalid agent performance terms")
for contract in style["contracts"]:
    if type(contract.get("goals")) is not bool or not all(positive(contract, key) for key in ("games", "target", "bonus", "reward", "penalty")):
        raise SystemExit("Invalid sponsor contract")

for campaign in style["campaigns"]:
    keys = ("fee", "share", "energy", "fatigue", "reputation", "requiredJobs", "attention", "family", "chemistry")
    if any(type(campaign.get(k)) is not int or campaign[k] < 0 for k in keys) or not campaign["name"] or not campaign["pitch"]:
        raise SystemExit("Invalid endorsement")
    if not 0 < campaign["share"] < campaign["fee"] or campaign["energy"] > 100:
        raise SystemExit("Invalid endorsement costs")
rotation = catalogue["rotation"]
support = rotation["homeSupport"]
for key, limit in (("receiveMillimetres", 100), ("passErrorReductionPercent", 15), ("goalThresholdBonus", 16)):
    if type(support.get(key)) is not int or not 0 <= support[key] <= limit:
        raise SystemExit("Invalid home support tuning")
if not all(positive(rotation, field) for field in (
    "windowDays", "rotateAt", "protectAt", "fatigueThreshold", "knockPercent", "teammatePercent", "teammateDays", "wingRating", "spotlightRating"
)) or rotation["spotlightRating"] < rotation["wingRating"] or rotation["windowDays"] >= 7 or rotation["rotateAt"] >= rotation["protectAt"] or max(
    rotation["fatigueThreshold"], rotation["knockPercent"], rotation["teammatePercent"], rotation["wingRating"], rotation["spotlightRating"]
) > 100:
    raise SystemExit("Invalid rotation rules")

market = catalogue["market"]
if not all(positive(market, field) for field in (
    "perOverall", "perReputation", "perForm", "budgetUnit", "wageStep", "clausePercent",
    "deadlineSlots", "deadlineRaise", "loyalRaise", "topFlight", "loanPercent", "minimumAge"
)) or not 0 < market["loanPercent"] < market["clausePercent"] < 100 or market["deadlineSlots"] >= 21:
    raise SystemExit("Invalid transfer market rules")

world = catalogue["worldPlayers"]
if not (all(positive(world, key) for key in ("academyAge", "tradeAfter", "veteranAfter", "minimumPotential",
        "maximumPotential", "wonderkid", "styleBonus", "goalLimit"))
        and world["tradeAfter"] < world["veteranAfter"] < 16 and world["goalLimit"] < 60
        and world["minimumPotential"] < world["wonderkid"] <= world["maximumPotential"] <= 99
        and len(world["agePenalty"]) == 16
        and all(type(p) is int and 0 <= p < world["minimumPotential"] for p in world["agePenalty"])):
    raise SystemExit("Invalid world player development rules")

persona = catalogue["personality"]
if not (positive(persona, "threshold") and positive(persona, "window")
        and persona["threshold"] <= persona["window"] <= 16
        and [path["code"] for path in persona["paths"]] == list("PSTR")
        and all(path["person"] in ("adi", "owen", "malik")
                and path["session"] in (2, 8, 11, 13)
                and all(path[field].strip() for field in ("title", "message", "hint", "name"))
                for path in persona["paths"])):
    raise SystemExit("Invalid career personality paths")

if not positive(persona, "managerTrust"):
    raise SystemExit("Invalid manager trust")
for path in persona["paths"]:
    if type(path["brand"]) is not int or path["brand"] not in (0, 1) or not all(
        type(path[key]) is int and path[key] >= 0
        for key in ("feeBoost", "jobDiscount", "renewal", "bid", "bond", "passes", "loss", "trust")
    ) or path["jobDiscount"] > style["campaigns"][path["brand"]]["requiredJobs"]:
        raise SystemExit("Invalid personality effects")

terrace = catalogue["terrace"]
if not all(positive(terrace, key) for key in (
    "replyDays", "answerAttention", "challengeAttention", "supportMorale", "challengeMorale", "sponsorStep"
)) or terrace["challengeAttention"] <= terrace["answerAttention"]:
    raise SystemExit("Invalid Terrace reply tuning")
media = catalogue["media"]
for key in ("reputationLimit", "passTarget", "passReward", "passPenalty", "goalReward", "goalPenalty",
            "supportLimit", "promiseFans", "challengeFans", "recoveryFans", "challengeAttention"):
    if type(media.get(key)) is not int or media[key] <= 0:
        raise SystemExit(f"Invalid interview tuning for {key}")
if (not all(positive(style, key) for key in ("fanThreshold", "fanPremium", "fanEnergy", "fanAttention"))
        or not media["promiseFans"] < media["recoveryFans"] <= media["challengeFans"] <= media["supportLimit"]
        or style["fanThreshold"] > media["supportLimit"]):
    raise SystemExit("Invalid fan support or endorsement tuning")
for nation in catalogue["nations"]:
    sizes = nation["sizes"]
    if len(sizes) != len(nation["leagues"]) or any(type(n) is not int or not 8 <= n <= 30 for n in sizes):
        raise SystemExit(f"Invalid division sizes for {nation['code']}")
arcs = catalogue["careerArcs"]
expected = {f"arc.{topic}{suffix}" for topic in ("transfer", "room", "press", "home", "return")
            for suffix in ("", ".kept", ".missed")}
if {event["id"] for event in arcs} != expected:
    raise SystemExit("Each crisis needs an opening and both later-season outcomes")
for event in arcs:
    for route in event["routes"]:
        for key in ("pressRepair", "morale"):
            if key in route and not positive(route, key):
                raise SystemExit(f"Invalid {key} in {event['id']}")
        if "reconcile" in route and (route["reconcile"] is not True or not event["id"].startswith("arc.transfer.")):
            raise SystemExit("Supporter reconciliation belongs to a transfer finale")
moments = catalogue["turningPoints"] + arcs
if not moments or len({event["id"] for event in moments}) != len(moments):
    raise SystemExit("Missing or duplicate career event")
objectives = {"passes", "goals", "wins", "points", "tackles", "film", "finishing", "crossing", "recovery", "walk", "dinner"}
for event in moments:
    if len(event["routes"]) != 2 or not all(event[key] for key in ("story", "title", "why")):
        raise SystemExit(f"Incomplete event {event['id']}")
    for route in event["routes"]:
        if route["stat"] not in objectives or route["target"] <= 0 or route["cost"] < 0:
            raise SystemExit(f"Invalid objective in {event['id']}")
        if not all(route[key] for key in ("choice", "kept", "missed")):
            raise SystemExit(f"Missing outcome in {event['id']}")
fame = catalogue["fameEvents"]
if not fame:
    raise SystemExit("Missing fame events")
returns = catalogue["fameReturns"]
keys = [route.get("unlock") for event in fame for route in event["routes"]]
if (not all(isinstance(k, str) and k.startswith("choice.") for k in keys)
        or len(set(keys)) != len(keys) or len(returns) != len(keys)
        or {event.get("after") for event in returns} != set(keys)):
    raise SystemExit("Each fame choice needs one distinct follow-up")
for event in returns:
    for route in event["routes"]:
        if (bool(route.get("fan")) != bool(route.get("message")) or route.get("unlock")
                or (route.get("turnout") and not route.get("fan"))):
            raise SystemExit(f"Invalid follow-up reaction {event['id']}")
fame = fame + returns
for event in fame:
    if (not event["id"].startswith("fame.") or not positive(event, "minRep") or event["minRep"] > 100
            or ("minAge" in event and not positive(event, "minAge"))
            or event.get("requires") not in (None, "goal", "loss", "appearance")
            or not all(event.get(k) for k in ("title", "place", "story"))):
        raise SystemExit(f"Invalid fame event {event['id']}")
    for route in event["routes"]:
        if (route.get("trip") or any(type(route.get(k, 0)) is not int or route.get(k, 0) < 0
                                     for k in ("fee", "attention", "turnout"))
                or route.get("fee") and event.get("requires") != "appearance"):
            raise SystemExit(f"Invalid fame route {event['id']}")
life = catalogue["lifeEvents"] + fame
if not life or len({e["id"] for e in life}) != len(life):
    raise SystemExit("Missing or duplicate personal event")
for event in life:
    routes = event["routes"]
    if len(routes) != 2 or (event not in fame and event.get("requires") not in (None, "keys", "win", "away", "child")):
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
print("PASS: career catalogue matches the event, club, nation, commitment, media, lifestyle, squad and family fixtures")
