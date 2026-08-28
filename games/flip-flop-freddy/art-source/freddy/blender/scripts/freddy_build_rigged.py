import argparse
import json
import math
from pathlib import Path

import bpy
import bmesh
from mathutils import Euler, Vector


def parse_args():
    import sys

    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", required=True)
    parser.add_argument("--output-dir", required=True)
    return parser.parse_args(argv)


def look_at(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def create_material(name, color, metallic=0.0, roughness=0.65):
    material = bpy.data.materials.new(name)
    material.diffuse_color = (*color, 1.0)
    material.use_nodes = True
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return material


def normalize_mesh(obj):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    bounds = [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]
    minimum = Vector((min(v.x for v in bounds), min(v.y for v in bounds), min(v.z for v in bounds)))
    maximum = Vector((max(v.x for v in bounds), max(v.y for v in bounds), max(v.z for v in bounds)))
    scale = 2.0 / (maximum.z - minimum.z)
    obj.scale = (scale, scale, scale)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    bounds = [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]
    minimum = Vector((min(v.x for v in bounds), min(v.y for v in bounds), min(v.z for v in bounds)))
    maximum = Vector((max(v.x for v in bounds), max(v.y for v in bounds), max(v.z for v in bounds)))
    center = (minimum + maximum) * 0.5
    obj.location -= Vector((center.x, center.y, minimum.z))
    bpy.ops.object.transform_apply(location=True, rotation=False, scale=False)


def clean_mesh(obj):
    mesh = obj.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    before = {
        "vertices": len(bm.verts),
        "faces": len(bm.faces),
        "boundary_edges": sum(1 for edge in bm.edges if edge.is_boundary),
        "non_manifold_edges": sum(1 for edge in bm.edges if not edge.is_manifold),
    }
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.00015)
    boundary = [edge for edge in bm.edges if edge.is_boundary]
    if boundary:
        try:
            bmesh.ops.holes_fill(bm, edges=boundary, sides=16)
        except Exception:
            pass
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.validate(verbose=False, clean_customdata=True)
    mesh.update()

    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.02)
    bpy.ops.object.mode_set(mode="OBJECT")
    for polygon in mesh.polygons:
        polygon.use_smooth = True

    bm = bmesh.new()
    bm.from_mesh(mesh)
    after = {
        "vertices": len(bm.verts),
        "faces": len(bm.faces),
        "triangles": sum(max(0, len(face.verts) - 2) for face in bm.faces),
        "boundary_edges": sum(1 for edge in bm.edges if edge.is_boundary),
        "non_manifold_edges": sum(1 for edge in bm.edges if not edge.is_manifold),
        "uv_layers": len(mesh.uv_layers),
    }
    bm.free()
    return before, after


def replace_hands(obj):
    """Replace the unreliable image-generated hand regions with readable stylized hands."""
    mesh = obj.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    malformed = [
        vertex
        for vertex in bm.verts
        if abs(vertex.co.x) > 0.31 and 0.64 < vertex.co.z < 0.93
    ]
    removed_vertices = len(malformed)
    if malformed:
        bmesh.ops.delete(bm, geom=malformed, context="VERTS")
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()

    hand_parts = []

    def add_ellipsoid(name, location, scale, rotation=(0, 0, 0)):
        bpy.ops.mesh.primitive_uv_sphere_add(
            segments=16,
            ring_count=8,
            location=location,
            rotation=rotation,
        )
        part = bpy.context.active_object
        part.name = name
        part.scale = scale
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        for polygon in part.data.polygons:
            polygon.use_smooth = True
        hand_parts.append(part)

    for side, sign in (("Left", 1), ("Right", -1)):
        center_x = 0.375 * sign
        add_ellipsoid(f"{side}Palm", (center_x, -0.005, 0.805), (0.070, 0.052, 0.105))
        for index, offset in enumerate((-0.033, -0.011, 0.011, 0.033), start=1):
            add_ellipsoid(
                f"{side}Finger{index}",
                (center_x + offset, -0.012, 0.718),
                (0.014, 0.022, 0.052),
            )
        add_ellipsoid(
            f"{side}Thumb",
            (center_x - 0.060 * sign, -0.018, 0.785),
            (0.024, 0.026, 0.060),
            (0, math.radians(32) * sign, 0),
        )

    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    for part in hand_parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.join()
    obj.name = "Freddy"
    return {"removed_vertices": removed_vertices, "replacement_parts": len(hand_parts)}


def assign_materials(obj):
    materials = [
        create_material("Freddy_Skin", (0.78, 0.39, 0.16), roughness=0.72),
        create_material("Freddy_Shirt", (0.82, 0.08, 0.025), roughness=0.7),
        create_material("Freddy_Shorts", (0.025, 0.24, 0.62), roughness=0.62),
        create_material("Freddy_Sandals", (0.08, 0.43, 0.13), roughness=0.75),
        create_material("Freddy_Hat", (0.03, 0.28, 0.68), roughness=0.58),
    ]
    for material in materials:
        obj.data.materials.append(material)

    for polygon in obj.data.polygons:
        center = polygon.center
        z = center.z
        outer = abs(center.x) > 0.25
        if z > 1.80:
            polygon.material_index = 4
        elif z > 1.53:
            polygon.material_index = 0
        elif z > 0.92:
            polygon.material_index = 0 if outer and z < 1.34 else 1
        elif z > 0.56:
            polygon.material_index = 0 if outer else 2
        elif z > 0.14:
            polygon.material_index = 0
        else:
            polygon.material_index = 3


def add_bone(armature, name, head, tail, parent=None, use_connect=False):
    bone = armature.edit_bones.new(name)
    bone.head = head
    bone.tail = tail
    bone.parent = parent
    bone.use_connect = use_connect and parent is not None
    return bone


def create_rig():
    data = bpy.data.armatures.new("Freddy_Rig")
    rig = bpy.data.objects.new("Freddy_Rig", data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")

    hips = add_bone(data, "Hips", (0, 0, 0.84), (0, 0, 1.02))
    spine = add_bone(data, "Spine", (0, 0, 1.02), (0, 0, 1.22), hips, True)
    chest = add_bone(data, "Chest", (0, 0, 1.22), (0, 0, 1.43), spine, True)
    neck = add_bone(data, "Neck", (0, 0, 1.43), (0, 0, 1.56), chest, True)
    add_bone(data, "Head", (0, 0, 1.56), (0, 0, 1.92), neck, True)

    for side, sign in (("Left", 1), ("Right", -1)):
        upper_leg = add_bone(data, f"{side}UpperLeg", (0.14 * sign, 0, 0.88), (0.14 * sign, 0, 0.50), hips)
        lower_leg = add_bone(data, f"{side}LowerLeg", (0.14 * sign, 0, 0.50), (0.14 * sign, 0, 0.14), upper_leg, True)
        foot = add_bone(data, f"{side}Foot", (0.14 * sign, 0, 0.14), (0.14 * sign, -0.16, 0.08), lower_leg)
        add_bone(data, f"{side}Toes", (0.14 * sign, -0.16, 0.08), (0.14 * sign, -0.28, 0.06), foot, True)

        shoulder = add_bone(data, f"{side}Shoulder", (0.05 * sign, 0, 1.42), (0.24 * sign, 0, 1.42), chest)
        upper_arm = add_bone(data, f"{side}UpperArm", (0.24 * sign, 0, 1.42), (0.36 * sign, 0, 1.15), shoulder, True)
        lower_arm = add_bone(data, f"{side}LowerArm", (0.36 * sign, 0, 1.15), (0.38 * sign, -0.015, 0.88), upper_arm, True)
        add_bone(data, f"{side}Hand", (0.38 * sign, -0.015, 0.88), (0.39 * sign, -0.055, 0.72), lower_arm, True)

    bpy.ops.object.mode_set(mode="OBJECT")
    rig.show_in_front = True
    rig.data.display_type = "OCTAHEDRAL"
    return rig


def add_weight(group, vertex_index, weight):
    if weight > 0.0001:
        group.add([vertex_index], min(1.0, weight), "REPLACE")


def bind_weights(mesh_obj, rig):
    groups = {bone.name: mesh_obj.vertex_groups.new(name=bone.name) for bone in rig.data.bones if bone.use_deform}
    for vertex in mesh_obj.data.vertices:
        x, y, z = vertex.co
        side = "Left" if x >= 0 else "Right"
        ax = abs(x)
        if z < 0.12:
            name = f"{side}Toes" if y < -0.12 else f"{side}Foot"
            add_weight(groups[name], vertex.index, 1.0)
        elif z < 0.50:
            t = (z - 0.12) / 0.38
            add_weight(groups[f"{side}LowerLeg"], vertex.index, 1.0 - 0.35 * t)
            add_weight(groups[f"{side}UpperLeg"], vertex.index, 0.35 * t)
        elif z < 0.91 and ax < 0.27:
            t = (z - 0.50) / 0.41
            add_weight(groups[f"{side}UpperLeg"], vertex.index, 1.0 - 0.25 * t)
            add_weight(groups["Hips"], vertex.index, 0.25 * t)
        elif ax > 0.27 and z < 1.43:
            if z < 0.92:
                add_weight(groups[f"{side}Hand"], vertex.index, 1.0)
            elif z < 1.18:
                add_weight(groups[f"{side}LowerArm"], vertex.index, 0.8)
                add_weight(groups[f"{side}Hand"], vertex.index, 0.2)
            else:
                add_weight(groups[f"{side}UpperArm"], vertex.index, 0.85)
                add_weight(groups[f"{side}Shoulder"], vertex.index, 0.15)
        elif z < 1.06:
            add_weight(groups["Hips"], vertex.index, 1.0)
        elif z < 1.28:
            add_weight(groups["Spine"], vertex.index, 0.75)
            add_weight(groups["Chest"], vertex.index, 0.25)
        elif z < 1.48:
            add_weight(groups["Chest"], vertex.index, 1.0)
        elif z < 1.60:
            add_weight(groups["Neck"], vertex.index, 0.75)
            add_weight(groups["Head"], vertex.index, 0.25)
        else:
            add_weight(groups["Head"], vertex.index, 1.0)

    modifier = mesh_obj.modifiers.new("Freddy Armature", "ARMATURE")
    modifier.object = rig
    mesh_obj.parent = rig


def reset_pose(rig):
    for bone in rig.pose.bones:
        bone.rotation_mode = "QUATERNION"
        bone.location = (0, 0, 0)
        bone.rotation_quaternion = (1, 0, 0, 0)
        bone.scale = (1, 1, 1)


def key_pose(rig, frame, transforms):
    reset_pose(rig)
    for name, values in transforms.items():
        bone = rig.pose.bones[name]
        if "location" in values:
            bone.location = values["location"]
        if "rotation" in values:
            bone.rotation_quaternion = Euler(values["rotation"], "XYZ").to_quaternion()
    for bone in rig.pose.bones:
        bone.keyframe_insert("location", frame=frame, group=bone.name)
        bone.keyframe_insert("rotation_quaternion", frame=frame, group=bone.name)


def create_action(rig, name, length, midpoint):
    action = bpy.data.actions.new(name)
    rig.animation_data.action = action
    key_pose(rig, 1, {})
    key_pose(rig, max(2, length // 2), midpoint)
    key_pose(rig, length, {})
    action.frame_range = (1, length)
    return action


def create_animations(rig):
    rig.animation_data_create()
    actions = []
    actions.append(create_action(rig, "Freddy_Idle", 48, {"Chest": {"rotation": (0.025, 0, 0)}, "Hips": {"location": (0, 0, 0.012)}}))
    actions.append(create_action(rig, "Freddy_Anticipation", 20, {"Hips": {"location": (0, 0, -0.07)}, "Chest": {"rotation": (0.18, 0, 0)}}))
    actions.append(create_action(rig, "Freddy_Empty", 28, {"Chest": {"rotation": (0.24, 0, 0)}, "Head": {"rotation": (0.30, 0, 0)}}))
    actions.append(create_action(rig, "Freddy_ExtraFlip", 32, {"Hips": {"location": (0, 0, 0.14)}, "Chest": {"rotation": (0, 0, -0.15)}}))
    actions.append(create_action(rig, "Freddy_Key", 32, {"RightUpperArm": {"rotation": (0, -0.35, -0.65)}, "RightLowerArm": {"rotation": (0, -0.25, -0.55)}}))
    actions.append(create_action(rig, "Freddy_Locked", 26, {"Head": {"rotation": (0, 0, 0.28)}, "Chest": {"rotation": (0, 0, -0.12)}}))
    actions.append(create_action(rig, "Freddy_Unlocked", 34, {"LeftUpperArm": {"rotation": (0, 0.25, 0.85)}, "RightUpperArm": {"rotation": (0, -0.25, -0.85)}, "Hips": {"location": (0, 0, 0.06)}}))
    actions.append(create_action(rig, "Freddy_Win", 42, {"LeftUpperArm": {"rotation": (0, 0.2, 1.15)}, "RightUpperArm": {"rotation": (0, -0.2, -1.15)}, "Hips": {"location": (0, 0, 0.18)}, "Chest": {"rotation": (-0.12, 0, 0)}}))
    actions.append(create_action(rig, "Freddy_Loss", 36, {"Chest": {"rotation": (0.32, 0, 0)}, "Head": {"rotation": (0.40, 0, 0)}, "Hips": {"location": (0, 0, -0.05)}}))
    rig.animation_data.action = actions[0]
    return actions


def setup_render(mesh_obj, rig, output_dir, actions):
    bpy.ops.mesh.primitive_plane_add(size=12, location=(0, 0, -0.012))
    ground = bpy.context.active_object
    ground.data.materials.append(create_material("RigReviewGround", (0.10, 0.12, 0.15), roughness=0.92))
    for location, energy, size in [((-3.5, -4, 5), 1100, 3), ((4, -1, 3.5), 850, 2.5), ((0, 4, 4.5), 1000, 2.5)]:
        data = bpy.data.lights.new("RigReviewLight", "AREA")
        data.energy = energy
        data.shape = "DISK"
        data.size = size
        light = bpy.data.objects.new("RigReviewLight", data)
        bpy.context.collection.objects.link(light)
        light.location = location
        look_at(light, (0, 0, 1))
    camera_data = bpy.data.cameras.new("RigReviewCamera")
    camera = bpy.data.objects.new("RigReviewCamera", camera_data)
    bpy.context.collection.objects.link(camera)
    camera.location = (3.3, -3.3, 1.35)
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = 2.5
    look_at(camera, (0, 0, 1))
    scene = bpy.context.scene
    scene.camera = camera
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 768
    scene.render.resolution_y = 1024
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.world = scene.world or bpy.data.worlds.new("RigReviewWorld")
    scene.world.color = (0.025, 0.03, 0.04)
    for action_name, filename in (("Freddy_Idle", "freddy_rigged_idle.png"), ("Freddy_Win", "freddy_rigged_win.png"), ("Freddy_Loss", "freddy_rigged_loss.png")):
        action = next(action for action in actions if action.name == action_name)
        rig.animation_data.action = action
        scene.frame_set(int((action.frame_range[0] + action.frame_range[1]) / 2))
        scene.render.filepath = str(output_dir / filename)
        bpy.ops.render.render(write_still=True)


def main():
    args = parse_args()
    input_path = Path(args.input).resolve()
    output_dir = Path(args.output_dir).resolve()
    output_dir.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.wm.obj_import(filepath=str(input_path), forward_axis="NEGATIVE_Z", up_axis="Y")
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError("No mesh imported.")
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    freddy = bpy.context.active_object
    freddy.name = "Freddy"
    normalize_mesh(freddy)
    before, after = clean_mesh(freddy)
    hand_replacement = replace_hands(freddy)
    assign_materials(freddy)
    rig = create_rig()
    bind_weights(freddy, rig)
    actions = create_animations(rig)

    setup_render(freddy, rig, output_dir, actions)
    rig.animation_data.action = actions[0]
    bpy.context.scene.frame_set(1)
    bpy.ops.wm.save_as_mainfile(filepath=str(output_dir / "Freddy_Rigged.blend"))

    bpy.ops.object.select_all(action="DESELECT")
    freddy.select_set(True)
    rig.select_set(True)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.export_scene.fbx(
        filepath=str(output_dir / "Freddy_Rigged.fbx"),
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
        "cleanup_before": before,
        "cleanup_after": after,
        "hand_replacement": hand_replacement,
        "bones": len(rig.data.bones),
        "actions": [action.name for action in actions],
        "materials": [material.name for material in freddy.data.materials],
        "fbx": str(output_dir / "Freddy_Rigged.fbx"),
    }
    (output_dir / "freddy_rig_report.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print("FREDDY_RIGGED_READY")
    print(json.dumps(report, sort_keys=True))


if __name__ == "__main__":
    main()
