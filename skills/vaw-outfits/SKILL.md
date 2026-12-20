---
name: vaw-outfits
description: "Use for fitting a compatible VRChat outfit or attaching a rigid prop with native Unity, Modular Avatar or VRCFury. Not for sculpting, skeleton conversion or animation-only repairs."
---

# Attach without taking over the rig

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): after each fix, inspect the processed outfit, attachment and uncovered body through movement. Don't approve an unseen toggle state.

Start from a confirmed descriptor and a restorable duplicate. Keep the vendor source unchanged. Read the item's own setup instructions and inspect its existing components before adding any.

If the item does not exist yet, start with [garment construction](../vaw-garments/SKILL.md) or [modeling props and their mounts](../vaw-props/SKILL.md). Return here to attach the finished item.

## Choose one attachment method

For the difference between attaching an object to one bone and merging a skinned outfit, see Modular Avatar's [advice for outfit creators](https://modular-avatar.nadena.dev/docs/distributing-prefabs/for-outfit-creators).

| Item | First action | Stop condition |
| --- | --- | --- |
| Rigid pin, glasses or tool | Find the actual socket or mapped bone. Position a copy using front and grazing views. | Attachment intersects a moving surface, or a constraint already owns it. |
| Skinned outfit built for this body | Compare bind pose, scale, bone references, body sliders and existing links. | Bone names agree but rest orientations or proportions differ. |
| Item carrying a build processor | Trace its existing armature, shape and menu operations. | Two systems would write the same property. |

- **Native Unity:** preserve working skin bindings. Parenting a skinned renderer under a bone does not remap its bone array. Never replace a skeleton on the strength of matching names alone.
- **Modular Avatar:** on the compatible outfit instance, use [Setup Outfit](https://modular-avatar.nadena.dev/docs/tutorials/clothing) if it is not already configured. Inspect Merge Armature and any Blendshape Sync mappings. Keep accessory-only chains and attachment points.
- **VRCFury:** inspect [Armature Link and Blendshape Link](https://vrcfury.com/clothes/). Verify source bone, destination and alignment on the processed copy. If the garment flips after processing, compare rest rotations before changing alignment options.

## Keep removal reversible

For removable clothing, check what the builder does to the body underneath. A build-time deletion cannot be reversed by a runtime toggle. Use compatible reversible fit controls where needed, and test the uncovered body after processing. An always-worn costume can have different requirements.

List every feature-specific renderer, effect, sound, contact, constraint and physics component. Disable dedicated behavior with the item. Preserve shared colliders, helper bones and other consumers. Check shared clips for mixed targets before removing an accessory. Remove only owned curves in a private copy.

## Test

Check neutral, twist, reach overhead, deep bend and sit. Sweep every relevant body slider through both endpoints and the first visible intersection. For a pin, turn the head and let nearby hair settle. For a hand prop, test both grip and release through gestures. Inspect the generated hierarchy and controls, then switch the item off and back on. Reverse the installation on a copy. If another feature changes, trace ownership again.
