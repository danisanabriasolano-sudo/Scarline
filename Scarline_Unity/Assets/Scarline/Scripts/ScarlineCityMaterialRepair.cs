using UnityEngine;

namespace Scarline
{
    /// <summary>Fuerza materiales URP con texturas en CityWorld (build + editor).</summary>
    public class ScarlineCityMaterialRepair : MonoBehaviour
    {
        public ScarlineCityLookProfile profile;

        void Awake() => Apply();

        void Start() => Invoke(nameof(Apply), 0.35f);

        public void Apply()
        {
            profile ??= Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            if (!profile) return;

            foreach (var r in GetComponentsInChildren<Renderer>(true))
                ApplyToRenderer(r, profile, transform);

            ScarlineTrafficMaterialFix.ApplyCityTraffic(gameObject);
        }

        public static void ApplyCity(GameObject cityRoot)
        {
            if (!cityRoot) return;
            var profile = Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            if (!profile) return;

            foreach (var r in cityRoot.GetComponentsInChildren<Renderer>(true))
                ApplyToRenderer(r, profile, cityRoot.transform);

            ScarlineTrafficMaterialFix.ApplyCityTraffic(cityRoot);
        }

        void ApplyToRenderer(Renderer r) => ApplyToRenderer(r, profile, transform);

        public static void ApplyToRenderer(Renderer r, ScarlineCityLookProfile profile, Transform cityRoot)
        {
            if (!r || !profile) return;

            var n = r.gameObject.name;

            if (IsUnderAncestorNamed(r.transform, cityRoot, "Traffic Vehicle")
                || IsUnderAncestorNamed(r.transform, cityRoot, "Police Interceptor"))
                return;

            if (n.Contains("Lane") && profile.laneLine)
            {
                SetMat(r, profile.laneLine);
                return;
            }

            if ((n.StartsWith("Lamp") || n.Contains("Lamp Head")) && profile.streetLamp)
            {
                SetMat(r, profile.streetLamp);
                return;
            }

            if (n.StartsWith("Park ") && profile.park)
            {
                SetMat(r, profile.park);
                return;
            }

            if (n.Contains("Walk") && profile.sidewalk)
            {
                SetMat(r, profile.sidewalk);
                return;
            }

            if ((n.Contains("Avenue") || n.Contains("Highway") || n.Contains("Ring Highway") || n.Contains("Lane "))
                && profile.road)
            {
                SetMat(r, profile.road);
                return;
            }

            if ((n == "City Ground" || n.EndsWith(" Ground") || n == "Ground") && profile.ground)
            {
                SetMat(r, EnsureReadableGround(profile.ground));
                return;
            }

            if (IsUnderAncestorNamed(r.transform, cityRoot, "Park ") && profile.park)
            {
                SetMat(r, profile.park);
                return;
            }

            if (n.StartsWith("WinGlow") && profile.windowGlow)
            {
                SetMat(r, profile.windowGlow);
                return;
            }

            if (IsUnderAncestorNamed(r.transform, cityRoot, "Industrial") && profile.kenneyIndustrial)
            {
                SetMat(r, profile.kenneyIndustrial);
                return;
            }

            if (IsUnderAncestorNamed(r.transform, cityRoot, "Building ") && profile.kenneyCommercial)
            {
                SetMat(r, profile.kenneyCommercial);
                return;
            }

            var meshName = n.ToLowerInvariant();
            if (meshName.Contains("building") || meshName.Contains("skyscraper"))
            {
                if (profile.kenneyCommercial)
                {
                    SetMat(r, profile.kenneyCommercial);
                    return;
                }
            }

            var broken = !r.sharedMaterial || !r.sharedMaterial.shader
                || ScarlineUrpMaterialUtil.IsBroken(r.sharedMaterial)
                || ScarlineUrpMaterialUtil.NeedsWebGlFallback(r.sharedMaterial);
            if (broken)
            {
                if (IsUnderAncestorNamed(r.transform, cityRoot, "Industrial") && profile.kenneyIndustrial)
                    SetMat(r, profile.kenneyIndustrial);
                else if (IsUnderAncestorNamed(r.transform, cityRoot, "Building ") && profile.kenneyCommercial)
                    SetMat(r, profile.kenneyCommercial);
                else if (profile.kenneyCommercial &&
                    (meshName.Contains("industrial") || meshName.Contains("building")))
                    SetMat(r, profile.kenneyCommercial);
                else if (profile.road)
                    SetMat(r, profile.road);
            }
        }

        static Material readableGround;

        static Material EnsureReadableGround(Material source)
        {
            if (source && source.shader && source.shader.name.Contains("Universal Render Pipeline/Lit"))
            {
                var tint = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : Color.gray;
                if (tint.grayscale >= 0.32f && source.GetTexture("_BaseMap") == null)
                    return source;
            }

            if (readableGround)
                return readableGround;

            var shader = Shader.Find("Universal Render Pipeline/Lit")
                         ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            if (!shader)
                return source;

            readableGround = new Material(shader) { name = "ScarlineReadableGround" };
            readableGround.SetColor("_BaseColor", new Color(0.36f, 0.44f, 0.32f));
            if (readableGround.HasProperty("_Smoothness"))
                readableGround.SetFloat("_Smoothness", 0.16f);
            if (readableGround.HasProperty("_Metallic"))
                readableGround.SetFloat("_Metallic", 0.02f);
            return readableGround;
        }

        static bool IsUnderAncestorNamed(Transform t, Transform cityRoot, string nameToken)
        {
            while (t != null && t != cityRoot)
            {
                if (t.name.StartsWith(nameToken) || t.name.Contains(nameToken))
                    return true;
                t = t.parent;
            }

            return false;
        }

        static bool MaterialHasAlbedo(Material m)
        {
            if (!m || !m.shader) return false;
            if (!m.HasProperty("_BaseMap")) return m.HasProperty("_MainTex") && m.GetTexture("_MainTex");
            return m.GetTexture("_BaseMap") != null;
        }

        static void SetMat(Renderer r, Material m)
        {
            r.SetPropertyBlock(null);
            if (r.sharedMaterials.Length <= 1)
            {
                r.sharedMaterial = m;
                return;
            }

            var mats = r.sharedMaterials;
            for (var i = 0; i < mats.Length; i++)
                mats[i] = m;
            r.sharedMaterials = mats;
        }
    }
}