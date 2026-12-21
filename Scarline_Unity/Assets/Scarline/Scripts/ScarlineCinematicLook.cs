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
            if (sky && sky.shader && sky.shader.name.Contains("Procedural"))
            {
                if (sky.HasProperty("_Exposure"))
                    sky.SetFloat("_Exposure", Mathf.Clamp(sky.GetFloat("_Exposure"), 1.12f, 1.38f));
                if (sky.HasProperty("_GroundColor"))
                    sky.SetColor("_GroundColor", new Color(0.34f, 0.38f, 0.42f));
                return;
            }

            if (!sky)
                sky = Resources.Load<Material>("Skybox");

            if (sky && sky.shader && sky.shader.name.Contains("Panoramic"))
            {
                sky = Resources.Load<Material>("SkyboxCity");
                if (!sky || !sky.shader || !sky.shader.name.Contains("Procedural"))
                {
                    sky = new Material(Shader.Find("Skybox/Procedural"));
                    sky.SetColor("_SkyTint", new Color(0.52f, 0.68f, 0.92f));
                    sky.SetColor("_GroundColor", new Color(0.34f, 0.38f, 0.42f));
                    sky.SetFloat("_Exposure", 1.22f);
                }
            }

            if (sky)
            {
                RenderSettings.skybox = sky;
                if (sky.HasProperty("_Exposure"))
                    sky.SetFloat("_Exposure", Mathf.Clamp(sky.GetFloat("_Exposure"), 1.05f, 1.35f));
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
            RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.84f);
            RenderSettings.fogDensity = Mathf.Clamp(RenderSettings.fogDensity, 0.00085f, 0.0012f);
            if (RenderSettings.fogDensity > 0.00115f)
                RenderSettings.fogDensity = 0.001f;

            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.14f;
            RenderSettings.reflectionIntensity = 0.88f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        static void ApplySun()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (!light || light.type != LightType.Directional) continue;

                light.color = new Color(1f, 0.95f, 0.86f);
                light.intensity = Mathf.Clamp(light.intensity, 1.12f, 1.28f);
                if (light.intensity < 1.12f) light.intensity = 1.18f;
                light.shadows = LightShadows.Soft;
                light.shadowStrength = 0.72f;
                if (light.transform.eulerAngles.x < 25f || light.transform.eulerAngles.x > 70f)
                    light.transform.rotation = Quaternion.Euler(48f, -36f, 0f);
                RenderSettings.sun = light;
            }
        }

        static void ApplyVolumes()
        {
            foreach (var volume in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include))
            {
                if (!volume || !volume.isGlobal) continue;
                volume.enabled = true;
                volume.weight = 0.38f;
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
                cam.useOcclusionCulling = false;
            }
        }

        static void RefreshReflections()
        {
            foreach (var driver in Object.FindObjectsByType<ScarlineReflectionDriver>(FindObjectsInactive.Include))
                driver.RenderAllProbes();
        }
    }
}