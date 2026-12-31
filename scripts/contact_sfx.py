"""Offline, seeded Foley for Matchday Legend. No game RNG or audio dependencies."""
from array import array
from math import exp, sin, tau, tanh
from random import Random
from pathlib import Path
import sys
import wave

from crowd_audio import RATE, ROOT


def render(name, length, seed, modes, bursts, reflections=(), peak=.74):
    rng = Random(seed)
    buf = [0.] * round(length*RATE)
    # A short pressure impulse excites several irregular shell modes together.
    for start, hz, decay, gain in modes:
        offset = round(start*RATE)
        phase = rng.uniform(-.3,.3)
        for i in range(len(buf)-offset):
            t = i/RATE
            phase += tau*hz/RATE
            buf[i+offset] += gain*sin(phase)*min(1,t*1800)*exp(-t/decay)
    # Two low-pass filters give each transient a different band of friction noise.
    for start, attack, decay, low, high, gain in bursts:
        offset = round(start*RATE)
        a,b = (1-exp(-tau*f/RATE) for f in (low,high))
        slow = fast = 0.
        for i in range(len(buf)-offset):
            t = i/RATE
            noise = rng.uniform(-1,1)
            slow += a*(noise-slow)
            fast += b*(noise-fast)
            buf[i+offset] += gain*(fast-slow)*min(1,t/attack)*exp(-t/decay)
    dry = buf[:]
    for delay, amount in reflections:
        offset = round(delay*RATE)
        for i in range(offset,len(buf)):
            buf[i] += amount*dry[i-offset]
    scale = 32767*peak/max(abs(tanh(x)) for x in buf)
    pcm = array("h",(round(scale*tanh(x)*min(1,(len(buf)-i-1)/200)) for i,x in enumerate(buf)))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(ROOT/(name+".wav")), "wb") as out:
        out.setparams((1,2,RATE,0,"NONE",""))
        out.writeframes(pcm.tobytes())


def ball(name, seed, body, ring, snap, turf):
    modes = [(.002,body,ring,.73),(.003,body*1.82,ring*.79,.43),
             (.001,body*2.68,.012,.24),(.004,body*3.84,.009,.16)]
    bursts = [(0,.00035,.006,780,6400,snap),(.002,.002,.014,140,1550,1.35),
              (.008,.004,.022,80,640,.86),(.014,.009,.037,950,4200,turf)]
    render(name,.32,seed,modes,bursts,[(.018,.12),(.039,-.085),(.066,.054),(.098,.028)])


def football_touches():
    # Original Sound Foley take. Keep a few ms of air before each attack.
    source = Path(__file__).resolve().parents[1]/"ArtSource"/"FootballContacts.wav"
    with wave.open(str(source),"rb") as take:
        assert (take.getnchannels(),take.getsampwidth(),take.getframerate()) == (2,2,2*RATE)
        for name, start_ms in (("FirstTouch",1763), ("TouchInside",996),
                               ("TouchOutside",2916), ("Challenge",4870), ("BootPass",6943)):
            take.setpos(start_ms*take.getframerate()//1000)
            raw = array("h",take.readframes(round(.30*take.getframerate())))
            if sys.byteorder != "little":
                raw.byteswap()
            # Fold to mono and low-pass before 2:1 decimation.
            mono = [(l+r)/2 for l,r in zip(raw[::2],raw[1::2])]
            mono = [0.,0.] + mono + [0.,0.]
            values = [(mono[i-2]+4*mono[i-1]+6*mono[i]+4*mono[i+1]+mono[i+2])/16
                      for i in range(2,len(mono)-2,2)]
            gain = 26000/max(map(abs,values))
            pcm = array("h",(round(x*gain*min(1,i/24,(len(values)-1-i)/960))
                             for i,x in enumerate(values)))
            if sys.byteorder != "little":
                pcm.byteswap()
            with wave.open(str(ROOT/(name+".wav")), "wb") as out:
                out.setparams((1,2,RATE,0,"NONE",""))
                out.writeframes(pcm.tobytes())


def contacts():
    football_touches()
    ball("BootDrive",1402,111,.050,1.28,.22)

    # Compact key downstroke and a softer mechanical return. The large menu
    # actions add a short filtered rush below the same tactile attack.
    key = [(0,815,.004,.34),(.001,405,.009,.48),(.011,1240,.003,.12)]
    click = [(0,.00015,.0022,1300,7200,1.12),(.010,.0002,.003,650,3600,.36)]
    render("Tap",.09,1413,key,click,peak=.49)
    render("Open",.21,1414,key+[(.012,258,.019,.44),(.027,612,.011,.16)],
           click+[(.003,.019,.030,350,2700,.56)],peak=.60)


if __name__=="__main__":
    contacts()
