import argparse
import sys
from pathlib import Path

import bpy
from mathutils import Vector


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--references", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--review-dir", required=True)
    return parser.parse_args(argv)


def create_projection_material(name, image_path):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    texture = nodes.new("ShaderNodeTexImage")
    texture.image = bpy.data.images.load(str(image_path), check_existing=True)
    texture.interpolation = "Linear"
    texture.extension = "CLIP"
    fallback = nodes.new("ShaderNodeRGB")
    fallback.outputs[0].default_value = (0.78, 0.39, 0.16, 1.0)
    mix = nodes.new("ShaderNodeMixRGB")
    mix.blend_type = "MIX"
    links.new(texture.outputs["Alpha"], mix.inputs["Fac"])
    links.new(fallback.outputs["Color"], mix.inputs[1])
    links.new(texture.outputs["Color"], mix.inputs[2])
    links.new(mix.outputs["Color"], bsdf.inputs["Base Color"])
    bsdf.inputs["Roughness"].default_value = 0.68
    return material


def assign_projected_uvs(body, references):
    mesh = body.data
    mesh.materials.clear()
    materials = {
        "front": create_projection_material("Freddy_Projected_Front", references / "Freddy_Front_Modeling.png"),
        "back": create_projection_material("Freddy_Projected_Back", references / "Freddy_Back_Modeling.png"),
        "left": create_projection_material("Freddy_Projected_Left", references / "Freddy_Left_Modeling.png"),
        "right": create_projection_material("Freddy_Projected_Right", references / "Freddy_Right_Modeling.png"),
    }
    order = ("front", "back", "left", "right")
    for key in order:
        mesh.materials.append(materials[key])
    uv_layer = mesh.uv_layers.get("Freddy_Multiview") or mesh.uv_layers.new(name="Freddy_Multiview")
    mesh.uv_layers.active = uv_layer

    # Normalized reference canvases use a common 1420px character height on a
    # 1024x1536 canvas. Horizontal factors reflect each approved silhouette.
    v_base = 32.0 / 1536.0
    v_scale = (1420.0 / 1536.0) / 2.0
    u_scale = {"front": 0.664, "back": 0.627, "left": 0.652, "right": 0.662}

    for polygon in mesh.polygons:
        normal = polygon.normal
        if abs(normal.y) >= abs(normal.x):
            view = "front" if normal.y < 0 else "back"
        else:
            view = "left" if normal.x > 0 else "right"
        polygon.material_index = order.index(view)
        for loop_index in polygon.loop_indices:
            vertex = mesh.vertices[mesh.loops[loop_index].vertex_index].co
            if view == "front":
                u = 0.5 + vertex.x * u_scale[view]
            elif view == "back":
                u = 0.5 - vertex.x * u_scale[view]
            elif view == "left":
                u = 0.5 - vertex.y * u_scale[view]
            else:
                u = 0.5 + vertex.y * u_scale[view]
            v = v_base + vertex.z * v_scale
            uv_layer.data[loop_index].uv = (u, v)
    mesh.update()


def look_at(camera, target):
    camera.rotation_euler = (Vector(target) - camera.location).to_track_quat("-Z", "Y").to_euler()


def render(scene, camera, path, location, target, ortho_scale, resolution=(768, 1024)):
    camera.location = location
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = ortho_scale
    look_at(camera, target)
    scene.render.resolution_x, scene.render.resolution_y = resolution
    scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)


def main():
    args = parse_args()
    references = Path(args.references).resolve()
    output = Path(args.output).resolve()
    review_dir = Path(args.review_dir).resolve()
    review_dir.mkdir(parents=True, exist_ok=True)
    body = bpy.data.objects.get("Freddy")
    if body is None:
        raise RuntimeError("Rigged Freddy V2 mesh not found.")
    assign_projected_uvs(body, references)

    scene = bpy.context.scene
    scene.frame_set(1)
    camera = scene.camera
    render(scene, camera, review_dir / "freddy_textured_front.png", (0, -4.5, 1.05), (0, 0, 1.0), 2.4)
    render(scene, camera, review_dir / "freddy_textured_three_quarter.png", (3.3, -3.3, 1.25), (0, 0, 1.0), 2.4)
    render(scene, camera, review_dir / "freddy_textured_side.png", (4.5, 0, 1.05), (0, 0, 1.0), 2.4)
    render(scene, camera, review_dir / "freddy_textured_back.png", (0, 4.5, 1.05), (0, 0, 1.0), 2.4)
    render(scene, camera, review_dir / "freddy_textured_left_hand.png", (0, -4.5, 0.82), (0.38, 0, 0.82), 0.52, (640, 900))
    render(scene, camera, review_dir / "freddy_textured_right_hand.png", (0, -4.5, 0.82), (-0.38, 0, 0.82), 0.52, (640, 900))

    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(output))
    print(f"FREDDY_MULTIVIEW_TEXTURE_PREVIEW_READY:{output}")


if __name__ == "__main__":
    main()
