"""Bake game-specific joint directions from a local copy of Anderson Rohr's Soccer pack.
Run Blender with --factory-startup --disable-autoexec -b -P scripts/bake_kicks.py -- path/to/zip.
Source FBX files stay outside Assets. See docs/Playtest.md for terms and contact review.
"""
import hashlib
import json
from pathlib import Path
import sys
import tempfile
import zipfile

import bpy

ROOT = Path(__file__).resolve().parents[1]
SOURCE = Path(sys.argv[sys.argv.index("--") + 1])
SHA256 = "1a26159823911a0b509cee8b82e1f9916714dcf0dc71e90139ece7fc99792c44"
# Contact frames identified from the toe's forward pass over the support toe, at 60 Hz.
TAKES = [("08_Side_Foot_Kick", 84, "Right"), ("09_Power_Kick", 156, "Left"),
         ("10_Penalty_Kick_01", 394, "Right"), ("11_Penalty_Kick_02", 294, "Right")]


def bake(path, impact, foot):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.fps = 60
    bpy.ops.import_scene.fbx(filepath=str(path))
    rig, = [obj for obj in scene.objects if obj.type == "ARMATURE"]
    bones = rig.pose.bones
    support = "Left" if foot == "Right" else "Right"
    sign = 1 if foot == "Right" else -1
    data = []

    def axis(start, end):
        v = rig.matrix_world.to_3x3() @ (bones[end].head - bones[start].head)
        if v.length < .01:
            raise ValueError(start)
        v.normalize()
        # Canonical right-foot strike. The performer faces Blender -Y.
        data.extend(round(x, 5) for x in (-v.x * sign, v.z, -v.y))

    def body():
        axis("Hips", "Neck")
        axis(support + "Arm", foot + "Arm")
        for side in (support, foot):
            axis(side + "Arm", side + "ForeArm")
            axis(side + "ForeArm", side + "Hand")
        axis(foot + "Thigh", foot + "Shin")
        axis(foot + "Shin", foot + "Foot")
    for frame in range(impact - 14, impact + 31):
        scene.frame_set(frame)
        body()
    strike = data
    data = []
    if impact in (156, 394):
        # Align each run to its strike. Keep only the local displacement from impact.
        scene.frame_set(impact)
        def pelvis():
            return rig.matrix_world @ bones["Hips"].head
        anchor = pelvis()
        for frame in range(impact - 90, impact + 1):
            scene.frame_set(frame)
            body()
            axis(support + "Thigh", support + "Shin")
            axis(support + "Shin", support + "Foot")
            for side in (support, foot):
                axis(side + "Foot", side + "Toe")
            delta = pelvis() - anchor
            data.extend(round(x, 5) for x in (-delta.x * sign, delta.z, -delta.y))
    return strike, data


if not bpy.app.background or bpy.data.filepath:
    raise RuntimeError("Use a fresh background Blender session")
with SOURCE.open("rb") as stream:
    if hashlib.file_digest(stream, "sha256").hexdigest() != SHA256:
        raise ValueError("Unrecognised capture revision. Check timing and axes before baking.")
values, approaches = [], []
(ROOT / "Logs").mkdir(exist_ok=True)
with zipfile.ZipFile(SOURCE) as archive, tempfile.TemporaryDirectory(dir=ROOT / "Logs") as folder:
    for name, impact, foot in TAKES:
        path = Path(folder) / (name + ".fbx")
        path.write_bytes(archive.read("mocap/Rokoko_Default/" + path.name))
        strike, approach = bake(path, impact, foot)
        values.extend(strike)
        approaches.extend(approach)
assert len(approaches) == 2 * 91 * 39
assert len(values) == 4 * 45 * 24
dest = ROOT / "Assets/_Project/Art/Resources/Match/KickMotion.json"
payload = json.dumps(dict(version=2, axes=values, approaches=approaches), separators=(",", ":")) + "\n"
if not dest.exists() or dest.read_text() != payload:
    dest.write_text(payload)
print(dest)
