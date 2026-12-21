using Scarline.Vehicles;
using UnityEngine;

namespace Scarline
{
    /// <summary>Spawn playable, suelo bajo ruedas y reparación de texturas al cargar.</summary>
    public static class ScarlinePlayableWorld
    {
        static readonly Vector3 DefaultSpawn = new(-55f, 0.9f, -90f);
        static readonly Vector3 DefaultForward = Vector3.right;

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

            var city = GameObject.Find(ScarlineWorldNames.CityRoot);
            if (city)
            {
                ScarlineCityMaterialRepair.ApplyCity(city);
                ScarlineTrafficMaterialFix.ApplyCityTraffic(city);
                HideLegacyRaceTrack();
            }

            var car = ScarlinePlayerLocator.FindPlayerCar();
            if (!car)
                return;

            PlaceOnRoad(car);
            ScarlinePlayerVehicleEnsurer.Ensure(car);
            EnsureCarParts(car);
            ScarlineCityGameplayWire.Wire(car);

            var speedHud = GameObject.Find("Speedometer HUD");
            if (speedHud && speedHud.TryGetComponent<UI.Speedometer>(out var speedo))
                speedo.targetBody = car.GetComponent<Rigidbody>();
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
            var race = GameObject.Find(ScarlineWorldNames.RaceRoot);
            if (!race) return;

            race.SetActive(false);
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