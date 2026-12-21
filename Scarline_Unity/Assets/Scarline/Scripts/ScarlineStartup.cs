using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    /// <summary>Garantiza cielo, sol y una cámara que renderiza en builds Windows.</summary>
    public static class ScarlineStartup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad()
        {
            EnsureSkybox();
            EnsureSun();
            EnsureActiveMainCamera();
        }

        static void EnsureSkybox()
        {
            if (RenderSettings.skybox) return;
            var sky = Resources.Load<Material>("SkyboxCity") ?? Resources.Load<Material>("Skybox");
            if (sky)
            {
                RenderSettings.skybox = sky;
                RenderSettings.ambientMode = AmbientMode.Trilight;
            }
        }

        static void EnsureSun()
        {
            if (RenderSettings.sun) return;
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var l in lights)
            {
                if (l.type != LightType.Directional) continue;
                RenderSettings.sun = l;
                if (!l.enabled) l.enabled = true;
                return;
            }
        }

        static void EnsureActiveMainCamera()
        {
            if (Camera.main != null && Camera.main.isActiveAndEnabled) return;

            Camera chosen = null;
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!cam.gameObject.scene.IsValid()) continue;
                chosen = cam;
                break;
            }

            if (!chosen) return;

            chosen.gameObject.SetActive(true);
            chosen.enabled = true;
            chosen.tag = "MainCamera";
            if (!chosen.TryGetComponent<AudioListener>(out _))
                chosen.gameObject.AddComponent<AudioListener>();

            MakeCameraBuildSafe(chosen);
        }

        public static void MakeCameraBuildSafe(Camera cam)
        {
            if (!cam) return;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 1500f;

            var urp = cam.GetUniversalAdditionalCameraData();
            if (!urp) urp = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;
            urp.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            urp.antialiasingQuality = AntialiasingQuality.High;
            urp.allowHDROutput = false;
        }
    }
}