using UnityEngine;
using Scarline.Vehicle;
using Scarline.AI;
using Scarline.Core;

namespace Scarline.World
{
    public class ScarlineWorldBootstrap : MonoBehaviour
    {
        [SerializeField] ScarlineVehicleController player;
        [SerializeField] Camera gameplayCamera;
        [SerializeField] ScarlinePolicePursuit[] policeUnits;

        void Start()
        {
            if (player && gameplayCamera)
            {
                var follow = gameplayCamera.GetComponent<ScarlineFollowCamera>();
                if (!follow) follow = gameplayCamera.gameObject.AddComponent<ScarlineFollowCamera>();
                follow.SetTarget(player.transform);
            }
            if (policeUnits != null)
                foreach (var unit in policeUnits) if (unit) unit.SetTarget(player ? player.transform : null);
            if (!FindFirstObjectByType<ScarlineWantedSystem>())
                new GameObject("WantedSystem").AddComponent<ScarlineWantedSystem>();
        }
    }
}
