using UnityEngine;

namespace Scarline
{
    public static class ScarlinePlayerLocator
    {
        public static GameObject FindPlayerCar()
        {
            foreach (var controller in Object.FindObjectsByType<Vehicles.VehicleController>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                if (controller && controller.gameObject.name == "PlayerCar")
                    return controller.gameObject;
            }

            var byName = GameObject.Find("PlayerCar");
            if (byName) return byName;

            var any = Object.FindFirstObjectByType<Vehicles.VehicleController>();
            return any ? any.gameObject : null;
        }

        public static Transform FindPlayerTransform() => FindPlayerCar() ? FindPlayerCar().transform : null;
    }
}