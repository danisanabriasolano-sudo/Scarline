#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Copia prefab hero y texturas críticas a Resources para el .exe.</summary>
    public static class ScarlineResourcesPublish
    {
        const string HeroResourcePath = "Assets/Scarline/Resources/ScarlineHeroVehicle.prefab";

        public static void Publish()
        {
            ScarlineHeroVehicleMaterials.Ensure();
            ScarlineTrafficMaterials.EnsureAll();

            var hero = ScarlineAssetImport.LoadHeroPrefab();
            if (hero)
            {
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(HeroResourcePath);
                if (existing)
                    AssetDatabase.DeleteAsset(HeroResourcePath);

                var temp = Object.Instantiate(hero);
                temp.name = "ScarlineHeroVehicle";
                PrefabUtility.SaveAsPrefabAsset(temp, HeroResourcePath);
                Object.DestroyImmediate(temp);
            }

            EnsureTextureInResources("Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg");
            ScarlineCityLookSetup.EnsureProfile();
            AssetDatabase.SaveAssets();
        }

        static void EnsureTextureInResources(string sourcePath)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(sourcePath);
            if (!tex) return;

            var destPath = "Assets/Scarline/Resources/Textures/Asphalt_Albedo.jpg";
            if (!AssetDatabase.IsValidFolder("Assets/Scarline/Resources/Textures"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Scarline/Resources"))
                    AssetDatabase.CreateFolder("Assets/Scarline", "Resources");
                AssetDatabase.CreateFolder("Assets/Scarline/Resources", "Textures");
            }

            if (AssetDatabase.LoadAssetAtPath<Texture2D>(destPath) == null)
                AssetDatabase.CopyAsset(sourcePath, destPath);
        }
    }
}
#endif