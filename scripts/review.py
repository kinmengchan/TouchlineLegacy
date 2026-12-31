"""Build a standalone, offline review from scripts/unity.sh MatchCapture."""
from base64 import b64encode
from pathlib import Path
import argparse
import json

ROOT = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument("--star", action="store_true", help="Include career and resume checks from approved captures and MatchCapture")
star = parser.parse_args().star
OUT = ROOT / "Builds" / "Review" / ("MatchdayLegend-Star-Review.html" if star else "MatchdayLegend-Shot-Review.html")
titles = [
    ("One on one", "Shoot high right", "Can you see the keeper and the square pass?"),
    ("Through ball", "Through", "Is the run behind the line easy to spot?"),
    ("Finishing", "Shoot high right", "Does the ball go where you aimed?"),
    ("Cross", "Loft", "Can you see who will meet the cross?"),
    ("Aerial duel", "Head", "Is the height of the incoming ball clear?"),
    ("Interception", "Early tackle", "Compare the missed step with Close down in situation 14."),
    ("Penalty", "Shoot high right", "Does the keeper react at the right time?"),
    ("Free kick", "Shoot high right", "Can you judge the wall and the target?"),
    ("Corner", "Low", "Does the angle show the delivery and the runners?"),
    ("Throw-in", "Pass", "Is there a clear short outlet?"),
    ("Goal kick", "Pass", "Can you follow the build-up from the keeper?"),
    ("Shootout", "Shoot high right", "Is the next taker clear after your kick?"),
    ("Rebound", "Finish after the save", "Can you read where the parry lands and choose a second shot?"),
    ("Close down", "Jockey then tackle", "Does waiting for a closer gap make the poke easier to read?"),
    ("Screen pass", "Screen", "Can you cut out the return to the keeper and launch a counter?"),
    ("Beat the press", "Drag Touch up and left", "Compare a push to the left with one to the right. Can you regain the ball?"),
    ("Pick a runner", "Through to No. 8 at 100%", "Can you identify the runner and judge the weight?"),
    ("Advantage", "Shoot high right", "Does the referee let you finish the attack?"),
]


def capture(name, folder="Logs"):
    data = (ROOT / folder / (name + ".png")).read_bytes()
    if not data.startswith(b"\x89PNG") or len(data) < 10000:
        raise ValueError(name)
    return "data:image/png;base64," + b64encode(data).decode()


special_frames = {
    "Rebound": ("Parry", "Review13", "Outcome13"),
    "Beat the press": ("Lanes", "Action16", "Outcome16"),
    "Pick a runner": ("Targets", "Action17", "Outcome17"),
    "Close down": ("Contained", "Action14", "Outcome14"),
}
items = []
for index, (title, action, prompt) in enumerate(titles, 1):
    names = special_frames.get(title, (f"Review{index:02}", f"Action{index:02}", f"Outcome{index:02}"))
    items.append([title, action, prompt, [capture(name) for name in names]])
items.append(["Full match", "90 minutes", "Compare the tactical pitch, broadcast view and resumed play.",
              [capture(name) for name in ("Eleven", "Broadcast", "Resumed")]])
items.append(["Player Studio", "Glasswater · No. 7", "How do the face, kit and shirt number read at phone size?",
              [capture(name) for name in ("Player07", "Kit07", "Back07")]])
items.append(["Squad portraits", "Midfielder · Defender · Keeper", "Can you tell the players apart?",
              [capture(name) for name in ("Player08", "Player04", "Player01")]])
items.append(["Movement", "Run · Strike · Rebound", "Can you follow the player and the ball through contact?",
              [capture(name) for name in ("Run07", "Action03", "Parry")]])
items.append(["Model comparison", "Glasswater · No. 7", "Does the expression feel natural? Compare the eyes, mouth and jaw at phone size.",
              [capture("Blender-Player07", "docs/captures"), capture("Player07"), capture("Profile07")]])
items.append(["Squad identity", "Glasswater · No. 9", "Compare the same forward before and after reloading. The third frame previews the No. 7 editor.",
              [capture(name) for name in ("Player09", "Player09Reload", "LookPreview")]])
items.append(["Player records", "Squad · profiles", "Are age, connections and season totals easy to find?",
              [capture(name) for name in ("Player09", "Record09", "Record08")]])
items.append(["Match contact", "Through ball · Shot · Header", "Is the foot or head movement readable at the moment of release?",
              [capture(name) for name in ("Contact02", "Contact03", "Contact05")]])
for group, prompt, names in (
    ("Celebrations 1", "Can you distinguish the silhouettes?", ("0", "1", "2")),
    ("Celebrations 2", "Do the eyes and hands match each gesture?", ("3", "4", "5")),
    ("Celebrations 3", "Which would you choose for No. 7?", ("6", "7", "Goal")),
):
    items.append([group, "Goal celebrations", prompt,
                  [capture("Celebration-" + name, "docs/captures") for name in names]])
items.append(["Dual-thumb controls", "Choose · Aim · Release", "Can you see the ball and lock a corner without covering the goal?",
              [capture(name) for name in ("Review01", "Aimed01", "Action01")]])
items.append(["Set pieces", "Free kick · Penalty · Shootout", "Does the same gesture feel consistent at different distances?",
              [capture(name) for name in ("Aimed08", "PlaceKick", "Aimed12")]])
items.append(["Strike mechanics", "Finishing · No. 7", "Does the plant foot stay grounded while the kicking leg follows through?",
              [capture(name) for name in ("LoadShot", "BallStrike", "FollowShot")]])
if star:
    items.append(["Earn your place", "Opportunity · Decision · Reaction",
                  "Does the coach give you a clear reason to fight for the shirt?",
                  [capture(name, "docs/captures") for name in ("WingPlace", "Rotation", "Breakthrough")]])
    items.append(["Match decisions", "Scan · Pick a runner · Resume aim",
                  "Are your passing target, shot type and remaining decision time clear?",
                  [capture(name) for name in ("Lanes", "Targets", "ResumeAim")]])
page = r"""<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Matchday Legend • Playtest review</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#041629;color:#f4faf7;font:16px/1.4 system-ui,sans-serif}
main{max-width:1140px;margin:auto;padding:22px}header,nav,.bar{display:flex;gap:10px;align-items:center;flex-wrap:wrap}
header{justify-content:space-between}b,small{color:#37e4cc;letter-spacing:.09em;font-weight:750}
h1{margin:18px 0 4px;font-size:clamp(30px,5vw,52px);font-style:italic;letter-spacing:-.04em}
p{margin:6px 0 14px;color:#bed3e5}button,select,textarea{background:#123452;border:none;padding:12px;color:white;border-radius:9px;font:inherit}
button,select{cursor:pointer;font-weight:650}button:hover{background:#196179}button.accent{background:#efff55;color:#041629}
.frames{display:grid;grid-template-columns:repeat(3,1fr);gap:12px;margin:14px auto 22px}
figure{margin:0;text-align:center;background:#0b263c;border-radius:14px;padding:8px}figcaption{font-size:13px;color:#8ae7df;padding:4px 0 9px}
img{width:100%;max-height:51vh;object-fit:contain;border-radius:8px}textarea{width:100%;min-height:80px;resize:vertical;margin:10px 0}
#count{margin-left:auto}#question{color:white;font-weight:600}nav{border-bottom:1px solid #225065;padding:16px 0}
@media(max-width:620px){main{padding:12px}.frames{overflow-x:auto;display:flex;scroll-snap-type:x mandatory}figure{min-width:74%;scroll-snap-align:center}img{max-height:53vh}select{max-width:100%}}
</style><main>
<header><b>MATCHDAY LEGEND &nbsp; / &nbsp; GLASSWATER</b><button id="save">Download all notes</button></header>
<nav><select id="pick" aria-label="Situation"></select><button id="prev">Previous</button><button class="accent" id="next">Next</button><span id="count"></span></nav>
<h1 id="title"></h1><small id="action"></small><p>Unity captures · Seed 872101 · Swipe across the frames on a phone.</p>
<div class="frames" id="frames"></div>
<label for="note" id="question"></label>
<textarea id="note" placeholder="What felt good? What would you change?"></textarea>
<div class="bar"><button id="flag">Flag for changes</button><button class="accent" id="ok">Looks good</button><span id="state" aria-live="polite"></span></div>
<p>Download your notes before closing and share one text file. This page runs offline. Marks here are separate from the APK.</p>
</main><script>
const items=DATA, el=id=>document.getElementById(id), pick=el('pick'), notes=items.map(()=>({text:'',mark:'Open'}))
let current=0
items.forEach(([title],i)=>pick.add(new Option((i+1)+'  '+title,i)))
function draw(i){
  current=(i+items.length)%items.length
  const [title,action,prompt,images]=items[current], row=notes[current]
  pick.value=current
  el('title').textContent=title
  el('action').textContent=action.toUpperCase()
  el('question').textContent=prompt
  el('note').value=row.text
  el('state').textContent=row.mark
  el('count').textContent=notes.filter(n=>n.mark!=='Open').length+' / '+items.length+' reviewed'
  const labels=({
    'Earn your place':['Your chance','Manage your minutes','After the whistle'],
    'Match decisions':['Passing lanes','Target selection','Saved aim'],
    'Strike mechanics':['Backswing','Contact','Follow-through'],
    'Dual-thumb controls':['Choose','Aim and charge','Follow-through'],
    'Set pieces':['Free kick','Penalty','Shootout'],
    'Player records':['Glasswater 09','Forward','Midfielder'],
    'Celebrations 1':['Double pump','Wings','Knee slide'],
    'Celebrations 2':['Skyward','Jump punch','Salute'],
    'Celebrations 3':['Side shuffle','Take a bow','Penalty goal'],
    'Match contact':['Pass','Shot','Header'],
    'Squad identity':['Before match','After scene reload','Edit No. 7'],
    'Model comparison':['First Blender model','Refined model','Refined profile'],
    'Player Studio':['Portrait','Full kit','Back'],
    'Squad portraits':['Glasswater 08','Kilnbridge 04','Kilnbridge 01'],
    'Movement':['Run','Follow-through','Keeper parry'],
    'Full match':['Tactical','Broadcast','Resumed'],
    'Rebound':['Keeper parry','Second chance','Follow-up'],
    'Close down':['After jockey','Loose ball','Counterattack']
  })[title] || ['Decision','Action · +0.3 s','Later frame · up to +1.8 s']
  el('frames').replaceChildren(...images.map((src,j)=>{
    const fig=document.createElement('figure'),caption=document.createElement('figcaption'),image=new Image()
    caption.textContent=labels[j];image.alt=title+' '+labels[j];image.src=src;fig.append(caption,image);return fig
  }))
  el('frames').scrollLeft=0
}
el('note').oninput=e=>notes[current].text=e.target.value
el('flag').onclick=()=>{notes[current].mark='Flag';draw(current)}
el('ok').onclick=()=>{notes[current].mark='OK';draw(current)}
el('prev').onclick=()=>draw(current-1)
el('next').onclick=()=>draw(current+1)
pick.onchange=()=>draw(+pick.value)
el('save').onclick=()=>{
  const body=notes.map((n,i)=>(i+1)+'. '+items[i][0]+' ['+n.mark+']\n'+n.text).join('\n\n')
  const link=document.createElement('a')
  link.href=URL.createObjectURL(new Blob(['Matchday Legend / Glasswater 872101\n\n'+body],{type:'text/plain'}))
  link.download='MatchdayLegend-review.txt';link.click();setTimeout(()=>URL.revokeObjectURL(link.href),5000)
}
draw(items.findIndex(row=>row[0]==='Strike mechanics'))
</script></html>"""
if star:
    page = page.replace("row[0]==='Strike mechanics'", "row[0]==='Match decisions'")
OUT.parent.mkdir(parents=True, exist_ok=True)
OUT.write_text(page.replace("=DATA,", "=" + json.dumps(items) + ","), encoding="utf-8")
print(OUT, OUT.stat().st_size, "bytes")
