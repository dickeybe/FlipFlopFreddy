import argparse
import json
import math
from pathlib import Path

import bpy
import bmesh
from mathutils import Vector


def parse_args():
    argv = []
    if "--" in __import__("sys").argv:
        argv = __import__("sys").argv[__import__("sys").argv.index("--") + 1 :]
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", required=True)
    parser.add_argument("--output-dir", required=True)
    return parser.parse_args(argv)


def look_at(obj, target):
    direction = Vector(target) - obj.location
    obj.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def mesh_statistics(mesh):
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bm.verts.ensure_lookup_table()
    bm.edges.ensure_lookup_table()
    bm.faces.ensure_lookup_table()

    visited = set()
    components = 0
    for start in bm.verts:
        if start.index in visited:
            continue
        components += 1
        stack = [start]
        visited.add(start.index)
        while stack:
            vertex = stack.pop()
            for edge in vertex.link_edges:
                other = edge.other_vert(vertex)
                if other.index not in visited:
                    visited.add(other.index)
                    stack.append(other)

    result = {
        "vertices": len(bm.verts),
        "edges": len(bm.edges),
        "triangles": sum(max(0, len(face.verts) - 2) for face in bm.faces),
        "faces": len(bm.faces),
        "connected_components": components,
        "boundary_edges": sum(1 for edge in bm.edges if edge.is_boundary),
        "non_manifold_edges": sum(1 for edge in bm.edges if not edge.is_manifold),
        "loose_edges": sum(1 for edge in bm.edges if len(edge.link_faces) == 0),
        "loose_vertices": sum(1 for vertex in bm.verts if len(vertex.link_edges) == 0),
    }
    bm.free()
    return result


def main():
    args = parse_args()
    input_path = Path(args.input).resolve()
    output_dir = Path(args.output_dir).resolve()
    output_dir.mkdir(parents=True, exist_ok=True)

    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.wm.obj_import(filepath=str(input_path), forward_axis="NEGATIVE_Z", up_axis="Y")
    mesh_objects = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if not mesh_objects:
        raise RuntimeError("Freddy OBJ imported without any mesh objects.")

    bpy.ops.object.select_all(action="DESELECT")
    for obj in mesh_objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = mesh_objects[0]
    if len(mesh_objects) > 1:
        bpy.ops.object.join()
    freddy = bpy.context.active_object
    freddy.name = "Freddy_GeometryReview"

    bpy.context.view_layer.objects.active = freddy
    freddy.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    bounds = [freddy.matrix_world @ Vector(corner) for corner in freddy.bound_box]
    minimum = Vector((min(v.x for v in bounds), min(v.y for v in bounds), min(v.z for v in bounds)))
    maximum = Vector((max(v.x for v in bounds), max(v.y for v in bounds), max(v.z for v in bounds)))
    center = (minimum + maximum) * 0.5
    height = maximum.z - minimum.z
    if height <= 0:
        raise RuntimeError("Freddy mesh has invalid height.")
    scale = 2.0 / height
    freddy.scale = (scale, scale, scale)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)

    bounds = [freddy.matrix_world @ Vector(corner) for corner in freddy.bound_box]
    minimum = Vector((min(v.x for v in bounds), min(v.y for v in bounds), min(v.z for v in bounds)))
    maximum = Vector((max(v.x for v in bounds), max(v.y for v in bounds), max(v.z for v in bounds)))
    center = (minimum + maximum) * 0.5
    freddy.location -= Vector((center.x, center.y, minimum.z))
    bpy.ops.object.transform_apply(location=True, rotation=False, scale=False)

    material = bpy.data.materials.new("Freddy_Review_Material")
    material.diffuse_color = (0.90, 0.24, 0.07, 1.0)
    material.metallic = 0.0
    material.roughness = 0.72
    freddy.data.materials.clear()
    freddy.data.materials.append(material)

    bpy.ops.mesh.primitive_plane_add(size=12, location=(0, 0, -0.012))
    ground = bpy.context.active_object
    ground.name = "ReviewGround"
    ground_material = bpy.data.materials.new("ReviewGroundMaterial")
    ground_material.diffuse_color = (0.12, 0.14, 0.17, 1.0)
    ground_material.roughness = 0.9
    ground.data.materials.append(ground_material)

    world = bpy.context.scene.world or bpy.data.worlds.new("ReviewWorld")
    bpy.context.scene.world = world
    world.color = (0.025, 0.03, 0.04)

    for location, energy, size in [
        ((-3.5, -4.0, 5.0), 1100, 3.0),
        ((4.0, -1.0, 3.5), 850, 2.5),
        ((0.0, 4.0, 4.5), 1000, 2.5),
    ]:
        light_data = bpy.data.lights.new(name="Area", type="AREA")
        light_data.energy = energy
        light_data.shape = "DISK"
        light_data.size = size
        light = bpy.data.objects.new(name="Area", object_data=light_data)
        bpy.context.collection.objects.link(light)
        light.location = location
        look_at(light, (0, 0, 1.0))

    camera_data = bpy.data.cameras.new("ReviewCamera")
    camera = bpy.data.objects.new("ReviewCamera", camera_data)
    bpy.context.collection.objects.link(camera)
    bpy.context.scene.camera = camera
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = 2.45

    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 768
    scene.render.resolution_y = 1024
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.film_transparent = False

    views = {
        "front": (0.0, -4.5, 1.05),
        "three_quarter": (3.3, -3.3, 1.35),
        "side": (4.5, 0.0, 1.05),
        "back": (0.0, 4.5, 1.05),
    }
    for name, location in views.items():
        camera.location = location
        look_at(camera, (0, 0, 1.0))
        scene.render.filepath = str(output_dir / f"freddy_{name}.png")
        bpy.ops.render.render(write_still=True)

    statistics = mesh_statistics(freddy.data)
    statistics["bounds_meters"] = {
        "x": round(freddy.dimensions.x, 6),
        "y": round(freddy.dimensions.y, 6),
        "z": round(freddy.dimensions.z, 6),
    }
    statistics["source"] = str(input_path)
    (output_dir / "freddy_geometry_report.json").write_text(
        json.dumps(statistics, indent=2), encoding="utf-8"
    )

    bpy.ops.wm.save_as_mainfile(filepath=str(output_dir / "Freddy_GeometryReview.blend"))
    print("FREDDY_REVIEW_READY")
    print(json.dumps(statistics, sort_keys=True))


if __name__ == "__main__":
    main()
