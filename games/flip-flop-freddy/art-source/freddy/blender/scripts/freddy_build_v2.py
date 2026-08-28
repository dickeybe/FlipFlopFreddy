import argparse
import importlib.util
import json
import sys
from pathlib import Path

import bpy


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", required=True)
    parser.add_argument("--output-dir", required=True)
    parser.add_argument("--target-triangles", type=int, default=80000)
    return parser.parse_args(argv)


def load_foundation():
    path = Path(__file__).with_name("freddy_build_rigged.py")
    spec = importlib.util.spec_from_file_location("freddy_rig_foundation", path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def optimize_mesh(obj, target_triangles):
    source_triangles = sum(max(0, len(face.vertices) - 2) for face in obj.data.polygons)
    if source_triangles <= target_triangles:
        return source_triangles, source_triangles
    modifier = obj.modifiers.new("Freddy Game Optimization", "DECIMATE")
    modifier.decimate_type = "COLLAPSE"
    modifier.ratio = target_triangles / source_triangles
    modifier.use_collapse_triangulate = True
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.modifier_apply(modifier=modifier.name)
    result = sum(max(0, len(face.vertices) - 2) for face in obj.data.polygons)
    return source_triangles, result


def main():
    args = parse_args()
    foundation = load_foundation()
    input_path = Path(args.input).resolve()
    output_dir = Path(args.output_dir).resolve()
    output_dir.mkdir(parents=True, exist_ok=True)

    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(input_path))
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError("No mesh imported from the approved V2 source.")
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    freddy = bpy.context.active_object
    freddy.name = "Freddy"

    foundation.normalize_mesh(freddy)
    source_triangles, optimized_triangles = optimize_mesh(freddy, args.target_triangles)
    cleanup_before, cleanup_after = foundation.clean_mesh(freddy)
    foundation.assign_materials(freddy)
    rig = foundation.create_rig()
    foundation.bind_weights(freddy, rig)
    actions = foundation.create_animations(rig)
    foundation.setup_render(freddy, rig, output_dir, actions)

    rig.animation_data.action = actions[0]
    bpy.context.scene.frame_set(1)
    blend_path = output_dir / "Freddy_V2_Rigged.blend"
    bpy.ops.wm.save_as_mainfile(filepath=str(blend_path))

    bpy.ops.object.select_all(action="DESELECT")
    freddy.select_set(True)
    rig.select_set(True)
    bpy.context.view_layer.objects.active = rig
    fbx_path = output_dir / "Freddy_V2_Rigged.fbx"
    bpy.ops.export_scene.fbx(
        filepath=str(fbx_path),
        use_selection=True,
        object_types={"ARMATURE", "MESH"},
        use_mesh_modifiers=True,
        add_leaf_bones=False,
        primary_bone_axis="Y",
        secondary_bone_axis="X",
        axis_forward="-Z",
        axis_up="Y",
        bake_anim=True,
        bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0.0,
    )

    report = {
        "source": str(input_path),
        "source_triangles": source_triangles,
        "optimized_triangles": optimized_triangles,
        "cleanup_before": cleanup_before,
        "cleanup_after": cleanup_after,
        "bones": len(rig.data.bones),
        "actions": [action.name for action in actions],
        "materials": [material.name for material in freddy.data.materials],
        "known_review_items": [
            "Confirm individual finger readability after material and animation review",
            "Inspect shallow center artifact on back of shorts",
            "Region colors are provisional placeholders, not final image-derived textures",
        ],
        "cost_usd": 0,
        "fbx": str(fbx_path),
        "blend": str(blend_path),
    }
    (output_dir / "freddy_v2_build_report.json").write_text(
        json.dumps(report, indent=2), encoding="utf-8"
    )
    print("FREDDY_V2_RIGGED_PREVIEW_READY")
    print(json.dumps(report, sort_keys=True))


if __name__ == "__main__":
    main()
