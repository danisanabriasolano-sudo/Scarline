using UnityEngine; using UnityEngine.UI;
namespace Scarline.UI {
 public sealed class SpeedometerReadout:MonoBehaviour { [SerializeField] Rigidbody vehicle; [SerializeField] Text speedText; void Update(){if(!vehicle||!speedText)return;speedText.text=Mathf.RoundToInt(vehicle.linearVelocity.magnitude*3.6f)+" km/h";} }
}
