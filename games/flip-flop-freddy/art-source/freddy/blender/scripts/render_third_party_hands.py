import bpy
import math
import os
from mathutils import Vector


OUTPUT_DIR = os.path.join(
    os.path.dirname(bpy.data.filepath),
    "review-renders",
)


def world_corners(obj):
    return [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]


def frame_object(camera, obj, direction):
    corners = world_corners(obj)
    center = sum(corners, Vector()) / len(corners)
    spans = [
        max(c[i] for c in corners) - min(c[i] for c in corners)
        for i in range(3)
    ]
    extent = max(spans)
    camera.location = center + Vector(direction).normalized() * max(extent * 3.0, 1.0)
    camera.rotation_euler = (center - camera.location).to_track_quat("-Z", "Y").to_euler()
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = max(extent * 1.25, 0.1)


def render_hand(obj, label):
    for candidate in bpy.context.scene.objects:
        candidate.hide_render = candidate != obj and candidate.type in {"MESH", "ARMATURE"}

    views = {
        "x_positive": (1, 0, 0),
        "x_negative": (-1, 0, 0),
        "y_positive": (0, 1, 0),
        "y_negative": (0, -1, 0),
        "z_positive": (0, 0, 1),
        "z_negative": (0, 0, -1),
    }
    camera = bpy.context.scene.camera
    for view_name, direction in views.items():
        frame_object(camera, obj, direction)
        bpy.context.scene.render.filepath = os.path.join(
            OUTPUT_DIR, f"{label}_{view_name}.png"
        )
        bpy.ops.render.render(write_still=True)


os.makedirs(OUTPUT_DIR, exist_ok=True)
scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE_NEXT"
scene.render.resolution_x = 640
scene.render.resolution_y = 640
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world.color = (0.035, 0.035, 0.035)

for obj in list(scene.objects):
    if obj.type in {"LIGHT", "CAMERA"}:
        bpy.data.objects.remove(obj, do_unlink=True)

camera_data = bpy.data.cameras.new("ReviewCamera")
camera = bpy.data.objects.new("ReviewCamera", camera_data)
scene.collection.objects.link(camera)
scene.camera = camera

key_data = bpy.data.lights.new("Key", type="AREA")
key_data.energy = 1200
key_data.shape = "DISK"
key_data.size = 5
key = bpy.data.objects.new("Key", key_data)
scene.collection.objects.link(key)
key.location = (4, -4, 6)

fill_data = bpy.data.lights.new("Fill", type="AREA")
fill_data.energy = 700
fill_data.size = 4
fill = bpy.data.objects.new("Fill", fill_data)
scene.collection.objects.link(fill)
fill.location = (-4, 2, 3)

material = bpy.data.materials.new("ReviewWhite")
material.diffuse_color = (0.8, 0.8, 0.8, 1.0)
material.roughness = 0.65

for hand_name, label in (("Hand.L", "left"), ("Hand.R", "right")):
    hand = bpy.data.objects[hand_name]
    hand.data.materials.clear()
    hand.data.materials.append(material)
    render_hand(hand, label)

print(f"HAND_RENDERS={OUTPUT_DIR}")
