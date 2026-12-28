using Scarline.City;
using Scarline.Vehicles;
using UnityEngine;

namespace Scarline
{
    /// <summary>Spawn playable, suelo bajo ruedas y reparación de texturas al cargar.</summary>
    public static class ScarlinePlayableWorld
    {
        static Vector3 DefaultSpawn => ScarlineUrbanMarkers.TryGetSpawn(out var p, out _)
            ? p
            : new Vector3(-42f, 0.9f, 0f);

        static Vector3 DefaultForward
        {
            get
            {
                ScarlineUrbanMarkers.TryGetSpawn(out _, out var rot);
                return rot * Vector3.forward;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad() => BootstrapV2();
        
        static void BootstrapV2()
        {
            if (!Object.FindFirstObjectByType<ScarlineV2GameplayBootstrap>())
            {
                var boot = GameObject.Find("ScarlineBootstrap") ?? new GameObject("ScarlineBootstrap");
                if (!boot.GetComponent<ScarlineV2GameplayBootstrap>())
                    boot.AddComponent<ScarlineV2GameplayBootstrap>();
            }

            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var horizon = scene.IsValid()
                && scene.name.IndexOf("Horizon", System.StringComparison.OrdinalIgnoreCase) >= 0;
            if (horizon)
            {
                var horizonCar = ScarlinePlayerLocator.FindPlayerCar();
                if (horizonCar)
                    ScarlinePlayerVehicleEnsurer.Ensure(horizonCar);
                return;
            }

            ScarlineDrivingGate.Engage();
            ScarlineDrivingGate.AllowDriving(true);

            ScarlineCinematicLook.Apply();

            var car = DetachAndPickPlayerCar();

            var city = GameObject.Find(ScarlineWorldNames.CityRoot);
            if (city)
            {
                ScarlineCityMaterialRepair.ApplyCity(city);
                ScarlineTrafficMaterialFix.ApplyCityTraffic(city);
                HideLegacyRaceTrack();
            }

            var cityReal = GameObject.Find(ScarlineWorldNames.CityRealRoot);
            if (cityReal)
                ScarlineCityMaterialRepair.ApplyCity(cityReal);

            car ??= ScarlinePlayerLocator.FindPlayerCar();
            if (!car)
                return;

            PlaceOnRoad(car);
            ScarlinePlayerVehicleEnsurer.Ensure(car);
            EnsureCarParts(car);
            ScarlineCityGameplayWire.Wire(car);

            var speedHud = GameObject.Find("Speedometer HUD");
            if (speedHud && speedHud.TryGetComponent<UI.Speedometer>(out var speedo))
                speedo.targetBody = car.GetComponent<Rigidbody>();

            var cam = Camera.main;
            if (cam)
            {
                var chase = cam.GetComponent<ScarlineChaseCamera>();
                if (!chase) chase = cam.gameObject.AddComponent<ScarlineChaseCamera>();
                chase.SetTarget(car.transform);
            }
        }

        static GameObject DetachAndPickPlayerCar()
        {
            GameObject keep = null;
            foreach (var ctrl in Object.FindObjectsByType<VehicleController>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                if (!ctrl || ctrl.gameObject.name != "PlayerCar") continue;

                var go = ctrl.gameObject;
                var parent = go.transform.parent;
                if (parent && parent.name.IndexOf("RaceWorld", System.StringComparison.Ordinal) >= 0)
                    go.transform.SetParent(null, true);

                go.SetActive(true);

                if (!keep) keep = go;
                else Object.Destroy(go);
            }

            return keep;
        }

        static void PlaceOnRoad(GameObject car)
        {
            var pos = DefaultSpawn;
            if (Physics.Raycast(pos + Vector3.up * 40f, Vector3.down, out var hit, 80f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                pos = hit.point + Vector3.up * 0.58f;

            var rb = car.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.position = pos;
                rb.rotation = Quaternion.LookRotation(DefaultForward, Vector3.up);
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            else
            {
                car.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(DefaultForward, Vector3.up));
            }
        }

        static void HideLegacyRaceTrack()
        {
            foreach (var root in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!root || root.parent != null) continue;
                if (root.name != ScarlineWorldNames.RaceRoot) continue;

                foreach (Transform child in root)
                {
                    var n = child.name;
                    if (n is "Ground" or "Track" || n.StartsWith("TrackStrip"))
                        child.gameObject.SetActive(false);
                }
            }
        }

        static void EnsureCarParts(GameObject car)
        {
            if (!car.GetComponent<VehicleController>())
                car.AddComponent<VehicleController>();

            if (!car.GetComponent<Rigidbody>())
            {
                var rb = car.AddComponent<Rigidbody>();
                rb.mass = 1350f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            if (!car.GetComponent<BoxCollider>())
            {
                var box = car.AddComponent<BoxCollider>();
                box.size = new Vector3(2.1f, 0.65f, 4.6f);
                box.center = new Vector3(0f, 0.45f, 0f);
            }

            var body = car.transform.Find("Body");
            if (!body)
            {
                foreach (Transform child in car.transform)
                {
                    if (child.GetComponentInChildren<Renderer>())
                    {
                        body = child;
                        break;
                    }
                }
            }

            if (!body) return;

            if (!car.GetComponent<ScarlineVehicleVisual>())
                car.AddComponent<ScarlineVehicleVisual>();
            ScarlineVehicleVisual.AlignBody(car.transform);

            var profile = Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");
            if (profile)
                ScarlineVehicleMaterialFix.FixHeroBody(body.gameObject, profile);
        }
    }
}