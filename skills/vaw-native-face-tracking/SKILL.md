---
name: vaw-native-face-tracking
description: "Use when authoring VRChat facial shape keys, concentric eye sockets, flush closed eyelids, watertight oral vaults with a single articulated tongue, smooth chin falloffs, and VRChat SDK 3.10+ Native Face Tracking (102 slots) alongside gesture expressions and visemes without clipping or cel-shader shadow artifacts. Not for basic gesture-only priority triage without face-tracking authoring (use vaw-face)."
---

# Author clean facial anatomy for Native Face Tracking

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): replay the whole face and check mid-blinks, lip edges and reset after every fix. Don't approve unseen expressions.

Build facial geometry, shape keys, and Unity animator wiring so eye tracking, face tracking, visemes, and manual expressions coexist without mesh clipping, frozen blendshape normals, or cel-shader shadow blotches.

Use [references/facial-anatomy-and-native-ft.md](references/facial-anatomy-and-native-ft.md) for quantitative tolerances, authoring checklists, and failure-mode fixes. For gesture-only priority triage without authoring geometry or tracking slots, use [vaw-face](../vaw-face/SKILL.md).

For new facial geometry, [start with the fewest useful quads](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads). Test partial blinks and speech before locking the topology. Never dissolve loops on the basis of the resting face alone.

## 1. Eye sockets, Eye Look, and flush closed eyelids (Blender)

Map the [travel of the lids and mouth corners](../vaw-humanoid-topology/references/patch-planning.md#eyelids-and-mouth-corners) before building the full expression set. If a blink clips only halfway, compare the straight blend path with the curved eye. Test the actual Unity driver, not a Blender-only correction.

1. **Keep eye sockets shallow and concentric:**
   - Sculpt a concentric spherical eye socket with a `1.5–2.2 mm` lid floor recess rather than a sunken `5+ mm` cavity that darkens in three-quarter views.
   - Smooth orbital perimeter normals so toon lighting wraps cleanly from the brow ridge onto the upper lid.
2. **Drive rigid irises through eye bones:**
   - Bind iris meshes and alternate iris or star overlays rigidly to `Eye_L` and `Eye_R` without soft-skin lid weights.
   - Sweep a full Eye Look grid (`±18°` yaw by `±14°` pitch) across every iris variant and verify `0` sclera or lid intersections.
3. **Author flush closed-eyelid keys with forward lash clearance:**
   - Across `blink`, `blink_left`, `blink_right`, `wink`, `happy`, and chevron or scrunch (`>.<`), hold orbital seam normal continuity within `<= 5°` with no sharp concave pinch.
   - Offset eyelash strips at least `>= 0.5 mm` forward of the closed eyelid skin surface at `100` weight so lashes never poke through the lid.

## 2. Oral cavity, single articulated tongue, and smooth chin falloff

1. **Audit interior mouth components before adding a tongue:**
   - Inspect connected mesh islands inside the mouth and delete any inherited static floor tongue pad so the avatar never renders a double tongue when extending or curling.
2. **Keep the oral vault watertight, low-resting, and collision-free:**
   - Maintain a single open boundary along the lip rim with no holes behind the teeth or palate.
   - Rest the articulated tongue blade naturally on the **lower oral floor** (dropping with the jaw during `JawOpen` and `aa`), and curve `TongueOut` and blep poses gently downward so the extended tip rests naturally over the **lower lip** instead of jutting straight out from mid-mouth.
   - Sweep full tongue extension, curl, and directional poses and confirm `0` blade-to-vault or blade-to-lip intersections.
3. **Sculpt broad `C1` chin falloffs and verify under two lighting regimes:**
   - Author `MouthFrown` and `LipPucker` (`Upper` and `Lower`, `L` and `R`) with a broad, smooth `C1` radial falloff across the perioral and sublabial chin so cel shaders (`lilToon`) avoid harsh shadow blotches under `Frown`, `Pucker/Kiss`, and `Pout` mixes.
   - Inspect every chin-deforming pose in both target cel-shader studio views and oblique raking-light clay renders to catch subtle surface kinks before export.

## 3. VRChat SDK 3.10+ Native Face Tracking (`102` slots) and FX coexistence

1. **Wire one unified Native Face Tracking configuration:**
   - Configure VRChat SDK 3.10+ Native Face Tracking on **`VRCAvatarDescriptor` → Face Tracking** (**Enable**, **Use All Tracking Keys**, add the face `SkinnedMeshRenderer` to **Face Tracking Meshes**, and populate **Blendshapes Sets** / **Auto-Fill Blendshapes** with the `102` Unified Expressions keys) instead of stacking conflicting third-party parameter packs.
2. **Keep FX states lean, deterministic, and recoverable:**
   - For a new controller, use a consistent `Write Defaults OFF` design and explicitly key owned resets. On an existing controller, preserve its working convention. Changing conventions or replacing a tracking package requires a separate approved migration. Check synced parameter cost against the installed SDK.
   - Separate tracking-active suppression from manual hand expressions (keeping finger poses active) and wire an explicit tracking-loss fallback so automatic blink and visemes return cleanly when tracking drops.
3. **Preserve blendshape normals across FBX reimport:**
   - Export explicit smoothing groups from Blender (`mesh_smooth_type='SMOOTH_GROUP'` on Blender 5.x; `'FACE'` fallback on Blender 4.x).
   - In Unity's FBX Model Importer, set **Blend Shape Normals** to **Calculate** before enabling **Legacy Blend Shape Normals** per [FBX replacement and recovery](../vaw-mesh/references/fbx-reimport.md) so closed eyelids, puckers, and frowns never freeze rest `Basis` normals.

## 4. Verification gate before sign-off

1. **Run a BVH intersection sweep in Blender and Unity:**
   - Bake deformed meshes (`SkinnedMeshRenderer.BakeMesh` in Unity) and test bounding volume hierarchy (BVH) intersections across single keys, tongue extension ramps, and common mixes (`Frown + Press`, `Pucker + JawOpen`, `Smile + TongueOut`).
   - Report any remaining extreme-mix lip overlaps explicitly rather than claiming universal zero overlap.
2. **Verify Unity renders across angled lighting and shadow-off controls:**
   - Confirm `0 px` horizontal eyelid shadow streaks on `blink` and `>.<` compared against shadow-off controls, and `0 px` unwanted studio cel-shader chin blotches on `Frown`, `Pucker/Kiss`, and `Pout` mixes.
   - Inspect rest face shading under an **angled overhead directional light** (as well as side, rim, and dusk angles) to catch mouth-halo `(0, 1, 0)` fallback normals or horizontal neck seams that straight-on studio lights hide.
3. **Simulate FX states and tracking-loss fallback:**
   - Drive the FX controller through Unity `PlayableGraph` to verify neutral rest, manual gestures, tracking-active suppression, visemes, and tracking-loss recovery.
   - State explicitly that Editor and `PlayableGraph` checks do not replace live verification on a face-tracking headset.

References: [VRChat Face Tracking](https://creators.vrchat.com/avatars/face-tracking/) and [VRChat Avatar Performance Ranking System](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/).
