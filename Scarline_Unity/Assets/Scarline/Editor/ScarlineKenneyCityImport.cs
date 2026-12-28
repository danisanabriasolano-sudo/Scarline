#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Import settings for Kenney CC0 City Kit meshes under Assets/ExternalAssets/CityKenney.</summary>
    public static class ScarlineKenneyCityImport
    {
        public const string Root = "Assets/ExternalAssets/CityKenney";

        static readonly string[] BlockBuildings =
        {
            "low-detail-building-a", "low-detail-building-b", "low-detail-building-c", "low-detail-building-d",
            "low-detail-building-e", "low-detail-building-f", "low-detail-building-g", "low-detail-building-h",
            "low-detail-building-i", "low-detail-building-j", "low-detail-building-k", "low-detail-building-l",
            "low-detail-building-m", "low-detail-building-n", "low-detail-building-wide-a", "low-detail-building-wide-b",
            "building-a", "building-b", "building-c", "building-d", "building-e", "building-f"
        };

        static readonly string[] LowDetailCommercial =
        {
            "low-detail-building-a", "low-detail-building-b", "low-detail-building-c", "low-detail-building-d",
            "low-detail-building-e", "low-detail-building-f", "low-detail-building-g", "low-detail-building-h",
            "low-detail-building-i", "low-detail-building-j", "low-detail-building-k", "low-detail-building-l",
            "low-detail-building-m", "low-detail-building-n", "low-detail-building-wide-a", "low-detail-building-wide-b"
        };

        static readonly string[] Skyscrapers =
        {
            "building-skyscraper-a", "building-skyscraper-b", "building-skyscraper-c",
            "building-skyscraper-d", "building-skyscraper-e"
        };

        static readonly string[] IndustrialBuildings =
        {
            "building-a", "building-b", "building-c", "building-d", "building-e",
            "building-f", "building-g", "building-h", "building-i", "building-j"
        };

        [MenuItem("Scarline/Import Kenney City Kit Settings")]
        public static void EnsureImported()
        {
            var absRoot = Path.Combine(Application.dataPath, "ExternalAssets", "CityKenney");
            if (!Directory.Exists(absRoot)) return;

            foreach (var path in Directory.GetFiles(absRoot, "*.glb", SearchOption.AllDirectories))
            {
                var rel = ToAssetPath(path);
                if (string.IsNullOrEmpty(rel)) continue;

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

            ScarlineKenneyMaterials.EnsureAll();

            AssetDatabase.SaveAssets();
            Debug.Log("Scarline: Kenney City Kit listo para colocar en escena.");
        }

        public static bool HasCityMeshes =>
            LoadGlb(CommercialPath(BlockBuildings[0])) != null;

        public static string PickCommercial(int seed, bool tallBlock)
        {
            var list = tallBlock ? Skyscrapers : BlockBuildings;
            return list[Mathf.Abs(seed) % list.Length];
        }

        public static string PickLowDetailCommercial(int seed) =>
            LowDetailCommercial[Mathf.Abs(seed) % LowDetailCommercial.Length];

        public static string PickIndustrial(int seed) =>
            IndustrialBuildings[Mathf.Abs(seed) % IndustrialBuildings.Length];

        public static GameObject LoadCommercial(string fileName) => LoadGlb(CommercialPath(fileName));

        public static GameObject LoadIndustrial(string fileName) => LoadGlb(IndustrialPath(fileName));

        public static GameObject LoadGlb(string assetPath) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

        public static string CommercialPath(string fileName) =>
            $"{Root}/commercial/Models/GLB format/{fileName}.glb";

        public static string IndustrialPath(string fileName) =>
            $"{Root}/industrial/Models/GLB format/{fileName}.glb";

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