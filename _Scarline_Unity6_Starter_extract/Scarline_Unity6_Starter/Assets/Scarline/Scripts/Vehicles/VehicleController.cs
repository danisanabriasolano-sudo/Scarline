using UnityEngine;
namespace Scarline.Vehicles {
 [RequireComponent(typeof(Rigidbody))]
 public sealed class VehicleController : MonoBehaviour {
  [Header("Arcade handling")] [SerializeField] float acceleration=24f, reverseAcceleration=10f, maxSpeed=48f, steering=95f, lateralGrip=5f, brakeStrength=28f, boostMultiplier=1.45f, boostDuration=2.5f;
  Rigidbody body; float boostRemaining;
  void Awake(){ body=GetComponent<Rigidbody>(); body.centerOfMass=new Vector3(0f,-0.35f,0f); body.interpolation=RigidbodyInterpolation.Interpolate; }
  void FixedUpdate(){
   float throttle=Input.GetAxis("Vertical"), steer=Input.GetAxis("Horizontal"); bool braking=Input.GetKey(KeyCode.Space);
   if(Input.GetKeyDown(KeyCode.LeftShift) && boostRemaining<=0f) boostRemaining=boostDuration;
   boostRemaining=Mathf.Max(0f,boostRemaining-Time.fixedDeltaTime); float speed=body.velocity.magnitude;
   float forwardSpeed=Vector3.Dot(body.velocity,transform.forward); float power=throttle>=0f?acceleration:reverseAcceleration; float boost=boostRemaining>0f?boostMultiplier:1f;
   if(speed<maxSpeed*boost || throttle<0f) body.AddForce(transform.forward*throttle*power*boost,ForceMode.Acceleration);
   if(braking && body.velocity.sqrMagnitude>0.1f) body.AddForce(-body.velocity.normalized*brakeStrength,ForceMode.Acceleration);
   float factor=Mathf.Clamp01(speed/5f), direction=Mathf.Abs(forwardSpeed)<0.1f?1f:Mathf.Sign(forwardSpeed);
   if(Mathf.Abs(throttle)>0.05f) body.MoveRotation(body.rotation*Quaternion.Euler(0f,steer*steering*factor*direction*Time.fixedDeltaTime,0f));
   Vector3 local=transform.InverseTransformDirection(body.velocity); local.x=Mathf.Lerp(local.x,0f,lateralGrip*Time.fixedDeltaTime); body.velocity=transform.TransformDirection(local);
  }
 }
}
