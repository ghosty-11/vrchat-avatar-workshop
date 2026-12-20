---
name: vaw-props
description: "Use to model VRChat props and accessories in Blender: bottles, hand grips, hairpins, buckles and charms. Not for attaching an existing prefab or changing only its toggle."
---

# Build a prop around its contact points

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): after every fix, inspect the full pose and follow the limb into the grip or mount at close range. Don't approve unseen contacts.

For an existing item, use [attachment](../vaw-outfits/SKILL.md) or [controls](../vaw-controls/SKILL.md). For original geometry, use a private copy of the actual hand, hair or garment as a scale reference. Keep the reference out of the prop export.

For an original design, echo one [shape or accent from the wearer](../vaw-anime-design/SKILL.md) in a functional part such as a clasp. Compare the [material highlights](../vaw-cel-shading/SKILL.md) with the costume. Check the prop in the hand and next to the face, not only on a turntable.

## Establish the fit

1. Save a fixed view beside the reference. Block the outline in front and profile. Compare the silhouette at the distance where another person will see it, not only in a modeling close-up.
2. Mark the contact patch, the space that must stay open, and the part that may move. Decide what drives each part. A buckle frame stays rigid, a strap bends and a hanging charm pivots at its eyelet.
3. Choose a repeatable attachment frame. For a held item, use a hand socket with a separate grip offset. Keep the artwork on a child so moving the grip doesn't require repainting animation curves. Preserve any established pivot or animated path on an existing rig.
4. Prototype the most restrictive pose with simple geometry. If the fingers cannot wrap the handle, adjust its cross-section or socket now. Don't sculpt a polished prop first and distort the hand to fit it.

## Choose a construction route

[Check the untextured silhouette](../vaw-mesh/references/form-and-paint.md) before engraving or painting. A cylinder can describe a round opening, but it doesn't define the shoulder, grip and base of a particular bottle. See [Yuriy Drobot's study of a brooch and lantern](https://80.lv/articles/creating-a-fantasy-character-with-a-whimsical-lantern-intricate-clothing) for how a small prop can support the overall design.

### Bottle, cup or vial

1. Draw one open side profile in a plane through the local rotation axis. Place points at changes of slope: base, shoulder, neck, lip, inner return. For an open vessel, leave the mouth clear. If the viewer can see inside, continue down the inner wall to an inner floor. Don't create coincident inner and outer faces.
2. Revolve the profile with Blender's **Screw** modifier: choose the intended axis, `360°`, zero screw height and one iteration. Match viewport and render steps for comparison. Check the closing seam. Merge points on the axis only where you intend a cap; inspect the resulting fan and winding.
3. Test the smallest radial count that preserves the rim and moving highlight. Add points to the profile for a sharper shoulder, not more radial steps. Give the grip area clearance for a glove if the user can wear one.
4. Put the longitudinal UV seam away from the label. Test a checker and readable lettering in the intended hand. Check the label from the observer's view after mirroring. Prefer a painted label to a nearly coincident second cylinder.
5. Pose the palm first, then the thumb opposite the finger pads. Check the web of the thumb, each fingertip and the wrist during grip, tilt, return and release. A cup supported from below has different contact points from a bottle held at its neck. Test the object off as well: no residual grip or orphaned effect.

### Hairpin, brooch or fitted badge

1. Trace the visible shape with a few broad faces. Build a separate, shallow mounting surface. Put curvature into the backing, not the embossed front, unless the design calls for a flexible badge.
2. Isolate the supporting patch on a temporary target. On the backing, try **Shrinkwrap → Project** along one local direction with a finite distance limit and small offset. Check for misses and hits on the far side. In profile, the backing should touch the intended surface without a floating edge.
3. Choose the moving owner. A pin on a rigid cap can follow the head. A pin on a swinging lock needs a matching moving support or a different placement. Don't add a second constraint to compensate for the wrong owner.
4. Test head turns, nods and recovery with hair motion active. Inspect from above and behind. Check that the attachment doesn't become an unintended simulated branch.

### Buckle, clasp or hanging charm

Build the frame around the opening rather than drawing a dark hole. Check the strap's thickness and path at the tightest bend. Keep an actual opening if the strap, light or background must pass through. Bevel only edges that change the outline or catch a readable highlight. Bake shallow engraving and paint tiny stitching. For relief that vanishes at distance, [check the bake and shading](../vaw-mesh/references/shading-and-bakes.md) before adding geometry.

For a dangling part, put its pivot at the suspension point. Check the swept volume against the face, clothing and nearby accessories. Keep independent motion separate. For fixed joins, remove redundant buried faces only if no pose, toggle or alternate view will reveal them.

## Verify in the target project

If using Modular Avatar Bone Proxy, **As child at root** aligns to the target, while **As child keep world pose** preserves the fitted position and orientation. Check the processed transform and scale. Do not parent and proxy the same attachment independently.

Compare the editable model and imported mesh for scale, pivots, UV seams, material slots and triangle counts. Exercise motion, gestures, toggles, dedicated physics and reset on a disposable copy. Report which views and states you tested. Preserve unrelated hand expressions and shared colliders.

## Sources

Artist breakdowns: [Anastasia Shedu on scale and fixed views](https://80.lv/articles/toro-spirits-making-a-hand-painted-prop-in-blender-and-3d-coat) and [Valeria Gerontopoulos on bottle proportions](https://80.lv/articles/creating-stunning-potion-bottles-in-zbrush-marmoset). Tool references checked 2026-12-20: Blender [Screw](https://docs.blender.org/manual/en/latest/modeling/modifiers/generate/screw.html) and [Shrinkwrap](https://docs.blender.org/manual/en/latest/modeling/modifiers/deform/shrinkwrap.html), [Modular Avatar Bone Proxy](https://modular-avatar.nadena.dev/docs/reference/bone-proxy) and [VRChat PhysBones](https://creators.vrchat.com/common-components/physbones/).
