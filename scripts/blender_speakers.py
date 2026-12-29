"""Stage the illustrated AfterHours cast as original rigged conversation busts."""
from pathlib import Path
from math import sin, cos, pi
import runpy
import json

# Stable catalogue id, complexion, hair, clothing and silhouette.
cast = {
    "mei":    (0xF9B783,0x18172F,0xF5AA22,"bob"),
    "amara":  (0xAE613A,0x231A2C,0x30508D,"puff"),
    "ines":   (0xE49B65,0x613120,0x51613A,"waves"),
    "hana":   (0xEFAC72,0x21172B,0x34436A,"scarf"),
    "freya":  (0xFFC799,0xD1491D,0x973047,"bun"),
    "leela":  (0xCD7950,0x191728,0xCC2354,"braid"),
    "rina":   (0xF2AB7E,0x603061,0xF7E8D4,"bun"),
    "zara":   (0x995435,0x23182A,0xE7ECF6,"cap"),
    "sofia":  (0xD99061,0x45222A,0xFFF0D9,"hat"),
    "elena":  (0xF6B484,0xE9B55E,0x253550,"crop"),
    "owen":   (0xE7A574,0xA6A2A0,0x202A4F,"coach"),
    "asha":   (0xB66543,0x1D1830,0x243666,"tail"),
    "marcel": (0x93502F,0x484550,0x222849,"suit"),
    "lucia":  (0xEFA778,0x28263A,0x8B2843,"bob"),
    "adi":    (0xE6A372,0x1D192A,0x067A85,"sweep"),
    "malik":  (0x90492C,0xF0C679,0x067A85,"crop"),
    "theo":   (0xD99261,0x4A2A22,0xB43339,"sweep"),
    "niko":   (0xDD925E,0x302033,0xE69921,"sweep"),
}

# Venue staff and the interviewer are defined in the career scripts, outside AfterHours.
venues = {
    "bea": (0xCE8050,0x543025,0x55887A,"bun"),
    "sol": (0xD18E58,0x332231,0x286582,"crop"),
    "kit": (0xEFAC7A,0x452838,0x41536A,"sweep"),
    "len": (0xB77251,0x67463C,0x1D3B4E,"coach"),
    "nell": (0xCD9064,0x9D6650,0x954357,"waves"),
    "jo": (0x9E6247,0x211D27,0xB17425,"puff"),
    "val": (0xE7A370,0x643F33,0x293F5A,"bob"),
    "reporter": (0xC68762,0x2B1D26,0x3C4670,"bob"),
}


# Keep a sibling's colours and hair family consistent as they grow.
family={}
for stage,fabric,style in [
    ("Infant",0x65C8BF,"bonnet"), ("Little",0xFFBC45,"crop"),
    ("Junior",0x1D92A7,"crop"), ("Teen",0xDA5434,"sweep"), ("Grown",0x244779,"sweep")
]:
    family[stage]=(0xE99B61,0x342038,fabric,style)
    family[stage+"Sibling"]=(0xBB714C,0x4A261C,0x86509C if stage!="Grown" else 0x306563,
                              "bonnet" if stage=="Infant" else "bob")


def tone(rgb, factor, bias=0):
    return sum(int(min(255,((rgb >> i) & 255)*factor+bias)) << i for i in (0,8,16))


class Speaker:
    def __init__(self,key):
        self.key=key
        self.skin,self.hair,self.fabric,self.style=cast[key]
        self.highlight=tone(self.hair,1.12,31)
        self.shadow=tone(self.skin,.72)
        self.stage=key.removesuffix("Sibling") if key in family else ""
        self.soft=self.stage in ("Infant","Little","Junior") if self.stage else key not in ("owen","marcel","adi","malik","theo","niko","kit","sol","len")

    def sculpt(self,g):
        head,body=g["head"],g["body"]
        oval,loft,lock=g["oval"],g["loft"],g["lock"]
        white,ink,gold=g["white"],g["ink"],g["gold"]
        hair,style=self.hair,self.style
        def ring(x,y,z,w,h,tint,size):
            rows=[]
            for j in range(33):
                a=j*pi/16
                rows.append([(x+(w+size*cos(t))*cos(a),y+(h+size*cos(t))*sin(a),z+size*sin(t))
                             for t in (i*pi/4 for i in range(8))])
            g["surface"](rows,tint,head)

        # A high collar and shoulder seams give the upper-body shots a clean silhouette.
        width={"Infant":109,"Little":127,"Junior":150,"Teen":184}.get(self.stage,195 if self.soft else 231)
        loft(body,self.fabric,[(1020,width-40,116,0,0),(1250,width-26,125,0,0),
             (1390,width,117,0,0),(1434,width-22,96,0,0),(1481,74,72,0,0),(1483,50,48,0,0)],n=32)
        trim=gold if self.key in ("mei","amara","leela") else white
        loft(body,trim,[(1458,112,85,0,0),(1476,92,80,0,0),(1485,55,55,0,0)])
        for side in (-1,1):
            arm=g["joint"]("Arm"+("L" if side<0 else "R"),body,side*width,1400)
            loft(arm,self.fabric,[(1040,53,68,0,32*side),(1380,74,95,0,0),
                 (1424,63,72,0,-23*side),(1445,21,30,0,-48*side)],side*width)
            if self.soft and not self.stage and style!="scarf":
                ring(side*99,1574,17,7,15,gold,2.6)
        if self.stage:
            # Contrast neck band and a two-stripe football scarf for the older children.
            if self.stage in ("Junior","Teen"):
                loft(body,ink,[(1422,116,106,0,0),(1495,86,83,0,0)])
                loft(body,gold,[(1443,112,105,0,0),(1457,108,102,0,0)])
            if style=="bonnet":
                loft(head,self.fabric,[(1680,118,122,0,0),(1760,125,128,0,0),
                      (1820,93,102,0,0),(1844,20,26,0,0)])
                loft(head,white,[(1678,123,126,0,0),(1713,126,131,0,0)])
                oval(head,white,0,1850,0,43,43,43)
                return
        if style in ("coach","tail"):
            loft(body,self.fabric,[(1440,122,94,0,0),(1515,92,81,0,0)])
            loft(body,white,[(1500,98,86,0,0),(1509,97,85,0,0)])
        if self.key in ("owen","ines"):
            for s in (-1,1):
                ring(s*41,1639,108,34,23,ink,2.7)
                oval(head,ink,s*80,1641,61,3,3,50)
            oval(head,ink,0,1642,110,10,3,3)
        if self.key in ("owen","marcel","niko"):
            for s in (-1,1):
                for i in range(8):
                    x=12+i*8
                    y=1539+(x/70)**2*49
                    oval(head,hair,s*x,y,g["face"](x,y),10,14,7,10)
                if style=="suit":
                    oval(head,hair,12*s,1590,99,15,4,4)
        if style=="suit":
            # The manager has a shaved crown. Recolour only the original hair cap.
            for i in range(g["hair_start"],len(g["colours"])):
                g["colours"][i]=self.skin
            return
        if style=="scarf":
            for s in (-1,1):
                loft(head,0xEDA62C,[(1440,65,88,0,-38*s),(1530,39,89,0,0),
                     (1690,33,105,0,0),(1770,47,104,0,-22*s),(1828,57,63,0,-71*s)],107*s)
            oval(head,0xFFB52A,0,1765,-8,142,80,137)
            loft(body,0xEBA224,[(1412,105,103,0,0),(1475,159,123,0,0),(1521,113,106,0,0)])
            return
        if style in ("puff","bun","tail"):
            oval(head,hair,-32,1784,-91,89,84,81)
            for i in range(12):
                a=i*pi/6
                oval(head,hair,-32+85*cos(a),1785+72*sin(a),-77,28,32,34,10)
            if style=="tail":
                lock((0,1820,-105),(-188,1695,-124),(-142,1447,-111),63,60)
        if style in ("hat","cap"):
            tint=white if style=="cap" else 0xDAA251
            loft(head,tint,[(1725,140,151,0,0),(1799,131,135,0,0),(1840,62,78,0,0)])
            oval(head,tint,0,1734,56,185 if style=="hat" else 130,12,165)
            loft(head,ink,[(1740,144,154,0,0),(1761,140,153,0,0)])
        for s in (-1,1):
            if style in ("bob","waves","hat","braid","cap"):
                bottom=1490 if style=="bob" else 1285
                for k in range(5):
                    lock((s*58,1762,-26),(s*(125+9*k),1640,69-k*47),
                         (s*(96+8*k),bottom-9*k,47-k*39),33,36)
            if style not in ("crop","cap","hat"):
                lock((s*63,1765,52),(s*118,1708,70),(s*88,1604,50),19,22)
            if style in ("braid","cap") and (s<0 or style=="cap"):
                for i in range(11):
                    oval(head,hair,s*(121+7*(-1)**i),1600-i*29,60+i*6,26,28,22,12)
        if style=="crop":
            for i in range(14):
                a=pi*i/7
                oval(head,hair,92*sin(a),1747+24*cos(a),84*cos(a),29,34,29,12)
        elif style not in ("hat","cap"):
            for s in (-1,1):
                for i in range(4):
                    lock((33,1797-i*7,28+i*8),(s*(72+i*6),1822-i*23,115+i*4),
                         (s*(119-i*8),1710-i*16,39+i*15),26,21)
            if self.key=="mei":
                oval(head,gold,82,1698,89,6,25,6)


if __name__=="__main__":
    root=Path(__file__).resolve().parents[1]
    people=json.loads((root/"Assets/_Project/Art/Resources/Glasswater/AfterHours.json").read_text())["people"]
    assert {p["id"] for p in people}==set(cast)
    cast.update(venues)
    cast.update(family)
    import sys
    for key in (family if "--family-only" in sys.argv else cast):
        try:
            runpy.run_path(str(root/"scripts/blender_winger.py"),init_globals={"story_contact":Speaker(key)})
        except SystemExit as done:
            if done.code!=0:
                raise
