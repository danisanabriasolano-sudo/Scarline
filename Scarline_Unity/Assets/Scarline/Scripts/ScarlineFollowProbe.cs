using UnityEngine;

namespace Scarline
{
    /// <summary>Mantiene un reflection probe cerca del jugador para metal/vidrio del coche.</summary>
    public class ScarlineFollowProbe : MonoBehaviour
    {
        public Transform target;
        public Vector3 worldOffset = new Vector3(0f, 5.5f, 0f);
        public float smooth = 6f;

        void LateUpdate()
        {
            if (!target)
            {
                var player = ScarlinePlayerLocator.FindPlayerTransform();
                if (player) target = player;
            }

            if (!target) return;

            var desired = target.position + worldOffset;
            transform.position = Vector3.Lerp(transform.position, desired,
                1f - Mathf.Exp(-smooth * Time.deltaTime));
        }
    }
}