---
name: vaw-verify
description: "Use after a VRChat avatar change or to audit a candidate, compare generated output and test rollback. Does not publish or certify uploads."
---

# Review the result, not the intent

Confirm the exact target and the creator's definition of done. Require a baseline, the list of authorized changes, a recovery point and the reported failing condition. Without a baseline, describe current behavior without claiming improvement.

## Compare three views

1. **Authored source:** compare hierarchy, unrelated consumers, metadata identity, renderer slots, blendshape names, rig mappings, controllers, expression assets and enabled states. Check hidden renderers. Confirm anchors belong to the intended rig and bounds contain animated geometry, not an arbitrary size.
2. **Generated output:** process a disposable copy using the project's normal tools. Check compile and processor errors, remapped bones, animation bindings, menu traversal, parameter types, cost and dedicated physics. Compare source-to-output differences against the builder's intent. Never fix the generated copy as the durable edit.
3. **Runtime:** load fresh defaults, then a saved state. Trigger the change, interrupt, reverse, repeat and reset. Test the nearest unrelated feature. Capture the worst view and a matching control. Restore the starting scene and selection unless the creator wants a demonstration left open.

## Select relevant tests

| Change | Minimum challenge |
| --- | --- |
| Anime design | Compare the thumbnail, conversation view and grayscale study. Hide the main removable item. Can you still identify the character? |
| Cel shading | Move the light, then the camera, then the head separately. Include a half-blink and compare the [lighting cases](../vaw-cel-shading/references/light-test.md). |
| Outfit or prop | Turn, bend, reach, crouch, sit, stand and toggle while moving. |
| New mesh or retopology | Compare wireframes and shaded silhouettes from matching angles. Check the tightest bend and contact edge. Record which loops you removed or why the remaining loops matter. Report source quads and the actual exported triangle and vertex counts separately. |
| Mesh or UV | Check slider endpoints and midpoints, expression extremes, close seams and distant mips. |
| Contact or physics | Test actual overlap, permissions, release, settle and hidden → visible recovery. |
| Tracking or gestures | Test both hands, speech, blink, expression suppression during an active gesture and tracking loss. |
| Platform variant | Compare resulting parameter layout, materials and SDK metrics independently. |

Use the SDK's local **Build & Test** only with permission. Check VRChat with the wearer for tracking and a consenting observer for synchronization. No local test proves those conditions by itself. The creator makes all upload and publication decisions.

## Report

Give each case a result: pass, fail, not run or not applicable. Record what you saw, not a prediction. If a required case fails, stop promotion. Revert the isolated change, verify the baseline and report any recovery gaps. Don't revert unrelated user work. If the candidate passes, save the authorized source, reopen and repeat the decisive check.
