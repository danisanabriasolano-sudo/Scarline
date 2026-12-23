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
            ScarlineTrafficMaterials.EnsureAll();
            ScarlineHeroVehicleMaterials.Ensure();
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
            profile.heroVehicleGlass = ScarlineKenneyMaterials.HeroVehicleGlass;
            profile.trafficBody = ScarlineTrafficMaterials.BodyBlue;
            profile.trafficCabin = ScarlineTrafficMaterials.Cabin;
            profile.trafficPolice = ScarlineTrafficMaterials.Police;
            profile.trafficBodies = ScarlineTrafficMaterials.TrafficPalette;

            var resourcesProfile = AssetDatabase.LoadAssetAtPath<Scarline.ScarlineCityLookProfile>(
                "Assets/Scarline/Resources/ScarlineCityLookProfile.asset");
            if (resourcesProfile)
                CopyProfile(profile, resourcesProfile);
            else
            {
                resourcesProfile = ScriptableObject.CreateInstance<Scarline.ScarlineCityLookProfile>();
                CopyProfile(profile, resourcesProfile);
                AssetDatabase.CreateAsset(resourcesProfile, "Assets/Scarline/Resources/ScarlineCityLookProfile.asset");
            }

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        static void CopyProfile(Scarline.ScarlineCityLookProfile from, Scarline.ScarlineCityLookProfile to)
        {
            to.kenneyCommercial = from.kenneyCommercial;
            to.kenneyIndustrial = from.kenneyIndustrial;
            to.road = from.road;
            to.sidewalk = from.sidewalk;
            to.ground = from.ground;
            to.park = from.park;
            to.laneLine = from.laneLine;
            to.streetLamp = from.streetLamp;
            to.windowGlow = from.windowGlow;
            to.heroVehicle = from.heroVehicle;
            to.heroVehicleGlass = from.heroVehicleGlass;
            to.trafficBody = from.trafficBody;
            to.trafficCabin = from.trafficCabin;
            to.trafficPolice = from.trafficPolice;
            to.trafficBodies = from.trafficBodies;
            EditorUtility.SetDirty(to);
        }

        public static void BindAndRepairCity(GameObject city)
        {
            if (!city) return;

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