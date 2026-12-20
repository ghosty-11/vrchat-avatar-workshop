# Build a palette in context

A row of swatches can't tell you whether the eyes still stand out under the fringe. Put colors on the actual shapes, at the sizes they occupy in the design. Use this sheet before committing to textures or a shader.

![The gold pin nearly disappears in grayscale against mint hair, but stands out against the navy cap. Six base colors have a darker shadow partner.](palette.svg)

## Name the decision

| Term | In plain language | Try this |
| --- | --- | --- |
| Hue | The color family, such as teal or red | Move a red scarf toward orange without changing its area. |
| Value | How light or dark an area looks in the picture | Hide color. Can you distinguish the hair from the cap? |
| Chroma | How far the color is from neutral at a given lightness | Mute the coat embroidery before intensifying the eyes. |
| Saturation | A control for color intensity whose scale depends on the color model | Compare the result, not percentages from different pickers. |
| Temperature | Whether a color looks warmer or cooler than its neighbors | Compare two blues: one leans green, the other violet. Judge them beside the skin and background. |
| Local color | The intended color of the surface before scene lighting | Sample an evenly lit panel, not its highlight or deepest crease. |
| Color key | A small painted study of the overall lighting and mood | Paint the same head and collar under daylight and warm indoor light. |
| Ramp | A short sequence of tones for one material | Lay out light, first shadow and an optional deep accent side by side. |

A picker's **HSL** (hue, saturation, lightness) or **HSV** (hue, saturation, value) slider is not a measurement of perceived brightness. If available, try [OKLCH (lightness, chroma, hue)](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Values/color_value/oklch) for variations that keep lightness more consistent. Check the converted sRGB result and the actual shader. A swatch outside the target display's color range may change on conversion.

## Make three small trials

1. **Values first.** Paint the design with a dark, a middle and a light family. These are groups, not a three-color limit. Combine neighboring details into a larger mass. Check the face against the hair, the hand against the prop and the legs against the hem. Decide where separation matters and where a lost edge looks intentional.
2. **Hue second.** Try an analogous family (neighbors on a color wheel), then a complementary accent (near the opposite side). For a split complement, replace the opposite hue with its two neighbors. Compare the same design with the same areas. No scheme or area ratio guarantees a good result.
3. **Placement third.** Keep the swatches and move the accent. Try it on a large bag, a narrow scarf or a tiny pin. Compare at the intended distance. Reduce competing marks, widen a backing or move the accent before increasing its intensity. If a cue carries meaning, give it a recognizable shape as well as color.

Ask separately: *Do these colors belong together? Which version do I prefer? What do I notice first?* Schloss and Palmer studied preference and harmony separately, including preference for a figure on a background. That study did not measure where VRChat viewers look. Test the reading order yourself or ask someone who hasn't seen the brief.

## Worked palette: rain courier

Use the [GIMP palette](rain-courier.gpl) for the local and shadow pairs. See [Import Palette](https://docs.gimp.org/3.0/en/gimp-palette-dialog.html) for the file option.

These are example **displayed sRGB colors** for a drawing, not values to paste into a multiplying shadow slot. Hex pairs describe red, green and blue in that order. Compare a screenshot of the rendered result, not just the material inspector.

| Role | Local | First shadow | What to preserve |
| --- | --- | --- | --- |
| Ink coat and cap | `#343454` | `#24233E` | Keep a distinct outer edge against dark hair or a dark room. |
| Rain cape | `#6279AC` | `#414F81` | Separate the shoulder from the coat without adding a white outline everywhere. |
| Mint bob | `#73D8CC` | `#408D9D` | Group the underlayer. Keep a light mass above the face. |
| Cream trim | `#FFF2CF` | `#D5AEAE` | Reserve long light strokes for the important fold. |
| Coral scarf | `#FC594D` | `#AF3354` | Frame the face. Repeat it on the small pull tab rather than the whole bag. |
| Brass pin | `#FFBC57` | `#B9543E` | Seat the pin against the dark cap and leave a small sharp glint. |

**Why the pin disappears:** Convert each swatch to a gray with the same relative luminance. Gold is about `200/255`, mint `199/255` and navy `55/255`. The two almost equal grays explain the weak edge in this particular thumbnail. They don't imply that the hues are indistinguishable. Put the gold on the cap, add a narrow dark backing, or cut a distinctive notch into the pin. Try one fix at a time.

To reproduce the plate, divide the sRGB channels by 255, decode each channel to linear light, then calculate `Y = 0.2126 R + 0.7152 G + 0.0722 B`. Encode `Y` back to sRGB and round to an 8-bit gray. For these three swatches the encoding is `round(255 × (1.055 × Y^(1/2.4) − 0.055))`. For `Y ≤ 0.0031308`, use `round(255 × 12.92 × Y)` instead. This is a diagnostic preview, not a perceptual score or a required contrast ratio.

## Paint a shadow family

Pick the environment first. Compare a neutral darker version with one shifted toward the surrounding light. For a dusk study, try a cooler coat shadow and a warmer reflected edge near the scarf. For warm indoor light, try warmer shadow colors instead. Don't make every shadow purple, multiply the whole drawing by black, or bake a fixed lamp direction into a movable prop. Check whether the eye whites, teeth and pale trim dominate in a dim scene.

In GIMP, keep base, pattern, shadow studies and highlights on separate layers. Save the editable source. Only export the maps the target shader actually uses. Keep preview color adjustments off numeric masks and normal maps. If a palette swap changes opacity, return to [surface diagnostics](../../vaw-surfaces/SKILL.md).

## Sources and limits

- [Schloss and Palmer, *Aesthetic response to color combinations*](https://pmc.ncbi.nlm.nih.gov/articles/PMC3037488/) and [Lin et al., *Probabilistic Color-by-Numbers*](https://graphics.stanford.edu/projects/patternColoring/). The latter models spatial color arrangements in two-dimensional patterns, not avatar preferences.
- [Ann Maulina on color schemes](https://www.clipstudio.net/how-to-draw/archives/156922) and [Magdalena Proszowska on environmental color](https://www.clipstudio.net/how-to-draw/archives/161372). These are artist approaches, not universal formulas.
- [MDN color models](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Colors/Color_values), [W3C sRGB relative luminance](https://www.w3.org/WAI/WCAG22/Understanding/relative-luminance.html) and [Unity 2022.3 linear and gamma workflows](https://docs.unity3d.com/2022.3/Documentation/Manual/LinearRendering-LinearOrGammaWorkflow.html), checked 2026-12-20.
