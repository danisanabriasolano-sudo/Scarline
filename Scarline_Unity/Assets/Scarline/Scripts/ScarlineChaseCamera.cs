using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    public class ScarlineChaseCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 3.4f, -12.5f);
        public float followSmooth = 9f;
        public float lookSmooth = 11f;
        public float fovBase = 58f;
        public float fovMaxBoost = 10f;
        public float collisionRadius = 0.35f;
        public LayerMask collisionMask = ~0;

        Camera cam;
        Rigidbody targetBody;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (!cam) cam = gameObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 1200f;

            var urp = GetComponent<UniversalAdditionalCameraData>();
            if (!urp) urp = gameObject.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;
            urp.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            urp.allowHDROutput = false;
            ScarlineStartup.MakeCameraBuildSafe(cam);
        }

        void LateUpdate()
        {
            if (!target)
            {
                if (cam && cam.clearFlags != CameraClearFlags.Skybox)
                    cam.clearFlags = CameraClearFlags.Skybox;
                return;
            }
            if (!targetBody) targetBody = target.GetComponent<Rigidbody>();

            var rot = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            var desired = target.position + rot * offset;
            desired = ResolveCollision(target.position + Vector3.up * 1.1f, desired);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));

            var lookAt = target.position + Vector3.up * 1.2f;
            var dir = (lookAt - transform.position).normalized;
            if (dir.sqrMagnitude > 0.001f)
            {
                var targetRot = Quaternion.LookRotation(dir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 1f - Mathf.Exp(-lookSmooth * Time.deltaTime));
            }

            if (targetBody && cam)
            {
                var speedKmh = targetBody.linearVelocity.magnitude * 3.6f;
                var speedT = Mathf.Clamp01(speedKmh / 200f);
                cam.fieldOfView = Mathf.Lerp(fovBase, fovBase + fovMaxBoost, speedT);
            }
        }

        public void SetTarget(Transform t)
        {
            target = t;
            targetBody = t ? t.GetComponent<Rigidbody>() : null;
        }

        Vector3 ResolveCollision(Vector3 pivot, Vector3 desired)
        {
            var delta = desired - pivot;
            var dist = delta.magnitude;
            if (dist < 0.01f) return desired;
            if (Physics.SphereCast(pivot, collisionRadius, delta.normalized, out var hit, dist, collisionMask,
                    QueryTriggerInteraction.Ignore))
                return pivot + delta.normalized * Mathf.Max(1.2f, hit.distance - collisionRadius * 0.5f);
            return desired;
        }
    }
}