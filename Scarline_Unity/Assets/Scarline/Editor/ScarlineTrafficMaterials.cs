#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineTrafficMaterials
    {
        const string Dir = "Assets/Scarline/Settings/Materials";
        public const string BodyBluePath = Dir + "/M_Traffic_Body_Blue.mat";
        public const string BodyRedPath = Dir + "/M_Traffic_Body_Red.mat";
        public const string BodySilverPath = Dir + "/M_Traffic_Body_Silver.mat";
        public const string CabinPath = Dir + "/M_Traffic_Cabin.mat";
        public const string PolicePath = Dir + "/M_Traffic_Police.mat";

        public static Material[] TrafficPalette => new[]
        {
            BodyBlue, BodyRed, BodySilver, BodyBlue, BodyRed, BodySilver, BodyBlue, BodySilver
        };

        public static Material BodyBlue => AssetDatabase.LoadAssetAtPath<Material>(BodyBluePath);
        public static Material BodyRed => AssetDatabase.LoadAssetAtPath<Material>(BodyRedPath);
        public static Material BodySilver => AssetDatabase.LoadAssetAtPath<Material>(BodySilverPath);
        public static Material Cabin => AssetDatabase.LoadAssetAtPath<Material>(CabinPath);
        public static Material Police => AssetDatabase.LoadAssetAtPath<Material>(PolicePath);

        public static void EnsureAll()
        {
            if (!AssetDatabase.IsValidFolder(Dir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Scarline/Settings"))
                    AssetDatabase.CreateFolder("Assets/Scarline", "Settings");
                AssetDatabase.CreateFolder("Assets/Scarline/Settings", "Materials");
            }

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!lit) return;

            var detail = AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg");

            SavePaint(BodyBluePath, lit, null, new Color(0.1f, 0.28f, 0.72f), 0.62f, 0.35f);
            SavePaint(BodyRedPath, lit, null, new Color(0.72f, 0.14f, 0.12f), 0.58f, 0.32f);
            SavePaint(BodySilverPath, lit, null, new Color(0.78f, 0.8f, 0.82f), 0.7f, 0.42f);
            SavePaint(CabinPath, lit, null, new Color(0.07f, 0.1f, 0.14f), 0.35f, 0.1f);
            SavePaint(PolicePath, lit, null, new Color(0.05f, 0.08f, 0.14f), 0.55f, 0.28f);

            AssetDatabase.SaveAssets();
        }

        static void SavePaint(string path, Shader shader, Texture2D detail, Color tint, float smooth, float metallic)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = shader;
            mat.SetColor("_BaseColor", tint);
            if (detail)
            {
                mat.SetTexture("_BaseMap", detail);
                mat.SetTextureScale("_BaseMap", new Vector2(8f, 8f));
            }
            else
                mat.SetTexture("_BaseMap", null);

            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
        }
    }
}
#endif