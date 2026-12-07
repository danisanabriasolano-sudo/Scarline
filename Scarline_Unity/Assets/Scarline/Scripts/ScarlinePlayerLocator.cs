using UnityEngine;

namespace Scarline
{
    public static class ScarlinePlayerLocator
    {
        public static GameObject FindPlayerCar()
        {
            var byName = GameObject.Find("PlayerCar");
            if (byName) return byName;

            var controller = Object.FindFirstObjectByType<Vehicles.VehicleController>();
            return controller ? controller.gameObject : null;
        }

        public static Transform FindPlayerTransform() => FindPlayerCar() ? FindPlayerCar().transform : null;
    }
}