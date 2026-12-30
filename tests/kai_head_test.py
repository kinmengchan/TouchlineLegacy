"""Offline regression checks for the No. 7 sculpt, no Blender dependency."""
from math import pi
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "scripts"))
from kai_head import sculpt, deform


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
