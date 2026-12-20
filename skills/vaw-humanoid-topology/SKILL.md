---
name: vaw-humanoid-topology
description: "Audit and author animation-ready humanoid quad topology for Blender-to-Unity/VRChat rigging (shoulders, elbows, knees, hips, wrists, fingers, neck, face, and phase-matched layered clothing/PhysBone chains). Use before rigging or when joint bends pinch, collapse, or poke through clothing. Not for Unity-only shader, menu, or non-deforming prop work."
---

# Author Animation-Ready Humanoid Topology for Rigging

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): repeat full-body and joint close-ups in motion after each fix. Don't approve unseen bends.

Use this skill before weight painting or rigging a humanoid avatar in Blender (standard anime, chibi, or stylized proportions) whenever you need clean, volume-preserving joint bends under VRChat IK, Full-Body Tracking (FBT), hand gestures, and facial blendshapes.

Pair with [vaw-mesh](../vaw-mesh/SKILL.md) for Blender/Unity round-trip and FBX safety, and [vaw-performance](../vaw-performance/SKILL.md) when balancing deformation loops against triangle budgets (such as Desktop Medium `<= 70,000` triangles). Detailed per-joint loop diagrams, pole rules, segment minimums, and stress-test angles live in [references/joint-topology-patterns.md](references/joint-topology-patterns.md).

Before placing loops, [map the required movements and practice patch transitions](references/patch-planning.md). Use the joint counts as starting points for the target design. If a bend fails, check the pivot, weight distribution and imported skinning limits before adding geometry.

## 1. Core Principles (Deformation Before Grid Aesthetics)

[Start with the fewest useful quads](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads). Reserve the required bend rings first. Keep broad spans between joints sparse unless the stress test shows a loss of volume, clearance or silhouette.

1. **Edge loops follow flexion and muscle tension, not axis-aligned grids.** A clean uniform square grid collapses at shoulders, hips, elbows, and knees. Route loops along the natural crease and stretch axes of each joint.
2. **Quads in every bending zone.** Keep primary deforming surfaces (`Body`, `Outfit`, `Tail`, `Hair`, `Ears`) quad-dominant (`>= 92%` quads) with zero N-gons and zero arbitrary triangles inside joint hinges.
3. **Isolate poles off crease lines and silhouettes.** A pole (valence-3 N-pole or valence-5 E-pole) concentrates bending stress. Never place a 5-pole or 6+-pole on an inner elbow crease, back of knee, armpit fold, groin crease, knuckle crease, or facial silhouette; push poles onto stable low-deformation plates (scapula, deltoid crest, outer hip, cheekbone).
4. **Match stretch-side expansion to compression-side folding.** Hinge joints (`Elbow`, `Knee`, `Finger`) need `>= 3` concentric bend loops centered on the joint axis — slightly wider/fanned or diamond-supported on the stretch side (outer elbow, kneecap, knuckle back) and cleanly spaced for accordion folding on the inner compression crease.
5. **Phase-match layered clothing to the body underneath.** In VRChat, sleeves, bodices, waistbands, skirts, and socks clip during motion when their joint loops sit out of phase with the underlying skin loops. Align garment bending rings directly over the matching body joint axes so shared skin weights deform in lockstep.

## 2. Joint-by-Joint Audit & Fix Procedure

Work on a disposable checkpoint copy and keep a locked SHA-256 reference of the source sculpt or beauty master. Inspect every zone in [references/joint-topology-patterns.md](references/joint-topology-patterns.md):

1. **Shoulders, clavicle & armpit (highest failure rate):** Verify continuous chest -> deltoid -> scapula wrapping loops and a clean U-shaped armpit gusset with `>= 3` compression loops. Eliminate vertical torso grid lines colliding perpendicularly into the arm tube. Keep poles on the deltoid/scapula plate, never inside the armpit fold.
2. **Elbows & knees:** Verify `>= 3` concentric hinge loops centered on each joint pivot (`8–12` radial segments around slender anime limbs) with stretch-side expansion/diamond support on the outer point and zero poles inside the inner bend crease.
3. **Hips, pelvis & thighs:** Verify diagonal "underwear/briefs" pelvic loops wrapping from the lower back around the outer hip into the front groin crease so `90°` seated poses and crouches fold naturally without inner-thigh cave-in.
4. **Torso, spine & waist:** Keep `3–5` evenly spaced horizontal twist/lean rings between `Hips`, `Spine`, and `Chest` with clean mirror symmetry along the centerline.
5. **Forearms, wrists & fingers:** Keep `2–3` evenly spaced forearm twist rings (`LowerArm` -> `Hand`) to absorb `90°` pronation/supination without candy-wrapper collapse, a clean pole-free `8–12`-edge radial wrist collar, a radial thumb-web (`thenar`) fan loop, and `2–3` loops per finger knuckle (`>= 6–8` radial segments per finger, poles tucked on lateral finger sides).
6. **Neck & facial loops:** Verify concentric orbital eye loops (`>= 3–5` rings around lid margin), concentric mouth loops for visemes, and `16–24` evenly spaced radial neck-stem loops. When using Unity's **Legacy Blend Shape Normals** (`legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes`), weld head and body into one continuous mesh with two material slots (`Face` + `Body`, zero non-manifold neck edges) so Unity averages normals seamlessly (`0.00°`) across the neck; only keep head and body as separate meshes (`0.000 mm` coincident boundary + `<= 0.1°` matched split normals) when imported custom normals are preserved intact.
7. **Layered garments & PhysBone chains:** Align sleeve upper-arm cuffs and elbow bends to the arm loops, coat/bodice waist loops to `Spine`/`Hips`, skirt waistband/hip loops to `Hips`/`UpperLeg`, and socks/leg warmers to `LowerLeg`/`Ankle`. Ensure dynamic chains (`Hair`, `Tail`, `CoatTails`, `BowTails`, `Ears`) have even longitudinal segments along their bend arc with zero sudden density cliffs.

## 3. Mandatory Stress-Test Verification (Before Final Rigging)

Never certify animation topology from the rest-pose wireframe alone:

1. **Static BMesh audit:** Check `0` non-manifold edges/vertices, `0` winding errors, `0` degenerate faces, `0` within-shell crossings, `0` UV overlaps, and log valence-5/6+ pole counts inside every joint radius.
2. **Disposable test-rig bend audit:** Bind a temporary Humanoid test rig (standard smooth weights, `<= 4` bone influences per vertex) on a throwaway copy and evaluate extreme poses:
   - `140°` overhead arm raise + `90°` cross-chest reach (shoulder/armpit + sleeve cuff check),
   - `125°–135°` elbow flex + `90°` forearm twist (hinge volume + wrist candy-wrapper check),
   - `90°` fist curl + point/peace hand gestures (knuckle & thumb-web check),
   - `90°` seated hip/knee flex + `120°` deep knee bend (pelvic briefs loop + knee crease + skirt/waist check),
   - `45°` neck yaw/pitch/roll + `45°` spine twist (neck seam + midriff coat check).
3. **Preserve silhouette & downstream contracts:** Verify bidirectional BVH deviation against the locked beauty master, preserved UV continuity (no stretching or texture swimming), preserved shape keys (`0` drift on rigid irises/mouths/neck seams), and target triangle budget (`<= 70,000` for Desktop Medium). Remove the temporary test rig if exporting a clean pre-rig topology checkpoint, or carry verified loops straight into final rigging.

References: [Polycount Wiki — Limb & Shoulder Topology](http://wiki.polycount.com/wiki/Limb_Topology), [Hippydrome — Art of Moving Points](https://hippydrome.com/), and [VRChat Avatar Performance Ranking](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/).
