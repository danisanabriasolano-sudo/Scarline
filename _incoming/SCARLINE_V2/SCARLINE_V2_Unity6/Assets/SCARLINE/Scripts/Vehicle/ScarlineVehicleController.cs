using UnityEngine;

namespace Scarline.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class ScarlineVehicleController : MonoBehaviour
    {
        [Header("Powertrain")]
        [SerializeField] float forwardAcceleration = 10500f;
        [SerializeField] float reverseAcceleration = 5200f;
        [SerializeField] float maxForwardSpeedKmh = 230f;
        [SerializeField] float maxReverseSpeedKmh = 45f;
        [SerializeField] float serviceBrake = 18f;

        [Header("Handling")]
        [SerializeField] float maxSteerAngle = 105f;
        [SerializeField] float lateralGrip = 5.2f;
        [SerializeField] float handbrakeGrip = 1.15f;
        [SerializeField] float downforce = 45f;
        [SerializeField] float steeringAtSpeed = 0.42f;
        [SerializeField] Transform centerOfMass;

        [Header("Input")]
        [SerializeField] bool readLegacyInput = true;

        Rigidbody body;
        float throttleInput;
        float steerInput;
        bool handbrakeInput;
        bool brakeInput;

        public float SpeedKmh => body ? body.linearVelocity.magnitude * 3.6f : 0f;
        public float SignedSpeedKmh => body ? Vector3.Dot(body.linearVelocity, transform.forward) * 3.6f : 0f;
        public Rigidbody Body => body;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(900f, body.mass);
            body.linearDamping = 0.025f;
            body.angularDamping = 1.6f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            if (centerOfMass) body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        }

        void Update()
        {
            if (!readLegacyInput) return;
            throttleInput = Input.GetAxisRaw("Vertical");
            steerInput = Input.GetAxisRaw("Horizontal");
            handbrakeInput = Input.GetKey(KeyCode.Space);
            brakeInput = Input.GetKey(KeyCode.LeftShift);
            if (Input.GetKeyDown(KeyCode.R)) ResetVehicle();
        }

        public void SetInput(float throttle, float steer, bool brake, bool handbrake)
        {
            throttleInput = Mathf.Clamp(throttle, -1f, 1f);
            steerInput = Mathf.Clamp(steer, -1f, 1f);
            brakeInput = brake;
            handbrakeInput = handbrake;
        }

        void FixedUpdate()
        {
            if (!body) return;

            Vector3 localVelocity = transform.InverseTransformDirection(body.linearVelocity);
            float forwardSpeed = localVelocity.z;
            float speed = body.linearVelocity.magnitude;
            float maxForward = maxForwardSpeedKmh / 3.6f;
            float maxReverse = maxReverseSpeedKmh / 3.6f;

            if (throttleInput > 0.01f && forwardSpeed < maxForward)
            {
                float speedFade = Mathf.Clamp01(1f - Mathf.Max(0f, forwardSpeed) / maxForward);
                body.AddForce(transform.forward * throttleInput * forwardAcceleration * Mathf.Lerp(.12f, 1f, speedFade), ForceMode.Force);
            }
            else if (throttleInput < -0.01f)
            {
                if (forwardSpeed > 1.2f)
                    ApplyBrakes(serviceBrake * Mathf.Abs(throttleInput));
                else if (forwardSpeed > -maxReverse)
                    body.AddForce(transform.forward * throttleInput * reverseAcceleration, ForceMode.Force);
            }

            if (brakeInput) ApplyBrakes(serviceBrake);
            if (handbrakeInput) ApplyBrakes(serviceBrake * .65f);

            float speed01 = Mathf.Clamp01(speed / 42f);
            float steerFactor = Mathf.Lerp(1f, steeringAtSpeed, speed01);
            float yaw = steerInput * maxSteerAngle * steerFactor * Time.fixedDeltaTime;
            if (Mathf.Abs(forwardSpeed) > .4f)
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw * Mathf.Sign(forwardSpeed), 0f));

            Vector3 lateralVelocity = transform.right * localVelocity.x;
            float grip = handbrakeInput ? handbrakeGrip : lateralGrip;
            body.AddForce(-lateralVelocity * grip * body.mass, ForceMode.Force);

            body.AddForce(-transform.up * downforce * speed, ForceMode.Force);

            if (forwardSpeed > maxForward) body.linearVelocity -= transform.forward * (forwardSpeed - maxForward);
            if (forwardSpeed < -maxReverse) body.linearVelocity -= transform.forward * (forwardSpeed + maxReverse);
        }

        void ApplyBrakes(float amount)
        {
            Vector3 v = body.linearVelocity;
            Vector3 horizontal = new Vector3(v.x, 0f, v.z);
            body.AddForce(-horizontal * amount * body.mass * .08f, ForceMode.Force);
        }

        public void ResetVehicle()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.position += Vector3.up * 1.5f;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }
    }
}
