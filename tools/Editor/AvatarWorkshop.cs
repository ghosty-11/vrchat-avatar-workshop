// Copy this file into Assets/Editor in an Avatars SDK project. No runtime component.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;
using Control = VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionsMenu.Control;

namespace AvatarWorkshop
{
    public static class SelectedRoot
    {
        [MenuItem("Tools/Avatar Workshop/Inspect Selected Root")]
        static void InspectSelection()
        {
            var root = Selection.objects.Length == 1 ? Selection.activeGameObject : null;
            Debug.Log(Inspect(root), root);
        }

        public static string Inspect(GameObject root)
        {
            if (!root || EditorUtility.IsPersistent(root) || !root.scene.isLoaded ||
                !root.TryGetComponent<VRCAvatarDescriptor>(out var avatar))
                return "Select one loaded scene object with a VRC Avatar Descriptor.";

            if (root.GetComponentsInChildren<VRCAvatarDescriptor>(true).Length != 1 ||
                root.GetComponentsInParent<VRCAvatarDescriptor>(true).Length != 1)
                return "Selection includes multiple descriptors. Inspect an isolated copy.";

            var report = new StringBuilder("Avatar Workshop | Selection only, including inactive objects\n");
            int findings = 0;
            void Note(string message)
            {
                report.Append("- ").AppendLine(message);
                findings++;
            }

            string Relative(Transform node) => node == root.transform
                ? "(root)" : AnimationUtility.CalculateTransformPath(node, root.transform);

            int renderers = 0, hidden = 0, slots = 0;
            var checkedModels = new HashSet<string>(StringComparer.Ordinal);
            var anchorSet = new HashSet<Transform>();
            bool hasUnsetAnchor = false;
            foreach (var node in root.GetComponentsInChildren<Transform>(true))
            {
                int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject);
                if (missing > 0) Note($"Missing scripts ({missing}): {Relative(node)}");
                foreach (var renderer in node.GetComponents<Renderer>())
                {
                    if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                    renderers++;
                    if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) hidden++;
                    var mesh = renderer is SkinnedMeshRenderer skin
                        ? skin.sharedMesh : node.GetComponent<MeshFilter>()?.sharedMesh;
                    if (!mesh) Note($"Missing mesh: {Relative(node)}");
                    else if (renderer is SkinnedMeshRenderer && mesh.blendShapeCount > 0)
                        InspectBlendShapeNormals(mesh, checkedModels, Note);
                    var materials = renderer.sharedMaterials;
                    slots += materials.Length;
                    if (materials.Length == 0) Note($"No material slots: {Relative(node)}");
                    for (int i = 0; i < materials.Length; i++)
                        if (!materials[i]) Note($"Missing material [{i}]: {Relative(node)}");
                    var anchor = renderer.probeAnchor;
                    if (anchor)
                    {
                        anchorSet.Add(anchor);
                        if (!anchor.IsChildOf(root.transform))
                            Note($"External probe anchor: {Relative(node)}");
                    }
                    else hasUnsetAnchor = true;
                }
            }
            if (anchorSet.Count > 1 || (anchorSet.Count == 1 && hasUnsetAnchor))
                Note($"Mixed probe anchors across renderers ({anchorSet.Count} set, unset present={hasUnsetAnchor})");
            InspectHumanoidJaw(root, avatar, Note);
            report.AppendLine($"Mesh renderers: {renderers} | Hidden or disabled: {hidden} | Slots: {slots}");
            if (!avatar.customExpressions)
                report.AppendLine("Default expressions. No custom menu checked.");
            else
                InspectExpressions(avatar, report, Note);

            return report.Append($"Findings: {findings} (review in context; not SDK validation)").ToString();
        }

        static void InspectBlendShapeNormals(Mesh mesh, HashSet<string> checkedModels, Action<string> note)
        {
            string assetPath = AssetDatabase.GetAssetPath(mesh);
            if (string.IsNullOrEmpty(assetPath) || !checkedModels.Add(assetPath)) return;
            var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (!importer || !importer.importBlendShapes) return;

            bool legacy;
            using (var serialized = new SerializedObject(importer))
            {
                var legacyProp = serialized.FindProperty("legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes");
                if (legacyProp == null) return;
                legacy = legacyProp.boolValue;
            }

            if (importer.importBlendShapeNormals == ModelImporterNormals.Import && !legacy)
            {
                note($"Blend Shape Normals = Import on '{assetPath}' (verify deformed closed-eye/cloth normals in Unity; Blender FBX omits normal deltas)");
            }
            else if (importer.importBlendShapeNormals == ModelImporterNormals.Calculate && !legacy)
            {
                note($"Blend Shape Normals = Calculate without Legacy on '{assetPath}' (VRChat SDK3 flags non-legacy Calculate as a build blocker)");
            }
        }

        static void InspectHumanoidJaw(GameObject root, VRCAvatarDescriptor avatar, Action<string> note)
        {
            if (!root.TryGetComponent<Animator>(out var animator) || !animator.isHuman) return;
            var jaw = animator.GetBoneTransform(HumanBodyBones.Jaw);
            if (!jaw) return;
            if (avatar.lipSync != VRC.SDKBase.VRC_AvatarDescriptor.LipSyncStyle.JawFlapBone)
            {
                string path = AnimationUtility.CalculateTransformPath(jaw, root.transform);
                note($"Humanoid Jaw mapped to '{path}' while LipSync is {avatar.lipSync} (verify not accidental hair/accessory mapping)");
            }
        }

        static void InspectExpressions(VRCAvatarDescriptor avatar, StringBuilder report, Action<string> note)
        {
            var declared = new HashSet<string>(StringComparer.Ordinal);
            var parameters = avatar.expressionParameters;
            bool canCompare = parameters && parameters.parameters != null;
            if (!canCompare) note("Missing expression parameters. Parameter matching skipped.");
            else
            {
                bool complete = true;
                foreach (var entry in parameters.parameters)
                {
                    if (entry == null) { complete = false; note("Missing parameter entry"); continue; }
                    if (string.IsNullOrWhiteSpace(entry.name)) continue;
                    if (!declared.Add(entry.name)) note($"Duplicate parameter: {entry.name}");
                }
                if (complete) report.AppendLine($"Expression cost in bits (SDK): {parameters.CalcTotalCost()}");
            }

            if (!avatar.expressionsMenu) { note("Missing expressions menu"); return; }
            var seen = new HashSet<VRCExpressionsMenu>();
            var pending = new Queue<(VRCExpressionsMenu menu, string path)>();
            pending.Enqueue((avatar.expressionsMenu, "Menu"));
            int links = 0;
            while (pending.Count != 0)
            {
                var (menu, path) = pending.Dequeue();
                // A shared page or a deliberate back-link isn't automatically an error.
                if (!seen.Add(menu)) { links++; continue; }
                var controls = menu.controls;
                if (controls == null || controls.Count == 0) { note($"Empty menu: {path}"); continue; }
                if (controls.Count > 8) note($"{controls.Count} controls (maximum 8): {path}");
                for (int i = 0; i < controls.Count; i++)
                {
                    var c = controls[i];
                    if (c == null) { note($"Missing control: {path}[{i}]"); continue; }
                    string here = path + "/" + (string.IsNullOrWhiteSpace(c.name) ? $"[{i}]" : c.name);
                    if (c.type == Control.ControlType.SubMenu)
                    {
                        if (c.subMenu) pending.Enqueue((c.subMenu, here));
                        else note($"Missing submenu: {here}");
                    }
                    void CheckName(string name, bool required, string role)
                    {
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            if (required) note($"Missing {role}: {here}");
                        }
                        else if (canCompare && !declared.Contains(name))
                            note($"Undeclared {role} '{name}': {here}");
                    }
                    CheckName(c.parameter?.name,
                        c.type == Control.ControlType.Button || c.type == Control.ControlType.Toggle, "parameter");
                    int axes = c.type == Control.ControlType.RadialPuppet ? 1 :
                        c.type == Control.ControlType.TwoAxisPuppet ? 2 :
                        c.type == Control.ControlType.FourAxisPuppet ? 4 : 0;
                    for (int j = 0; j < axes; j++)
                    {
                        string name = c.subParameters != null && j < c.subParameters.Length
                            ? c.subParameters[j]?.name : null;
                        CheckName(name, true, $"axis {j + 1}");
                    }
                }
            }
            report.AppendLine($"Menus: {seen.Count} | Shared or returning links: {links}");
        }
    }
}
#endif
