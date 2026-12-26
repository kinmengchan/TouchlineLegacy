import bpy as b,math as m,os
from mathutils import Vector
root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
op=b.ops
op.wm.read_factory_settings(use_empty=True)
N='10243B';T='008287';W='FFF8E4';Y='FFC234';R='EA4830'
def obj(n,p,d,c,typ='cube',parent=None):
 if typ=='cube':op.mesh.primitive_cube_add(size=1)
 elif typ=='orb':op.mesh.primitive_uv_sphere_add(segments=12,ring_count=8,radius=.5)
 elif typ=='cone':op.mesh.primitive_cone_add(vertices=6,radius1=.5,radius2=0,depth=1)
 else:op.mesh.primitive_cylinder_add(vertices=12,radius=.5,depth=1)
 o=b.context.object;o.name=n;o.parent=parent;o.location=p;o.scale=d
 mat=b.data.materials.get(c) or b.data.materials.new(c)
 mat.diffuse_color=[(v/255)**2.2 for v in bytes.fromhex(c)]+[1]
 o.data.materials.append(mat);return o
def edge(a,z,w,c=W):
 v=Vector(z)-Vector(a);o=obj('line',Vector(a)+v/2,(w,w,v.length),c);o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
def save(n):
 op.export_scene.fbx(filepath=root+'/Models/'+n+'.fbx',axis_forward='-Z',axis_up='Y',bake_anim=False,apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS')
 op.object.select_all(action='SELECT');op.object.delete(use_global=False)
for num,kit,short,skin,hair in [('7',T,N,'CA8155',N),('8',T,N,'84462F','201B25'),('4',R,W,'EEAD80','83341E'),('1',Y,N,'D69262',N)]:
 obj('shirt',(0,0,1.23),(.49,.31,.65),kit,'orb')
 obj('hem',(0,0,1.04),(.392,.25,.19),kit,'tube')
 obj('shorts',(0,0,.918),(.43,.29,.25),short,'orb')
 obj('neck',(0,0,1.52),(.15,.15,.14),skin,'tube')
 obj('collar',(0,0,1.49),(.28,.21,.045),Y if kit==T else N,'tube')
 obj('face',(0,-.02,1.68),(.289,.28,.346),skin,'orb')
 obj('hair',(0,.012,1.77),(.32,.32,.22),hair,'orb')
 for i in range(7):
  a=i*.88;o=obj('locks',(.108*m.cos(a),.112*m.sin(a),1.816),(.145,.134,.22 if num=='7' else .12),hair,'cone' if num=='7' else 'orb');o.rotation_euler[1]=.55*m.cos(a)
 for s in [-1,1]:
  obj('eye',(.054*s,-.151,1.69),(.034,.015,.023),N,'orb')
  obj('brow',(.055*s,-.15,1.72),(.065,.015,.013),hair).rotation_euler[1]=-.17*s
  obj('ear',(.139*s,0,1.67),(.045,.045,.08),skin,'orb')
  obj('sleeve',(.246*s,0,1.335),(.166,.193,.283),kit,'orb').rotation_euler[1]=-.29*s
  edge((.27*s,0,1.26),(.31*s,0,1.09),.108,kit if num=='1' else skin)
  edge((.31*s,0,1.09),(.334*s,-.105,.87),.09,kit if num=='1' else skin)
  obj('hand',(.334*s,-.11,.844),(.11,.115,.16),W if num=='1' else skin,'orb')
  x=.114*s
  obj('short leg',(x,0,.82),(.2,.25,.245),short,'tube')
  obj('knee',(x,0,.607),(.148,.16,.23),skin,'tube')
  obj('sock',(x,0,.33),(.135,.15,.395),kit,'tube')
  obj('band',(x,0,.48),(.139,.154,.034),W,'tube')
  obj('boot',(x,-.047,.088),(.16,.29,.176),N,'orb')
  obj('sole',(x,-.047,.026),(.158,.29,.05),Y,'orb')
 op.object.text_add(location=(0,.159,1.236),rotation=(m.pi/2,0,m.pi))
 o=b.context.object;o.data.body=num;o.data.align_x='CENTER';o.data.align_y='CENTER';o.data.size=.26;o.data.materials.append(b.data.materials[N if kit==Y else W]);op.object.convert(target='MESH')
 save('Player'+num)
obj('football',(0,0,0),(.22,)*3,W,'orb')
for i in range(12):
 z=1-(i+.5)/6;r=m.sqrt(1-z*z);v=Vector((r*m.cos(i*2.4),r*m.sin(i*2.4),z));o=obj('panel',v*.104,(.065,.065,.013),N,'orb');o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
save('Ball')
for x in [-3.66,3.66]:
 edge((x,0,0),(x,0,2.44),.12);edge((x,0,2.44),(x,1.6,2.44),.055);edge((x,1.6,0),(x,1.6,2.44),.055)
edge((-3.66,0,2.44),(3.66,0,2.44),.12)
for i in range(41):
 x=-3.66+i*.183;edge((x,1.6,0),(x,1.6,2.44),.012)
for i in range(15):edge((-3.66,1.6,i*2.44/14),(3.66,1.6,i*2.44/14),.012)
save('Goal')
for i in range(10):obj('grass',(0,2.6+i*5.2,-.05),(68,5.2,.1),['26835E','2B8963'][i%2])
def line(x,y,u,v):edge((x,y,.009),(u,v,.009),.105)
for w,h in [(34,52),(20.16,16.5),(9.16,5.5)]:
 for s in [-w,w]:line(s,52,s,52-h)
 line(-w,52-h,w,52-h)
line(-34,52,34,52)
for y,a,l in [(0,0,m.pi),(41,3.787,1.85)]:
 obj('spot',(0,y,.01),(.27,.27,.02),W,'tube')
 def pt(i):return (9.15*m.cos(a+i*l/48),y+9.15*m.sin(a+i*l/48))
 for i in range(48):line(*pt(i),*pt(i+1))
save('HalfPitch')
for i in range(6):
 obj('terrace',(0,i*.85,.32*i), (12,.85,.64),N)
 for j in range(20):obj('seat',(j*.59-5.6,i*.85,.32*i+.52),(.51,.49,.45),[T,N,T,W][(j+i*i)%4])
save('Stand12m')
