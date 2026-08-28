import argparse
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Vector


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", required=True)
    parser.add_argument("--review-dir", required=True)
    return parser.parse_args(argv)


def smooth_attached_hands(body):
    mesh = body.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    # Keep the original connected topology. Only relax the visibly noisy lower
    # hand volume, with a narrow transition band at each wrist.
    hand_vertices = [
        vertex
        for vertex in bm.verts
        if abs(vertex.co.x) > 0.285 and 0.60 < vertex.co.z < 0.94
    ]
    if not hand_vertices:
        raise RuntimeError("No attached hand vertices found; refusing to modify the mesh.")
    for _ in range(4):
        bmesh.ops.smooth_vert(
            bm,
            verts=hand_vertices,
            factor=0.12,
            use_axis_x=True,
            use_axis_y=True,
            use_axis_z=True,
        )
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    return len(hand_vertices)


def look_at(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def render_set(scene, camera, review_dir, suffix, target, ortho_scale):
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = ortho_scale
    views = {
        "front": (0.0, -4.5, target[2]),
        "three-quarter": (3.2, -3.2, target[2]),
        "side": (4.5, 0.0, target[2]),
        "back": (0.0, 4.5, target[2]),
    }
    for name, location in views.items():
        camera.location = location
        look_at(camera, target)
        scene.render.filepath = str(review_dir / f"freddy_attached_{suffix}_{name}.png")
        bpy.ops.render.render(write_still=True)


def render_reviews(review_dir):
    scene = bpy.context.scene
    camera = scene.camera
    if camera is None:
        data = bpy.data.cameras.new("Freddy_AttachedHands_Camera")
        camera = bpy.data.objects.new("Freddy_AttachedHands_Camera", data)
        scene.collection.objects.link(camera)
        scene.camera = camera
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 720
    scene.render.resolution_y = 960
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.frame_set(1)
    review_dir.mkdir(parents=True, exist_ok=True)
    render_set(scene, camera, review_dir, "full", (0.0, 0.0, 1.0), 2.25)
    render_set(scene, camera, review_dir, "hands", (0.0, 0.0, 0.79), 0.82)


def main():
    args = parse_args()
    output = Path(args.output).resolve()
    review_dir = Path(args.review_dir).resolve()
    body = bpy.data.objects.get("Freddy")
    if body is None:
        raise RuntimeError("Preserved Freddy mesh was not found.")
    count = smooth_attached_hands(body)
    bpy.context.scene["hand_correction"] = "Original connected hand topology gently smoothed in place"
    bpy.context.scene["smoothed_hand_vertices"] = count
    render_reviews(review_dir)
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(output))
    print(f"FREDDY_ATTACHED_HAND_REVIEW_READY:{output}")
    print(f"SMOOTHED_HAND_VERTICES:{count}")


if __name__ == "__main__":
    main()
