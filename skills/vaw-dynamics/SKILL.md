---
name: vaw-dynamics
description: "Use for VRChat PhysBone motion, cloth drape, collider fitting and contact interactions. Not for authoring seat animations or adding tracking hardware."
---

# Diagnose what moves the surface

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): replay the full movement and inspect the first bad contact and recovery after each fix. Don't certify motion from a still.

Inspect the avatar at its working scale. Record the chain root, simulated transforms, exclusions, endpoint, component version, limits, forces, radius curves, collision filters and actual collider references. Check the generated rig. Record whether another animator, constraint or bone also moves the same surface.

## Cloth that floats over the legs

1. Film rest → bend → sit → settle → stand from front and side. Use the same camera, scale and timed movement for each comparison. Test legs together, apart and one raised. Test direct hip and thigh motion with `Seated` false **separately** from a chair animation. Do not promise full-body tracking from a chair test.
2. Inspect weights on the visible hem, not only the waist. If the thigh rotates the cloth directly, increasing gravity cannot fully cancel that contribution. If the simulated chain moves but the hem barely follows, inspect skinning before increasing force.
3. On a duplicate, change one variable at a time: gravity and falloff, restoring force, hinge orientation, then the support surface. Check both the chain radius and collider shape. A long capsule can prop up the knee end even when the hip fits. Copy shared support before tuning one garment.
4. If weight repair is authorized, transfer only the affected band toward existing garment bones. Keep the waistband fixed. Smooth left-to-right changes so the center does not collapse between the legs. Preserve intentional folds, helper bones and shape keys.
5. Compare coverage **and** clearance. At fixed fractions along each thigh, sample several lateral points. Record uncovered samples separately; averaging only covered points can reward a skirt that rides up. Negative separation suggests penetration. Inspect folds visually because multiple surfaces can cross a ray.
6. Repeat at normal movement speed and wait for recovery. Reject a seated improvement that breaks standing, walking or a neighboring tail. Verify the real tracker setup with the wearer.

## Contact that misses or fires twice

Check sender and receiver transforms, effective size after scaling, matching tags, allowed participants, parameter name, type, local-only settings and the animator's exit path. For two spherical targets, compare center distance against the sum of radii. Increasing both can create an overlap. Test center, boundary, gap, release, disabled and rearmed states.

Drive the input directly to isolate the animator. Then move the actual sender through the receiver. These are different tests. Verify both self and permitted observer behavior without widening permissions. For optional items, check dedicated dynamics actually stop while hidden and recover on return.

References: [PhysBones](https://creators.vrchat.com/common-components/physbones) and [Contacts](https://creators.vrchat.com/common-components/contacts/).
