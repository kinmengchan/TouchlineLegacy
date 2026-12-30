"""Reopen the saved source in Blender, then compare against the portable cage."""
from pathlib import Path
import sys
import bpy

sys.path.insert(0,str(Path(__file__).resolve().parents[1]/"scripts"))
from figure_studio import inspect_body,OUT

player=bpy.context.view_layer.objects.active
assert player.type=="MESH"
assert player.modifiers[0].type=="SUBSURF" and player.modifiers[0].levels==2
assert set(v.name for v in player.vertex_groups)=={"Head","Torso","Hands"}
assert all(bpy.data.objects.get("Eye."+side) for side in "LR")
inspect_body(player)
points=[]
faces=[]
for line in (OUT/"Kai-Cage.obj").read_text().splitlines():
    cmd,*data=line.split()
    if cmd=="v":
        x,y,z=map(float,data)
        points.append((x,-z,y))
    elif cmd=="f":
        assert len(data)==4
        faces.append(tuple(int(v)-1 for v in data))
mesh=player.data
assert len(mesh.vertices)==len(points)
assert len(mesh.polygons)==len(faces)
assert all(tuple(poly.vertices)==f for poly,f in zip(mesh.polygons,faces))
assert all(abs(a-b)<1e-7 for v,p in zip(mesh.vertices,points) for a,b in zip(v.co,p))
assert 1.78<player.dimensions.z<1.82
print("PASS: base, eyes, subdivision, groups and body OBJ round trip")
