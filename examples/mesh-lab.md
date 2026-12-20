# Mesh lab: one lock, one bottle, one blink

[Workshop home](../README.md) · [Test card](../templates/test-card.md)

Try these on scratch objects. You don't need an avatar, an add-on or a network connection. The numbers are controls from synthetic examples in Blender 5.3.1, not target budgets. Record the evaluated geometry after modifiers. In Blender, convert a duplicate to a mesh and use the statistics overlay. Keep the original curves editable.

Blender references, checked 2026-12-20: [curve resolution](https://docs.blender.org/manual/en/latest/modeling/curves/properties/shape.html), [bevel profiles](https://docs.blender.org/manual/en/latest/modeling/curves/properties/geometry.html), [Screw](https://docs.blender.org/manual/en/latest/modeling/modifiers/generate/screw.html) and [shape key mixing](https://docs.blender.org/manual/en/latest/animation/shape_keys/introduction.html). The geometry and measurements here are workshop examples, not numbers from the manuals.

![Three checks: sweep and profile, a vessel revolved around its axis, and an eyelid chord crossing a circular eye](../art/mesh-lab.svg)

## 1. Which hair resolution should change?

Create a 3D Bézier path with four points, automatic handles and no cyclic closure. Bend it into a loose S. Assign a separate cyclic four-point Bézier curve in its local XY plane as the bevel object. Flatten that profile into a shallow oval. Vary the path radius but keep it nonzero, including at the tip. Leave both ends uncapped. Set **Resolution Preview U** independently on the two curves. Keep **Render U** at zero for this exercise.

| Path resolution | Profile resolution | Quads | Triangles |
| ---: | ---: | ---: | ---: |
| 2 | 2 | 48 | 96 |
| 4 | 2 | 96 | 192 |
| 2 | 4 | 96 | 192 |
| 4 | 4 | 192 | 384 |

Here the path has three spans and the cyclic section has four. At `2` and `2`, six strips run along the lock with eight quads around each strip. A pointed apex, caps or a different spline type changes the count.

Compare the two 192-triangle versions. Look along the length, then down the end. Which one helps a kink in the sweep? Which one changes the rounded cross-section? Keep the cheaper passing option before repeating the lock. See [hair construction](../skills/vaw-anime-hair/references/hair-construction.md).

## 2. Should a bottle lip cost twice as much?

Make a connected profile with nine vertices and eight edges in the XZ plane, entirely to one side of the Z axis. Include a base edge, shoulder, neck and rolled lip. Keep the endpoints off the axis and do not close the profile. Use **Screw** along Z, `360°`, zero height, one iteration. This is a section study, not a finished sealed bottle.

At 12 steps the side surface has 96 quads and 192 triangles. At 24 it has 192 quads and 384 triangles. At 12 steps, inserting one more profile point for a lip costs only 12 more quads. Inspect the mouth from above and the lip from the side. Choose more radial steps for a faceted opening, or another profile point for a missing lip. See [props](../skills/vaw-props/SKILL.md).

## 3. Why can a blink clip at halfway?

In a side view, draw a circle of radius 10 mm centered at the origin. Put a lid marker at `(8, 6)` mm and its closed target at `(8, -6)` mm in that plane. Interpolate the marker coordinates linearly. Both endpoints lie on the circle. The halfway point is `(8, 0)` mm, **2 mm inside** the surface.

On an unrigged test mesh, try a separate midpoint correction of `+2 mm` along the first axis. Set the correction to zero at the open and closed endpoints. At one quarter of the blink, even half of that correction gives `(9, 3)` mm, still inside the circle. A passing midpoint alone is not enough. Inspect the whole motion and verify that the target driver can reproduce it. See [facial travel and pose tests](../skills/vaw-humanoid-topology/references/patch-planning.md).
