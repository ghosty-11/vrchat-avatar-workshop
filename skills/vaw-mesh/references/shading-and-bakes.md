# Diagnose a broken highlight before adding geometry

Use a disposable copy. Keep the editable quad source, original normals, UVs and shape keys intact. Save a fixed front, profile and three-quarter view. For each comparison, change one variable and keep the same framing, scale and light.

## Find the layer that failed

| Test | Observation | Next action |
| --- | --- | --- |
| Solid black against a light background | A corner, gap or flat spot remains on the outline. | Change the profile or sample the curve locally. A normal map cannot move an outline. |
| Unlit base color with outlines off | A line remains inside the shape. | Inspect UV seams, texture padding, masks, duplicate faces and material assignments. |
| Neutral material with a moving grazing light, no normal map | A highlight breaks across an otherwise smooth panel. | Inspect winding, sharp edges and corner normals. Compare with plain smooth shading. |
| Normal map enabled | A diagonal or X appears across a quad. | Compare the bake triangles with the imported triangles, tangent basis and normal-map import settings. |
| Only at distance | A small bevel flickers or a seam turns dark. | Inspect island padding and smaller mip levels. Enlarge readable features or omit them. |
| Only during a pose | A surface folds, a seam opens or lighting sticks to the rest pose. | Inspect deformed triangles, weight limits and blendshape normals before repainting. |

## Choose how the edge should read

- **Hard accessories:** Start with the silhouette. Try one narrow bevel on the edges that catch light. Inspect tight corners for overlap and inconsistent width. Compare plain smoothing against hardened bevel normals or a Weighted Normal modifier that favors the broad panels. A flat patch should stay flat as the light moves. Avoid stacking methods without testing each one.
- **Continuous curved surfaces:** Move the profile points first. To keep highlights on a simplified surface, transfer corner normals from a smooth matching source with interpolated face mapping. Mask the region. Avoid the opposite wall of a thin shell. Keep purposeful creases distinct.
- **Changed profile:** If a round stem becomes a flat-front heel, stop borrowing round normals on that face. Derive normals from its new planes and fillets. Compare both sides under the same light. A painted stripe can hide the problem from one angle only.
- **Small relief:** Model a rim or hole when it affects the outline, contact or visible background. Bake an engraving, seam or embossed mark when only the surface direction needs to change. Check the result at target texture size, not only in the working image.

## Bake a clasp without neighboring imprints

1. Duplicate the finished low-resolution clasp. Set the intended sharp edges, UVs and normals. For a tangent-space bake, split the UVs at hard normal breaks and leave padding. The reverse isn't required: a UV seam need not be a hard edge.
2. Establish the triangle diagonals on an export copy before baking. Preserve those diagonals and normals through export. Check the imported mesh, not just the exporter settings. Do not apply a topology-changing modifier to the original keyed mesh.
3. Isolate the clasp and its detail source from the strap. Inspect the projection cage in cross-section. Extend it only far enough to capture the bevel. If a ray hits the wrong wall, separate the bake sets or change the local cage rather than inflating every ray.
4. A parallel raised plate with vertical walls can disappear in a normal bake. Give the source a sloped edge wide enough to occupy texels. If a real gap must remain open, keep it in the target mesh. Temporary bake caps belong only on the source copy.
5. In Unity, use the normal-map texture type. Compare the normal map off and on, near and far, in both neutral and final materials. If one side of mirrored detail looks inverted, check UV orientation and tangent conventions before flipping a channel for the entire asset.

**Keep or reject:** Include a matched view and the actual imported vertex, triangle and material counts. Reject a cheaper mesh if it introduces a visible flat spot, broken highlight, pose seam or new contact. If two versions look the same and animate the same, keep the simpler one.

## Sources

[Marmoset's baking examples](https://docs.marmoset.co/docs/tips-tricks/) illustrate slopes, hard edges, UVs, projection and triangulation. No specific baker is required. Blender manual, checked 2026-12-20: [Bevel](https://docs.blender.org/manual/en/latest/modeling/modifiers/generate/bevel.html), [Weighted Normal](https://docs.blender.org/manual/en/latest/modeling/modifiers/normals/weighted_normal.html) and [Data Transfer](https://docs.blender.org/manual/en/latest/modeling/modifiers/modify/data_transfer.html).
