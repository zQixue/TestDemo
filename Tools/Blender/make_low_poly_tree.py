import bpy
import math
import random
import os
from mathutils import Vector, Matrix

OUT_FBX = r"F:\Project\OtherProject\TestDemo\Assets\Model\BlenderTree\LowPolyTree.fbx"
OUT_BLEND = r"F:\Project\OtherProject\TestDemo\Tools\Blender\Output\LowPolyTree.blend"
OUT_PREVIEW = r"F:\Project\OtherProject\TestDemo\Tools\Blender\Output\LowPolyTree_preview.png"

os.makedirs(os.path.dirname(OUT_BLEND), exist_ok=True)
os.makedirs(os.path.dirname(OUT_FBX), exist_ok=True)
os.makedirs(os.path.dirname(OUT_PREVIEW), exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(2017)

def clean_names():
    for block_list in (bpy.data.meshes, bpy.data.materials, bpy.data.objects):
        for block in block_list:
            if block.users == 0:
                block_list.remove(block)

def new_material(name, color, roughness):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = None
    for node in mat.node_tree.nodes:
        if node.type == "BSDF_PRINCIPLED":
            bsdf = node
            break
    if bsdf is None:
        raise RuntimeError("Principled BSDF node not found")
    bsdf.inputs["Base Color"].default_value = (color[0], color[1], color[2], 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = 0.0
    return mat

def primitive(name, material, radius_top=None, **kwargs):
    bpy.ops.mesh.primitive_cylinder_add(**kwargs)
    obj = bpy.context.active_object
    obj.name = name
    obj.data.name = name
    obj.data.materials.append(material)
    if radius_top is not None and "depth" in kwargs and "radius" in kwargs:
        half = kwargs["depth"] * 0.5
        for vertex in obj.data.vertices:
            factor = (vertex.co.z + half) / kwargs["depth"]
            radial = kwargs["radius"] + (radius_top - kwargs["radius"]) * factor
            vertex.co.x *= radial / kwargs["radius"]
            vertex.co.y *= radial / kwargs["radius"]
    return obj

def icosphere(name, material, location, radius, subdivisions=1, jitter=0.16):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=radius, location=location)
    obj = bpy.context.active_object
    obj.name = name
    obj.data.name = name
    obj.data.materials.append(material)

    # Jitter vertices slightly while keeping the silhouette readable.
    for vertex in obj.data.vertices:
        direction = vertex.co.normalized()
        direction += Vector((random.uniform(-jitter, jitter), random.uniform(-jitter, jitter), random.uniform(-jitter, jitter)))
        vertex.co = direction.normalized() * radius * random.uniform(0.78, 1.16)
    obj.data.validate(verbose=False)
    return obj

def branch(start, direction, length, radius_root, radius_tip, material):
    rot = direction.to_track_quat("Z", "Y").to_euler()
    location = start + direction * (length * 0.5)
    return primitive(
        name="Branch",
        material=material,
        vertices=6,
        radius=radius_root,
        radius_top=radius_tip,
        depth=length,
        location=location,
        rotation=rot,
    )

bark = new_material("TreeBark", (0.252, 0.147, 0.086), 0.82)
leaf = new_material("TreeLeaves", (0.160, 0.430, 0.136), 0.68)

objects = []

# Trunk and root flare.
trunk = primitive(
    name="Trunk",
    material=bark,
    vertices=8,
    radius=0.13,
    radius_top=0.27,
    depth=3.15,
    location=(0.0, 0.0, 1.575),
    rotation=(0.0, 0.0, math.radians(4.0)),
)
objects.append(trunk)

root_flare = primitive(
    name="RootFlare",
    material=bark,
    vertices=8,
    radius=0.30,
    radius_top=0.42,
    depth=0.22,
    location=(0.0, 0.0, 0.11),
    rotation=(0.0, 0.0, math.radians(13.0)),
)
objects.append(root_flare)

# Main branches, arranged asymmetrically for a natural stylized silhouette.
branch_data = [
    ((0.02, 0.03, 2.55), Vector((-0.70, 0.22, 0.74)), 1.32, 0.085),
    ((0.01, -0.02, 2.25), Vector((0.52, 0.50, 0.86)), 1.24, 0.080),
    ((0.00, 0.01, 2.90), Vector((0.24, -0.74, 0.83)), 1.38, 0.075),
    ((-0.01, 0.02, 1.90), Vector((-0.38, -0.38, 0.76)), 1.15, 0.072),
    ((0.00, 0.00, 3.15), Vector((0.08, 0.05, 1.00)), 1.45, 0.070),
]
leaf_targets = []
for index, data in enumerate(branch_data):
    start, direction, length, radius = data
    start = Vector(start)
    normalized = direction.normalized()
    obj = branch(start, normalized, length, radius, max(0.028, radius * 0.38), bark)
    objects.append(obj)
    leaf_targets.append(start + normalized * length)

# Leaf clusters. Several ico spheres per branch read better in low-poly scenes.
leaf_index = 0
for target in leaf_targets:
    offsets = [(0.0, 0.0, 0.0), (0.25, -0.12, 0.18), (-0.21, 0.23, 0.15), (0.05, 0.10, -0.20)]
    for offset_index, offset in enumerate(offsets):
        radius = random.uniform(0.42, 0.68)
        scale = Vector((random.uniform(0.92, 1.20), random.uniform(0.82, 1.05), random.uniform(0.74, 0.94)))
        obj = icosphere(
            name="LeafCluster_%02d" % leaf_index,
            material=leaf,
            location=target + Vector(offset),
            radius=radius,
            subdivisions=1,
            jitter=0.14,
        )
        obj.scale = scale
        objects.append(obj)
        leaf_index += 1

# Add a crown cluster on top for balance.
for offset in [(0.0, 0.0, 0.15), (0.28, 0.10, -0.05), (-0.22, -0.18, 0.02)]:
    obj = icosphere(
        name="LeafCluster_Crown_%02d" % leaf_index,
        material=leaf,
        location=Vector((0.0, 0.0, 3.55)) + Vector(offset),
        radius=random.uniform(0.60, 0.84),
        subdivisions=1,
        jitter=0.15,
    )
    objects.append(obj)
    leaf_index += 1

# Join into a single Unity-friendly mesh.
bpy.ops.object.select_all(action="DESELECT")
for obj in objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = objects[0]
bpy.ops.object.join()
tree = bpy.context.active_object
tree.name = "LowPolyTree"
tree.data.name = "LowPolyTree"

# Keep facets crisp for the stylized look and clean normals for export.
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.normals_make_consistent(inside=False)
bpy.ops.object.mode_set(mode="OBJECT")
bpy.ops.object.shade_flat()
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

scene = bpy.context.scene
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.light = "STUDIO"
scene.display.shading.color_type = "MATERIAL"
scene.render.resolution_x = 800
scene.render.resolution_y = 1000
scene.render.image_settings.file_format = "PNG"
scene.render.filepath = OUT_PREVIEW

# Add a simple studio camera/light for the preview image.
camera_data = bpy.data.cameras.new("TreePreviewCamera")
camera_data.lens = 42.0
camera = bpy.data.objects.new("TreePreviewCamera", camera_data)
scene.collection.objects.link(camera)
camera_location = Vector((5.0, -6.0, 3.6))
camera.location = camera_location
look_direction = (Vector((0.0, 0.0, 1.8)) - camera_location).normalized()
camera.rotation_euler = look_direction.to_track_quat("-Z", "Y").to_euler()
scene.camera = camera

light_data = bpy.data.lights.new("TreePreviewSun", type="SUN")
light_data.energy = 3.5
light = bpy.data.objects.new("TreePreviewSun", light_data)
scene.collection.objects.link(light)
light.rotation_euler = Vector((-0.4, -0.6, -0.8)).to_track_quat("-Z", "Y").to_euler()

bpy.ops.render.render(write_still=True)

bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND)

# Unity's FBX importer handles this axis convention cleanly.
bpy.ops.export_scene.fbx(
    filepath=OUT_FBX,
    use_selection=True,
    object_types={"MESH"},
    use_mesh_modifiers=True,
    mesh_smooth_type="OFF",
    add_leaf_bones=False,
    axis_forward="-Z",
    axis_up="Y",
    global_scale=1.0,
    apply_unit_scale=True,
    path_mode="RELATIVE",
)

print("TREE_EXPORT_OK " + OUT_FBX)
print("TREE_POLYGONS " + str(len(tree.data.polygons)))
print("TREE_MATERIALS " + str(len(tree.data.materials)))
