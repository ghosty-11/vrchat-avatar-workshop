# Troubleshooting by symptom

Reproduce one failing case and keep one good case. Compare the same camera, scale and starting state. Each entry suggests a test, not a universal fix.

## The change disappears when Play Mode starts

Inspect the processed object and the exact slot or shape key that changes. Check for an object-reference swap as well as a numeric curve. Compare the state at rest, activation, hold, release and reset. If a clip supplies the old color on entry, editing the material again won't help. Isolate that clip and all return paths on the intended avatar. Preserve the timing of any fade.

## The texture is opaque now, or much too transparent

Compare the exported alpha channel before touching the shader. If alpha matches, inspect importer alpha source, mask packing, surface mode, cutoff, render queue and animated opacity. Check both backgrounds and the distant mip chain. A bright fringe on a dark background can be RGB under transparent pixels rather than incorrect coverage.

## The head and body match in flat light but not in a room

Rotate the light without moving the avatar. If the seam moves with the highlight, compare split normals, tangent basis and normal map orientation. If brightness changes across whole parts, compare probe anchors and shader lighting terms. Test one variable with the original albedo. A texture repaint can't fix a lighting discontinuity.

## A coat disappears when you look sideways

Turn the camera until only the sleeve is in frame. Compare the renderer bounds with the deformed sleeve, then check whether an optimizer merged or replaced the renderer. Separate CPU culling from shader clipping. Fit bounds to the full required motion, then repeat at the same camera edge. Don't copy dimensions from an unrelated rig.

## The fabric stands up when the wearer sits

Watch a front bone and the hem together. If the bone settles but the surface rises, check how much of the hem is bound to the thigh. If both rise, inspect the collider's far end, the collision radius and the hinge plane. Compare sitting through direct joint movement with a chair animation. Preserve a little slack over the knees and check the center fold from the front. [Detailed motion test](../skills/vaw-dynamics/SKILL.md).

## A slider clips halfway but the ends look fine

Hold the neighboring slider at its actual worn value. Sweep through the problem range from both directions. Capture the first contact and a nearby clean sample. If a garment changes thickness or intersects a second garment, don't use body deletion to hide a problem in a removable outfit. Test both garments alone and together.

## A hand stays curled after hiding a prop

Separate prop visibility from the hand pose. Check the appropriate playable layer, hand mask, tracking control and state exit. Disable the prop while holding a gesture, release the gesture and switch hands. An empty exit state may leave a different writer in control. Don't key every finger to zero if tracking should own the hand again.

## A gesture still changes the face with expressions disabled

Enable the setting **during** a gesture. A condition on the entrance alone leaves the active state running. Trace both hands and their combination states. Test a tracked neutral expression, speech without tracking, blink and tracking loss. Preserve finger movement independently.

## Turning one accessory off breaks another

Inventory shared sounds, colliders and constraints. A single clip can target two items. If the user wants one removed, split only the owned bindings and check remaining targets, transition conditions and nested menus. A helper transform can be referenced by a constraint even with no skin weight. Verify the surviving item first, during the change and after reset.

## The networked menu is correct locally but wrong remotely

Check saved values, sync flags, local-only logic, contact permissions, parameter encodings and platform-specific processing. Compare the final layouts after merging, not just authoring labels. A local animation test doesn't test synchronization; use a consenting observer and record the actual viewing platform.

## The editor bridge stopped responding

Check the selected project, compile state, pending operation and visible dialogs. A timeout does not mean an edit failed. Wait for the operation to finish and inspect the target once before deciding whether a retry is safe. Don't send the same write through a second bridge or accept a consent prompt for the creator.
