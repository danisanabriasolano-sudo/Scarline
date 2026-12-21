#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineHdriSetup
    {
        const string HdriDir = "Assets/ExternalAssets/HDRI";
        const string HdriAssetPath = HdriDir + "/sky_1k.hdr";
        const string HdriSkyMatPath = "Assets/Scarline/Settings/Materials/M_Skybox_HDRI.mat";
        static readonly string SourceHdr = Path.GetFullPath(Path.Combine(Application.dataPath,
            "../../prototype/playtest/assets/hdri/sky_1k.hdr"));

        public static void Ensure()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ExternalAssets"))
                AssetDatabase.CreateFolder("Assets", "ExternalAssets");
            if (!AssetDatabase.IsValidFolder(HdriDir))
                AssetDatabase.CreateFolder("Assets/ExternalAssets", "HDRI");

            var dest = Path.Combine(Application.dataPath, "ExternalAssets/HDRI/sky_1k.hdr");
            if (!File.Exists(dest) && File.Exists(SourceHdr))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(SourceHdr, dest, true);
            }

            AssetDatabase.ImportAsset(HdriAssetPath, ImportAssetOptions.ForceUpdate);
            ConfigureHdrImporter(HdriAssetPath);

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(HdriAssetPath);
            if (!tex)
            {
                Debug.LogWarning("Scarline: HDR no importado; se mantiene sky procedural.");
                return;
            }

            var skyShader = Shader.Find("Skybox/Panoramic");
            if (!skyShader) return;

            var mat = AssetDatabase.LoadAssetAtPath<Material>(HdriSkyMatPath);
            if (!mat)
            {
                mat = new Material(skyShader);
                AssetDatabase.CreateAsset(mat, HdriSkyMatPath);
            }

            mat.shader = skyShader;
            mat.SetTexture("_MainTex", tex);
            mat.SetFloat("_Exposure", 0.88f);
            mat.SetFloat("_Rotation", 118f);
            mat.SetColor("_Tint", new Color(0.92f, 0.95f, 1f));
            EditorUtility.SetDirty(mat);
            SyncResourcesSkyboxToDaylight();
            AssetDatabase.SaveAssets();
        }

        static void SyncResourcesSkyboxToDaylight()
        {
            const string resourcesSkyPath = "Assets/Scarline/Resources/Skybox.mat";
            var resourcesSky = AssetDatabase.LoadAssetAtPath<Material>(resourcesSkyPath);
            var shader = Shader.Find("Skybox/Procedural");
            if (!resourcesSky || !shader) return;

            resourcesSky.shader = shader;
            resourcesSky.SetColor("_SkyTint", new Color(0.48f, 0.66f, 0.92f));
            resourcesSky.SetColor("_GroundColor", new Color(0.42f, 0.46f, 0.40f));
            resourcesSky.SetFloat("_AtmosphereThickness", 0.95f);
            resourcesSky.SetFloat("_Exposure", 1.18f);
            resourcesSky.SetFloat("_SunSize", 0.04f);
            EditorUtility.SetDirty(resourcesSky);
        }

        static void ConfigureHdrImporter(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.sRGBTexture = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 2048;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Default;
            settings.cubemapConvolution = TextureImporterCubemapConvolution.None;
            settings.seamlessCubemap = false;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        public static Material HdriSkybox => AssetDatabase.LoadAssetAtPath<Material>(HdriSkyMatPath);
    }
}
#endif