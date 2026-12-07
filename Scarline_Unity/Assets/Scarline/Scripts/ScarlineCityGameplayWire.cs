using Scarline.Police;
using Scarline.UI;
using UnityEngine;

namespace Scarline
{
    public static class ScarlineCityGameplayWire
    {
        public static void Wire(GameObject playerCar)
        {
            if (!playerCar) return;

            var chaser = Object.FindFirstObjectByType<PoliceChaser>();
            if (chaser) chaser.target = playerCar.transform;

            var director = Object.FindFirstObjectByType<PolicePursuitDirector>();
            if (director && chaser) chaser.director = director;

            var hud = GameObject.Find("Speedometer HUD") ?? new GameObject("Speedometer HUD");
            var speed = hud.GetComponent<Speedometer>() ?? hud.AddComponent<Speedometer>();
            speed.targetBody = playerCar.GetComponent<Rigidbody>();
        }
    }
}