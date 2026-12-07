using System.Collections.Generic;
using UnityEngine;

namespace Scarline
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public class ScarlineTrackGenerator : MonoBehaviour
    {
        public float roadWidth = 22f;
        public float roadThickness = 0.4f;
        public int segmentsPerSpan = 24;
        public Material roadMaterial;
        public Material kerbMaterial;

        public void BuildCoastalLoop()
        {
            var points = new List<Vector3>
            {
                new(-150f, 0f, -45f), new(-70f, 0f, -45f), new(10f, 0f, -45f), new(90f, 0f, -40f),
                new(135f, 0f, -15f), new(145f, 0f, 25f), new(130f, 0f, 50f), new(90f, 0f, 56f),
                new(65f, 0f, 35f), new(30f, 0f, 25f), new(-15f, 0f, 40f), new(-65f, 0f, 65f),
                new(-115f, 0f, 50f), new(-145f, 0f, 10f)
            };
            BuildClosedTrack(points);
        }

        public void BuildClosedTrack(List<Vector3> controlPoints)
        {
            var spline = ScarlineSplineUtility.MakeClosedCatmull(controlPoints, 8);
            BuildRoadSurface(spline, 0f, roadWidth, roadMaterial);
            BuildRoadStrip(spline, -(roadWidth * 0.5f + 2.2f), 1.8f, kerbMaterial, 0.12f);
            BuildRoadStrip(spline, roadWidth * 0.5f + 2.2f, 1.8f, kerbMaterial, 0.12f);
        }

        void BuildRoadSurface(List<Vector3> spline, float lateral, float width, Material mat)
        {
            BuildRoadStrip(spline, lateral, width, mat, roadThickness, addCollider: true);
        }

        void BuildRoadStrip(List<Vector3> spline, float lateral, float width, Material mat, float thickness = 0f, bool addCollider = false)
        {
            var extrudedMesh = ScarlineSplineUtility.BuildStripMesh(
                spline, lateral, width, thickness, segmentsPerSpan);
            var goName = lateral < -0.01f ? "Kerb_L" : lateral > 0.01f ? "Kerb_R" : "Road";
            var child = new GameObject(goName);
            child.transform.SetParent(transform, false);
            var mf = child.AddComponent<MeshFilter>();
            mf.sharedMesh = extrudedMesh;
            var mr = child.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat ? mat : ScarlineMaterialFactory.FallbackRoad(null, null);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
            if (addCollider)
            {
                var mc = child.AddComponent<MeshCollider>();
                mc.sharedMesh = extrudedMesh;
            }
        }
    }

    public static class ScarlineSplineUtility
    {
        public static List<Vector3> MakeClosedCatmull(List<Vector3> pts, int subdivisions)
        {
            var result = new List<Vector3>(pts.Count * subdivisions);
            var n = pts.Count;
            for (var i = 0; i < n; i++)
            {
                var p0 = pts[(i - 1 + n) % n];
                var p1 = pts[i];
                var p2 = pts[(i + 1) % n];
                var p3 = pts[(i + 2) % n];
                for (var s = 0; s < subdivisions; s++)
                {
                    var t = s / (float)subdivisions;
                    result.Add(CatmullRom(p0, p1, p2, p3, t));
                }
            }
            return result;
        }

        static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            var t2 = t * t;
            var t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                           (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        public static Mesh BuildStripMesh(List<Vector3> spline, float lateral, float width, float thickness, int spanSeg)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var uvs = new List<Vector2>();
            var half = width * 0.5f;

            for (var i = 0; i < spline.Count; i++)
            {
                var iPrev = (i - 1 + spline.Count) % spline.Count;
                var iNext = (i + 1) % spline.Count;
                var tangent = (spline[iNext] - spline[iPrev]).normalized;
                if (tangent.sqrMagnitude < 0.0001f) tangent = Vector3.forward;
                var right = Vector3.Cross(Vector3.up, tangent).normalized;

                var center = spline[i] + right * lateral;
                var lift = Vector3.up * Mathf.Max(0.05f, thickness);
                var left = center - right * half + lift;
                var rightV = center + right * half + lift;

                var baseIdx = verts.Count;
                verts.Add(left);
                verts.Add(rightV);
                var vCoord = i * 0.35f;
                uvs.Add(new Vector2(0f, vCoord));
                uvs.Add(new Vector2(1f, vCoord));

                if (i > 0)
                {
                    tris.Add(baseIdx - 2);
                    tris.Add(baseIdx);
                    tris.Add(baseIdx - 1);
                    tris.Add(baseIdx - 1);
                    tris.Add(baseIdx);
                    tris.Add(baseIdx + 1);
                }
            }

            if (spline.Count >= 2)
            {
                var last = verts.Count - 2;
                tris.Add(last);
                tris.Add(0);
                tris.Add(last + 1);
                tris.Add(last + 1);
                tris.Add(0);
                tris.Add(1);
            }

            var mesh = new Mesh { name = "TrackStrip" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    public static class ScarlineMaterialFactory
    {
        public static Material FallbackRoad(Texture2D albedo = null, Texture2D normal = null)
        {
            var m = FallbackSurface(new Color(0.14f, 0.14f, 0.15f), 0.35f, 0.08f);
            if (albedo)
            {
                m.SetTexture("_BaseMap", albedo);
                m.SetTexture("_MainTex", albedo);
                m.SetColor("_BaseColor", Color.white);
            }

            if (normal)
            {
                m.SetTexture("_BumpMap", normal);
                m.EnableKeyword("_NORMALMAP");
            }

            return m;
        }

        public static Material FallbackSurface(Color baseColor, float smoothness, float metallic)
        {
            var shader = LitShader();
            var m = new Material(shader);
            m.SetColor("_BaseColor", baseColor);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            return m;
        }

        static Shader LitShader()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Lit");
            if (!shader) Debug.LogError("Scarline: no se encontró shader URP Lit.");
            return shader;
        }
    }
}