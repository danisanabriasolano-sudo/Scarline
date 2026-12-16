using Scarline.Core;
using Scarline.Police;
using Scarline.UI;
using Scarline.Vehicles;
using UnityEngine;

namespace Scarline
{
    /// <summary>Integración SCARLINE V2 (zip): wanted HUD, misiones, cámara y policía en MainRace.</summary>
    public class ScarlineV2GameplayBootstrap : MonoBehaviour
    {
        [SerializeField] bool enableMissionRuntime = true;

        void Awake()
        {
            if (!FindFirstObjectByType<PolicePursuitDirector>())
            {
                var go = new GameObject("Police Pursuit Director");
                go.AddComponent<PolicePursuitDirector>();
            }

            if (enableMissionRuntime && !FindFirstObjectByType<ScarlineMissionRuntime>())
                gameObject.AddComponent<ScarlineMissionRuntime>();
        }

        void Start()
        {
            var car = ScarlinePlayerLocator.FindPlayerCar();
            if (car)
                ScarlineCityGameplayWire.Wire(car);

            var cam = Camera.main;
            if (cam && !cam.GetComponent<ScarlineChaseCamera>())
            {
                var chase = cam.gameObject.AddComponent<ScarlineChaseCamera>();
                if (car) chase.SetTarget(car.transform);
            }

            var hud = GameObject.Find("Speedometer HUD");
            if (hud && !hud.GetComponent<ScarlineV2Hud>())
                hud.AddComponent<ScarlineV2Hud>();
        }
    }
}