using UnityEngine;

namespace Scarline.City
{
    /// <summary>Ruta sugerida para la primera vuelta (solo guía visual / gizmos).</summary>
    [ExecuteAlways]
    public sealed class ScarlineRaceRouteGuide : MonoBehaviour
    {
        [SerializeField] Transform[] waypoints;
        [SerializeField] Color lineColor = new(1f, 0.82f, 0.15f, 0.95f);

        public void SetWaypoints(Transform[] pts) => waypoints = pts;

        void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length < 2) return;
            Gizmos.color = lineColor;
            for (var i = 0; i < waypoints.Length; i++)
            {
                var a = waypoints[i];
                if (!a) continue;
                Gizmos.DrawWireSphere(a.position + Vector3.up * 0.35f, 0.65f);
                var next = waypoints[(i + 1) % waypoints.Length];
                if (next)
                    Gizmos.DrawLine(a.position + Vector3.up * 0.2f, next.position + Vector3.up * 0.2f);
            }
        }
    }
}