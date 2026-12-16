using UnityEngine;
namespace Scarline.Vehicles {
 [RequireComponent(typeof(Rigidbody))]
 public class VehicleController : MonoBehaviour {
  public float acceleration=26f, reverseAcceleration=12f, maxSpeed=42f, steering=105f, lateralGrip=4.5f, brakeStrength=30f, boostMultiplier=1.5f, boostDuration=2.2f;
  Rigidbody body; float boostLeft;
  void Awake(){ body=GetComponent<Rigidbody>(); body.mass=1250f; body.drag=.08f; body.angularDrag=2.5f; body.centerOfMass=new Vector3(0,-.45f,0); body.interpolation=RigidbodyInterpolation.Interpolate; body.collisionDetectionMode=CollisionDetectionMode.Continuous; }
  void FixedUpdate(){ float throttle=Input.GetAxis("Vertical"), steer=Input.GetAxis("Horizontal"); if(Input.GetKeyDown(KeyCode.LeftShift)&&boostLeft<=0) boostLeft=boostDuration; boostLeft=Mathf.Max(0,boostLeft-Time.fixedDeltaTime); float boost=boostLeft>0?boostMultiplier:1f; float speed=body.velocity.magnitude, fwd=Vector3.Dot(body.velocity,transform.forward); if(speed<maxSpeed*boost||throttle<0) body.AddForce(transform.forward*throttle*(throttle>=0?acceleration:reverseAcceleration)*boost,ForceMode.Acceleration); if(Input.GetKey(KeyCode.Space)&&speed>.1f) body.AddForce(-body.velocity.normalized*brakeStrength,ForceMode.Acceleration); float dir=Mathf.Abs(fwd)<.15f?1f:Mathf.Sign(fwd); float turn=steer*steering*Mathf.Clamp01(speed/4f)*dir*Time.fixedDeltaTime; if(Mathf.Abs(throttle)>.05f) body.MoveRotation(body.rotation*Quaternion.Euler(0,turn,0)); Vector3 local=transform.InverseTransformDirection(body.velocity); local.x=Mathf.Lerp(local.x,0,lateralGrip*Time.fixedDeltaTime); body.velocity=transform.TransformDirection(local); }
 }
}
