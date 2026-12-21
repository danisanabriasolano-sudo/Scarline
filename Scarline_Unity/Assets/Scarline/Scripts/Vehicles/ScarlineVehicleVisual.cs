using UnityEngine;

namespace Scarline.Vehicles
{
    /// <summary>Alinea el mesh Spectral (morro en -X) con el forward de conducción (+Z del root).</summary>
    public sealed class ScarlineVehicleVisual : MonoBehaviour
    {
        /// <summary>+90° Y maps visual forward (-X) onto drive forward (+Z).</summary>
        public const float GltfDriveYawDegrees = 90f;

        [SerializeField] float uniformScale = 1f;

        public void ApplyToChild(Transform visualRoot) =>
            AlignVisual(visualRoot, uniformScale > 0.01f ? uniformScale : 1f);

        public static void AlignBody(Transform vehicleRoot, float uniformScale = 1f)
        {
            if (!vehicleRoot) return;
            var body = FindBodyTransform(vehicleRoot);
            if (!body && vehicleRoot.GetComponentInChildren<Renderer>())
                body = vehicleRoot;
            AlignVisual(body, uniformScale);
        }

        public static void AlignVisual(Transform body, float uniformScale = 1f)
        {
            if (!body) return;

            body.localRotation = Quaternion.Euler(0f, ResolveYawDegrees(body), 0f);
            body.localPosition = new Vector3(0f, 0.02f, 0f);
            if (uniformScale > 0.01f)
                body.localScale = Vector3.one * uniformScale;
        }

        public static Transform FindBodyTransform(Transform vehicleRoot)
        {
            if (!vehicleRoot) return null;
            var body = vehicleRoot.Find("Body");
            if (body) return body;
            foreach (Transform child in vehicleRoot)
            {
                if (child.GetComponentInChildren<Renderer>())
                    return child;
            }

            return null;
        }

        static float ResolveYawDegrees(Transform body)
        {
            if (TryGetLocalSize(body, out var size))
            {
                if (size.x > size.z * 1.15f)
                    return GltfDriveYawDegrees;
                if (size.z > size.x * 1.15f)
                    return 0f;
            }

            return GltfDriveYawDegrees;
        }

        static bool TryGetLocalSize(Transform body, out Vector3 size)
        {
            size = Vector3.zero;
            var filters = body.GetComponentsInChildren<MeshFilter>();
            if (filters == null || filters.Length == 0)
                return false;

            var has = false;
            var bounds = new Bounds();
            foreach (var filter in filters)
            {
                if (!filter || !filter.sharedMesh) continue;
                var meshBounds = filter.sharedMesh.bounds;
                var ext = meshBounds.extents;
                var center = meshBounds.center;
                for (var ix = -1; ix <= 1; ix += 2)
                for (var iy = -1; iy <= 1; iy += 2)
                for (var iz = -1; iz <= 1; iz += 2)
                {
                    var corner = center + new Vector3(ext.x * ix, ext.y * iy, ext.z * iz);
                    var local = body.InverseTransformPoint(filter.transform.TransformPoint(corner));
                    if (!has)
                    {
                        bounds = new Bounds(local, Vector3.zero);
                        has = true;
                    }
                    else bounds.Encapsulate(local);
                }
            }

            if (!has) return false;
            size = bounds.size;
            return size.sqrMagnitude > 0.01f;
        }

        void Awake() => AlignBody(transform);

        void Start() => AlignBody(transform);
    }
}
