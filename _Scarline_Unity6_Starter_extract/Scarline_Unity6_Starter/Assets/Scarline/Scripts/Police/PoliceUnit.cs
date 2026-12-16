using UnityEngine;
namespace Scarline.Police {
 public sealed class PoliceUnit : MonoBehaviour {
  [SerializeField] Transform target; [SerializeField] float detectionRange=65f,chaseSpeed=22f,turnSpeed=90f; [SerializeField] PolicePursuitDirector director;
  public void Configure(Transform player,PolicePursuitDirector pursuit){target=player;director=pursuit;}
  void Update(){ if(!target)return; Vector3 delta=target.position-transform.position; delta.y=0f; float distance=delta.magnitude;
   if(distance<=detectionRange){ director?.ReportPlayerSeen(); if(delta.sqrMagnitude>0.1f){Quaternion desired=Quaternion.LookRotation(delta.normalized);transform.rotation=Quaternion.RotateTowards(transform.rotation,desired,turnSpeed*Time.deltaTime);} transform.position+=transform.forward*chaseSpeed*Time.deltaTime; }
   else if(director!=null && director.State==PursuitState.Pursuit)director.ReportPlayerLost();
  }
 }
}
