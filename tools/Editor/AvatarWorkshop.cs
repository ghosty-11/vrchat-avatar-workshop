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
                    var materials = renderer.sharedMaterials;
                    slots += materials.Length;
                    if (materials.Length == 0) Note($"No material slots: {Relative(node)}");
                    for (int i = 0; i < materials.Length; i++)
                        if (!materials[i]) Note($"Missing material [{i}]: {Relative(node)}");
                    var anchor = renderer.probeAnchor;
                    if (anchor && !anchor.IsChildOf(root.transform))
                        Note($"External probe anchor: {Relative(node)}");
                }
            }
            report.AppendLine($"Mesh renderers: {renderers} | Hidden or disabled: {hidden} | Slots: {slots}");
            if (!avatar.customExpressions)
                report.AppendLine("Default expressions. No custom menu checked.");
            else
                InspectExpressions(avatar, report, Note);

            return report.Append($"Findings: {findings} (review in context; not SDK validation)").ToString();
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
