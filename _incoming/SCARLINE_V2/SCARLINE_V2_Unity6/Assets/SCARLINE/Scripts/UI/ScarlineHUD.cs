using UnityEngine;
using UnityEngine.UI;
using Scarline.Vehicle;
using Scarline.Core;

namespace Scarline.UI
{
    public class ScarlineHUD : MonoBehaviour
    {
        [SerializeField] ScarlineVehicleController vehicle;
        [SerializeField] Text speedText;
        [SerializeField] Text wantedText;

        void Update()
        {
            if (vehicle && speedText) speedText.text = Mathf.RoundToInt(vehicle.SpeedKmh) + " KM/H";
            if (wantedText && ScarlineWantedSystem.Instance)
            {
                int level = ScarlineWantedSystem.Instance.WantedLevel;
                wantedText.text = level > 0 ? "WANTED  " + new string('★', level) : "";
            }
        }
    }
}
