using UnityEngine;

namespace Scarline
{
    public static class ScarlineUrpMaterialUtil
    {
        public static bool HasAlbedo(Material m)
        {
            if (!m || !m.shader) return false;
            if (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null) return true;
            return m.HasProperty("_MainTex") && m.GetTexture("_MainTex") != null;
        }

        public static bool IsKenneyAtlas(Material m)
        {
            if (!m) return false;
            var tex = m.GetTexture("_BaseMap") ?? m.mainTexture;
            return tex && tex.name.ToLowerInvariant().Contains("colormap");
        }

        public static bool IsBroken(Material m)
        {
            if (!m || !m.shader) return true;
            if (IsKenneyAtlas(m)) return true;
            var name = m.shader.name;
            if (name.Contains("Hidden/InternalErrorShader")) return true;
            if (name.Contains("Universal Render Pipeline/Lit"))
            {
                var baseMap = m.GetTexture("_BaseMap") ?? m.GetTexture("_MainTex");
                if (!baseMap && m.GetColor("_BaseColor").grayscale > 0.94f)
                    return true;
            }

            return false;
        }

        public static void ApplyToAllRenderers(GameObject root, Material material)
        {
            if (!root || !material) return;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterial = material;
                r.SetPropertyBlock(null);
            }
        }
    }
}