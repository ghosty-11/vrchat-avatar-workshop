# Facial anatomy, shape keys, and VRChat Native Face Tracking reference

Reference companion to [vaw-native-face-tracking](../SKILL.md). Pair with [vaw-face](../../vaw-face/SKILL.md) for gesture-layer priority triage and [FBX replacement and recovery](../../vaw-mesh/references/fbx-reimport.md) for safe same-path FBX updates and blendshape normal import rules.

## Quantitative tolerances

| Area | Target tolerance | Verification method |
| --- | --- | --- |
| Eye socket floor recess | `1.5–2.2 mm` concentric spherical depth (avoid `5+ mm` cavities) | Blender cross-section measurement and three-quarter studio shade check |
| Eye Look bone sweep | `±18°` yaw × `±14°` pitch, `0` sclera or lid intersections | Bone rotation grid including alternate iris and star overlays |
| Closed-eyelid seam continuity | `<= 5°` normal delta across orbital seam, no concave pinch | Blender normal overlay on `blink`, `blink_left`/`right`, `wink`, `happy`, `>.<` |
| Eyelash forward clearance | `>= 0.5 mm` in front of closed eyelid skin at `100` weight | Blender side-view slice and `SkinnedMeshRenderer.BakeMesh` BVH check |
| Oral cavity and tongue topology | Watertight vault (single boundary at lip rim); `0` static floor pads; `0` tongue-to-vault or tongue-to-lip intersections | Connected-component audit plus full extension, curl, and direction ramp sweep |
| Chin falloff (`MouthFrown`, `LipPucker`) | Broad `C1` radial falloff; `0 px` unwanted studio cel chin blotch | Target cel-shader studio view (`lilToon`) plus oblique raking-light clay render |
| Closed-eye and overhead-light cel shading (Unity) | `0 px` horizontal eyelid streak against shadow-off control; `0` mouth-halo `(0, 1, 0)` fallback normals or neck band under angled overhead light | Unity studio diff of `blink` and `>.<` (shadows on vs. off) plus rest-pose angled overhead, side, rim, and dusk light checks |
| Native Face Tracking and FX budget | One unified `102`-slot set for a new native setup. Preserve the existing controller convention during repairs. | Inspect the descriptor, FX state ownership, resets and parameter cost in the installed SDK. |

## Practical authoring checklists

### 1. Blender eye sockets, Eye Look, and closed eyelids

1. **Measure socket recess before sculpting shape keys:** Slice through the eye center on the sagittal and horizontal planes and confirm a concentric spherical floor recess of `1.5–2.2 mm`. Pull overly deep `5+ mm` sockets forward before authoring blinks so socket shading stays clean in three-quarter camera angles.
2. **Isolate rigid iris skinning:** Confirm irises and alternate overlays (highlights, stars, heart pupils) carry `1.0` weight on `Eye_L` or `Eye_R` and `0.0` weight on head or lid bones so eye rotation never skews or flattens the cornea.
3. **Sweep the Eye Look grid:** Pose `Eye_L` and `Eye_R` across corners and cardinal limits (`±18°` yaw by `±14°` pitch) with every iris overlay enabled. Verify `0` intersections between the sclera, cornea, iris overlay, and lid rim.
4. **Smooth closed-eyelid seams:** Inspect `blink`, `blink_left`, `blink_right`, `wink`, `happy`, and chevron or scrunch (`>.<`) at `50` and `100`. Verify orbital seam normals stay within `<= 5°` with no sharp concave valley along the meeting line.
5. **Check lash clearance in profile:** Switch to wireframe and orthographic side view at `100` weight on every closed-eye key and confirm eyelashes sit at least `>= 0.5 mm` forward of the eyelid skin surface.

### 2. Blender oral cavity, tongue, chin falloff, and FBX export

1. **Delete inherited static tongue pads:** Select linked geometry inside the mouth before adding an articulated tongue. Remove any static floor tongue pad baked into the base head mesh so tongue extension or curl never reveals a second tongue beneath it.
2. **Verify a watertight oral vault:** Run a non-manifold boundary selection inside the mouth and confirm exactly one boundary loop exists along the lip rim, with no open gaps behind the gums, teeth, or upper palate.
3. **Sweep articulated tongue poses:** Step through full extension, upward and downward curl, and left/right sweeps. Verify `0` blade-to-vault, blade-to-teeth, or blade-to-lip intersections across the ramp.
4. **Smooth perioral and sublabial chin falloff:** Author `MouthFrown` and `LipPucker` (`Upper` and `Lower`, `L` and `R`) with a broad `C1` radial falloff across the chin and lower cheek. Avoid steep local vertex steps that trigger cel-shader shadow islands.
5. **Inspect chin mixes in two lighting setups:** Render `Frown`, `Pucker/Kiss`, and `Pout` mixes under the target cel shader (`lilToon`) and under an oblique raking-light matte clay material. Resolve any subtle ridge visible in clay view before exporting.
6. **Export explicit smoothing groups:** Export the head FBX with `mesh_smooth_type='SMOOTH_GROUP'` (Blender 5.x; `'FACE'` fallback on Blender 4.x) and stable shape-key names so Unity can calculate deformed blendshape normals cleanly.

### 3. Unity SDK 3.10+ Native Face Tracking (`102` slots) and FX coexistence

1. **Apply the FBX blendshape normal contract:** On the face FBX **Model** tab, verify **Import BlendShapes** is checked, set **Blend Shape Normals** to **Calculate**, and then check **Legacy Blend Shape Normals** per [FBX replacement and recovery](../../vaw-mesh/references/fbx-reimport.md). Confirm zero missing-smoothing-group warnings in the Console.
2. **For a new native setup**, enable **Face Tracking** and **Use All Tracking Keys** on the descriptor. Add the face `SkinnedMeshRenderer` to **Face Tracking Meshes** and populate the `102` Unified Expressions slots using **Blendshapes Sets** and **Auto-Fill Blendshapes**. On existing avatars, trace competing writers first. Replacing a tracking package or retiring its parameters requires a separate approved migration and fallback test.
3. **Audit FX state hygiene and synced bit budget:**
   - For a new controller, use consistent `Write Defaults OFF` states with explicitly keyed resets. For a repair, retain the project's working convention and test entry, interruption and exit.
   - Keep synced expression parameters compact (typically `<= 32 / 256` bits) so face controls leave headroom for outfit toggles, props, and world interactions.
4. **Separate manual gestures and wire tracking-loss fallback:**
   - Gate manual hand-gesture facial layers behind a tracking-active suppression check while allowing finger animations to run unchanged.
   - Configure tracking-loss transitions so automatic blink and descriptor visemes resume cleanly when tracking drops, leaving zero stuck smiles, squints, or jaw offsets.

### 4. Pre-sign-off verification gate

1. **Automated BVH intersection sweep:** Run bounding volume hierarchy (BVH) intersection checks in Blender and on Unity `SkinnedMeshRenderer.BakeMesh` snapshots across every single key, tongue extension ramps, and common expression mixes (`Frown + Press`, `Pucker + JawOpen`, `Smile + TongueOut`). Document any extreme-mix lip contact explicitly instead of omitting it.
2. **Multi-angle & studio cel-shader control comparison:** Capture Unity studio renders of closed eyes (`blink`, `>.<`) with shader shadows on versus off and confirm `0 px` horizontal eyelid streaks. Capture `Frown`, `Pucker/Kiss`, and `Pout` mixes and confirm `0 px` unwanted studio chin shadow blotches. Also render the rest pose under an **angled overhead directional light** (plus side, low-rim, and dusk lights) to confirm zero mouth-halo `(0, 1, 0)` fallback normals and zero horizontal neck band.
3. **PlayableGraph FX simulation and hardware boundary:** Drive the FX controller through Unity `PlayableGraph` to test neutral rest, manual gestures with tracking off, suppression with tracking on, speech while blinking, and tracking-loss recovery. Note explicitly in the handoff report that Editor and `PlayableGraph` tests verify geometry and animator logic only and do not replace live testing on a face-tracking headset.

## Common failure modes and fixes

| Symptom | Root cause | Fix |
| --- | --- | --- |
| Darkened or sunken eyes in three-quarter view | Over-deep eye sockets (`5+ mm`) cast self-shadowing and steep grazing normals | Re-sculpt concentric spherical eye sockets to `1.5–2.2 mm` lid floor recess and smooth surrounding orbital normals |
| Eyelashes poke through eyelid skin on `happy`, `wink`, `blink`, or `>.<` | Lash strip tracks behind or inside deformed lid skin at full weight | Offset lash geometry `>= 0.5 mm` forward along closed-lid normals across every closed-eye shape key and verify via BVH |
| Second static tongue visible underneath extended or curled tongue | Inherited static floor tongue pad left inside the oral cavity mesh | Audit mouth connected components, delete the static floor pad, close any resulting vault hole, and re-verify watertight lip-rim topology |
| Harsh shadow blotch on chin during `Frown`, `Pucker/Kiss`, or `Pout` | Steep local vertex gradient creates a normal kink that trips cel-shader shadow thresholds | Smooth `MouthFrown` and `LipPucker` (`Upper`/`Lower`, `L`/`R`) with a broad `C1` radial falloff; verify in toon studio and raking-light clay views |
| Horizontal crease or ghost open-eye ring on closed eyes in Unity (clean in Blender) | Unity FBX importer left **Blend Shape Normals** on **Import**, freezing rest `Basis` normals | Export explicit smoothing groups (`mesh_smooth_type='SMOOTH_GROUP'` on Blender 5.x; `'FACE'` on 4.x) from Blender; in Unity set **Blend Shape Normals = Calculate** before checking **Legacy Blend Shape Normals** |
| Bright halo ring around small mouth or horizontal neck band under overhead Unity light | `Legacy Blend Shape Normals` snapped sub-millimeter lip triangles to `(0, 1, 0)` fallback normals and recomputed an open head-neck rim separately from a blendshape-free body | Weld head and body into one continuous mesh with two material slots (`Face` + `Body`; on an existing split-mesh prefab, update renderer/material/descriptor/FX bindings accordingly), apply export-only local scale compensation (`64×` mesh / `1/64` object scale with `bake_space_transform=False`, verifying physical-scale `BakeMesh` extents in BVH tests) if tiny lip triangles trigger `(0, 1, 0)` fallback normals, and tune cel-shader face shadow border/blur under angled overhead light |
| Tongue floats high in mid-mouth during speech or sticks straight out unnaturally | Tongue blade rests too close to the upper palate and translates horizontally instead of dropping with the jaw | Lower resting tongue onto the lower oral floor, lower blade during `JawOpen`/`aa`, and curve `TongueOut`/blep trajectories gently downward over the lower lip |
| Stuck expression or dead blink and visemes after face tracking disconnects | Competing writers, missing exit keys or missing fallback transition | Trace the affected channels. Repair the owning state or transition on a copy, then test loss and recovery in `PlayableGraph`. Don't convert the entire controller to fix one state. |

## Official VRChat references

- [VRChat Face Tracking](https://creators.vrchat.com/avatars/face-tracking/)
- [VRChat Avatar Performance Ranking System](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/)
