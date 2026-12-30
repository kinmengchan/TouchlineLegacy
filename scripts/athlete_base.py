"""Original ME-38 subdivision cage. Measurements in mm, front toward -Y."""
from pathlib import Path
from math import pi,sin,cos,exp,sqrt
import sys
import bpy,bmesh
from mathutils.bvhtree import BVHTree
sys.path.insert(0,str(Path(__file__).resolve().parent))
from figure_studio import inspect_body,setup,material,render,OUT

if not bpy.app.background or bpy.data.filepath:
    raise RuntimeError("Use an empty background session")
bpy.ops.wm.read_factory_settings(use_empty=True)
P=[]
F=[]
N=64


def point(x,h,f):
    P.append((x*.001,-f*.001,h*.001))
    return len(P)-1


def join(a,b,skip=()):
    assert len(a)==len(b)
    for i in range(len(a)):
        if i not in skip:
            j=(i+1)%len(a)
            F.append((a[i],a[j],b[j],b[i]))


def cap(a):
    # Keep small fingertip poles to five spokes at most.
    assert len(a)%2==0
    if len(a)>=12:
        # A relaxed quad grid fills the crown, soles and recessed sockets.
        # Match opposite boundaries instead of creating a high-valence pole.
        w=len(a)//4
        h=len(a)//2-w
        path=([(i,0) for i in range(w)]+[(w,j) for j in range(h)]
              +[(i,h) for i in range(w,0,-1)]+[(0,j) for j in range(h,0,-1)])
        ids=dict(zip(path,a))
        uv={p:P[k] for p,k in ids.items()}
        interior=[(i,j) for i in range(1,w) for j in range(1,h)]
        for i,j in interior:
            uv[i,j]=tuple((l*(w-i)+r*i)/w for l,r in zip(uv[0,j],uv[w,j]))
        for _ in range(48):
            for i,j in interior:
                neighbors=(uv[i-1,j],uv[i+1,j],uv[i,j-1],uv[i,j+1])
                uv[i,j]=tuple(sum(v)/4 for v in zip(*neighbors))
        for p in interior:
            ids[p]=len(P)
            P.append(uv[p])
        for i in range(w):
            for j in range(h):
                F.append((ids[i,j],ids[i+1,j],ids[i+1,j+1],ids[i,j+1]))
        return
    center=tuple(sum(P[k][j] for k in a)/len(a) for j in range(3))
    m=len(P)
    P.append(center)
    for i in range(0,len(a),2):
        F.append((a[i],a[i+1],a[(i+2)%len(a)],m))


def g(t):
    return exp(-t*t)


def section(h,w,front,rear,shape=None):
    result=[]
    for j in range(N):
        a=j*2*pi/N
        c=cos(a)
        x=w*sin(a)
        z=(front+rear+(front-rear)*c)/2
        result.append(point(*(shape(x,h,z,c) if shape else (x,h,z))))
    return result


def chest(x,h,z,c):
    u=abs(x)
    if c>0:
        # Sternum, pectorals, costal arch and paired abdominal columns.
        z+=c*(20*g((u-78)/68)*g((h-1330)/49)-6*g(x/12)*g((h-1310)/90)
              -8*g((h-1279-.09*u)/9)*g((u-80)/68)
              +8*g((h-1425+.12*u)/10)*g((u-85)/76)
              +10*g((u-38)/35)*sum(g((h-y)/29) for y in (1235,1175,1118))
              -3*g(x/12)*g((h-1155)/90)-4*g(x/8)*g((h-1075)/7)
              +8*g((u-20-.35*(h-1450))/8)*g((h-1496)/58))
    else:
        z+=c*(13*g((u-87)/54)*g((h-1340)/86)-8*g(x/14)*g((h-1260)/175)
              +9*g((u-76)/51)*g((h-932)/68))
    return x,h,z


# A continuous torso from the compression-short gusset to the nape.
body=[]
for h,w,f,b in [
    (858,173,91,-111),(886,177,98,-131),(925,175,101,-140),(963,167,97,-128),
    (997,154,96,-108),(1011,151,96,-101),(1020,150,96,-98),
    (1050,144,100,-92),(1076,140,103,-89),(1101,138,104,-87),
    (1135,140,104,-89),(1160,143,103,-92),(1195,151,104,-99),
    (1223,160,107,-104),(1250,170,107,-111),(1274,178,108,-118),
    (1294,183,111,-122),(1320,191,113,-127),(1354,197,112,-128),
    (1386,201,102,-120),(1419,196,84,-103),(1444,167,73,-91),
    (1461,134,60,-80),(1479,86,47,-68),(1498,62,43,-64),
    (1521,54,49,-60),(1539,51,51,-62),(1547,51,55,-65)]:
    r=section(h,w,f,b,chest)
    if body:
        join(body[-1],r,[j for center in (16,48) for j in range(center-4,center+4)]
             if 16<len(body)<=21 else ())
    body.append(r)


def bridge(a,b,n,drop=0):
    ids=[]
    for i in range(1,n):
        t=i/n
        x,y,z=[p+(q-p)*t for p,q in zip(P[a],P[b])]
        ids.append(point(x*1000,z*1000-drop*sin(pi*t),-y*1000))
    return ids


gusset=bridge(body[0][0],body[0][32],4,25)
for side in (-1,1):
    last=[body[0][(j*side)%N] for j in range(33)]+gusset[::-1]
    for h,center,w,f,b in [
        (830,91,89,94,-111),(791,94,89,102,-97),(745,99,86,105,-85),
        (708,102,82,103,-76),(695,103,80,102,-73),(691,103,79,101,-72),
        (680,104,77,99,-68),(648,104,73,94,-62),(607,106,66,84,-56),
        (568,106,59,73,-47),(537,106,54,65,-41),(518,106,51,66,-42),
        (496,107,49,62,-45),(478,107,48,55,-48),(450,108,50,47,-57),
        (418,108,55,43,-71),(385,110,57,38,-81),(348,111,54,33,-81),
        (304,113,48,29,-71),(255,115,39,25,-59),(201,116,32,24,-46),
        (148,117,30,27,-41),(112,117,34,38,-43),(89,117,35,60,-47),
        (75,117,38,110,-52),(58,117,45,170,-55),(43,117,49,200,-56),
        (28,117,50,209,-56),(16,117,49,210,-56),(9,117,46,207,-53),
        (6,117,41,195,-47)]:
        row=[]
        for i in range(36):
            a=(16-i)*pi/18
            c,s=cos(a),sin(a)
            v=(f+b+(f-b)*s)/2
            # Medial teardrop, outer quad, patella, tibia and Achilles.
            x=center+w*c+5*g((h-678)/79)*max(c,0)-6*g((h-562)/37)*max(-c,0)
            v+=max(s,0)*(6*g((h-525)/20)*g(c/.52)+4*g((h-346)/99)*g((c+.17)/.19))
            v-=max(-s,0)*7*g((h-380+32*c)/48)*g((abs(c)-.4)/.35)
            if h<85:
                x+=.056*v
                x-=c*10*g((v+21)/65)
            row.append(point(side*x,h,v))
        join(last,row)
        last=row
    cap(last)

    # Continuous axillary opening. Travel around it from the bottom
    # front corner, then follow the humerus down into the wrist.
    def pit(y,j):
        return body[y][(j*side)%N]
    last=([pit(16,j) for j in range(12,20)]+[pit(y,20) for y in range(16,21)]
          +[pit(21,j) for j in range(20,12,-1)]+[pit(y,12) for y in range(21,16,-1)])
    arm=[]
    for x,h,f,w,d,tilt in [
        (199,1362,-7,67,68,.994),(225,1357,-5,68,74,.87),
        (237,1329,-4,68,73,.55),(249,1301,-3,59,67,.40),
        (261,1266,-3,53,64,.34),(275,1220,-5,51,61,.32),
        (290,1177,-10,44,52,.31),(301,1146,-15,39,44,.29),
        (305,1128,-16,40,46,.28),(311,1100,-12,42,47,.24),
        (320,1060,-4,43,46,.21),(329,1018,8,38,40,.20),
        (339,972,23,31,33,.19),(345,938,36,27,29,.19),
        (348,922,42,26,28,.20),(351,910,46,27,30,.22),
        (355,887,51,25,40,.22),(359,861,55,21,43,.22),
        (360,841,58,17,40,.19)]:
        row=[]
        for j in range(26):
            a=(j-4)*pi/13
            lateral=-cos(a)
            depth=-sin(a)
            dx=w*lateral*sqrt(1-tilt*tilt)
            df=d*depth+6*g((h-1220)/45)*max(depth,0)
            # The inside of the shoulder turns sharply into the armpit.
            # Let that arc unfold before expanding the biceps.
            if h>=1266:
                inner={1362:(193,1295),1357:(201,1289),1329:(205,1277),
                       1301:(208,1261),1266:(212,1244)}
                px,ph=inner[h]
                weight=max(0,-lateral)**2
                dx+=(px-x+w*sqrt(1-tilt*tilt))*weight
                up=(ph-h+tilt*w)*weight
            else:
                up=0
            if h==841:
                t=(j-10)%26
                across=min(t,26-t)
                df=-40+80*across/13
                dx=0 if across in (0,13) else (12 if t<13 else -12)
                tilt=0
            row.append(point(side*(x+dx),h+tilt*w*lateral+up,f+df))
        join(last,row,range(0,4) if 15<len(arm)<=17 else ())
        arm.append(row)
        last=row
    thumb=([arm[15][j] for j in range(4)]+[arm[y][4] for y in (15,16)]
           +[arm[17][j] for j in range(4,0,-1)]+[arm[y][0] for y in (17,16)])
    for x,h,f,r in [(320,880,76,15),(313,869,84,13),(309,856,91,11),
                    (306,839,97,10),(305,831,98,8),(305,827,98,5)]:
        row=[]
        for j in range(12):
            a=(j-2)*pi/6
            row.append(point(side*(x-r*cos(a)*.68-r*sin(a)*.46),h+r*cos(a)*.72,f+r*cos(a)*.21-r*sin(a)*.89))
        join(thumb,row)
        thumb=row
    cap(thumb)
    # Each interdigital web is shared by adjacent fingers.
    web=[]
    for i,(lo,hi,length) in enumerate([(0,4,55),(4,7,71),(7,10,79),(10,13,73)]):
        a,b=last[10+hi],last[(10-hi)%26]
        edge=[] if hi==13 else bridge(a,b,2,5)
        ring=last[10+lo:11+hi]+edge+[last[(10-j)%26] for j in range(hi,lo-1,-1)]+web
        if lo==0:
            ring.pop()
        web=edge[::-1]
        # A single vertex forms the outside corner at either end.
        if hi==13:
            ring.pop(hi-lo+1)
        center=58+(i-1.5)*20
        for t,r in [(0.18,8.8),(.34,8.6),(.50,8.4),(.65,7.8),(.87,7),(.95,6),(1,3)]:
            row=[]
            for j in range(len(ring)):
                a=2*pi*(j-(hi-lo)/2)/len(ring)
                row.append(point(side*(360-22*t*t+r*cos(a)),841-t*length,
                                 center+r*sin(a)+(i-1.5)*2*t))
            join(ring,row)
            ring=row
        cap(ring)


# Underside of the jaw fans out from the neck. The rear edge rises
# towards the mastoid, leaving the jaw free in front of the throat.
face=[]
for h,w,f,b in [(1552,53,86,-61),(1555,54,108,-62),(1559,55,116,-63),
    (1566,57,119,-65),(1574,59,115,-69),(1580,60,113,-72),
    (1586,61,115,-74),(1593,62,116,-75),(1599,63,117,-76),
    (1605,64,118,-78),(1610,65,119,-80),(1614,66,120,-82),
    (1618,67,120,-84),(1623,68,120,-85),(1629,69,119,-86),
    (1637,70,117,-87),(1643,71,115,-88),(1649,71,113,-89),
    (1656,71,114,-90),(1663,71,116,-91),(1669,72,117,-92),
    (1677,73,117,-93),(1690,74,116,-94),(1706,76,112,-94),
    (1727,76,106,-91),(1744,73,98,-85),(1761,67,86,-75),
    (1776,56,72,-62),(1789,41,54,-42),(1798,25,34,-23),(1801,10,15,-6)]:
    def planes(x,y,z,c):
        u=abs(x)
        # The nape rises continuously behind the chin.
        if h<1605:
            y+=(1605-h)*(.36*(1-max(c,0)**2)+.14*max(-c,0))
            z-=max(0,c)*(1-c)*43*g((h-1556)/18)
            x*=1-.11*g((h-1556)/19)
            y+=max(0,1595-h)*.14*max(-c,0)
        # Let the mandible turn up just below the ear. The posterior
        # skull rounds above the nape rather than continuing the jaw.
        y+=10*g((h-1571)/43)*g((c+.19)/.62)
        z+=2*g((h-1582)/43)*max(-c,0)
        if c<=0:
            return x,y,z
        z+=g((h-1565)/11)*g(x/18)*2
        def bump(a,b,w,d):
            return g((u-a)/w)*g((h-b)/d)
        z+=c*(10*bump(48,1631,20,22)+4*bump(42,1590,21,31)
              +7*bump(56,1576,14,21)+10*bump(29,1666,24,9)
              -6*bump(31,1650,20,11)-5*bump(62,1674,13,17)
              +9*bump(0,1633,11,22)+11*bump(0,1619,10,8)
              +13*bump(12,1615,6,6)-7*bump(7,1610,4,3)
              -5*bump(17,1617,4,6)+2*bump(5,1604,3,6)
              +4*bump(0,1592,22,15))
        return x,y,z
    face.append(section(h,w,f,b,planes))
join(body[-1],face[0])
# Cut real sockets into the cage and turn the edges inward in concentric loops.
patches=[(2,8,15,19),(-8,-2,15,19),(-5,5,5,9),
         (14,18,11,19),(-18,-14,11,19)]
for i in range(len(face)-1):
    skip=[j%N for a,b,l,h in patches if l<=i<h for j in range(a,b)]
    join(face[i],face[i+1],skip)
cap(face[-1])


def border(shape):
    a,b,l,h=shape
    return ([face[l][j] for j in range(a,b)]+[face[i][b] for i in range(l,h)]
           +[face[h][j] for j in range(b,a,-1)]+[face[i][a] for i in range(h,l,-1)])


def inset(last,phase,profile):
    row=[point(*profile((i-phase)*2*pi/len(last))) for i in range(len(last))]
    join(last,row)
    return row


for k,side in enumerate((1,-1)):
    last=border(patches[k])
    for width,top,bottom,ridge in [(18,10,9,4),(17,8,7,1.3),(16,6.5,5.6,2.1),
                                   (15,5.4,4.2,1.3),(14.6,5,3.8,.25),(14.4,5,4,-1.5)]:
        def orbit(t):
            dx=width*sin(t)
            dy=-cos(t)*(bottom if cos(t)>0 else top)+.095*side*dx
            globe=89+sqrt(max(0,19**2-dx*dx-dy*dy))
            return side*31+dx,1650+dy,globe+ridge
        last=inset(last,3,orbit)
    # Recess the socket behind the separate eyes.
    last=inset(last,3,lambda t:(side*31+13*sin(t),1650-6*cos(t),95))
    cap(last)

    last=border(patches[3+k])
    for width,height,out in [(10,21,72),(12,27,77),(12,26,82),
                             (10,24,83),(9,22,78),(6,16,80),(4,10,76)]:
        def ear(t):
            y=-height*cos(t)
            d=-width*sin(t)*side*(1+.18*y/height)
            return side*(out+.10*y-.17*d),1639+y,9+d-.19*y
        last=inset(last,2,ear)
    cap(last)

last=border(patches[2])
for w,top,low,push in [(27,11,10,0),(25,7,8,1),(24,5,6,4),
                       (23,2.5,3,5),(23,.8,1,2.1),(22,.25,.3,.8)]:
    def lips(t):
        x=w*sin(t)
        a=abs(x)
        y=1591-cos(t)*(low if cos(t)>0 else top)-1.1*g((a-17)/6)
        if cos(t)<0:
            y+=1.55*g((a-5)/4)-.7*g(x/3)
        return x,y,119-.014*x*x+push*g(x/21)-1.6*g((a-22)/4)
    last=inset(last,5,lips)
cap(last)


used=sorted({i for f in F for i in f})
indices={v:i for i,v in enumerate(used)}
mesh=bpy.data.meshes.new("Athlete · quad cage")
mesh.from_pydata([P[i] for i in used],[],[[indices[i] for i in f] for f in F])
mesh.update()
bm=bmesh.new()
bm.from_mesh(mesh)
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
bm.to_mesh(mesh)
bm.free()
player=bpy.data.objects.new("Kai · 180 cm · A pose",mesh)
bpy.context.collection.objects.link(player)
inspect_body(player)
assert all(len(f.vertices)==4 for f in mesh.polygons)
clay=material("Limestone",(.54,.48,.42))
shorts=material("Training shorts",(.055,.082,.14))
mesh.materials.append(clay)
mesh.materials.append(shorts)
for f in mesh.polygons:
    f.use_smooth=True
    if .693<f.center.z<1.012 and abs(f.center.x)<.21:
        f.material_index=1
sub=player.modifiers.new("Sculpt preview","SUBSURF")
sub.levels=2
sub.render_levels=2
for side in (-1,1):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=.019,
        location=(side*.031,-.089,1.65))
    eye=bpy.context.object
    eye.name="Eye.L" if side>0 else "Eye.R"
    eye.data.materials.append(clay)
    for f in eye.data.polygons:
        f.use_smooth=True
def intersections(data):
    polys=[list(p.vertices) for p in data.polygons]
    tree=BVHTree.FromPolygons([v.co for v in data.vertices],polys)
    pairs=[(a,b) for a,b in tree.overlap(tree) if a<b and not set(polys[a]).intersection(polys[b])]
    print("Crossings",len(pairs),[tuple(round(x,3) for x in data.polygons[i].center) for i,j in pairs[:5]])
    if pairs:
        from collections import Counter
        print(Counter(tuple(round(abs(k),2) for k in data.polygons[a].center) for a,b in pairs))
    return pairs
assert not intersections(mesh)
evaluated=player.evaluated_get(bpy.context.evaluated_depsgraph_get())
assert not intersections(evaluated.data)
if "--check-only" in sys.argv:
    sys.exit(0)
# Named selections for further manual sculpting and retopology.
for name,ids in [("Head",sum(face,[])),("Torso",sum(body,[])),
                 ("Hands",[i for i in used if abs(P[i][0])>.28 and P[i][2]<.92])]:
    player.vertex_groups.new(name=name).add([indices[i] for i in ids if i in indices],1,"REPLACE")
scene=setup()
for label,a in [("Front",0),("Side",pi/2),("Back",pi),("Quarter",.65)]:
    render(scene,label,a,(0,0,.9),1.97,600,1200)
for label,a in [("Face",0),("Profile",pi/2),("Portrait",.64)]:
    render(scene,label,a,(0,-.013,1.656),.342,760,820)
bpy.ops.object.select_all(action='DESELECT')
player.select_set(True)
bpy.context.view_layer.objects.active=player
# Save a figure-size camera and hide the lighting rig in the viewport.
for obj in scene.objects:
    if obj.type in ("LIGHT","CAMERA"):
        obj.hide_set(True)
scene.camera.location=(0,-4,.9)
scene.camera.rotation_euler=(pi/2,0,0)
scene.camera.data.ortho_scale=1.97
scene.render.resolution_x=600
scene.render.resolution_y=1200
scene.render.filepath="//Kai-Study.png"
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/"Kai-Base.blend"))

# Separate low-resolution quad interchange file. The Blender source
# retains the eyes, material assignments and live subdivision modifier.
with (OUT/"Kai-Cage.obj").open("w") as fp:
    fp.write("# Kai body only, metres, Y up.\no Kai_Base\n")
    for v in mesh.vertices:
        x,y,z=v.co
        fp.write(f"v {x:.8f} {z:.8f} {-y:.8f}\n")
    for f in mesh.polygons:
        fp.write("f "+" ".join(str(i+1) for i in f.vertices)+"\n")

# Draw the actual unsmoothed cage after saving the editable project.
sub.show_render=False
mesh.materials.append(material("Edges",(.008,.022,.037)))
wire=player.modifiers.new("Review edges","WIREFRAME")
wire.use_replace=False
wire.material_offset=2
wire.thickness=.00055
wire.offset=1
render(scene,"Cage",.48,(0,-.013,1.656),.342,760,820)
wire.thickness=.0014
render(scene,"BodyCage",.36,(0,0,.9),1.97,800,1600)
