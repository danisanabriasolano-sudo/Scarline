#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Scarline.Editor
{
    /// <summary>Refreshes URP assets immediately before player builds.</summary>
    public sealed class ScarlineUrpBuildRepair : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.StandaloneWindows64 &&
                report.summary.platform != BuildTarget.StandaloneWindows)
                return;

            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: false);
        }
    }
}
#endif