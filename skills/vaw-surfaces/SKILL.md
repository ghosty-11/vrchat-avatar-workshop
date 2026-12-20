---
name: vaw-surfaces
description: "Use for VRChat texture painting, recoloring, opacity, material resets, seams and rendering differences in GIMP and Unity. Not for geometry repair or whole-project compression changes."
---

# Find the layer that changes the pixels

Run [preflight](../vaw-preflight/SKILL.md) before asset edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): reopen exported pixels, inspect the seam and the whole rendered surface at distance after every fix. Don't approve unseen results.

Start from the assigned renderer slot in the affected state, not the most likely filename. Compare Edit Mode, processed Play Mode and the target platform. Record shader, keywords, surface mode, queue, main texture, masks, tint and importer overrides. Inventory other consumers before changing a texture or material.

For an intentional palette change, [compare neighboring colors](../vaw-anime-design/references/color-and-value.md). If a problem follows the light or camera rather than the painted pixels, use the [cel-shading test](../vaw-cel-shading/references/light-test.md). Don't redesign a material to fix a missing alpha channel.

## Paint a new surface

Use the [form and paint exercise](../vaw-mesh/references/form-and-paint.md) to decide what belongs in geometry, normals or color. Compare unlit base color, then the target material under changing light. Reserve a crisp edge or saturated accent for the intended focal point. Vary seam strength with the construction and leave broad areas of quiet color. If a cue disappears at a distance, adjust its placement, width and neighbors before increasing resolution.

For skin, compare the design in neutral and colored light. [Nanniimo's skin study](https://www.clipstudio.net/how-to-draw/archives/161037) illustrates reflected color. Treat the drawing as a reference, not a reason to paint a fixed room light onto the avatar.

## Recolor without losing transparency

1. In GIMP, duplicate the source and keep the original visible as a comparison layer. Inspect alpha separately. It may store opacity, a cutout, gloss or a packed mask. Identify the shader's use before painting.
2. Select the intended region with a mask. Lock alpha for RGB-only edits; keep detailed shading rather than filling the whole silhouette. Preserve a layered XCF outside the imported texture directory.
3. Export a new texture. Reopen it, compare dimensions and alpha against the original and inspect both over light and dark backgrounds. For exact preservation, compare alpha channels using Difference and inspect the histogram. Nonzero differences require an explanation.
4. In Unity, compare [texture import settings](https://docs.unity3d.com/2022.3/Documentation/Manual/texture-type-default.html). Use color sampling for albedo, linear sampling for numeric masks and the correct normal-map type for normals. Check the active platform override. Do not turn on alpha dilation for arbitrary packed data.
5. Assign only the trial material. Compare the same camera and light at portrait, arm's length and distance. For blurry detail compare Kaiser against Box mip filtering and check for shimmer. Keep the better measured result, not one blanket preset.

## Diagnose a runtime reset

If a material looks correct until the control activates, inspect the processed renderer's slot, material swaps and animated properties. Look for individual red, green, blue and alpha curves, including reset, intermediate and exit clips. A white animation key can override a dark material. Keep the fade's time, tangents and endpoints unless the request changes them. Change only a private owner and replay the whole cycle.

For a seam, compare unlit color first, then lighting, normals and probe anchors. Include disabled renderers when checking generated copies. Anchor and bounds choices must fit the actual rig and largest motion. Verify culling near the camera edges. Preserve intentional differences between transparent layers, outlines and opaque materials.

## Tactile detail without extra triangles

If a bevel looks wavy, an X appears across a quad or a hard edge shows a seam, [isolate geometry, normals and baking](../vaw-mesh/references/shading-and-bakes.md) before increasing texture size.

When knitwear, fabric pleats, lace, or brushed fur needs richer surface read under cel shaders (`lilToon`) without adding geometry, author a subtle **tangent-space normal map** (`Texture Type: Normal Map`, linear/sRGB off, gentle bump scale) paired with delit albedo. Keep normal relief soft enough that cel-shadow boundaries stay smooth in portrait and 3/4 views rather than turning noisy or realistic.
