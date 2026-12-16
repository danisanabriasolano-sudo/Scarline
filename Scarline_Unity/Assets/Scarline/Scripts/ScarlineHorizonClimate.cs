using UnityEngine;
using UnityEngine.Rendering;

namespace Scarline
{
    /// <summary>Climas estilo juego en navegador: Q / E para cambiar paisaje.</summary>
    public sealed class ScarlineHorizonClimate : MonoBehaviour
    {
        [System.Serializable]
        struct Preset
        {
            public string displayName;
            public Color fogColor;
            public float fogDensity;
            public Color ambientSky;
            public Color ambientEquator;
            public Color ambientGround;
            public Color sunColor;
            public float sunIntensity;
            public Vector3 sunEuler;
            public float postWeight;
            public Color grassTint;
        }

        [SerializeField] Preset[] presets =
        {
            new()
            {
                displayName = "Horizonte dorado",
                fogColor = new Color(0.72f, 0.58f, 0.48f),
                fogDensity = 0.0011f,
                ambientSky = new Color(0.55f, 0.62f, 0.82f),
                ambientEquator = new Color(0.62f, 0.52f, 0.42f),
                ambientGround = new Color(0.18f, 0.16f, 0.14f),
                sunColor = new Color(1f, 0.88f, 0.68f),
                sunIntensity = 1.05f,
                sunEuler = new Vector3(18f, -28f, 0f),
                postWeight = 0.55f,
                grassTint = new Color(0.42f, 0.58f, 0.38f)
            },
            new()
            {
                displayName = "Mediodía claro",
                fogColor = new Color(0.62f, 0.74f, 0.88f),
                fogDensity = 0.00085f,
                ambientSky = new Color(0.62f, 0.78f, 0.95f),
                ambientEquator = new Color(0.55f, 0.62f, 0.58f),
                ambientGround = new Color(0.22f, 0.24f, 0.2f),
                sunColor = new Color(1f, 0.98f, 0.92f),
                sunIntensity = 1.18f,
                sunEuler = new Vector3(48f, -35f, 0f),
                postWeight = 0.42f,
                grassTint = new Color(0.48f, 0.66f, 0.42f)
            },
            new()
            {
                displayName = "Atardecer violeta",
                fogColor = new Color(0.52f, 0.38f, 0.58f),
                fogDensity = 0.00125f,
                ambientSky = new Color(0.38f, 0.32f, 0.62f),
                ambientEquator = new Color(0.72f, 0.42f, 0.38f),
                ambientGround = new Color(0.14f, 0.1f, 0.16f),
                sunColor = new Color(1f, 0.62f, 0.48f),
                sunIntensity = 0.92f,
                sunEuler = new Vector3(8f, -22f, 0f),
                postWeight = 0.62f,
                grassTint = new Color(0.35f, 0.48f, 0.32f)
            },
            new()
            {
                displayName = "Carretera nocturna",
                fogColor = new Color(0.08f, 0.1f, 0.18f),
                fogDensity = 0.0016f,
                ambientSky = new Color(0.12f, 0.14f, 0.28f),
                ambientEquator = new Color(0.08f, 0.1f, 0.16f),
                ambientGround = new Color(0.04f, 0.04f, 0.06f),
                sunColor = new Color(0.55f, 0.68f, 1f),
                sunIntensity = 0.38f,
                sunEuler = new Vector3(-12f, 40f, 0f),
                postWeight = 0.48f,
                grassTint = new Color(0.12f, 0.18f, 0.14f)
            },
            new()
            {
                displayName = "Nublado",
                fogColor = new Color(0.58f, 0.6f, 0.64f),
                fogDensity = 0.0019f,
                ambientSky = new Color(0.48f, 0.52f, 0.56f),
                ambientEquator = new Color(0.42f, 0.44f, 0.46f),
                ambientGround = new Color(0.2f, 0.2f, 0.22f),
                sunColor = new Color(0.92f, 0.94f, 0.98f),
                sunIntensity = 0.72f,
                sunEuler = new Vector3(32f, -50f, 0f),
                postWeight = 0.38f,
                grassTint = new Color(0.38f, 0.44f, 0.36f)
            }
        };

        int index;
        Light sun;

        public string CurrentName => presets.Length > 0 ? presets[index].displayName : "";

        void Start()
        {
            sun = FindSun();
            Apply(index);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
                Apply((index - 1 + presets.Length) % presets.Length);
            if (Input.GetKeyDown(KeyCode.E))
                Apply((index + 1) % presets.Length);
        }

        void Apply(int newIndex)
        {
            if (presets == null || presets.Length == 0) return;
            index = newIndex;
            var p = presets[index];

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = p.fogColor;
            RenderSettings.fogDensity = p.fogDensity;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = p.ambientSky;
            RenderSettings.ambientEquatorColor = p.ambientEquator;
            RenderSettings.ambientGroundColor = p.ambientGround;
            RenderSettings.reflectionIntensity = 0.88f;

            if (!sun) sun = FindSun();
            if (sun)
            {
                sun.color = p.sunColor;
                sun.intensity = p.sunIntensity;
                sun.transform.rotation = Quaternion.Euler(p.sunEuler);
                RenderSettings.sun = sun;
            }

            foreach (var volume in FindObjectsByType<Volume>(FindObjectsInactive.Include))
            {
                if (!volume.isGlobal) continue;
                volume.weight = p.postWeight;
            }

            TintGrass(p.grassTint);
        }

        static Light FindSun()
        {
            foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (light.type == LightType.Directional)
                    return light;
            }

            return null;
        }

        void TintGrass(Color tint)
        {
            foreach (var mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                if (!mr.gameObject.name.Contains("Terrain")) continue;
                if (!mr.sharedMaterial || !mr.sharedMaterial.HasProperty("_BaseColor")) continue;
                var block = new MaterialPropertyBlock();
                mr.GetPropertyBlock(block);
                block.SetColor("_BaseColor", tint);
                mr.SetPropertyBlock(block);
            }
        }
    }
}