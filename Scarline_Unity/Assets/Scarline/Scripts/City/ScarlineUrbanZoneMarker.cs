using UnityEngine;

namespace Scarline.City
{
    public enum ScarlineUrbanZoneRole
    {
        PlayerStart,
        Garage,
        Mission
    }

    /// <summary>Marcador de gameplay en la zona urbana de prueba (spawn, garaje, misión).</summary>
    public class ScarlineUrbanZoneMarker : MonoBehaviour
    {
        public ScarlineUrbanZoneRole role = ScarlineUrbanZoneRole.PlayerStart;

        [Tooltip("Dirección inicial del jugador (plano XZ).")]
        public Vector3 forward = Vector3.right;

        public Quaternion SpawnRotation =>
            Quaternion.LookRotation(forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.right, Vector3.up);

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = role switch
            {
                ScarlineUrbanZoneRole.PlayerStart => new Color(0.2f, 0.85f, 0.35f, 0.9f),
                ScarlineUrbanZoneRole.Garage => new Color(0.35f, 0.55f, 1f, 0.9f),
                _ => new Color(1f, 0.75f, 0.2f, 0.9f)
            };

            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.8f, 0.75f);
            var dir = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.right;
            Gizmos.DrawRay(transform.position + Vector3.up * 0.8f, dir * 2.2f);
        }
#endif
    }
}