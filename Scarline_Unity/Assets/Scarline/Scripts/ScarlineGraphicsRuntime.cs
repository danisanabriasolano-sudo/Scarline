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
        void OnEnable()
        {
            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = 4;
            Application.targetFrameRate = 120;

            var cam = Camera.main;
            if (cam)
            {
                cam.allowHDR = true;
                cam.allowMSAA = true;
            }

#if UNITY_URP
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                // Read-only at runtime; editor menu sets asset. Ensure main camera has post.
                var data = cam ? cam.GetUniversalAdditionalCameraData() : null;
                if (data) data.renderPostProcessing = true;
            }
#endif
        }
    }
}