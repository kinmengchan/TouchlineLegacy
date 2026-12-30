"""Blender studio for checking an editable figure in metres, facing -Y."""
from pathlib import Path
from math import sin,cos,pi
from mathutils import Vector
import bpy
import bmesh

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/"Builds/Review/ME38"


def inspect_body(obj):
    mesh=obj.data
    assert not mesh.validate(verbose=True), "mesh needed correction"
    bm=bmesh.new()
    bm.from_mesh(mesh)
    try:
        seen=set()
        islands=[]
        for v in bm.verts:
            if v in seen:
                continue
            pending=[v]
            size=0
            while pending:
                a=pending.pop()
                if a not in seen:
                    seen.add(a)
                    size+=1
                    pending.extend(e.other_vert(a) for e in a.link_edges)
            islands.append(size)
        print("Topology",len(bm.verts),"vertices",len(bm.faces),"faces",
              sum(len(f.verts)==4 for f in bm.faces),"quads",
              sum(not e.is_manifold for e in bm.edges),"non-manifold edges",
              sum(e.is_manifold and not e.is_contiguous for e in bm.edges),"flipped",
              sorted(islands,reverse=True)[:12],"islands")
        assert not any(f.calc_area()<1e-12 for f in bm.faces)
        assert all(e.is_manifold and e.is_contiguous for e in bm.edges)
        assert len(islands)==1
        assert bm.calc_volume(signed=True)>0
    finally:
        bm.free()


def material(name,rgb):
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*rgb,1)
    mat.use_nodes=True
    shader=mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value=mat.diffuse_color
    shader.inputs["Roughness"].default_value=.64
    return mat


def setup():
    OUT.mkdir(exist_ok=True,parents=True)
    scene=bpy.context.scene
    scene.render.engine="CYCLES"
    scene.cycles.samples=12
    scene.cycles.use_denoising=True
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG'
    scene.world=bpy.data.worlds.new("Slate")
    scene.world.color=(.065,.092,.14)
    for pos,w,size,tint in [((-1.55,-2.2,3.1),155,1.55,(1,.89,.78)),
                            ((1.1,1.2,2.4),136,1.1,(.72,.84,1)),
                            ((1.5,-2,1.8),48,1.8,(.74,.85,1))]:
        bpy.ops.object.light_add(type="AREA",location=pos)
        lamp=bpy.context.object
        lamp.rotation_euler=(Vector((0,0,1.24))-lamp.location).to_track_quat('-Z','Y').to_euler()
        lamp.data.energy=w
        lamp.data.size=size
        lamp.data.color=tint
    bpy.ops.object.camera_add()
    cam=scene.camera=bpy.context.object
    cam.data.type="ORTHO"
    return scene


def render(scene,name,angle,center,span,width,height):
    cam=scene.camera
    focus=Vector(center)
    cam.location=focus+Vector((sin(angle),-cos(angle),0))*4
    cam.rotation_euler=(focus-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=span
    scene.render.resolution_x=width
    scene.render.resolution_y=height
    scene.render.filepath=str(OUT/(name+".png"))
    bpy.ops.render.render(write_still=True)
