---
name: vaw-sculpt-to-avatar
description: "Convert raw high-poly 3D sculpts, photogrammetry scans, or AI-generated 3D meshes (Tripo, Meshy, ZBrush GLB/OBJ exports) into clean, rigged, animation-ready VRChat avatars through forensic inspection, donor-part selection, shrinkwrapped quad retopology, delit anime texture baking, and locked piece-by-piece craft passes. Not for sculpting from scratch with no source mesh (use vaw-chibi-character) or quick edits to an already-rigged VRChat base (use vaw-mesh)."
---

# Convert Raw 3D Sculpts or AI Meshes into VRChat Avatars

Use this skill when turning a raw sculpted, scanned, or AI-generated 3D mesh (`.glb`, `.obj`, `.fbx`, `.blend`) into a clean, animatable VRChat SDK3 avatar in **Blender** and **Unity 2022.3 (`lilToon`)**. Raw exports look appealing from one viewport angle but ship with triangulated soup, fused joints, sealed garments, and baked shadows that fail under rigging and anime cel shaders.

Choose [vaw-chibi-character](../vaw-chibi-character/SKILL.md) when sculpting from scratch with no source mesh, or [vaw-mesh](../vaw-mesh/SKILL.md) for quick fixes on an already-rigged VRChat base. Pair with [vaw-humanoid-topology](../vaw-humanoid-topology/SKILL.md), [vaw-mesh-optimize](../vaw-mesh-optimize/SKILL.md), [vaw-anime-hair](../vaw-anime-hair/SKILL.md), [vaw-native-face-tracking](../vaw-native-face-tracking/SKILL.md), [vaw-face](../vaw-face/SKILL.md), [vaw-surfaces](../vaw-surfaces/SKILL.md), and [vaw-verify](../vaw-verify/SKILL.md). Full pass matrices, AI-mesh trap fixes, and Unity handoff rules live in [references/hybrid-retopo-passes.md](references/hybrid-retopo-passes.md).

## Stage 0 — Split, Inspect & Write a Forensic Blueprint (Never Retopo Blind)

1. **Split multi-variant or multi-mesh exports cleanly** into separate objects (`0` cross-mesh polygon corruption, `0` merged bounding-box debris) and freeze the raw donor originals in a read-only reference directory with a **SHA-256 manifest**.
2. **Render matched multi-angle inspection sheets** (orthographic `front`, `back`, `left`, `right`, `three_quarter`, plus face, hand, and shoe closeups) side-by-side against any 2D concept art. Open and inspect every render before moving a vertex.
3. **Cherry-pick the strongest donor parts across variants.** When multiple AI generations or sculpt iterations exist, combine the cleanest individual parts (for example, the cleanest single tail from Variant A, cleanest hair volume from Variant B, and cleanest shoes from Variant C) instead of inheriting one flawed variant wholesale.
4. **Write a concise forensic blueprint** logging exact measurements (target height, head-to-body ratio, symmetry offsets) and every defect: fused fingers or armpits, double tails or asymmetrical ears, sealed garment bottoms, static mouth inserts, baked-in lighting/ambient occlusion, and floating accessories.

## Stage 1 — Part Separation & Shrinkwrapped Animation-Ready Retopology

1. **Separate logically distinct surfaces** (`Head+Body` welded as one continuous skin mesh with two material slots `Face` + `Body` when using Unity's `Legacy Blend Shape Normals`, plus separate `Hair`, `Outfit`, `Ears`/`Tail`, `Accessories`) so rigging, UV priority, shader settings, and toggle culling stay independent without introducing a neck shading band.
2. **Open every hollow garment hem** (skirts, sleeves, collars, socks, cuffs) with an explicit open returned inner lip (`cap_ends=False`) and clean occluded skin/undergarments underneath so legs and arms animate freely without tearing sealed caps.
3. **Author quad-dominant retopology (`>= 92%` quads) shrinkwrapped onto the donor sculpt.** Follow [vaw-humanoid-topology](../vaw-humanoid-topology/SKILL.md) for:
   - `>= 3` concentric hinge loops at elbows, knees, ankles, and finger knuckles,
   - continuous chest → deltoid → scapula wraps with U-shaped armpit gussets,
   - diagonal pelvic briefs loops for clean `90°` seated hip bends,
   - seamless welded head/body neck loop (`0.00°` normal continuity under Unity's `Legacy Blend Shape Normals`; only keep separate `0.000 mm` coincident head/body meshes with `<= 0.1°` matched split normals when imported custom normals stay preserved).
4. **Freeze a high-craft beauty master** (immutable backup + SHA-256) before polygon reduction. Run **Structured Quad-Loop Reduction** ([vaw-mesh-optimize](../vaw-mesh-optimize/SKILL.md))—never blind global Decimate—to hit Desktop triangle budgets (`<= 70,000` tris for `Good`/`Medium`) while verifying bidirectional BVH surface deviation (`<= 0.15 mm` median, `<= 0.60 mm` P95) and front silhouette IoU (`>= 99.5%`).

## Stage 2 — Clean Semantic UVs, Delit Albedo Baking & Zero-Tri Surface Detail

1. **Unwrap clean non-overlapping semantic UVs** grouped by surface role (`<= 8` atlases, `>= 8 px` UV dilation margin at target resolution, `0` overlapping UVs, highest texel density on face and hero outfit).
2. **Bake donor colors and tangent normals** from the frozen sculpt onto the retopo mesh using per-part cages (`ray_distance` tuned to prevent cross-baking across fingers, hems, and ears).
3. **Delit raw AI and scan textures before shading.** Strip baked directional shadows, painted specular hot-spots, under-chin dark blotches, and muddy ambient-occlusion gradients so toon shaders (`lilToon`) control lighting cleanly through base colors, shadow ramps, and MatCaps in both bright and dark worlds.
4. **Add zero-triangle tactile normal maps** (ribbed fabric knit, fine seams, brushed fur grain) to preserve crisp surface feel without burning triangle budget on micro-geometry.

## Stage 3 — Piece-by-Piece Focused Craft Passes with Regression Locks

Never fix eyes, ears, hair, mouth, rig weights, and Unity setup in one opaque monolithic pass. Execute focused passes in order (full contracts in [references/hybrid-retopo-passes.md](references/hybrid-retopo-passes.md)):

1. **`Eyes & Sockets`** → rigid non-deforming irises, sweeping upper eyelid flaps, clean lid shadow sweep.
2. **`Ears`** → matched L/R volume, gap-free ear roots, even longitudinal bend loops.
3. **`Hair & Silhouette`** → cohesive layered crescent ribbons, `>= 15 mm` sleeve/body clearance, proxy-dome normal transfer per [vaw-anime-hair](../vaw-anime-hair/SKILL.md).
4. **`Rig & Weight QA`** → valid Humanoid rig (`Head -> Jaw` unassigned unless jaw-bone driven), `<= 4` normalized weights/vertex, stress-tested at `140°` arms-raised, `90°` seated, and `130°` elbow/knee bends.
5. **`Face Tracking & Mouth`** → 15 VRChat visemes, blinks/expressions, tongue articulation shapes, smooth chin falloff, and SDK 3.10+ Native Face Tracking with `0` rigid-iris or neck-seam drift per [vaw-native-face-tracking](../vaw-native-face-tracking/SKILL.md) (paired with [vaw-face](../vaw-face/SKILL.md) for gesture suppression and signal ownership).
6. **`Unity Assembly`** → same-path FBX handoff preserving `.fbx.meta` GUID and mesh local IDs, `lilToon` shader pass, `VRCPhysBone` + colliders, and full [vaw-verify](../vaw-verify/SKILL.md) validation.

### Mandatory Regression Lock Discipline

- **Lock every completed milestone** with an immutable backup copy and **SHA-256 manifest** (`.blend`, `.fbx`, baked textures, and pass stats).
- **Enforce an explicit edit mask per pass:** verify unaffected vertices, UVs, rig bindings, and Unity mesh local file IDs remain byte- and coordinate-identical (`0` unintended drift).
- **Prove every pass visually:** capture matched-camera **before-vs-after proof sheets** plus **raking-light matte clay renders** to expose pinching, normal seams, and shading lumps before advancing.
- **Never upload to VRChat** without explicit creator authorization.

References: [VRChat Avatar Performance Ranking System](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/) and [Unity Model Importer](https://docs.unity3d.com/2022.3/Documentation/Manual/FBXImporter-Model.html).
