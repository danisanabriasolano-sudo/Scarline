#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineKenneyMaterials
    {
        const string Dir = "Assets/Scarline/Settings/Materials";
        public const string CommercialPath = Dir + "/M_Kenney_Commercial.mat";
        public const string IndustrialPath = Dir + "/M_Kenney_Industrial.mat";
        public const string HeroVehiclePath = Dir + "/M_Hero_Vehicle.mat";
        public const string HeroVehicleGlassPath = Dir + "/M_Hero_Vehicle_Glass.mat";

        const string CommercialTex =
            "Assets/ExternalAssets/CityKenney/commercial/Models/GLB format/Textures/colormap.png";
        const string IndustrialTex =
            "Assets/ExternalAssets/CityKenney/industrial/Models/GLB format/Textures/colormap.png";

        public static void EnsureAll()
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
                Debug.LogError("Scarline: falta shader URP Lit.");
                return;
            }

            ConfigureTexture(CommercialTex);
            ConfigureTexture(IndustrialTex);

            SaveKenney(CommercialPath, lit, CommercialTex, new Color(0.98f, 0.98f, 1f), 0.34f, 0.06f);
            SaveKenney(IndustrialPath, lit, IndustrialTex, new Color(0.95f, 0.95f, 0.95f), 0.28f, 0.12f);

            ScarlineHeroVehicleMaterials.Ensure();

            var glass = LoadOrCreate(HeroVehicleGlassPath, lit);
            glass.SetFloat("_Surface", 1f);
            glass.SetFloat("_Blend", 0f);
            glass.SetFloat("_AlphaClip", 0f);
            glass.SetColor("_BaseColor", new Color(0.75f, 0.82f, 0.9f, 0.42f));
            glass.SetFloat("_Smoothness", 0.92f);
            glass.SetFloat("_Metallic", 0.15f);
            glass.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(glass);

            AssetDatabase.SaveAssets();
        }

        static void SaveKenney(string path, Shader shader, string texPath, Color tint, float smooth, float metallic)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            var mat = LoadOrCreate(path, shader);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            if (tex)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTexture("_MainTex", tex);
            }

            EditorUtility.SetDirty(mat);
        }

        static void ConfigureTexture(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 8;
            importer.maxTextureSize = 2048;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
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

        public static Material Commercial => AssetDatabase.LoadAssetAtPath<Material>(CommercialPath);
        public static Material Industrial => AssetDatabase.LoadAssetAtPath<Material>(IndustrialPath);
        public static Material HeroVehicle => AssetDatabase.LoadAssetAtPath<Material>(HeroVehiclePath);

        public static Material HeroVehicleGlass => AssetDatabase.LoadAssetAtPath<Material>(HeroVehicleGlassPath);
    }
}
#endif