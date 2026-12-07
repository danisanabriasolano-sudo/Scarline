#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Scarline.Police;
using Scarline.Traffic;
namespace Scarline.Editor
{
    /// <summary>Ciudad greybox del ZIP Scarline_Full_Unity6 (calles, edificios, anillo vial).</summary>
    public static class ScarlineCityGenerator
    {
        public const string CityRootName = "CityWorld";

        [MenuItem("Scarline/Build City World (Full ZIP)")]
        public static void BuildMenu() => BuildCityWorld();

        public static void BuildCityWorld()
        {
            var existing = GameObject.Find(CityRootName);
            if (existing) Object.DestroyImmediate(existing);

            var city = new GameObject(CityRootName);

            var ground = Mat(new Color(0.17f, 0.21f, 0.19f));
            var road = Mat(new Color(0.065f, 0.07f, 0.08f));
            var walk = Mat(new Color(0.42f, 0.43f, 0.41f));
            var fac1 = Mat(new Color(0.36f, 0.42f, 0.48f));
            var fac2 = Mat(new Color(0.55f, 0.46f, 0.36f));
            var glass = Mat(new Color(0.08f, 0.18f, 0.24f));
            var green = Mat(new Color(0.12f, 0.29f, 0.13f));
            var blue = Mat(new Color(0.08f, 0.27f, 0.75f));
            var policeMat = Mat(new Color(0.035f, 0.055f, 0.09f));

            Cube(city.transform, "City Ground", new Vector3(0f, -0.65f, 0f), new Vector3(540f, 1f, 540f), ground, true);

            for (var i = -2; i <= 2; i++)
            {
                var p = i * 90f;
                Cube(city.transform, $"North South Avenue {i}", new Vector3(p, 0f, 0f), new Vector3(18f, 0.12f, 520f), road, true);
                Cube(city.transform, $"East West Avenue {i}", new Vector3(0f, 0f, p), new Vector3(520f, 0.12f, 18f), road, true);
                Cube(city.transform, $"NS Walk L {i}", new Vector3(p - 11f, 0.12f, 0f), new Vector3(3f, 0.25f, 520f), walk, true);
                Cube(city.transform, $"NS Walk R {i}", new Vector3(p + 11f, 0.12f, 0f), new Vector3(3f, 0.25f, 520f), walk, true);
                Cube(city.transform, $"EW Walk L {i}", new Vector3(0f, 0.12f, p - 11f), new Vector3(520f, 0.25f, 3f), walk, true);
                Cube(city.transform, $"EW Walk R {i}", new Vector3(0f, 0.12f, p + 11f), new Vector3(520f, 0.25f, 3f), walk, true);
            }

            for (var x = -2; x < 2; x++)
            {
                for (var z = -2; z < 2; z++)
                {
                    var cx = (x + 0.5f) * 90f;
                    var cz = (z + 0.5f) * 90f;
                    Cube(city.transform, $"Park {x}_{z}", new Vector3(cx, 0.18f, cz), new Vector3(27f, 0.25f, 27f), green, true);

                    for (var b = 0; b < 4; b++)
                    {
                        var ox = (b % 2 == 0 ? -1f : 1f) * 23f;
                        var oz = (b < 2 ? -1f : 1f) * 23f;
                        var h = 14f + (Mathf.Abs(x * 13 + z * 7 + b * 5) % 4) * 7f;
                        Cube(city.transform, $"Building {x}_{z}_{b}", new Vector3(cx + ox, h / 2f, cz + oz),
                            new Vector3(19f, h, 19f), b % 2 == 0 ? fac1 : fac2, true);
                        Cube(city.transform, $"Window {x}_{z}_{b}", new Vector3(cx + ox, h * 0.62f, cz + oz + 9.56f),
                            new Vector3(14f, 2f, 0.12f), glass, false);
                    }
                }
            }

            Cube(city.transform, "Ring Highway North", new Vector3(0f, 0.1f, 250f), new Vector3(540f, 0.2f, 24f), road, true);
            Cube(city.transform, "Ring Highway South", new Vector3(0f, 0.1f, -250f), new Vector3(540f, 0.2f, 24f), road, true);
            Cube(city.transform, "Ring Highway East", new Vector3(250f, 0.1f, 0f), new Vector3(24f, 0.2f, 540f), road, true);
            Cube(city.transform, "Ring Highway West", new Vector3(-250f, 0.1f, 0f), new Vector3(24f, 0.2f, 540f), road, true);

            var routeParent = new GameObject("TrafficRoute");
            routeParent.transform.SetParent(city.transform, false);
            var route = new Transform[8];
            var pts = new[]
            {
                new Vector3(-175f, 0.8f, -42f), new Vector3(-55f, 0.8f, -42f), new Vector3(55f, 0.8f, -42f),
                new Vector3(175f, 0.8f, -42f), new Vector3(175f, 0.8f, 42f), new Vector3(55f, 0.8f, 42f),
                new Vector3(-55f, 0.8f, 42f), new Vector3(-175f, 0.8f, 42f)
            };

            for (var i = 0; i < 8; i++)
            {
                var w = new GameObject($"Traffic Route Node {i}");
                w.transform.SetParent(routeParent.transform, false);
                w.transform.position = pts[i];
                route[i] = w.transform;
            }

            for (var i = 0; i < 8; i++)
            {
                var pos = pts[i * 2 % 8] + new Vector3(0f, 0f, i % 2 == 0 ? 3f : -3f);
                var traffic = PlaceholderCar(city.transform, $"Traffic Vehicle {i + 1}", pos, blue);
                var ai = traffic.AddComponent<TrafficCar>();
                ai.route = route;
                ai.speed = 8f + i % 3 * 1.6f;
            }

            var directorGo = new GameObject("Police Pursuit Director");
            directorGo.transform.SetParent(city.transform, false);
            var director = directorGo.AddComponent<PolicePursuitDirector>();
            var cop = PlaceholderCar(city.transform, "Police Interceptor", new Vector3(-28f, 1f, -60f), policeMat);
            var chaser = cop.AddComponent<PoliceChaser>();
            chaser.director = director;

            RenderSettings.ambientSkyColor = new Color(0.52f, 0.56f, 0.62f);
            RenderSettings.ambientEquatorColor = new Color(0.38f, 0.4f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.15f, 0.16f, 0.14f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.62f, 0.69f, 0.75f);
            RenderSettings.fogDensity = 0.0015f;

            Debug.Log("Scarline: CityWorld generado (edificios + tráfico del ZIP Full).");
        }

        public static void WireCityGameplay(GameObject playerCar) =>
            ScarlineCityGameplayWire.Wire(playerCar);

        static GameObject PlaceholderCar(Transform parent, string name, Vector3 pos, Material bodyMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;

            var body = PrimitiveCube("Body", bodyMat, true);
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            body.transform.localScale = new Vector3(2.1f, 0.75f, 4.2f);

            var cabin = PrimitiveCube("Cabin", Mat(new Color(0.08f, 0.14f, 0.18f)), false);
            cabin.transform.SetParent(root.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 1.12f, -0.15f);
            cabin.transform.localScale = new Vector3(1.55f, 0.65f, 1.9f);
            return root;
        }

        static GameObject PrimitiveCube(string n, Material m, bool collider)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static GameObject Cube(Transform parent, string n, Vector3 p, Vector3 s, Material m, bool collider)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n;
            g.transform.SetParent(parent, false);
            g.transform.position = p;
            g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static Material Mat(Color c)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(sh);
            m.SetColor("_BaseColor", c);
            m.color = c;
            return m;
        }
    }
}
#endif