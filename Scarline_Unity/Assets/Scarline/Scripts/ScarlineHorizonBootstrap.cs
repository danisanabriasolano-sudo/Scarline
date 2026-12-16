using Scarline.UI;
using Scarline.World;
using Scarline.Vehicles;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    /// <summary>Modo Horizon: conducción infinita limpia (referencia reel setupsai / Slow Roads).</summary>
    public class ScarlineHorizonBootstrap : MonoBehaviour
    {
        void Start()
        {
            var car = ScarlinePlayerLocator.FindPlayerCar();
            if (car)
            {
                ScarlinePlayerVehicleEnsurer.Ensure(car);
                PlaceCarOnRoad(car);
                WireHud(car);
                SetupChaseCam(car.transform);
            }

        }

        static void PlaceCarOnRoad(GameObject car)
        {
            var pos = new Vector3(0f, 1.05f, 0f);
            var rb = car.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.position = pos;
                rb.rotation = Quaternion.identity;
                rb.linearVelocity = Vector3.zero;
            }
            else
                car.transform.SetPositionAndRotation(pos, Quaternion.identity);
        }

        static void WireHud(GameObject car)
        {
            var hud = GameObject.Find("Speedometer HUD") ?? new GameObject("Speedometer HUD");
            hud.AddComponent<ScarlineHorizonHud>();
            var speed = hud.GetComponent<Speedometer>() ?? hud.AddComponent<Speedometer>();
            speed.targetBody = car.GetComponent<Rigidbody>();
        }

        static void SetupChaseCam(Transform target)
        {
            var camGo = Camera.main ? Camera.main.gameObject : new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            if (!camGo.TryGetComponent<AudioListener>(out _))
                camGo.AddComponent<AudioListener>();

            var chase = camGo.GetComponent<ScarlineChaseCamera>() ?? camGo.AddComponent<ScarlineChaseCamera>();
            chase.SetTarget(target);
            chase.offset = new Vector3(0f, 3.8f, -10f);
            chase.fovBase = 54f;

            var data = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (!data) data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
        }
    }
}