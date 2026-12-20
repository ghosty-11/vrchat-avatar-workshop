---
name: vaw-mesh
description: "Use to create or retopologize VRChat meshes in Blender, budget accessory geometry or fix weights, clipping, shape keys, UVs, normals and FBX reimport. Not for Unity-only material or menu work."
---

# Build and edit meshes for Blender and Unity

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): reopen the whole mesh, the worst join and the control after every fix. Don't approve unseen exports.

Work in a separate file. For existing meshes, use a licensed duplicate and [establish a control](#establish-a-control-for-existing-meshes). Trace merged meshes to their sources. Keep the export recipe. Do not replace an FBX with a processed mesh.

**Before exporting over an existing Unity asset**, follow the [FBX replacement and recovery checklist](references/fbx-reimport.md). Confirm the renderer actually uses that asset. Preserve the existing prefab, the FBX path and its `.meta` file. A successful import at a different path does not prove that the original references survive. Stop on unplanned hierarchy changes or missing overrides.

For construction from a reference, use [garments](../vaw-garments/SKILL.md) for fabric and layered fit or [props](../vaw-props/SKILL.md) for grips and mounts. If a highlight breaks or a bake shows diagonal seams, follow the [shading and bake tests](references/shading-and-bakes.md) before adding faces.

## Start with the fewest useful quads

For new work, [test the silhouette, sculpt the form and plan the paint](references/form-and-paint.md). Use primitives for blockout, not as finished anatomy. Retopologize the approved sculpt for motion. When the shape and fit pass, try texture and material changes before adding geometry for surface detail.

For every new mesh or authorized rebuild, start sparse. Keep the lightest layout that holds the reference silhouette, shading, fit and motion. Apply this rule to the mesh that will ship, not the sculpt you bake from. A high quad percentage says nothing about how many faces you need. Don't retopologize an existing asset during a fit, weight or material fix.

1. **Block out the shape.** Mark the outlines, openings, contact edges and bend axes in several views. Start with broad quads between those landmarks. For a sweep, choose the cross-section and the number of rings separately. A strip between two equal rings costs one quad per side. Count both sides of a mirrored pair and all repeated parts before adding a ring everywhere.
2. **Add density only where a test fails.** Check the outline from the front, side and three-quarter views at the intended viewing distance. Add local support for a visible corner, a collapsing bend or a gap. Ease changes in spacing across adjacent rows. Keep poles off creases and silhouettes. Preserve joint, eyelid, mouth and matching garment loops even when they look redundant at rest.
3. **Separate shape from shading.** If the outline passes but highlights break, compare smooth and custom normals under the same grazing light. Transfer normals only from a matching surface. Derive them from the new shape where the profile changed. Use the existing texture or normal map for fine seams and grain, not for a missing silhouette or contact edge.
4. **Challenge the density before final weights and shape keys.** On a copy, dissolve a suspect loop or lower one generator setting. Compare wireframes and shaded views at the same scale, then test the tightest fit and bend with a temporary rig if needed. Keep the cheaper version only if it passes. Restore support where it fails. Never run automatic global decimation. If no redundant span remains, stop.
5. **Check the exported cost.** Record source quads, evaluated triangles and Unity vertex and triangle counts separately. Inspect the triangulated result for pinching, broken UVs and unintended intersections. Repeat the motion and shading checks in Unity. If an import or pose test is unavailable, report it as untested.

**Example: a fitted pump.** Hold the toe curve and opening with local loops. Leave the broad sides sparse. If the reference shows a flat face toward the arch and a rounded back, carry that section into a softly squared heel tip instead of adding sides to a cylinder. Connect the heel to the sole rather than hiding a second cap inside it. Keep an independently moving strap separate. Test both ankles through flexion with and without stockings.

## Establish a control for existing meshes

1. Capture the target pose and the same view at rest. Record scene units, transforms, armature and modifier order, material slots, UV layers, split normals, shape key names and relative keys. In Unity record import settings, mapped bones, skinning limits, mesh assignments and animation references.
2. Export a **no-edit copy** with the established settings. Reimport to a scratch location. Compare in Unity at the same scale, sliders and pose. Check seams, root orientation, bind poses, visemes, blink and empty-but-required keys. Derive axes and unit conversion from this result, not a universal preset.
3. If vertices split at UV or normal seams, index order can change. Never apply a weight or delta array by index unless correspondence was verified. For a weight-only transfer compare each vertex's total influence by bone identity, not just the first slot. Reject ambiguous duplicate bone paths.

## Choose the smallest correction

- **Clipping at rest:** measure clearance along surface normals. Mask the local region, protect borders and move only the outer garment with a smooth falloff. Check the opposing side and the silhouette at a grazing angle.
- **Clipping only during motion:** compare the garment and underlying body weights at the same point. Transfer a small amount between the responsible groups, normalize and check the target's influence limit. Do not repaint an entire garment to fix one crease.
- **Clipping only halfway through a shape:** sample the combined deformation, not just the two extrema. Find the first failing interval. Adjust an existing shape or a supported corrective curve on a copy. If two independent controls can combine, test the corners and midpoint of the two-dimensional range.
- **Visible join:** distinguish a gap from a normal, tangent, UV, texture or lighting mismatch. Compare with a neutral material before moving vertices. Do not weld seams across shape keys as a first step.

## Return to Unity

Preserve vertex order for existing shape keys, intentional helper bones and material indices. Do not apply arbitrary modifiers to keyed meshes. Check scaling, normals, skin weights and shape import after the trial. On Blender-exported FBX assets with shape keys, never leave Unity's **Blend Shape Normals** on **Import** unless explicit deformed normal deltas were exported and verified: Blender's FBX exporter omits blendshape normal deltas, freezing rest `Basis` normals onto closed eyelids and deformed cloth and creating ghost shadow rings in cel shaders. Set **Blend Shape Normals** to **Calculate** (`ModelImporterNormals.Calculate`) first and then enable **Legacy Blend Shape Normals** (the Inspector hides the dropdown once Legacy is checked; in C# automation, set the internal `legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes` property via `SerializedObject` or non-public reflection) so Unity recomputes deformed normals without triggering VRChat SDK3's non-legacy Calculate blocker. A clean rest pose or Blender render does not establish a successful round trip: inspect closed-eye and deformed keys directly in Unity under the target shader and revert if an unrelated key changes.

References: [Blender shape keys](https://docs.blender.org/manual/en/latest/animation/shape_keys/index.html) and [Unity model import](https://docs.unity3d.com/2022.3/Documentation/Manual/FBXImporter-Model.html).
