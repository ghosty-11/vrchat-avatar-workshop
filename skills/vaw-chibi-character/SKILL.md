---
name: vaw-chibi-character
description: "Create original stylized anime chibi 3D avatars from scratch in Blender 5.x + GIMP + Unity 2022.3 (VRChat SDK3, lilToon, PhysBones) from 2D art sheets. Not for editing existing bases."
---

# Create an Original Stylized VRChat Chibi Character from Scratch

Use this skill when sculpting, rigging, texturing, and importing an **original stylized anime chibi (~2.0–2.4 head ratio)** character for VRChat from 2D reference sheets in **Blender 5.x**, **GIMP 3.x / Pillow**, and **Unity 2022.3 + `lilToon 2.4.1` + VRChat SDK3**.

Pair with [vaw-anime-hair](../vaw-anime-hair/SKILL.md) for cohesive hair silhouette and normal-transfer craft, [vaw-sculpt-to-avatar](../vaw-sculpt-to-avatar/SKILL.md) when starting from an existing high-poly sculpt or AI mesh instead of modeling from scratch, [vaw-native-face-tracking](../vaw-native-face-tracking/SKILL.md) for SDK 3.10+ facial anatomy and 102-slot tracking, and [vaw-preflight](../vaw-preflight/SKILL.md), [vaw-mesh](../vaw-mesh/SKILL.md), [vaw-surfaces](../vaw-surfaces/SKILL.md), [vaw-dynamics](../vaw-dynamics/SKILL.md), and [vaw-verify](../vaw-verify/SKILL.md) for Unity rig safety and validation. Detailed rig and shader targets live in [references/blender-unity-checklist.md](references/blender-unity-checklist.md).

## 1. Visual-First Iteration Loop (Never Ship Blind Geometry)

Start with the [anime design brief](../vaw-anime-design/SKILL.md). Treat the proportions and materials here as a chibi example, not a reason to override the character sheet. Check the [shadow and line study](../vaw-cel-shading/SKILL.md) before adding surface detail.

1. **Inspect every 2D reference image first** (front, side, back, and full-body turnaround sheets): log exact proportions, palette hex colors, asymmetry (such as heterochromatic eyes, single-side hairpins, or thigh garters), and silhouette anchors.
2. **Work in an isolated workspace** (`<workspace>/<CharacterName>/` and Unity `Assets/Avatars/<CharacterName>/`). Never mutate existing user avatars or leave the main Unity scene dirty.
3. **Render a 6-view studio turntable (`85 mm` telephoto, light neutral backdrop) + side-by-side reference comparison sheet** after every milestone (`front`, `left`, `right`, `back`, `three_quarter`, `face_closeup`, plus `back_detail` cutaway and pose checks for arms-raised, `90°` seated, and `50%` blink).
4. **Open and inspect every rendered PNG**, critique ruthlessly against the references, and run at least **2 full visual refinement passes** before Unity export.

## 2. Stylized Chibi Craft Standards (Blender 5.x)

For an original organic character, [sculpt the primary forms and retopologize for motion](../vaw-mesh/references/form-and-paint.md). Turn off textures and inspect the skull, jaw, shoulders, thumb webs, knees and ankles from several angles. Replace stock shapes and abrupt joins before painting. Keep fine fabric texture in the maps, not in rows of geometry.

Try rough [expression and pose studies](../vaw-humanoid-topology/references/patch-planning.md) before locking the body. For the costume, separate [cloth supports and folds](../vaw-garments/SKILL.md) from [rigid accessories and grip points](../vaw-props/SKILL.md). Use the reference design to choose proportions and footwear.

For each part, [start with the fewest useful quads](../vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads). Use the turntable to decide where the outline needs support. Test bends before committing to the final rig.

- **Head, Ears & Face (Primary Focal Point):** Soft mochi-oval chibi head (`W/H ≈ 1.12–1.18`), eyes in the lower half, compact rounded back cranium, subtle tiny nose bump, smooth ellipsoid-transferred face normals (`lilToon` cel shadow sweeps cleanly with zero lumps), shallow concentric spherical eye sockets (`~1.5–2.2 mm` lid floor recess rather than sunken cavities) with flush upper-eyelid flaps over **rigid non-deforming irises** (zero mid-blink iris squashing or lash-through-skin clipping), stylized tapered anime human ears (`~12°` tilt, soft ellipsoid-blended normal shading so they read as warm 2D anime ears rather than flat stickers or harsh realistic holes), `2048²` painted irises (supporting heterochromatic styles and multi-sparkle highlights), rosy blush, and `:3` resting mouth with a clean single-shell oral cavity.
- **Unified Organic Body:** Build **one continuous welded quad-dominant chibi skin shell** in a relaxed `30°–35°` A-pose — narrow sloping trapezius/shoulders, subtle torso S-curve, softly rounded chibi hips/thighs/calves, bridged plump chibi hands with gently curled fingers, and real blended `LeftShoulder`/`RightShoulder` + `UpperArm` weights (never disconnected cylinder capsules or 0-weight shoulders!).
- **Hair:** Follow [vaw-anime-hair](../vaw-anime-hair/SKILL.md). Match the profile to the drawing, compare smooth and transferred normals, and check shoulder clearance in motion.
- **Outfit and accessories:** Keep garment openings clear with short returned hems. Check the layers underneath, fasteners, bows and moving chains. Match footwear and any tail to the reference. Reserve bevels and glowing accents for features that need them.
- **Textures & Tactile Normals:** `<= 6` clean `2048²` atlases with `>= 8 px` UV dilation (no mipmap dark seams); non-destructive touch-ups via Pillow or GIMP. Add subtle **zero-triangle tangent-space normal maps** on ribbed knitwear, fabrics, or brushed fur tails (`Texture Type: Normal Map`, gentle strength) for rich surface tactility without spending triangles.

## 3. Rig, Unity `lilToon 2.4.1` & Verification

Follow [references/blender-unity-checklist.md](references/blender-unity-checklist.md) for the exact Humanoid bone hierarchy, 15 visemes + expressions, FBX settings, `lilToon` dark-world lighting (`_LightMinLimit 0.08–0.12`, MatCap, `_OutlineWidthMask`), `VRCPhysBone` + colliders (with headpat/grab interactivity), and FX Animator + Expressions Menu.

Before sign-off:
1. Verify **valid Humanoid** with **`Head -> Jaw` UNASSIGNED**, `0` VRChat SDK blocking errors, `0` Unity console errors, and clean `90°` seated / `140°` arms-raised / `50%` blink / dark-world renders.
2. Save `.blend`, `.fbx`, Unity `.prefab`, all Blender + Unity renders, showcase composite, and `REPORT.md` with exact measured stats.
3. **Never upload to VRChat** without explicit creator authorization!
