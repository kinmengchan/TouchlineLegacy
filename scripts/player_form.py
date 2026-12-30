"""No. 7 garment and body fitting in Blender coordinates (metres, -Y forward)."""
from math import exp


def ease(v):
    t = max(0, min(1, v))
    return t*t*(3-2*t)


def bell(v):
    return exp(-v*v)


def fit(point, limb):
    """Fit seam, trim and cloth together without moving animation pivots."""
    x, z, h = point
    side = 1 if x >= 0 else -1
    if limb == "arm":
        # Deltoid to elbow. Relax the forearm forward and turn the hand
        # inward as the fingers pass the shorts.
        upper = ease((h-1.02)/.30)
        hand = ease((1.14-h)/.33)
        axis = side*(.252-.041*ease((h-1.10)/.32))
        x = axis + (x-axis)*(.96-.075*upper)
        x -= side*(.023*upper+.011*hand)
        # Deltoid blends into the tilted sleeve, with a small break
        # in the outline at the triceps and the crook of the elbow.
        x += side*(.003*bell((h-1.22)/.04)-.003*bell((h-1.134)/.03))
        z = z*(1-.10*upper)+.021*bell((h-1.14)/.17)-.035*hand
        h -= .007*ease((h-1.26)/.18)
        h += .018*ease((h-1.18)/.057)*(1-ease((h-1.32)/.08))*(abs(x)-.21)/.07
        return x,z,h
    if limb == "leg":
        # Maintain ankle, stud and ball contact. Bias volume to the upper
        # outer quad, inside knee and the back of the calf.
        if h < .16:
            return point
        knee = bell((h-.53)/.075)
        thigh = bell((h-.645)/.092)
        calf = bell((h-.342)/.082)
        inside = side*x < .104
        x *= 1-.054*ease((h-.51)/.25)
        x += side*((-.007 if inside else .003)*thigh-.005*knee-.004*calf)
        z += .007*calf-.011*knee-.008*thigh+.016*ease((h-.68)/.19)
        return x,z,h
    # Follow the pelvis, lumbar hollow, rib cage and forward neck.
    pelvis = ease((1.08-h)/.17)
    rib = bell((h-1.32)/.14)
    neck = ease((h-1.455)/.12)
    x *= .907+.039*pelvis+.065*neck
    z *= .952+.046*rib
    z += .016*pelvis-.015*bell((h-1.115)/.108)-.032*neck
    if z < 0:
        z -= .012*bell((h-1.312)/.080)*bell((abs(x)-.083)/.076)
    else:
        z += .017*bell((h-1.38)/.108)
    h -= .012*ease((abs(x)-.063)/.137)*ease((h-1.25)/.18)
    return x,z,h


def skull(point, hair):
    x,z,h = point
    # Keep the cheeks continuous into the jaw, pull the chin behind
    # the lower lip and pitch the head gently over the sternum.
    cheek = bell((h-1.612)/.040)*ease((-z+.005)/.064)
    x *= .84-.032*cheek
    rear = ease((z-.012)/.072)*ease((1.644-h)/.072)
    if not hair:
        # The scalp and the undercut must follow the same nape taper.
        taper=ease((1.709-h)/.112)*ease((z+.014)/.105)
        z-=.021*taper
        x*=1-.115*taper
    if hair:
        # Follow the occipital bone inward below the crown. The cropped
        # rear edge and the three saved hairstyles share the same taper.
        taper = ease((1.708-h)/.11)*ease((z+.014)/.105)
        z -= .020*taper
        x *= 1-.10*taper
        h += .018*ease((1.684-h)/.064)*bell(z/.049)
    z = .875*z-.026-.078*(h-1.636)+.004*bell((h-1.545)/.035)
    return x,z,1.519+(h-1.52)*.924-max(0,h-1.67)*.193+.009*rear
