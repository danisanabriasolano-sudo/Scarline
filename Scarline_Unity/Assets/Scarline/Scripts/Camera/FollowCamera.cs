using UnityEngine;
namespace Scarline.CameraSystem {
 public sealed class FollowCamera : MonoBehaviour {
  [SerializeField] Transform target; [SerializeField] Vector3 offset=new Vector3(0f,4.5f,-8f); [SerializeField] float positionSmooth=7f, rotationSmooth=8f;
  public void SetTarget(Transform value)=>target=value;
  void LateUpdate(){ if(!target)return; Vector3 pos=target.TransformPoint(offset); transform.position=Vector3.Lerp(transform.position,pos,positionSmooth*Time.deltaTime); Quaternion rot=Quaternion.LookRotation(target.position+target.forward*7f-transform.position,Vector3.up); transform.rotation=Quaternion.Slerp(transform.rotation,rot,rotationSmooth*Time.deltaTime); }
 }
}
