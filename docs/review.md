# Review a change

Use the [test card](../templates/test-card.md) to record results. Try to make the change fail. A pass should describe the behavior observed, not the name of the tool that ran.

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
| External probe anchor | Compare with the intended rig and generated result. A builder may remap it. An unset anchor is not flagged. |
| Duplicate or undeclared parameter | Inspect the assigned custom parameter asset and generated names. Missing assets may be supplied by a builder. |
| Too many controls, empty page or missing submenu | Check the generated page after any pagination. Repeated links are counted, not treated as errors. |
| Missing puppet axis | Confirm the axis assignments, not just the optional main parameter. |

**Limits:** counts are not performance ranks. Slots are counted per MeshRenderer or SkinnedMeshRenderer, not per unique material or draw call. The report follows reachable custom menus once per asset. It does not evaluate animator paths, type conversions, shader cost, face mappings, dynamic contact behavior, actual motion, permissions or network sync. The cost comes from the installed SDK, not a hard-coded budget. Large reports can be truncated by the Console.

### Compatibility check

Tested in an isolated Unity 2022.3.22f1 project with the Avatars SDK 3.10.6. A synthetic hierarchy exercised inactive renderers, external anchors, missing slots, missing axes, duplicate parameters, empty or oversized menus, repeated links and nested descriptors. This checks the inspector, not a particular avatar or bridge installation.

### Try a controlled failure

On a disposable copy with no existing script errors, run the report once. Add an inactive child called `Probe` with a Skinned Mesh Renderer and no mesh. Run it again. Look for `Missing mesh: Probe`, including when the child is inactive. Remove the trial child and confirm the finding disappears. If an unrelated avatar appears in the report, stop and inspect your selection.

## Review without automation

- **Source reviewer:** identify all consumers and a way to restore the prior state. Flag changes outside the approved files. Compare private copies against vendor originals.
- **Motion reviewer:** reproduce the worst pose from a fresh start. Record the transition into it and the return. Test both a relevant feature and one that should stay unchanged.
- **Platform reviewer:** check processed controls, package versions, SDK findings and target-device appearance. Mark absent hardware and untested network cases explicitly.

These roles are independent review prompts, not bundled services. You can perform them yourself. Reopen the saved source and repeat the decisive test. If evidence differs, the creator decides whether to revise or roll back.

References: [Unity Editor menu commands](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MenuItem.html), [expression menus](https://creators.vrchat.com/avatars/expression-menu-and-controls/) and [performance ranks](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/).
