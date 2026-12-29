"""Original offline football effects. Run from scripts or the repository root."""
from array import array
from math import exp, sin, tau, tanh
from random import Random
import sys
import wave
from crowd_audio import RATE, ROOT, render


def sound(name, duration, seed, layers, whistles=()):
    rng = Random(seed)
    size = round(duration*RATE)
    samples = [0.] * size
    # Each contact has a short skin vibration, a lower air resonance and a scuff.
    for start, hz, decay, gain, grit in layers:
        phase = low = 0.
        offset = round(start*RATE)
        for i in range(size-offset):
            t = i/RATE
            noise = rng.uniform(-1, 1)
            low += .26*(noise-low)
            phase += tau*hz*(1+.65*exp(-90*t))/RATE
            tone = sin(phase)+.31*sin(2.48*phase)
            samples[offset+i] += gain*exp(-t/decay)*min(1,t*2400)*(
                tone + grit*(low+.46*(noise-low)*exp(-t*84)))
    for start, length in whistles:
        phase = 0.
        for i in range(round(length*RATE)):
            t = i/RATE
            phase += tau*(2590-240*exp(-110*t)+32*sin(137*t)+rng.uniform(-52,52))/RATE
            samples[round(start*RATE)+i] += min(1,t*100,(length-t)*45)*(
                .58*sin(phase)+.32*sin(phase*1.116)+rng.uniform(-.08,.08))
    for delay, gain in ((.046,.13),(.102,.075),(.187,.043)):
        offset = round(delay*RATE)
        for i in range(size-1,offset,-1):
            samples[i] += samples[i-offset]*gain
    peak = max(map(abs,samples))
    pcm = array("h",(round(26500*tanh(1.5*v/peak)*min(1,(size-i)/360))
                     for i,v in enumerate(samples)))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(ROOT/(name+".wav")), "wb") as out:
        out.setparams((1,2,RATE,0,"NONE",""))
        out.writeframes(pcm.tobytes())


if __name__ == "__main__":
    sound("BootPass",.32,1401,[(0,162,.034,.85,1.3),(.003,420,.012,.35,2)])
    sound("BootDrive",.44,1402,[(0,113,.061,1,1),(.002,278,.035,.48,1.5),(0,840,.009,.3,3)])
    sound("FirstTouch",.21,1403,[(0,198,.025,.8,.9),(.006,336,.013,.3,1)])
    sound("Glove",.39,1404,[(0,145,.045,.6,2),(.008,460,.023,.34,4),(.024,224,.03,.45,1)])
    sound("Challenge",.47,1405,[(0,120,.047,.55,3),(.033,74,.051,.33,3),(.084,320,.058,.17,6)])
    sound("Whistle",.54,1406,[],[(0,.25)])
    sound("FinalWhistle",1.34,1407,[],[(0,.145),(.255,.155),(.54,.53)])
    sound("Pulse",.62,1408,[(0,82,.068,.9,.12),(.18,103,.047,.64,.14)])
    render("Surge",1.65,1409,[(255,74,.9),(560,180,1),(1340,420,.5)],46)
    render("Groan",1.72,1410,[(168,49,1),(342,110,.84),(720,180,.51)],8)
