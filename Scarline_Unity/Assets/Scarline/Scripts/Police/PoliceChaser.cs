using UnityEngine;

namespace Scarline.Police
{
    public sealed class PoliceChaser : MonoBehaviour
    {
        public Transform target;
        public PolicePursuitDirector director;
        public float detectRange = 75f;
        public float speed = 19f;
        public float turnRate = 85f;

        void Update()
        {
            if (!target) return;
            var d = target.position - transform.position;
            d.y = 0f;
            if (d.magnitude > detectRange)
            {
                if (director && director.State == PursuitState.Pursuit)
                    director.LostSight();
                return;
            }

            director?.Seen();
            if (d.sqrMagnitude > 1f)
            {
                var desired = Quaternion.LookRotation(d.normalized);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnRate * Time.deltaTime);
                transform.position += transform.forward * speed * Time.deltaTime;
            }
        }
    }
}