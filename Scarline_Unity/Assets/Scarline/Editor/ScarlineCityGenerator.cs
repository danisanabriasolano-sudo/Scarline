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
        public const string CityRootName = Scarline.ScarlineWorldNames.CityRoot;

        [MenuItem("Scarline/Build City World (Full ZIP)")]
        public static void BuildMenu() => BuildCityWorld();

        public static void BuildCityWorld()
        {
            var existing = GameObject.Find(CityRootName);
            if (existing) Object.DestroyImmediate(existing);

            var city = new GameObject(CityRootName);

            ScarlineKenneyCityImport.EnsureImported();
            var useKenneyMeshes = ScarlineKenneyCityImport.HasCityMeshes;

            ScarlineCityMaterials.EnsureAll(
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_nor_gl_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_rough_2k.jpg"));

            var ground = ScarlineCityMaterials.Ground ?? Mat(new Color(0.17f, 0.21f, 0.19f));
            var road = ScarlineCityMaterials.Road ?? Mat(new Color(0.065f, 0.07f, 0.08f));
            var walk = ScarlineCityMaterials.Walk ?? Mat(new Color(0.42f, 0.43f, 0.41f));
            var fac1 = ScarlineCityMaterials.FacadeA ?? Mat(new Color(0.36f, 0.42f, 0.48f));
            var fac2 = ScarlineCityMaterials.FacadeB ?? Mat(new Color(0.55f, 0.46f, 0.36f));
            var glass = ScarlineCityMaterials.Glass ?? Mat(new Color(0.08f, 0.18f, 0.24f));
            var green = ScarlineCityMaterials.Park ?? Mat(new Color(0.12f, 0.29f, 0.13f));
            var lane = ScarlineCityMaterials.LaneLine ?? glass;
            var windowGlow = ScarlineCityMaterials.WindowGlow ?? glass;
            var lampMat = ScarlineCityMaterials.StreetLamp ?? glass;
            ScarlineTrafficMaterials.EnsureAll();
            var trafficPalette = ScarlineTrafficMaterials.TrafficPalette;
            var trafficCabin = ScarlineTrafficMaterials.Cabin;
            var policeMat = ScarlineTrafficMaterials.Police ?? ScarlineSurfaceMaterials.Police;

            var presentation = AddCityPresentation(city.transform);

            Cube(city.transform, "City Ground", new Vector3(0f, -0.65f, 0f), new Vector3(540f, 1f, 540f), ground, true);

            for (var i = -2; i <= 2; i++)
            {
                var p = i * 90f;
                const float roadW = 14f;
                const float walkOff = 9.25f;
                Cube(city.transform, $"North South Avenue {i}", new Vector3(p, 0f, 0f), new Vector3(roadW, 0.12f, 520f), road, true);
                Cube(city.transform, $"East West Avenue {i}", new Vector3(0f, 0f, p), new Vector3(520f, 0.12f, roadW), road, true);
                AddAvenueLaneLines(city.transform, p, lane);
                if (Mathf.Abs(p) <= 90f)
                    AddRoadDashStripes(city.transform, p, lane);
                Cube(city.transform, $"NS Walk L {i}", new Vector3(p - walkOff, 0.12f, 0f), new Vector3(2.6f, 0.25f, 520f), walk, true);
                Cube(city.transform, $"NS Walk R {i}", new Vector3(p + walkOff, 0.12f, 0f), new Vector3(2.6f, 0.25f, 520f), walk, true);
                Cube(city.transform, $"EW Walk L {i}", new Vector3(0f, 0.12f, p - walkOff), new Vector3(520f, 0.25f, 2.6f), walk, true);
                Cube(city.transform, $"EW Walk R {i}", new Vector3(0f, 0.12f, p + walkOff), new Vector3(520f, 0.25f, 2.6f), walk, true);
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
                        var seed = x * 13 + z * 7 + b * 5;
                        var lot = new Vector3(cx + ox, 0f, cz + oz);
                        if (useKenneyMeshes)
                        {
                        var far = lot.sqrMagnitude > 110f * 110f;
                        var tall = far && Mathf.Abs(seed) % 6 == 0;
                        PlaceKenneyBuilding(city.transform, $"Building {x}_{z}_{b}", seed, tall, lot,
                                seed * 29 % 360);
                        }
                        else
                        {
                            var h = 14f + (Mathf.Abs(seed) % 4) * 7f;
                            var pos = lot + Vector3.up * (h * 0.5f);
                            Cube(city.transform, $"Building {x}_{z}_{b}", pos,
                                new Vector3(19f, h, 19f), b % 2 == 0 ? fac1 : fac2, true);
                            AddBuildingFacadeDetail(city.transform, pos, h, cz + oz, windowGlow, glass);
                        }
                    }
                }
            }

            if (useKenneyMeshes)
            {
                PlaceKenneyRingBlocks(city.transform);
                AddKenneyStreetProps(city.transform, useKenneyMeshes);
            }

            AddStreetLighting(city.transform, lampMat);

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
                var bodyMat = trafficPalette.Length > 0 ? trafficPalette[i % trafficPalette.Length] : trafficCabin;
                var traffic = PlaceTrafficVehicle(city.transform, $"Traffic Vehicle {i + 1}", pos, bodyMat,
                    trafficCabin, i * 47);
                var ai = traffic.AddComponent<TrafficCar>();
                ai.route = route;
                ai.speed = 8f + i % 3 * 1.6f;
            }

            var directorGo = new GameObject("Police Pursuit Director");
            directorGo.transform.SetParent(city.transform, false);
            var director = directorGo.AddComponent<PolicePursuitDirector>();
            var cop = PlaceTrafficVehicle(city.transform, "Police Interceptor", new Vector3(-28f, 0.85f, -60f),
                policeMat, trafficCabin, 99);
            var chaser = cop.AddComponent<PoliceChaser>();
            chaser.director = director;
            chaser.patrolRoute = route;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.66f, 0.82f);
            RenderSettings.ambientEquatorColor = new Color(0.36f, 0.38f, 0.4f);
            RenderSettings.ambientGroundColor = new Color(0.1f, 0.12f, 0.11f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.58f, 0.68f, 0.82f);
            RenderSettings.fogDensity = 0.0016f;

            if (ScarlineCityMaterials.Skybox) RenderSettings.skybox = ScarlineCityMaterials.Skybox;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.72f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.52f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.32f, 0.28f);
            RenderSettings.ambientIntensity = 1.12f;

            if (presentation) presentation.RenderProbe();

            ScarlineCityLookSetup.BindAndRepairCity(city);

            Debug.Log(useKenneyMeshes
                ? "Scarline: CityWorld Kenney CC0 + presentación PS5."
                : "Scarline: CityWorld presentación PS5 (greybox fallback).");
        }

        static void PlaceKenneyRingBlocks(Transform parent)
        {
            var spots = new[]
            {
                new Vector3(-220f, 0f, 220f), new Vector3(220f, 0f, 220f), new Vector3(-220f, 0f, -220f),
                new Vector3(220f, 0f, -220f), new Vector3(0f, 0f, 220f), new Vector3(0f, 0f, -220f)
            };

            for (var i = 0; i < spots.Length; i++)
            {
                var name = ScarlineKenneyCityImport.PickIndustrial(i * 17 + 3);
                PlaceKenneyMesh(parent, $"Industrial Ring {i}", spots[i], i * 55, 3.4f,
                    ScarlineKenneyCityImport.LoadIndustrial(name), ScarlineKenneyMaterials.Industrial);
            }
        }

        static void PlaceKenneyBuilding(Transform parent, string label, int seed, bool tallBlock, Vector3 groundPos,
            float yaw)
        {
            var file = ScarlineKenneyCityImport.PickCommercial(seed, tallBlock);
            var asset = ScarlineKenneyCityImport.LoadCommercial(file);
            if (!asset)
            {
                Cube(parent, label, groundPos + Vector3.up * 8f, new Vector3(14f, 16f, 14f),
                    tallBlock ? ScarlineCityMaterials.FacadeA : ScarlineCityMaterials.FacadeB, true);
                return;
            }

            var scale = tallBlock ? 3.35f : 3.05f;
            PlaceKenneyMesh(parent, label, groundPos, yaw, scale, asset, ScarlineKenneyMaterials.Commercial);
        }

        static void PlaceKenneyMesh(Transform parent, string label, Vector3 groundPos, float yaw, float scale,
            GameObject asset, Material sharedKenneyMat)
        {
            if (!asset) return;

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            inst.name = label;
            inst.transform.position = groundPos;
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scale;
            if (sharedKenneyMat)
                Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(inst, sharedKenneyMat);
            FitWorldBoxCollider(inst);
        }

        static void FitWorldBoxCollider(GameObject root)
        {
            if (root.GetComponentInChildren<Collider>()) return;

            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            var box = root.AddComponent<BoxCollider>();
            box.center = root.transform.InverseTransformPoint(bounds.center);
            var size = root.transform.InverseTransformVector(bounds.size);
            box.size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
        }

        static ReflectionProbe AddCityPresentation(Transform city)
        {
            var root = city.Find("CityPresentation");
            if (root) Object.DestroyImmediate(root.gameObject);

            var presentationRoot = new GameObject("CityPresentation");
            presentationRoot.transform.SetParent(city, false);

            var driver = presentationRoot.AddComponent<Scarline.ScarlineReflectionDriver>();

            var probeGo = new GameObject("City Reflection Probe");
            probeGo.transform.SetParent(presentationRoot.transform, false);
            probeGo.transform.position = new Vector3(0f, 42f, 0f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.size = new Vector3(520f, 140f, 520f);
            probe.resolution = 512;
            probe.hdr = true;
            probe.boxProjection = true;
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.AllFacesAtOnce;

            var probeNear = new GameObject("Player Reflection Probe");
            probeNear.transform.SetParent(presentationRoot.transform, false);
            probeNear.transform.position = new Vector3(-55f, 7f, -42f);
            var near = probeNear.AddComponent<ReflectionProbe>();
            near.size = new Vector3(96f, 42f, 96f);
            near.resolution = 256;
            near.hdr = true;
            near.boxProjection = true;
            near.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            near.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
            probeNear.AddComponent<Scarline.ScarlineFollowProbe>();

            driver.probes = new[] { probe, near };

            var sun = Object.FindAnyObjectByType<Light>();
            if (sun && sun.type == LightType.Directional)
            {
                sun.intensity = 1.2f;
                sun.color = new Color(1f, 0.94f, 0.86f);
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.86f;
                sun.shadowBias = 0.05f;
                sun.shadowNormalBias = 0.28f;
                RenderSettings.sun = sun;
            }

            return probe;
        }

        static void AddRoadDashStripes(Transform parent, float avenueCoord, Material lane)
        {
            for (var t = -280f; t <= 280f; t += 14f)
            {
                Cube(parent, $"Dash NS {avenueCoord} {t}", new Vector3(avenueCoord, 0.14f, t),
                    new Vector3(0.2f, 0.018f, 5.5f), lane, false);
                Cube(parent, $"Dash EW {avenueCoord} {t}", new Vector3(t, 0.14f, avenueCoord),
                    new Vector3(5.5f, 0.018f, 0.2f), lane, false);
            }
        }

        static void AddAvenueLaneLines(Transform parent, float avenueCoord, Material lane)
        {
            for (var t = -240f; t <= 240f; t += 24f)
            {
                Cube(parent, $"Lane NS {avenueCoord} {t}", new Vector3(avenueCoord, 0.14f, t),
                    new Vector3(0.35f, 0.02f, 7f), lane, false);
                Cube(parent, $"Lane EW {avenueCoord} {t}", new Vector3(t, 0.14f, avenueCoord),
                    new Vector3(7f, 0.02f, 0.35f), lane, false);
            }
        }

        static void AddBuildingFacadeDetail(Transform parent, Vector3 buildingCenter, float height, float blockZ,
            Material glow, Material glass)
        {
            var floors = Mathf.FloorToInt(height / 4.5f);
            for (var f = 2; f < floors; f++)
            {
                var y = f * 4.5f;
                if (buildingCenter.z < blockZ)
                {
                    Cube(parent, "WinGlow", buildingCenter + new Vector3(0f, y - height * 0.5f + 2f, 9.58f),
                        new Vector3(12f, 1.4f, 0.08f), f % 2 == 0 ? glow : glass, false);
                }
                else
                {
                    Cube(parent, "WinGlow", buildingCenter + new Vector3(9.58f, y - height * 0.5f + 2f, 0f),
                        new Vector3(0.08f, 1.4f, 12f), f % 2 == 0 ? glow : glass, false);
                }
            }

            Cube(parent, "Crown", buildingCenter + new Vector3(0f, height * 0.5f - 0.35f, 0f),
                new Vector3(15f, 0.55f, 15f), glass, false);
        }

        static void AddStreetLighting(Transform parent, Material lampMat)
        {
            var lightsRoot = new GameObject("Street Lights");
            lightsRoot.transform.SetParent(parent, false);

            var count = 0;
            foreach (var x in new[] { -180f, -90f, 0f, 90f, 180f })
            {
                foreach (var z in new[] { -120f, -40f, 40f, 120f })
                {
                    if (count++ > 22) return;
                    var basePos = new Vector3(x + 14f, 0f, z + 14f);
                    var pole = Cube(lightsRoot.transform, $"Lamp {count}", basePos + new Vector3(0f, 3.2f, 0f),
                        new Vector3(0.22f, 6.4f, 0.22f), lampMat, false);
                    pole.GetComponent<Renderer>().sharedMaterial = lampMat;
                    var head = Cube(lightsRoot.transform, $"Lamp Head {count}", basePos + new Vector3(0f, 6.6f, 0.35f),
                        new Vector3(0.55f, 0.22f, 0.9f), lampMat, false);

                    var lightGo = new GameObject($"Lamp Light {count}");
                    lightGo.transform.SetParent(lightsRoot.transform, false);
                    lightGo.transform.position = basePos + new Vector3(0f, 6.55f, 0.5f);
                    var pl = lightGo.AddComponent<Light>();
                    pl.type = LightType.Point;
                    pl.range = 28f;
                    pl.intensity = 1.35f;
                    pl.color = new Color(1f, 0.9f, 0.7f);
                    pl.shadows = LightShadows.Soft;
                }
            }
        }

        public static void WireCityGameplay(GameObject playerCar) =>
            ScarlineCityGameplayWire.Wire(playerCar);

        static GameObject PlaceTrafficVehicle(Transform parent, string name, Vector3 pos, Material bodyMat,
            Material cabinMat, int seed)
        {
            var hero = ScarlineAssetImport.LoadHeroPrefab();
            if (hero)
            {
                var root = new GameObject(name);
                root.transform.SetParent(parent, false);
                root.transform.position = pos;
                root.transform.rotation = Quaternion.Euler(0f, (seed * 37) % 360, 0f);

                var body = (GameObject)PrefabUtility.InstantiatePrefab(hero, root.transform);
                body.name = "Body";
                var s = 0.86f + (seed % 5) * 0.02f;
                Scarline.Vehicles.ScarlineVehicleVisual.AlignBody(root.transform, s);

                Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root, bodyMat, cabinMat);
                RemoveTrafficPhysics(body);
                return root;
            }

            return PlaceholderCar(parent, name, pos, bodyMat, cabinMat);
        }

        static void RemoveTrafficPhysics(GameObject body)
        {
            foreach (var rb in body.GetComponentsInChildren<Rigidbody>(true))
                Object.DestroyImmediate(rb);
            foreach (var col in body.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);
        }

        static void AddKenneyStreetProps(Transform city, bool enabled)
        {
            if (!enabled) return;

            var root = new GameObject("Street Props");
            root.transform.SetParent(city, false);
            var props = new[]
            {
                "detail-awning", "detail-parasol-a", "detail-overhang", "detail-awning-wide", "detail-parasol-b"
            };

            var i = 0;
            foreach (var x in new[] { -135f, -45f, 45f, 135f })
            {
                foreach (var z in new[] { -95f, -5f, 85f })
                {
                    var file = props[i % props.Length];
                    var asset = ScarlineKenneyCityImport.LoadCommercial(file);
                    if (asset)
                    {
                        PlaceKenneyMesh(root.transform, $"Prop {i}", new Vector3(x + 10f, 0f, z + 10f),
                            i * 23, 2.4f, asset, ScarlineKenneyMaterials.Commercial);
                    }

                    i++;
                }
            }
        }

        static GameObject PlaceholderCar(Transform parent, string name, Vector3 pos, Material bodyMat, Material cabinMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;

            var body = PrimitiveCube("Body", bodyMat, true);
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            body.transform.localScale = new Vector3(2.1f, 0.75f, 4.2f);

            var cabin = PrimitiveCube("Cabin", cabinMat ?? bodyMat, false);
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