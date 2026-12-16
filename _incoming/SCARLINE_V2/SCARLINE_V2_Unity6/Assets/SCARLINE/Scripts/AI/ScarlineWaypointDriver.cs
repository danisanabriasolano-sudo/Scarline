using UnityEngine;

namespace Scarline.AI
{
    public class ScarlineWaypointDriver : MonoBehaviour
    {
        [SerializeField] Transform[] route;
        [SerializeField] float cruiseSpeed = 11f;
        [SerializeField] float turnRate = 3f;
        [SerializeField] float waypointRadius = 4f;
        [SerializeField] float obstacleDistance = 9f;
        [SerializeField] LayerMask obstacleMask = ~0;
        int waypointIndex;

        void Update()
        {
            if (route == null || route.Length == 0) return;
            Transform point = route[waypointIndex];
            Vector3 toPoint = point.position - transform.position;
            toPoint.y = 0f;
            if (toPoint.magnitude < waypointRadius)
            {
                waypointIndex = (waypointIndex + 1) % route.Length;
                return;
            }

            Vector3 direction = toPoint.normalized;
            float speedFactor = 1f;
            Vector3 origin = transform.position + Vector3.up * .8f;
            if (Physics.Raycast(origin, transform.forward, obstacleDistance, obstacleMask))
                speedFactor = .15f;

            Quaternion desired = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnRate * Time.deltaTime);
            transform.position += transform.forward * cruiseSpeed * speedFactor * Time.deltaTime;
        }

        public void SetRoute(Transform[] points) { route = points; waypointIndex = 0; }
    }
}
