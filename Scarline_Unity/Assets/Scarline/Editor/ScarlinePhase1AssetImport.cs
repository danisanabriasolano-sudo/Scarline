#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Fase 1 — importar packs CC0 ya descargados y validar materiales URP.</summary>
    public static class ScarlinePhase1AssetImport
    {
        [MenuItem("Scarline/Phase 1/Import All (Kenney + Poly Haven + MainRace refresh)")]
        public static void ImportAllMenu()
        {
            ImportKenneyAndMaterials();
            ScarlineSceneFactory.RefreshMainRaceScene();
            ScarlineCityLookSetup.BindAndRepairCity(GameObject.Find(Scarline.ScarlineWorldNames.CityRoot));
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("Scarline Fase 1: importación completa. Pulsa Play en MainRace y revisa la consola.");
        }

        [MenuItem("Scarline/Phase 1/Import Kenney + Material Settings")]
        public static void ImportKenneyAndMaterials()
        {
            ScarlineKenneyGlbImport.EnsureAllFoldersImported();
            ScarlineAssetImport.EnsureVehicleModel();
            if (!ScarlineKenneyVehicleImport.HasTrafficMeshes)
                Debug.LogWarning("Scarline: Kenney Car Kit no encontrado — ejecuta Tools/Descargar-Fase1-Assets.ps1");
            ScarlinePolyHavenImport.WireCityMaterials();
            AssetDatabase.Refresh();
        }

        [MenuItem("Scarline/Phase 1/Scan Pink Materials In Scene")]
        public static void ScanPinkMaterials()
        {
            var missing = 0;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r || !r.sharedMaterial) continue;
                if (r.sharedMaterial.shader && r.sharedMaterial.shader.name.Contains("Hidden"))
                    continue;
                if (r.sharedMaterial.shader == null || r.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
                {
                    Debug.LogWarning($"Material rosa: {r.name} → {r.sharedMaterial?.name}", r);
                    missing++;
                }
            }

            Debug.Log(missing == 0
                ? "Scarline Fase 1: 0 materiales rosas detectados en escena abierta."
                : $"Scarline Fase 1: {missing} renderer(s) con shader roto — ejecuta Import Kenney + Material Settings.");
        }
    }
}
#endif