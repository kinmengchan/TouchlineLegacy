"""Build an offline portrait comparison using manually inspected studio captures."""
from base64 import b64encode
from pathlib import Path
import json

root = Path(__file__).resolve().parents[1]
out = root / "Builds/Review/Touchline-Face.html"
views = []
for pose in ("Player07", "Profile07"):
    pair = []
    for version in ("Refined", "Face"):
        data = (root / f"docs/captures/{version}-{pose}.png").read_bytes()
        assert data.startswith(b"\x89PNG") and len(data)>10000
        pair.append("data:image/png;base64," + b64encode(data).decode())
    views.append(pair)

html = """<!doctype html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Glasswater 07 · Portrait comparison</title>
<style>
body{background:#061829;color:#f5fbff;font:16px system-ui;margin:0 auto;width:min(92vw,64vh,550px)}
header,nav{display:flex;justify-content:space-between;align-items:center;margin:14px 0}
b{color:#3eead5;letter-spacing:.1em;font-size:14px}
button{background:#153650;color:white;padding:10px 16px;border:none;border-radius:8px;font-weight:bold}
button[aria-pressed=true]{background:#3eead5;color:#041629}
figure{margin:0;position:relative;aspect-ratio:1;overflow:hidden;border-radius:20px}
img{position:absolute;top:-23%;width:100%}
#newer{clip-path:inset(0 0 0 var(--split))}
i{position:absolute;inset:0 auto 0 var(--split);border-left:1px solid white}
input{width:100%;margin:15px 0;accent-color:#3eead5}
</style>
<header><b>GLASSWATER / 07</b><span>Face study</span></header>
<nav><button aria-pressed="true">Portrait</button><button aria-pressed="false">Profile</button></nav>
<figure><img id="older" alt="Previous face"><img id="newer" alt="Revised face"><i></i></figure>
<nav><span>Previous</span><span>Revised</span></nav>
<input type="range" value="50" aria-label="Amount of previous portrait visible">
<script>
const views=DATA, range=document.querySelector('input'), buttons=document.querySelectorAll('button');
function show(i){
  document.getElementById('older').src=views[i][0];
  document.getElementById('newer').src=views[i][1];
  buttons.forEach((b,j)=>b.setAttribute('aria-pressed',String(i===j)));
}
buttons.forEach((b,i)=>b.onclick=()=>show(i));
range.oninput=()=>document.querySelector('figure').style.setProperty('--split',range.value+'%');
show(0);range.oninput();
</script></html>"""
out.parent.mkdir(exist_ok=True, parents=True)
out.write_text(html.replace("=DATA,", "=" + json.dumps(views) + ","), encoding="utf-8")
print(out)
