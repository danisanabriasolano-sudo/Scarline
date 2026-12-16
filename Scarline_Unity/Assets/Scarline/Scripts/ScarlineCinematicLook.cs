using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    /// <summary>Runtime polish: densidad atmosférica, reflejos y post más cinematográfico (SDR-safe).</summary>
    public static class ScarlineCinematicLook
    {
        static bool skyInstanced;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad() => Apply();

        public static void Apply()
        {
            if (Object.FindFirstObjectByType<ScarlineHorizonBootstrap>())
                return;

            EnsureSkyInstance();
            ApplyFogAndAmbient();
            ApplySun();
            ApplyVolumes();
            RefreshReflections();
        }

        static void EnsureSkyInstance()
        {
            if (skyInstanced) return;

            var sky = RenderSettings.skybox;
            if (!sky)
                sky = Resources.Load<Material>("Skybox");

            if (sky && sky.shader && sky.shader.name.Contains("Panoramic"))
            {
                var procedural = Resources.Load<Material>("Skybox");
                if (procedural && !procedural.shader.name.Contains("Panoramic"))
                    sky = procedural;
            }

            if (sky)
            {
                RenderSettings.skybox = sky;
                if (sky.HasProperty("_Exposure"))
                    sky.SetFloat("_Exposure", Mathf.Min(sky.GetFloat("_Exposure"), 0.98f));
                return;
            }

#if !UNITY_EDITOR
            RenderSettings.skybox = new Material(sky);
            skyInstanced = true;
            if (RenderSettings.skybox.HasProperty("_Exposure"))
            {
                var e = RenderSettings.skybox.GetFloat("_Exposure");
                RenderSettings.skybox.SetFloat("_Exposure", Mathf.Clamp(e, 0.92f, 1.08f));
            }
#endif
        }

        static void ApplyFogAndAmbient()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.54f, 0.64f, 0.78f);
            RenderSettings.fogDensity = Mathf.Clamp(RenderSettings.fogDensity, 0.0013f, 0.00155f);
            if (RenderSettings.fogDensity < 0.00135f)
                RenderSettings.fogDensity = 0.00142f;

            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.06f;
            RenderSettings.reflectionIntensity = 0.94f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        static void ApplySun()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (!light || light.type != LightType.Directional) continue;

                light.color = new Color(1f, 0.95f, 0.86f);
                light.intensity = Mathf.Clamp(light.intensity, 1.05f, 1.22f);
                if (light.intensity > 1.22f) light.intensity = 1.18f;
                light.shadows = LightShadows.Soft;
                light.shadowStrength = 0.86f;
                RenderSettings.sun = light;
            }
        }

        static void ApplyVolumes()
        {
            foreach (var volume in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include))
            {
                if (!volume || !volume.isGlobal) continue;
                volume.enabled = true;
                volume.weight = 0.68f;
            }

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                if (!cam || !cam.gameObject.scene.IsValid()) continue;
                cam.allowHDR = false;
                if (!cam.CompareTag("MainCamera") && !cam.name.Contains("Chase"))
                    continue;

                var data = cam.GetUniversalAdditionalCameraData();
                if (!data) data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();

                data.renderPostProcessing = true;
                data.allowHDROutput = false;
                data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                data.antialiasingQuality = AntialiasingQuality.High;
            }
        }

        static void RefreshReflections()
        {
            foreach (var driver in Object.FindObjectsByType<ScarlineReflectionDriver>(FindObjectsInactive.Include))
                driver.RenderAllProbes();
        }
    }
}