# Freddy character assets

## Unity-ready prototype

- `Freddy_Idle.png` — transparent 2D master/reference image.
- `Models/Unity/Freddy_Optimized.obj` — static 50,000-triangle Unity model, approximately 2 Unity units tall.
- `Models/Unity/Freddy_Rigged.fbx` — Blender-generated humanoid prototype with skin weights, UVs, five region materials, and nine reaction clips.
- `Materials/Freddy_Prototype.mat` — URP Lit prototype material.
- `Prefabs/Freddy_Static.prefab` — reusable static prefab using the optimized mesh and prototype material.
- `Prefabs/Freddy_Rigged.prefab` — Unity-validated humanoid prototype prefab.

`Assets/_Project/Editor/FreddyAssetBuilder.cs` reproducibly configures the OBJ importer and rebuilds the material and prefab through **Flip-Flop Freddy > Art > Build Freddy Static Prototype**.

## Source and provenance

- Character direction: the Studio Director-provided `FreddyFlipFlop.png` character sheet.
- Modeling input: `Freddy_Idle.png`, the approved transparent full-body Freddy image derived from that sheet.
- Geometry: generated locally with the official Modly v0.4.1 application and its official Hunyuan3D 2 Mini extension (`hunyuan3d-mini/generate` v1.1.0).
- Generation settings: 50 inference steps, octree resolution 512, guidance 7.5, seed 20260827, no texture process.
- Optimization: official Modly Mesh Optimizer v1.0.0, target 50,000 triangles.
- Unity export: official Modly Mesh Exporter v1.0.0, OBJ.
- High-detail and optimized GLB sources are retained outside Unity''s import tree under `games/flip-flop-freddy/art-source/freddy/modly/`.
- Cost: USD $0; all processing ran locally.

## Rigged prototype

The reproducible Blender sources and scripts are under `games/flip-flop-freddy/art-source/freddy/blender/`. Blender 5.2.1 LTS produced a 21-bone humanoid rig and these clips:

- `Freddy_Idle`
- `Freddy_Anticipation`
- `Freddy_Empty`
- `Freddy_ExtraFlip`
- `Freddy_Key`
- `Freddy_Locked`
- `Freddy_Unlocked`
- `Freddy_Win`
- `Freddy_Loss`

Unity imports a valid humanoid Avatar, a `SkinnedMeshRenderer`, and all nine clips. `FreddyAssetValidationTests` enforces those properties.

## Current limitations

This remains a prototype, not final production art. Modly supplied geometry only; Blender added automated UVs, region-based materials, a coarse humanoid rig, deterministic weights, and placeholder reaction animation. Fingers are not individually rigged, material regions are approximate rather than image-derived textures, and automated weights may need manual correction at shoulders, elbows, hands, hips, and knees.

Before replacing the existing playable Freddy presentation, the character still needs:

1. visual review and art-direction acceptance of the generated shape;
2. manual deformation/topology and skin-weight review, especially fingers and joints;
3. production textures and material boundaries derived from the approved character design;
4. animation polish and facial/finger rig decisions;
5. integration of the approved animated prefab with `FreddyView`;
6. performance, PlayMode, and manual scene verification.

Do not present either prototype prefab as finished production art until the final visual and animation review is accepted.
