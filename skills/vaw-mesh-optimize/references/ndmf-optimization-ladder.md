# Non-Destructive Unity NDMF Optimization Ladder

Reference companion to [vaw-mesh-optimize](../SKILL.md), synthesizing practical VRChat Desktop optimization techniques (and NDMF passes reusable before a separate mobile variant per [vaw-performance](../../vaw-performance/SKILL.md)) from official VRChat SDK3 docs, anatawa12 Avatar Optimizer (AAO), TexTransTool (TTT), lilToon/lilAvatarUtils, and community workflows ([kurikotw AvatarOptimize_ENG](https://hackmd.io/@kurikotw/AvatarOptimize_ENG)).

## Desktop Performance Rank Targets (Quick Reference)

Check the [VRChat performance rank tables](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/) and verify the target platform with your installed Avatars SDK (`AvatarPerformance.CalculatePerformanceStats`):

| Metric | Excellent | Good | Medium | Poor |
| --- | --- | --- | --- | --- |
| Triangles | `32,000` | `70,000` | `70,000` | `70,000` |
| Texture Memory (VRAM) | `40 MB` | `75 MB` | `110 MB` | `150 MB` |
| Skinned Meshes | `1` | `2` | `8` | `16` |
| Material Slots | `4` | `8` | `16` | `32` |
| Lights | `0` | `0` | `0` | `1` |
| PhysBone Components | `4` | `8` | `16` | `32` |
| PhysBone Affected Transforms | `16` | `64` | `128` | `256` |
| PhysBone Colliders | `4` | `8` | `16` | `32` |
| PhysBone Collision Checks | `32` | `128` | `256` | `512` |

## 1. Baseline & Safe Setup

1. Duplicate the avatar or back up the project outside `Assets/`.
2. Enable VRChat SDK's actual performance stats preview and inspect per-renderer polygon, texture, and PhysBone breakdowns with **`lilAvatarUtils`** (when installed).
3. Add **`AAO Trace and Optimize`** to the avatar root first. Enter Play Mode (or NDMF manual bake preview) to see what auto-prunes cleanly before making manual edits. Remember: animated toggles intentionally block auto-merging of toggled objects.

## 2. Texture VRAM Reduction (Biggest Performance Impact)

VRChat's Mipmap Streaming automatically downgrades textures when a viewer's GPU VRAM fills up—oversized 4K textures on minor parts cause your hero face and eyes to blur sooner for other players.

- **Resolution (`Max Size`):** VRAM scales quadratically (`4096 → 2048` cuts VRAM by `4×`; a single 4K RGBA texture consumes ~21 MB). Typical clean targets:
  - Hero face, eyes, main outfit: `1024–2048`
  - Shoes, socks, minor accessories: `512–1024`
  - Mask textures (outline, emission, MatCap mask): `128–512` (`sRGB OFF`, single-channel `BC4` where supported)
  - MatCap textures: `32–256`
- **Compression:**
  - Use `High Quality` (`BC7`) selectively where red-channel skin gradients or alpha edges show `Normal` (`DXT`) banding; note that `BC7` doubles VRAM on opaque textures without alpha compared to `DXT1`, while alpha textures stay identical in size.
  - **Avoid Crunch Compression by default:** Crunch reduces download file size only (zero VRAM savings), degrades fine anime lineart/skin gradients, and adds CPU decompression cost on load. Use lightly only if fighting a hard download-size limit.
- **Shader Fallback:** Configure VRChat's built-in Shader Fallback (for example, via `lilToon`'s fallback settings) so viewers who block custom shaders still see a clean avatar instead of broken lighting.
- **Lights & Particles:** Keep real-time Unity `Light` components at `0` (`Excellent`/`Good`/`Medium` all require `0` lights); tune `_LightMinLimit` in the toon shader for dark worlds instead of attaching avatar lights.

## 3. Skinned Mesh & Material Slot Consolidation

### `AAO Merge Skinned Mesh`
- If `AAO Trace and Optimize` skipped merging due to outfit toggles, uncheck `Merge Skinned Mesh` on `Trace and Optimize`, create an empty child (e.g., `MergedBodyOutfit`), and attach **`AAO Merge Skinned Mesh`**.
- **Critical lighting rule:** On the child GameObject's **`SkinnedMeshRenderer`** component (leaving `Mesh` set to `None`, or configured via Modular Avatar's `MA Mesh Settings`), assign the exact same `Root Bone` (typically `Hips`) and shared **`Anchor Override` (`probeAnchor`, typically mapped `Spine`)** as the head/body mesh so merged parts match lighting probes seamlessly across the neck seam.
- **BlendShape caution:** Merging the blendshape-heavy face mesh into a massive combined body mesh increases vertex skinning/blendshape overhead and rewrites animation paths if blendshapes aren't handled carefully. Keep the face mesh separate unless specifically targeting `Excellent` (`1` Skinned Mesh), and attach **`AAO Freeze BlendShape`** to bake and strip static fit-only blendshapes on non-animated meshes.

### `TexTransTool AtlasTexture`
- Attach **`TTT Atlas Texture`** to combine compatible material slots non-destructively at build time.
- **Group strictly by compatible shader mode:** Put opaque cel materials in one group, transparent/cutout materials in a separate group, and assign a representative `Reference` material for each group. Never atlas an opaque material with a transparent/cutout shader in the same group.
- Preview via **`(NDMF) Enable Optimizing-Phase Preview`** and inspect seams, emission masks, and alpha cutouts before accepting.

## 4. PhysBone & Collision Check Discipline

- **Merge identical sibling chains (`AAO Merge PhysBone`):** Chains that are direct children of the same parent GameObject and share identical PhysBone parameters (e.g., `Hair_Side_L` + `Hair_Side_R`, or `Ear_L` + `Ear_R`) can merge into one component (enable **Make Children of Me** only if reparenting won't break existing transform-path animations). Tradeoffs: a merged component only allows grabbing one side at a time (sway and collisions remain unaffected), and its generated wrapper root adds `+1` to `PhysBone Affected Transforms`.
- **Trim `Affected Transforms`:** Add distal leaf/end bones to the PhysBone's **`Ignore Transforms`** list. Ignoring a parent also ignores its children; tips move rigidly with their parent while cutting transform count cleanly.
- **Deduplicate colliders:** Replace duplicate colliders bundled with third-party outfits with the avatar's existing body colliders (head, chest, upper arms, thighs, hands) and delete the duplicates.
- **Bound `Collision Checks`:** Total checks equal `sum(affected_transforms × assigned_colliders)` across all active PhysBone components. Never assign every avatar collider to every chain—give hair only head/chest/upper-arm colliders, and give skirts/tails only torso/thigh colliders.

## 5. Non-Destructive Polygon Culling & Simplification

Before removing faces, list every state that can expose them, including partial dissolves, removable layers, body sliders and movement. A hidden default isn't proof. If you can't establish permanent coverage, keep the faces. For an authorized trial, compare the processed avatar with removable items off before accepting any savings.

1. **`AAO Remove Mesh By BlendShape`:** Select permanently active shrink-to-hide body blendshapes (e.g., hidden torso/arm/leg skin under non-toggled clothing). Shrink blendshapes normally still cost 100% of their triangles; this component actually deletes those hidden polygons at build time.
2. **`AAO Remove Mesh By Mask` / `Remove Mesh By UV Tile` / `Remove Mesh in Box`:** Delete permanently unused sub-parts (e.g., unused hair ribbons or occluded cloth strips) without editing the source FBX. Unused material slots automatically disappear when all their polygons are culled.
3. **`lilNDMFMeshSimplifier` (free) or `Mantis LOD Editor NDMF` (paid):** Inspect per-renderer triangle counts in `lilAvatarUtils` and simplify the largest non-facial renderers first. Always verify eye/mouth loops, silhouette outlines, and extreme limb bends after simplification—never simplify a head mesh carrying dense viseme or face-tracking blendshapes blindly.
