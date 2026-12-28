using UnityEngine;

namespace Scarline.Police
{
    /// <summary>Área legible donde patrulla / intercepta la policía (solo guía en editor).</summary>
    [ExecuteAlways]
    public sealed class ScarlinePolicePursuitZone : MonoBehaviour
    {
        [SerializeField] Vector3 size = new(32f, 0.1f, 18f);
        [SerializeField] Color gizmoColor = new(0.2f, 0.45f, 1f, 0.35f);

        public void Configure(Vector3 center, Vector3 extents)
        {
            transform.position = center;
            size = extents;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, Quaternion.identity, Vector3.one);
            Gizmos.DrawCube(Vector3.zero, size);
        }
    }
}