"""Fit the selected Kai study to actor-local Unity samples. Never write to ArtSource."""
import csv
from pathlib import Path
import sys
import bpy
from mathutils import Vector, Quaternion

sys.path.insert(0,str(Path(__file__).resolve().parent))
import figure_studio as studio

assert bpy.app.background and Path(bpy.data.filepath).name=="Kai-Studio-ME39G.blend"
scene=bpy.context.scene
out=studio.ROOT/"Builds/Review/ME40"
out.mkdir(parents=True,exist_ok=True)
studio.OUT=out
clips={}
with (studio.ROOT/"Logs/ME40.csv").open() as file:
    for clip,tick,*values in csv.reader(file):
        assert len(values)==87
        clips.setdefault(clip,{})[int(tick)]=list(map(float,values))
order=["run","drive","penalty","catch","dive","goal8","goal9","goal10","goal11","pass"]
assert [len(clips[k]) for k in order]==[120,53,113,87,87,120,120,120,120,33]
body=bpy.context.view_layer.objects.active
body.hide_set(True)
data=bpy.data.armatures.new("Kai match study")
rig=bpy.data.objects.new("ME40",data)
scene.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig
rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
names=[]
correction={}
def joint(name,start,end,parent=None,straighten=False):
    b=data.edit_bones.new(name)
    b.head=start
    b.tail=end
    if parent:
        b.parent=data.edit_bones[parent]
    names.append(name)
    if straighten:
        correction[name]=(Vector(end)-Vector(start)).rotation_difference(Vector((0,0,-1)))

joint("Spine",(0,0,.958),(0,0,1.516))
joint("Head",(0,0,1.516),(0,0,1.75),"Spine")
for sign,side in [(-1,".R"),(1,".L")]:
    shoulder=(sign*.186,0,1.399)
    elbow=(sign*.216,.012,1.109)
    knee=(sign*.105,-.008,.522)
    ankle=(sign*.111,0,.112)
    joint("Arm"+side,shoulder,elbow,"Spine",True)
    joint("Forearm"+side,elbow,(sign*.26,-.049,.82),"Arm"+side,True)
    joint("Thigh"+side,(sign*.104,0,.901),knee)
    joint("Shin"+side,knee,ankle,"Thigh"+side)
    joint("Boot"+side,ankle,(sign*.111,-.16,.055),"Shin"+side)
bpy.ops.object.mode_set(mode='OBJECT')

def fade(a,b,x):
    t=max(0,min(1,(x-a)/(b-a)))
    return t*t*(3-2*t)

def weights(name,x,z):
    side=".L" if x>0 else ".R"
    x=abs(x)
    if name=="Lace":
        return {"Boot"+side:1}
    if name=="Captain":
        return {"Arm"+side:1}
    if name in ("Ring","Eye","Iris","Pupil","Catch","Lid","Undercut","Sweep"):
        return {"Head":1}
    skin=name=="Kai • finished surface"
    top=name=="No. 7 • top"
    # Keep lettering on the trunk. Shoulder weights taper through the deltoid.
    if not (skin or top or name=="No. 7 • shorts"):
        return {"Spine":1}
    if z>1.45:
        h=fade(1.468,1.552,z) if skin else 0
        return {"Head":h,"Spine":1-h}
    split=.15+.056*fade(1.21,.93,z)
    if (skin or top) and z>.74 and x>split-.04:
        arm=fade(split-.034,split+.035,x) if z>1.245 else fade(split-.01,split+.01,x)
        fore=fade(1.17,1.045,z)
        return {"Spine":1-arm,"Arm"+side:arm*(1-fore),"Forearm"+side:arm*fore}
    leg=fade(1.035,.812,z)
    shin=fade(.592,.462,z)
    foot=fade(.186,.088,z)
    own=fade(-.047,.047,x)
    other=".R" if side==".L" else ".L"
    return {"Spine":1-leg,"Thigh"+side:leg*(1-shin)*own,"Thigh"+other:leg*(1-shin)*(1-own),
            "Shin"+side:shin*(1-foot),"Boot"+side:foot}

for obj in list(scene.objects):
    if obj.type!="MESH" or obj.hide_render:
        continue
    label=obj.name.rsplit(".",1)[0] if obj.name[-3:].isdigit() else obj.name
    if label in ("Eye.L","Eye.R"):
        label="Eye"
    # Preserve the sculpt masks without binding their vertices to the bones.
    for group in obj.vertex_groups:
        group.name="Mask "+group.name
    groups={}
    for v in obj.data.vertices:
        pos=obj.matrix_world@v.co
        for key,w in weights(label,pos.x,pos.z).items():
            if w<=0: continue
            if key not in groups:
                groups[key]=obj.vertex_groups.new(name=key)
            groups[key].add([v.index],w,'REPLACE')
    mod=obj.modifiers.new("Match pose","ARMATURE")
    mod.object=rig
    mod.use_deform_preserve_volume=True

# The trace stores absolute joint axes in player space, not parent-relative
# Euler angles. Convert the axes once, preserving Kai's own segment lengths.
rest={b.name:b.matrix_local.copy() for b in data.bones}
bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=.11)
ball=bpy.context.object
ball.name="Contact marker"
ball.data.materials.append(studio.material("Match white",(.86,.89,.96)))
ball.data.materials.append(studio.material("Panel",(.027,.075,.16)))
for poly in ball.data.polygons:
    poly.use_smooth=True
    if abs(poly.center.x)>.097 or abs(poly.center.y)>.097 or abs(poly.center.z)>.097:
        poly.material_index=1
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,0,-.004))
ground=bpy.context.object
ground.data.materials.append(studio.material("Practice turf",(.028,.109,.095)))
prev={}
frames={}
frame=0
for clip in order:
    scene.timeline_markers.new(clip,frame=frame+1)
    for tick,row in clips[clip].items():
        frame+=1
        frames[clip,tick]=frame
        ball.location=(row[0],-row[2],row[1]) if any(row[:3]) else (0,0,-3)
        ball.keyframe_insert("location",frame=frame)
        posed={}
        for i,name in enumerate(names):
            x,y,z,a,b,c,d=row[3+7*i:10+7*i]
            bone=rig.pose.bones[name]
            q=Quaternion((d,a,-c,b))
            if name in correction: q=q@correction[name]
            m=q.to_matrix().to_4x4()@rest[name]
            if bone.parent:
                parent=bone.parent.name
                basis=rest[parent].inverted()@rest[name]
                m.translation=posed[parent]@basis.translation
                local=basis.inverted()@posed[parent].inverted()@m
            else:
                m.translation=(x,-z,y)
                local=rest[name].inverted()@m
                bone.location=local.translation
                bone.keyframe_insert("location",frame=frame)
            posed[name]=m
            rot=local.to_quaternion()
            if name in prev and rot.dot(prev[name])<0: rot.negate()
            prev[name]=rot
            bone.rotation_quaternion=rot
            bone.keyframe_insert("rotation_quaternion",frame=frame)
scene.render.fps=60
scene.frame_start=1
scene.frame_end=frame
scene.frame_set(1)
bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
scene.camera.data.ortho_scale=2.45
scene.camera.location=(3,-3,1)
scene.camera.rotation_euler=(Vector((0,0,1))-scene.camera.location).to_track_quat('-Z','Y').to_euler()
scene.render.filepath="//ME40.png"
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Kai-Motion.blend"))
scene.cycles.samples=5
for clip,tick in [('run',8),('drive',-7),('drive',0),('drive',9),('penalty',-35),
                  ('catch',0),('dive',0),('dive',16),('goal8',50),('goal9',42),('goal10',40),('goal11',32),('pass',0)]:
    scene.frame_set(frames[clip,tick])
    horizontal=clip=="dive"
    studio.render(scene,clip+str(tick),.08 if horizontal else (.96 if clip in ("run","drive","penalty","pass") else .34),
                  (-.25,0,.75) if horizontal else (0,0,1.05),3.25 if horizontal else 2.4,640 if horizontal else 448,448 if horizontal else 576)

if "--movie" in sys.argv:
    studio.OUT=out/"Frames"
    studio.OUT.mkdir(exist_ok=True)
    scene.cycles.samples=4
    scene.render.use_persistent_data=True
    n=0
    start=int(sys.argv[sys.argv.index("--start")+1]) if "--start" in sys.argv else 0
    for clip in order:
        # Sample every third 60 Hz pose. Keep contact at tick zero.
        for tick in clips[clip]:
            if tick%3: continue
            if n<start:
                n+=1
                continue
            scene.frame_set(frames[clip,tick])
            strike=clip in ("drive","penalty","pass")
            angle=1.24 if clip=="run" else 1.06 if strike else .09 if clip=="dive" else .38
            focus=(-.24,0,.82) if clip=="dive" else (0,-.26 if strike else 0,1.04)
            studio.render(scene,f"{n:04d}",angle,focus,3.24 if clip=="dive" else 2.92,560,480)
            n+=1
    print("Review frames",n)
