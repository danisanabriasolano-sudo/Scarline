using UnityEngine;

namespace Scarline.Traffic
{
    public sealed class TrafficCar : MonoBehaviour
    {
        public Transform[] route;
        public float speed = 9f;
        public float turnSpeed = 5f;
        public float waypointRadius = 4f;
        public float obstacleDistance = 10f;
        public LayerMask obstacleMask = ~0;

        int index;

        void Update()
        {
            if (route == null || route.Length == 0) return;
            var point = route[index];
            var delta = point.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude < waypointRadius)
            {
                index = (index + 1) % route.Length;
                return;
            }

            var speedFactor = 1f;
            if (Physics.Raycast(transform.position + Vector3.up * 0.8f, transform.forward, obstacleDistance,
                    obstacleMask, QueryTriggerInteraction.Ignore))
                speedFactor = 0.2f;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(delta.normalized),
                turnSpeed * Time.deltaTime);
            transform.position += transform.forward * speed * speedFactor * Time.deltaTime;
        }
    }
}