using UnityEngine;

namespace Scarline.AI
{
    public class ScarlinePolicePursuit : MonoBehaviour
    {
        public enum State { Patrol, Pursuit, Search, Return }
        [SerializeField] Transform target;
        [SerializeField] float detectionRadius = 85f;
        [SerializeField] float loseRadius = 145f;
        [SerializeField] float patrolSpeed = 9f;
        [SerializeField] float pursuitSpeed = 24f;
        [SerializeField] float searchSpeed = 13f;
        [SerializeField] float turnRate = 2.8f;
        [SerializeField] float catchDistance = 5f;
        [SerializeField] Transform[] patrolRoute;
        State state = State.Patrol;
        int routeIndex;
        float lostTimer;

        public State CurrentState => state;
        public void SetTarget(Transform player) => target = player;

        void Update()
        {
            if (!target) { Patrol(); return; }
            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;

            if (state == State.Patrol && distance < detectionRadius) state = State.Pursuit;
            if (state == State.Pursuit)
            {
                if (distance > loseRadius) lostTimer += Time.deltaTime;
                else lostTimer = 0f;
                if (lostTimer > 8f) { state = State.Search; lostTimer = 0f; }
                DriveTowards(target.position, pursuitSpeed);
                return;
            }
            if (state == State.Search)
            {
                if (distance < detectionRadius * .8f) state = State.Pursuit;
                else if (lostTimer > 18f) state = State.Return;
                lostTimer += Time.deltaTime;
                DriveTowards(target.position, searchSpeed);
                return;
            }
            if (state == State.Return)
            {
                Patrol();
                if (distance < detectionRadius) state = State.Pursuit;
                return;
            }
            Patrol();
        }

        void Patrol()
        {
            if (patrolRoute == null || patrolRoute.Length == 0) return;
            Transform p = patrolRoute[routeIndex];
            if (Vector3.Distance(transform.position, p.position) < 5f) routeIndex = (routeIndex + 1) % patrolRoute.Length;
            DriveTowards(patrolRoute[routeIndex].position, patrolSpeed);
        }

        void DriveTowards(Vector3 destination, float speed)
        {
            Vector3 d = destination - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < catchDistance * catchDistance) return;
            Quaternion desired = Quaternion.LookRotation(d.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnRate * Time.deltaTime);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
}
