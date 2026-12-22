using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    /// <summary>WebGL / Iris Xe: sin Shader Graph glTF, sin post pesado, cielo simple.</summary>
    public static class ScarlineWebGlPresentation
    {
        static Material roadFallback;
        static Material grassFallback;
        static Material laneFallback;

        public static bool Active =>
#if UNITY_WEBGL
            true;
#else
            false;
#endif

        public static void Apply(ScarlineCityLookProfile look = null)
        {
            if (!Active) return;

            look ??= Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.52f, 0.62f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.44f, 0.4f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.24f, 0.2f);
            RenderSettings.reflectionIntensity = 0.35f;

            QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.antiAliasing = 0;

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (light.type != LightType.Directional) continue;
                light.shadows = LightShadows.None;
                light.intensity = 1.15f;
                light.color = new Color(1f, 0.96f, 0.88f);
                RenderSettings.sun = light;
            }

            foreach (var volume in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include))
                volume.weight = 0f;

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                if (!cam.CompareTag("MainCamera")) continue;
                var data = cam.GetUniversalAdditionalCameraData();
                if (data) data.renderPostProcessing = false;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.55f, 0.68f, 0.82f);
            }

            EnsureFallbacks(look);
        }

        public static void FixWorldRenderers()
        {
            if (!Active) return;
            EnsureFallbacks(Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile"));

            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                var goName = mr.gameObject.name;
                if (goName == "Road" && roadFallback)
                    mr.sharedMaterial = roadFallback;
                else if (goName == "Terrain" && grassFallback)
                    mr.sharedMaterial = grassFallback;
                else if (goName == "Dash" && laneFallback)
                    mr.sharedMaterial = laneFallback;
                else if (ScarlineUrpMaterialUtil.NeedsWebGlFallback(mr.sharedMaterial))
                    mr.sharedMaterial = goName.Contains("Road") ? roadFallback : grassFallback;
            }
        }

        static void EnsureFallbacks(ScarlineCityLookProfile look)
        {
            roadFallback ??= PickLit(look?.road, new Color(0.22f, 0.23f, 0.25f));
            grassFallback ??= PickLit(look?.ground, new Color(0.38f, 0.52f, 0.34f));
            laneFallback ??= PickLit(look?.laneLine, new Color(0.92f, 0.88f, 0.42f));
        }

        static Material PickLit(Material fromProfile, Color solid)
        {
            if (fromProfile && fromProfile.shader && fromProfile.shader.name.Contains("Universal Render Pipeline/Lit")
                && !ScarlineUrpMaterialUtil.NeedsWebGlFallback(fromProfile))
                return fromProfile;

            return CreateSolidLit(solid);
        }

        static Material CreateSolidLit(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit")
                         ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            var m = new Material(shader);
            m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.05f);
            return m;
        }
    }
}