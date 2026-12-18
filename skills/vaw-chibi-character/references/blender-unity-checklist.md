# Blender & Unity Chibi Character Craft Reference

Detailed mesh, rigging, texturing, and Unity VRChat SDK3 setup targets paired with [vaw-chibi-character](../SKILL.md).

## Blender 5.x Rig, Shape Keys & Export

- **Armature (`Armature`, facing `-Y`, `+Z` up, scale `1.0`, relaxed `30°–35°` A-pose):**
  - Core Humanoid: `Hips` → `Spine` → `Chest` → `UpperChest` → `Neck` → `Head` → (`LeftEye`, `RightEye`); `Left/RightShoulder` (MUST have blended clavicle/deltoid weights, never `0`!) → `UpperArm` → `LowerArm` → `Hand` → 5 finger chains; `Left/RightUpperLeg` → `LowerLeg` → `Foot` → `Toes`.
  - PhysBone chains: `Ear_L/R`, `Hair_Ahoge`, `Hair_Front_*`, `Hair_Side_*`, `Hair_Back_*`, `Tail_01..05`, `Skirt_*`, `CoatTail_*`, `BowTail_*`.
- **Weights & Topology:** Normalized weights (`<= 4` influences/vertex, `0` unskinned vertices, `0` degenerate faces `< 1e-9 m²`). Unified continuous welded body skin (no disconnected cylinder capsules). Open returned hems (uncapped open ends; e.g., `cap_ends=False` / `cap_fill_type='NOTHING'`) on hollow skirts, sleeves, collars, and socks + modest fitted under-shorts.
- **Shape Keys on `Body`:** All `15` VRChat visemes (`vrc.v_{sil,pp,ff,th,dd,kk,ch,ss,nn,rr,aa,e,ih,oh,ou}`) + `vrc.blink`, `vrc.blink_left`, `vrc.blink_right` (sweeping upper eyelid over rigid non-deforming irises!) + `happy`, `wink_left`, `surprised`, `pout`.
- **FBX Export:** `apply_unit_scale=True`, `apply_scale_options='FBX_SCALE_ALL'`, `bake_space_transform=False`, `add_leaf_bones=False`, `mesh_smooth_type='SMOOTH_GROUP'` (Blender 5.x; `'FACE'` on Blender 4.x), `path_mode='COPY'`, `embed_textures=False`.

## Unity 2022.3 + `lilToon 2.4.1` + VRChat SDK3

- **Isolation:** Import ONLY into `Assets/Avatars/<CharacterName>/`; never edit existing avatars or leave scene dirty; never upload without explicit creator authorization.
- **Humanoid, Jaw & Blend Shape Normals:** Set Rig → `Humanoid`, `Create From This Model`, `importNormals = ModelImporterNormals.Import`, **ALWAYS set `importBlendShapeNormals = ModelImporterNormals.Calculate` and enable `Legacy Blend Shape Normals`** on Blender FBX exports with shape keys (in C# automation, set the internal `legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes` property via `SerializedObject` or non-public reflection; in the Inspector, choose **Calculate** before checking **Legacy**, which hides the dropdown) so Unity recalculates smooth closed-eyelid normals without triggering VRChat SDK3's non-legacy Calculate blocker (`Import` freezes open-eye `Basis` normals onto closed eyes!), and **CLEAR `Head -> Jaw`** if Unity auto-maps any hair/accessory bone.
- **`lilToon 2.4.1`:** Use `_LightMinLimit = 0.08–0.12` and `_AsUnlit = 0.12–0.18` (`0.28–0.35` eyes) so dark VRChat worlds look cozy instead of glowing like a lightbulb; bind `_OutlineWidthMask` (sRGB OFF) + emissive-detail masks + subtle MatCap; restore `_Cull = 2` on closed shells.
- **FX & PhysBones:** Wire `VRCAvatarDescriptor` (accurate View Position, 15 visemes, Eye Look), `VRCPhysBone` + properly sized colliders (enabling `allowCollision`/`allowGrabbing` on ears/hair/tail for headpats), and an FX Animator (`Write Defaults OFF`, `VRCAnimatorTrackingControl` on eye-closing states) + `VRCExpressionsMenu` + `VRCExpressionParameters`.
