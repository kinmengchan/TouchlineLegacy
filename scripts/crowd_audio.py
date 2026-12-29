"""Render original non-musical stadium ambience and reactions with Python 3."""
import array
import math
import random
import sys
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "Assets/_Project/Presentation/Resources/Audio"
RATE = 24000


def render(name, duration, seed, bands, claps):
    rng = random.Random(seed)
    loop = name == "Terrace"
    size = round(duration * RATE)
    tail = RATE if loop else 0
    samples = [0.] * (size + tail)

    # Each cluster of distant voices has its own centre, breath and response lag.
    for hz, width, gain in bands:
        for _ in range(6):
            lag = rng.uniform(0, .35)
            centre = hz * rng.uniform(.89, 1.11)
            phase = rng.random() * 6
            radius = math.exp(-math.pi * width / RATE)
            a = 2 * radius * math.cos(math.tau * centre / RATE)
            b = -radius * radius
            scale = gain * math.sqrt(1 - radius) * math.sin(math.tau * centre / RATE)
            x = y = 0.
            for i in range(len(samples)):
                if i % 240 == 0:
                    t = i / RATE - lag
                    breath = .8 + .2 * math.sin(phase + 4*t)
                    burst = 1 if loop else min(1, max(0, t*8)) * min(1, (duration-i/RATE)*1.25)
                    drive = breath * burst * scale
                x, y = a*x + b*y + drive*(2*rng.random()-1), x
                samples[i] += x

    # Unpitched crowd noise alone sounds like wind. Layer asynchronous vowel
    # calls with independent pitch sweeps, glottal harmonics and breath lengths.
    boo = name in ("Jeer", "Groan")
    for voice in range(76 if loop else 94):
        start = int(RATE * (rng.uniform(0, duration) if loop else rng.uniform(0, .56)))
        length = int(RATE * rng.uniform(.24 if loop else .64, 1.12 if loop else 2.24))
        hz = rng.uniform(102, 215) if loop or boo else rng.uniform(172, 402)
        gain = rng.uniform(.055, .19) if loop else rng.uniform(.09, .25)
        rise = rng.uniform(-.1, .18) if loop or boo else rng.uniform(.16, .62)
        fall = rng.uniform(.1, .38)
        if name == "Groan":
            rise, fall = .06, .52
        phase = rng.random()*math.tau
        wobble = rng.uniform(12, 39)
        weights = (.84, .52, .12, .04) if boo else (.5, .55, .67, .38)
        table = [sum(v*math.sin(math.tau*j*(h+1)/1024) for h,v in enumerate(weights))
                 for j in range(1024)]
        for i in range(min(length, len(samples)-start)):
            u = i/length
            if i % 96 == 0:
                bend = 1+rise*min(1, u*4)-fall*u*u+.035*math.sin(wobble*u+voice)
                step = 1024*hz*bend/RATE
                envelope = gain*min(1, 8*u, 3*(1-u))*(.8+.2*math.sin(u*19+voice))
            phase += step
            samples[start+i] += envelope*table[int(phase) & 1023]

    # A few piercing, irregular fan whistles over the distant crowd.
    for _ in range(2 if loop else 6):
        start = int(RATE*rng.uniform(.12, duration-.46))
        length = int(RATE*rng.uniform(.13, .45))
        freq = rng.uniform(1720, 2600)
        phase = 0.
        for i in range(length):
            u = i/length
            phase += math.tau*freq*(1+.12*math.sin(4*u)+.006*math.sin(94*u))/RATE
            samples[start+i] += .095*math.sin(phase)*math.sin(math.pi*u)**2

    # Scattered handclaps, with a quieter reflection from the opposite stand.
    for _ in range(claps):
        start = rng.randrange(len(samples)-4000)
        strength = rng.uniform(.3, 1.7)
        for i in range(550):
            hit = (rng.random()-.5)*strength*math.exp(-i/95)
            samples[start+i] += hit
            samples[start+i+2890] += hit*.22
    # Short reflections from the roof and far end of the ground.
    for delay, gain in [(1153, .21), (2377, .17), (4229, .12)]:
        for i in range(delay, len(samples)):
            samples[i] += gain * samples[i-delay]
    if loop:
        for i in range(tail):
            u = i / tail
            samples[i] = samples[i] * math.sqrt(u) + samples[size+i] * math.sqrt(1-u)
    else:
        for i in range(1200):
            samples[i] *= i/1200
            samples[size-1-i] *= i/1200

    peak = max(map(abs, samples[:size]))
    pcm = array.array("h", (round(27500*math.tanh(1.55*x/peak)) for x in samples[:size]))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(ROOT / (name+".wav")), "wb") as out:
        out.setparams((1, 2, RATE, 0, "NONE", ""))
        out.writeframes(pcm.tobytes())
    print(name, duration, "seconds", max(map(abs, pcm)), "peak")


if __name__ == "__main__":
    render("Terrace", 6, 1701, [(175, 85, .6), (350, 160, .9), (690, 260, .56),
                               (1250, 430, .3), (2800, 840, .12)], 70)
    render("Roar", 2.8, 1702, [(245, 58, .74), (515, 142, 1), (820, 230, .95),
                               (1450, 275, .76), (2350, 580, .45), (3900, 800, .29)], 380)
    render("Jeer", 2.2, 1703, [(172, 20, .58), (320, 31, 1), (405, 58, .76),
                               (780, 110, .48), (1980, 560, .13)], 6)
