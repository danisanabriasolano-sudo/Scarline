using UnityEngine;

namespace Scarline
{
    /// <summary>Fuerza materiales URP con texturas en CityWorld (build + editor).</summary>
    public class ScarlineCityMaterialRepair : MonoBehaviour
    {
        public ScarlineCityLookProfile profile;

        void Awake() => Apply();

        public void Apply()
        {
            profile ??= Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            if (!profile) return;

            foreach (var r in GetComponentsInChildren<Renderer>(true))
                ApplyToRenderer(r);
        }

        void ApplyToRenderer(Renderer r)
        {
            if (!r) return;

            var n = r.gameObject.name;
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

            if ((n.Contains("Avenue") || n.Contains("Highway")) && profile.road)
            {
                SetMat(r, profile.road);
                return;
            }

            if (n == "City Ground" && profile.ground)
            {
                SetMat(r, profile.ground);
                return;
            }

            if (n.StartsWith("WinGlow") && profile.windowGlow)
            {
                SetMat(r, profile.windowGlow);
                return;
            }

            var root = r.transform;
            while (root != null && root != transform)
            {
                if (root.name.StartsWith("Industrial") && profile.kenneyIndustrial)
                {
                    SetMat(r, profile.kenneyIndustrial);
                    return;
                }

                if (root.name.StartsWith("Building ") && profile.kenneyCommercial)
                {
                    SetMat(r, profile.kenneyCommercial);
                    return;
                }

                root = root.parent;
            }

            if (ScarlineUrpMaterialUtil.IsBroken(r.sharedMaterial))
            {
                if (profile.kenneyCommercial)
                    SetMat(r, profile.kenneyCommercial);
            }
        }

        static void SetMat(Renderer r, Material m)
        {
            r.sharedMaterial = m;
            r.SetPropertyBlock(null);
        }
    }
}