#if UNITY_EDITOR
namespace Scarline.Editor
{
    public static class ScarlineProjectSetup
    {
        /// <summary>Llamado desde Setup-Unity-Project.ps1 en batchmode.</summary>
        public static void RunAll()
        {
            ScarlineAssetImport.EnsureVehicleModel();
            ScarlineKenneyCityImport.EnsureImported();
            ScarlineCityLookSetup.EnsureProfile();
            ScarlineHdriSetup.Ensure();
            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: true);
            ScarlineSceneFactory.EnsureMainRaceScene();
        }

        public static void RunAllAndBuildWindows()
        {
            RunAll();
            ScarlinePlayerBuild.BuildWindows();
        }
    }
}
#endif