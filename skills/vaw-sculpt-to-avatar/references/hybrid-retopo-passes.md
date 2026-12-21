# Hybrid Retopo Passes, Raw-Mesh Traps & Unity FBX Handoff

Technical reference for [vaw-sculpt-to-avatar](../SKILL.md). Use this guide to sequence conversion passes, resolve raw-sculpt and AI-mesh defects without introducing regressions, and hand off iterative Blender FBX builds into Unity cleanly.

## 1. Stage-by-Stage Pass Order & Regression Lock Matrix

Run every pass on a disposable working copy branched from the previous locked milestone. Do not advance until both quantitative metrics and matched-camera renders pass.

| Pass | Primary inputs | Allowed edit mask | Exit criteria | Regression locks |
| --- | --- | --- | --- | --- |
| **0. Forensic Blueprint** | Raw `.glb`/`.obj`/`.fbx` exports, 2D concept art | Read-only split copies + orthographic renders + defect ledger | Cleanly split donor parts (`0` cross-mesh corruption); best donor parts selected; measurements and defects logged | Freeze untouched raw exports (read-only + SHA-256) |
| **1A. Separation & Retopo** | Selected donor parts + blueprint | New quad topology for welded `Head+Body` (two material slots `Face` + `Body`, including open lip rim, watertight oral vault, teeth, and base tongue shell), `Hair`, `Outfit`, `Ears`/`Tail`, `Accessories` | `>= 92%` quads; `0` non-manifold edges; open hollow hems; watertight oral vault; welded neck loop (`0.00°` continuity under `Legacy Blend Shape Normals`); joint loops per [vaw-humanoid-topology](../../vaw-humanoid-topology/SKILL.md) | Lock high-craft **beauty master** (`.blend` + SHA-256) |
| **1B. Structured Reduction** | Frozen beauty master | Non-critical loop dissolves outside protected face/joint/seam masks | `<= 70,000` tris (Desktop `Good`/`Medium`); BVH median `<= 0.15 mm`, P95 `<= 0.60 mm` (`<= 0.35–0.50 mm` hard cap on critical silhouette and contact zones); front IoU `>= 99.5%` | Freeze reduced geometry; retain beauty master for BVH diffs |
| **2. Semantic UVs & Delit Bake** | Reduced retopo + frozen donor sculpt | UV layouts, bake cages, delit albedo + tactile normal maps | `<= 8` atlases, `>= 8 px` dilation, `0` UV overlaps; baked shadows/specular stripped; clean toon lighting test | Lock baked texture pack (SHA-256) + UV layout hashes |
| **3A. Eyes & Sockets** | Stage 2 milestone | Eye sockets, lids, lashes, rigid iris/sclera islands only | Smooth blink closure (`0` iris movement/squash); clean cel shadow sweep across lid margin | Lock body/hair/outfit/UV hashes (`0` drift outside eye mask) |
| **3B. Ears** | Locked 3A milestone | Ear shells and ear-root transition rings only | Matched L/R symmetry; `0` root gaps; clean longitudinal rings for PhysBone sway | Lock 3A eyes + untouched meshes (`0` vertex delta) |
| **3C. Hair & Silhouette** | Locked 3B milestone | Hair ribbons, bangs, back-hair clearance, hair normal transfer | Crisp 360° silhouette vs. concept art; `>= 15 mm` body/sleeve clearance; smooth proxy-dome normals | Lock 3A/3B face/ears + body topology |
| **3D. Rig & Weight QA** | Locked 3C milestone | Armature bones (including eye/jaw/tongue helper bones if used), bone rolls, skin weights (`<= 4` normalized/vtx) | Valid Humanoid hierarchy (`Head -> Jaw` unassigned unless jaw-driven); clean `140°` arms-up, `90°` seated, `130°` elbow/knee poses | Lock rest-pose vertex coordinates (`0.000 mm` drift) + UVs |
| **3E. Face Tracking & Mouth** | Locked 3D milestone | Facial and tongue shape-key deltas (15 visemes, blinks, expressions, SDK 3.10+ Native Face Tracking) per [vaw-native-face-tracking](../../vaw-native-face-tracking/SKILL.md) and [vaw-face](../../vaw-face/SKILL.md) | Zero mid-blink or tongue-sweep clipping; crisp viseme silhouettes; smooth chin falloff; `0` drift on rigid irises or neck seam | Lock `Basis` topology/coordinates, UVs, armature weights, and non-facial meshes |
| **3F. Unity Assembly** | Locked 3E FBX + delit textures | Unity `.prefab`, `lilToon` materials, `VRCPhysBone`, FX/Menus | `0` console errors; `0` SDK blockers; dark-world + pose + expression proof renders pass | Lock `.fbx.meta` GUID, mesh local file IDs, and pass SHA-256 manifest |

### Pass Gate & Manifest Protocol

1. **Snapshot before editing:** Copy the previous milestone `.blend`, `.fbx`, and textures into an immutable checkpoint folder outside the active working folder and record `sha256sum` hashes in `MANIFEST.sha256`.
2. **Audit the edit mask programmatically:** After each pass, compare vertex positions, UV coordinates, vertex group weights, and object names on every mesh **outside** the pass's allowed edit mask (`0` unexpected changes).
3. **Capture visual proof at identical framing:** Render a before-vs-after composite from locked orthographic/telephoto cameras plus a raking-light matte clay pass (zero textures, harsh side light) to reveal subtle pinching, faceting, or split-normal seams before locking the milestone.

### Custom-Property Pivot Handoffs

When a detached sub-part (ear, tail segment, eyelid, jaw, or hinged accessory) must survive retopology, cleanup, or re-import without shifting its joint origin, store its pivot coordinates and primary axis as Blender custom properties on the object before modifying topology:

- Record the pivot origin and aim/roll axis vectors together with their coordinate space (for example, `pivot_origin`, `pivot_axis`, and `pivot_space` set to `'world'` or `'local'`).
- Read those stored properties during rigging (Stage 3D) to place bone heads, tails, and rolls deterministically rather than re-estimating centers from modified bounding boxes or vertex subsets.
- Preserve custom properties across intermediate `.blend` milestones and confirm they remain unchanged during the pass edit-mask audit; when passing data through FBX to downstream tools, enable custom-property export (`use_custom_props=True`) or re-apply them from the milestone manifest.

## 2. Common Raw-Sculpt & AI-Mesh Traps and Exact Fixes

| Trap in raw sculpt / AI export | Symptom if left unfixed | Exact fix |
| --- | --- | --- |
| **Baked lighting & AO on albedo** | Muddy dark patches under chin/hair, fake painted shine fighting world light, dull gray skin in dark worlds | Delit albedo before shading: neutralize ambient-occlusion gradients, sample flat local base hues, clone/inpaint specular hot-spots, and route shadow contrast into `lilToon` shadow ramps and `_ShadowMask`. |
| **Fused fingers, armpits, or inner thighs** | Stretched rubber webbing when raising arms, curling fists, or sitting | Cut fused bridges during Stage 1 part separation, sculpt clean rounded finger/armpit/thigh gaps onto a working donor copy, then shrinkwrap separated quad loops with dedicated armpit U-gussets and finger collars. |
| **Sealed skirt, sleeve, sock, or collar cylinders** | Legs or arms punch through solid flat bottom caps as soon as the avatar moves or sits | Delete solid end caps, build an open returned inner cuff/hem (`>= 1–2` inward face rings so grazing angles remain solid), and confirm unobstructed limb volume underneath. |
| **Asymmetrical or extra appendages** | Double tails, mismatched ear heights, warped left/right shoes, lopsided silhouettes | Select the cleanest single side or strongest donor variant in Stage 0; mirror-retopo symmetrical parts (`Body`, `Ears`, `Shoes`, `Limbs`) across `X = 0` before authoring intentional asymmetric props (`Hairpins`, `Bows`, `Heterochromia`). |
| **Leftover static tongue, teeth, or mouth inserts** | Floating inner-mouth shards or a visible double tongue underneath an articulated tongue during `aa`/`oh` visemes or `TongueOut` | Strip fused scan mouth lumps and static floor tongue pads completely during Stage 1A; author an open lip rim, watertight oral vault, teeth, and single articulated tongue shell in Stage 1A/1B (skinning any helper bones in Stage 3D) so Stage 3E stays strictly shape-key deltas without breaking locked `Basis` topology or weights. |
| **Texture seam bleeding on re-bake** | Dark outlines or wrong-color fringes along UV seams at distance (mipmap bleed) | Keep `>= 8 px` UV island spacing, bake with `>= 8–16 px` margin dilation, isolate adjacent parts (fingers, inner ears, stacked hair ribbons) into separate bake cages/sets, and inspect mip levels in Unity. |

## 3. Delit Albedo & Zero-Triangle Tactile Baking Checklist

- **Cage bake by isolated part:** Match high-poly donor part names to low-poly targets and use per-part extrusion cages so thin skirt hems, bangs, and fingers never project colors onto neighboring geometry.
- **Verify flat-lit albedo under neutral shading:** Inspect the delit albedo in an unlit/emission viewport; skin, hair, and cloth panels should read as crisp, even base pigments with zero directional shadow wedges or white specular glares.
- **Synthesize tactile micro-normals instead of extra triangles:** Bake or composite subtle tangent-space normal maps (ribbed sweater knit, denim weave, seam topstitching, brushed fur grain) at `512–2048 px` so close-up VR views feel rich while mesh counts stay well under `70,000` triangles.
- **Check dark-world readability early:** Test delit textures under `lilToon` with `_LightMinLimit` (`0.08–0.12`) and directional light rotation (`360°`) so shadow ramps sweep smoothly across the face and collar.

## 4. Same-Path FBX Handoff Discipline (Blender → Unity)

Iterative Stage 3 passes most commonly regress at the Unity boundary when a fresh FBX overwrites metadata, alters object names, or breaks blendshape bindings. Follow [vaw-mesh/references/fbx-reimport.md](../../vaw-mesh/references/fbx-reimport.md) on every handoff:

1. **Overwrite the exact same FBX path; never replace `.fbx.meta`.** Copy the new FBX over `Assets/<AvatarPath>/<AvatarName>.fbx` while leaving `<AvatarName>.fbx.meta` untouched. Never delete the FBX inside Unity before copying in the update, or Unity will generate a new GUID and sever prefab and material references.
2. **Preserve mesh local file IDs and hierarchy names.** Keep identical Blender object names, mesh data-block names, armature bone names/paths, and material slot order across passes. Eliminate `.001` suffixes or stray wrapper empties; confirm matching GUID and mesh local file IDs via `AssetDatabase.TryGetGUIDAndLocalFileIdentifier` (`out long localId`) before committing the pass.
3. **Export explicit smoothing groups for blendshapes.** Export FBX from Blender with `mesh_smooth_type='SMOOTH_GROUP'` (Blender 5.x; `'FACE'` only on older Blender 4.x without `'SMOOTH_GROUP'`) and unchanged relative shape key names so Unity can recalculate deformed normals cleanly without perturbing base/blendshape normals.
4. **Configure Unity Blend Shape Normals safely.** Blender's FBX exporter omits blendshape normal deltas, freezing rest normals onto closed eyes and draped cloth if left on **Import**. Set **Model → Blend Shape Normals** to **Calculate** first and then check **Legacy Blend Shape Normals** (do not leave non-legacy **Calculate** enabled, as VRChat SDK3 blocks builds with it).
5. **Audit rig, prefab, and scene invariants after every reimport:**
   - **Rig → Configure → Head → Jaw** remains **Unassigned (`None`)** for blendshape-driven lip sync (Unity auto-mapping can silently reassign a hair strand or tongue bone on reimport).
   - Prefab connections, scene root transforms (`Position (0,0,0)`, `Rotation (0,0,0)`, `Scale (1,1,1)`), `VRCPhysBone` roots, collider lists, and FX Animator blendshape paths remain intact (`0` missing references).
   - Verify closed-eye expressions (`blink`, `wink`, `>.<`), `140°` arms-raised, `90°` seated, and dark-world lighting directly in Unity—a clean Blender viewport render never proves a clean Unity reimport.

## 5. Visual Proof Sheets, Raking-Light Clay & Manifest Lock Format

Use consistent camera and lighting presets across every pass so before-vs-after regressions stand out immediately:

1. **Matched-camera turnaround proof sheet:** Lock an `85 mm` telephoto camera rig (zero focal distortion) for `front`, `back`, `left`, `right`, `three_quarter`, and `face_closeup` views over a neutral light backdrop, composited side-by-side against the previous locked milestone and 2D concept art.
2. **Raking-light matte clay pass:** Override all materials temporarily with a uniform mid-gray matte clay shader (no albedo, no normal map) illuminated by a harsh grazing key light (`15°–25°` off-axis). Inspect eye orbits, cheeks, ear roots, neck seams, and shoulders for pinching, star-pole dimples, or split-normal discontinuities invisible under flat toon shading.
3. **Immutable milestone manifest (`MANIFEST.sha256`):** Record SHA-256 digests and pass metrics alongside each locked checkpoint:
   - Source `.blend`, exported `.fbx`, and all packed/external texture PNGs.
   - Per-mesh vertex/triangle/quad counts, BVH median/P95 distance against the frozen beauty master, front silhouette IoU, and `0`-drift confirmation for all meshes outside the pass's allowed edit mask.
   - Unity `.fbx.meta` GUID and per-mesh local file IDs once Stage 3F begins.
