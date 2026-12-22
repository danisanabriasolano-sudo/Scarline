using UnityEngine;

namespace Scarline.World
{
    /// <summary>Carretera procedural infinita estilo Slow Roads (setupsai): colinas suaves + asfalto limpio.</summary>
    public class ScarlineEndlessHighway : MonoBehaviour
    {
        [SerializeField] float chunkLength = 140f;
        [SerializeField] float roadWidth = 16f;
        [SerializeField] int activeChunks = 10;
        [SerializeField] float viewWidth = 220f;
        [SerializeField] Material roadMaterial;
        [SerializeField] Material grassMaterial;
        [SerializeField] Material laneMaterial;
        [SerializeField] Transform followTarget;

        int nextChunkIndex;
        readonly System.Collections.Generic.List<GameObject> chunks = new();

        void Start()
        {
            if (!followTarget)
                followTarget = ScarlinePlayerLocator.FindPlayerTransform();

            for (var i = -2; i < activeChunks; i++)
                SpawnChunk(i);
        }

        void Update()
        {
            if (!followTarget) return;

            var z = followTarget.position.z;
            var lead = (nextChunkIndex - activeChunks + 2) * chunkLength;
            while (z > lead - chunkLength * 2f)
            {
                SpawnChunk(nextChunkIndex);
                nextChunkIndex++;
                lead = (nextChunkIndex - activeChunks + 2) * chunkLength;
            }

            while (chunks.Count > 0)
            {
                var first = chunks[0];
                if (!first) { chunks.RemoveAt(0); continue; }
                if (first.transform.position.z + chunkLength > z - chunkLength * 3f)
                    break;
                chunks.RemoveAt(0);
                Destroy(first);
            }
        }

        void SpawnChunk(int index)
        {
            var root = new GameObject($"HighwayChunk_{index}");
            root.transform.SetParent(transform, false);
            root.transform.position = new Vector3(0f, 0f, index * chunkLength);
            chunks.Add(root);

            var seed = index * 0.37f;
            CreateTerrainTile(root.transform, seed);
            CreateRoad(root.transform);
            CreateLaneDashes(root.transform, index);
        }

        void CreateTerrainTile(Transform parent, float seed)
        {
            const int res = 24;
            var mesh = new Mesh { name = "Hills" };
            var verts = new Vector3[(res + 1) * (res + 1)];
            var tris = new int[res * res * 6];
            var uvs = new Vector2[verts.Length];

            var half = viewWidth * 0.5f;
            var tri = 0;
            for (var z = 0; z <= res; z++)
            {
                for (var x = 0; x <= res; x++)
                {
                    var i = z * (res + 1) + x;
                    var px = Mathf.Lerp(-half, half, x / (float)res);
                    var pz = Mathf.Lerp(0f, chunkLength, z / (float)res);
                    var h = SampleHeight(px + seed * 40f, pz + parent.position.z);
                    verts[i] = new Vector3(px, h, pz);
                    uvs[i] = new Vector2(px * 0.02f, pz * 0.02f);
                }
            }

            for (var z = 0; z < res; z++)
            {
                for (var x = 0; x < res; x++)
                {
                    var a = z * (res + 1) + x;
                    tris[tri++] = a;
                    tris[tri++] = a + res + 1;
                    tris[tri++] = a + 1;
                    tris[tri++] = a + 1;
                    tris[tri++] = a + res + 1;
                    tris[tri++] = a + res + 2;
                }
            }

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.uv = uvs;
            mesh.RecalculateNormals();

            var go = new GameObject("Terrain");
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = grassMaterial;
        }

        public static float SampleTerrainHeight(float x, float z) => SampleHeight(x, z);

        static float SampleHeight(float x, float z)
        {
            var n1 = Mathf.PerlinNoise(x * 0.006f, z * 0.006f);
            var n2 = Mathf.PerlinNoise(x * 0.018f + 12f, z * 0.018f) * 0.35f;
            var roadFlat = Mathf.Abs(x) < 9f ? 0.25f : 1f;
            return (n1 * 14f + n2 * 6f - 4f) * roadFlat;
        }

        void CreateRoad(Transform parent)
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.SetParent(parent, false);
            road.transform.localPosition = new Vector3(0f, 0.08f, chunkLength * 0.5f);
            road.transform.localScale = new Vector3(roadWidth, 0.16f, chunkLength);
            road.GetComponent<Renderer>().sharedMaterial = roadMaterial;
        }

        void CreateLaneDashes(Transform parent, int index)
        {
            if (!laneMaterial) return;
            for (var z = 6f; z < chunkLength; z += 16f)
            {
                var dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dash.name = "Dash";
                dash.transform.SetParent(parent, false);
                dash.transform.localPosition = new Vector3(0f, 0.16f, z);
                dash.transform.localScale = new Vector3(0.25f, 0.02f, 5f);
                dash.GetComponent<Renderer>().sharedMaterial = laneMaterial;
                Object.Destroy(dash.GetComponent<Collider>());
            }
        }

        public void Configure(Material road, Material grass, Material lane)
        {
            roadMaterial = road;
            grassMaterial = grass;
            laneMaterial = lane;
        }
    }
}