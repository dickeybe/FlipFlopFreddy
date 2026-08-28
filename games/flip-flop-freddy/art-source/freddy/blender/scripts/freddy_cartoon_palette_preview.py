import argparse
import colorsys
import sys
from collections import Counter
from pathlib import Path

import bpy
from mathutils import Vector


def args():
    values = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--references", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--review", required=True)
    return parser.parse_args(values)


def make_material(name, rgb, roughness=0.68, metallic=0.0):
    material = bpy.data.materials.new(name)
    material.diffuse_color = (*rgb, 1.0)
    material.roughness = roughness
    material.metallic = metallic
    return material


PALETTE = (
    ("Skin", (0.93, 0.48, 0.22)),
    ("ShirtRed", (0.88, 0.045, 0.025)),
    ("OceanBlue", (0.025, 0.28, 0.72)),
    ("HairBrown", (0.56, 0.22, 0.035)),
    ("LimeGreen", (0.28, 0.62, 0.055)),
    ("FlowerYellow", (0.98, 0.58, 0.035)),
    ("ShellWhite", (0.92, 0.86, 0.72)),
    ("LensDark", (0.025, 0.035, 0.03)),
)


def classify(rgb, alpha):
    if alpha < 0.35:
        return 0
    r, g, b = rgb
    h, s, v = colorsys.rgb_to_hsv(r, g, b)
    degrees = h * 360.0
    if v < 0.18:
        return 7
    if s < 0.18 and v > 0.62:
        return 6
    if 185 <= degrees <= 255 and s > 0.35:
        return 2
    if 65 <= degrees <= 175 and s > 0.30:
        return 4
    if 35 <= degrees < 65 and s > 0.48:
        return 5
    if (degrees < 13 or degrees > 345) and s > 0.48:
        return 1
    if 12 <= degrees < 45:
        if v < 0.52 or (s > 0.62 and v < 0.72):
            return 3
        return 0
    return 0


def load_images(folder):
    names = {
        "front": "Freddy_Front_Modeling.png",
        "back": "Freddy_Back_Modeling.png",
        "left": "Freddy_Left_Modeling.png",
        "right": "Freddy_Right_Modeling.png",
    }
    return {key: bpy.data.images.load(str(folder / filename), check_existing=True) for key, filename in names.items()}


def sample(image, u, v):
    if u < 0 or u >= 1 or v < 0 or v >= 1:
        return (0, 0, 0), 0
    width, height = image.size
    x = min(width - 1, max(0, int(u * width)))
    y = min(height - 1, max(0, int(v * height)))
    index = (y * width + x) * 4
    pixels = image.pixels
    return (pixels[index], pixels[index + 1], pixels[index + 2]), pixels[index + 3]


def projected_sample(images, center, normal):
    if abs(normal.y) >= abs(normal.x):
        view = "front" if normal.y < 0 else "back"
    else:
        view = "left" if normal.x > 0 else "right"
    scales = {"front": 0.664, "back": 0.627, "left": 0.652, "right": 0.662}
    if view == "front":
        u = 0.5 + center.x * scales[view]
    elif view == "back":
        u = 0.5 - center.x * scales[view]
    elif view == "left":
        u = 0.5 - center.y * scales[view]
    else:
        u = 0.5 + center.y * scales[view]
    v = 32.0 / 1536.0 + center.z * ((1420.0 / 1536.0) / 2.0)
    return sample(images[view], u, v)


def assign_palette(body, reference_folder):
    mesh = body.data
    mesh.materials.clear()
    for name, color in PALETTE:
        mesh.materials.append(make_material(f"Freddy_{name}", color, 0.72 if name != "LensDark" else 0.3))
    images = load_images(reference_folder)
    labels = []
    for polygon in mesh.polygons:
        rgb, alpha = projected_sample(images, polygon.center, polygon.normal)
        labels.append(classify(rgb, alpha))

    # Remove isolated projection noise while retaining meaningful accessory regions.
    adjacency = [[] for _ in mesh.polygons]
    for edge in mesh.edges:
        linked = list(edge.link_faces) if hasattr(edge, "link_faces") else []
        if len(linked) == 2:
            a, b = linked[0].index, linked[1].index
            adjacency[a].append(b)
            adjacency[b].append(a)
    # Mesh edges do not expose link_faces in object mode; build adjacency through loops.
    edge_faces = {}
    adjacency = [[] for _ in mesh.polygons]
    for polygon in mesh.polygons:
        for edge_key in polygon.edge_keys:
            if edge_key in edge_faces:
                other = edge_faces[edge_key]
                adjacency[polygon.index].append(other)
                adjacency[other].append(polygon.index)
            else:
                edge_faces[edge_key] = polygon.index
    for _ in range(2):
        updated = labels.copy()
        for index, neighbors in enumerate(adjacency):
            if len(neighbors) < 3:
                continue
            counts = Counter(labels[n] for n in neighbors)
            winner, count = counts.most_common(1)[0]
            if count >= max(3, int(len(neighbors) * 0.72)):
                updated[index] = winner
        labels = updated
    for polygon, label in zip(mesh.polygons, labels):
        polygon.material_index = label
    mesh.update()
    return Counter(labels)


def look_at(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()


def render(scene, camera, output, location, target, scale, size=(768, 1024)):
    camera.location = location
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = scale
    look_at(camera, target)
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.filepath = str(output)
    bpy.ops.render.render(write_still=True)


def main():
    options = args()
    references = Path(options.references).resolve()
    output = Path(options.output).resolve()
    review = Path(options.review).resolve()
    review.mkdir(parents=True, exist_ok=True)
    body = bpy.data.objects.get("Freddy")
    if body is None:
        raise RuntimeError("Freddy mesh not found")
    counts = assign_palette(body, references)
    scene = bpy.context.scene
    scene.frame_set(1)
    camera = scene.camera
    views = {
        "front": ((0, -4.5, 1.05), (0, 0, 1.0)),
        "three_quarter": ((3.3, -3.3, 1.25), (0, 0, 1.0)),
        "side": ((4.5, 0, 1.05), (0, 0, 1.0)),
        "back": ((0, 4.5, 1.05), (0, 0, 1.0)),
    }
    for name, (location, target) in views.items():
        render(scene, camera, review / f"freddy_palette_{name}.png", location, target, 2.4)
    render(scene, camera, review / "freddy_palette_left_hand.png", (0, -4.5, 0.82), (0.38, 0, 0.82), 0.52, (640, 900))
    render(scene, camera, review / "freddy_palette_right_hand.png", (0, -4.5, 0.82), (-0.38, 0, 0.82), 0.52, (640, 900))
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(output))
    print("PALETTE_COUNTS", dict(counts))
    print(f"FREDDY_CARTOON_PALETTE_READY={output}")


main()
