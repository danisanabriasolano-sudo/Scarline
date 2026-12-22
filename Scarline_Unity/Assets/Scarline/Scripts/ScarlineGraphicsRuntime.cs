using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Scarline
{
    /// <summary>
    /// Refuerza calidad en Play Mode si el proyecto ya usa URP.
    /// </summary>
    [ExecuteAlways]
    public class ScarlineGraphicsRuntime : MonoBehaviour
    {
        void OnEnable() => BoostPresentation();

        void Start() => Invoke(nameof(BoostPresentation), 0.15f);

        void BoostPresentation()
        {
            var scene = SceneManager.GetActiveScene();
            var sliceCity = scene.IsValid()
                && (scene.name.IndexOf("MainRace", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || scene.name.IndexOf("MainCity", System.StringComparison.OrdinalIgnoreCase) >= 0);

            var ultra = QualitySettings.names.Length - 1;
            if (ultra >= 0) QualitySettings.SetQualityLevel(ultra, true);

            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = Application.isEditor ? 4 : 2;
            QualitySettings.shadowDistance = 140f;
            Application.targetFrameRate = 120;

            if (RenderSettings.skybox)
                RenderSettings.ambientMode = AmbientMode.Skybox;

            foreach (var volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
            {
                if (!volume) continue;
                if (sliceCity)
                    volume.weight = 0f;
            }

            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (!cam) continue;
#if UNITY_EDITOR
                cam.allowHDR = !sliceCity;
                cam.allowMSAA = true;
#else
                cam.allowHDR = false;
                cam.allowMSAA = true;
#endif
                var data = cam.GetUniversalAdditionalCameraData();
                if (data)
                {
                    data.renderPostProcessing = !sliceCity;
                    data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    data.antialiasingQuality = AntialiasingQuality.High;
                    data.allowHDROutput = false;
                }

                ScarlineStartup.MakeCameraBuildSafe(cam);
            }
        }
    }
}