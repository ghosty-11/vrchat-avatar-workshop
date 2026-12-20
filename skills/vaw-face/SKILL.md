---
name: vaw-face
description: "Use for VRChat facial expressions, gesture suppression, eye look, tracking conflicts, blink and viseme fallback. Not for building a body rig or calibrating hardware."
---

# Give each face signal a clear owner

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): replay from neutral through the expression and back after each fix. Watch the full face and inspect eyes and mouth up close. Don't approve an unseen state.

Identify how this avatar works: descriptor mapping, animation clips, a tracking package or a combination. Inspect the built result, not only the vendor prefab. Do not assume support for tracking, eyes, a humanoid head or a particular shape-key naming convention. Skip unsupported features explicitly.

## Capture neutral

Record the creator's intended rest face in Edit Mode. Compare the same camera at runtime with neutral hands, no speech, no contacts and zero tracking input. Check stored expression values and startup states. A zero input can still mean a blend tree has a nonzero output. Preserve deliberate asymmetry.

List which mesh, key, layer, mask, behavior and input can affect the eyelids, pupils, brows, cheeks, jaw and tongue. Include inactive meshes and alternate variants. [VRChat face tracking](https://creators.vrchat.com/avatars/face-tracking/) can drive multiple renderers independently of animator curves. Don't delete a key because no clip targets it.

## Test priority explicitly

| Condition | Expected observation |
| --- | --- |
| Tracking absent, neutral hands | Intended resting face. Speech and blink still work if supplied. |
| Tracking absent, both hands in turn | Each mapped expression enters and returns without residue. |
| Tracking active, gesture faces suppressed | Fingers still pose. Hands no longer overwrite tracked channels. |
| Suppression switched during an expression | Expression influence releases immediately or through the intended transition. |
| Tracking lost and restored | The documented fallback takes over. Tracking resumes without a stuck smile or squint. |

A menu label such as **Expressions Off** is not proof. Verify the parameter reaches every relevant left, right and combined-hand writer. A gate that prevents entry but cannot exit an active state is incomplete. Do not zero all facial keys to release one writer.

## Check speech

On a new or reimported Humanoid FBX, check **Rig → Configure → Mapping → Head → Jaw**. If Unity mapped a hair or accessory bone, clear the slot, not the bone. Leave it empty for a blendshape-only face with no jaw driver. [VRChat's Jaw Flap Bone mode](https://creators.vrchat.com/avatars/creating-your-first-avatar/) needs the actual jaw. Verify the descriptor and any intentional jaw animation before changing the mapping. Apply, reopen and test that speech doesn't drive the hair.

If the descriptor uses visemes, step through each mapped key including silence and rounded vowel shapes. Test speech while blinking, smiling and changing gestures. Confirm lip sync on a device **without** face tracking. If another system owns the jaw, test that path instead. Include mouth-interior pieces and their material assignments in side views.

When closed-eye shapes (`blink`, wink, smile, chevron/scrunch) look smooth in Blender yet show an open-eye outline ring or horizontal shading crease in Unity, check the FBX Model Importer's **Blend Shape Normals** rule in [FBX replacement and recovery](../vaw-mesh/references/fbx-reimport.md) (set **Blend Shape Normals** to **Calculate** before checking **Legacy Blend Shape Normals** on Blender exports that omit blendshape normal deltas; checking Legacy hides the dropdown in the Inspector).

Record which inputs were simulated. Only report hardware or network verification when observed with that hardware or a consenting observer.
