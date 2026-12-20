---
name: vaw-garments
description: "Use to model VRChat clothes in Blender: cut panels, shape skirts and sleeves, sculpt folds and transfer weights. Not for fitting a ready-made prefab or tuning physics alone."
---

# Build clothing that moves with the wearer

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): reopen the silhouette and check cuffs, hems and adjacent layers through the worst bend after each fix. Don't approve unseen poses.

Start with a working copy of the intended body, its rest pose and the combinations the wearer can actually select. For an existing compatible outfit, use [outfit assembly](../vaw-outfits/SKILL.md). For drape that fails only with simulation, use [dynamics](../vaw-dynamics/SKILL.md). Don't remove skin to pass a fit test.

For an original costume, choose a [shape and color hierarchy](../vaw-anime-design/SKILL.md) before cutting panels. Decide which fold should change the outline and which should appear only as a [cel shadow](../vaw-cel-shading/SKILL.md). Compare the costume with removable layers hidden.

## Cut the garment before sculpting wrinkles

1. On front and side views, mark the **supports** (shoulder seam, belt, cuff), **pulls** (fasteners, raised arm), **compression** (inside a bend), **free edges** and **contacts** (thigh, bag, chair). Repeat on the most demanding pose. A crease that only exists in that pose should not dominate the neutral mesh.
2. Choose a construction method. For a fitted sleeve, duplicate a permitted patch of the body on a working copy, simplify nonessential features and reshape the silhouette. For a hanging skirt or apron, draft a separate panel. Match the body at the support, not down the whole panel. Never inherit a limb-shaped cavity in a loose skirt.
3. [Start sparse](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads). Run rings around fitted bends and rows along hanging ridges. Leave room for the layer underneath. Return exposed hems inward a short distance. Inspect the opening from below: don't bridge across the space a limb must pass through.
4. Check the black silhouette, then the untextured surface in grazing light. If the panel still reads as painted on, change its free edge or how it bridges between supports before painting more shadows.

## Give each fold a cause

| Region | Build first | Avoid |
| --- | --- | --- |
| Belted apron | Fix the upper corners. Let a shallow hanging arc cross the center. Fade a diagonal pull into the loose panel. Leave some quiet fabric. | Projecting every skirt ridge into the apron or floating the entire panel outward. |
| Full skirt and frill | Sketch a few large hem waves. Carry their ridges upward with decreasing depth. Gather the frill along its actual seam. Check the underside of each trough. | One sine wave at every height, or a second identical wave for the trim. |
| Puffy sleeve | Set a broad upper volume between the shoulder and cuff. Gather excess at the cuff. Compare the compressed inner elbow with the stretched outside. | Baking a bent-elbow crease into the straight arm. |
| Fitted stocking | Put enough rows at the ankle and top edge to follow the skin. Confine a strap pull to the fastener and fade it along the cuff. | Raising the entire cuff or moving the fastener to hide a local gap. |

Use larger, less frequent changes for a stiff panel than for thin gathered fabric. For a fold study in Blender, mask the support on a disposable, evenly spaced mesh and use the cloth sculpt tools. Keep this study separate. Rebuild only the folds that change the contour, contact or broad shadow. Put fine weave and stitching in the surface treatment.

## Transfer weights only where the match makes sense

1. With dynamics off, align the garment and source in the same rest space. Isolate plausible donors: the same arm, not the nearby torso; one leg, not both. Protect rigid parts, dedicated cloth chains and intentionally different weights.
2. For close-fitting areas, try Blender **Data Transfer → Vertex Groups → Nearest Face Interpolated** on a duplicate. Select the intended groups by name. Limit the transfer with a destination mask and **Max Distance**. A distance limit alone cannot distinguish touching surfaces.
3. Inspect sample points at armpits, between legs and along inner returns. Check the source face, its facing direction and the actual bone names. Reject a near point on the wrong side. Pair a turned-under hem with its corresponding outer edge rather than trusting its inward normal.
4. On unmatched spans, paint or interpolate from trusted neighbors along the same panel. Keep deliberate boundaries. If an island has no trustworthy samples, assign its intended motion explicitly. Normalize deform weights, check for unweighted vertices and inspect the strongest influences after import. This manual workflow does not implement a weight-inpainting solver.
5. For a rigid shoe with a flexible opening, keep the sole and heel on the foot. Blend only the moving rim toward the stocking's ankle motion. Compare both ankles independently. If the heel bends, the transfer reached too far.

## Locate the first failure

Test rest → halfway → extreme → recovery at the same scale. Repeat with base layers on and off, then with dynamics enabled. For skirts, include direct hip and thigh bends without a seat parameter. Record exposed intersections separately from hidden seam returns. Check coverage as well as collisions.

- **Fails at rest:** inspect panel depth, thickness and accidental projections.
- **Fails only in motion:** compare bend rows and weights before increasing clearance.
- **Fails only after import:** check bone mapping, influence limits, shape keys and the evaluated triangles.
- **Fails only with dynamics:** inspect chain ownership, radius and colliders before moving the mesh.

## Sources

Artist studies, adapted for real-time geometry: [miyuli on fabric and pulls](https://www.clipstudio.net/how-to-draw/archives/157926) and [Martina on skirts, sleeves and frills](https://www.clipstudio.net/how-to-draw/archives/162106). For the underlying transfer method, see [Abdrashitov et al., SIGGRAPH Asia 2023](https://www.dgp.toronto.edu/~rinat/projects/RobustSkinWeightsTransfer/preprint.pdf). Blender manual, checked 2026-12-20: [cloth sculpting](https://docs.blender.org/manual/en/latest/sculpt_paint/sculpting/introduction/cloth_sculpting.html) and [data transfer](https://docs.blender.org/manual/en/latest/modeling/modifiers/modify/data_transfer.html).
