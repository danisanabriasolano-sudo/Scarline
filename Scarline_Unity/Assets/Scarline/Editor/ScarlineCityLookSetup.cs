#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineCityLookSetup
    {
        public const string ProfilePath = "Assets/Scarline/Settings/ScarlineCityLookProfile.asset";

        public static Scarline.ScarlineCityLookProfile EnsureProfile()
        {
            ScarlineKenneyMaterials.EnsureAll();
            ScarlineCityMaterials.EnsureAll(
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_nor_gl_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_rough_2k.jpg"));

            var profile = AssetDatabase.LoadAssetAtPath<Scarline.ScarlineCityLookProfile>(ProfilePath);
            if (!profile)
            {
                profile = ScriptableObject.CreateInstance<Scarline.ScarlineCityLookProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            profile.kenneyCommercial = ScarlineKenneyMaterials.Commercial;
            profile.kenneyIndustrial = ScarlineKenneyMaterials.Industrial;
            profile.road = ScarlineCityMaterials.Road;
            profile.sidewalk = ScarlineCityMaterials.Walk;
            profile.ground = ScarlineCityMaterials.Ground;
            profile.park = ScarlineCityMaterials.Park;
            profile.laneLine = ScarlineCityMaterials.LaneLine;
            profile.streetLamp = ScarlineCityMaterials.StreetLamp;
            profile.windowGlow = ScarlineCityMaterials.WindowGlow;
            profile.heroVehicle = ScarlineKenneyMaterials.HeroVehicle;

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        public static void BindAndRepairCity(GameObject city)
        {
            var profile = EnsureProfile();
            var repair = city.GetComponent<Scarline.ScarlineCityMaterialRepair>();
            if (!repair) repair = city.AddComponent<Scarline.ScarlineCityMaterialRepair>();
            repair.profile = profile;
            repair.Apply();
            EditorUtility.SetDirty(city);
        }
    }
}
#endif