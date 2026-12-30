"""Kai head, authored profile sections and deformation fields in millimetres."""
from math import sin, cos, exp, pi

# Height, half-width, front, rear, source image scanline. Split the lip
# seam and include support loops on both sides of the eyelid margins.
SECTIONS = [
    (1526, 8, 79, 66, 1198), (1529, 25, 88, 46, 1187),
    (1536, 40, 93, 18, 1154), (1545, 54, 95, -15, 1106),
    (1555, 66, 94, -43, 1050), (1563, 72, 92, -60, 1009),
    (1570, 74, 94, -70, 969), (1575, 75, 94, -76, 942),
    (1577, 75.5, 94, -78, 931), (1577.6, 75.6, 94, -79, 924),
    (1582, 76, 95, -81, 892), (1587, 76, 95, -86, 855),
    (1594, 77, 95, -90, 805), (1599, 78, 96, -93, 768),
    (1605, 79, 96, -96, 725), (1615, 82, 97, -99, 647),
    (1625, 84, 96, -103, 577), (1632, 84, 95, -106, 539),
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
    # Paired orbital rims, globe, and a narrow lid fold.
    orbit = (-8*p(33,1639,23,13)+5*p(33,1637,13,7)
             +6*p(31,1653,26,9)+2*p(32,1628,18,4)-2*p(36,1646,15,3))
    nose = (11*p(0,1623,11,28)+12*p(0,1605,11,10)+6*p(13,1601,6,6)
            -3*p(9,1599,5,3)-2*p(20,1601,5,7)+3*p(0,1599,4,6))
    cheek = (7*p(53,1619,24,20)+6*p(58,1640,18,27)
             -1*p(51,1586,16,20)+3*p(56,1560,16,18))
    lips = (5*p(0,1581,21,5)+6*p(0,1572,19,5)-2*p(0,1577,18,1.6)
            -3*p(26,1577,6,7)+2*p(5,1589,3,7)-2*p(0,1564,20,5))
    return orbit+nose+cheek+lips


def sculpt(angles):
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
                row.append((x,y,z))
            rows.append(row)
    rows.append([(2*sin(t),1798,-7+2*cos(t)) for t in angles])
    uv.extend([(.5,.99,0)]*len(angles))
    return rows,uv


def deform(name,x,y,z):
    """Displace connected skin in rest space. Each identity key is additive."""
    u=abs(x)
    dx=dy=dz=0
    if name=="Jaw":
        dx=x*.095*exp(-((y-1553)/30)**2)
    elif z>30:
        eye=patch(x,y,33,1638,23,13)
        brow=patch(x,y,34,1654,30,9)
        if name in ("BlinkL","BlinkR") and (x<0)==(name=="BlinkL"):
            # Compress only the opening. The upper lid descends further.
            amount=smooth((u-10)/10)*smooth((59-u)/11)
            lid=1633+.003*(u-33)**2
            dy=(lid-y)*amount*smooth((y-1622)/9)*smooth((1654-y)/10)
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
