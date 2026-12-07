using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Scarline
{
    /// <summary>Construye pista + coche + policía visibles en Editor y en Play.</summary>
    public static class ScarlineRaceWorldBuilder
    {
        public const string WorldRootName = "RaceWorld";

        public static void BuildWorld(ScarlineRaceBootstrap boot, bool playMode)
        {
            var existing = GameObject.Find(WorldRootName);
            if (existing != null)
            {
                if (playMode)
                {
                    ApplySavedMaterials(existing.transform, boot);
                    return;
                }

                Object.DestroyImmediate(existing);
            }

            var root = new GameObject(WorldRootName);

            BuildGround(root.transform, boot);
            BuildTrack(boot, root.transform);
            var car = SpawnCar(boot, root.transform, playMode);
            BuildPolice(root.transform, car.transform, boot);

            if (!playMode)
                FrameSceneView();
        }

        public static void ApplySavedMaterials(Transform worldRoot, ScarlineRaceBootstrap boot)
        {
            foreach (var r in worldRoot.GetComponentsInChildren<Renderer>(true))
            {
                switch (r.gameObject.name)
                {
                    case "Ground":
                        if (boot.groundMaterial) r.sharedMaterial = boot.groundMaterial;
                        break;
                    case "Road":
                        if (boot.roadMaterial) r.sharedMaterial = boot.roadMaterial;
                        break;
                    case "Kerb_L":
                    case "Kerb_R":
                        if (boot.kerbMaterial) r.sharedMaterial = boot.kerbMaterial;
                        break;
                    case "PoliceCar":
                        if (boot.policeMaterial) r.sharedMaterial = boot.policeMaterial;
                        break;
                }
            }
        }

        static void BuildGround(Transform parent, ScarlineRaceBootstrap boot)
        {
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Ground";
            plane.transform.SetParent(parent, false);
            plane.transform.localScale = new Vector3(40f, 1f, 40f);
            plane.GetComponent<Renderer>().sharedMaterial = boot.groundMaterial
                ? boot.groundMaterial
                : ScarlineMaterialFactory.FallbackSurface(new Color(0.06f, 0.09f, 0.07f), 0.2f, 0f);
        }

        static void BuildTrack(ScarlineRaceBootstrap boot, Transform parent)
        {
            var trackGo = new GameObject("Track");
            trackGo.transform.SetParent(parent, false);
            var gen = trackGo.AddComponent<ScarlineTrackGenerator>();
            gen.roadMaterial = boot.roadMaterial
                ? boot.roadMaterial
                : ScarlineMaterialFactory.FallbackRoad(boot.asphaltAlbedo, boot.asphaltNormal);
            gen.kerbMaterial = boot.kerbMaterial
                ? boot.kerbMaterial
                : ScarlineMaterialFactory.FallbackSurface(new Color(0.85f, 0.12f, 0.16f), 0.25f, 0f);
            gen.BuildCoastalLoop();
        }

        static GameObject SpawnCar(ScarlineRaceBootstrap boot, Transform parent, bool playMode)
        {
            GameObject car;
            if (boot.heroVehiclePrefab)
            {
#if UNITY_EDITOR
                if (!playMode)
                    car = (GameObject)PrefabUtility.InstantiatePrefab(boot.heroVehiclePrefab, parent);
                else
#endif
                    car = Object.Instantiate(boot.heroVehiclePrefab, parent);
            }
            else
            {
                car = GameObject.CreatePrimitive(PrimitiveType.Cube);
                car.transform.SetParent(parent, false);
                car.transform.localScale = new Vector3(2.1f, 0.55f, 4.4f);
                car.GetComponent<Renderer>().sharedMaterial =
                    ScarlineMaterialFactory.FallbackSurface(new Color(0.08f, 0.28f, 0.62f), 0.75f, 0.35f);
            }

            car.name = "PlayerCar";
            car.transform.position = new Vector3(-120f, 2.2f, -38f);
            car.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            if (!car.GetComponent<Rigidbody>())
            {
                var rb = car.AddComponent<Rigidbody>();
                rb.mass = 1350f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            if (!car.GetComponent<Vehicles.VehicleController>())
                car.AddComponent<Vehicles.VehicleController>();

            if (!car.GetComponent<BoxCollider>())
            {
                var box = car.AddComponent<BoxCollider>();
                box.size = new Vector3(2f, 0.6f, 4.2f);
                box.center = new Vector3(0f, 0.3f, 0f);
            }

            return car;
        }

        static void BuildPolice(Transform parent, Transform player, ScarlineRaceBootstrap boot)
        {
            var directorGo = new GameObject("PoliceDirector");
            directorGo.transform.SetParent(parent, false);
            var director = directorGo.AddComponent<Police.PolicePursuitDirector>();

            var police = GameObject.CreatePrimitive(PrimitiveType.Cube);
            police.name = "PoliceCar";
            police.transform.SetParent(parent, false);
            police.transform.position = new Vector3(-100f, 1.2f, -20f);
            police.transform.localScale = new Vector3(2f, 0.6f, 4.2f);
            police.GetComponent<Renderer>().sharedMaterial = boot.policeMaterial
                ? boot.policeMaterial
                : ScarlineMaterialFactory.FallbackSurface(new Color(0.9f, 0.9f, 0.95f), 0.5f, 0.15f);

            var unit = police.AddComponent<Police.PoliceUnit>();
            unit.Configure(player, director);
        }

#if UNITY_EDITOR
        static void FrameSceneView()
        {
            var view = SceneView.lastActiveSceneView;
            if (view == null) return;
            view.Frame(new Bounds(new Vector3(-20f, 0f, 0f), new Vector3(320f, 40f, 180f)), false);
        }
#endif
    }
}