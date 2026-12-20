# Avatar test card

Use one card per target and revision. Record **pass**, **fail**, **not run** or **not applicable** with a reason. Do not mark an unobserved result as passed.

- Target alias, source revision, platform and processing stack:
- Expected change and protected behaviors:
- Starting state, stored values, camera, scale and lighting:
- Scope, worst case, control and recovery copy:

## Visual evidence

Use the [review loop](../skills/vaw-verify/SKILL.md#review-loop). Keep a private location or timestamp for each view. Name the visible feature that works and the most important defect, or explain why no correction is needed. A score or a screenshot path alone isn't an observation.

| Check | Revision and evidence | What you saw | Result and action |
| --- | --- | --- | --- |
| Full view at intended size and thumbnail or full figure | | | |
| Detail or motion: weakest join, neighbors, difficult angle and control | | | |
| After each fix: failed view, control, full result and technical retest | | | |
| Reopened output: saved file, import, generated result or package | | | |
| Independent review for major art and releases: verdict per piece and recheck | | | |

For each defect, record the attempted fix, rejected alternatives and reason to keep or discard the result. After two failed corrections, stop and retain the last good revision. If you lack required evidence, mark the check **not run** and leave approval open.

## Applicable technical and behavior checks

| Check | Before | After | Evidence or gap |
| --- | --- | --- | --- |
| Authored source and other consumers | | | |
| Art direction: intended focal point, thumbnail, grayscale and removable item hidden | | | |
| Cel shading: light sweep, camera orbit, head turn and partial expression tested separately | | | |
| New mesh or retopology: source quads, evaluated triangles, Unity vertices and triangles | | | |
| Matched wireframe and shaded views, tightest fit and bend, reason to keep or remove loops | | | |
| Hair: nape, silhouette and highlight during head motion and a separate camera orbit | | | |
| Garment: supported and hanging areas, donor weights and layer combinations | | | |
| Accessory: grip or mount, motion and release, processed pivot and reset | | | |
| FBX replacement rehearsed at the same path in a project copy; original `.meta`, asset ID and referenced sub-assets checked | | | |
| Existing prefab overrides, renderer assignments, bone paths, material order and animated blendshapes survive reimport | | | |
| Humanoid Jaw is not a hair bone; Jaw Flap Bone uses the real jaw if selected; speech and silence tested | | | |
| Generated hierarchy and bindings | | | |
| Cold start, reset and saved-state reload | | | |
| Off → on → off and interruption halfway | | | |
| Visible mesh, helper bones and dedicated dynamics | | | |
| Gesture, tracking on/off, speech and blink | | | |
| Stand, walk, bend, sit without station, recover | | | |
| Local wearer and consenting observer | | | |
| SDK warnings, platform budget and visual comparison | | | |
| Saved state reopened and retested | | | |
| Rollback tested on a copy | | | |

## Handoff

- Changed:
- Verified, including test method:
- Not tested or remaining risks:
- Rollback instructions and result:
- Creator decision needed:

Keep evidence private. Before sharing an excerpt, remove paths, account and avatar identifiers, identifying object names, vendor assets and revealing screenshots.
