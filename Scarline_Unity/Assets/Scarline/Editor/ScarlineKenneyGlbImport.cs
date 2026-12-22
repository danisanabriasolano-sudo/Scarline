#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Import settings comunes para GLB/GLTF Kenney en ExternalAssets.</summary>
    public static class ScarlineKenneyGlbImport
    {
        public const string CarRoot = "Assets/ExternalAssets/CarKenney/Models/Models/GLB format";
        public const string RoadRoot = "Assets/ExternalAssets/RoadKenney/Models/Models/GLB format";
        public const string NatureRoot = "Assets/ExternalAssets/NatureKenney/Models/Models/GLTF format";

        public static void EnsureAllFoldersImported()
        {
            EnsureFolder(CarRoot);
            EnsureFolder(RoadRoot);
            EnsureFolder(NatureRoot);
            ScarlineKenneyCityImport.EnsureImported();
            ScarlineKenneyMaterials.EnsureAll();
            AssetDatabase.SaveAssets();
            Debug.Log("Scarline: Kenney GLB/GLTF import settings aplicados (carreteras, coches, naturaleza, ciudad).");
        }

        public static void EnsureFolder(string assetsRelativeRoot)
        {
            var abs = Path.Combine(Application.dataPath, "..", assetsRelativeRoot).Replace('\\', '/');
            abs = Path.GetFullPath(abs);
            if (!Directory.Exists(abs))
            {
                Debug.LogWarning($"Scarline: falta carpeta Kenney {assetsRelativeRoot}");
                return;
            }

            foreach (var path in Directory.GetFiles(abs, "*.glb", SearchOption.AllDirectories))
                ApplyModelImporter(ToAssetPath(path));
            foreach (var path in Directory.GetFiles(abs, "*.gltf", SearchOption.AllDirectories))
                ApplyModelImporter(ToAssetPath(path));
        }

        public static GameObject LoadGlb(string assetPath) =>
            string.IsNullOrEmpty(assetPath)
                ? null
                : AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

        static void ApplyModelImporter(string rel)
        {
            if (string.IsNullOrEmpty(rel)) return;

            if (AssetImporter.GetAtPath(rel) is ModelImporter importer)
            {
                importer.globalScale = 1f;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.materialLocation = ModelImporterMaterialLocation.External;
                importer.animationType = ModelImporterAnimationType.None;
                importer.importAnimation = false;
                importer.SaveAndReimport();
            }
            else
            {
                AssetDatabase.ImportAsset(rel, ImportAssetOptions.ForceUpdate);
            }
        }

        static string ToAssetPath(string fullPath)
        {
            fullPath = fullPath.Replace('\\', '/');
            var data = Application.dataPath.Replace('\\', '/');
            if (!fullPath.StartsWith(data)) return null;
            return "Assets" + fullPath.Substring(data.Length);
        }
    }
}
#endif