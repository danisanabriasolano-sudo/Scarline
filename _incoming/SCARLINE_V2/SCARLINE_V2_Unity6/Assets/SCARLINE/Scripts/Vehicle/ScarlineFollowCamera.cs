using UnityEngine;
using Scarline.Vehicle;

namespace Scarline.Vehicle
{
    public class ScarlineFollowCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] ScarlineVehicleController vehicle;
        [SerializeField] Vector3 localOffset = new Vector3(0f, 4.1f, -8.7f);
        [SerializeField] float positionSharpness = 7f;
        [SerializeField] float rotationSharpness = 8f;
        [SerializeField] float lookAhead = 3.5f;
        [SerializeField] float baseFov = 62f;
        [SerializeField] float speedFov = 9f;
        Camera cam;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            vehicle = newTarget ? newTarget.GetComponent<ScarlineVehicleController>() : null;
        }

        void Awake() { cam = GetComponent<Camera>(); }
        void LateUpdate()
        {
            if (!target) return;
            float dt = Time.deltaTime;
            Vector3 desiredPosition = target.TransformPoint(localOffset);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-positionSharpness * dt));
            Vector3 lookPoint = target.position + Vector3.up * 1.15f + target.forward * lookAhead;
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 1f - Mathf.Exp(-rotationSharpness * dt));
            if (cam && vehicle)
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, baseFov + Mathf.Clamp(vehicle.SpeedKmh / 25f, 0f, speedFov), 1f - Mathf.Exp(-3f * dt));
        }
    }
}
