# Draw the movement before placing the loops

Use this exercise before committing a character to final topology. If the task is a local fix on a keyed asset, mark the same landmarks and diagnose the failure without changing vertex count or order.

## Block out from two views

1. Align the front and profile drawings at shared landmarks such as eye line, chin, shoulder, crotch, knee and ground contact. If the drawings disagree, choose which one governs each feature. Don't make the skull shallow to match a foreshortened drawing.
2. Block the large volumes with simple sections. At each landmark take width from the front and depth from the side. Rotate to three-quarter view. Check the spaces between the jaw and neck, arm and torso, and thumb and palm. A front tracing cannot tell you their depth.
3. Try the character's most important expressions and poses on disposable shapes. Keep a neutral reference and a rough extreme. Mark what changes shape, what must stay rigid and what must slide past another surface. Temporary outlines are design aids, not final deforming faces.

## Make an edge map

On the neutral mesh, draw four sets of marks with annotations or on screenshots:

| Mark | What to draw | What it decides |
| --- | --- | --- |
| Motion | Direction of stretch and compression across each bend | Orientation and spacing of rows |
| Crease | Solid line for a permanent rim, dashed line for a fold that appears only in motion | Where to hold an edge and where to leave space to compress |
| Travel | Furthest position of the lip corner, eyelid, knuckle or garment edge across the pose set | How far the uninterrupted patch must extend |
| Contact | Matching points on a lash and lid, cuff and arm, or glove and hand | Which surfaces should share motion, and which must slide |

Build the primary rings first. Count the edges on the two boundaries of each gap, starting at matched landmarks. Fill the unambiguous spans before solving transitions. For an equal count, line up the starting vertices before bridging: one offset can turn a straight seam into a spiral. For unequal counts, locate a low-strain area where loops can turn back. Don't send extra rows through the entire limb to reconcile a local mismatch.

**Example: twelve edges into ten.** Keep the inner elbow and outer elbow landmarks aligned. On a flatter stretch of upper arm, mark four adjacent spans that can feed two. Sketch the two continuing paths and turn the remaining pair back into the dense side. Rebuild that small patch. Check the resulting three- and five-edge junctions from a grazing angle and under flexion. If they dimple, move the transition along the limb or change the original section count. Don't collapse both paths into one star vertex. See the [illustrated reduction patterns](https://topologyguides.com/loop-reduction) for alternative layouts.

## Three worked deformation tests

### Elbow and shoulder

Pose the upper arm forward, sideways and overhead. Keep the sleeve hidden first. Track a row from chest over the shoulder to the back and a second through the armpit. If the armpit seals, check the loop route and joint pivot before adding rows. At the elbow, mark the compressed inside and the stretched outside. If the outside flattens but the inside is already crowded, add support to the outside patch rather than inserting another complete ring. Test again with the sleeve and a forearm twist.

### Hand and glove

Draw the wrist collar, thumb pad, finger bases and knuckle arcs. Build the finger tubes and connect the back of the hand to the knuckles before closing the webs. Leave the thumb web until you can see both the palm and the thumb's opposing motion. Check an open hand, a fist, a pinch and a cylinder grip. View through the gap between the thumb and index finger. If skin from the opposite finger pulls the web, inspect the source of the weights before adding geometry. Repeat in gloves. A raised knuckle may need a local patch on the back of the hand, not more cuts through the palm.

### Eyelids and mouth corners

Mark the corner travel in a wide smile, pucker, open vowel and asymmetric expression. Keep the surrounding ring patch large enough for that travel. Put density transitions beyond it. Match lash and lid landmarks at the corners and across the center; do not assume two curves meet because their endpoints do.

Check a blink at 0%, 25%, 50%, 75% and 100% in profile and three-quarter views. Inspect the lid margin, lashes and eyeball separately. Check a wink with gaze offset and a smile mixed with speech. Isolate a single key before diagnosing a combination.

A linear blend follows a chord between two positions, not the surface of an eye. If the midpoint sinks, test a corrected intermediate pose on a duplicate. If a separate corrective key is available, sculpt the **difference from the failing mix**, not a second full blink. Its contribution must fall back to zero at both endpoints. Confirm that the actual Unity driver can produce the intermediate result. A Blender modifier or driver visible in the viewport is not proof of a functioning avatar. If the target only drives one linear weight, revise the geometry or clearance and repeat the sweep instead of depending on an unbound corrective.

## Distinguish topology from skinning

Use the same pose and camera throughout. If a bend only looks good with Blender's **Preserve Volume** enabled, compare with it disabled and inspect the actual skinned mesh in Unity. Check the imported bone weights, renderer **Quality** and project skin-weight limit. Don't add rings to compensate for influences that the target drops. If a diagonal ridge appears only after export, inspect triangulation and normals first.

## Sources

- Blender Studio: [design and expression tests](https://studio.blender.org/blog/sprite-fright-sculpting-advice-for-production/) and [mapping retopology requirements](https://studio.blender.org/blog/live-retopology-at-bcon22/). Adapt the design method, not a film subdivision budget.
- Nicolas Poppek: [front and side blockouts](https://80.lv/articles/creating-a-2d-looking-fantasy-anime-style-character-using-an-n-gon-first-modeling-approach). Topology Guides: [animation alignment](https://topologyguides.com/modeling-for-animation), [hands](https://topologyguides.com/human-hand) and [moving poles](https://topologyguides.com/manipulating-edge-poles).
- [Blink arc demonstration](https://blenderartists.org/t/found-a-facial-rig-solution-in-blender-eyelids-blink-with-non-linear-shape-keys/1369811). Engine references checked 2026-12-20: Blender [shape key mixing](https://docs.blender.org/manual/en/latest/animation/shape_keys/introduction.html) and [Armature](https://docs.blender.org/manual/en/latest/modeling/modifiers/deform/armature.html), Unity 2022.3 [blend shapes](https://docs.unity3d.com/2022.3/Documentation/Manual/BlendShapes.html) and [skinning quality](https://docs.unity3d.com/2022.3/Documentation/Manual/class-SkinnedMeshRenderer.html).
