"""Offline regression checks for the No. 7 sculpt, no Blender dependency."""
from math import pi
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "scripts"))
from kai_head import sculpt, deform, aperture, eyes
from player_form import fit, skull


class FigureTests(unittest.TestCase):
    def test_symmetric_fit_and_contact(self):
        for p in ((.104,.028,.019),(.14,-.119,.12)):
            self.assertEqual(fit(p,"leg"),p)
        for part,x in (("torso",.18),("arm",.24),("leg",.104)):
            for height in (.54,.89,1.06,1.32,1.43):
                right,z,y=fit((x,.015,height),part)
                self.assertEqual(fit((-x,.015,height),part),(-right,z,y))

    def test_relaxed_stance(self):
        wrist=fit((.253,-.019,.89),"arm")
        elbow=fit((.245,.006,1.13),"arm")
        self.assertLess(wrist[1],elbow[1])
        self.assertLess(fit((.20,0,1.43),"torso")[2],
                        fit((.07,0,1.43),"torso")[2])

    def test_nape_covers_rear_skull(self):
        for height in (1.605,1.625,1.655,1.674):
            rear=skull((0,.105,height),False)
            hair=skull((0,.105*1.12,height),True)
            self.assertGreater(hair[1],rear[1])


class KaiHeadTests(unittest.TestCase):
    def test_jaw_tapers_from_cheek_for_both_identity_extremes(self):
        rows, _ = sculpt([pi/2])
        for wide in (False, True):
            widths = [deform("Jaw", x, y, z)[0] if wide else x
                      for [(x, y, z)] in rows if 1545 <= y <= 1618]
            self.assertTrue(all(a < b for a, b in zip(widths, widths[1:])))
            self.assertLess(widths[0], .65 * widths[-1])

    def test_connected_mouth(self):
        # The inner lip seam opens while the corner and rear skull stay put.
        def gap(name):
            return deform(name, 0, 1577.6, 94)[1] - deform(name, 0, 1577, 94)[1]
        self.assertLess(gap("Neutral"), 1)
        self.assertGreater(gap("Open"), 12)
        for point in [(33, 1577, 91), (0, 1577, -78)]:
            self.assertEqual(deform("Open", *point), point)

    def test_independent_blinks(self):
        for name, x in [("BlinkL", -33), ("BlinkR", 33)]:
            top = deform(name, x, 1643, 89)
            bottom = deform(name, x, 1632, 89)
            self.assertLess(abs(top[1]-bottom[1]), .2)
            self.assertEqual(deform(name, -x, 1643, 89), (-x, 1643, 89))

    def test_lids_meet_without_folding(self):
        angles = [i*pi/64 for i in range(-16,17)]
        rest = []
        rings, _ = sculpt(angles,rest)
        for column, angle in enumerate(angles):
            heights = []
            for row, ring in enumerate(rings):
                source = rest[row*len(angles)+column][1]
                blink = "BlinkL" if angle < 0 else "BlinkR"
                heights.append(deform(blink,*ring[column],source)[1])
            self.assertEqual(heights,sorted(heights))
            if 5 <= abs(column-16) <= 13:
                lower, upper = [heights[j] for j in range(len(rings))
                                if rest[j*len(angles)+column][1] in (1638,1640.5)]
                self.assertAlmostEqual(lower, upper, delta=.03)

    def test_openings_over_independent_cornea_patches(self):
        angles = [i*pi/64 for i in range(-32,32)]
        rest = []
        rings, _ = sculpt(angles,rest)
        holes = [i for i in range(len(rest)-65)
                 if aperture([i,i+1,i+65,i+64],rest)]
        self.assertEqual(len(holes),20)
        for side in (-1,1):
            rows, uv = eyes(side)
            self.assertEqual(len(uv),sum(map(len,rows)))
            self.assertTrue(all(0<=v<=1 for pixel in uv for v in pixel))
            self.assertLess(rows[0][11][2],rows[6][11][2])
            self.assertEqual(rows[6][11][0],34*side)

    def test_surface_and_atlas(self):
        rows, uv = sculpt([0, pi/2, pi, -pi/2])
        self.assertEqual(len(uv), 4*len(rows))
        for i, row in enumerate(rows):
            self.assertGreater(row[0][2], row[2][2])
            self.assertEqual(uv[4*i+2][2], 0)
            if i:
                self.assertGreater(row[0][1], rows[i-1][0][1])
                self.assertGreater(uv[4*i][1], uv[4*i-4][1])


if __name__ == "__main__":
    unittest.main()
