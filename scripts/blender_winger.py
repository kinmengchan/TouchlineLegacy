"""Build an original Glasswater winger in an isolated Blender background session.
Coordinates in millimetres, Y up, Z facing the goal. Only writes staging files.
"""
from math import sin, cos, pi, exp, sqrt
from pathlib import Path
import sys
import bpy
sys.path.insert(0,str(Path(__file__).resolve().parent))
import kai_head
import player_form
from mathutils import Vector

if not bpy.app.background or bpy.data.filepath:
    raise RuntimeError("Use background mode with factory startup and no open file")
bpy.ops.wm.read_factory_settings(use_empty=True)
speaker = globals().get("story_contact")
squad = "--squad-head" in sys.argv
asset = "SquadHead" if squad else "Glasswater07"
if "--outfit" in sys.argv:
    asset = sys.argv[sys.argv.index("--outfit")+1]
    if squad or asset not in ("Street07","Varsity07","Drill07","Sleeves07"):
        raise ValueError("Expected a wardrobe model")
if speaker:
    asset = "Story_"+speaker.key
hero = not (speaker or squad)
street = asset in ("Street07","Varsity07")
jacket = asset == "Varsity07"
drill = asset == "Drill07"
long_sleeve = jacket or drill or asset == "Sleeves07"
out = Path(__file__).resolve().parents[1] / "Builds/Art/Modular"
if "--players-only" in sys.argv:
    out = out.parent / "Players34"
out.mkdir(exist_ok=True, parents=True)
vertices, faces, colours, weights = [], [], [], []
joints = {}


def xyz(x, y, z):
    return x / 1000, -z / 1000, y / 1000


def joint(name, parent, x, y, z=0):
    joints[name] = (parent, xyz(x, y, z))
    return name


def point(pos, tint, bone):
    vertices.append(xyz(*pos))
    colours.append(tint)
    weights.append(bone(pos[1]) if callable(bone) else {bone: 1})
    return len(vertices) - 1


def blend(a, b, centre, width):
    def skinning(y):
        t = min(1, max(0, .5 + (y-centre)/width))
        if not speaker:
            # Ease into rigid sections without a crease at the last weighted ring.
            t = t*t*(3-2*t)
        return {a: t, b: 1-t}
    return skinning


def surface(rows, tint, bone, closed=True, flip=False):
    previous = None
    for row in rows:
        ring = [point(p, tint, bone) for p in row]
        if previous:
            for j in range(0 if closed else 1, len(ring)):
                quad = [previous[j-1], previous[j], ring[j], ring[j-1]]
                faces.append(quad[::-1] if flip else quad)
        previous = ring


def loft(bone, tint, rows, x=0, n=24):
    # Height, half-width, depth radius, forward shift and lateral shift.
    surface([[(x+dx+w*sin(i*2*pi/n), y, z+d*cos(i*2*pi/n))
              for i in range(n)] for y,w,d,z,dx in rows], tint, bone)


def oval(bone, tint, x,y,z, w,h,d, n=16):
    loft(bone, tint, [(y+h*sin(t), w*cos(t), d*cos(t), z, 0)
                      for t in [(i-5)*.312 for i in range(11)]], x, n)


def strip(bone, tint, coords, depth, reverse=False):
    # Project an ink stroke onto the underlying contour.
    surface([[(x, y, depth(x,y)) for x,y in pair] for pair in zip(*coords)],
            tint, bone, False, reverse)


ink, hair, sheen = 0x100F24, 0x191934, 0x55649C
skin, shade, lip = 0xF4A673, 0xCF704F, 0x772F32
blue, navy, mint, white, gold = 0x1454AA, 0x09204B, 0x28F2D1, 0xFFF7E7, 0xFFC345
if hero:
    hair, sheen, ink = 0x101421, 0x354157, 0x170F16
    shade, lip = 0xCA8261, 0x572329
if speaker:
    hair, skin = speaker.hair, speaker.skin
    sheen = speaker.highlight
    shade = speaker.shadow
body = joint("Spine", None, 0,962)
# The bust has no knees. Its small head offset gives Unity the same forward reference.
head = joint("Head", body, 0,1520,8 if speaker else 0)

# Jaw, cheekbones and brow. Sculpt the nose directly into the face.
profile = [(1526,4,7,65),(1531,21,27,52),(1540,37,49,35),
           (1558,62,72,17),(1576,73,87,5),(1603,82,95,0),
           (1623,90,98,-2),(1650,92,100,-5),(1674,94,104,-6),
           (1700,94,105,-7),(1738,88,102,-8),(1775,66,77,-10),(1799,1,2,-8)]


if not speaker:
    # Adult chin and cheek planes with a broader mandibular angle.
    profile[:8] = [(1526,9,11,65),(1531,30,30,51),(1540,51,51,33),
                   (1558,70,72,15),(1576,77,84,6),(1603,82,94,0),
                   (1623,87,98,-2),(1650,90,100,-5)]
if speaker and speaker.stage in ("Infant","Little","Junior"):
    fullness={"Infant":1.27,"Little":1.20,"Junior":1.12}[speaker.stage]
    profile=[(y,w*(fullness if y<1600 else 1.04),d,z) for y,w,d,z in profile]
elif speaker and speaker.soft:
    profile = [(y,w*(.91 if y<1595 else .98),d,z) for y,w,d,z in profile]


def section(rows, y):
    for a,b in zip(rows, rows[1:]):
        if y <= b[0]:
            t = (y-a[0])/(b[0]-a[0])
            return [u+(v-u)*t for u,v in zip(a[1:], b[1:])]
    return rows[-1][1:]


young=speaker and speaker.stage in ("Infant","Little","Junior")

def sculpt(x,y):
    if not speaker:
        # Bridge, alae, recessed orbits, brow ridge, zygoma, lips and chin.
        def bulge(cx,cy,w,h):
            return exp(-((abs(x)-cx)/w)**2-((y-cy)/h)**2)
        return (16*bulge(0,1606,11,10)+11*bulge(0,1621,10,26)
                +5*bulge(11,1603,6,5)-6*bulge(36,1639,23,13)
                +6*bulge(32,1656,26,11)+7*bulge(48,1614,24,15)
                +2*bulge(37,1627,16,4)-2*bulge(21,1602,7,10)
                +1.8*bulge(6,1587,4,7)-2*bulge(24,1578,5,5)
                -3*bulge(55,1586,18,22)-2*bulge(0,1591,4,6)
                +6*bulge(0,1581,26,8)+4*bulge(0,1572,18,4)
                -2*bulge(0,1564,20,5)+4*bulge(0,1547,24,10))
    return (.45 if young else 1)*(12*exp(-(x/9)**2-((y-1607)/10)**2)
            + 8*exp(-(x/8)**2-((y-1621)/23)**2)
            - 4*exp(-((abs(x)-40)/24)**2-((y-1640)/14)**2)
            + 2*exp(-((abs(x)-45)/26)**2-((y-1612)/14)**2)
            + 4*exp(-(x/26)**2-((y-1581)/9)**2))


def skull(y):
    # Filter the profile slope so cheek and jaw normals change gradually.
    return [sum(values)/5 for values in zip(*(section(profile,max(1526,min(1799,y+i)))
                                             for i in (-6,-3,0,3,6)))]


def face(x,y):
    w,d,z = skull(y)
    return z+d*sqrt(max(0,1-(x/w)**2))+sculpt(x,y)


rings = []
angles = [(i-32)*pi/64 for i in range(64)] + [pi/2+i*pi/24 for i in range(24)]
if squad or speaker:
    angles = angles[::2]
if squad:
    # More resolution near the nose than on the back of a distant head.
    angles=sorted(angles+[(i-32)*pi/64 for i in range(25,40,2)])
if hero:
    angles=sorted(angles[:64]+angles[64::2]+[(i-31.5)*pi/64 for i in range(26,38)])
    rest=[]
    rings,face_uv=kai_head.sculpt(angles,rest)
else:
    for y in sorted(set([r[0] for r in profile]+list(range(1546,1678,5 if squad else 3)))):
        w,d,z = skull(y)
        rings.append([(w*sin(a),y,z+d*cos(a)+(sculpt(w*sin(a),y) if cos(a)>0 else 0))
                      for a in angles])
surface(rings,skin,head)
lid_end = len(vertices)
if hero:
    faces[:]=[q for q in faces if not kai_head.aperture(q,rest)]
    for side in (-1,1):
        eye_rows,eye_uv=kai_head.eyes(side)
        surface(eye_rows,skin,head,False)
        face_uv.extend(eye_uv)
skull_end = len(vertices)
if hero:
    # Carry the neck down into the trapezius. The two oblique ridges run
    # from behind the ears toward the clavicles.
    neck=[]
    for y,w,d in [(1450,93,74),(1476,70,65),(1492,60,59),(1513,52,55),
                  (1539,50,55),(1566,51,55),(1595,52,54),(1628,43,45)]:
        row=[]
        for a in angles:
            ridge=5*exp(-((abs(a)-.42-(y-1470)*.009)/.23)**2)
            row.append(((w+ridge)*sin(a),y,(d+ridge)*cos(a)-11-10*kai_head.smooth((y-1492)/78)))
        neck.append(row)
    surface(neck,skin,body)
elif not squad:
    loft(body,skin,[(1450,71,65,-10,0),(1490,55,55,-9,0),(1517,52,53,-11,0),
                (1558,55,57,-12,0),(1600,57,53,-13,0)])
features = {}
for s in (-1,1):
    if hero:
        # Sloping helix, recessed concha and attached lobe.
        loft(head,skin,[(1595,3,5,2,0),(1602,9,9,1,2*s),(1617,13,13,-2,4*s),
                        (1636,11,16,-6,6*s),(1649,10,14,-9,6*s),
                        (1655,6,7,-10,5*s),(1656,2,3,-10,4*s)],82*s)
        oval(head,shade,97*s,1629,-4,3,15,8)
        oval(head,skin,99*s,1633,-5,2,10,4)
        oval(head,skin,90*s,1620,9,4,6,5)
        continue
    else:
        oval(head,skin,91*s,1612,-6,17,32,16)
        oval(head,shade,97*s,1615,4,10,21,10)
        oval(head,0x9D483A,99*s,1612,9,6,11,6)
        oval(head,skin,96*s,1606,13,5,7,4)
        oval(head,skin,99*s,1622,11,6,4,5)
    # strip emits lower and upper vertices in pairs. Record their role at creation.
    def line(tint, lower, upper, offset):
        start = len(vertices)
        # Fit rounder eyes and a shorter lower face to the same seven expression channels.
        def feature(x,y):
            if young:
                if part in ("eye","lid","crease"):
                    y=1634+(y-1639)*1.52-.18*(x-40)
                elif part=="cheek":
                    y-=9
                elif part in ("mouth","chin"):
                    x*=.77
                    y+=6
            if not speaker:
                if part in ("eye","lid","crease","cheek"):
                    y=1638+(y-1639)*.78-.132*(x-39)
                    x=35+(x-39)*.71
                elif part=="brow":
                    y=1658+(y-1660)*.80-.165*(x-39)
                    x=36+(x-39)*.86
                elif part=="mouth":
                    y-=1.45*s*(x/23)
            return x*s,y
        # Keep thin features flush against high curvature brows and cheeks.
        def projected(row):
            return [feature(x,y) for x,y in row]
        strip(head,tint, (projected(row) for row in (lower,upper)),
              lambda x,y: face(x,y)+offset, s>0)
        for index in range(start,len(vertices)):
            features[index] = (part,s,(index-start)%2==1)

    part = "eye"

    top = [(14,1634),(26,1642),(40,1647),(56,1649),(69,1648)]
    bottom = [(14,1634),(26,1630),(40,1629),(56,1631),(69,1648)]
    if not speaker:
        top=[(14,1635),(24,1642),(38,1647),(52,1649),(62,1647),(69,1644)]
        bottom=[(14,1635),(24,1631),(38,1629),(52,1630),(62,1635),(69,1644)]
    line(white if speaker else 0xEBDDD1,bottom,top,1.8)
    # Concentric elliptical iris patches, clipped under the upper eyelid.
    for colour,cx,cy,rx,ry,dz in [(ink,39,1639,11,10,3),(0x138592,39,1638,8.8,8,4),
                                  (ink,39,1641,5.5,6.8,5),(white,35,1643,2.9,2.9,6),
                                  (mint,43,1633,2.8,1.2,6)]:
        arc = [pi*i/16 for i in range(17)]
        line(colour, *[[(cx-rx*cos(a), cy+k*ry*sin(a)) for a in arc] for k in (-1,1)], dz)
    if speaker:
        line(0x412038,[(39,1629),(55,1630),(69,1648)],[(39,1629),(56,1632),(69,1648)],3)
    else:
        line(0x412038,[(38,1629),(52,1629),(62,1634),(69,1644)],bottom[2:],3)
    part = "crease"
    line(0xAC5038,[(21,1649),(44,1656),(66,1657)],[(21,1649),(43,1658),(66,1657)],3)
    part = "lid"
    line(ink,top,[(14,1634),(26,1645),(40,1651),(57,1654),(74,1649)] if speaker else
         [(14,1635),(24,1645),(38,1651),(52,1653),(63,1650),(72,1645)],6)
    part = "brow"
    if not speaker:
        line(ink,[(13,1651),(26,1653),(47,1662),(60,1665),(75,1661)],
             [(15,1656),(26,1661),(47,1670),(60,1671),(75,1661)],3)
    elif speaker.soft:
        line(ink,[(15,1661),(32,1665),(52,1667),(71,1661)],
             [(15,1664),(32,1670),(52,1671),(71,1661)],3)
    else:
        line(ink,[(12,1650),(23,1652),(49,1663),(64,1667),(77,1664)],
             [(15,1657),(23,1661),(49,1671),(64,1673),(77,1664)],3)
    part = "cheek"
    line(shade,[(19,1624),(42,1622),(54,1626)],[(19,1624),(42,1624),(54,1626)],2)
    part = "nose"
    line(lip,[(4,1599),(8,1599),(11,1602)],[(4,1599),(8,1601),(11,1602)],2)
    part = "mouth"
    if speaker:
        line(lip,[(0,1576),(12,1577),(23,1579+2*s)],[(0,1579),(12,1579),(23,1579+2*s)],2)
    else:
        # Additional samples and clearance stop the lip dipping through the
        # curved face when Open stretches the mouth vertically.
        line(lip,[(0,1576),(6,1576),(12,1577),(18,1578+s),(23,1579+2*s)],
             [(0,1579),(6,1580),(12,1579),(18,1579+s),(23,1579+2*s)],3.2)
    part = "chin"
    line(shade,[(0,1570),(10,1572)],[(0,1572),(10,1572)],2)

hair_start = len(vertices)
# Swept crown and tapered curved locks. Vary the hairline around the temples.
surface([[((99 if hero else 108)*sin(a)*cos(t*.86), 1707+107*sin(t)-(1-cos(a))*61*(1-sin(t))
           + ((8*sin(7*a)+3*cos(17*a)-14*abs(sin(a))**6+11*cos(a)**4)*(1-sin(t)) if hero else 0),
           -11+(113 if hero else 118)*cos(a)*cos(t*.86)) for a in angles]
         for t in [i*.098 for i in range(17)]+[1.825]],hair,head)


# Cover the occipital ridge through the full profile rotation.
# Fill the rear quarter beneath the part where the upper skull widens.
oval(head,hair,0,1690,-55,85,111,65,36)
if hero:
    oval(head,hair,0,1713,-42,93,92,85,36)
    # Underlay follows the exported cranium. Keep it outside the skull
    # at the nape even when the Crop key contracts the upper cap.
    nape=[]
    for row in rings:
        if row[0][1] not in (1587,1594,1599,1605,1615,1625,1632,1643,1655,1674,1692,1713,1738):
            continue
        arc=[]
        for x,y,z in row:
            if z>-22:
                continue
            coverage=kai_head.smooth((y-1594-.46*abs(x)+3*sin(x*.23))/9)
            arc.append((x*(.94+.17*coverage),y,z*(.91+.21*coverage)))
        # Re-sample each arc to a common count, preserving winding.
        def sample(t):
            i=min(int(t),len(arc)-2)
            return tuple(a+(b-a)*(t-i) for a,b in zip(arc[i],arc[i+1]))
        nape.append([sample(j*(len(arc)-1)/24) for j in range(25)])
    surface(nape,hair,head,False)


card_width,card_length=3,9
lock_size=3*card_width*card_length

def lock_rows(a,b,c,w,d):
    # Sweep an ellipse normal to the quadratic curve. Transport the short axis
    # along the bend so the crown keeps its volume as the ends turn outward.
    a,b,c = map(Vector,(a,b,c))
    axis = Vector((0,0,1))
    rows, glint = [], []
    for i in range(12):
        t = i/11
        centre = a*(1-t)**2 + b*(2*t*(1-t)) + c*t*t
        tangent = ((b-a)*(1-t)+(c-b)*t).normalized()
        side = axis.cross(tangent).normalized()
        axis = tangent.cross(side).normalized()
        scale = .009 + sin(pi*(t+.25)/1.25)**.93
        def sample(angle, lift=0):
            # Bend the flutes along each lock. All three cuts sample the same
            # cross-section so a stored shape key retains its vertex order.
            radius=scale if speaker else scale*(1+.058*cos(5*angle+1.7*t)+.035*sin(3*angle-t))
            return centre + side*(w*radius*sin(angle)) + axis*((d*radius+lift)*cos(angle))
        segments=14
        rows.append([sample(j*2*pi/segments) for j in range(segments)])
        if 3 <= i <= 7:
            angle = -.44 + .09*(i-3) if speaker else -.5+.12*(i-3)
            glint.append([sample(angle+k*(.16 if speaker else .095)*sin((i-3)*pi/4),.65) for k in (-1,1)])
    if squad:
        rows = [row[::2] for row in rows[::2]+[rows[-1]]]
    return rows[::-1],glint[::-1]


def lock(a,b,c,w,d,tint=hair):
    if hero:
        for strip in kai_head.cards(a,b,c,w,d,Vector):
            surface(strip,tint,head,False)
        return
    rows,glint=lock_rows(a,b,c,w,d)
    surface(rows,tint,head)
    if glint:
        surface(glint,sheen,head,False)


def sweep():
    # Short temple taper, swept back at the ear. The two banks part just
    # off-centre. Vary tips independently so the silhouette breaks up.
    for s in (-1,1):
        for j in range(7):
            a=1.04+.305*j
            x,z=s*sin(a),cos(a)
            yield ((78*x,1740,77*z),(111*x,1730+15*sin(j*3),132*z-10),
                   (96*s*sin(a+.37),1636+26*z+21*sin(4*j),123*cos(a+.37)-4),12,10)
    for j in range(7):
        yield ((24,1725+9*j,77-21*j),(-33,1853+25*sin(j*2),126-37*j),
               (-100-7*sin(3*j),1717+8*j+20*sin(j*2),51-23*j),18+3*sin(j),16)
    for j in range(4):
        yield ((12,1738+12*j,71-18*j),(85,1824+12*j,109-43*j),
               (98,1706+18*j,22-29*j),16+2*j,16)

def accents(emit):
    # Finer overlapping locks follow the crown, with separate forehead wisps.
    # Alternate cuts tuck these strands against their own hairline.
    for j in range(12):
        t=j/11
        emit((19+6*sin(j),1744+25*t,76-80*t),(-34-38*t,1817+52*t,138-130*t),
             (-85-19*t,1676+88*t+18*sin(j*2),69-99*t),5+4*sin(j)**2,6)
    for j in range(6):
        emit((20,1732+j*7,76-10*j),(81,1812+j*8,122-23*j),
             (86+8*sin(j*4),1683+j*14,56-19*j),5,7)
    emit((22,1748,91),(-69,1824,148),(-90,1690,59),12,10)
    emit((27,1747,87),(-51,1782,141),(-70,1685,94),8,8)
    emit((17,1748,88),(43,1786,128),(89,1684,72),10,8)
    emit((24,1750,86),(-40,1750,137),(-33,1659,105),8,6)
    emit((17,1751,84),(-59,1740,132),(-62,1675,89),6,5)
    emit((17,1744,86),(52,1737,119),(63,1670,85),7,6)

locks_start = len(vertices)
if speaker:
    speaker.sculpt(globals())
elif hero:
    for j,data in enumerate(sweep()):
        lock(*data,tint=0x1D2330 if j%3==0 else hair)
    accents(lock)
else:
    for s in (-1,1):
        lock((s*70,1757,20),(s*104,1710,47),(s*84,1618,54),16,22)
        lock((s*47,1782,11),(s*94,1766,54),(s*117,1701,15),22,25)
        lock((s*32,1787,-19),(s*106,1762,-71),(s*123,1688,-85),23,34)
        lock((s*54,1742,-53),(s*110,1689,-82),(s*107,1628,-96),20,32)
        lock((s*64,1700,-47),(s*98,1628,-83),(s*85,1575,-53),17,25)
        lock((s*28,1740,-88),(s*65,1685,-129),(s*85,1600,-90),26,23)
        lock((s*19,1650,-86),(s*42,1596,-93),(s*56,1555,-68),21,23)
    for data in [
        ((38,1773,-21),(-24,1848,-58),(-112,1784,-83),25,35),
        ((44,1775,13),(-6,1850,24),(-98,1810,34),19,26,0x29294F),
        ((35,1783,42),(-30,1822,90),(-122,1747,67),28,26),
        ((37,1779,42),(99,1775,79),(105,1698,29),26,24),
        ((31,1785,58),(74,1758,109),(83,1669,65),21,20,0x2E2E55),
        ((0,1794,41),(-94,1780,89),(-115,1686,44),29,25),
        ((22,1803,56),(-64,1786,121),(-82,1664,77),26,23,0x29294F),
        ((33,1796,71),(-26,1777,131),(-63,1694,103),27,22),
        ((31,1788,76),(34,1741,133),(56,1680,90),20,18),
        ((41,1793,72),(-7,1753,147),(-18,1656,106),21,19,0x29294F),
        ((47,1779,84),(23,1757,138),(10,1693,118),15,15)]:
        lock(*data)

hair_end = len(vertices)


def cut(style):
    # Reuse the topology of the 14 side and 11 crown locks. Each preset
    # has its own part, growth direction, tips and volume on the same skull.
    points=[]
    def strand(*args):
        for rows in (kai_head.cards(*args,Vector) if hero else lock_rows(*args)):
            points.extend(xyz(*p) for row in rows for p in row)
    for s in (-1,1):
        # Taper above each ear. Shift the tips around the skull, away from the face.
        for j in range(7):
            a=1.04+j*.29
            x,z=sin(a)*s,cos(a)
            strand((79*x,1740,85*z-8),(110*x,1699,119*z-10),
                   (100*sin(a+.14)*s,1625+37*z,113*cos(a+.14)-8),17,10)
    if style=="Crop":
        # Short textured fringe. Stagger adjacent ends to break the hairline.
        for j in range(11):
            f=(j-5)/5
            x=f*86
            arch=1-f*f
            strand((x*.86,1741,0),(x+7,1764+56*arch+9*sin(j*2),78+22*arch),
                   (x-9,1675+17*arch+8*sin(j*4),55+55*arch),15+3*sin(j),14)
    else:
        # Side part. Layers run across the brow, then bend back over the crown.
        for j in range(8):
            strand((56-j*3,1708+9*j,68-11*j),(4-3*j,1785+8*j,154-23*j),
                   (-96+3*j,1692+12*j,47-14*j),20+4*sin(j),21)
        strand((53,1713,72),(88,1774,82),(101,1678,6),17,16)
        strand((43,1730,44),(97,1810,57),(98,1718,-26),21,21)
        strand((33,1763,7),(91,1822,-14),(87,1712,-84),23,21)
    if hero:
        # Distribute the extra strands over the matching alternative cut.
        for j in range(24):
            x=(j-11.5)*7
            rise=1-(x/90)**2
            if style=="Crop":
                strand((x*.8,1742,0),(x,1760+54*rise,74),(x-6+7*sin(j),1676+19*rise+9*sin(j*2),54+56*rise),6,6)
            else:
                strand((52,1710+j*3,70-j*4),(4-j,1785+j*3,160-j*9),
                       (-96+j,1695+5*j,54-j*6),7,8)
    assert len(points)==hair_end-locks_start
    return points


if not squad and not speaker:
    shirt = [(917,197,141,0,0),(925,197,142,0,0),(934,195,141,0,0),
             (956,191,139,0,0),(998,174,119,0,0),(1060,165,108,0,0),
             (1130,159,106,0,0),(1200,178,117,0,0),(1250,195,127,2,0),
             (1300,208,133,4,0),(1340,215,132,3,0),(1370,215,117,1,0),
             (1410,220,106,-3,0),(1433,202,95,-4,0),(1456,148,84,-5,0),
             (1470,97,76,-5,0),(1475,50,50,-6,0)]
    if street or drill:
        # Relaxed hem, ribbing, and a high collar on the warm-up top.
        extra = 22 if jacket else 12
        shirt = [(y,w+extra,d+extra,z,dx) for y,w,d,z,dx in shirt]
        loft(body,navy,[(899,179,126,0,0),(927,184,133,0,0),(939,180,124,0,0)])
        if jacket or drill:
            loft(body,navy,[(1438,124,108,-6,0),(1498,90,85,-6,0),(1513,81,76,-6,0)])
            loft(body,white,[(1497,91,86,-6,0),(1503,87,82,-6,0)])
    fabric = 0x293456 if jacket else 0x087675 if drill else blue
    # Low-amplitude tension folds branch from the side seams, dying out
    # before the chest graphics. Drape the back number over the same cloth.
    def fold(x,y):
        t=(y-928)/344
        if t<=0 or t>=1:
            return 0
        pull=y+.32*abs(x+12)+9*sin(x*.024)
        return sin(pi*t)**1.4*(7*sin(.064*pull)+4*sin(.095*y-.045*x)
               +3*sin(.047*y+.052*x))*(.62+.001*abs(x))
    heights=sorted(set([r[0] for r in shirt]+list(range(928,1272,8))))
    fabric_rows=[]
    for y in heights:
        w,d,z,_=section(shirt,y)
        ring=[]
        for j in range(48):
            a=j*pi/24
            wrinkle=fold(w*sin(a),y)
            ring.append(((w+wrinkle)*sin(a),y,z+(d+wrinkle)*cos(a)))
        fabric_rows.append(ring)
    shirt_start=len(vertices)
    surface(fabric_rows,fabric,body)
    shirt_end=len(vertices)
    loft(body,navy,[(1448,102,89,-5,0),(1477,82,78,-6,0),(1488,72,72,-6,0),(1489,50,52,-6,0)])
    loft(body,blue,[(1473,87,81,-6,0),(1481,80,77,-6,0)])
    oval(body,navy,0,909,0,174,122,118)


    def graphic(tint, path, back=False, clearance=3):
        def depth(x,y):
            w,d,z,_ = section(shirt,y)
            wrinkle=fold(x,y)
            return z+(1-2*back)*((d+wrinkle)*sqrt(max(0,1-(x/(w+wrinkle))**2))+clearance)
        rows = []
        for a,b in zip(path,path[1:]):
            # Follow the tension folds even on long diagonals such as the 7.
            samples=max(5,int(abs(b[0]-a[0])/7))
            for i in range(samples):
                y,l,r = [u+(v-u)*i/samples for u,v in zip(a,b)]
                rows.append([(x,y,depth(x,y)) for x in [l+(r-l)*j/8 for j in range(9)]])
        y,l,r=path[-1]
        rows.append([(x,y,depth(x,y)) for x in [l+(r-l)*j/8 for j in range(9)]])
        surface(rows,tint,body,False,back)


    if street or drill:
        if jacket or drill:
            graphic(white,[(931,-4,4),(1230,-4,4),(1460,-4,4)])
            for side in (-1,1):
                graphic(white,[(y,*sorted((l*side,r*side))) for y,l,r in
                               [(1000,126,135),(1120,83,92)]])
        if drill:
            graphic(mint,[(1300,-168,168),(1330,-182,182)])
        else:
            # Embroidered lightning emblem.
            graphic(gold if jacket else white,[(1260,72,73),(1310,83,116),(1311,67,102),(1350,94,123)])
    else:
        # A single narrow chevron and split shield. Place front and back
        # graphics on the same fitted cloth as the squad number.
        for back in (False,True):
            base=1366 if back else 1308
            for side in (-1,1):
                graphic(mint,[(base+h,*sorted((a*side,b*side))) for h,a,b in
                        [(0,0,1),(17,0,36),(48,70,114),(76,144,183),(84,181,188)]]
                        if not back else [(base+h,*sorted((a*side,b*side))) for h,a,b in
                        [(0,0,1),(12,0,42),(32,80,124),(48,155,179),(52,178,182)]],back)
        graphic(blue,[(1410,-1,1),(1445,-62,62),(1469,-79,79)])
        graphic(navy,[(1424,-1,1),(1449,-49,49),(1470,-71,71)],clearance=5)
        graphic(white,[(1360,91,92),(1377,66,116),(1413,65,117)],clearance=5)
        graphic(mint,[(1365,91,92),(1379,69,113),(1409,68,114)],clearance=7)
        graphic(navy,[(1369,91,92),(1380,91,109),(1406,91,110)],clearance=9)
        graphic(white,[(1070,15,53),(1288,-83,-44),(1320,-83,-44)],True,clearance=5)
        graphic(white,[(1319,-83,83),(1357,-83,83)],True)

    for s,suffix in [(-1,"L"),(1,"R")]:
        x = s*104
        hip = joint("Hip"+suffix,None,x,901)
        shin = joint("Shin"+suffix,hip,x,522,8)
        boot = joint("Boot"+suffix,shin,x,112,8)
        arm = joint("Arm"+suffix,body,214*s,1420)
        wrist = joint("Elbow"+suffix,arm,214*s,1130)
        if street:
            # Tapered trousers, ankle cuffs, trainers with contrast soles and laces.
            loft(blend(hip,shin,522,160),0x243047,[(110,48,56,1,0),(154,52,57,0,0),
                 (180,60,62,0,0),(355,77,83,0,0),(480,72,86,6,0),(527,78,92,6,0),
                 (664,90,102,0,0),(821,98,122,0,-s*8),(957,100,122,0,-s*18)],x)
            loft(shin,ink,[(113,50,57,0,0),(154,55,59,0,0)],x)
            loft(boot,white,[(10,51,127,64,0),(44,57,136,64,0),(76,53,130,62,0),
                             (102,47,82,22,0),(141,53,62,0,0)],x)
            loft(boot,0x536583,[(26,56,135,64,0),(38,58,138,64,0)],x)
            for z,y in [(71,122),(91,112),(112,102)]:
                oval(boot,navy,x,y,z,28,4,5,10)
        else:
            loft(blend(hip,shin,522,172),skin,[(391,41,44,0,0),(475,55,55,5,0),
                (498,55,58,8,0),(516,59,66,12,0),(536,60,65,12,0),
                (559,60,62,8,-s*2),(592,70,72,6,-s*4),(626,78,83,5,-s*2),(654,83,90,3,0),
                (730,84,97,0,-s*6),(760,71,81,0,-s*7),(792,14,24,0,-s*9)],x)
            loft(blend(body,hip,854,208),navy,[(660,99,116,0,0),(683,100,118,0,0),(714,99,119,0,0),
                (750,97,118,1,-s*5),(771,95,115,2,-s*6),(800,99,122,0,-s*9),
                (831,99,126,-2,-s*14),(862,93,119,0,-s*18),(920,85,109,0,-s*23),
                (956,69,98,0,-s*27)],x)
            loft(hip,mint,[(661,101,118,0,0),(674,102,120,0,0)],x)
            if s>0 and not drill:
                # Small squad number on the moving shorts, below the hip blend.
                for path in [[(701,14,26),(757,40,52)],[(757,9,52),(769,9,52)]]:
                    rows=[]
                    for y,l,r in path:
                        rows.append([(x+a,y,122*sqrt(1-((a+(y-701)*.08)/99)**2)+3)
                                     for a in [l+(r-l)*j/6 for j in range(7)]])
                    surface(rows,white,hip,False)
            loft(shin,blue,[(81,42,43,1,0),(154,37,41,0,0),(202,39,46,-4,0),
                (237,43,49,-6,0),(280,49,57,-10,-s*1),(320,57,66,-13,-s*3),
                (356,62,70,-14,-s*3),(389,62,67,-9,0),(452,59,61,2,0),(454,50,54,2,0)],x)
            for y,col in [(402,mint),(426,mint)]:
                loft(shin,col,[(y,63,67,-5,0),(y+11,62,66,-4,0)],x)
            loft(boot,gold,[(24,43,120,62,0),(41,52,129,64,0),(66,53,128,63,0),
                            (84,51,113,51,0),(106,46,71,12,0),(133,43,49,0,0),(135,31,38,0,0)],x)
            loft(boot,ink,[(19,42,117,63,0),(29,48,125,63,0)],x)
            for z in (-28,91,139):
                for dx in (-23,23):
                    oval(boot,ink,x+dx,18,z,9,16,9,8)
            # Wrap the instep over the sloping toe box.
            loft(boot,navy,[(83,26,10,137,0),(91,30,12,119,0),
                            (102,29,15,89,0),(120,24,15,63,0),(129,22,9,52,0)],x,16)
            for z,y in [(75,118),(92,108),(111,99)]:
                oval(boot,white,x,y,z,27,4,4,10)
        loft(blend(arm,wrist,1130,154),skin,[(881,28,34,19,39*s),(917,29,35,13,39*s),
            (980,36,42,10,39*s),(1030,43,49,5,37*s),(1070,46,51,0,36*s),
            (1108,42,46,-3,34*s),(1130,41,46,-6,31*s),(1161,46,52,-3,27*s),
            (1183,49,57,2,26*s),(1210,55,65,4,23*s),(1272,57,65,0,21*s),(1360,56,58,0,14*s)],214*s)
        if long_sleeve:
            sleeve = 0xF6E2BE if jacket else fabric
            loft(blend(arm,wrist,1130,160),sleeve,[(879,37,44,17,39*s),(942,46,51,14,39*s),
                (1040,54,62,4,36*s),(1130,61,66,-5,31*s),(1230,65,75,0,24*s),
                (1290,64,76,0,19*s)],214*s)
            loft(wrist,navy,[(875,39,45,17,0),(913,46,52,15,0)],253*s)
            loft(wrist,white,[(887,44,49,17,0),(896,45,51,16,0)],253*s)
        loft(blend(body,arm,1420,118),0xF6E2BE if jacket else fabric,[(1240,66,73,0,20*s),(1250,69,77,0,20*s),(1263,66,76,0,20*s),(1319,68,80,0,18*s),
                       (1350,70,87,0,12*s),(1370,72,93,0,4*s),(1394,71,97,0,-4*s),
                       (1412,69,94,0,-12*s),(1429,62,83,0,-24*s),(1442,51,73,0,-39*s),
                       (1453,22,44,0,-72*s),(1458,4,10,0,-93*s)],214*s)
        loft(arm,navy if street else blue,[(1241,68,76,0,20*s),(1252,70,79,0,20*s)],214*s)
        if s > 0 and not street and not drill:
            loft(arm,gold,[(1266,72,82,0,19),(1321,71,84,0,18)],214*s)
        if s < 0 and not street and not long_sleeve:
            loft(wrist,white,[(890,32,37,17,0),(938,35,40,12,0)],253*s)
            loft(wrist,white,[(900,34,39,16,0),(909,34,40,15,0)],253*s)
        # Thumb opposition and a relaxed cascade from index to little finger.
        loft(wrist,skin,[(810,16,33,19,-4*s),(823,23,42,21,0),
             (856,25,40,23,0),(879,23,35,20,0),(898,24,31,18,0)],253*s)
        loft(wrist,skin,[(793,3,4,71,-33*s),(798,10,10,74,-33*s),
             (827,14,13,68,-25*s),(856,17,16,50,-12*s),(870,12,14,43,-9*s)],253*s,12)
        for i,length in enumerate((54,65,71,65)):
            z=-9+i*19
            # Stagger knuckles and curl the shorter fingers towards the palm.
            curl=43-7*i
            tip=821-length+max(0,11-4*i)
            fan=(i-1.5)*2
            loft(wrist,skin,[(tip,2,3,z+fan,-curl*s),
                 (tip+4,7,7,z+fan,-(curl-4)*s),(tip+13,8,8,z+fan,-curl*.66*s),
                 (tip+23,9,9,z+fan*.7,-curl*.4*s),(803,9,9,z,-4*s),
                 (817+i,11,11,z,0),(831,9,9,z,0)],253*s,10)


rig = bpy.data.armatures.new("Glasswater")
armature = bpy.data.objects.new("Rig",rig)
scene = bpy.context.scene
scene.collection.objects.link(armature)
bpy.context.view_layer.objects.active = armature
bpy.ops.object.mode_set(mode="EDIT")
for key,(parent,p) in joints.items():
    bone = rig.edit_bones.new("GW_"+key)
    bone.head = p
    bone.tail = (p[0],p[1],p[2]+.06)
    if parent:
        bone.parent = rig.edit_bones["GW_"+parent]
bpy.ops.object.mode_set(mode="OBJECT")
mesh = bpy.data.meshes.new(asset)
# Apply the same adult scale to the resting head and every morph. Keep
# the neck joint fixed so all outfits and the squad rig still align.
def fitted(index,position):
    if hero:
        influences=weights[index]
        if head in influences:
            return player_form.skull(position,hair_start<=index<hair_end)
        if any(k.startswith(("Arm","Elbow")) for k in influences):
            return player_form.fit(position,"arm")
        if any(k.startswith(("Hip","Shin","Boot")) for k in influences):
            return player_form.fit(position,"leg")
        return player_form.fit(position,"torso")
    if speaker or head not in weights[index]:
        return position
    x,z,y=position
    return x*.905,z*.935,1.52+(y-1.52)*.924
mesh.from_pydata([fitted(i,v) for i,v in enumerate(vertices)],[],faces)
mesh.update()
assert not mesh.validate()
if hero:
    # The face, hair cards and jersey use separate regions of one UV channel.
    assert len(face_uv)==skull_end
    assert all(0<=v<=1 for coord in face_uv for v in coord)
    uv = mesh.uv_layers.new(name="Fabric")
    assert hair_end-locks_start == 49*lock_size, "Check hair UV layout and preset topology"
    # Store longitudinal strand coordinates on each swept lock. They follow
    # the same ring ordering in the Crop and Lift blend shapes.
    for polygon in mesh.polygons:
        if polygon.vertices[0]<skull_end:
            for index in polygon.loop_indices:
                uv.data[index].uv=face_uv[mesh.loops[index].vertex_index][:2]
            continue
        if locks_start<=polygon.vertices[0]<hair_end:
            for index in polygon.loop_indices:
                v=(mesh.loops[index].vertex_index-locks_start)%(card_width*card_length)
                row,column=divmod(v,card_width)
                uv.data[index].uv=(column/(card_width-1),2+row/(card_length-1))
            continue
        if not shirt_start <= polygon.vertices[0] < shirt_end:
            continue
        for index in polygon.loop_indices:
            v = mesh.loops[index].vertex_index
            column = (v-shirt_start)%48
            if column > 24 or (column == 24 and any((n-shirt_start)%48 > 24 for n in polygon.vertices)):
                column -= 48
            uv.data[index].uv = (.5+column/48,vertices[v][2]-.962)
for polygon in mesh.polygons:
    polygon.use_smooth = True
attribute = mesh.color_attributes.new(name="Kit",type="BYTE_COLOR",domain="POINT")
# Alpha is a region tag, leaving the approved RGB values intact.
for i,(colour,tint) in enumerate(zip(attribute.data,colours)):
    tag = .5 if tint==skin else 1
    # A tonal side panel follows the fabric through every pose. Ten discrete
    # values are interpolated after club dye in Stadium.shader.
    if not (speaker or squad or street or drill) and shirt_start<=i<shirt_end:
        column=(i-shirt_start)%48
        side=abs(sin(column*pi/24))
        tag=(241 if side>.92 else 248 if side>.85 else 245 if side>.78 else 250 if column%2 else 248)/255
        x,z,y=vertices[i]
        if y>(1.371+.27*abs(x) if z>0 else 1.316+.45*abs(x)):
            tint,tag=navy,1
    if squad and not speaker and i<skull_end:
        x,z,y=vertices[i]
        x,y=abs(x)*1000,y*1000
        # Encode subtle anatomical occlusion separately from complexion.
        socket=exp(-((x-36)/28)**2-((y-1643)/14)**2)
        nose=exp(-(x/16)**2-((y-1599)/4)**2)
        temple=exp(-((y-1693)/27)**2)
        cheek=exp(-((x-56)/23)**2-((y-1587)/24)**2)
        chin=exp(-((y-1531)/14)**2)
        lower_lip=exp(-(x/19)**2-((y-1566)/4)**2)
        mouth=exp(-(x/24)**2-((y-1578)/6)**2)
        tag=.44-(.09*socket+.069*nose+.087*temple+.05*cheek+.079*chin
                 +.038*lower_lip+.047*mouth if z<0 else 0)
    if hero and i>=locks_start and i<hair_end and tint!=sheen:
        # Vary the value down individual strands without a painted texture.
        phase=(i-locks_start)%lock_size
        light=.5+.5*cos(phase%card_width*2.69+.13*(phase//card_width))
        tint+=int(10*light)*0x010101
    if hero and tint==skin and i>=skull_end:
        x,z,y=vertices[i]
        # Neck shadow, sleeve and shorts occlusion follow the limb at all times.
        contact=max(exp(-((y-1.531)/.05)**2),exp(-((y-1.248)/.04)**2),
                    exp(-((y-.69)/.06)**2),exp(-((y-.45)/.023)**2)*.55)
        # Contact shading around the sleeve and the inner knee. Keep the
        # jaw shadow continuous across the neck joint as the head turns.
        if y>1.44:
            contact=max(contact,.66*exp(-((y-1.49)/.036)**2))
        if .455<y<.66:
            contact+=.35*exp(-((y-.506)/.017)**2)+.24*exp(-((abs(x)-.062)/.024)**2)
        if .93<y<1.24:
            contact+=.29*exp(-((y-1.127)/.023)**2)
            # Medial biceps groove and forearm tendon. Contact falls away
            # from the body and stays attached as the arm rotates.
            inside=kai_head.smooth((.259-abs(x))/.052)
            contact+=.85*inside+.43*exp(-((z+.019)/.012)**2)*inside
        if .475<y<.685:
            contact+=.59*kai_head.smooth((.095-abs(x))/.044)
            contact+=.31*exp(-((y-.55+.26*z)/.012)**2)
        if 1.45<y<1.61:
            # Occlusion below the chin and along the clavicle.
            contact+=.61*exp(-((y-1.54)/.052)**2)+.48*exp(-((y-1.462)/.025)**2)
            contact+=.45*exp(-((abs(x)-.014-.32*(y-1.46))/.009)**2)
        tag=max(.24,.44-.106*contact)
    if hair_start<=i<hair_end:
        tag = .88 if tint==sheen else .84
    elif tint==0x138592:
        tag = .92
    elif tint in (shade,lip,0xAC5038,0x9D483A,0xC98A71,0xA96651,0xA56750):
        tag = .74
    if hero and i<skull_end:
        # G identifies the separate cornea. B marks the upper lash line.
        lash=0
        if i<lid_end:
            x,y,z=rest[i]
            if y==1640.5 and z>50 and 15<abs(x)<53:
                lash=1
        colour.color=(face_uv[i][2],float(i>=lid_end),lash,.18)
    else:
        colour.color_srgb = (*[(tint>>i & 255)/255 for i in (16,8,0)],tag)
player = bpy.data.objects.new("Winger",mesh)
scene.collection.objects.link(player)
# Keep every vertex in the approved resting mesh. Project each moved feature
# back onto the cheek or brow, preserving the depth ordering of the ink.
player.shape_key_add(name="Basis")
def sculpt_key(key,name):
    for i,(x,z,y) in enumerate(vertices[:lid_end]):
        pos=kai_head.deform(name,x*1000,y*1000,-z*1000,rest[i][1])
        key.data[i].co=fitted(i,xyz(*pos))
    # At phone LOD the corneal patch can pierce the closing lid
    # between samples. Retract it behind the lid on that side only.
    if name in ("BlinkL","BlinkR"):
        for i in range(lid_end,skull_end):
            x,z,y=vertices[i]
            if (x<0)==(name=="BlinkL"):
                key.data[i].co=fitted(i,(x,z+.005,y))
    assert any((key.data[i].co-mesh.vertices[i].co).length>.001 for i in range(skull_end)), name

for name in ("BlinkL","BlinkR","Raise","Knit","Smile","Frown","Open"):
    key = player.shape_key_add(name=name,from_mix=False)
    if hero:
        sculpt_key(key,name)
        continue
    for index,(part,side,upper) in features.items():
        px,pz,py = vertices[index]
        x,y,z = px*1000,py*1000,-pz*1000
        u = abs(x)/(.77 if young and part=="mouth" else 1)
        dy = dx = 0
        if name.startswith("Blink") and (side<0)==(name=="BlinkL"):
            lid = (1626 if young else 1631) + .007*(u-35)**2
            if not speaker:
                lid=1633+.003*(u-36)**2
            if part == "eye":
                dy = lid-y
            elif part == "lid":
                dy = lid-y+(3 if upper else 0)
            elif part == "crease":
                dy = -9
        elif name == "Raise" and part == "brow":
            dy = 6+8*(1-u/80)
        elif name == "Knit" and part == "brow":
            dy = -8+u*.12
            dx = -side*2
        elif part in ("mouth","lower_lip","upper_lip"):
            if name == "Smile":
                dx = x*.32
                dy = 10*(u/23)**2-2
            elif name == "Frown":
                dy = 1-8*(u/23)**2
            elif name == "Open":
                dy = (1-(u/23)**2)*(2 if part=="upper_lip" or upper and part=="mouth" else -11) - 3*u/23
        elif name == "Open" and part == "chin":
            dy = -11
        elif name == "Smile" and part == "cheek":
            dy = 3
        if dx or dy:
            depth = face(x+dx,y+dy)-face(x,y)
            if not speaker and name=="Open" and part=="mouth":
                depth+=4*max(0,1-(u/23)**2)
            key.data[index].co = fitted(index,xyz(x+dx,y+dy,z+depth))
    assert any((key.data[i].co-mesh.vertices[i].co).length>.001 for i in features), name
# Identity channels are additive and independent of the seven animation keys.
# Keep the same anchor points, skeleton and original positions at zero weight.
for name in (() if speaker else ("Jaw","Eyes","Brows","Nose","Mouth","Crop","Lift")):
    key = player.shape_key_add(name=name,from_mix=False)
    if name in ("Crop","Lift"):
        # Keep the cap inside the new silhouette with a tapered temple edge.
        for i in range(hair_start,locks_start):
            x,z,y=vertices[i]
            low=max(0,min(1,(1.72-y)*12))
            high=max(0,min(1,(y-1.71)*10))
            pos=(x*(.968-.052*low),z*(.98-.04*low),y-.012*high+.004*low)
            key.data[i].co=fitted(i,pos)
        for i,pos in enumerate(cut(name),locks_start):
            key.data[i].co=fitted(i,pos)
        continue
    if hero:
        sculpt_key(key,name)
        continue
    for i,(px,pz,py) in enumerate(vertices[:hair_end]):
        x,y,z = px*1000,py*1000,-pz*1000
        part,side,upper = features.get(i,("",0,False))
        dx = dy = dz = 0
        if name=="Jaw" and i<skull_end:
            dx = x*.117*exp(-((y-1554)/31)**2)
        elif name=="Eyes" and part in ("eye","lid","crease","cheek"):
            dy = -4*(abs(x)-36)/30
        elif name=="Brows" and part=="brow":
            dy = 7-(abs(x)-12)*.21+(3 if upper else 0)
        elif name=="Nose" and (i<skull_end or part=="nose") and z>70:
            dz = 9*exp(-(x/11)**2-((y-1608)/11)**2)
        elif name=="Mouth" and part in ("mouth","lower_lip","upper_lip","chin"):
            dx = x*.36
            dy = -3*abs(x)/23
        if part and (dx or dy):
            dz += face(x+dx,y+dy)-face(x,y)
        if dx or dy or dz:
            key.data[i].co = fitted(i,xyz(x+dx,y+dy,z+dz))
    assert any((key.data[i].co-mesh.vertices[i].co).length>.001 for i in range(hair_end)), name
player.parent = armature
player.modifiers.new("Skin","ARMATURE").object = armature
groups = {k:player.vertex_groups.new(name="GW_"+k) for k in joints}
for i,influences in enumerate(weights):
    assert abs(sum(influences.values())-1)<.0001
    for key,value in influences.items():
        if value:
            groups[key].add([i],value,"REPLACE")
mat = bpy.data.materials.new("Glasswater colours")
mat.use_nodes = True
tree = mat.node_tree
paint = tree.nodes.new("ShaderNodeVertexColor")
paint.layer_name = "Kit"
tree.links.new(paint.outputs["Color"],tree.nodes.get("Principled BSDF").inputs["Base Color"])
mesh.materials.append(mat)
bpy.ops.export_scene.fbx(filepath=str(out/(asset+".fbx")),object_types={'ARMATURE','MESH'},
                         use_mesh_modifiers=False,add_leaf_bones=False,bake_anim=False,colors_type='LINEAR')
print(len(mesh.vertices),"vertices",len(mesh.loop_triangles),"triangles")
# Optional geometry inspection. Keep this branch after export so the
# neutral material and camera cannot leak into the game mesh.
if hero and "--clay" in sys.argv:
    for key in mesh.shape_keys.key_blocks:
        key.value=0
    player.active_shape_key_index=0
    bpy.context.view_layer.update()
    tree.links.remove(tree.nodes.get("Principled BSDF").inputs["Base Color"].links[0])
    tree.nodes.get("Principled BSDF").inputs["Base Color"].default_value=(.52,.49,.46,1)
    tree.nodes.get("Principled BSDF").inputs["Roughness"].default_value=.72
    scene.world=bpy.data.worlds.new("Grey")
    scene.world.color=(.15,.17,.20)
    aim=Vector((0,-.023,1.64))
    for loc,power,size in [((-.48,-.58,2.28),14,.48),((.28,.32,2),10,.35),((.48,-.6,1.68),4,.5)]:
        bpy.ops.object.light_add(type="AREA",location=loc)
        lamp=bpy.context.object
        lamp.rotation_euler=(aim-lamp.location).to_track_quat('-Z','Y').to_euler()
        lamp.data.energy=power
        lamp.data.size=size
    bpy.ops.object.camera_add()
    cam=scene.camera=bpy.context.object
    cam.data.lens=105
    scene.render.engine="CYCLES"
    scene.cycles.samples=5
    scene.render.resolution_x,scene.render.resolution_y=480,540
    scene.render.resolution_percentage=100
    for label,angle in [("Front",0),("ThreeQuarter",.68),("Side",pi/2)]:
        cam.location=aim+Vector((sin(angle),-cos(angle),.012))*1.04
        cam.rotation_euler=(aim-cam.location).to_track_quat('-Z','Y').to_euler()
        scene.render.filepath=str(out/("Clay"+label+".png"))
        if label=="ThreeQuarter":
            bpy.ops.object.select_all(action="DESELECT")
            player.select_set(True)
            bpy.context.view_layer.objects.active=player
            bpy.ops.wm.save_as_mainfile(filepath=str(out/"Kai-ME37.blend"))
        bpy.ops.render.render(write_still=True)
    for label,angle in [("Body",0),("BodySide",pi/2)]:
        centre=Vector((0,0,.9))
        cam.location=centre+Vector((sin(angle),-cos(angle),0))*5.72
        cam.rotation_euler=(centre-cam.location).to_track_quat('-Z','Y').to_euler()
        scene.render.filepath=str(out/("Clay"+label+".png"))
        bpy.ops.render.render(write_still=True)
    sys.exit(0)
if speaker or "--outfit" in sys.argv or "--players-only" in sys.argv:
    sys.exit(0)
scene.world = bpy.data.worlds.new("Studio")
scene.world.color = (.27,.34,.44)
bpy.ops.object.camera_add(location=(.49,-1.8,1.62))
camera = scene.camera = bpy.context.object
camera.rotation_euler = (Vector((0,0,1.54))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.lens = 104
for location,power in [((2,-3,4),280),((-2,1,3),210)]:
    bpy.ops.object.light_add(type="AREA",location=location)
    lamp = bpy.context.object
    lamp.rotation_euler = (Vector((0,0,1.5))-lamp.location).to_track_quat('-Z','Y').to_euler()
    lamp.data.energy = power
    lamp.data.size = 2
scene.render.engine = "CYCLES"
scene.cycles.samples = 6
scene.render.resolution_x,scene.render.resolution_y = 480,660
scene.view_settings.view_transform = 'Standard'
scene.render.filepath = "//"+asset+".png"
bpy.ops.wm.save_as_mainfile(filepath=str(out/(asset+".blend")))
bpy.ops.render.render(write_still=True)
