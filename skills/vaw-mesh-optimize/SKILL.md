---
name: vaw-mesh-optimize
description: "Use when optimizing VRChat avatars for Desktop performance ranks (or preparing non-destructive NDMF passes before building a separate mobile variant)—combining Blender structured quad-loop reduction (before rigging/export) with non-destructive Unity NDMF optimization (AAO, TexTransTool, texture VRAM, PhysBones, mesh culling/simplification). Not for first-time baseline audits without edits (use vaw-performance)."
---

# Optimize Without Destroying Craft

Run [preflight](../vaw-preflight/SKILL.md) before edits. For an audit, report candidates only. Use the [review loop](../vaw-verify/SKILL.md#review-loop): inspect the processed whole and worst close-up in motion after every change. Lower counts alone don't pass.

Cut triangles, VRAM, material slots, and PhysBone cost **without** turning clean anime geometry into decimated triangle soup, breaking shape keys, or introducing lighting seams. Always start from a restorable backup and measure before and after with VRChat SDK's `AvatarPerformance.CalculatePerformanceStats` (and `lilAvatarUtils` when installed).

For a new mesh, [start with the fewest useful quads](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads) instead of building dense geometry for a later reducer. Check for redundant loops before final weights and shape keys. If the simpler layout fails the fit or motion test, keep the necessary loops.

Choose the right layer before editing:
- **Source-side (Blender):** Use **Structured Quad-Loop Reduction** when a sculpted, retopologized, or scan-derived mesh far exceeds target polygon budgets (for example, `200k–400k → <= 70,000` triangles) and must preserve clean joint bends, UVs, and facial shape keys.
- **Build-time non-destructive (Unity NDMF):** Use **Modular Avatar / anatawa12 Avatar Optimizer (AAO) / TexTransTool / `lilNDMFMeshSimplifier`** on already-rigged Unity avatars so source FBX files and blendshape paths stay intact. Detailed Unity NDMF procedures live in [references/ndmf-optimization-ladder.md](references/ndmf-optimization-ladder.md).

## 1. Blender Structured Quad-Loop Reduction (Source-Side)

Never run blind global **Decimate** on a character head, hands, or deforming limbs—it destroys concentric joint loops, creates shading pinches, and corrupts blink, viseme, and cloth-drape shape keys.

1. **Freeze an immutable beauty master:** Save a read-only reference copy (with SHA-256 recorded) before reducing a single edge. All deviation checks measure against this frozen master.
2. **Protect critical regions first:**
   - Lock facial eye/lid/lash/mouth/viseme loops, neck-join rim vertices, and sharp silhouette edges.
   - Preserve concentric joint hinge rings (`>= 3` loops on elbows, knees, armpit U-gussets, wrists, knuckles, ankles, and diagonal pelvic briefs per [vaw-humanoid-topology](../vaw-humanoid-topology/SKILL.md)).
   - Protect UV island seams, custom split-normal edges, sharp/crease-marked edges (never dissolve or collapse them unless re-baking normals), and tight garment-clearance borders (waistbands, cuffs, garters, collars).
3. **Reduce structurally, largest non-critical budgets first:**
   - Dissolve redundant interior edge rings on broad hair ribbons, smooth coats, sleeves, leg warmers, and flat hidden interior faces (plantar sole interiors, interior scalp caps beneath hair) only when adjacent face normals stay within a low dihedral-angle threshold rather than blindly stepping by N, keeping quads intact instead of triangulating surfaces.
   - Maintain **`>= 92%` overall quads** (`>= 95%` on deforming skin, clothing, ears, and tails) and **`0` valence `>= 6` star poles** on bending creases.
   - Re-evaluate and verify every relative shape key (`blink`, `visemes`, facial expressions, garment drapes) on the reduced topology; never transfer deltas by stale vertex index.
4. **Verify quantitative fidelity before leaving Blender:**
   - Bidirectional BVH surface distance vs. the frozen beauty master: target **`<= 0.15 mm` median** and **`<= 0.60 mm` P95** across hero meshes.
   - Front silhouette IoU **`>= 99.5%`** at matched orthographic framing.
   - **`0`** non-manifold edges, winding errors, UV overlaps, or closed-eye/drape clipping regressions.
   - Garment and pose clearance vs. the frozen beauty master: **`0 mm` new interpenetration or clearance regression** across critical overlap and pose zones.
   - Export FBX with explicit smoothing groups (`mesh_smooth_type='SMOOTH_GROUP'` on Blender 5.x; `'FACE'` fallback on Blender 4.x) so Unity's **Blend Shape Normals = Calculate + Legacy** succeeds with zero missing-smoothing-group warnings or normal drift.

## 2. Unity Non-Destructive Optimization Ladder (NDMF)

Follow [references/ndmf-optimization-ladder.md](references/ndmf-optimization-ladder.md) in cheapest-win-first order:

1. **Auto-prune baseline:** Add **`AAO Trace and Optimize`** to strip unused bones, unused blendshapes, redundant components, and dead PhysBones automatically at build time.
2. **Cut Texture VRAM first (highest real-world FPS win):** Lower Unity `Max Size` by visual priority (`2048` hero face/outfit, `512–1024` shoes/small props, `128–256` masks, `32–128` MatCaps—each step down quarters VRAM). Remember **Crunch compression shrinks download size only, NOT GPU VRAM**, and adds decompression overhead; prefer sensible `Max Size` + clean BC7/DXT/BC4/BC5 formats (`< 75 MB` Good, `< 40 MB` Excellent on Desktop; for Quest/Android/iOS mobile builds, keep a separate mobile variant with `ASTC` compression and mobile rank budgets per [vaw-performance](../vaw-performance/SKILL.md)).
3. **Consolidate Skinned Meshes & Material Slots:**
   - Use **`AAO Merge Skinned Mesh`** for non-toggled meshes (match `Root Bone` and shared `Anchor Override / probeAnchor` to prevent head/body lighting seams; keep the blendshape-heavy face mesh separate unless chasing `Excellent`'s `1`-mesh cap).
   - Use **`TexTransTool AtlasTexture`** to group compatible materials (never mix opaque and transparent/cutout shaders in the same atlas group; verify in NDMF Optimizing-Phase Preview).
4. **Trim PhysBone Components, Transforms & Collision Checks:**
   - Merge direct sibling PhysBones with identical settings under the same parent GameObject via **`AAO Merge PhysBone`** (note that merged L/R ears or chains only grab one side at a time, and the generated wrapper root adds `+1` to `PhysBone Affected Transforms`).
   - Add distal tip bones to **`Ignore Transforms`** to cut `Affected Transforms` without removing base sway.
   - Deduplicate clothing colliders against body colliders and assign **only reachable local colliders** to each chain—collision checks multiply as `sum(affected_transforms × assigned_colliders)`.
5. **Cull Hidden Polygons & Simplify Last:**
   - Before culling, prove the area stays hidden in every reachable toggle, slider and pose combination. If uncertain, keep it. Use **`AAO Remove Mesh By BlendShape`**, **`Remove Mesh By Mask`**, **`Remove Mesh By UV Tile`** or **`Remove Mesh in Box`** only for permanently hidden faces. Recheck the processed body with removable layers off.
   - Only after culling hidden geometry, apply **`lilNDMFMeshSimplifier`** (free) or **`Mantis LOD Editor NDMF`** to the largest non-facial renderers, verifying silhouette and motion in Play Mode.

## 3. Verification Before Sign-Off

- Measure the **processed** avatar with VRChat SDK's `AvatarPerformance.CalculatePerformanceStats` (never estimate rank from source counts alone).
- Re-check closed-eye expressions, visemes, garment toggles, seated drape, dark-world lighting, and PhysBone motion after NDMF compilation.
- Keep source assets intact and leave publishing/uploading to the creator.

References: [VRChat Avatar Performance Ranking System](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/), [anatawa12 Avatar Optimizer](https://vpm.anatawa12.com/avatar-optimizer/en/), [TexTransTool](https://ttt.rs64.net/en/), and [kurikotw AvatarOptimize_ENG](https://hackmd.io/@kurikotw/AvatarOptimize_ENG).
