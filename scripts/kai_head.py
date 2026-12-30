"""Kai head, authored profile sections and deformation fields in millimetres."""
from math import sin, cos, exp, pi

# Height, half-width, front, rear, source image scanline. Split the lip
# seam and include support loops on both sides of the eyelid margins.
SECTIONS = [
    (1531, 9, 84, 64, 1198), (1533, 23, 92, 48, 1187),
    (1538, 36, 96, 20, 1154), (1545, 46, 97, -5, 1106),
    (1555, 56, 95, -32, 1050), (1563, 62, 92, -49, 1009),
    (1570, 66, 93, -63, 969), (1575, 68.5, 93, -71, 942),
    (1577, 69.5, 93, -78, 931), (1577.6, 69.8, 93, -79, 924),
    (1582, 72, 95, -81, 892), (1587, 74.5, 95, -86, 855),
    (1594, 77.5, 95, -90, 805), (1599, 79, 96, -93, 768),
    (1605, 81, 96, -96, 725), (1615, 84, 97, -99, 647),
    (1625, 85, 96, -103, 577), (1632, 84, 95, -106, 539),
    (1638, 84, 94, -108, 505), (1643, 84, 95, -110, 479),
    (1648, 84, 97, -111, 452), (1655, 85, 100, -113, 423),
    (1662, 86, 101, -115, 394), (1674, 88, 101, -116, 331),
    (1692, 89, 100, -117, 250), (1713, 90, 96, -116, 172),
    (1738, 85, 82, -110, 98), (1761, 72, 66, -92, 54),
    (1782, 50, 43, -66, 25), (1798, 2, -5, -9, 4)
]


def smooth(t):
    t=max(0,min(1,t))
    return t*t*(3-2*t)


def patch(x,y,cx,cy,w,h):
    return exp(-((abs(x)-cx)/w)**2-((y-cy)/h)**2)


def planes(x,y):
    def p(*args):
        return patch(x,y,*args)
    # Sculpt the zygomatic arch, the hollow of the temple and the
    # masseter as separate volumes instead of pinching the lower face.
    orbit = (-7*p(34,1639,24,14)+7*p(31,1654,32,11)
             +4*p(51,1642,13,15)-4*p(68,1652,14,23))
    nose = (13*p(0,1621,10,29)+11*p(0,1606,11,10)
            +8*p(13,1601,6,6)-4*p(9,1598,4,3)
            -3*p(20,1601,4,7)+4*p(0,1598,4,5))
    cheek = (3*p(53,1617,26,25)+6*p(45,1592,25,30)
             +3*p(60,1570,19,21)+4*p(29,1603,18,18))
    # Cupid's bow, paired lip tubercles, philtrum and mental crease.
    lips = (5*p(6,1582,16,5)+4*p(0,1572,17,5)
            -1.5*p(0,1577,20,1.8)-4*p(26,1577,6,6)
            +2*p(5,1589,3,7)-2*p(0,1564,17,5)+3*p(0,1549,22,10))
    return orbit+nose+cheek+lips


# The visible eye is a convex corneal patch under a real opening.
# Both edges share the same depth function so the lids follow the globe.
def globe(x,y):
    u=abs(x)-34
    return 91-.32*u-.017*u*u-.032*(y-1638)**2


def socket(x,y,z):
    u=abs(x)
    t=(u-34)/18.5
    weight=smooth((1.38-abs(t))/.45)
    if not weight or y<1625 or y>1655:
        return y,z
    arch=max(0,1-t*t)**.74
    angle=1638+1.9*t
    lower=angle-3.9*arch
    upper=angle+5.5*arch
    # Source rows run from infraorbital plane to supraorbital ridge.
    # The central pair are the two free lid margins.
    loops={1632:(lower-3.4,.8,.72),1635:(lower-1.1,.8,1),
           1638:(lower,.25,1),1640.5:(upper,.25,1),
           1643:(upper+1.3,1.0,1),1645.5:(upper+2.9,-.3,.88),
           1648:(upper+5.5,1,.48)}
    if y not in loops:
        return y,z
    h,rise,strength=loops[y]
    # Keep supporting rings in order at both canthi.
    h=min(1650.0,max(1630.1,h))
    return y+(h-y)*weight,z+(globe(x,h)+rise-z)*strength*weight


def eyes(side):
    rows,uv=[],[]
    for j in range(-6,7):
        row=[]
        for i in range(-11,12):
            x=34*side+i*2
            y=1638+j*1.7
            # Bury the patch boundary behind the eye socket.
            recess=8*smooth((abs(i)-9)/2)+9*smooth((abs(j)-4)/2)
            row.append((x,y,globe(x,y)-recess))
            uv.append((.5+(side*178+i*10.2)/1254,1-(506-j*8.6)/1254,1))
        rows.append(row)
    return rows,uv


def aperture(quad,points):
    coords=[points[i] for i in quad]
    x=sum(v[0] for v in coords)/4
    return (all(v[2]>50 for v in coords) and 16<abs(x)<52 and
            min(v[1] for v in coords)==1638 and max(v[1] for v in coords)==1640.5)


def sculpt(angles, openings=None):
    rows,uv=[],[]
    # Smooth the profile across adjacent sculpt sections without moving
    # the eyelid or lip anchors vertically.
    def section(y):
        for a,b in zip(SECTIONS,SECTIONS[1:]):
            if y<=b[0]:
                t=max(0,(y-a[0])/(b[0]-a[0]))
                return [v+(w-v)*t for v,w in zip(a[1:4],b[1:4])]
        return SECTIONS[-1][1:4]
    for a,b in zip(SECTIONS,SECTIONS[1:]):
        steps=max(1,round((b[0]-a[0])/(2.6 if a[0]<1665 else 9)))
        for j in range(steps):
            y,width,front,back,pixel=[v+(w-v)*j/steps for v,w in zip(a,b)]
            neighbours=[section(y+j) for j in (-5,-3,-1,1,3,5)]
            width,front,back=(sum(values)/6 for values in zip(*neighbours))
            row=[]
            for angle in angles:
                x=width*sin(angle)
                c=cos(angle)
                z=(front+back+(front-back)*c)/2
                # Fade to the temple colour before the ears. The rear of the
                # head never samples a mirrored second face.
                if c>0:
                    z+=planes(x,y)*smooth(c/.55)
                scale=5.22+.72*smooth((1606-y)/26)
                u=min(430,abs(x)*scale)
                if c<0:
                    u=430
                # Curve the lip seam to track the corners in the diffuse map.
                v=pixel+4*min(1,(x/27)**2)*exp(-((y-1577)/8)**2)
                blend=smooth(c/.78)*smooth((430-u)/98)*smooth((1200-v)/110)
                uv.append((.5+(u if x>=0 else -u)/1254,1-v/1254,blend))
                if openings is not None:
                    openings.append((x,y,z))
                h=y
                if c>0:
                    h,z=socket(x,y,z)
                    if 1632<=y<=1648 and 13<abs(x)<56:
                        # Do not sample the iris on the lid itself.
                        scan={1632:558,1635:547,1638:539,1640.5:471,
                              1643:464,1645.5:458,1648:452}
                        uv[-1]=(uv[-1][0],1-scan.get(y,pixel)/1254,blend)
                row.append((x,h,z))
            rows.append(row)
    rows.append([(2*sin(t),1798,-7+2*cos(t)) for t in angles])
    if openings is not None:
        openings.extend(rows[-1])
    uv.extend([(.5,.99,0)]*len(angles))
    return rows,uv


def deform(name,x,y,z,source_height=None):
    """Displace connected skin in rest space. Each identity key is additive."""
    u=abs(x)
    dx=dy=dz=0
    if name=="Jaw":
        dx=x*.075*exp(-((y-1568)/32)**2)
    elif z>30:
        eye=patch(x,y,33,1638,23,13)
        brow=patch(x,y,34,1654,30,9)
        if name in ("BlinkL","BlinkR") and (x<0)==(name=="BlinkL"):
            # Compress only the opening. The upper lid descends further.
            amount=smooth((u-10)/6)*smooth((59-u)/7)
            lid=1636+.11*(u-34)
            dy=(lid-y)*amount*smooth((y-1626)/6)*smooth((1652-y)/7)
            # Move the margin fully, but fan support loops over the globe
            # so the brow stays fixed instead of stretching into the lash.
            if source_height is not None:
                offsets={1632:-3.7,1635:-1.8,1638:0,1640.5:0,
                         1643:1.6,1645.5:6.2,1648:10}
                if source_height not in offsets:
                    return x,y,z
                dy=(lid+offsets[source_height]-y)*amount
            dz=(globe(x,y+dy)+1.4-z)*amount*smooth((y-1624)/7)*smooth((1653-y)/7)
        elif name=="Raise":
            dy=8*brow
        elif name=="Knit":
            dy=(-9+.16*u)*brow
            dx=(-3 if x>0 else 3)*brow
        elif name=="Eyes":
            dy=-.19*(u-33)*eye
        elif name=="Brows":
            dy=(9-.21*u)*brow
        elif name=="Nose":
            dz=8*patch(x,y,0,1608,12,14)
        elif name in ("Smile","Frown","Mouth","Open"):
            corner=patch(x,y,25,1577,16,13)
            if name=="Smile":
                dx=x*.14*corner
                dy=6*corner+2*patch(x,y,47,1610,17,16)
            elif name=="Frown":
                dy=-6*corner
            elif name=="Mouth":
                dx=x*.22*patch(x,y,19,1577,20,13)
            else:
                dy=(-12 if y<1577.3 else 2)*smooth((32-u)/20)*smooth((1593-y)/12)
                dy*=smooth((y-1525)/26)
    return x+dx,y+dy,z+dz


def cards(a,b,c,w,d,Vector):
    """Three overlapped, cambered strips on each guide, root to split tip."""
    a,b,c=map(Vector,(a,b,c))
    for layer in range(3):
        spread=layer-1
        phase=sin(a.y*.41+c.x*.32+layer*2.1)
        strip=[]
        for j in range(9):
            # Terminate the side cards at different lengths and curl them
            # inward. A single long point remains at the centre of each clump.
            progress=j/8
            t=progress*(1-abs(spread)*(.14+.09*sin(c.x+layer*1.73)))
            centre=a*(1-t)**2+b*(2*t*(1-t))+c*t*t
            tangent=((b-a)*(1-t)+(c-b)*t).normalized()
            radial=(centre-Vector((0,1690,-8))).normalized()
            across=tangent.cross(radial).normalized()
            normal=across.cross(tangent).normalized()
            fan=.018+sin((.12+.88*progress)*pi)**.8
            row=[]
            for step in (-1,0,1):
                lateral=w*(spread*(.42+.18*t)*(.95-.51*t*t)+step*.72*fan)
                height=d*(.89-.15*abs(spread)-.28*abs(step)+.13*phase)*fan
                lateral+=phase*3*sin(progress*pi)
                row.append(centre+across*lateral+normal*height+tangent*(spread*3*t*t))
            strip.append(row)
        yield strip
