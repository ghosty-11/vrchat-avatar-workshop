---
name: vaw-anime-hair
description: "Build stylized anime and chibi hair in Blender 5.x for Unity/VRChat (lilToon, PhysBones): silhouette, crescent locks, normal transfer, Angel Ring, outline masks. Excludes groom hair."
---

# VRChat Anime & Chibi Hair in Blender (`lilToon 2.4.1`)

Use this procedure when building or overhauling stylized anime/chibi hair so it reads like a cohesive 2D illustration from `0°`, `45°`, `90°`, and `180°` instead of clumped tubes, heavy clinging slabs, or spaghetti ribbons.

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): reopen the whole hairstyle, roots and moving tips after each fix. Don't approve unseen results.

See [chibi creation](../vaw-chibi-character/SKILL.md), [mesh export](../vaw-mesh/SKILL.md), [surfaces](../vaw-surfaces/SKILL.md) and [dynamics](../vaw-dynamics/SKILL.md).

## 1. Plan the silhouette

Use the [design brief](../vaw-anime-design/SKILL.md) to choose which gaps frame the face. Test the [fringe shadow](../vaw-cel-shading/SKILL.md) before adding small locks.

For mesh bangs, curve sweeps, nape fit or a broken highlight, follow [hair construction and troubleshooting](references/hair-construction.md). Match the bare head and haircut in orthographic views. Treat the following chibi proportions, lock counts and clearances as starting examples, not requirements for other designs:

- **Front mochi-oval ratio:** `W / H = 1.12–1.18` (`H` = chin to bare crown); eye centers sit **55–62% down from crown** (lower half) with soft full lower cheeks and a gentle chin.
- **Side profile cranium:** Forehead-to-occiput depth **`0.88–0.96 W`**. Round the occiput smoothly into the nape — never extrude the back skull backward or dome the upper crown too high.
- **Hair envelope clearances:** Crown thickness **`0.04–0.07 H`** above bare skull; lateral temple clearance **`0.04–0.07 W`** per side. Add chibi volume **laterally before vertically**.
- **Black silhouette gate:** Render solid-black silhouettes at `0°`, `45°`, `90°`, and `180°` beside the reference sheet **before** painting highlights. Fix head shape, ear angle, side-bun seat, and sweeping hair contour here first.

## 2. Four-Layer Structural Hierarchy (Inside Out)

1. **Layer 0 — Opaque Scalp Base Cap:** Fit a smooth low-poly dome over the bare scalp (`+2–4 mm`) painted with a dark root gradient. Bury all lock roots into this cap.
2. **Layer 1 — Broad Outer Silhouette Masses:** Build wide sweeping curved crescent locks first. Overlap neighboring back locks by **20–35% of projected width** and maintain solid coverage through the upper **75%** of length. Group lower ends into **3–5 sweeping S-curve masses** with staggered split heights and endpoints — never evenly spaced independent fingers.
   - Where back costume details (bow, strap, tail root) are modeled underneath, drape the continuous back curtain cleanly with **`>= 15 mm` rest clearance** off back skin, sleeves, and tail.
3. **Layer 2 — Overlapping Bangs & Inward Cheek Locks:** Establish a clear center parting or master M-lock over the nose bridge, layered foreground-over-background so front locks cast soft depth onto under-locks. Curve cheek-framing locks **inward toward the cheeks** (never stiff vertical pipes; keep `90°` profile eyes unblocked).
4. **Layer 3 — Accent Wisps, Twin Buns & Ahoge:** Add thin stray locks (`~1/3` primary width) with lively S-curves breaking the contour, wrap loose wisps around compact twin buns (avoid oversized snail shells), and cap with a curved ahoge.

## 3. Choose the lock profile

[Start with the fewest useful quads](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads). Space rings farther apart on straight runs. Add them at changes in curvature, taper or bend, then check the silhouette and sway before repeating a lock across the head.

For a broad lock, try this eight-point crescent in a parallel-transport frame (`X` across width `W`, `Y` outward). Use a mesh strip instead when the fringe needs a precise cutout:

```python
# Normalized (x, y) / W: 149-deg outer ridge, concave underside, beveled edges (5.56:1 W:D)
PROFILE = [
    (-0.50,  0.00), (-0.40,  0.05), (0.00,  0.16), (0.40,  0.05),
    ( 0.50,  0.00), ( 0.40, -0.02), (0.00,  0.06), (-0.40, -0.02),
]
```

- **Aspect ratio:** This example is `5.56:1`. Match the reference in cross-section before adding sides.
- **Smooth taper:** Scale `X` and `Y` together along normalized arc length `t` via `(0.0, 0.85), (0.20, 1.00), (0.65, 0.72), (0.90, 0.26), (1.00, 0.00)`.
- **Pointed tips:** End the final nonzero ring at one apex vertex, not a collapsed ring. Bury roots tangentially in the cap. Inspect for gaps in motion.
- **Straightened vertical strip UVs:** Seam along the concave underside center edge; straighten islands (`U` perimeter `0..1`, `V` arc length `0..1` root→tip) so one 2048² atlas drives smooth gradients, fiber strokes, and consistent highlight height.

## 4. Blender 5.3.1 → Unity Custom Normal Transfer

If the crown shades as separate stripes, compare plain smoothing with this transfer on a duplicate:

1. Create a smooth, outward-facing **hair-envelope ellipsoid proxy** matching the finished outer hair volume (not the naked skull). Apply scale and smooth-shade both meshes. Do **not** use removed `Mesh.use_auto_smooth`.
2. Add a `DATA_TRANSFER` modifier (after topology modifiers, **before** `ARMATURE`; avoid modifier baking on shape-key meshes):
   ```python
   m = hair.modifiers.new("DomeNormals", "DATA_TRANSFER")
   m.object = dome_proxy
   m.use_loop_data = True
   m.data_types_loops = {"CUSTOM_NORMAL"}
   m.loop_mapping = "POLYINTERP_NEAREST"
   m.mix_mode = "REPLACE"
   m.mix_factor = 0.75  # ~0.65 bangs, ~0.85 crown/back
   ```
   Fade transfer vertex-group weights toward free lower tips so distant proxy projections never flatten sculpted lower waves.
3. Apply `DomeNormals` on the export duplicate, assert `hair.data.has_custom_normals` is `True`, and exclude `dome_proxy` from FBX (`use_selection=True`, `mesh_smooth_type='SMOOTH_GROUP'` on Blender 5.x or `'FACE'` on Blender 4.x, `use_custom_props=False`, `add_leaf_bones=False`).
4. To retain custom base normals, use `ModelImporterNormals.Import`. Check blendshape normals separately.

## 5. `lilToon 2.4.1` Hair Shading & `VRCPhysBone` Layering

- **Outline-width masking (kills interior spaghetti lines):** Dedicated hair material with Outline enabled; bind `_OutlineWidthMask` (UV0 red channel, **sRGB OFF**). Paint interior lock overlaps/root seams **`0.00–0.15`** and exposed outer silhouettes/tips **`0.90–1.00`** (reserve unique UV space where mask values differ).
- **Angel Ring (`Tenshi no Wa`):** `_UseMatCap = 1`, `_MatCapBlendMode = 1` (`Add`), `_MatCapBlend = 0.15–0.30` with a black-background Angel Ring MatCap; suppress underside glare via `_MatCapBlendMask`. Require one continuous glossy band across adjacent crown locks.
- **Inner depth:** `_UseShadow = 1`; tint `_Shadow2ndColor` to muted cool hair shadow (`alpha = 0.15–0.25`) to darken Layer 0 cap & under-locks.
- **2-tier `VRCPhysBone` v1.1 (`Integration Type: Advanced`):** Skin neighboring locks to **shared sibling chains** with matched pivots, lengths, and rest arcs (not one bone chain per strand). Set inner layer stiffer (`Stiffness 0.65–0.75`) and outer softer (`0.45–0.55`, shared `Pull 0.45`, `Momentum 0.20`), add Head/Neck/Chest colliders with conservative limits, and test yaw, nod, and crouch recovery.

## 6. Verification Checklist

1. Compare solid silhouettes and lit renders at `0°`, `45°`, `90°` and `180°` with the design.
2. Check for exposed roots and degenerate tips. If you used custom normals, confirm they survive import.
3. Inspect the nape, shoulders and accessories in motion. Check the highlight and outlines during a camera orbit.
