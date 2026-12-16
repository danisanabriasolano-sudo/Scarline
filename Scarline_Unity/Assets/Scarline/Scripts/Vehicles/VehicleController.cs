using Scarline;
using UnityEngine;

namespace Scarline.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Arcade handling")]
        [SerializeField] float acceleration = 24f;
        [SerializeField] float reverseAcceleration = 10f;
        [SerializeField] float maxSpeed = 48f;
        [SerializeField] float steering = 95f;
        [SerializeField] float lateralGrip = 7.5f;
        [SerializeField] float downforce = 28f;
        [SerializeField] float brakeStrength = 28f;
        [SerializeField] float boostMultiplier = 1.45f;
        [SerializeField] float boostDuration = 2.5f;

        Rigidbody body;
        float boostRemaining;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
                ResetVehicle();
        }

        public void ResetVehicle()
        {
            if (!body) return;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        void FixedUpdate()
        {
            if (ScarlineDrivingGate.IsEngaged && !ScarlineDrivingGate.DrivingAllowed)
                return;

            float throttle = Input.GetAxisRaw("Vertical");
            float steer = Input.GetAxisRaw("Horizontal");
            bool braking = Input.GetKey(KeyCode.Space);

            if (Input.GetKeyDown(KeyCode.LeftShift) && boostRemaining <= 0f)
                boostRemaining = boostDuration;

            boostRemaining = Mathf.Max(0f, boostRemaining - Time.fixedDeltaTime);
            float speed = body.linearVelocity.magnitude;
            float forwardSpeed = Vector3.Dot(body.linearVelocity, transform.forward);
            float power = throttle >= 0f ? acceleration : reverseAcceleration;
            float boost = boostRemaining > 0f ? boostMultiplier : 1f;

            if (speed < maxSpeed * boost || throttle < 0f)
                body.AddForce(transform.forward * throttle * power * boost, ForceMode.Acceleration);

            if (braking && body.linearVelocity.sqrMagnitude > 0.1f)
                body.AddForce(-body.linearVelocity.normalized * brakeStrength, ForceMode.Acceleration);

            float factor = Mathf.Clamp01(speed / 5f);
            float direction = Mathf.Abs(forwardSpeed) < 0.1f ? 1f : Mathf.Sign(forwardSpeed);
            if (Mathf.Abs(steer) > 0.05f && speed > 1f)
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, steer * steering * factor * direction * Time.fixedDeltaTime, 0f));

            Vector3 local = transform.InverseTransformDirection(body.linearVelocity);
            local.x = Mathf.Lerp(local.x, 0f, lateralGrip * Time.fixedDeltaTime);
            body.linearVelocity = transform.TransformDirection(local);

            var down = speed * downforce;
            body.AddForce(-Vector3.up * down, ForceMode.Force);
        }
    }
}