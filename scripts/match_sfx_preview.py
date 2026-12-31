"""Check imported source WAVs and assemble a short offline audition, not recorded play."""
from array import array
from pathlib import Path
import sys
import wave
from crowd_audio import RATE, ROOT

clips = {}
for name in "Tap Open TouchInside TouchOutside Whistle BootPass BootDrive FirstTouch Challenge Pulse Glove Surge Groan FinalWhistle Terrace Roar".split():
    with wave.open(str(ROOT/(name+".wav")), "rb") as src:
        assert (src.getnchannels(),src.getsampwidth(),src.getframerate()) == (1,2,RATE), name
        data = array("h",src.readframes(src.getnframes()))
        if sys.byteorder != "little":
            data.byteswap()
        peak = max(map(abs,data))
        rms = (sum(x*x for x in data)/len(data))**.5
        assert 200 < rms < 16000 and peak < 32767, name
        print(name, len(data), "samples", peak, "peak", round(rms), "rms")
        clips[name] = data

assert len({clips[n].tobytes() for n in ("FirstTouch","TouchInside","TouchOutside")}) == 3
assert len(clips["Tap"]) < len(clips["Open"]) < RATE//4

def audition(events, seconds, filename):
    mix = [0.] * (seconds*RATE)
    for start,name,level in events:
        for i,value in enumerate(clips[name],round(start*RATE)):
            mix[i] += level*value

    assert max(map(abs,mix)) < 32767
    pcm = array("h",(round(v*min(1,i/360,(len(mix)-i)/5200)) for i,v in enumerate(mix)))
    if sys.byteorder != "little":
        pcm.byteswap()
    out = Path(__file__).resolve().parents[1]/"Builds"/filename
    out.parent.mkdir(parents=True,exist_ok=True)
    with wave.open(str(out),"wb") as stream:
        stream.setparams((1,2,RATE,0,"NONE",""))
        stream.writeframes(pcm.tobytes())
    print(out, max(map(abs,pcm)), "peak")

audition([
    (0,"Terrace",.12),(6,"Terrace",.12),(.12,"Whistle",.23),(.76,"BootPass",.47),
    (1.12,"FirstTouch",.33),(1.68,"Challenge",.52),(2.4,"BootPass",.47),
    (2.65,"Surge",.36),(2.89,"FirstTouch",.33),(3.32,"BootDrive",.64),
    (3.65,"Glove",.52),(3.68,"Groan",.46),(5.86,"Pulse",.36),
    (6.84,"BootDrive",.64),(7.17,"Roar",.71),(10.03,"FinalWhistle",.23)
],12,"ME14-SFX.wav")

audition([
    (.15,"Tap",.5),(.48,"Tap",.5),(.94,"Open",.48),
    (1.58,"FirstTouch",.33),(2.04,"TouchInside",.23),(2.39,"TouchOutside",.22),
    (2.8,"BootPass",.47),(3.42,"FirstTouch",.33),(3.78,"Challenge",.52),
    (4.38,"BootPass",.47),(4.97,"TouchInside",.33),(5.45,"BootDrive",.64)
],6,"MatchdayLegend-Contacts.wav")
