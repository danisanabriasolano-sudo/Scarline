#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlinePlayerBuild
    {
        const string HorizonScene = "Assets/Scarline/Scenes/ScarlineHorizon.unity";
        const string MainRaceScene = "Assets/Scarline/Scenes/MainRace.unity";
        const string WindowsOutputDir = "Builds/Windows";
        const string WebGlOutputDir = "Builds/WebGL";
        const string ProductName = "Scarline";

        [MenuItem("Scarline/Build Windows Player")]
        public static void BuildWindowsMenu() => BuildWindows();

        [MenuItem("Scarline/Build WebGL Player (navegador)")]
        public static void BuildWebGlMenu() => BuildWebGL();

        public static void BuildWindows()
        {
            EnsureHorizonScene();
            Directory.CreateDirectory(WindowsOutputDir);
            var exe = Path.Combine(WindowsOutputDir, $"{ProductName}.exe");
            BuildPlayer(BuildTarget.StandaloneWindows64, exe);
        }

        public static void BuildWebGL()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                Debug.LogError(
                    "Scarline: falta el módulo WebGL en Unity Hub (Add modules → WebGL Build Support).");
                EditorApplication.Exit(1);
                return;
            }

            EnsureHorizonScene();
            ApplyWebGlPlayerSettings();
            Directory.CreateDirectory(WebGlOutputDir);
            var indexHtml = Path.Combine(WebGlOutputDir, "index.html");
            BuildPlayer(BuildTarget.WebGL, indexHtml);
        }

        static void EnsureHorizonScene()
        {
            if (!File.Exists(HorizonScene))
                ScarlineHorizonSceneFactory.GenerateHorizonScene();
        }

        static string PlayScenePath =>
            File.Exists(HorizonScene) ? HorizonScene : MainRaceScene;

        static void BuildPlayer(BuildTarget target, string locationPathName)
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { PlayScenePath },
                locationPathName = locationPathName,
                target = target,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"Scarline build failed: {report.summary.result}");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"Scarline: build listo en {Path.GetFullPath(locationPathName)}");
        }

        static void ApplyWebGlPlayerSettings()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.runInBackground = true;
            QualitySettings.SetQualityLevel(2, applyExpensiveChanges: true);
        }
    }
}
#endif