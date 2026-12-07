using UnityEngine;

namespace Scarline.Traffic
{
    public sealed class TrafficCar : MonoBehaviour
    {
        public Transform[] route;
        public float speed = 9f;
        public float turnSpeed = 5f;

        int index;

        void Update()
        {
            if (route == null || route.Length == 0) return;
            var point = route[index];
            var delta = point.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude < 3f)
            {
                index = (index + 1) % route.Length;
                return;
            }

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(delta.normalized),
                turnSpeed * Time.deltaTime);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
}