#if UNITY_EDITOR
using UnityEditor;

namespace Scarline.Editor
{
    public static class ScarlineAssetImport
    {
        public const string HeroGlbPath = "Assets/ExternalAssets/Vehicles/Spectral_GT_RS_CC0.glb";

        public static void EnsureVehicleModel()
        {
            if (AssetImporter.GetAtPath(HeroGlbPath) is ModelImporter importer)
            {
                ApplyHeroImportSettings(importer);
                return;
            }

            AssetDatabase.ImportAsset(HeroGlbPath, ImportAssetOptions.ForceUpdate);
            if (AssetImporter.GetAtPath(HeroGlbPath) is ModelImporter created)
                ApplyHeroImportSettings(created);
        }

        static void ApplyHeroImportSettings(ModelImporter importer)
        {
            importer.globalScale = 1f;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.materialLocation = ModelImporterMaterialLocation.External;
            importer.SaveAndReimport();
        }

        public static UnityEngine.GameObject LoadHeroPrefab()
        {
            EnsureVehicleModel();
            return AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(HeroGlbPath);
        }
    }
}
#endif