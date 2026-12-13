# Replace an FBX without rebuilding the avatar prefab

**Keep the configured avatar. Replace only the model data it already uses.** Dragging a freshly imported model into the scene does not transfer your descriptor, overrides, controls or physics. This checklist is for a compatible edit, such as a sleeve adjustment. Renaming a skeleton, merging meshes or splitting a renderer requires a separate migration plan.

## 1. Find the actual source

In Unity, select the affected renderer on the **authored** avatar, including inactive objects. Click the Mesh reference on the Skinned Mesh Renderer or Mesh Filter to locate its asset in the Project window. Expand the model and identify the specific mesh. Check material assignments and the prefab's Overrides list.

| What the renderer uses | What to do |
| --- | --- |
| A private FBX you own, used only by the intended avatar | Rehearse a same-path update in a project copy. |
| A vendor FBX or a model shared by several avatars | Keep the original. If the license permits, import a separate working model with its own metadata. Assign the intended mesh on a test variant and verify its rig. A variant alone does not isolate a shared FBX. |
| A separate Unity mesh asset or a generated merge | Find the authoring step that supplies it. Replacing a similarly named FBX may have no effect. Never edit the generated output as the source. |

For a skinned mesh, verify bone order, bind poses and the renderer's root bone before changing its assignment. A matching object name or bone count does not establish compatibility. If the model also supplies the prefab hierarchy or humanoid Avatar, changing a mesh slot alone may be insufficient. Stop and plan the migration.

## 2. Make a recovery point

Save or separately preserve pending work. Back up the project or make a private checkpoint containing the FBX, its matching `.fbx.meta`, the prefab and variants, relevant scenes, materials, animation assets and their metadata. Keep backups **outside** the project's `Assets` folder. Confirm you can restore them together.

Record the following before export:

- The original relative path, importer settings, rig type and Avatar assignment. Check units, axes, normals and tangents, blendshape import, skin weights, hierarchy optimization, exposed transforms, embedded clips and material remaps.
- The armature, object and mesh names, bone paths including helper and endpoint bones, renderer paths and material slot order. Preserve case and distinguish duplicate names under different parents.
- Existing overrides, nonzero blendshape values, viseme and blink mappings, animation bindings, constraints, PhysBone roots and collider references. Capture a neutral pose and one difficult motion.

**Why the file name is not enough:** Unity stores the asset's globally unique identifier (GUID) and importer settings in its `.meta` file. A serialized reference also has a **local file ID** for the object inside the asset. A surviving GUID cannot guarantee the right mesh or clip survives. Animation paths and index-based mappings can also break independently.

If you have an Editor tool, compare the GUID and local file ID of each referenced persistent mesh and clip before and after the same-path test. Use `AssetDatabase.TryGetGUIDAndLocalFileIdentifier` with `out long localId`. Do not compare temporary instance IDs or expect a separately imported copy to have the original GUID. Without a tool, inspect the actual assignments and test their behavior. Mark ID comparison unverified.

## 3. Rehearse before touching the working project

1. Make a disposable copy of the complete Unity project with its metadata intact. Open that copy with the same editor and packages. Confirm the original configured prefab works there. Do not copy a second set of identical `.meta` files into the same project.
2. In Blender, duplicate the source file. Export a **no-edit** control outside Unity. Match the established export selection, object names, transforms, axes, units, armature and animation settings. Watch for `.001` suffixes, new wrapper objects, leaf bones and omitted non-deforming helpers. Do not apply transforms or modifiers indiscriminately.
3. Close the disposable project's editor. Copy the completed FBX over the existing file at the **same path** in that project. For example, replace `Assets/Working/Coat.fbx` and leave `Assets/Working/Coat.fbx.meta` in place. Do not delete the asset in Unity first, replace the `.prefab`, copy a staging `.meta`, unpack the avatar or use **Apply All**.
4. Reopen the copy, let Unity finish importing and inspect the existing prefab instance using the checks in section 4. A side-by-side import can test shape, but it does not test the original reference chain. If the control fails, correct the export process before editing the mesh.
5. Restore the test project to the checkpoint. Make the intended Blender edit, export to staging and repeat the same-path rehearsal with the edited file. Use that exact tested export for the working project only after the comparison passes.

## 4. Verify the existing instance

### Check the Humanoid Jaw slot on first import and reimport

A green check in Unity means it found the required bones. It does not prove that **Jaw** points to the right transform. Skip this check for Generic rigs.

1. Select the FBX in the Project window. For a Humanoid rig, open **Rig → Configure → Mapping → Head** and inspect **Jaw**. If the rig uses **Copy From Other Avatar**, inspect the source Avatar mapping. Check its other users before changing it.
2. Select the assigned transform and follow its hierarchy. Check what it actually deforms. If Unity chose a hair strand, tongue or accessory, clear the **Jaw** slot to **None**. Do not delete, rename or reparent the bone.
3. Check **VRC Avatar Descriptor → LipSync** and any facial animation or tracking setup. For blendshape-driven speech with no jaw-bone consumer, leave the slot empty. For **Jaw Flap Bone**, map the actual jaw and check the descriptor's bone assignment. If it is missing, stop and resolve the rig or choose a supported alternative with the creator. Preserve intentional jaw drivers.
4. Choose **Apply**, then **Done**. Reopen the mapping after import. Test speech, silence and head turns with tracking off and on where available. Confirm that speaking moves the mouth, not the hair.

See [Unity's Humanoid configuration guide](https://docs.unity3d.com/2022.3/Documentation/Manual/ConfiguringtheAvatar.html) and [VRChat's lip sync modes](https://creators.vrchat.com/avatars/creating-your-first-avatar/).

### Check the prefab

- Check the Console and the prefab's Overrides list before saving anything. Look for lost overrides, unexpected new children, missing references and a mesh that resolves to the wrong sub-asset. Check other consumers too.
- Confirm rig mapping, root bone, renderer bones, bounds in motion, material order and externally assigned materials. Test a bend and a twist. A stationary mesh can look correct with the wrong bind poses.
- Test each affected blendshape at zero, halfway and full. Check names **and order** where consumers use indices. Test speech, blink, relevant toggles, sockets and simulated chains. Recheck animated transform paths after processing.
- Check the original prefab, its variant and the normal processed result. Reopen the saved project and repeat the failing pose. A clean Console alone is not a pass.

## If anything breaks

Stop. Don't save the broken overrides, auto-assign by name or rebuild the avatar to hide the failure. Preserve unrelated edits separately. Close the project, restore the original FBX and its exact matching metadata from the same checkpoint, and restore only the affected authored files if they changed. Reopen and verify the baseline. If the original metadata is lost, recover it from backup rather than guessing a GUID or editing prefab YAML.

Unity references: [asset metadata](https://docs.unity3d.com/2022.3/Documentation/Manual/AssetMetadata.html), [GUID and local file ID](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.TryGetGUIDAndLocalFileIdentifier.html), [model import settings](https://docs.unity3d.com/2022.3/Documentation/Manual/FBXImporter-Model.html) and [prefab variants](https://docs.unity3d.com/2022.3/Documentation/Manual/PrefabVariants.html).
