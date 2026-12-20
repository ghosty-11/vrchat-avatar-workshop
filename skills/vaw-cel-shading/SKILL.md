---
name: vaw-cel-shading
description: "Author or critique anime cel shading on VRChat avatars: face shadows, line weight, material highlights and lighting tests. Not for texture-only recolors, mesh fitting or changing render pipelines."
---

# Design the light and line work

Run [preflight](../vaw-preflight/SKILL.md) before asset edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): after each fix, open the full view and the worst shadow close-up under matched light. Don't approve a render you haven't seen.

Cel shading groups the light into a few deliberate shapes. The goal is a clear expression and readable materials as the wearer moves. A hard threshold on every polygon isn't enough. Start with the approved [design and palette](../vaw-anime-design/SKILL.md). Use a duplicate material and keep a way back to the original.

![Three drawings of the same head compare noisy shadow edges, a flat face and grouped cheek and fringe shadows](references/shadow-study.svg)

## Draw a target before touching sliders

1. Capture the face, one garment fold and one prop under a neutral light. Lock the camera, expression, exposure and background. Keep an unmodified control beside the trial.
2. Paint over a copy using just the local color and one shadow. Mark the areas that must stay legible: lash line, pupil, mouth corners, jaw against collar and hand against grip. Mark the areas that should turn away from the light. Leave highlights off.
3. Repeat with the light on the other side. A mark that should follow the lamp belongs in shading. A printed symbol follows the surface. A glint that follows the camera needs a view-dependent treatment. Don't bake all three into the base texture.
4. Start with one shadow step. Tune where it begins, how soft the border is and how far its color departs from the light side, one variable at a time. Add a second step only where the drawing calls for a distinct deeper shape. Use the [light test and lilToon translation](references/light-test.md) to isolate the control that owns a mismatch.

## Keep the expression readable

- **Fringe:** A narrow cast shadow can place the bangs in front of the forehead. If the eyes disappear, compare a trial with hair shadow casting isolated before changing the skin. Don't disable all shadows to solve one overlap.
- **Cheeks and nose:** Look for one broad turn rather than little islands around each edge loop. Compare ordinary smoothing against a masked normal edit on the cheek. Keep the nose plane and lower lip if they carry the expression. A normal changes the direction used for lighting, not the physical outline.
- **Eyelids and mouth:** Check a half-blink, wink, open vowel, smile and frown under overhead light. If a shadow stays in the open-eye position on a closed lid, compare deformed normals and [FBX import settings](../vaw-mesh/references/fbx-reimport.md). Don't paint over an import error.
- **Jaw and collar:** Turn the head in profile. A line that looks right head-on may become a double line or disappear at a grazing angle. Check the outline, the neck join and the actual geometric separation independently.

## Give different materials the same visual world

Use the same key-light direction. Change the shape and frequency of the response, not the whole scene for each material. These are starting choices for an anime illustration, not physical constants.

| Material | Try first | Warning sign |
| --- | --- | --- |
| Skin | Broad cheek turn, small nose cue, restrained lip accent | Fragmented freckles of shadow or an expressionless flat mask |
| Hair | A grouped underside and a broken band across several locks | A glossy tube on every strand, or a band glued to the camera |
| Matte cloth | A large shadow on the compressed side of a fold | Fine noise across every flat panel |
| Satin or coated fabric | A narrower highlight following a few ridges | Uniform plastic shine on both ridge and trough |
| Metal or enamel | A small sharp light shape beside a darker plane | Every fastener competes with the eyes |
| Glass-like prop | A controlled rim, a clear lip and one intentional reflection | The grip, label or contents disappear against one background |

Add one response at a time. If two materials only differ because one glows, test them again with emission off. If a buckle still reads without a separate effect, prefer the simpler material setup.

## Decide where lines belong

Compare three versions: no outlines, outer contour only, then selected internal marks. Start with the silhouette and overlaps that explain which surface is in front. Use thinner or colored strokes for small features. Try removing a line where a shadow already separates two surfaces. Preserve deliberately drawn lashes, mouth marks and symbols rather than relying on an automatic outline to discover them.

At portrait distance, look for a doubled jaw, detached eyelash or heavy seam at the hairline. At full-body distance, check whether a thin opening fills in or a charm flickers. Inspect the mask and motion before increasing line width globally. Don't overwrite a UV set or vertex color channel without tracing its other uses.

## Verify the result

Run the [light test](references/light-test.md) on the actual processed avatar where available. Report which views, expressions and lighting conditions passed, which effect you kept and what you rejected. A painted study is an art target, not a Unity capture. A Unity preview doesn't certify every VRChat world or headset.

## Research behind the workflow

- [Todo et al., *Locally Controllable Stylized Shading*](https://www-ui.is.s.u-tokyo.ac.jp/~takeo/papers/todo_siggraph2007_shading.pdf) shows local edits that preserve other shadows. [Petikam, Anjyo and Rhee, *Shading Rig*](https://lohit.dev/assets/papers/ShadingRig_TOG.pdf) shows why global smoothing can lose facial detail. These are design lessons, not implementations of the papers' renderers.
- [Cole et al., *Where Do People Draw Lines?*](https://gfx.cs.princeton.edu/pubs/Cole_2008_WDP/cole_2008_wdp.pdf) studies line placement on drawings of objects. Selective anime line weight is a workshop application, not an outcome measured in that study.
- [Anime-style coloring walkthrough](https://www.clipstudio.net/how-to-draw/archives/162911) and CGWORLD's Japanese reports on [selective contour placement](https://cgworld.jp/feature/202011-cedec2020-bluep.html) and [face normals and lighting](https://cgworld.jp/article/202410-cedec-imas.html). These productions use their own tools. Keep their visual decisions separate from your avatar's shader capabilities.
