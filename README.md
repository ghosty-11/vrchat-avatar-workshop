# VRChat Avatar Workshop

**Design anime characters, model their outfits and props, and keep the cel-shaded look in motion.**

![Original rain courier design with a folded-letter motif on the cap, cape and satchel](skills/vaw-anime-design/references/courier.svg)

A field guide and agent skill pack for VRChat avatar work in Blender, GIMP and Unity. Start with a drawing, a licensed base or an existing project. The art lessons focus on anime and chibi characters. The rig, prefab, motion and optimization checks work with other styles too. No particular skeleton, mesh name, shader, processor or AI subscription is required.

Created by [@ghosty-11](https://github.com/ghosty-11).

[Rain courier design lab](examples/rain-courier.md) · [Blender mesh lab](examples/mesh-lab.md) · [First toggle](docs/first-toggle.md) · [Setup](docs/setup.md) · [Troubleshooting](docs/field-notes.md) · [Sources by lesson](docs/sources.md) · [Agent instructions](WORKSHOP.md)

## Start with the drawing

In the [rain courier design lab](examples/rain-courier.md), one folded corner becomes a cap pin, a cape and a satchel. Try the [GIMP palette](skills/vaw-anime-design/references/rain-courier.gpl), see why a gold pin disappears against mint hair in grayscale, and compare three ways to shade the same face. The drawing exercises need no avatar or Unity project.

![A comparison of busy, flat and grouped cel shadows on the same face](skills/vaw-cel-shading/references/shadow-study.svg)

## Start in five minutes

1. Download the Workshop ZIP from **Releases** or use **Code → Download ZIP**. Extract it **outside** the Unity project. This is not a `.unitypackage`.
2. Make a restorable copy of your project. Open the copy, select the avatar root in the Hierarchy and check its descriptor. If you're starting from scratch, follow [VRChat's first avatar guide](https://creators.vrchat.com/avatars/creating-your-first-avatar/) first.
3. **Working by hand?** Try [a visibility toggle using a cube](docs/first-toggle.md). It requires no purchased asset, plug-in or AI. **Using an agent?** Give it the folder and the prompt below. For automatic skill discovery, follow the [host setup](docs/setup.md#load-the-skills).
4. Copy the [brief](templates/brief.md) and [test card](templates/test-card.md) into your private workspace. See the [completed example](examples/lantern.md) for what to record. Keep the public kit separate from your avatar.

> Read WORKSHOP.md in the kit. Inspect only the selected avatar. Identify its rig, target platform and menu builders. Pick one existing accessory and trace what controls its visibility and physics. If you cannot inspect it, tell me what to check. Show me a reversible plan and one test that could disprove it. Don't edit, install, upload or send files anywhere.

## Recommended tools

Model Context Protocol (MCP) connects an assistant to a running app. The app plug-in and the MCP client entry are **two separate installations**. Start with Unity. Add the other bridges only when you need them.

| Job | Recommended connection | First read-only check |
| --- | --- | --- |
| Inspect the avatar and test animations | [Unity + TunaSync MCP](docs/setup.md#unity-and-tunasync) · [upstream](https://github.com/TunaSync-Studio/UnityMCP-VCC) | Confirm the exact project, active scene and selection. |
| Fit clothing, paint weights and edit shape keys | [Blender + MCP for Blender](docs/setup.md#blender-and-mcp-for-blender) · [upstream](https://github.com/ahujasid/mcp-for-blender) | List objects in a scratch scene and identify a renamed cube. |
| Recolor textures without flattening masks | [GIMP + GIMP MCP](docs/setup.md#gimp-and-gimp-mcp) · [upstream](https://github.com/gimp-mcp/gimp-mcp) | Read the size and layers of a blank test image. |

The [configuration example](examples/mcp.json) includes pinned launch commands, not credentials. Read the [setup guide](docs/setup.md) before enabling anything. These community tools can run code or change files. A local connection does **not** make a cloud assistant private. Test with disposable content first.

**Optional: [Codex for texture generation](docs/setup.md#codex-for-texture-generation).** Use built-in image generation to draft fabric patterns, decals or surface tiles. Try the same woven swatch on an avatar jacket and a world’s sofa. Finish seams and masks in GIMP, then check the fit in Blender and Unity. No extra MCP server is needed.

## Finish with a visual review

Every specialist uses the [same review loop](skills/vaw-verify/SKILL.md#review-loop). Open the result at its intended size, then inspect vulnerable joins or replay the movement. After a correction, look at the whole result again. A clean inspector report cannot show that the fingers hold the handle or the boots fit.

Record [what you actually saw](templates/test-card.md) on the saved output. For major art and releases, get an independent review. Without the required views, leave approval open. These are instructions for a creator or agent, not an automatic image checker.

## Practice before you rig

Try the [mesh lab](examples/mesh-lab.md) with three scratch shapes. Compare two hair locks with the same triangle count, decide whether to add sides or reshape a bottle lip, and find a blink that clips despite passing at both endpoints. No avatar or plug-in required.

For character work, [map the motion before placing loops](skills/vaw-humanoid-topology/references/patch-planning.md). For accessory details, [compare geometry, normals and baking](skills/vaw-mesh/references/shading-and-bakes.md) under the same light.

## Before replacing an FBX

**Keep the Unity prefab and its overrides.** Export from Blender to a staging folder first. Rehearse the replacement at the same path in a disposable copy of the project. Replace only the FBX, never its `.meta` file. Keeping the asset ID is necessary, but Unity also needs the correct meshes, bones and animation paths inside the model.

Follow the [prefab-safe FBX checklist](skills/vaw-mesh/references/fbx-reimport.md) before touching the working project. If the FBX belongs to a vendor or another avatar uses it, start with a private copy instead.

On a new or reimported Humanoid rig, check **Head → Jaw** even if Unity reports a valid mapping. Clear accidental hair assignments, but keep a real jaw used by **Jaw Flap Bone**.

## Pick the problem you have

| Symptom or goal | Start here |
| --- | --- |
| Several avatars share the same scene or assets | [Identify the target and owners](skills/vaw-preflight/SKILL.md) |
| Design a character, outfit and prop that look like a set | [Anime art direction](skills/vaw-anime-design/SKILL.md) |
| Understand hue, value, chroma and which accents stand out | [Color in context](skills/vaw-anime-design/references/color-and-value.md) |
| Shape facial shadows, outlines and material highlights | [Cel shading](skills/vaw-cel-shading/SKILL.md) and [lighting tests](skills/vaw-cel-shading/references/light-test.md) |
| Move from a rough blockout to a finished character | [Silhouette, sculpt, retopology and paint](skills/vaw-mesh/references/form-and-paint.md) |
| Choose how much geometry a mesh needs | [Start with the fewest useful quads](skills/vaw-mesh/SKILL.md#start-with-the-fewest-useful-quads) |
| Create clothing, shape folds or transfer weights across layers | [Garment construction](skills/vaw-garments/SKILL.md) |
| Make a bottle, hairpin, buckle or hanging charm | [Prop and accessory modeling](skills/vaw-props/SKILL.md) |
| Build an original stylized chibi avatar from 2D art sheets | [Stylized chibi character creation](skills/vaw-chibi-character/SKILL.md) |
| Convert a high-poly sculpt, scan or AI-generated 3D mesh into a clean VRChat avatar | [Sculpt-to-avatar hybrid retopology](skills/vaw-sculpt-to-avatar/SKILL.md) |
| Build stylized anime or chibi hair with clean silhouettes and shading | [Anime and chibi hair in Blender](skills/vaw-anime-hair/SKILL.md) |
| Shape bangs, fix a flipped curl or control a sliding highlight | [Hair construction and shading exercises](skills/vaw-anime-hair/references/hair-construction.md) |
| Audit or fix humanoid joint topology so bends deform cleanly when rigged | [Humanoid animation topology](skills/vaw-humanoid-topology/SKILL.md) |
| Reduce triangles, texture VRAM, material slots or PhysBone cost without ruining shape keys | [Mesh & NDMF optimization](skills/vaw-mesh-optimize/SKILL.md) |
| An outfit fits in Edit Mode but shifts when you press Play | [Outfits and accessories](skills/vaw-outfits/SKILL.md) |
| A sleeve clips halfway through a slider | [Mesh, weights and shape keys](skills/vaw-mesh/SKILL.md) |
| A recolor lost transparency or resets at runtime | [Textures and materials](skills/vaw-surfaces/SKILL.md) |
| A toggle sticks or the menu is hard to navigate | [Expressions and animations](skills/vaw-controls/SKILL.md) |
| A hand gesture overrides face tracking | [Tracking and lip sync](skills/vaw-face/SKILL.md) |
| Author eye sockets, closed eyelids, single tongue, chin falloff or SDK 3.10+ Native Face Tracking | [Native face tracking & facial anatomy](skills/vaw-native-face-tracking/SKILL.md) |
| Cloth floats, hair catches or a touch target misses | [PhysBones and contacts](skills/vaw-dynamics/SKILL.md) |
| Reduce cost without losing a feature | [Performance triage](skills/vaw-performance/SKILL.md) |
| Check the result before you share it | [Verification](skills/vaw-verify/SKILL.md) |

## Optional Unity editor tools

Copy either or both scripts from `tools/Editor/` into `Assets/Editor/` in a **copy** of an Avatars SDK project:

- **[AvatarWorkshop.cs](tools/Editor/AvatarWorkshop.cs):** Read-only inspector. Select one scene root with a VRC Avatar Descriptor and choose **Tools → Avatar Workshop → Inspect Selected Root**. Flags missing scripts/meshes/materials, mixed or external probe anchors, accidental Humanoid **Jaw** mappings, Blender FBX **Blend Shape Normals** import traps, and expression-menu issues in the Unity Console.
- **[AvatarWorkshopImportDefaults.cs](tools/Editor/AvatarWorkshopImportDefaults.cs):** Opt-in `AssetPostprocessor` that applies safe defaults to **newly imported** authored assets (`importSettingsMissing` only, skipping `Vendor`/`Donors`/`Third Party` folders so existing `.meta` files stay untouched): sets **Blend Shape Normals = Calculate** + **Legacy Blend Shape Normals** on new model imports where `Import BlendShapes` is enabled (Unity's default) and **Kaiser** mipmap filtering on new mipmapped textures. Best installed in a new project or kept permanently—adding or removing a model/texture `AssetPostprocessor` triggers a Unity Asset Pipeline v2 cached reimport across the project.

No bridge is needed. See [what the tools check and what they cannot prove](docs/review.md).

## What stays yours

The kit contains no avatar assets, vendor packages, bridge binaries, account settings or upload automation. It does not choose a license for your artwork. Check the terms for each base, texture, accessory and tool before sharing or sending material to a service. You control publishing in the VRChat SDK.

The Workshop is source-available under the [MIT + NO CLAUDE License (MITNC-1.0)](LICENSE). Section 2 excludes Anthropic and related parties as defined in the license. If you redistribute the kit or a substantial part of it, include the copyright and permission notices and keep the exclusion in effect.

Independent community project, not affiliated with VRChat. The idea of packaging creative workflows as portable skills was inspired by the [Agentic VRChat World Development Kit](https://github.com/tsuseki/Agentic-VRChat-World-Development-Kit). This is a separate implementation for avatars.
