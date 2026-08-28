import argparse
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", required=True)
    parser.add_argument("--review-dir", required=True)
    return parser.parse_args(argv)


def material(name, color, roughness=0.75):
    result = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    result.diffuse_color = (*color, 1.0)
    result.use_nodes = True
    bsdf = result.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    return result


def add_thumb(side, sign, skin):
    bpy.ops.mesh.primitive_uv_sphere_add(
        segments=24,
        ring_count=12,
        location=(0.326 * sign, -0.030, 0.805),
        rotation=(0.0, math.radians(30) * sign, math.radians(10) * sign),
    )
    thumb = bpy.context.active_object
    thumb.name = f"Freddy_{side}_Thumb_Definition"
    thumb.scale = (0.023, 0.025, 0.058)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    thumb.data.materials.append(skin)
    for polygon in thumb.data.polygons:
        polygon.use_smooth = True
    return thumb


def add_finger_seam(side, sign, x_offset, seam_material):
    curve_data = bpy.data.curves.new(f"Freddy_{side}_FingerSeam", "CURVE")
    curve_data.dimensions = "3D"
    curve_data.bevel_depth = 0.0022
    curve_data.bevel_resolution = 2
    curve_data.materials.append(seam_material)
    spline = curve_data.splines.new("BEZIER")
    spline.bezier_points.add(1)
    x = (0.372 + x_offset) * sign
    points = ((x, -0.052, 0.758), (x - 0.003 * sign, -0.050, 0.716))
    for point, coordinate in zip(spline.bezier_points, points):
        point.co = coordinate
        point.handle_left_type = "AUTO"
        point.handle_right_type = "AUTO"
    seam = bpy.data.objects.new(f"Freddy_{side}_FingerSeam_{x_offset:+.3f}", curve_data)
    bpy.context.scene.collection.objects.link(seam)
    return seam


def look_at(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def render_reviews(review_dir):
    scene = bpy.context.scene
    camera = scene.camera
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = 0.82
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 720
    scene.render.resolution_y = 960
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.frame_set(1)
    review_dir.mkdir(parents=True, exist_ok=True)
    target = (0.0, 0.0, 0.79)
    views = {
        "front": (0.0, -4.5, target[2]),
        "three-quarter": (3.2, -3.2, target[2]),
        "side": (4.5, 0.0, target[2]),
        "back": (0.0, 4.5, target[2]),
    }
    for name, location in views.items():
        camera.location = location
        look_at(camera, target)
        scene.render.filepath = str(review_dir / f"freddy_defined_hands_{name}.png")
        bpy.ops.render.render(write_still=True)


def main():
    args = parse_args()
    output = Path(args.output).resolve()
    review_dir = Path(args.review_dir).resolve()
    body = bpy.data.objects.get("Freddy")
    if body is None:
        raise RuntimeError("Connected Freddy body was not found.")
    skin = body.data.materials.get("Freddy_Skin") or material("Freddy_Skin_Detail", (0.78, 0.39, 0.16))
    seam_material = material("Freddy_Finger_Crease", (0.24, 0.095, 0.045), 0.9)
    for side, sign in (("Left", 1), ("Right", -1)):
        add_thumb(side, sign, skin)
        for offset in (-0.026, 0.0, 0.026):
            add_finger_seam(side, sign, offset, seam_material)
    bpy.context.scene["hand_detail_pass"] = "Connected hand plus turnaround-guided thumb and three subtle finger creases"
    render_reviews(review_dir)
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(output))
    print(f"FREDDY_HAND_DETAIL_REVIEW_READY:{output}")


if __name__ == "__main__":
    main()
