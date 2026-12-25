"""Executable design examples. Python 3.10+ standard library."""
import json,itertools
from pathlib import Path
def read(name):
 return json.loads((Path(__file__).resolve().parents[1]/'data'/(name+'.json')).read_text())
rows=read('events')
E={r['id']:r for r in rows}
arcs=sorted({r['arc'] for r in rows})
def eligible(i,done):
 r=E[i]
 return i not in done and not done.intersection(r['excludes']) and (not r['requiresAny'] or bool(done.intersection(r['requiresAny'])))
def commit(i,done):
 if not eligible(i,done):raise ValueError(i)
 return done|{i}
def slots(done):return len({(E[i]['arc'],E[i]['slot']) for i in done})
def forecast(energy,fatigue,sharp,activity):
 d=read('training')[activity]
 if energy<d['cost'] or (fatigue>=70 and d['cost']>=16):raise ValueError(activity)
 clamp=lambda x:max(0,min(100,x))
 e=clamp(clamp(energy-d['cost'])+25)
 f=clamp(clamp(fatigue+d['load'])-15)
 return e,f,sharp,(60*e+25*(100-f)+15*sharp+50)//100
def test():
 assert len(E)==len(rows)==48 and len(arcs)==8 and slots(E)==40
 assert len(read('clubs'))==8 and read('winger')['ballOwner']=='CM'
 for i,r in E.items():
  for j in r['excludes']:assert i in E[j]['excludes']
  assert set(r['requiresAny'])<=E.keys()
 # Explore every legal event ordering within each connected component.
 visited=set()
 for group in [['film','press']]+[[k] for k in arcs if k not in ('film','press')]:
  ids={i for i in E if E[i]['arc'] in group}
  assert all(set(E[i]['excludes']+E[i]['requiresAny'])<=ids for i in ids)
  todo=[frozenset()]; states=set()
  while todo:
   s=todo.pop()
   if s in states:continue
   states.add(s);visited.update(s)
   moves=[i for i in ids if eligible(i,s)]
   if not moves:assert slots(s)==5*len(group)
   for i in moves:
    child=commit(i,s)
    assert not eligible(i,child) and slots(child)==slots(s)+1
    todo.append(child)
 assert visited==E.keys()
 paths=[]
 for choices in itertools.product('23',repeat=8):
  s=set()
  for k,c in zip(arcs,choices):
   for suffix in '01'+c+'45':
    if not eligible(k+suffix,s):break
    s=commit(k+suffix,s)
  if slots(s)==40:paths.append(s)
 assert len(paths)==192 and any(a|b==E.keys() for a in paths for b in paths)
 assert forecast(56,48,80,'finishing')==(63,43,80,64)
 assert forecast(56,48,80,'active')==(93,15,80,89)
 for args in [(10,0,80,'finishing'),(90,70,80,'sprints')]:
  try:forecast(*args)
  except ValueError:continue
  raise AssertionError(args)
 print('PASS: 48 reachable events, 192 complete branch combinations, no structural dead ends, two-career full collection possible, recovery forecasts and limits verified.')
if __name__=='__main__':test()
