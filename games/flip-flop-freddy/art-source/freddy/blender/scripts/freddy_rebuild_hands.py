import argparse
import math
import sys
from pathlib import Path

import bpy
import bmesh


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", required=True)
    parser.add_argument("--review-dir", required=True)
    return parser.parse_args(argv)


def remove_rejected_hand_region(obj):
    mesh = obj.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    # The source is one connected surface. Restrict removal to the terminal
    # hand volume below each wrist; do not cut into the forearms or torso.
    rejected = [
        vertex
        for vertex in bm.verts
        if abs(vertex.co.x) > 0.275 and 0.585 < vertex.co.z < 0.955
    ]
    if not rejected:
        raise RuntimeError("No hand-region vertices found; refusing an unsafe rebuild.")
    bmesh.ops.delete(bm, geom=rejected, context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    return len(rejected)


def skin_material(body):
    material = body.data.materials.get("Freddy_Skin")
    if material is not None:
        return material
    material = bpy.data.materials.new("Freddy_Skin_CorrectedHands")
    material.diffuse_color = (0.78, 0.39, 0.16, 1.0)
    return material


def add_mitten(side, sign, material, rig):
    # One palm/finger mass mirrors the compact rounded hand in the approved
    # turnaround. A single thumb adds the only necessary finger separation.
    bpy.ops.mesh.primitive_uv_sphere_add(
        segments=24,
        ring_count=12,
        location=(0.372 * sign, -0.010, 0.785),
    )
    palm = bpy.context.active_object
    palm.name = f"Freddy_{side}_Hand_Corrected"
    palm.scale = (0.061, 0.046, 0.120)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    palm.data.materials.append(material)
    for polygon in palm.data.polygons:
        polygon.use_smooth = True

    bpy.ops.mesh.primitive_uv_sphere_add(
        segments=20,
        ring_count=10,
        location=(0.327 * sign, -0.026, 0.805),
        rotation=(0.0, math.radians(28) * sign, math.radians(8) * sign),
    )
    thumb = bpy.context.active_object
    thumb.name = f"Freddy_{side}_Thumb_Corrected"
    thumb.scale = (0.026, 0.030, 0.066)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    thumb.data.materials.append(material)
    for polygon in thumb.data.polygons:
        polygon.use_smooth = True

    # Parent rigid hand pieces to the matching hand bone for dependable game
    # animation while retaining separate, easily editable modeling objects.
    for piece in (palm, thumb):
        piece.parent = rig
        piece.parent_type = "BONE"
        piece.parent_bone = f"{side}Hand"
        piece.matrix_parent_inverse = rig.matrix_world.inverted()
    return palm, thumb


def look_at(obj, target):
    from mathutils import Vector
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def render_reviews(review_dir):
    scene = bpy.context.scene
    camera = scene.camera
    if camera is None:
        data = bpy.data.cameras.new("Freddy_Correction_Camera")
        camera = bpy.data.objects.new("Freddy_Correction_Camera", data)
        scene.collection.objects.link(camera)
        scene.camera = camera
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = 2.35
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 640
    scene.render.resolution_y = 900
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.frame_set(1)
    review_dir.mkdir(parents=True, exist_ok=True)
    views = {
        "front": (0.0, -4.5, 1.05),
        "three-quarter": (3.2, -3.2, 1.05),
        "side": (4.5, 0.0, 1.05),
        "back": (0.0, 4.5, 1.05),
    }
    for name, location in views.items():
        camera.location = location
        look_at(camera, (0.0, 0.0, 1.0))
        scene.render.filepath = str(review_dir / f"freddy_corrected_{name}.png")
        bpy.ops.render.render(write_still=True)


def main():
    args = parse_args()
    output = Path(args.output).resolve()
    review_dir = Path(args.review_dir).resolve()
    body = bpy.data.objects.get("Freddy")
    rig = bpy.data.objects.get("Freddy_Rig")
    if body is None or rig is None:
        raise RuntimeError("Expected preserved Freddy mesh and rig were not found.")

    removed = remove_rejected_hand_region(body)
    material = skin_material(body)
    add_mitten("Left", 1, material, rig)
    add_mitten("Right", -1, material, rig)

    bpy.context.scene["hand_correction"] = "Turnaround-guided compact mitten hands; individual procedural fingers prohibited"
    bpy.context.scene["removed_hand_vertices"] = removed
    render_reviews(review_dir)
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(output))
    print(f"FREDDY_HAND_REVIEW_READY:{output}")
    print(f"REMOVED_HAND_VERTICES:{removed}")


if __name__ == "__main__":
    main()
