"""Verify the standalone study and orbit its camera without saving changes."""
from pathlib import Path
from math import pi,sin,cos
import sys
import bpy

sys.path.insert(0,str(Path(__file__).resolve().parent))
import figure_studio as studio

scene=bpy.context.scene
body=bpy.context.view_layer.objects.active
studio.inspect_body(body)
assert body.hide_render and bpy.data.objects["Kai • finished surface"].parent==body
assert len(body.data.shape_keys.key_blocks)==3
assert all(k.value==1 for k in list(body.data.shape_keys.key_blocks)[1:])
assert all(image.packed_file for image in bpy.data.images if image.source=="FILE")
assert all(bpy.data.objects.get(n) for n in ["Captain","No. 7 • top","No. 7 • shorts","Eye.L","Eye.R"])
print("Standalone study verified")
if "--check-only" not in sys.argv:
    studio.OUT=studio.ROOT/"Builds/Review/ME39E/Spin"
    studio.OUT.mkdir(exist_ok=True,parents=True)
    scene.cycles.samples=5
    scene.render.use_persistent_data=True
    for i in range(144):
        t=i/144
        mix=min(1,max(0,(min(t,1-t)-.10)/.17))
        mix=mix*mix*(3-2*mix)
        a=2*pi*t-.31
        studio.render(scene,f"{i:03d}",a,(0,-.02*(1-mix),1.59-.68*mix),
                      .536+1.49*mix,576,864)
