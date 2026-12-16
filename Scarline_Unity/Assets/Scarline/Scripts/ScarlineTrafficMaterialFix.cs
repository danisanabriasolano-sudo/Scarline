using UnityEngine;

namespace Scarline
{
    public static class ScarlineTrafficMaterialFix
    {
        public static void ApplyCityTraffic(GameObject cityRoot)
        {
            if (!cityRoot) return;

            var profile = Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            if (!profile) return;

            profile.trafficBody ??= profile.heroVehicle;
            profile.trafficCabin ??= profile.trafficBody;

            var palette = profile.trafficBodies;
            var paletteLen = palette != null ? palette.Length : 0;
            var trafficIndex = 0;

            foreach (Transform child in cityRoot.transform)
            {
                if (!child) continue;
                var n = child.name;

                if (n.StartsWith("Traffic Vehicle"))
                {
                    var bodyMat = paletteLen > 0 ? palette[trafficIndex % paletteLen] : profile.trafficBody;
                    ApplyTrafficCar(child.gameObject, bodyMat, profile.trafficCabin);
                    trafficIndex++;
                    continue;
                }

                if (n == "Police Interceptor")
                    ApplyTrafficCar(child.gameObject, profile.trafficPolice ?? profile.trafficBody, profile.trafficCabin);
            }
        }

        public static void ApplyTrafficCar(GameObject root, Material bodyMat, Material cabinMat)
        {
            if (!root || !bodyMat) return;

            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r) continue;
                var isCabin = r.gameObject.name.Contains("Cabin");
                var mat = isCabin && cabinMat ? cabinMat : bodyMat;
                r.sharedMaterial = mat;
                r.SetPropertyBlock(null);
            }
        }
    }
}