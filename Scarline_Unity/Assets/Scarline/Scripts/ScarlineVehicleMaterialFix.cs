using UnityEngine;

namespace Scarline
{
    public static class ScarlineVehicleMaterialFix
    {
        static readonly string[] HideNameTokens =
        {
            "under", "undercar", "chassis", "collider", "collision", "proxy", "shadow_caster",
            "shadowcaster", "helper", "lod0_collision", "plate_helper", "skid", "floor_pan"
        };

        static readonly string[] GlassNameTokens = { "glass", "window", "windshield", "windscreen", "lamp", "light" };

        public static void FixHeroBody(GameObject bodyRoot, ScarlineCityLookProfile look)
        {
            if (!bodyRoot || look == null) return;

            foreach (var r in bodyRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (!r) continue;

                if (ShouldHide(r))
                {
                    r.enabled = false;
                    continue;
                }

                if (IsGlass(r))
                {
                    if (look.heroVehicleGlass)
                    {
                        r.sharedMaterial = look.heroVehicleGlass;
                        r.SetPropertyBlock(null);
                    }
                    continue;
                }

                if (!look.heroVehicle) continue;

                var replace = ScarlineUrpMaterialUtil.IsBroken(r.sharedMaterial)
                                || !ScarlineUrpMaterialUtil.HasAlbedo(r.sharedMaterial)
                                || ScarlineUrpMaterialUtil.IsKenneyAtlas(r.sharedMaterial);

                if (replace)
                {
                    r.sharedMaterial = look.heroVehicle;
                    r.SetPropertyBlock(null);
                }
            }
        }

        static bool ShouldHide(Renderer r)
        {
            var n = r.gameObject.name.ToLowerInvariant();
            foreach (var token in HideNameTokens)
            {
                if (n.Contains(token))
                    return true;
            }

            if (!r.TryGetComponent<MeshFilter>(out var mf) || !mf.sharedMesh)
                return false;

            var ext = mf.sharedMesh.bounds.extents;
            if (ext.sqrMagnitude < 0.0001f)
                return false;

            var thin = ext.y < 0.08f && ext.x > 0.35f && ext.z > 0.35f;
            if (thin && RendererIsDark(r))
                return true;

            var sidewaysPanel = ext.x > ext.y * 4f && ext.z < ext.y * 0.5f && ext.x > 0.4f;
            if (sidewaysPanel)
                return true;

            var doorSheet = ext.z < 0.12f && ext.x > 0.45f && ext.y > 0.35f;
            if (doorSheet)
                return true;

            return false;
        }

        static bool RendererIsDark(Renderer r)
        {
            if (!r.sharedMaterial || !r.sharedMaterial.HasProperty("_BaseColor"))
                return true;
            var c = r.sharedMaterial.GetColor("_BaseColor");
            return c.grayscale < 0.35f;
        }

        static bool IsGlass(Renderer r)
        {
            var n = r.gameObject.name.ToLowerInvariant();
            foreach (var token in GlassNameTokens)
            {
                if (n.Contains(token))
                    return true;
            }

            if (!r.sharedMaterial || !r.sharedMaterial.HasProperty("_BaseColor"))
                return false;

            var c = r.sharedMaterial.GetColor("_BaseColor");
            return c.a < 0.98f;
        }
    }
}