import argparse
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Vector


def arguments():
    values = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--body", required=True)
    parser.add_argument("--hands", required=True)
    parser.add_argument("--output", required=True)
    return parser.parse_args(values)


def look_at(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def normalize_body(obj):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    corners = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    low = Vector(tuple(min(v[i] for v in corners) for i in range(3)))
    high = Vector(tuple(max(v[i] for v in corners) for i in range(3)))
    scale = 2.0 / (high.z - low.z)
    obj.scale = (scale,) * 3
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    corners = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    low = Vector(tuple(min(v[i] for v in corners) for i in range(3)))
    high = Vector(tuple(max(v[i] for v in corners) for i in range(3)))
    center = (low + high) * 0.5
    obj.location -= Vector((center.x, center.y, low.z))
    bpy.ops.object.transform_apply(location=True, rotation=False, scale=False)


def remove_generated_hands(obj):
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    selected = [
        vertex for vertex in bm.verts
        if abs(vertex.co.x) > 0.31 and 0.62 < vertex.co.z < 0.94
    ]
    bmesh.ops.delete(bm, geom=selected, context="VERTS")
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()
    return len(selected)


def append_source_hand(blend_file):
    directory = str(Path(blend_file).resolve()) + "\\Object\\"
    bpy.ops.wm.append(directory=directory, filename="Hand.R")
    source = bpy.context.active_object
    mesh = source.data.copy()
    for candidate in list(bpy.context.scene.objects):
        if candidate != source and candidate.name.startswith("Hand_Right"):
            bpy.data.objects.remove(candidate, do_unlink=True)
    bpy.data.objects.remove(source, do_unlink=True)
    return mesh


def create_hand(mesh, name, x, mirror):
    hand = bpy.data.objects.new(name, mesh.copy())
    bpy.context.scene.collection.objects.link(hand)
    hand.rotation_euler = (math.radians(90), 0, 0)
    hand.scale = ((-0.34 if mirror else 0.34), 0.20, 0.32)
    hand.location = (x, -0.004, 0.875)
    bpy.context.view_layer.objects.active = hand
    hand.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    for polygon in hand.data.polygons:
        polygon.use_smooth = True
    return hand


def material(name, color):
    item = bpy.data.materials.new(name)
    item.diffuse_color = (*color, 1.0)
    item.roughness = 0.7
    return item


def configure_scene(output_dir):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 768
    scene.render.resolution_y = 1024
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.world = bpy.data.worlds.new("HandFitWorld")
    scene.world.color = (0.025, 0.03, 0.04)

    bpy.ops.mesh.primitive_plane_add(size=12, location=(0, 0, -0.012))
    ground = bpy.context.active_object
    ground.data.materials.append(material("Ground", (0.10, 0.12, 0.15)))

    for location, energy, size in [((-3.5, -4, 5), 1100, 3), ((4, -1, 3.5), 850, 2.5), ((0, 4, 4.5), 1000, 2.5)]:
        data = bpy.data.lights.new("HandFitLight", "AREA")
        data.energy = energy
        data.shape = "DISK"
        data.size = size
        light = bpy.data.objects.new("HandFitLight", data)
        scene.collection.objects.link(light)
        light.location = location
        look_at(light, (0, 0, 1))

    camera_data = bpy.data.cameras.new("HandFitCamera")
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = 2.35
    camera = bpy.data.objects.new("HandFitCamera", camera_data)
    scene.collection.objects.link(camera)
    scene.camera = camera

    views = {
        "front": ((0, -4.5, 1.1), (0, 0, 1.0)),
        "three_quarter": ((3.3, -3.3, 1.35), (0, 0, 1.0)),
        "side": ((4.5, 0, 1.1), (0, 0, 1.0)),
        "back": ((0, 4.5, 1.1), (0, 0, 1.0)),
    }
    for name, (location, target) in views.items():
        camera.location = location
        look_at(camera, target)
        scene.render.filepath = str(output_dir / f"freddy_hand_fit_{name}.png")
        bpy.ops.render.render(write_still=True)

    camera.data.ortho_scale = 0.78
    for name, location, target in (
        ("left_close", (1.4, -2.8, 0.82), (0.40, 0, 0.76)),
        ("right_close", (-1.4, -2.8, 0.82), (-0.40, 0, 0.76)),
    ):
        camera.location = location
        look_at(camera, target)
        scene.render.filepath = str(output_dir / f"freddy_hand_fit_{name}.png")
        bpy.ops.render.render(write_still=True)


def main():
    args = arguments()
    output = Path(args.output).resolve()
    output.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(Path(args.body).resolve()))
    body_parts = [obj for obj in bpy.context.scene.objects if obj.type == "MESH" and len(obj.data.vertices) > 1000]
    if not body_parts:
        raise RuntimeError("Freddy body mesh was not found")
    bpy.ops.object.select_all(action="DESELECT")
    for part in body_parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = body_parts[0]
    if len(body_parts) > 1:
        bpy.ops.object.join()
    body = bpy.context.active_object
    body.name = "Freddy_HandFit_Body"
    normalize_body(body)
    removed = remove_generated_hands(body)

    hand_mesh = append_source_hand(args.hands)
    left = create_hand(hand_mesh, "Freddy_LeftHand_Fitted", 0.385, False)
    right = create_hand(hand_mesh, "Freddy_RightHand_Fitted", -0.385, True)
    review = material("ReviewWhite", (0.78, 0.78, 0.78))
    for obj in (body, left, right):
        obj.data.materials.clear()
        obj.data.materials.append(review)

    configure_scene(output)
    bpy.ops.wm.save_as_mainfile(filepath=str(output / "Freddy_CC0_HandFit_Review.blend"))
    print(f"HAND_FIT_REVIEW={output}")
    print(f"REMOVED_BODY_VERTICES={removed}")


main()
