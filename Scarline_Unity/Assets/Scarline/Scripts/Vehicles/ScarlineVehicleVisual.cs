using UnityEngine;

namespace Scarline.Vehicles
{
    /// <summary>Alinea el mesh importado (GLB suele mirar +X) con el forward de conducción (+Z del root).</summary>
    public sealed class ScarlineVehicleVisual : MonoBehaviour
    {
        /// <summary>Spectral GLB long axis is +X; -90° Y maps it onto drive forward (+Z of root).</summary>
        public const float GltfDriveYawDegrees = -90f;

        [SerializeField] float meshYawDegrees = GltfDriveYawDegrees;
        [SerializeField] float uniformScale = 1f;
        [SerializeField] Vector3 meshOffset = new Vector3(0f, 0.02f, 0f);

        public void ApplyToChild(Transform visualRoot) =>
            AlignBody(visualRoot, uniformScale > 0.01f ? uniformScale : 1f);

        public static void AlignBody(Transform vehicleRoot, float uniformScale = 1f)
        {
            if (!vehicleRoot) return;
            var body = FindBodyTransform(vehicleRoot);
            if (!body) return;

            body.localRotation = Quaternion.Euler(0f, GltfDriveYawDegrees, 0f);
            body.localPosition = new Vector3(0f, 0.02f, 0f);
            if (uniformScale > 0.01f)
                body.localScale = Vector3.one * uniformScale;
        }

        public static Transform FindBodyTransform(Transform vehicleRoot)
        {
            var body = vehicleRoot.Find("Body");
            if (body) return body;
            foreach (Transform child in vehicleRoot)
            {
                if (child.GetComponentInChildren<Renderer>())
                    return child;
            }

            return null;
        }

        void Awake()
        {
            var body = FindBodyTransform(transform);
            if (body) ApplyToChild(body);
        }
    }
}