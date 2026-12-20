# Build bangs, back hair and highlights in Blender

Keep an editable master. Work on one representative group before duplicating it around the head. Use the character sheet to set proportions. A hairstyle change is not permission to reshape the skull.

## Draw the haircut before the strands

1. On a head proxy, mark the part, crown, temples, ear roots, cheek ends and nape. Draw arrows for the sweep and mark where the hair leaves the skull. Add the shoulder and collar silhouettes. Draw the gaps that need to stay open around eyes and accessories.
2. Block the major shapes in solid color: fringe, side masses and back curtain. If you hide the small locks, is it still the same haircut? If not, fix the large forms first.
3. Match the front outline, then set the profile depth. Check a three-quarter view and the view from above for a shelf over the forehead, a hollow crown or gaps between layers. Inspect both sides before introducing intentional asymmetry.
4. Split a mass only where the reference needs a visible overlap, negative space, change of direction or independent motion. Vary where neighboring tips split and end. Leave quiet areas between accents.

## Two ways to build a lock

### Mesh strip for a graphic fringe

Start from a plane facing the front reference. Mark the part and the principal peaks and valleys of the fringe. Cut across its width to separate large lobes. In side view, bend the strip around the forehead. Add rows down the length only where depth, taper or motion needs them.

Cut a smaller lock from the broad shape or build one on top. If it shares a bone with the underlying lock, align the bend rows. If it must move separately, leave it free. Do not weld neighboring tips because they overlap in the front view. Inspect the underside with backface culling on. Return only the visible edge or give the lock a shallow wedge if the camera can see through it.

### Profile curve for a sweep, curl or ponytail

1. Make a separate flat profile in its **local XY plane**. For a broad lock, use a shallow convex ridge and a flatter underside. Use a closed profile where both sides are visible. An open ribbon needs an explicit underside or a tested rendering solution.
2. Create a 3D Bézier path from root to tip. Under **Geometry → Bevel → Object**, assign the profile. Start with points at the root, main change of direction and tip. Work from large curves to small kinks, not a row of equally spaced handles.
3. Set width with control-point radius and orient the ridge with **Tilt**. For a flipping ridge, inspect path direction, twist method and tilt before inserting more points. Try **Minimum** as a starting twist method, not a cure for a reversed spline. If a taper object overrides radius edits, check **Taper Radius**.
4. Check root, widest section, turn and tip in cross-section. Change path resolution to smooth the sweep. Change the profile to smooth its perimeter. Lower one at a time and inspect the evaluated mesh. With multiple profile objects, convert each export copy to mesh before joining. Never join away the distinct profiles on the master.
5. Finish the tip deliberately. For a pointed closed lock, stop at a small nonzero ring and connect it to one apex. For a blunt graphic lock, shape the cut edge instead. Inspect for doubled vertices, twists, pinched triangles and visible root caps.

## Build the nape and long layers

Keep the short underlayer tangent to the skull until it reaches the nape. Let the longer outer mass bridge the collar and then fall. Inspect a cutaway with the outer curtain hidden. If an inner tip points backwards in midair, adjust its last tangent and the previous bend together. Moving just the tip often leaves a hook.

Mirror the broad layout if useful. Author the center-back lock independently if mirror clipping pulls it into a crease. Rotate copies around the crown, then vary depth, taper and spacing. Check the empty space between hair and shoulder in profile with the arms lowered. Check contact again when the wearer turns, looks up and crouches. Fix a poor rest shape before increasing physics stiffness.

## Isolate shading problems

Use one fixed light and orbit the camera. Then hold the camera still and move the light. Compare flat color, diffuse shading, outlines and highlights separately on an unshared material.

| Symptom | First experiment | Keep the result only if |
| --- | --- | --- |
| The silhouette looks like tubes | Widen and flatten the large profiles. Remove small parallel locks from the trial. | The mass reads in solid black from the side as well as the front. |
| Each lock casts its own bright stripe | Compare ordinary smooth normals with partial transfer from a proxy of the outer mass. Exclude the underside and taper the influence near free ends. | The broad highlight connects without flattening intentionally separate curls. |
| The highlight climbs off the bangs when the camera pitches | In lilToon, test a front-projected second UV set and blend only its vertical coordinate into the MatCap. Check that the channel is available and survives export and processing. | The band stays on the intended region without sliding onto the nape or crossing a mirrored seam. |
| The band looks like a plastic helmet | Mask the MatCap using the painted highlight region, leave breaks at selected locks and reduce the underside contribution. | Fine strokes remain legible without a solid white strip at distance. |
| Dark lines split the interior | Disable outlines for comparison. If that fixes it, mask hidden edges and keep the exposed contour. | Outer tips still read against light and dark backgrounds. |

Do not change the base mesh normal import setting to fix a blendshape-normal problem. Test open and closed eyes separately under the bangs. Preserve the existing UVs if a free channel isn't available.

## Motion check

Group locks that share their root, bend and timing. For several children under a stationary common root, compare VRChat PhysBone **Multi-Child Type → Ignore** with the existing setting. Check that each chain has a usable segment. A single root or a root with only direct child tips needs an endpoint position. Exclude unrelated children such as rigid pins. A shared chain saves work only if the locks keep their intended motion.

Test rest → rapid turn → stop → nod → crouch → recover. Look for an exposed scalp, drifting pin, lagging accent, flipped tip or trapped lock. Record the first bad pose, not just the final frame.

## Further study

[しぐにゃも's hair highlight study](https://signyamo.blog/liltoon_hl/) shows how vertex normals affect a MatCap band. For directional sheen instead of a painted band, compare [lilToon anisotropic reflections](https://lilxyzw.github.io/lilToon/ja_JP/reflections/anisotropy.html). Both sources are in Japanese. Check the installed shader before using a control.

Artist workflows: [CG Cookie on primary and secondary shapes](https://blog.cgcookie.com/posts/how-to-model-hair-in-blender/), [六色 on mesh bangs](https://note.com/rikuhayasaka/n/n0ca6ed441394), [しぐにゃも on profile curves](https://signyamo.blog/3d_front_hair/), [みずの on back hair](https://note.com/mizunovrcnote/n/na0b76d8edb03) and [painted MatCap masks](https://note.com/mizunovrcnote/n/nbd1502d82389). The Japanese articles illustrate different solutions, not one required cross-section.

Tool references checked 2026-12-20: Blender [profile, taper and tilt](https://docs.blender.org/manual/en/latest/modeling/curves/properties/geometry.html) and [resolution and twist](https://docs.blender.org/manual/en/latest/modeling/curves/properties/shape.html), [lilToon MatCap and UV1](https://lilxyzw.github.io/lilToon/ja_JP/reflections/matcap.html) and [VRChat PhysBones](https://creators.vrchat.com/common-components/physbones/).
