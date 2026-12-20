# Review a change

Follow the [review loop](../skills/vaw-verify/SKILL.md#review-loop) and record results on the [test card](../templates/test-card.md). For an audit, inspect the available evidence and stop at findings. Don't install the optional tools or change the project.

## How to inspect a correction

Suppose a boot fits in front view but a strip of calf appears through the side in a crouch. Keep that angle, the matching standing view and the other boot as a control. On the corrected copy, check the cuff and both neighboring seams, replay the crouch and return, then look at the whole figure. Confirm that the feet still meet the ground and the pose still reads at normal size. Repeat the decisive view on the imported mesh.

For an illustration, inspect the actual page at reading size and enlarge contact points. Trace the limb through the cuff, count the fingers around a handle and compare the bag with its detail panel. Check both page themes if supported. Preserve an intentional low-contrast example in a palette study. Don't redesign a control to make it stand out.

A report that says “no errors” cannot establish either result. If you can't open the required view, record the missing evidence instead of approving it.

## Optional Unity report

The [single-file inspector](../tools/Editor/AvatarWorkshop.cs) uses Unity Editor and VRChat Avatars SDK 3 APIs. It does not depend on a particular rig, avatar product or MCP connection. A compile error elsewhere in the project can prevent it from appearing.

1. In a disposable project copy, first check the Console for existing errors. Review the script. Copy **only** `AvatarWorkshop.cs` to `Assets/Editor/`, outside folders with custom assembly definitions. Wait for Unity to finish compiling. Never overwrite another script.
2. In the **Hierarchy**, select exactly one scene GameObject with a VRC Avatar Descriptor. Don't select the prefab asset, mesh child or a container with multiple avatars. If using a build processor, distinguish its generated object from the original.
3. Choose **Tools → Avatar Workshop → Inspect Selected Root**. Open the **Console** and expand the report. Repeat on the processed copy if your workflow exposes one. Treat all output as private: relative names and Console metadata can identify your project.
4. To remove the tool, delete only the added script through Unity's Project window. Wait for compilation. It doesn't add an avatar component or require a scene save.

The command reads the selection and writes a Console message. It does not modify assets or scene objects, contact a server, invoke build processors, or upload. Installing a script is still a project change. Normal Unity imports and other plug-ins can run when it compiles.

| Observation | What to check next |
| --- | --- |
| Missing scripts or mesh/material slots | Locate the relative path, including inactive objects. Check dependency versions and whether the empty slot is intentional before removing anything. |
| External or mixed probe anchors | Compare with the intended rig and generated result. A builder may remap anchors. Mixed set/unset anchors across renderers are flagged because mismatched anchors can cause lighting seams (for example, between separate head and body meshes). |
| Blend Shape Normals (`Import` or non-legacy `Calculate`) | On Blender-exported FBX files with shape keys, `Import` freezes rest normals onto closed eyes and deformed cloth, while `Calculate` without `Legacy Blend Shape Normals` triggers a VRChat SDK3 blocker. Set `Calculate` before enabling `Legacy` (or use [AvatarWorkshopImportDefaults.cs](../tools/Editor/AvatarWorkshopImportDefaults.cs) for newly imported authored FBX files). |
| Humanoid Jaw mapped while LipSync is not `JawFlapBone` | Inspect **Rig → Configure → Mapping → Head → Jaw** and clear accidental hair/accessory assignments. |
| Duplicate or undeclared parameter | Inspect the assigned custom parameter asset and generated names. Missing assets may be supplied by a builder. |
| Too many controls, empty page or missing submenu | Check the generated page after any pagination. Repeated links are counted, not treated as errors. |
| Missing puppet axis | Confirm the axis assignments, not just the optional main parameter. |

**Limits:** counts are not performance ranks. Slots are counted per MeshRenderer or SkinnedMeshRenderer, not per unique material or draw call. The report follows reachable custom menus once per asset. It does not evaluate animator paths, type conversions, shader cost, face mappings, dynamic contact behavior, actual motion, permissions or network sync. The cost comes from the installed SDK, not a hard-coded budget. Large reports can be truncated by the Console.

### Compatibility check

Tested in Unity 2022.3.22f1 with VRChat Avatars SDK 3.10.6:
- **`AvatarWorkshop.cs`:** Compiled with `0` errors and executed **Tools → Avatar Workshop → Inspect Selected Root** with `0` exceptions across both the baseline checks (inactive renderers, external anchors, missing slots, missing axes, duplicate parameters, empty or oversized menus, repeated links, nested descriptors) and the expanded checks (mixed probe anchors, Blend Shape Normals, Humanoid Jaw).
- **`AvatarWorkshopImportDefaults.cs`:** Compiled with `0` errors in Unity 2022.3.22f1 and left existing `.fbx.meta` files byte-identical on disk. End-to-end verification on brand-new (`importSettingsMissing == true`) FBX and PNG assets should be smoke-tested in a fresh or disposable copy of your project before relying on automatic defaults.

### Try a controlled failure

On a disposable copy with no existing script errors, run the report once. Add an inactive child called `Probe` with a Skinned Mesh Renderer and no mesh. Run it again. Look for `Missing mesh: Probe`, including when the child is inactive. Remove the trial child and confirm the finding disappears. If an unrelated avatar appears in the report, stop and inspect your selection.

### Optional import defaults (`AvatarWorkshopImportDefaults.cs`)

Copy [AvatarWorkshopImportDefaults.cs](../tools/Editor/AvatarWorkshopImportDefaults.cs) into `Assets/Editor/` if you want Unity to apply two workshop defaults automatically on **new** authored imports (`AssetImporter.importSettingsMissing == true`, never rewriting existing `.meta` files and skipping `Donors`, `Vendor`, `Vendors`, `Third Party`, `ThirdParty`, and `Packages` path segments):

- **Models with `Import BlendShapes` enabled (Unity's default):** sets `importBlendShapeNormals = ModelImporterNormals.Calculate` and enables `Legacy Blend Shape Normals` via `SerializedObject` (`legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes = true`).
- **Mipmapped textures:** sets `mipmapFilter = TextureImporterMipFilter.KaiserFilter`.

Edit `IncludedRoots` at the top of the file if you want to restrict it to a single folder such as `"Assets/Avatars/"`. Remove the file through Unity's Project window to disable it.

> **Unity Asset Pipeline v2 note:** Adding or removing any `AssetPostprocessor` that implements `OnPreprocessModel` or `OnPreprocessTexture` changes Unity's project-wide importer hash and triggers a full reimport of cached Library artifacts for all models and textures in the project. Existing `.meta` files are not modified, but in a large multi-avatar project the cache rebuild can take several minutes and resurface pre-existing warnings from third-party assets. Install `AvatarWorkshopImportDefaults.cs` in a new project or when you plan to keep it permanently rather than adding and removing it temporarily.

## Review without automation

- **Source reviewer:** identify all consumers and a way to restore the prior state. Flag changes outside the approved files. Compare private copies against vendor originals.
- **Motion reviewer:** reproduce the worst pose from a fresh start. Record the transition into it and the return. Test both a relevant feature and one that should stay unchanged.
- **Platform reviewer:** check processed controls, package versions, SDK findings and target-device appearance. Mark absent hardware and untested network cases explicitly.

These roles are prompts, not bundled services. For ordinary work, you can perform the checks yourself. For major art and releases, ask a second person or a fresh agent to inspect the permitted deliverable without seeing your conclusions or edit history. Request a verdict per piece, a precise location for each defect and a minimal correction. Verify findings in the actual views. Recheck changed pieces independently after a fix. Self-review doesn't replace a required second opinion.

If evidence conflicts, keep the last good copy and show the creator the difference. Don't distribute private assets or publish a result to obtain a review.

References: [Unity Editor menu commands](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MenuItem.html), [expression menus](https://creators.vrchat.com/avatars/expression-menu-and-controls/) and [performance ranks](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/).
