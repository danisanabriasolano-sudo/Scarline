#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Abre MainRace al cargar el proyecto y al pulsar Play desde una escena vacía.</summary>
    [InitializeOnLoad]
    public static class ScarlineEditorWorkspace
    {
        const string MainRacePath = ScarlineSceneFactory.ScenePath;

        static ScarlineEditorWorkspace()
        {
            EditorApplication.delayCall += OnEditorLoaded;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnEditorLoaded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!System.IO.File.Exists(MainRacePath)) return;

            var active = EditorSceneManager.GetActiveScene();
            if (active.path == MainRacePath) return;

            // Escena nueva (Untitled) o plantilla por defecto sin contenido Scarline.
            if (string.IsNullOrEmpty(active.path) || active.name is "Untitled" or "SampleScene")
            {
                EditorSceneManager.OpenScene(MainRacePath, OpenSceneMode.Single);
                ScarlineSceneFactory.RefreshMainRaceScene();
            }
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            if (Object.FindAnyObjectByType<Scarline.ScarlineRaceBootstrap>()) return;

            EditorSceneManager.OpenScene(MainRacePath, OpenSceneMode.Single);
        }
    }
}
#endif