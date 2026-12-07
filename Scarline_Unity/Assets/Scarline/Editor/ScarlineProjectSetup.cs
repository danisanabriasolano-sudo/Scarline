#if UNITY_EDITOR
namespace Scarline.Editor
{
    public static class ScarlineProjectSetup
    {
        /// <summary>Llamado desde Setup-Unity-Project.ps1 en batchmode.</summary>
        public static void RunAll()
        {
            ScarlineAssetImport.EnsureVehicleModel();
            ScarlineGraphicsSetup.ApplyHighFidelity();
            ScarlineSceneFactory.EnsureMainRaceScene();
        }
    }
}
#endif