using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    /// <summary>Runtime polish: cielo diurno procedural, ambiente legible y post SDR-safe.</summary>
    public static class ScarlineCinematicLook
    {
        static Material daylightSky;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad() => Apply();

        public static void Apply()
        {
            if (IsHorizonScene())
                return;

            EnsureDaylightSky();
            ApplyFogAndAmbient();
            ApplySun();
            ApplyVolumes();
            RefreshReflections();
        }

        static bool IsHorizonScene()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            return scene.IsValid() && scene.name.IndexOf("Horizon", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void EnsureDaylightSky()
        {
            var sky = RenderSettings.skybox;
            var needsReplace = !sky || !sky.shader
                || sky.shader.name.Contains("Panoramic")
                || sky.shader.name.Contains("InternalError")
                || !sky.shader.name.Contains("Procedural");

            if (needsReplace)
            {
                sky = Resources.Load<Material>("SkyboxCity");
                if (!sky || !sky.shader || !sky.shader.name.Contains("Procedural"))
                    sky = CreateDaylightSky();
            }

            if (!sky)
                sky = CreateDaylightSky();

            RenderSettings.skybox = sky;
            if (sky.HasProperty("_SkyTint"))
                sky.SetColor("_SkyTint", new Color(0.48f, 0.66f, 0.92f));
            if (sky.HasProperty("_GroundColor"))
                sky.SetColor("_GroundColor", new Color(0.42f, 0.46f, 0.40f));
            if (sky.HasProperty("_AtmosphereThickness"))
                sky.SetFloat("_AtmosphereThickness", 0.95f);
            if (sky.HasProperty("_Exposure"))
                sky.SetFloat("_Exposure", 1.18f);
        }

        static Material CreateDaylightSky()
        {
            if (daylightSky)
                return daylightSky;

            var shader = Shader.Find("Skybox/Procedural");
            if (!shader)
                return null;

            daylightSky = new Material(shader) { name = "ScarlineDaylightSky" };
            daylightSky.SetColor("_SkyTint", new Color(0.48f, 0.66f, 0.92f));
            daylightSky.SetColor("_GroundColor", new Color(0.42f, 0.46f, 0.40f));
            daylightSky.SetFloat("_AtmosphereThickness", 0.95f);
            daylightSky.SetFloat("_Exposure", 1.18f);
            daylightSky.SetFloat("_SunSize", 0.04f);
            return daylightSky;
        }

        static void ApplyFogAndAmbient()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.84f);
            RenderSettings.fogDensity = 0.0009f;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.72f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.52f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.42f, 0.44f, 0.38f);
            RenderSettings.ambientIntensity = 1.18f;
            RenderSettings.reflectionIntensity = 0.72f;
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
                light.shadowStrength = 0.62f;
                if (light.transform.eulerAngles.x < 25f || light.transform.eulerAngles.x > 70f)
                    light.transform.rotation = Quaternion.Euler(48f, -36f, 0f);
                RenderSettings.sun = light;
            }

            EnsureFillLight();
        }

        static void EnsureFillLight()
        {
            if (GameObject.Find("Scarline Fill Light"))
                return;

            var go = new GameObject("Scarline Fill Light");
            var fill = go.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.42f;
            fill.color = new Color(0.82f, 0.88f, 0.95f);
            fill.shadows = LightShadows.None;
            go.transform.rotation = Quaternion.Euler(22f, 128f, 0f);
        }

        static void ApplyVolumes()
        {
            foreach (var volume in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include))
            {
                if (!volume || !volume.isGlobal) continue;
                volume.enabled = true;
                volume.weight = 0f;
            }

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                if (!cam || !cam.gameObject.scene.IsValid()) continue;

#if UNITY_EDITOR
                cam.allowHDR = true;
#else
                cam.allowHDR = false;
#endif
                if (!cam.CompareTag("MainCamera") && !cam.name.Contains("Chase"))
                    continue;

                var data = cam.GetUniversalAdditionalCameraData();
                if (!data) data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();

                data.renderPostProcessing = false;
                data.allowHDROutput = false;
                data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                data.antialiasingQuality = AntialiasingQuality.High;
                cam.useOcclusionCulling = false;
                cam.clearFlags = CameraClearFlags.Skybox;
            }
        }

        static void RefreshReflections()
        {
            foreach (var driver in Object.FindObjectsByType<ScarlineReflectionDriver>(FindObjectsInactive.Include))
                driver.RenderAllProbes();
        }
    }
}
