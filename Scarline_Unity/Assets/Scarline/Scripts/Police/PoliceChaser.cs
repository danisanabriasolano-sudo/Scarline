using UnityEngine;

namespace Scarline.Police
{
    public sealed class PoliceChaser : MonoBehaviour
    {
        public Transform target;
        public PolicePursuitDirector director;
        public float detectRange = 75f;
        public float loseRange = 130f;
        public float patrolSpeed = 9f;
        public float pursuitSpeed = 22f;
        public float searchSpeed = 14f;
        public float turnRate = 85f;
        public Transform[] patrolRoute;

        int patrolIndex;
        float lostTimer;

        void Update()
        {
            if (!target)
            {
                Patrol(patrolSpeed);
                return;
            }

            var d = target.position - transform.position;
            d.y = 0f;
            var dist = d.magnitude;

            if (dist > loseRange)
            {
                lostTimer += Time.deltaTime;
                if (director && director.State == PursuitState.Pursuit && lostTimer > 6f)
                    director.LostSight();
            }
            else
                lostTimer = 0f;

            if (dist > detectRange)
            {
                if (director?.State == PursuitState.Pursuit)
                    Patrol(searchSpeed, d.normalized);
                else
                    Patrol(patrolSpeed);
                return;
            }

            director?.Seen();
            Chase(d.normalized, pursuitSpeed);
        }

        void Patrol(float cruiseSpeed, Vector3? overrideDir = null)
        {
            if (overrideDir.HasValue)
            {
                Chase(overrideDir.Value, cruiseSpeed);
                return;
            }

            if (patrolRoute == null || patrolRoute.Length == 0)
            {
                Chase(transform.forward, cruiseSpeed * 0.35f);
                return;
            }

            var p = patrolRoute[patrolIndex];
            if (!p)
            {
                patrolIndex = (patrolIndex + 1) % patrolRoute.Length;
                return;
            }

            var delta = p.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude < 5f)
                patrolIndex = (patrolIndex + 1) % patrolRoute.Length;
            Chase(delta.normalized, cruiseSpeed);
        }

        void Chase(Vector3 dir, float chaseSpeed)
        {
            if (dir.sqrMagnitude < 0.001f) return;
            var desired = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnRate * Time.deltaTime);
            transform.position += transform.forward * chaseSpeed * Time.deltaTime;
        }
    }
}