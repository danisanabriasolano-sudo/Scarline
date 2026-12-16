using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
            var ultra = QualitySettings.names.Length - 1;
            if (ultra >= 0) QualitySettings.SetQualityLevel(ultra, true);

            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = Application.isEditor ? 4 : 2;
            QualitySettings.shadowDistance = 140f;
            Application.targetFrameRate = 120;

            if (RenderSettings.skybox)
                RenderSettings.ambientMode = AmbientMode.Skybox;

            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (!cam) continue;
#if UNITY_EDITOR
                cam.allowHDR = true;
                cam.allowMSAA = true;
#else
                cam.allowHDR = false;
                cam.allowMSAA = true;
#endif
                var data = cam.GetUniversalAdditionalCameraData();
                if (data)
                {
#if UNITY_EDITOR
                    data.renderPostProcessing = true;
                    data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    data.antialiasingQuality = AntialiasingQuality.High;
#else
                    data.renderPostProcessing = true;
                    data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    data.antialiasingQuality = AntialiasingQuality.High;
#endif
                    data.allowHDROutput = false;
                }

                ScarlineStartup.MakeCameraBuildSafe(cam);
            }
        }
    }
}