#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Materiales URP desde texturas CC0 de Poly Haven (2k).</summary>
    public static class ScarlinePolyHavenImport
    {
        public const string TextureDir = "Assets/ExternalAssets/PolyHaven/Textures";
        public const string HdriPath = "Assets/ExternalAssets/PolyHaven/HDRI/kloofendal_48d_partly_cloudy_puresky_2k.hdr";
        public const string LicenseNotePath = "Assets/ExternalAssets/PolyHaven/LICENSE.txt";

        public static bool HasAsphalt =>
            AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/asphalt_02_diff_2k.jpg");

        [MenuItem("Scarline/Phase 1/Wire Poly Haven Materials")]
        public static void WireCityMaterials()
        {
            if (!HasAsphalt)
            {
                Debug.LogWarning(
                    "Scarline: ejecuta Descargar-Fase1-Assets.ps1 o Scarline/Phase 1/Download CC0 Sources (docs).");
                return;
            }

            var diff = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/asphalt_02_diff_2k.jpg");
            var nor = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/asphalt_02_nor_gl_2k.jpg");
            var rough = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/asphalt_02_rough_2k.jpg");

            ScarlineCityMaterials.EnsureAll(diff, nor, rough);

            var walk = ScarlineCityMaterials.Walk;
            var walkDiff = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/concrete_floor_01_diff_2k.jpg");
            var walkNor = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/concrete_floor_01_nor_gl_2k.jpg");
            if (walk && walkDiff)
            {
                walk.SetTexture("_BaseMap", walkDiff);
                if (walkNor) walk.SetTexture("_BumpMap", walkNor);
                walk.EnableKeyword("_NORMALMAP");
                EditorUtility.SetDirty(walk);
            }

            TryWireHdrSky();
            AssetDatabase.SaveAssets();
            Debug.Log("Scarline: materiales Scarline enlazados a Poly Haven (asfalto/hormigón).");
        }

        public static void TryWireHdrSky()
        {
            if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath,
                    "ExternalAssets/PolyHaven/HDRI/kloofendal_48d_partly_cloudy_puresky_2k.hdr")))
                return;

            AssetDatabase.ImportAsset(HdriPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(HdriPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.textureShape = TextureImporterShape.TextureCube;
                importer.generateCubemap = TextureImporterGenerateCubemap.AutoCubemap;
                importer.sRGBTexture = true;
                importer.SaveAndReimport();
            }

            var cube = AssetDatabase.LoadAssetAtPath<Texture2D>(HdriPath);
            if (!cube) return;

            var skyShader = Shader.Find("Skybox/Cubemap");
            if (!skyShader) return;

            const string matPath = "Assets/Scarline/Settings/Materials/M_Skybox_PolyHaven.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!mat)
            {
                mat = new Material(skyShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }

            mat.SetTexture("_Tex", cube);
            mat.SetColor("_Tint", new Color(0.92f, 0.96f, 1f));
            mat.SetFloat("_Exposure", 1f);
            EditorUtility.SetDirty(mat);
            RenderSettings.skybox = mat;
        }
    }
}
#endif