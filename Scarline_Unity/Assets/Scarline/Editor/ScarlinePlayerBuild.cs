#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlinePlayerBuild
    {
        const string ScenePath = "Assets/Scarline/Scenes/MainRace.unity";
        const string OutputDir = "Builds/Windows";
        const string ProductName = "Scarline";

        [MenuItem("Scarline/Build Windows Player")]
        public static void BuildWindowsMenu() => BuildWindows();

        public static void BuildWindows()
        {
            Directory.CreateDirectory(OutputDir);
            var exe = Path.Combine(OutputDir, $"{ProductName}.exe");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"Scarline build failed: {report.summary.result}");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"Scarline: ejecutable listo en {Path.GetFullPath(exe)}");
        }
    }
}
#endif