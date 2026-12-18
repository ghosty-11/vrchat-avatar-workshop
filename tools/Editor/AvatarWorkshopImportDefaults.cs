// Copy this file into Assets/Editor in a Unity project to apply safe import defaults
// to newly imported authored assets without mutating established .meta files.
//
// NOTE (Unity Asset Pipeline v2): Adding or removing ANY AssetPostprocessor that
// implements OnPreprocessModel or OnPreprocessTexture changes Unity's project-wide
// importer dependency hash and triggers a full reimport of cached Library artifacts
// for all models and textures in the project (existing .meta files stay untouched,
// but reimporting a large multi-avatar project can take several minutes and resurface
// pre-existing vendor import warnings). Install in a new/clean project or when you
// intend to keep the postprocessor permanently rather than toggling it on and off.
#if UNITY_EDITOR
using System;
using UnityEditor;

namespace AvatarWorkshop
{
    internal sealed class ImportDefaults : AssetPostprocessor
    {
        // Restrict to authored paths by editing these prefixes if your project keeps
        // original avatars under a dedicated folder (for example, "Assets/Avatars/").
        static readonly string[] IncludedRoots = { "Assets/" };

        static readonly string[] ExcludedSegments =
        {
            "Donors",
            "Vendor",
            "Vendors",
            "Third Party",
            "ThirdParty",
            "Packages",
        };

        void OnPreprocessModel()
        {
            var importer = assetImporter as ModelImporter;
            if (importer == null || !IsNewAuthoredAsset(importer, assetPath)) return;
            if (!importer.importBlendShapes) return;

            // Blender's FBX exporter omits deformed blendshape normal deltas. Setting
            // Calculate + Legacy recalculates smooth closed-eyelid and cloth normals
            // without triggering VRChat SDK3's non-legacy Calculate upload blocker.
            importer.importBlendShapeNormals = ModelImporterNormals.Calculate;
            using (var serialized = new SerializedObject(importer))
            {
                var legacy = serialized.FindProperty("legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes");
                if (legacy != null)
                {
                    legacy.boolValue = true;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        void OnPreprocessTexture()
        {
            var importer = assetImporter as TextureImporter;
            if (importer == null || !IsNewAuthoredAsset(importer, assetPath)) return;
            if (!importer.mipmapEnabled) return;

            importer.mipmapFilter = TextureImporterMipFilter.KaiserFilter;
        }

        static bool IsNewAuthoredAsset(AssetImporter importer, string path)
        {
            // Never alter settings on already-imported assets with existing .meta files.
            if (!importer.importSettingsMissing || string.IsNullOrEmpty(path)) return false;

            bool inRoot = false;
            for (int i = 0; i < IncludedRoots.Length; i++)
            {
                if (path.StartsWith(IncludedRoots[i], StringComparison.Ordinal))
                {
                    inRoot = true;
                    break;
                }
            }
            if (!inRoot) return false;

            for (int i = 0; i < ExcludedSegments.Length; i++)
            {
                if (path.IndexOf("/" + ExcludedSegments[i] + "/", StringComparison.OrdinalIgnoreCase) >= 0)
                    return false;
            }
            return true;
        }
    }
}
#endif
