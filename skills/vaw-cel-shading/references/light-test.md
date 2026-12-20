# Translate a cel study into shader decisions

Work in a disposable scene with an unshared material. Save the original camera, light, exposure and material assignments. Compare the same expression, distance and background throughout each pair. A cell in this test is a comparison, not a prescribed slider value.

## Set up the control

1. Save a face close-up, a conversation view including hands and a full figure. Make one frame unobstructed and one with hair, accessories and clothing in place.
2. Record the shader and version, renderer slots, texture color spaces, normal import settings, probe anchors, camera exposure, environment light and post-processing. Check the effective material after any swaps. Don't change a shared source to stage a test.
3. Save an unlit color reference and the unchanged shaded result. In Blender, record the view transform. **Standard** can help compare a flat, already art-directed illustration. **AgX** changes the response of bright colors. Neither guarantees a match to a Unity camera. Keep the project's color space unchanged and judge the actual Unity output.
4. On the trial material, isolate the base plus one shadow. Turn off extra effects for comparison: outline, rim, emission, MatCap, detailed normal maps and additional shadow layers. Restore them one at a time. If the shader lacks a control, record that instead of changing pipelines.

## Change one variable at a time

| Keep fixed | Change | Watch | Decide |
| --- | --- | --- | --- |
| Front camera and neutral face | Move a single light from high left through overhead to high right | Do small dark islands cross the pupil or stick to the forehead? | Isolate hair casting, then face normals and the shadow boundary. |
| Light and expression | Orbit the camera through front, three-quarter, profile and behind | Do the jaw line, ear, hair part and clasp remain legible? | Separate outline thickness from actual contour and view-dependent highlights. |
| Camera and light | Turn and nod the head, then recover | Does the neck seam open? Does the hair shadow follow the right surface? | Inspect weights, anchors and moving occluders before changing the palette. |
| Oblique or overhead light | Sweep blink, smile, frown, speech and one combined pose through the middle | Does the painted lash separate from the lid, or does the shadow fail to follow it? | Compare geometric contact and deformed normals separately. |
| Material and pose | Compare a light background, a dark one and a colored environment | Do pale edges disappear, black panels merge or eyes glow? | Adjust the smallest failing region, not global exposure. |
| Camera and lighting | Enable and disable a coat, accessory or hairstyle, then interrupt the transition | Are there doubled outlines, floating marks or a bright material after reset? | Trace the animated slot and reset state on the processed copy. |

Capture the first failure and a nearby good frame. Watch the transition at normal speed. A shadow that looks acceptable in two stills can chatter between them.

## Translate the result to lilToon

Confirm the installed shader exposes these controls. Names differ by language and variant. Use the Inspector, not guessed property names. The terms here describe separate jobs:

| Job | Control to inspect | Common mistake |
| --- | --- | --- |
| Move where the dark shape starts | First shadow range or threshold | Darkening the shadow color doesn't move its boundary. |
| Make a hard step less brittle | First shadow blur, then its local blur mask if available | Blurring the whole avatar softens deliberate prop edges. |
| Change the shadow tint | First shadow color, blend and optional texture | The ordinary color multiplies the main color. A target screenshot color isn't a multiplier. |
| Weaken a distracting face shadow | Shadow mask in strength mode | Black weakens shading here. In flattening mode the same mask changes how normals contribute instead. |
| Encourage a shadow under a fold | Ambient occlusion (AO) map and its remap range | In this control, a darker region favors shadow. Don't reuse a strength mask without checking its meaning. |
| Keep coat fabric texture out of a broad shadow | Normal map influence on shadows | Turning off the entire normal map can also remove intended reflections. |
| Thin internal strokes | Outline width mask | In the documented mode the red channel controls width. Black suppresses the line. Check outer edges after masking. |
| Steady the hair shine during a camera pitch | MatCap mask and optional vertical UV1 blend | Check that the second UV set exists and is free. Don't overwrite a packed channel. |

**A fast mask test:** On a private copy, sample black, middle gray and white across a small marked patch. Move the light. Record which end suppresses the effect, which channel is read and whether the effect changes strength, shape or both. Restore the original and make the narrowest useful mask. Numeric masks require data sampling, not an artistic color transform.

## Example: an eye disappears at a three-quarter angle

1. Hide the fringe on a test copy. If the dark area disappears, restore it and isolate cast shadows from geometry covering the eye. A hidden eyelid cannot be recovered with a color change.
2. If the patch remains, disable the normal map, then compare smooth and edited base normals. Check the shadow boundary on both sides of the face. Keep the nose cue and the turning cheek.
3. If the result fails only during a blink, check the exported shape and its normals. If it fails only at distance, inspect mip levels and outline width. If it fails only after a toggle, trace the material replacement.
4. Compare the chosen fix against the original under a different light. Reject a fix that depends on one camera or turns the entire head unlit.

## Evidence to return

Give the worst pose and view, a control, the one setting or asset that changed, and the tradeoff. Report Blender preview, Unity source, processed avatar and in-client checks separately. If a target shader or device wasn't available, mark it untested. This exercise doesn't require uploading an avatar.

## Tool references

Checked 2026-12-20: [Blender displays and views](https://docs.blender.org/manual/en/latest/render/color_management/displays_views.html), [Unity 2022.3 linear and gamma workflows](https://docs.unity3d.com/2022.3/Documentation/Manual/LinearRendering-LinearOrGammaWorkflow.html) and lilToon documentation in Japanese for [shadows](https://lilxyzw.github.io/lilToon/ja_JP/color/shadow.html), [outlines](https://lilxyzw.github.io/lilToon/ja_JP/advanced/outline.html) and [MatCap](https://lilxyzw.github.io/lilToon/ja_JP/reflections/matcap.html).
