---
name: vaw-verify
description: "Use for the final visual review of VRChat artwork, assets and behavior, after each correction and before release. Covers read-only audits and rollback. Does not publish or certify uploads."
---

# Review the result, not the intent

Use this loop even when you entered through a specialist skill. The agent doing the work must inspect the result. A file path, a successful export, a clean Console or someone else's verdict is not a visual pass.

## Review loop

1. **Set the target.** Record the brief, authorized scope, protected features, intended viewing conditions and one thing that could disprove success. For a repair, keep the failing view and a nearby good control. For original work, use the reference and a design target. Without a baseline, describe what you see without claiming improvement.
2. **Choose the scope.** For an audit, inspect available evidence and report findings only. Do not edit, build or promote. For a concept or illustration, review the actual image without opening an avatar project. Before asset changes, run [preflight](../vaw-preflight/SKILL.md), keep a restorable copy and name one writer. If the target, authority or recovery point is uncertain, stop.
3. **Test the trial.** Run applicable checks on a disposable copy. Keep the last passing version. A failed import, broken binding or changed protected feature blocks promotion. Restore the trial before trying another approach. Repair the source, not generated objects.
4. **Open the whole result.** Inspect the actual output at its intended size and as a thumbnail or full figure. Compare with the brief under matched conditions. Check silhouette, proportions, focal order, balance and how the parts connect. Name one feature that works and one specific defect or explain why the result already passes.
5. **Inspect details and motion.** Open a close view of the weakest region. Follow its connections into neighboring parts. Check both sides, a difficult angle and the control. For behavior, watch the transition and return at normal speed and inspect the first bad frame. Compare what the viewer sees with what the controls say.
6. **Decide.** If the result passes, keep it. Two inspection passes do not require two edits. If a defect is in scope, correct the highest-impact cause on the working copy. Generate fresh evidence and repeat the technical check, the failing view, adjacent details, the control **and the whole result**. Never reuse a pre-fix capture. Discard a regression. After two unsuccessful corrections to the same defect, stop, retain the last good version and show the remaining issue. Ask before changing taste, scope or a protected feature.
7. **Reopen the deliverable.** After saving, importing, processing, compressing or packaging, open the exact revision the creator will receive. Check every changed visual output in context and repeat the decisive tests. A new edit invalidates affected approvals. For major artwork and releases, complete the independent review below. Promote only approved authored changes, then recheck the saved result.

**Missing evidence:** If you cannot see a required output, request a suitable image or recording if permitted. Mark it **not run** and leave visual approval open. If a task has no visual surface, explain why the visual check is **not applicable** and verify the actual behavior instead. Never substitute a prediction for observation.

## Independent review

Give a fresh reviewer the rendered output, intended use and brief without the defect list, fix history or your verdict. Request a verdict per piece with location, evidence and the smallest correction. Share only permitted material. Check the findings yourself against the actual views. Separate defects from preferences. Repeat the loop for accepted changes and have the reviewer recheck affected pieces. If independent review is required but unavailable, report it as outstanding. Self-review is not independent review.

## Compare the applicable avatar stages

1. **Authored source:** compare hierarchy, consumers, metadata identity, renderer slots, blendshapes, rig mappings, controllers, expression assets and enabled states. Include hidden renderers. Check rig ownership of anchors and bounds in motion.
2. **Generated output:** process a disposable copy with the project's tools. Check compiler and processor errors, remapped bones, bindings, menus, parameter types, cost and dedicated physics against the intended changes.
3. **Runtime:** load fresh defaults, then a saved state. Trigger, interrupt, reverse, repeat and reset. Capture the worst view and a matching control. Restore the starting scene and selection unless asked to leave a demo open.

## Select relevant tests

Use all rows that apply to the job. Keep camera, pose, scale and lighting fixed except for the variable under test. Inspect the result in the target application, not only in the authoring tool.

| Change | Minimum challenge |
| --- | --- |
| Illustration or diagram | Inspect at reading width and enlarged. Count fingers, trace limbs through cuffs and check contact, balance and grounding. Check captions, units, contrast and consistent details across panels. In a comparison, hold everything but the illustrated change constant. |
| Anime design | Compare the thumbnail, conversation view and grayscale study. Hide the main removable item. Can you still identify the character? |
| Cel shading | Move the light, then the camera, then the head separately. Include a half-blink and compare the [lighting cases](../vaw-cel-shading/references/light-test.md). |
| Hair, clothing or prop | Check roots, hems, grip, mount and clearance. Trace shoulder → wrist → fingers → handle. Turn, bend, sit, toggle and recover. Distinguish intentional hidden returns from exposed clipping. |
| New mesh or retopology | Compare wireframes and shaded silhouettes from matching angles. Check the tightest bend and contact edge. Record which loops you removed or why the remaining loops matter. Report source quads and the actual exported triangle and vertex counts separately. |
| Mesh, UV or texture | Check unlit color, the final shader, compressed edges and distant mips. Inspect the worst angle through import. Sweep sliders through the middle and inspect combinations. |
| Toggle or animation | Compare indicator and visible state at cold start, halfway, fully on, interrupted, off and reset. Check hand release and item-only effects. |
| Contact or physics | Test actual overlap, permissions, release, settle and hidden → visible recovery. |
| Tracking or gestures | Test both hands, speech, blink, expression suppression during an active gesture and tracking loss. |
| Optimization or platform variant | Compare processed cost, materials and parameter layout on the target platform. Repeat the same view and motion in the most demanding and most revealing outfit states. |

Use the SDK's local **Build & Test** only with permission. Check VRChat with the wearer for tracking and a consenting observer for synchronization. No local test proves those conditions by itself. The creator makes all upload and publication decisions.

## Report

Record the revision, view or time, observation, evidence location, decision, correction count and retest. Use **pass**, **fail**, **not run** or **not applicable** with a reason. Keep evidence private. Report changed, verified, untested and rollback separately. A required failure or missing check blocks sign-off. Restore only your isolated changes if needed and verify the baseline. Don't revert unrelated work or publish automatically.
