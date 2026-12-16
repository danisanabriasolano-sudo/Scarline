#if UNITY_EDITOR
namespace Scarline.Editor
{
    public static class ScarlineProjectSetup
    {
        /// <summary>Llamado desde Setup-Unity-Project.ps1 en batchmode.</summary>
        public static void RunAll()
        {
            ScarlineAssetImport.EnsureVehicleModel();
            ScarlineHeroVehicleMaterials.Ensure();
            ScarlineTrafficMaterials.EnsureAll();
            ScarlineResourcesPublish.Publish();
            ScarlineKenneyCityImport.EnsureImported();
            ScarlineCityLookSetup.EnsureProfile();
            ScarlineHdriSetup.Ensure();
            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: true);
            ScarlineSceneFactory.RefreshMainRaceScene();
        }

        public static void RunAllAndBuildWindows()
        {
            ScarlineHorizonSceneFactory.GenerateHorizonScene();
            RunAll();
            ScarlinePlayerBuild.BuildWindows();
        }

        /// <summary>Ligero: escena Horizon + assets mínimos + WebGL (navegador).</summary>
        public static void RunAllAndBuildWebGL()
        {
            ScarlineHorizonSceneFactory.GenerateHorizonScene();
            ScarlineAssetImport.EnsureVehicleModel();
            ScarlineHeroVehicleMaterials.Ensure();
            ScarlineResourcesPublish.Publish();
            ScarlineCityLookSetup.EnsureProfile();
            ScarlineHdriSetup.Ensure();
            ScarlineGraphicsSetup.ApplyHighFidelity(forceRebuildVolume: false);
            ScarlinePlayerBuild.BuildWebGL();
        }
    }
}
#endif