import argparse
import math
import sys
from pathlib import Path

import bpy


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--references", required=True)
    parser.add_argument("--output", required=True)
    return parser.parse_args(argv)


def add_reference(collection, path, name, location, rotation, size=2.05):
    image = bpy.data.images.load(str(path), check_existing=True)
    bpy.ops.object.empty_add(type="IMAGE", location=location, rotation=rotation)
    reference = bpy.context.active_object
    reference.name = name
    reference.data = image
    reference.empty_display_size = size
    reference.color[3] = 0.42
    reference.empty_image_depth = "BACK"
    reference.show_in_front = False
    for owner in list(reference.users_collection):
        owner.objects.unlink(reference)
    collection.objects.link(reference)
    reference.hide_render = True
    return reference


def main():
    args = parse_args()
    reference_dir = Path(args.references).resolve()
    output_path = Path(args.output).resolve()
    output_path.parent.mkdir(parents=True, exist_ok=True)

    collection = bpy.data.collections.get("Freddy_Multiview_References")
    if collection is None:
        collection = bpy.data.collections.new("Freddy_Multiview_References")
        bpy.context.scene.collection.children.link(collection)

    for obj in list(collection.objects):
        bpy.data.objects.remove(obj, do_unlink=True)

    # Freddy is two Blender units tall. Place each reference immediately behind
    # the model for its corresponding orthographic view.
    add_reference(
        collection,
        reference_dir / "wire-front.png",
        "REF_Wire_Front",
        (0.0, 0.42, 1.0),
        (math.radians(90), 0.0, 0.0),
    )
    add_reference(
        collection,
        reference_dir / "color-front.png",
        "REF_Color_Front",
        (2.2, 0.42, 1.0),
        (math.radians(90), 0.0, 0.0),
    )
    add_reference(
        collection,
        reference_dir / "wire-side.png",
        "REF_Wire_Side",
        (0.52, 0.0, 1.0),
        (math.radians(90), 0.0, math.radians(90)),
    )
    add_reference(
        collection,
        reference_dir / "color-side.png",
        "REF_Color_Side",
        (0.52, 2.2, 1.0),
        (math.radians(90), 0.0, math.radians(90)),
    )
    add_reference(
        collection,
        reference_dir / "wire-back.png",
        "REF_Wire_Back",
        (0.0, -0.42, 1.0),
        (math.radians(90), 0.0, math.radians(180)),
    )
    add_reference(
        collection,
        reference_dir / "wire-three-quarter.png",
        "REF_Wire_ThreeQuarter",
        (-1.8, -1.8, 1.0),
        (math.radians(90), 0.0, math.radians(-45)),
    )
    add_reference(
        collection,
        reference_dir / "color-three-quarter.png",
        "REF_Color_ThreeQuarter",
        (-3.35, -3.35, 1.0),
        (math.radians(90), 0.0, math.radians(-45)),
    )

    collection.hide_render = True
    collection["purpose"] = "Aligned modeling references extracted from the approved Freddy character sheet"
    collection["source"] = str(reference_dir)

    scene = bpy.context.scene
    scene["freddy_working_asset"] = True
    scene["rejected_v2_not_used"] = True
    scene["reference_note"] = "Use wire and color front/3-quarter/side/back views together; do not infer hands from one view."
    bpy.ops.wm.save_as_mainfile(filepath=str(output_path))
    print(f"FREDDY_MULTIVIEW_READY:{output_path}")


if __name__ == "__main__":
    main()
