import bpy
import math
import random
import os
from mathutils import Vector, Matrix, Euler

OUT_FBX = r"F:\Project\OtherProject\TestDemo\Assets\Model\BlenderTree\HighPolyTree.fbx"
OUT_BLEND = r"F:\Project\OtherProject\TestDemo\Tools\Blender\Output\HighPolyTree.blend"
OUT_PREVIEW = r"F:\Project\OtherProject\TestDemo\Tools\Blender\Output\HighPolyTree_preview.png"
BARK_TEXTURE = r"F:\Project\OtherProject\TestDemo\Assets\Textures\BlenderTree\TreeBark_High_2K.png"
LEAF_TEXTURE = r"F:\Project\OtherProject\TestDemo\Assets\Textures\BlenderTree\TreeLeaf_High_2K.png"

for path in [OUT_FBX, OUT_BLEND, OUT_PREVIEW]:
    folder = os.path.dirname(path)
    os.makedirs(folder, exist_ok=True)

random.seed(2026)
bpy.ops.wm.read_factory_settings(use_empty=True)

# Clean orphan data from the empty startup template.
for collection in (bpy.data.meshes, bpy.data.materials, bpy.data.images, bpy.data.objects):
    for block in list(collection):
        if block.users == 0:
            collection.remove(block)

def make_material(name, base_color, roughness, texture_path=None, use_alpha=False):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    bsdf = next(node for node in nodes if node.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = (base_color[0], base_color[1], base_color[2], 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = 0.0
    if texture_path:
        image = bpy.data.images.load(texture_path, check_existing=True)
        texture = nodes.new("ShaderNodeTexImage")
        texture.image = image
        texture.interpolation = "Cubic"
        texture.extension = "EXTEND"
        links.new(texture.outputs["Color"], bsdf.inputs["Base Color"])
        if use_alpha:
            links.new(texture.outputs["Alpha"], bsdf.inputs["Alpha"])
            material.blend_method = "CLIP"

    return material

def cylinder(name, material, start, direction, length, radius_root, radius_tip, radial_segments):
    rot = direction.to_track_quat("Z", "Y").to_euler()
    location = start + direction * (length * 0.5)
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=radial_segments,
        radius=radius_root,
        depth=length,
        location=location,
        rotation=rot,
    )
    obj = bpy.context.active_object
    obj.name = name
    obj.data.name = name
    obj.data.materials.append(material)

    # Blender 5.3 exposes one radius; taper it manually from base to tip.
    half = length * 0.5
    for vertex in obj.data.vertices:
        factor = (vertex.co.z + half) / length
        factor = min(1.0, max(0.0, factor))
        radial = radius_root + (radius_tip - radius_root) * factor
        vertex.co.x *= radial / radius_root
        vertex.co.y *= radial / radius_root

    obj.data.validate(verbose=False)
    return obj

def leaf_card(name, material, location, direction, size):
    rot = direction.to_track_quat("Z", "Y").to_euler()
    random_rotation = Euler((random.uniform(-0.35, 0.35), random.uniform(-0.35, 0.35), random.uniform(-math.pi, math.pi)))
    rot = (rot.to_matrix() @ random_rotation.to_matrix()).to_euler()
    bpy.ops.mesh.primitive_plane_add(size=1.0, location=location, rotation=rot)
    obj = bpy.context.active_object
    obj.name = name
    obj.data.name = name
    obj.scale = (size * random.uniform(0.48, 0.72), size * random.uniform(0.92, 1.38), 1.0)
    obj.data.materials.append(material)
    return obj

def join_objects(objects, active_index=0):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[active_index]
    bpy.ops.object.join()
    return bpy.context.active_object

bark_material = make_material("TreeBarkHigh", (0.24, 0.15, 0.09), 0.78, BARK_TEXTURE, False)
leaf_material = make_material("TreeLeavesHigh", (0.22, 0.45, 0.20), 0.68, LEAF_TEXTURE, True)

# Recursive skeleton. Iterative queue keeps poly count predictable.
branch_material_objects = []
leaf_objects = []
outer_segments = []

queue = [{
    "start": Vector((0.0, 0.0, 0.05)),
    "direction": Vector((0.015, -0.020, 1.0)).normalized(),
    "length": 3.45,
    "radius": 0.31,
    "level": 0,
}]
branch_number = 0
leaf_number = 0

radial_by_level = [36, 26, 20, 16, 14, 12]
while queue:
    spec = queue.pop(0)
    start = spec["start"]
    direction = spec["direction"].normalized()
    length = spec["length"]
    radius = spec["radius"]
    level = spec["level"]
    segments = radial_by_level[min(level, len(radial_by_level) - 1)]

    branch_number += 1
    branch = cylinder(
        "HighBranch_%03d" % branch_number,
        bark_material,
        start,
        direction,
        length,
        radius,
        max(0.016, radius * 0.52),
        segments,
    )
    branch_material_objects.append(branch)

    tip = start + direction * length
    if level >= 2:
        outer_segments.append((start, tip, direction, level))

    child_count = 0
    if level == 0:
        child_count = 5
    elif level == 1:
        child_count = 4
    elif level == 2:
        child_count = 3
    elif level == 3:
        child_count = 2
    elif level == 4:
        child_count = 1

    if level < 5:
        for child_index in range(child_count):
            # Spread child directions around the parent while preserving an upward bias.
            axis = Vector((random.uniform(-1, 1), random.uniform(-1, 1), random.uniform(-1, 1)))
            if axis.length < 0.05:
                axis = Vector((0, 0, 1))
            axis.normalize()
            angle = random.uniform(math.radians(20), math.radians(45) + level * math.radians(2))
            child_direction = direction.copy()
            child_direction.rotate(Euler(axis * angle))
            child_direction.z += random.uniform(0.05, 0.22)
            child_direction.normalize()

            # Some children grow from the middle of long parent branches.
            growth = random.uniform(0.62, 1.0) if level > 0 else random.uniform(0.50, 1.0)
            child_start = start + direction * (length * growth)
            queue.append({
                "start": child_start,
                "direction": child_direction,
                "length": length * random.uniform(0.65, 0.80),
                "radius": max(0.028, radius * random.uniform(0.48, 0.65)),
                "level": level + 1,
            })

branches = join_objects(branch_material_objects)

# Organic high-poly surface: subdividing once takes the skeleton to a dense sculpt base.
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.subdivide(number_cuts=1, smoothness=0.82)
bpy.ops.transform.vertex_random(offset=0.018)
bpy.ops.mesh.normals_make_consistent(inside=False)
bpy.ops.object.mode_set(mode="OBJECT")
branches.name = "HighTreeBranches"

# Dense leaf cards concentrated on outer two-thirds of branches.
for segment_index, (start, tip, direction, level) in enumerate(outer_segments):
    density = random.randint(5, 9)
    for card_index in range(density):
        leaf_number += 1
        growth = random.uniform(0.20, 1.0)
        position = start.lerp(tip, growth)
        position += Vector((random.uniform(-0.24, 0.24), random.uniform(-0.24, 0.24), random.uniform(-0.10, 0.24)))
        facing = Vector((random.uniform(-0.8, 0.8), random.uniform(-0.8, 0.8), random.uniform(0.10, 1.0))).normalized()
        size = random.uniform(0.38, 0.75)
        leaf = leaf_card("HighLeaf_%04d" % leaf_number, leaf_material, position, facing, size)
        leaf_objects.append(leaf)

leaves = join_objects(leaf_objects)
leaves.name = "HighTreeLeaves"

# Join to a single FBX root mesh while retaining two material slots.
tree = join_objects([branches, leaves])
tree.name = "HighPolyTree"
tree.data.name = "HighPolyTree"
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.normals_make_consistent(inside=False)
for polygon in tree.data.polygons:
    polygon.use_smooth = True
bpy.ops.object.mode_set(mode="OBJECT")

scene = bpy.context.scene
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.light = "STUDIO"
scene.display.shading.color_type = "MATERIAL"
scene.render.resolution_x = 900
scene.render.resolution_y = 1100
scene.render.image_settings.file_format = "PNG"
scene.render.filepath = OUT_PREVIEW

camera_data = bpy.data.cameras.new("HighTreeCamera")
camera_data.lens = 45
camera = bpy.data.objects.new("HighTreeCamera", camera_data)
scene.collection.objects.link(camera)
camera_location = Vector((5.5, -6.2, 3.4))
camera.location = camera_location
camera.rotation_euler = (Vector((0.0, 0.0, 1.9)) - camera_location).normalized().to_track_quat("-Z", "Y").to_euler()
scene.camera = camera

light_data = bpy.data.lights.new("HighTreeSun", type="SUN")
light_data.energy = 3.2
sun = bpy.data.objects.new("HighTreeSun", light_data)
scene.collection.objects.link(sun)
sun.rotation_euler = Vector((-0.35, -0.65, -0.80)).to_track_quat("-Z", "Y").to_euler()

bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND)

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

print("HIGHTREE_EXPORT_OK " + OUT_FBX)
print("HIGHTREE_VERTICES " + str(len(tree.data.vertices)))
print("HIGHTREE_POLYGONS " + str(len(tree.data.polygons)))
print("HIGHTREE_MATERIALS " + str(len(tree.data.materials)))