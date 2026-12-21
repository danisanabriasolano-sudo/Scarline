using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Scarline
{
    public class ScarlineChaseCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 4.8f, -11.5f);
        public float followSmooth = 9f;
        public float lookSmooth = 11f;
        public float fovBase = 58f;
        public float fovMaxBoost = 10f;
        public float collisionRadius = 0.35f;
        public LayerMask collisionMask = ~0;
        public float minHeightAboveGround = 1.25f;
        public float groundProbeHeight = 12f;
        public float maxDownPitchDegrees = 18f;

        Camera cam;
        Rigidbody targetBody;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (!cam) cam = gameObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = 0.35f;
            cam.farClipPlane = 1200f;
            cam.useOcclusionCulling = false;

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
            desired = ClampAboveGround(desired);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));

            var lookAt = target.position + Vector3.up * 1.2f;
            var dir = (lookAt - transform.position).normalized;
            if (dir.sqrMagnitude > 0.001f)
            {
                var targetRot = Quaternion.LookRotation(dir, Vector3.up);
                targetRot = ClampPitch(targetRot, maxDownPitchDegrees);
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

        Vector3 ClampAboveGround(Vector3 pos)
        {
            var origin = pos + Vector3.up * groundProbeHeight;
            if (Physics.Raycast(origin, Vector3.down, out var hit, groundProbeHeight * 2f, collisionMask,
                    QueryTriggerInteraction.Ignore))
                pos.y = Mathf.Max(pos.y, hit.point.y + minHeightAboveGround);
            return pos;
        }

        static Quaternion ClampPitch(Quaternion rot, float maxDownPitch)
        {
            var e = rot.eulerAngles;
            var pitch = e.x > 180f ? e.x - 360f : e.x;
            if (pitch > maxDownPitch)
                e.x = maxDownPitch;
            return Quaternion.Euler(e);
        }
    }
}