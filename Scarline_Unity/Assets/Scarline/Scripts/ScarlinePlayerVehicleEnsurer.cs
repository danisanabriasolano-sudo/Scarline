using Scarline.Vehicles;
using UnityEngine;

namespace Scarline
{
    /// <summary>Garantiza mesh Spectral en PlayerCar y materiales URP (no atlas Kenney / cubos).</summary>
    public static class ScarlinePlayerVehicleEnsurer
    {
        const float HeroVisualScale = 1f;

        public static void Ensure(GameObject car)
        {
            if (!car) return;

            var profile = Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            var boot = Object.FindFirstObjectByType<ScarlineRaceBootstrap>();

            if (NeedsHeroBody(car))
                AttachHeroBody(car, boot, profile);

            var body = FindBody(car.transform);
            if (body && profile)
                ScarlineVehicleMaterialFix.FixHeroBody(body.gameObject, profile);
        }

        static bool NeedsHeroBody(GameObject car)
        {
            var body = FindBody(car.transform);
            if (!body) return true;

            var filters = body.GetComponentsInChildren<MeshFilter>(true);
            if (filters.Length == 0) return true;

            foreach (var mf in filters)
            {
                if (!mf.sharedMesh) continue;
                if (mf.sharedMesh.name is "Cube" or "Cylinder" or "Sphere")
                    return true;
            }

            foreach (var r in body.GetComponentsInChildren<Renderer>(true))
            {
                if (ScarlineUrpMaterialUtil.IsBroken(r.sharedMaterial))
                    return true;
                if (IsKenneyAtlas(r.sharedMaterial))
                    return true;
            }

            return false;
        }

        static void AttachHeroBody(GameObject car, ScarlineRaceBootstrap boot, ScarlineCityLookProfile profile)
        {
            var prefab = boot ? boot.heroVehiclePrefab : null;
            prefab ??= Resources.Load<GameObject>("ScarlineHeroVehicle");
            if (!prefab) return;

            foreach (Transform child in car.transform)
            {
                if (child.name == "Body")
                    Object.Destroy(child.gameObject);
            }

            var body = Object.Instantiate(prefab, car.transform);
            body.name = "Body";
            var visual = car.GetComponent<ScarlineVehicleVisual>();
            if (!visual) visual = car.AddComponent<ScarlineVehicleVisual>();
            visual.ApplyToChild(body.transform);

            if (profile)
                ScarlineVehicleMaterialFix.FixHeroBody(body, profile);
        }

        static Transform FindBody(Transform car)
        {
            var body = car.Find("Body");
            if (body) return body;
            foreach (Transform child in car)
            {
                if (child.GetComponentInChildren<Renderer>())
                    return child;
            }

            return null;
        }

        static bool IsKenneyAtlas(Material m)
        {
            if (!m) return false;
            var tex = m.mainTexture;
            return tex && tex.name.ToLowerInvariant().Contains("colormap");
        }
    }
}