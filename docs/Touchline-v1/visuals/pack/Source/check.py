import bpy as b,glob
for f in glob.glob('pack/Models/*.fbx'):
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.fbx(filepath=f)
 obs=list(b.context.scene.objects)
 from mathutils import Vector
 pts=[o.matrix_world@Vector(v) for o in obs for v in o.bound_box]
 dims=[round(max(p[i] for p in pts)-min(p[i] for p in pts),2) for i in range(3)]
 print(f,len(obs),dims)
