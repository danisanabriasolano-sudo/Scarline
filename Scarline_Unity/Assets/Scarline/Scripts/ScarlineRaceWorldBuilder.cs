using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Scarline
{
    public static class ScarlineRaceWorldBuilder
    {
        public const string WorldRootName = "RaceWorld";
        static readonly Vector3 SpawnPos = new(-120f, 0.35f, -38f);
        static readonly Vector3 SpawnForward = new(1f, 0f, 0f);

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
                        ScarlineMaterialResolver.ApplyGroundTiling(r, boot);
                        break;
                    case "Road":
                        ScarlineMaterialResolver.ApplyRoadTiling(r, boot, 24f, 4f);
                        break;
                    case "Kerb_L":
                    case "Kerb_R":
                        r.sharedMaterial = ScarlineMaterialResolver.Kerb(boot);
                        break;
                    case "PoliceCar":
                        r.sharedMaterial = ScarlineMaterialResolver.Police(boot);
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
            ScarlineMaterialResolver.ApplyGroundTiling(plane.GetComponent<Renderer>(), boot);
        }

        static void BuildTrack(ScarlineRaceBootstrap boot, Transform parent)
        {
            var trackGo = new GameObject("Track");
            trackGo.transform.SetParent(parent, false);
            var gen = trackGo.AddComponent<ScarlineTrackGenerator>();
            gen.roadMaterial = ScarlineMaterialResolver.Road(boot);
            gen.kerbMaterial = ScarlineMaterialResolver.Kerb(boot);
            gen.roadWidth = 22f;
            gen.roadThickness = 0.35f;
            gen.BuildCoastalLoop();

            foreach (var r in trackGo.GetComponentsInChildren<Renderer>())
            {
                if (r.gameObject.name == "Road")
                    ScarlineMaterialResolver.ApplyRoadTiling(r, boot, 24f, 4f);
            }
        }

        static GameObject SpawnCar(ScarlineRaceBootstrap boot, Transform parent, bool playMode)
        {
            var root = new GameObject("PlayerCar");
            root.transform.SetParent(parent, false);
            root.transform.position = SpawnPos;
            root.transform.rotation = Quaternion.LookRotation(SpawnForward, Vector3.up);

            GameObject bodyInstance;
            if (boot.heroVehiclePrefab)
            {
#if UNITY_EDITOR
                if (!playMode)
                    bodyInstance = (GameObject)PrefabUtility.InstantiatePrefab(boot.heroVehiclePrefab, root.transform);
                else
#endif
                    bodyInstance = Object.Instantiate(boot.heroVehiclePrefab, root.transform);
                bodyInstance.name = "Body";
            }
            else
            {
                bodyInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bodyInstance.transform.SetParent(root.transform, false);
                bodyInstance.transform.localScale = new Vector3(2.1f, 0.55f, 4.4f);
                bodyInstance.name = "Body";
                bodyInstance.GetComponent<Renderer>().sharedMaterial =
                    ScarlineMaterialFactory.FallbackSurface(new Color(0.08f, 0.28f, 0.62f), 0.75f, 0.35f);
            }

            var visual = root.GetComponent<Vehicles.ScarlineVehicleVisual>();
            if (!visual) visual = root.AddComponent<Vehicles.ScarlineVehicleVisual>();
            visual.ApplyToChild(bodyInstance.transform);

            var rb = root.GetComponent<Rigidbody>();
            if (!rb) rb = root.AddComponent<Rigidbody>();
            rb.mass = 1350f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            if (!root.GetComponent<Vehicles.VehicleController>())
                root.AddComponent<Vehicles.VehicleController>();

            if (!root.GetComponent<BoxCollider>())
            {
                var box = root.AddComponent<BoxCollider>();
                box.size = new Vector3(2.1f, 0.65f, 4.6f);
                box.center = new Vector3(0f, 0.45f, 0f);
            }

            return root;
        }

        static void BuildPolice(Transform parent, Transform player, ScarlineRaceBootstrap boot)
        {
            var directorGo = new GameObject("PoliceDirector");
            directorGo.transform.SetParent(parent, false);
            var director = directorGo.AddComponent<Police.PolicePursuitDirector>();

            var police = GameObject.CreatePrimitive(PrimitiveType.Cube);
            police.name = "PoliceCar";
            police.transform.SetParent(parent, false);
            police.transform.position = new Vector3(-108f, 0.55f, -28f);
            police.transform.rotation = Quaternion.LookRotation((SpawnPos - police.transform.position).normalized, Vector3.up);
            police.transform.localScale = new Vector3(2f, 0.6f, 4.2f);
            police.GetComponent<Renderer>().sharedMaterial = ScarlineMaterialResolver.Police(boot);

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