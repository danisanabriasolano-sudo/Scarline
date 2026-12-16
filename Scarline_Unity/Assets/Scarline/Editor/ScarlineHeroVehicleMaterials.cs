#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Texturas embebidas del Spectral GT → material URP del jugador (persistido en build).</summary>
    public static class ScarlineHeroVehicleMaterials
    {
        const string TexDir = "Assets/ExternalAssets/Vehicles/Textures";

        public static void Ensure()
        {
            ScarlineAssetImport.EnsureVehicleModel();
            ExtractEmbeddedTextures();

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!lit) return;

            var mat = AssetDatabase.LoadAssetAtPath<Material>(ScarlineKenneyMaterials.HeroVehiclePath);
            if (!mat)
            {
                mat = new Material(lit);
                AssetDatabase.CreateAsset(mat, ScarlineKenneyMaterials.HeroVehiclePath);
            }

            mat.shader = lit;
            var albedo = FindTexture("albedo") ?? FindTexture("base") ?? FindTexture("color")
                         ?? FindAnyColorTexture();
            var normal = FindTexture("normal") ?? FindTexture("nor");
            var metallic = FindTexture("metallic") ?? FindTexture("metal");
            var roughness = FindTexture("rough");

            var fromResources = Resources.Load<Texture2D>("Textures/Asphalt_Albedo");
            if (!albedo)
                albedo = fromResources ?? AssetDatabase.LoadAssetAtPath<Texture2D>(
                    "Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg");

            if (albedo)
            {
                mat.SetTexture("_BaseMap", albedo);
                mat.SetTextureScale("_BaseMap", new Vector2(1f, 1f));
                mat.SetColor("_BaseColor", Color.white);
            }
            else
            {
                mat.SetTexture("_BaseMap", null);
                mat.SetColor("_BaseColor", new Color(0.11f, 0.24f, 0.52f));
            }

            if (normal)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
            }

            if (metallic)
            {
                mat.SetTexture("_MetallicGlossMap", metallic);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }

            if (roughness && !metallic)
            {
                mat.SetTexture("_MetallicGlossMap", roughness);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }

            mat.SetFloat("_Smoothness", albedo ? 0.72f : 0.74f);
            mat.SetFloat("_Metallic", metallic ? 0f : 0.55f);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
        }

        static void ExtractEmbeddedTextures()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ExternalAssets/Vehicles"))
                return;

            if (!AssetDatabase.IsValidFolder(TexDir))
                AssetDatabase.CreateFolder("Assets/ExternalAssets/Vehicles", "Textures");

            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(ScarlineAssetImport.HeroGlbPath))
            {
                if (obj is not Texture2D tex) continue;
                var safeName = string.Join("_", tex.name.Split(System.IO.Path.GetInvalidFileNameChars()));
                var path = $"{TexDir}/Hero_{safeName}.asset";
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(path) != null)
                    continue;

                var copy = Object.Instantiate(tex);
                copy.name = tex.name;
                AssetDatabase.CreateAsset(copy, path);
            }

            AssetDatabase.SaveAssets();
        }

        static Texture2D FindTexture(string token)
        {
            token = token.ToLowerInvariant();
            return LoadHeroTextures()
                .FirstOrDefault(t => t.name.ToLowerInvariant().Contains(token));
        }

        static Texture2D FindAnyColorTexture()
        {
            foreach (var t in LoadHeroTextures())
            {
                var n = t.name.ToLowerInvariant();
                if (n.Contains("normal") || n.Contains("rough") || n.Contains("metal") || n.Contains("occ")
                    || n.Contains("emissive") || n.Contains("ao"))
                    continue;
                return t;
            }

            return LoadHeroTextures().FirstOrDefault();
        }

        static System.Collections.Generic.IEnumerable<Texture2D> LoadHeroTextures()
        {
            foreach (var path in new[]
                     {
                         ScarlineAssetImport.HeroGlbPath,
                     }.Concat(AssetDatabase.FindAssets("", new[] { TexDir })
                         .Select(AssetDatabase.GUIDToAssetPath)))
            {
                if (string.IsNullOrEmpty(path)) continue;
                foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (obj is Texture2D t)
                        yield return t;
                }

                if (path.StartsWith(TexDir))
                {
                    var direct = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    if (direct) yield return direct;
                }
            }
        }
    }
}
#endif