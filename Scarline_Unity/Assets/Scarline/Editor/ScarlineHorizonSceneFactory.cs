#if UNITY_EDITOR
using Scarline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    public static class ScarlineHorizonSceneFactory
    {
        public const string ScenePath = "Assets/Scarline/Scenes/ScarlineHorizon.unity";

        [MenuItem("SCARLINE/World/Generate Horizon Drive (reel style)")]
        public static void GenerateHorizonScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            ScarlineResourcesPublish.Publish();
            ScarlineCityLookSetup.EnsureProfile();
            ScarlineHdriSetup.Ensure();
            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: false);

            var world = new GameObject("HorizonWorld");
            var highway = world.AddComponent<ScarlineEndlessHighway>();
            var profile = ScarlineCityLookSetup.EnsureProfile();

            var highwaySo = new SerializedObject(highway);
            highwaySo.FindProperty("roadMaterial").objectReferenceValue = profile.road;
            highwaySo.FindProperty("grassMaterial").objectReferenceValue = profile.ground;
            highwaySo.FindProperty("laneMaterial").objectReferenceValue = profile.laneLine;
            highwaySo.ApplyModifiedPropertiesWithoutUndo();

            var bootGo = new GameObject("ScarlineHorizonBootstrap");
            bootGo.AddComponent<ScarlineHorizonBootstrap>();
            bootGo.AddComponent<ScarlineHorizonClimate>();
            bootGo.AddComponent<Scarline.UI.ScarlineHorizonMenu>();

            var hero = ScarlineAssetImport.LoadHeroPrefab();
            var carRoot = new GameObject("PlayerCar");
            GameObject body;
            if (hero)
                body = (GameObject)PrefabUtility.InstantiatePrefab(hero, carRoot.transform);
            else
                body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            if (!carRoot.GetComponent<Scarline.Vehicles.ScarlineVehicleVisual>())
                carRoot.AddComponent<Scarline.Vehicles.ScarlineVehicleVisual>();
            Scarline.Vehicles.ScarlineVehicleVisual.AlignBody(carRoot.transform);

            var rb = carRoot.AddComponent<Rigidbody>();
            rb.mass = 1350f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            carRoot.AddComponent<Scarline.Vehicles.VehicleController>();
            carRoot.AddComponent<BoxCollider>().size = new Vector3(2.1f, 0.65f, 4.6f);
            carRoot.transform.position = new Vector3(0f, 1.05f, 0f);

            highwaySo.FindProperty("followTarget").objectReferenceValue = carRoot.transform;
            highwaySo.ApplyModifiedPropertiesWithoutUndo();

            RenderSettings.skybox = null;

            if (!AssetDatabase.IsValidFolder("Assets/Scarline/Scenes"))
                AssetDatabase.CreateFolder("Assets/Scarline", "Scenes");

            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureInBuildSettings(ScenePath, first: true);
            AssetDatabase.SaveAssets();
            Debug.Log("SCARLINE Horizon: carretera infinita. Build WebGL (navegador) o Windows.");
        }

        public static void EnsureInBuildSettings(string path, bool first)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            foreach (var s in EditorBuildSettings.scenes)
                if (s.path != path) list.Add(s);

            list.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
#endif