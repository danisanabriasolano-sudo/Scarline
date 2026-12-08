using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_URP
using UnityEngine.Rendering.Universal;
#endif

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
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowDistance = 180f;
            Application.targetFrameRate = 120;

            if (RenderSettings.skybox)
                RenderSettings.ambientMode = AmbientMode.Skybox;

#if UNITY_URP
            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (!cam) continue;
                cam.allowHDR = true;
                cam.allowMSAA = true;
                var data = cam.GetUniversalAdditionalCameraData();
                if (data)
                {
                    data.renderPostProcessing = true;
                    data.antialiasing = AntialiasingMode.TemporalAntiAliasing;
                    data.antialiasingQuality = AntialiasingQuality.High;
                    data.taaSettings.quality = TemporalAAQuality.High;
                    data.taaSettings.baseBlendFactor = 0.875f;
                    data.taaSettings.jitterScale = 0.85f;
                }
            }
#endif
        }
    }
}