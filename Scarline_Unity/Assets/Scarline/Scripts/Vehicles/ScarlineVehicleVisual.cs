using UnityEngine;

namespace Scarline.Vehicles
{
    /// <summary>Alinea el mesh importado (GLB suele mirar +X) con el forward de conducción (+Z del root).</summary>
    public sealed class ScarlineVehicleVisual : MonoBehaviour
    {
        [SerializeField] float meshYawDegrees = 90f;
        [SerializeField] float uniformScale = 1f;

        public void ApplyToChild(Transform visualRoot)
        {
            if (!visualRoot) return;
            visualRoot.localRotation = Quaternion.Euler(0f, meshYawDegrees, 0f);
            visualRoot.localPosition = Vector3.zero;
            if (uniformScale > 0.01f)
                visualRoot.localScale = Vector3.one * uniformScale;
        }
    }
}