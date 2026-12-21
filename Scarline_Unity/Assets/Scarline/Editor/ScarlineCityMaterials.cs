#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Materiales persistidos para la ciudad (texturas 2K, no colores planos).</summary>
    public static class ScarlineCityMaterials
    {
        const string Dir = "Assets/Scarline/Settings/Materials";
        public const string GroundPath = Dir + "/M_City_Ground.mat";
        public const string RoadPath = Dir + "/M_City_Road.mat";
        public const string WalkPath = Dir + "/M_City_Sidewalk.mat";
        public const string FacadeAPath = Dir + "/M_City_FacadeA.mat";
        public const string FacadeBPath = Dir + "/M_City_FacadeB.mat";
        public const string GlassPath = Dir + "/M_City_Glass.mat";
        public const string ParkPath = Dir + "/M_City_Park.mat";
        public const string SkyboxPath = Dir + "/M_Skybox_City.mat";
        public const string LanePath = Dir + "/M_City_LaneLine.mat";
        public const string WindowGlowPath = Dir + "/M_City_WindowGlow.mat";
        public const string LampPath = Dir + "/M_City_StreetLamp.mat";

        public static void EnsureAll(Texture2D albedo, Texture2D normal, Texture2D rough)
        {
            if (!AssetDatabase.IsValidFolder(Dir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Scarline/Settings"))
                    AssetDatabase.CreateFolder("Assets/Scarline", "Settings");
                AssetDatabase.CreateFolder("Assets/Scarline/Settings", "Materials");
            }

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!lit)
            {
                Debug.LogError("Scarline: falta URP Lit.");
                return;
            }

            SaveLit(GroundPath, lit, new Color(0.36f, 0.44f, 0.32f), 0.16f, 0.02f);
            SaveTiled(RoadPath, lit, new Color(0.78f, 0.78f, 0.80f), albedo, normal, 0.42f, 0.08f, new Vector2(6f, 32f));
            SaveTiled(WalkPath, lit, new Color(0.78f, 0.78f, 0.76f), albedo, normal, 0.28f, 0f, 12f);
            SaveTiled(FacadeAPath, lit, new Color(0.62f, 0.68f, 0.74f), albedo, normal, 0.55f, 0.12f, new Vector2(2.5f, 8f));
            SaveTiled(FacadeBPath, lit, new Color(0.78f, 0.65f, 0.52f), albedo, normal, 0.48f, 0.08f, new Vector2(2.2f, 7f));

            var glass = LoadOrCreate(GlassPath, lit);
            glass.SetColor("_BaseColor", new Color(0.12f, 0.28f, 0.42f, 1f));
            glass.SetFloat("_Smoothness", 0.92f);
            glass.SetFloat("_Metallic", 0.65f);
            glass.EnableKeyword("_EMISSION");
            glass.SetColor("_EmissionColor", new Color(0.05f, 0.12f, 0.22f) * 1.8f);
            EditorUtility.SetDirty(glass);

            var park = LoadOrCreate(ParkPath, lit);
            park.SetColor("_BaseColor", new Color(0.14f, 0.34f, 0.16f));
            park.SetFloat("_Smoothness", 0.12f);
            EditorUtility.SetDirty(park);

            SaveEmissive(LanePath, lit, new Color(0.95f, 0.92f, 0.75f), 2.4f);
            SaveEmissive(WindowGlowPath, lit, new Color(0.45f, 0.75f, 1.05f), 3.2f);
            SaveEmissive(LampPath, lit, new Color(1f, 0.92f, 0.72f), 5.5f);

            EnsureSkyboxOnly();
            if (rough) ApplyRoughnessHint(RoadPath, rough);

            AssetDatabase.SaveAssets();
        }

        public static void EnsureSkyboxOnly() => EnsureSkybox();

        static void ApplyRoughnessHint(string matPath, Texture2D rough)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!mat || !rough) return;
            mat.SetTexture("_MetallicGlossMap", rough);
            mat.EnableKeyword("_METALLICGLOSSMAP");
            EditorUtility.SetDirty(mat);
        }

        static void EnsureSkybox()
        {
            var shader = Shader.Find("Skybox/Procedural");
            if (!shader) return;

            var mat = LoadOrCreate(SkyboxPath, shader);
            mat.SetColor("_SkyTint", new Color(0.48f, 0.66f, 0.92f));
            mat.SetColor("_GroundColor", new Color(0.42f, 0.46f, 0.40f));
            mat.SetFloat("_SunSize", 0.04f);
            mat.SetFloat("_SunSizeConvergence", 5f);
            mat.SetFloat("_AtmosphereThickness", 0.95f);
            mat.SetFloat("_Exposure", 1.18f);
            EditorUtility.SetDirty(mat);
            RenderSettings.skybox = mat;
        }

        static void SaveTiled(string path, Shader shader, Color tint, Texture2D albedo, Texture2D normal,
            float smooth, float metallic, float uniformScale)
        {
            SaveTiled(path, shader, tint, albedo, normal, smooth, metallic, new Vector2(uniformScale, uniformScale));
        }

        static void SaveTiled(string path, Shader shader, Color tint, Texture2D albedo, Texture2D normal,
            float smooth, float metallic, Vector2 tile)
        {
            var mat = LoadOrCreate(path, shader);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            if (albedo)
            {
                mat.SetTexture("_BaseMap", albedo);
                mat.SetTextureScale("_BaseMap", tile);
            }

            if (normal)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale", 0.85f);
            }

            EditorUtility.SetDirty(mat);
        }

        static void SaveLit(string path, Shader shader, Color tint, float smooth, float metallic)
        {
            var mat = LoadOrCreate(path, shader);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            mat.SetTexture("_BaseMap", null);
            mat.SetTexture("_BumpMap", null);
            mat.DisableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(mat);
        }

        static Material LoadOrCreate(string path, Shader shader)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = shader;
            return mat;
        }

        public static Material Ground => AssetDatabase.LoadAssetAtPath<Material>(GroundPath);
        public static Material Road => AssetDatabase.LoadAssetAtPath<Material>(RoadPath);
        public static Material Walk => AssetDatabase.LoadAssetAtPath<Material>(WalkPath);
        public static Material FacadeA => AssetDatabase.LoadAssetAtPath<Material>(FacadeAPath);
        public static Material FacadeB => AssetDatabase.LoadAssetAtPath<Material>(FacadeBPath);
        public static Material Glass => AssetDatabase.LoadAssetAtPath<Material>(GlassPath);
        public static Material Park => AssetDatabase.LoadAssetAtPath<Material>(ParkPath);
        public static Material Skybox => AssetDatabase.LoadAssetAtPath<Material>(SkyboxPath);
        public static Material LaneLine => AssetDatabase.LoadAssetAtPath<Material>(LanePath);
        public static Material WindowGlow => AssetDatabase.LoadAssetAtPath<Material>(WindowGlowPath);
        public static Material StreetLamp => AssetDatabase.LoadAssetAtPath<Material>(LampPath);

        static void SaveEmissive(string path, Shader shader, Color color, float emissionMul)
        {
            var mat = LoadOrCreate(path, shader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", 0.35f);
            mat.SetFloat("_Metallic", 0f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * emissionMul);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            EditorUtility.SetDirty(mat);
        }
    }
}
#endif