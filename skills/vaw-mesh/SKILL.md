---
name: vaw-mesh
description: "Use for VRChat mesh work in Blender, including weight painting, clipping, shape keys, UVs, normals and FBX reimport without breaking Unity prefab bindings. Not for Unity-only material or menu work."
---

# Preserve deformation through Blender and Unity

Work only on a licensed duplicate. Prefer the actual authoring file and its export recipe. If the effective Unity mesh is the product of a merge, find the contributing sources first. Do not overwrite an FBX with a processed mesh.

**Before exporting over an existing Unity asset**, follow the [FBX replacement and recovery checklist](references/fbx-reimport.md). Confirm the renderer actually uses that asset. Preserve the existing prefab, the FBX path and its `.meta` file. A successful import at a different path does not prove that the original references survive. Stop on unplanned hierarchy changes or missing overrides.

## Establish a control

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
