#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    /// <summary>Crea escenas MainCity / DrivingTest y carpetas de la vertical slice (una vez).</summary>
    public static class ScarlineSliceProjectScaffold
    {
        const string ScenesFolder = "Assets/Scarline/Scenes";
        const string MainCityPath = ScenesFolder + "/MainCity.unity";
        const string DrivingTestPath = ScenesFolder + "/DrivingTest.unity";

        [MenuItem("SCARLINE/Project/Create Initial Slice Structure")]
        public static void CreateInitialSliceStructure()
        {
            EnsureFolder("Assets/Scarline", "City");
            EnsureFolder("Assets/Scarline", "Vehicles");
            EnsureFolder("Assets/Scarline", "Traffic");
            EnsureFolder("Assets/Scarline", "Police");
            EnsureFolder("Assets/Scarline", "Missions");
            EnsureFolder("Assets/Scarline", "UI");
            EnsureFolder("Assets/Scarline", "Materials");
            EnsureFolder("Assets/Scarline", "Data");
            EnsureScriptPrefabFolders();

            if (!File.Exists(MainCityPath))
                CreateMainCityScene();
            else
                Debug.Log("SCARLINE: MainCity.unity ya existe (no se sobrescribe).");

            if (!File.Exists(DrivingTestPath))
                CreateDrivingTestScene();
            else
                Debug.Log("SCARLINE: DrivingTest.unity ya existe (no se sobrescribe).");

            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SCARLINE: estructura inicial lista. Abre MainCity o DrivingTest y pulsa Play (aún sin gameplay).");
        }

        /// <summary>Llamado desde batchmode: Scarline.Editor.ScarlineSliceProjectScaffold.CreateInitialSliceStructure</summary>
        public static void RunFromBatch() => CreateInitialSliceStructure();

        [MenuItem("SCARLINE/Project/▶ Play DrivingTest (abre escena + Play)")]
        public static void PlayDrivingTest()
        {
            CreateAndOpenDrivingTest();
            if (!EditorApplication.isPlaying)
                EditorApplication.isPlaying = true;
        }

        [MenuItem("SCARLINE/Project/Open DrivingTest Scene (Play ready)")]
        public static void CreateAndOpenDrivingTest()
        {
            CreateInitialSliceStructure();
            if (!File.Exists(DrivingTestPath))
            {
                Debug.LogError("SCARLINE: no se encontró DrivingTest.unity");
                return;
            }

            EditorSceneManager.OpenScene(DrivingTestPath, OpenSceneMode.Single);
            Debug.Log("SCARLINE: escena DrivingTest abierta. Pulsa Play ▶");
        }

        /// <summary>Batch: Scarline.Editor.ScarlineSliceProjectScaffold.CreateAndOpenDrivingTest</summary>
        public static void RunOpenDrivingTestFromBatch() => CreateAndOpenDrivingTest();

        [InitializeOnLoadMethod]
        static void ProcessEditorCommandFlags()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;

                var projectRoot = Path.GetDirectoryName(Application.dataPath);
                if (projectRoot == null) return;

                var openFlag = Path.Combine(projectRoot, "Library", "ScarlineOpenDrivingTest.flag");
                if (File.Exists(openFlag))
                {
                    try { File.Delete(openFlag); } catch { /* ignore */ }
                    CreateAndOpenDrivingTest();
                }

                var playFlag = Path.Combine(projectRoot, "Library", "ScarlineEnterPlayDrivingTest.flag");
                if (!File.Exists(playFlag)) return;
                try { File.Delete(playFlag); } catch { /* ignore */ }
                PlayDrivingTest();
            };
        }

        static void EnsureScriptPrefabFolders()
        {
            var groups = new[] { "Core", "Vehicles", "City", "Traffic", "Police", "Missions", "UI" };
            foreach (var g in groups)
            {
                EnsureFolder("Assets/Scarline/Scripts", g);
                EnsureFolder("Assets/Scarline/Prefabs", g);
            }
        }

        static void EnsureFolder(string parent, string child)
        {
            var path = parent + "/" + child;
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(parent, child);
        }

        static void CreateMainCityScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            CreateSceneRoots(includeCityLayers: true);
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
            {
                EnsureFolder("Assets/Scarline", "Scenes");
            }

            EditorSceneManager.SaveScene(scene, MainCityPath);
        }

        static void CreateDrivingTestScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "[PLACEHOLDER] TestGround";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.transform.position = Vector3.zero;

            var spawn = new GameObject("[PLACEHOLDER] PlayerSpawn");
            spawn.transform.position = new Vector3(0f, 0.5f, 0f);

            CreateSceneRoots(includeCityLayers: false);

            if (!AssetDatabase.IsValidFolder(ScenesFolder))
                EnsureFolder("Assets/Scarline", "Scenes");

            EditorSceneManager.SaveScene(scene, DrivingTestPath);
        }

        static void CreateSceneRoots(bool includeCityLayers)
        {
            var world = new GameObject("_World");
            new GameObject("_Player").transform.SetParent(world.transform);
            new GameObject("_UI").transform.SetParent(world.transform);

            if (includeCityLayers)
            {
                new GameObject("_City").transform.SetParent(world.transform);
                new GameObject("_Traffic").transform.SetParent(world.transform);
                new GameObject("_Police").transform.SetParent(world.transform);
                new GameObject("_Missions").transform.SetParent(world.transform);
            }
        }

        static void UpdateBuildSettings()
        {
            var mainGuid = AssetDatabase.AssetPathToGUID(MainCityPath);
            var driveGuid = AssetDatabase.AssetPathToGUID(DrivingTestPath);
            var scenes = new List<EditorBuildSettingsScene>();

            if (!string.IsNullOrEmpty(mainGuid))
                scenes.Add(new EditorBuildSettingsScene(MainCityPath, true));
            if (!string.IsNullOrEmpty(driveGuid))
                scenes.Add(new EditorBuildSettingsScene(DrivingTestPath, true));

            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.path == MainCityPath || s.path == DrivingTestPath) continue;
                scenes.Add(s);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif