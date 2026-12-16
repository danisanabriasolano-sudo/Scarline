using UnityEngine;

namespace Scarline
{
    [CreateAssetMenu(fileName = "ScarlineCityLookProfile", menuName = "Scarline/City Look Profile")]
    public class ScarlineCityLookProfile : ScriptableObject
    {
        public Material kenneyCommercial;
        public Material kenneyIndustrial;
        public Material road;
        public Material sidewalk;
        public Material ground;
        public Material park;
        public Material laneLine;
        public Material streetLamp;
        public Material windowGlow;
        public Material heroVehicle;
        public Material heroVehicleGlass;
        public Material trafficBody;
        public Material trafficCabin;
        public Material trafficPolice;
        public Material[] trafficBodies;
    }
}