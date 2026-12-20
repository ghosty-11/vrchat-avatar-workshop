# Build the form, then make the surface count

Use this for original meshes and authorized rebuilds. Preserve the existing style, vertex order and bindings during a local repair. A request to repaint a coat is not a request to rebuild the character.

## 1. Test the silhouette without materials

Draw or render a solid shape from the front, side, three-quarter view and back. Look at it small. Can you tell where the head ends, how the weight sits over the feet and what the hand holds? Check the spaces under the arms, around the jaw, between the legs and inside each handle. A flattering front angle can conceal a flat skull or a floating strap.

Start with a few large forms. A sphere, box or cylinder is a useful scale guide. Don't present an assembly of untouched primitives as a finished organic character. Hide the textures and inspect the transitions. If you can still pick out a ball shoulder, tube sleeve and block boot where the reference shows a continuous form, keep shaping.

## 2. Choose a construction method by the shape

| Part | Build | Test before detail |
| --- | --- | --- |
| Original face, torso or hand | Sculpt the main volumes and plane changes. Try expressions or bends on a duplicate, then retopologize the approved form. | Do cheek, chin, shoulder and thumb pad still read in profile and when compressed? |
| Fitted clothing | Draft a panel over the intended support. Shape the prominent folds and return the edges. | Does the garment bridge gaps instead of tracing every surface underneath? |
| Hair | Establish the mass before cutting the fringe or sweeping locks. | Does the haircut survive with the fine strokes and highlights off? |
| Rigid prop | Draw the functional profile, then revolve, extrude or bevel it. Keep a true circular section where the design needs one. | Can a hand grip it? Is the opening clear? Is the bevel visible at the intended size? |

**Retopology** means laying out a simpler mesh over the approved shape. For a sculpt, keep an untouched copy. Mark the edges that define the outline, openings, contact patches and travel of each joint. Build those loops first, fill the broad spans last and place transitions away from the creases. Compare a solid silhouette and a grazing-light view before and after. On a temporary rig, check halfway poses as well as extremes before locking UVs, weights and shape keys.

A clean, directly modeled mesh that already passes these checks does not need a ceremonial sculpt and rebuild. Don't make a dense version merely to reduce it again.

## 3. Decide what to model and what to paint

- **Visible in silhouette, contact or motion:** model it. A hat brim needs depth, a cuff must wrap the leg, and a handle needs space behind the fingers.
- **Visible only as light moves:** test the surface normals, a small bevel or a baked normal map. Check that the target shader actually uses it.
- **Visible in flat color:** paint it. Seams, fabric grain, small emblems and painted trim rarely need separate geometry unless they change the outline or cast an important shadow.

If a defect remains in solid black, a brighter texture cannot repair it. If the solid view passes but the unlit artwork is hard to read, try a paint pass before adding more rings.

## 4. Give the texture a focal point

1. In a layered working image, block the large light and dark groups. Put the candidate colors next to their actual neighbors. Check in color and grayscale before painting grain.
2. Reserve the strongest small contrast for an important cue: an iris, enamel pin or fastener. Lower the contrast of nearby stitching rather than increasing saturation everywhere.
3. Follow construction. Taper a painted accent along a folded edge, break a highlight where a surface turns, and vary edges where wear would occur. Leave room for the eye to rest. Avoid the same bright contour around every panel.
4. Compare the base color unlit, then under the intended cel shader. Rotate the light. If a fixed painted highlight fights the moving one, decide which should own it. Preserve alpha and packed mask channels.
5. Open the exported result at full-body, conversation and close-up distances. If a fine line vanishes, first try a broader stroke, a quieter surround or a different placement. Check the compressed texture and distant mip levels before increasing resolution.

## Worked check: a courier's satchel

Block out the bag for scale. Replace the box silhouette with a shaped flap, side gusset, load-bearing handle and attachment points. Put the wrist over the grip and let the bag hang beneath it. Trace the shoulder strap all the way to its anchor. Check for accidental contact with the boot. Paint the folded seam and a restrained highlight. Keep the pull tab readable when the emblem is too small to see.

Open the final image, not just the working file. Compare the full figure with a tight crop of the hand, cuff, handle and tab. If a join fails, repair it on the working copy and repeat both views. For a wearable prop, also test the moving grip and release in the target application.

## Sources

- [Blender Studio: sculpting for design](https://studio.blender.org/blog/sprite-fright-sculpting-advice-for-production/) and [mapping a retopology](https://studio.blender.org/blog/live-retopology-at-bcon22/). The sparse, pose-tested export is a workshop application of these production methods.
- [Nicolas Poppek: building anime forms from outlines](https://80.lv/articles/creating-a-2d-looking-fantasy-anime-style-character-using-an-n-gon-first-modeling-approach). The initial outline mesh is a design study, not a prescription for final rig topology.
- [Sasha Bernert: shape, function and texture hierarchy](https://80.lv/articles/stylized-pbr-weapons-workflow-for-creating-props), [Anastasia Shedu: hand painting under neutral light](https://80.lv/articles/toro-spirits-making-a-hand-painted-prop-in-blender-and-3d-coat) and [Marmoset: what baking can preserve](https://docs.marmoset.co/docs/tips-tricks/).
