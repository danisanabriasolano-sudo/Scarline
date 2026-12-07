using UnityEngine;

namespace Scarline
{
    [RequireComponent(typeof(Rigidbody))]
    public class ScarlineArcadeCar : MonoBehaviour
    {
        public float driveForce = 14000f;
        public float steerTorque = 4500f;
        public float brakeForce = 12000f;
        public float boostForce = 22000f;
        public float boostDrain = 28f;
        public float boostRecharge = 12f;
        public float maxSpeedKmh = 280f;

        public float speedKmh { get; private set; }
        public float boostPct { get; private set; } = 100f;

        Rigidbody rb;
        float throttle;
        float steer;
        float brake;
        bool boost;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.mass = 1350f;
            rb.linearDamping = 0.12f;
            rb.angularDamping = 2.4f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        void Update()
        {
            throttle = Input.GetAxisRaw("Vertical");
            steer = Input.GetAxisRaw("Horizontal");
            brake = Input.GetKey(KeyCode.S) ? 1f : 0f;
            boost = Input.GetKey(KeyCode.X);

            if (boost && boostPct > 0f)
                boostPct = Mathf.Max(0f, boostPct - boostDrain * Time.deltaTime);
            else
                boostPct = Mathf.Min(100f, boostPct + boostRecharge * Time.deltaTime);
        }

        void FixedUpdate()
        {
            var vel = rb.linearVelocity;
            speedKmh = vel.magnitude * 3.6f;
            var fwd = transform.forward;
            var forwardSpeed = Vector3.Dot(vel, fwd);

            if (Mathf.Abs(throttle) > 0.01f)
                rb.AddForce(fwd * (throttle * driveForce), ForceMode.Force);

            if (Mathf.Abs(steer) > 0.01f && Mathf.Abs(forwardSpeed) > 8f)
            {
                var t = Mathf.Clamp(Mathf.Abs(forwardSpeed) / 40f, 0.2f, 1f);
                rb.AddTorque(Vector3.up * (steer * steerTorque * t), ForceMode.Force);
            }

            if (brake > 0.01f && vel.sqrMagnitude > 0.5f)
                rb.AddForce(-vel.normalized * brakeForce, ForceMode.Force);

            if (boost && boostPct > 0f)
                rb.AddForce(fwd * boostForce, ForceMode.Force);

            var cap = maxSpeedKmh / 3.6f;
            if (rb.linearVelocity.magnitude > cap)
                rb.linearVelocity = rb.linearVelocity.normalized * cap;
        }
    }
}