"""Non-destructive art study on the ME-38 athlete. Run with the saved base open."""
from math import sin,cos,exp,sqrt,pi
from pathlib import Path
import sys
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0,str(Path(__file__).resolve().parent))
import figure_studio as studio

out=studio.ROOT/"Builds/Review/ME39F"
out.mkdir(exist_ok=True,parents=True)
studio.OUT=out
scene=bpy.context.scene
player=bpy.context.view_layer.objects.active
assert bpy.app.background and Path(bpy.data.filepath).name=="Kai-Base-ME38.blend"
mesh=player.data
studio.inspect_body(player)
bpy.context.preferences.filepaths.save_version=0
scene.cycles.samples=16
scene.world.color=(.045,.066,.11)


def g(x):
    return exp(-x*x)


def ramp(t):
    return min(1,max(0,t))


def v(x,y,h):
    return Vector((x,-y,h))*.001


def coords(p):
    return p.x*1000,-p.y*1000,p.z*1000


def check(obj):
    data=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    polys=[tuple(f.vertices) for f in data.polygons]
    tree=BVHTree.FromPolygons([p.co for p in data.vertices],polys)
    pairs=[(i,j) for i,j in tree.overlap(tree) if i<j and not set(polys[i]).intersection(polys[j])]
    print("Body intersections",len(pairs),[tuple(round(c,3) for c in data.polygons[i].center) for i,j in pairs[:3]])
    assert not pairs
    return tree


def crown_height(h):
    # Ease into a shorter vault above the brows with no kink at the temples.
    t=max(0,h-1668)
    return h-.29*(t-9 if t>=18 else t*t/36)


player.shape_key_add(name="ME38 • original")
face=player.shape_key_add(name="Kai • planes",from_mix=False)
form=player.shape_key_add(name="Winger • lean build",from_mix=False)
for vert in mesh.vertices:
    x,f,h=coords(vert.co)
    u=abs(x)
    side=1 if x>0 else -1
    if h>1510:
        # Raise the gonial angle towards the ear and emphasise the
        # transition from the cheek arch to the masseter.
        front=ramp((f-28)/40)
        jaw=g((h-1577)/26)*ramp((u-15)/39)
        cheek=g((h-1627)/17)*g((u-45)/21)*front
        orbital=g((h-1665)/9)*g((u-29)/24)*front
        dx=side*(3.2*jaw-.3*cheek-.5*g((h-1601)/19)*g((u-54)/16))
        dy=2.5*orbital+.48*cheek+2.2*g((h-1603)/17)*g((u-45)/12)*front
        dy+=front*(2*g((h-1564)/9)*g(x/20)-1.1*g((h-1582)/4)*g(x/18))
        dy+=front*(1.8*g((h-1632)/22)*g(x/7)-2*g((h-1610)/4)*g((u-8)/4))
        dy+=4*g((h-1591)/24)*ramp(-f/65)
        dh=1.15*jaw-2.3*orbital*g((u-15)/17)+.8*side*orbital
        dh-=1.25*g((h-1655)/3.8)*front*g((u-31)/12)
        dh-=3*g((h-1595)/60)*front
        dx-=side*3*g((u-79)/10)*g((h-1634)/31)
        face.data[vert.index].co=v(x+dx,f+dy,crown_height(h+dh))
    else:
        # A continuous fit across both axillae. Keep wrists, kneecaps and
        # ankles in proportion, and preserve vertical bone lengths.
        upper=g((h-1320)/222)
        trunk=g((h-1060)/250)
        leg=g((h-736)/207)
        arm=ramp((u-172)/83)
        taper=ramp((1510-h)/130)
        narrow=(.166*upper+.074*trunk+.100*leg+.018*g((h-404)/130))*taper
        # Bring forearms and hands closer to the hips without flattening fingers.
        x2=x*(1-narrow)-side*arm*(46*g((h-882)/280)+19*g((h-1120)/177))
        depth=.15*upper+.081*trunk+.113*leg+.043*g((h-390)/149)
        f2=f*(1-depth*taper*(1-arm*ramp((990-h)/130)))
        f2-=ramp(f/55)*6*g((h-1324)/52)*g((u-76)/58)
        f2+=ramp(-f/55)*6*g((h-1330)/100)*g((u-89)/54)
        form.data[vert.index].co=v(x2,f2,h-6*upper*ramp((u-93)/112))

# Relax the transition between the back of the jaw and the nape.
neighbors=[[] for p in mesh.vertices]
for e in mesh.edges:
    a,b=e.vertices
    neighbors[a].append(b)
    neighbors[b].append(a)
for _ in range(9):
    prior=[p.co.copy() for p in face.data]
    for i,p in enumerate(prior):
        x,f,h=coords(p)
        if f<27 and 1530<h<1630:
            t=.78*g((h-1582)/29)*ramp((26-f)/45)
            avg=sum((prior[k] for k in neighbors[i]),Vector())/len(neighbors[i])
            face.data[i].co=p.lerp(avg,t)
# Refit the seven original ear loops without changing the cage order.
# Heights run from the attached lobe up to the helix. Depth is forward.
from mathutils.kdtree import KDTree
lookup=KDTree(len(mesh.vertices))
for p in mesh.vertices:
    lookup.insert(p.co,p.index)
lookup.balance()
ear_tones={}
for s in (-1,1):
    for ring,((w,r,b),(width,height,x0)) in enumerate(zip(
        [(10,21,72),(12,27,77),(12,26,82),(10,24,83),(9,22,78),(6,16,80),(4,10,76)],
        [(11,22,71),(15,30,76),(15.7,31,81),(13,28,83),(10.8,23,76),(8,18,78),(5,11,74)])):
        for i in range(24):
            t=(i-2)*pi/12
            a=-cos(t)
            q=-sin(t)*s
            y=r*a
            d=w*q*(1+.18*a)
            key=(s*(b+.10*y-.17*d),9+d-.19*y,1639+y)
            _,index,error=lookup.find(v(*key))
            assert error<.00001 and index not in ear_tones,(error,index)
            # Wider superior arc and a short, rounded lobe. The forward
            # wall recedes into the cheek next to the auditory canal.
            # Use different contours on the attached rim and the bowl.
            # The posterior arc is long, the forward edge breaks at the
            # tragus, and the lobe curls underneath rather than tapering.
            y=height*a+1.15*q
            d=width*q*(1+.16*a)-.25*y
            lobe=g((a+.88)/.2)
            if ring in (1,2,3,4):
                d-=2.8*max(0,q)*g((a+.48)/.22)
                d+=1.3*lobe*q
                d-=1.75*max(0,-q)*g((a-.4)/.5)
            if ring>=5:
                d+=.6
                y-=.9
            x=x0+2*a-.24*d
            x-=max(q,0)*g((a-.04)/.32)*3
            x+=1.7*lobe
            # Carry the anterior loops from temple to concha in order.
            # Unlike the free helix they must never roll back over the cheek.
            attach=ramp((q-.14)/.56)*ramp((.80-a)/.42)
            attach=attach*attach*(3-2*attach)
            distance=[19.5,16.8,14.1,11.8,9.3,7,5][ring]
            join_x=[69.3,70.2,71.1,72.2,72.6,72.8,72.1][ring]
            d+=attach*(distance*q-.14*y-d)
            x+=attach*(join_x+1.1*a-x)
            face.data[index].co=v(s*x,9+d,1639+y)
            tone=[.81,.94,1,.96,.48,.66,.34][ring]
            ear_tones[index]=tone+attach*([1,1,1,.98,.92,.84,.58][ring]-tone)

# Round the cranial vault behind the brow without lifting the hairline.
def vault(p):
    x,f,h=coords(p)
    if h<=1580 or f>110:
        return p
    t=ramp((h-1580)/65)*ramp((105-f)/60)
    dz=9*g((f-8)/61)*ramp((h-1680)/80)
    df=(10*g((h-1737)/53)+7*g((h-1605)/29))*ramp((-f-30)/46)
    return v(x,f+t*df,h+t*dz)


for p in face.data:
    p.co=vault(p.co)
face.value=form.value=1
tree=check(player)


def surface(x,h):
    hit=tree.ray_cast(v(x,260,h),Vector((0,1,0)))[0]
    assert hit is not None,(x,h)
    return -1000*hit.y


def paint(name,rgb,rough=.62):
    m=studio.material(name,rgb)
    m.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value=rough
    return m


def piece(name,points,faces,mat):
    data=bpy.data.meshes.new(name)
    data.from_pydata(points,[],faces)
    data.update()
    obj=bpy.data.objects.new(name,data)
    bpy.context.collection.objects.link(obj)
    data.materials.append(mat)
    for p in data.polygons:
        p.use_smooth=True
    return obj


def shell(name,rows,mat,closed=True):
    n=len(rows[0])
    faces=[]
    for i in range(len(rows)-1):
        for j in range(n if closed else n-1):
            a=i*n+j
            b=i*n+(j+1)%n
            faces.append((a,b,b+n,a+n))
    return piece(name,[p for row in rows for p in row],faces,mat)


def strand(name,path,width,depth,mat,normal,segments=10):
    # Transport a flattened oval along each sculpted guide.
    rows=[]
    for j,p in enumerate(path):
        tangent=(path[min(len(path)-1,j+1)]-path[max(0,j-1)]).normalized()
        n=normal(p)
        across=tangent.cross(n).normalized()
        up=across.cross(tangent)
        rows.append([p+.001*(across*(width[j]*cos(a*2*pi/segments))+
                              up*(depth[j]*sin(a*2*pi/segments)))
                     for a in range(segments)])
    return shell(name,rows,mat)


def portrait(label,angle):
    studio.render(scene,label,angle,(0,-.025,1.612),.492,800,900)


if "--review" in sys.argv:
    portrait("Clay",.61)
    portrait("ClaySide",pi/2)
    studio.render(scene,"Figure",.42,(0,0,.9),1.98,630,1200)

skin=paint("Honey • warm key",(.50,.228,.121),.63)
attr=mesh.color_attributes.new(name="Pigment",type="FLOAT_COLOR",domain="POINT")
for i,vert in enumerate(mesh.vertices):
    x,f,h=coords(vert.co)
    u=abs(x)
    front=ramp((f-50)/40)
    jaw=g((h-1578)/34)*ramp((f-8)/56)
    cheek=g((u-45)/18)*g((h-1624)/18)*front
    eye=g((u-31)/18)*g((h-1653)/11)*front
    nose=g((u-8)/5)*g((h-1610)/3)*front
    mouth=g((h-1591)/6)*ramp((25-u)/6)*front
    seam=g((h-1591)/1.55)*ramp((24-u)/4)*front
    occ=1-.26*eye-.36*nose-.57*seam-.15*jaw-.23*g((h-1543)/32)
    occ*=ear_tones.get(i,1)
    attr.data[i].color=((.44+.024*cheek-.11*mouth)*occ,
                        (.184-.018*cheek-.15*mouth)*occ,
                        (.092-.043*mouth+.018*jaw)*occ,1)
nodes=skin.node_tree.nodes
color=nodes.new("ShaderNodeVertexColor")
color.layer_name="Pigment"
skin.node_tree.links.new(color.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
# Register the local diffuse atlas to sculpt landmarks in the neutral cage.
# Exclude the back of the head and fade into vertex colour at the temples.
uv=mesh.uv_layers.new(name="Kai projection")
mask=mesh.color_attributes.new(name="Face blend",type="FLOAT_COLOR",domain="POINT")
stations=[(1554,1195),(1574,1056),(1591,927),(1611,769),(1618,715),
          (1637,579),(1650,507),(1666,421),(1694,268),(1745,23)]
for i,p in enumerate(mesh.vertices):
    x,f,h=coords(p.co)
    t=ramp((f-32)/47)*ramp((72-abs(x))/16)*ramp((h-1553)/18)*ramp((1744-h)/26)
    mask.data[i].color=(t,t,t,1)
for loop in mesh.loops:
    x,f,h=coords(mesh.vertices[loop.vertex_index].co)
    y=0
    for (a,b),(c,d) in zip(stations,stations[1:]):
        if a<=h<c:
            y=b+(d-b)*(h-a)/(c-a)
    # Keep painted pupils off the eyelid folds.
    if 13<abs(x)<50 and abs(h-1650)<10:
        y+=(-10 if h>1650 else 10)*g((h-1650)/7)
    uv.data[loop.index].uv=(.5+x*(5.75+.48*g((h-1590)/20))/1254,1-y/1254)
tex=nodes.new("ShaderNodeTexImage")
tex.image=bpy.data.images.load(str(studio.ROOT/"Assets/_Project/Presentation/Resources/KaiSkin.png"))
tex.image.pack()
blend=nodes.new("ShaderNodeVertexColor")
blend.layer_name="Face blend"
mix=nodes.new("ShaderNodeMixRGB")
link=skin.node_tree.links.new
link(blend.outputs[0],mix.inputs[0])
link(color.outputs[0],mix.inputs[1])
link(tex.outputs[0],mix.inputs[2])
link(mix.outputs[0],nodes["Principled BSDF"].inputs["Base Color"])
mesh.materials[0]=skin
brow=paint("Espresso",(.023,.010,.007))
white=paint("Sclera",(.36,.34,.30),.28)
limbal=paint("Limbal ring",(.021,.010,.006),.23)
iris=paint("Chestnut",(.058,.023,.007),.24)
pupil=paint("Pupil",(.003,.003,.005),.14)
light=paint("Eye light",(.99,.97,.86),.23)

for s in (-1,1):
    eye=bpy.data.objects["Eye.L" if s>0 else "Eye.R"]
    eye.data.materials[0]=white
    eye.scale=(.91,1,.92)
    for label,rad,offset,mat in [("Ring",6.3,.14,limbal),("Iris",5.7,.26,iris),
                                  ("Pupil",2.85,.38,pupil),("Catch",.86,.52,light)]:
        rows=[]
        for j in range(6):
            row=[]
            for i in range(40):
                a=2*pi*i/40
                r=rad*(1-j*.1999)
                x=r*cos(a)+(-1.9 if label=="Catch" else 0)
                h=r*sin(a)+(2.48 if label=="Catch" else .35)
                row.append(v(s*31+x,89+sqrt(361-x*x-h*h)+offset,1650+h))
            rows.append(row)
        shell(label,rows,mat)
    for label in ("Lid",):
        path=[]
        widths=[]
        for j in range(33):
            t=j/32
            x=s*(16.8+28.4*t)
            h=1648.4+2.7*t+4.0*sin(pi*t)**.65
            w=.12+.56*sin(pi*t)**.55
            path.append(v(x,surface(x,h)+.17,h))
            widths.append(w)
        strand(label,path,widths,[.07+w*.24 for w in widths],brow,lambda p:Vector((0,-1,0)))

# Seat hair on the sculpted cranium. Shape the receding temples independently
# from the nape and sweep a broken part to the player's right.
hair=[paint("Ink "+str(i),rgb,.76) for i,rgb in enumerate(
    [(.009,.011,.019),(.017,.021,.034),(.021,.024,.034),(.047,.046,.061)])]
origin=v(0,12,1686)
rows=[]
for j in range(27):
    row=[]
    for i in range(100):
        a=i*2*pi/100
        c=cos(a)
        cut=1.86-.53*c-.26*c*c+.155*ramp((c-.48)/.47)+.14*g((c-.4)/.22)+.36*ramp(-c*3)+.012*sin(13*a)
        # Leave the helix outside the scalp shell.
        cut-=.32*g((c-.03)/.35)+.13*g((c+.53)/.42)
        phi=cut*(1-j/26.01)
        normal=Vector((sin(a)*sin(phi),-c*sin(phi),cos(phi)))
        hit=tree.ray_cast(origin,normal)[0]
        assert hit is not None
        layer=(.002+.009*sin(j*pi/52)**3+.002*cos(9*a)*sin(j*pi/26))
        row.append(hit+normal*layer)
    rows.append(row)
shell("Undercut",rows,hair[0])


# Compress only the outer hair tips towards an oval profile,
# preserving small differences in strand height and the exposed fringe.
def envelope(p):
    x,f,h=coords(p)
    z=h-1660
    y=f-12
    if z>0:
        r=sqrt((y/121)**2+(z/134)**2)
        blend=ramp((r-.83)/.19)*ramp((118-f)/40)
        scale=1-.80*blend*(1-1/max(.01,r))
        f=12+y*scale
        h=1660+z*scale
    f+=ramp((-f-56)/44)*(17*g((h-1730)/53)+13*g((h-1610)/46))
    h+=8*g((f-10)/55)*ramp((h-1710)/60)
    return v(x,f,h)


def locks(a,b,c,d,w,seed):
    a,b,c,d=map(lambda q:v(q[0],q[1],crown_height(q[2])+8*g((q[1]-18)/56)*ramp((q[2]-1720)/75)),(a,b,c,d))
    for k in range(4):
        path=[]
        widths=[]
        depths=[]
        for i in range(19):
            t=i/18
            q=t*(1-.034*abs(k-2))
            p=a*(1-q)**3+b*(3*q*(1-q)**2)+c*(3*q*q*(1-q))+d*q**3
            along=((b-a)*(1-q)**2+(c-b)*(2*q*(1-q))+(d-c)*q*q).normalized()
            n=(p-origin).normalized()
            cross=along.cross(n).normalized()
            taper=sin((.035+.965*t)*pi)**.83
            lift=0 if k==0 else w*(.38+.05*sin(seed+k))*taper
            drift=(k-2.5)*w*.41 if k else 0
            p+=.001*(lift*n+cross*(drift*(1-.42*t)+1.6*sin(6*q+seed+k)*taper))
            path.append(envelope(p))
            widths.append(.06+w*(1 if k==0 else .32)*taper)
            depths.append(.05+w*(.57 if k==0 else .18)*taper)
        strand("Sweep",path,widths,depths,hair[1 if not k else (k+seed)%3],
               lambda p:(p-origin).normalized(),8)


for s in (-1,1):
    for i in range(11):
        a=.96+i*.203
        def around(r,h,q):
            return (s*r*sin(q),12+r*1.19*cos(q),h)
        locks(around(56,1760,a),around(87,1740,a+.04),around(86,1685,a+.28),
              around(72,1638+28*cos(a)+17*sin(i*4)+27*g((a-1.3)/.47),a+.42),11,i)
    for i in range(10):
        z=85-16*i
        height=1814+19*sin(i*2.55+s)
        locks((17,z,1750+24*sin(i*.36)),(s*39,z+28,height),
              (s*(82+8*sin(i)),z+5,height-32),(s*(67+5*cos(i*5)),z-28,1714+21*sin(i*4)),
              13+3*sin(i),i)
for i,(a,b,c,d,w) in enumerate([
    ((19,78,1752),(-7,152,1844),(-96,115,1718),(-93,44,1681),14),
    ((24,83,1756),(-20,144,1815),(-88,111,1747),(-95,52,1714),11),
    ((24,83,1764),(-8,144,1791),(-78,123,1730),(-71,88,1666),11),
    ((20,85,1759),(-17,145,1780),(-63,132,1720),(-45,115,1676),9),
    ((15,88,1754),(-25,156,1763),(-41,132,1704),(-24,121,1657),8),
    ((12,91,1756),(-12,148,1750),(-33,127,1696),(-15,122,1673),4),
    ((18,85,1758),(41,146,1810),(89,103,1725),(78,67,1667),12),
    ((19,88,1759),(78,146,1796),(79,69,1737),(81,39,1699),9),
    ((14,90,1762),(47,140,1767),(71,106,1726),(53,113,1681),7)
]):
    locks(a,b,c,d,w,i)

# Overlapping rear layers sweep behind the ears. Alternate their length
# and parting to interrupt the outline from both profile cameras.
for s in (-1,1):
    for i in range(14):
        a=1.18+i*.149
        def p(r,h,b):
            return (s*r*sin(b),9+1.21*r*cos(b),h)
        locks(p(41,1764,a-.38),p(78,1792+16*sin(i*3),a-.3),
              p(85,1717+14*cos(i),a+.18),p(75,1658+28*cos(a)+13*sin(i*5)+18*g((a-1.18)/.36),a+.46),
              9+3*sin(i)**2,i)

for i in range(13):
    a=(i-6)*.165
    x=sin(a)
    z=cos(a)
    locks((36*x,8-42*z,1780),(87*x,-92*z,1822+10*sin(i)),
          (93*x,-121*z,1728+15*sin(i*2)),(74*x,-91*z,1635+14*sin(i*4)),11,i)

# Break up the dark plane above the ear without crossing the helix.
for side in (-1,1):
    for i in range(9):
        y=67-i*10
        locks((side*48,y+5,1770),(side*86,y+14,1754+i*3),
              (side*94,y-24,1711+i*2),(side*81,y-42,1672+6*sin(i*5)),6,i)


blue=paint("Glasswater blue",(.012,.038,.202))
night=paint("Midnight",(.008,.019,.073))
aqua=paint("Lagoon",(.009,.64,.57))
gold=paint("Amber",(.98,.46,.025))
ivory=paint("Chalk",(.93,.94,.88))
# Pattern pieces follow the two sculpt keys, with independent hems.
def garment(name,pick,offset,mat):
    fs=[f for f in mesh.polygons if pick(*coords(f.center))]
    ids=sorted({k for f in fs for k in f.vertices})
    remap={k:i for i,k in enumerate(ids)}
    pts=[]
    for k in ids:
        co=face.data[k].co+form.data[k].co-mesh.vertices[k].co
        x,f,h=coords(co)
        p=co+mesh.vertices[k].normal*(.001*offset(x,f,h))
        if name.endswith("top"):
            p.z-=.029*g((h-951)/54)*(.84+.16*cos(.042*x))
        elif name.endswith("shorts"):
            # Flare out from the hip without pushing the inseams together.
            flare=ramp((959-h)/228)
            outer=ramp((abs(x)-48)/94)
            p.x+=.016*flare*outer*(1 if x>0 else -1)
            p.y+=.001*flare*(16+4*sin(.086*x+.013*h))*mesh.vertices[k].normal.y
            p.z-=.025*flare**2
        pts.append(p)
    obj=piece(name,pts,[[remap[k] for k in f.vertices] for f in fs],mat)
    smooth=obj.modifiers.new("Tailoring","SUBSURF")
    smooth.levels=smooth.render_levels=2
    seam=obj.modifiers.new("Hem","SOLIDIFY")
    seam.thickness=.002
    seam.offset=-1
    return obj


def drape(x,f,h):
    waist=g((h-1080)/130)
    fold=sin(h*.048+.048*abs(x))+sin(h*.079-.025*x)
    # Let the fabric hang away from the waist and upper arm.
    sleeve=ramp((abs(x)-143)/50)*g((h-1270)/104)
    hem=g((h-975)/63)
    return 9+waist*(33+4.5*fold)+14*hem+14*sleeve+5*g((h-1320)/70)


shirt=garment("No. 7 • top",lambda x,f,h: (949<h<1480 and (abs(x)<191 or h>1236)),
              drape,blue)
shorts=garment("No. 7 • shorts",lambda x,f,h: 693<h<978 and abs(x)<201,
                lambda x,f,h: 9+3*g((h-730)/85),night)
for obj in (shirt,shorts):
    obj.data.materials.append(aqua)
    obj.data.materials.append(night)
    obj.data.materials.append(gold)
    for poly in obj.data.polygons:
        x,f,h=coords(poly.center)
        if obj==shirt:
            if h>1460 or abs(x)>151 and 1215<h<1255:
                poly.material_index=2

        elif h<689:
            poly.material_index=1

# Fit the piping to the finished jersey rather than the body underneath.
cloth=BVHTree.FromObject(shirt,bpy.context.evaluated_depsgraph_get())
def fabric(x,h,back=False):
    sign=-1 if back else 1
    hit=cloth.ray_cast(v(x,sign*340,h),Vector((0,sign,0)))[0]
    assert hit is not None,(x,h)
    return -1000*hit.y+sign*1.8


def ribbon(name,a,b,size,mat,back=False):
    rows=[]
    for j in range(41):
        t=j/40
        x=a[0]*(1-t)+b[0]*t
        h=a[1]*(1-t)+b[1]*t
        row=[]
        for i in range(7):
            dx,dh=(b[1]-a[1]),(a[0]-b[0])
            scale=size*(i/6-.5)/sqrt(dx*dx+dh*dh)
            X,H=x+scale*dx,h+scale*dh
            row.append(v(X,fabric(X,H,back)+(1.2 if name=="Badge core" else 0),H))
        rows.append(row)
    shell(name,rows,mat,False)


for s in (-1,1):
    ribbon("Chevron",(0,1320),(s*148,1402),16,aqua)
    ribbon("Collar",(0,1423),(s*67,1469),12,night)
    ribbon("Back trim",(0,1375),(s*142,1418),11,aqua,True)
ribbon("Seven bar",(-64,1300),(64,1300),32,ivory,True)
ribbon("Seven slope",(-50,1296),(36,1073),33,ivory,True)
ribbon("Badge",(69,1391),(69,1432),38,aqua)
ribbon("Badge core",(69,1396),(69,1427),26,night)
# Follow the sleeve with a continuous, slightly tilted captain's band.
band=garment("Captain",lambda x,f,h: x>170 and 1262<h-.33*(x-260)<1304,
             lambda x,f,h:drape(x,f,h)+3.5,gold)
# Separate lace crossings follow the evaluated instep.
for side in (-1,1):
    for i in range(5):
        path=[]
        for j in range(13):
            f=59+i*14+(-1)**i*(j-6)*.7
            x=side*(117+.056*f)+(j-6)*3.7
            hit=tree.ray_cast(v(x,f,153),Vector((0,0,-1)),.14)[0]
            if hit is not None:
                path.append(hit+Vector((0,0,.001)))
        if len(path)>2:
            strand("Lace",path,[2.2]*len(path),[1.6]*len(path),night,lambda p:Vector((0,0,1)))
mesh.materials.append(blue)
mesh.materials.append(aqua)
mesh.materials.append(gold)
mesh.materials.append(night)
for p in mesh.polygons:
    x,f,h=coords(p.center)
    if h<450:
        p.material_index=5 if h<24 else 4 if h<115 else 3 if 380<h<420 else 2

# Sculpt directly on an evaluated copy. Preserve the control cage with
# both live keys in the file for editing, excluded from the beauty render.
detail=bpy.data.meshes.new_from_object(player.evaluated_get(bpy.context.evaluated_depsgraph_get()))
hero=bpy.data.objects.new("Kai • finished surface",detail)
bpy.context.collection.objects.link(hero)
hero.parent=player
player.hide_render=True
player.hide_set(True)
ridges=[
    ([(12,1618),(8,1625),(4,1631),(2,1637),(2,1642),(4,1647),(6,1650),(7,1654),(6,1660)],2.5,2.6),
    ([(3,1643),(6,1645),(10,1646),(15,1645)],1.7,1.9),
    ([(19,1627),(17,1631),(16,1635),(19,1640)],3.4,2.4)]
def ridge(f,h,path,width):
    level=0
    for i,((x,y),(a,b)) in enumerate(zip(path,path[1:])):
        dx,dy=a-x,b-y
        t=ramp(((f-x)*dx+(h-y)*dy)/(dx*dx+dy*dy))
        d2=(f-x-t*dx)**2+(h-y-t*dy)**2
        fade=sin(pi*(i+t)/(len(path)-1))**.62
        level=max(level,exp(-d2/width**2)*fade)
    return level


tones=detail.color_attributes["Pigment"]
for p in detail.vertices:
    x,f,h=coords(p.co)
    if not (abs(x)>68 and -10<f<28 and 1614<h<1667):
        continue
    side=1 if x>0 else -1
    weight=ramp((abs(x)-68)/4)*ramp(side*p.normal.x*2)
    fold=sum(height*ridge(f,h,path,width) for path,width,height in ridges)
    bowl=g((f-11)/3.7)*g((h-1635)/5.4)
    relief=weight*(fold-1.15*bowl)
    p.co.x+=side*.001*relief
    old=tones.data[p.index].color
    strength=1+weight*(.16*fold-.57*bowl)
    tones.data[p.index].color=(*[a*strength for a in old[:3]],1)
detail.update()
check(hero)

studio.render(scene,"Ear",1.49,(0,-.01,1.637),.132,700,700)
portrait("Portrait",.52)
portrait("Profile",pi/2)
portrait("Front",0)
for name,angle in [("Kit",0),("Side",pi/2),("Back",pi)]:
    studio.render(scene,name,angle,(0,0,.91),2,680,1200)
# Select a camera view on open. Save the controls at full value.
cam=scene.camera
cam.location=(2,-3.46,1.565)
cam.rotation_euler=(Vector((0,-.02,1.565))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=.545
scene.render.resolution_x=900
scene.render.resolution_y=1000
scene.render.filepath="//Kai-Portrait.png"
for screen in bpy.data.screens:
    for area in screen.areas:
        if area.type=="VIEW_3D":
            view=area.spaces.active
            view.region_3d.view_perspective='CAMERA'
            view.overlay.show_overlays=False
            view.shading.type='MATERIAL'
bpy.ops.object.select_all(action="DESELECT")
player.hide_set(False)
player.display_type="WIRE"
player.select_set(True)
bpy.context.view_layer.objects.active=player
player.active_shape_key_index=1
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Kai-Studio.blend"))
