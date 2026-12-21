using Scarline.Vehicles;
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
            profile.trafficPolice ??= profile.trafficBody;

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
                    ScarlineVehicleVisual.AlignBody(child);
                    ApplyTrafficCar(child.gameObject, bodyMat, profile.trafficCabin, profile.heroVehicleGlass);
                    trafficIndex++;
                    continue;
                }

                if (n == "Police Interceptor")
                {
                    ScarlineVehicleVisual.AlignBody(child);
                    ApplyTrafficCar(child.gameObject, profile.trafficPolice, profile.trafficCabin,
                        profile.heroVehicleGlass);
                }
            }
        }

        public static void ApplyTrafficCar(GameObject root, Material bodyMat, Material cabinMat,
            Material glassMat = null)
        {
            if (!root || !bodyMat) return;

            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r) continue;

                if (ScarlineVehicleMaterialFix.ShouldHideRenderer(r))
                {
                    r.enabled = false;
                    continue;
                }

                if (ScarlineVehicleMaterialFix.IsGlassRenderer(r) && glassMat)
                {
                    r.sharedMaterial = glassMat;
                }
                else
                {
                    var isCabin = r.gameObject.name.IndexOf("Cabin", System.StringComparison.OrdinalIgnoreCase) >= 0;
                    r.sharedMaterial = isCabin && cabinMat ? cabinMat : bodyMat;
                }

                r.enabled = true;
                r.SetPropertyBlock(null);
            }
        }
    }
}