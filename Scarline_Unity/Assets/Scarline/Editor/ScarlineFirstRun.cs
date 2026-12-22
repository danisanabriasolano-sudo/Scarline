#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    [InitializeOnLoad]
    public static class ScarlineFirstRun
    {
        static ScarlineFirstRun()
        {
            EditorApplication.delayCall += TryAutoSetup;
        }

        static void TryAutoSetup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            ScarlineAssetImport.EnsureVehicleModel();
            ScarlineHdriSetup.Ensure();
            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: true);
            ScarlineSceneFactory.EnsureMainRaceScene();
        }
    }

    public static class ScarlineSceneFactory
    {
        public const string ScenePath = "Assets/Scarline/Scenes/MainRace.unity";

        [MenuItem("Scarline/Open MainRace Scene")]
        public static void OpenMainRaceMenu()
        {
            RefreshMainRaceScene();
        }

        [MenuItem("Scarline/Create MainRace Scene")]
        public static void EnsureMainRaceScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scarline/Scenes"))
                AssetDatabase.CreateFolder("Assets/Scarline", "Scenes");

            var existing = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (existing)
            {
                RefreshMainRaceScene();
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetBootstrapInOpenScene();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            var scenes = EditorBuildSettings.scenes;
            var found = false;
            foreach (var s in scenes)
            {
                if (s.path == ScenePath) found = true;
            }

            if (!found)
            {
                var list = new EditorBuildSettingsScene[scenes.Length + 1];
                scenes.CopyTo(list, 0);
                list[^1] = new EditorBuildSettingsScene(ScenePath, true);
                EditorBuildSettings.scenes = list;
            }

            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void RefreshMainRaceScene()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            ScarlineUrbanTestZoneGenerator.BuildUrbanTestZone();

            var boot = SetBootstrapInOpenScene();
            var player = ScarlineUrbanTestZoneGenerator.EnsurePlayerCar(boot);
            ScarlineCityGenerator.WireCityGameplay(player);

            ScarlineV2Integration.EnsureV2BootstrapInScene();

            var police = Object.FindFirstObjectByType<Scarline.Police.PoliceChaser>();
            var routeRoot = GameObject.Find("TrafficRoute");
            if (police && routeRoot)
            {
                police.patrolRoute = new Transform[routeRoot.transform.childCount];
                for (var i = 0; i < police.patrolRoute.Length; i++)
                    police.patrolRoute[i] = routeRoot.transform.GetChild(i);
            }

            EditorSceneManager.SaveOpenScenes();
            Debug.Log("Scarline: MainRace + zona urbana de prueba + SCARLINE V2 gameplay.");
        }

        static Scarline.ScarlineRaceBootstrap SetBootstrapInOpenScene()
        {
            var root = GameObject.Find("ScarlineBootstrap");
            if (!root)
                root = new GameObject("ScarlineBootstrap");

            var boot = root.GetComponent<Scarline.ScarlineRaceBootstrap>();
            if (!boot) boot = root.AddComponent<Scarline.ScarlineRaceBootstrap>();
            AssignTextures(boot);
            ScarlineSurfaceMaterials.EnsureAll(boot.asphaltAlbedo, boot.asphaltNormal);
            ScarlineCityMaterials.EnsureAll(boot.asphaltAlbedo, boot.asphaltNormal,
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_rough_2k.jpg"));
            boot.groundMaterial = ScarlineSurfaceMaterials.Ground;
            boot.roadMaterial = ScarlineSurfaceMaterials.Road;
            boot.kerbMaterial = ScarlineSurfaceMaterials.Kerb;
            boot.policeMaterial = ScarlineSurfaceMaterials.Police;
            boot.cityLookProfile = ScarlineCityLookSetup.EnsureProfile();

            if (!root.GetComponent<Scarline.ScarlineGraphicsRuntime>())
                root.AddComponent<Scarline.ScarlineGraphicsRuntime>();

            EditorUtility.SetDirty(root);
            return boot;
        }

        static void AssignTextures(Scarline.ScarlineRaceBootstrap boot)
        {
            boot.asphaltAlbedo = AssetDatabase.LoadAssetAtPath<Texture2D>(
                                       "Assets/ExternalAssets/PolyHaven/Textures/asphalt_02_diff_2k.jpg")
                                   ?? AssetDatabase.LoadAssetAtPath<Texture2D>(
                                       "Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg");
            boot.asphaltNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(
                                       "Assets/ExternalAssets/PolyHaven/Textures/asphalt_02_nor_gl_2k.jpg")
                                   ?? AssetDatabase.LoadAssetAtPath<Texture2D>(
                                       "Assets/ExternalAssets/Textures/clean_asphalt_nor_gl_2k.jpg");

            var hero = ScarlineAssetImport.LoadHeroPrefab();
            if (hero) boot.heroVehiclePrefab = hero;
        }
    }
}
#endif