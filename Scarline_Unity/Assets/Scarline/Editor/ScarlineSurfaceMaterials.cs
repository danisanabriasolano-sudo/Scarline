#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineSurfaceMaterials
    {
        const string Dir = "Assets/Scarline/Settings/Materials";
        public const string GroundPath = Dir + "/M_Ground.mat";
        public const string KerbPath = Dir + "/M_Kerb.mat";
        public const string RoadPath = Dir + "/M_Road_Asphalt.mat";
        public const string PolicePath = Dir + "/M_Police.mat";

        public static void EnsureAll(Texture2D albedo, Texture2D normal)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scarline/Settings/Materials"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Scarline/Settings"))
                    AssetDatabase.CreateFolder("Assets/Scarline", "Settings");
                AssetDatabase.CreateFolder("Assets/Scarline/Settings", "Materials");
            }

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!lit)
            {
                Debug.LogError("Scarline: falta shader URP Lit. ¿Universal RP asignado en Graphics Settings?");
                return;
            }

            var ground = LoadOrCreate(GroundPath, lit);
            ground.SetColor("_BaseColor", new Color(0.32f, 0.35f, 0.38f));
            ground.SetFloat("_Smoothness", 0.22f);
            if (albedo)
            {
                ground.SetTexture("_BaseMap", albedo);
                ground.SetTextureScale("_BaseMap", new Vector2(64f, 64f));
            }

            EditorUtility.SetDirty(ground);
            Save(KerbPath, lit, new Color(0.85f, 0.12f, 0.16f), null, null, 0.25f, 0f);
            Save(PolicePath, lit, new Color(0.9f, 0.9f, 0.95f), null, null, 0.5f, 0.15f);

            var road = LoadOrCreate(RoadPath, lit);
            if (albedo)
            {
                road.SetTexture("_BaseMap", albedo);
                road.SetTexture("_MainTex", albedo);
            }

            road.SetColor("_BaseColor", Color.white);
            road.SetFloat("_Smoothness", 0.42f);
            road.SetFloat("_Metallic", 0.08f);
            road.SetTextureScale("_BaseMap", new Vector2(4f, 24f));
            if (normal)
            {
                road.SetTexture("_BumpMap", normal);
                road.EnableKeyword("_NORMALMAP");
            }

            EditorUtility.SetDirty(road);
            AssetDatabase.SaveAssets();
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

        static void Save(string path, Shader shader, Color color, Texture2D albedo, Texture2D normal, float smooth, float metallic)
        {
            var mat = LoadOrCreate(path, shader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            if (albedo) mat.SetTexture("_BaseMap", albedo);
            if (normal) mat.SetTexture("_BumpMap", normal);
            EditorUtility.SetDirty(mat);
        }

        public static Material Ground => AssetDatabase.LoadAssetAtPath<Material>(GroundPath);
        public static Material Kerb => AssetDatabase.LoadAssetAtPath<Material>(KerbPath);
        public static Material Road => AssetDatabase.LoadAssetAtPath<Material>(RoadPath);
        public static Material Police => AssetDatabase.LoadAssetAtPath<Material>(PolicePath);
    }
}
#endif