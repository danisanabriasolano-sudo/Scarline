#if UNITY_EDITOR
using System.Collections.Generic;
using Scarline;
using Scarline.City;
using Scarline.Police;
using Scarline.Traffic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    /// <summary>Zona urbana pequeña y legible (~110 m) para MainRace, sin descargar assets.</summary>
    public static class ScarlineUrbanTestZoneGenerator
    {
        const float MainRoadWidth = 12f;
        const float SideRoadWidth = 9f;
        const float MainLengthHalf = 52f;
        const float SideLengthHalf = 40f;
        const float MainCoordZ = 0f;
        const float SideRoadA = -22f;
        const float SideRoadB = 22f;
        const float WalkOffset = 7.75f;
        const float WalkWidth = 2.4f;

        [MenuItem("Scarline/Build Urban Test Zone (Small)")]
        public static void BuildMenu() => BuildUrbanTestZone();

        public static GameObject BuildUrbanTestZone()
        {
            ScarlineUrbanTestZonePrefabFactory.EnsureAll();

            DestroyAllRootsNamed(ScarlineWorldNames.CityRoot);
            DestroyAllRootsNamed(ScarlineWorldNames.RaceRoot);
            DestroyDuplicatePlayerCars();

            ScarlineCityMaterials.EnsureAll(
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_diff_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_nor_gl_2k.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ExternalAssets/Textures/clean_asphalt_rough_2k.jpg"));

            var ground = ScarlineCityMaterials.Ground;
            var road = ScarlineCityMaterials.Road;
            var walk = ScarlineCityMaterials.Walk;
            var lane = ScarlineCityMaterials.LaneLine;
            var green = ScarlineCityMaterials.Park;
            var kerb = ScarlineCityMaterials.FacadeB;

            var city = new GameObject(ScarlineWorldNames.CityRoot);

            Cube(city.transform, "City Ground", new Vector3(0f, -0.55f, 0f), new Vector3(118f, 1f, 118f), ground, true);

            BuildMainRoad(city.transform, road, walk, lane, kerb);
            BuildSecondaryRoad(city.transform, SideRoadA, road, walk, lane, kerb, "A");
            BuildSecondaryRoad(city.transform, SideRoadB, road, walk, lane, kerb, "B");
            BuildIntersection(city.transform, road, lane, walk);

            PlaceGreenZones(city.transform, green, kerb);
            PlaceKenneyRoadKit(city.transform);
            PlaceBuildings(city.transform);
            PlaceStreetProps(city.transform, lane);
            PlaceNatureTrees(city.transform);
            PlaceBarriers(city.transform);
            AddMarkers(city.transform);
            AddPresentation(city.transform);

            ScarlineTrafficMaterials.EnsureAll();
            var route = AddShortTrafficLoop(city.transform);
            AddLightTraffic(city.transform, route);

            ApplyDayPresentation();
            ScarlineCityLookSetup.BindAndRepairCity(city);

            FrameScene();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Scarline: zona urbana de prueba generada (carretera + cruce + marcadores).");
            return city;
        }

        public static GameObject EnsurePlayerCar(ScarlineRaceBootstrap boot)
        {
            var existing = GameObject.Find("PlayerCar");
            if (existing) return existing;

            ScarlineUrbanZoneMarker playerStart = null;
            foreach (var m in Object.FindObjectsByType<ScarlineUrbanZoneMarker>(FindObjectsSortMode.None))
            {
                if (m.role == ScarlineUrbanZoneRole.PlayerStart)
                    playerStart = m;
            }

            var pos = playerStart ? playerStart.transform.position : new Vector3(-42f, 0.9f, 0f);
            var fwd = playerStart ? playerStart.forward : Vector3.right;
            return ScarlineRaceWorldBuilder.SpawnPlayerCarAt(boot, pos, fwd, null);
        }

        static void BuildMainRoad(Transform parent, Material road, Material walk, Material lane, Material kerb)
        {
            var halfW = MainRoadWidth * 0.5f;
            Cube(parent, "Main Road", new Vector3(0f, 0.08f, MainCoordZ),
                new Vector3(MainLengthHalf * 2f, 0.16f, MainRoadWidth), road, true);

            Cube(parent, "Main Walk North", new Vector3(0f, 0.14f, MainCoordZ + WalkOffset),
                new Vector3(MainLengthHalf * 2f, 0.22f, WalkWidth), walk, true);
            Cube(parent, "Main Walk South", new Vector3(0f, 0.14f, MainCoordZ - WalkOffset),
                new Vector3(MainLengthHalf * 2f, 0.22f, WalkWidth), walk, true);

            for (var x = -MainLengthHalf + 6f; x <= MainLengthHalf - 6f; x += 10f)
            {
                Cube(parent, $"Main Dash {x}", new Vector3(x, 0.15f, MainCoordZ),
                    new Vector3(4.8f, 0.02f, 0.22f), lane, false);
            }

            for (var x = -MainLengthHalf; x <= MainLengthHalf; x += 18f)
            {
                Cube(parent, $"Kerb Main N {x}", new Vector3(x, 0.12f, MainCoordZ + halfW + 0.35f),
                    new Vector3(2.6f, 0.18f, 0.35f), kerb, true);
                Cube(parent, $"Kerb Main S {x}", new Vector3(x, 0.12f, MainCoordZ - halfW - 0.35f),
                    new Vector3(2.6f, 0.18f, 0.35f), kerb, true);
            }
        }

        static void BuildSecondaryRoad(Transform parent, float xCoord, Material road, Material walk, Material lane,
            Material kerb, string label)
        {
            Cube(parent, $"Side Road {label}", new Vector3(xCoord, 0.08f, 0f),
                new Vector3(SideRoadWidth, 0.16f, SideLengthHalf * 2f), road, true);

            Cube(parent, $"Side Walk E {label}", new Vector3(xCoord + WalkOffset, 0.14f, 0f),
                new Vector3(WalkWidth, 0.22f, SideLengthHalf * 2f), walk, true);
            Cube(parent, $"Side Walk W {label}", new Vector3(xCoord - WalkOffset, 0.14f, 0f),
                new Vector3(WalkWidth, 0.22f, SideLengthHalf * 2f), walk, true);

            for (var z = -SideLengthHalf + 5f; z <= SideLengthHalf - 5f; z += 9f)
            {
                Cube(parent, $"Side Dash {label} {z}", new Vector3(xCoord, 0.15f, z),
                    new Vector3(0.2f, 0.02f, 4.2f), lane, false);
            }

            var half = SideRoadWidth * 0.5f;
            for (var z = -SideLengthHalf; z <= SideLengthHalf; z += 16f)
            {
                Cube(parent, $"Kerb {label} N {z}", new Vector3(xCoord + half + 0.35f, 0.12f, z),
                    new Vector3(0.35f, 0.18f, 2.4f), kerb, true);
                Cube(parent, $"Kerb {label} S {z}", new Vector3(xCoord - half - 0.35f, 0.12f, z),
                    new Vector3(0.35f, 0.18f, 2.4f), kerb, true);
            }
        }

        static void BuildIntersection(Transform parent, Material road, Material lane, Material walk)
        {
            foreach (var x in new[] { SideRoadA, 0f, SideRoadB })
            {
                if (Mathf.Abs(x - SideRoadA) < 0.1f || Mathf.Abs(x - SideRoadB) < 0.1f)
                {
                    Cube(parent, $"Intersection Pad {x}", new Vector3(x, 0.09f, MainCoordZ),
                        new Vector3(SideRoadWidth + 1.2f, 0.17f, MainRoadWidth + 1.2f), road, true);
                    AddCrosswalk(parent, new Vector3(x, 0.16f, MainCoordZ), walk, alongX: true);
                }
            }

            AddCrosswalk(parent, new Vector3(0f, 0.16f, 0f), walk, alongX: false);
            Cube(parent, "Center Stop Line", new Vector3(-2f, 0.16f, MainCoordZ + 4.5f),
                new Vector3(3f, 0.02f, 0.35f), lane, false);
        }

        static void AddCrosswalk(Transform parent, Vector3 center, Material walk, bool alongX)
        {
            for (var i = -3; i <= 3; i++)
            {
                var offset = i * 0.75f;
                var p = alongX
                    ? center + new Vector3(offset, 0f, 0f)
                    : center + new Vector3(0f, 0f, offset);
                var scale = alongX ? new Vector3(0.45f, 0.02f, 5.5f) : new Vector3(5.5f, 0.02f, 0.45f);
                Cube(parent, $"Crosswalk {center.x}_{center.z}_{i}", p, scale, walk, false);
            }
        }

        static void PlaceGreenZones(Transform parent, Material green, Material kerb)
        {
            var greensRoot = new GameObject("Green Zones");
            greensRoot.transform.SetParent(parent, false);

            var plots = new[]
            {
                new Vector3(0f, 0f, 28f),
                new Vector3(0f, 0f, -28f)
            };

            foreach (var plot in plots)
            {
                PlacePrefab(greensRoot.transform, ScarlineUrbanTestZonePrefabFactory.GreenZonePrefab, plot,
                    Quaternion.identity, $"Green {plot.z}");
                foreach (var side in new[] { -6.8f, 6.8f })
                {
                    Cube(greensRoot.transform, $"Green Kerb {plot.z}_{side}",
                        plot + new Vector3(0f, 0.1f, side), new Vector3(12.4f, 0.2f, 0.35f), kerb, true);
                }
            }
        }

        static void PlaceBuildings(Transform parent)
        {
            var root = new GameObject("Buildings");
            root.transform.SetParent(parent, false);

            var lots = new[]
            {
                new Vector3(-44f, 0f, 34f), new Vector3(44f, 0f, 34f),
                new Vector3(-44f, 0f, -34f), new Vector3(44f, 0f, -34f),
                new Vector3(-44f, 0f, 0f), new Vector3(44f, 0f, 0f),
                new Vector3(0f, 0f, 44f), new Vector3(0f, 0f, -44f)
            };

            var useKenney = ScarlineKenneyCityImport.HasCityMeshes;
            for (var i = 0; i < lots.Length; i++)
            {
                var lot = lots[i];
                if (useKenney)
                {
                    var file = ScarlineKenneyCityImport.PickCommercial(i * 11, i % 5 == 0);
                    var asset = ScarlineKenneyCityImport.LoadCommercial(file);
                    if (asset)
                    {
                        PlaceKenney(root.transform, $"Building Kenney {i}", lot, i * 41f, 2.85f, asset);
                        continue;
                    }
                }

                var prefabPath = i % 2 == 0
                    ? ScarlineUrbanTestZonePrefabFactory.BuildingPrefab
                    : ScarlineUrbanTestZonePrefabFactory.PrefabFolder + "/UrbanPlaceholder_Building_B.prefab";
                PlacePrefab(root.transform, prefabPath, lot, Quaternion.Euler(0f, (i * 37) % 360, 0f),
                    $"Building Placeholder {i}");
            }
        }

        static void PlaceKenneyRoadKit(Transform parent)
        {
            var root = new GameObject("Kenney Road Modules");
            root.transform.SetParent(parent, false);
            var cross = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-crossroad.glb");
            if (cross)
            {
                PlaceKenneyRoad(root.transform, "Road Crossroad", Vector3.zero, 0f, 2.05f, cross);
                PlaceKenneyRoad(root.transform, "Road Straight W",
                    new Vector3(-12f, 0f, 0f), 90f, 2.05f,
                    ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-straight.glb"));
                PlaceKenneyRoad(root.transform, "Road Straight E",
                    new Vector3(12f, 0f, 0f), -90f, 2.05f,
                    ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-straight.glb"));
            }
        }

        static void PlaceKenneyRoad(Transform parent, string label, Vector3 pos, float yaw, float scale,
            GameObject asset)
        {
            if (!asset) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            inst.name = label;
            inst.transform.position = pos + Vector3.up * 0.02f;
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scale;
            if (ScarlineKenneyMaterials.Commercial)
                Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(inst, ScarlineKenneyMaterials.Commercial);
        }

        static void PlaceNatureTrees(Transform parent)
        {
            var treeAsset = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.NatureRoot}/tree_default.glb");
            if (!treeAsset) return;

            var root = new GameObject("Kenney Vegetation");
            root.transform.SetParent(parent, false);
            var spots = new[]
            {
                new Vector3(-8f, 0f, 28f), new Vector3(8f, 0f, 28f),
                new Vector3(-8f, 0f, -28f), new Vector3(8f, 0f, -28f),
                new Vector3(0f, 0f, 34f), new Vector3(-30f, 0f, 18f)
            };

            for (var i = 0; i < spots.Length; i++)
            {
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(treeAsset, root.transform);
                inst.name = $"Tree {i}";
                inst.transform.position = spots[i];
                inst.transform.localScale = Vector3.one * (1.6f + (i % 3) * 0.15f);
                inst.transform.rotation = Quaternion.Euler(0f, i * 29f, 0f);
                if (ScarlineKenneyMaterials.Commercial)
                    Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(inst, ScarlineKenneyMaterials.Commercial);
            }
        }

        static void PlaceStreetProps(Transform parent, Material lane)
        {
            var lamps = new GameObject("Street Lights");
            lamps.transform.SetParent(parent, false);
            var signs = new GameObject("Traffic Signs");
            signs.transform.SetParent(parent, false);

            if (ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/light-curved.glb") is { } lampPrefab)
            {
                foreach (var p in new[] { new Vector3(-20f, 0f, 9f), new Vector3(20f, 0f, -9f), new Vector3(-20f, 0f, -9f) })
                    PlaceKenneyRoad(lamps.transform, "Kenney Lamp", p, 0f, 2.1f, lampPrefab);
            }

            if (ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-sign-stop.glb") is { } stopSign)
                PlaceKenneyRoad(signs.transform, "Stop Sign Kenney", new Vector3(0f, 0f, 11f), 180f, 2.2f, stopSign);

            var lampSpots = new List<Vector3>();
            for (var x = -42f; x <= 42f; x += 14f)
            {
                lampSpots.Add(new Vector3(x, 0f, MainCoordZ + WalkOffset + 1.6f));
                lampSpots.Add(new Vector3(x, 0f, MainCoordZ - WalkOffset - 1.6f));
            }

            foreach (var x in new[] { SideRoadA, SideRoadB })
            {
                for (var z = -32f; z <= 32f; z += 16f)
                {
                    lampSpots.Add(new Vector3(x + WalkOffset + 1.5f, 0f, z));
                    lampSpots.Add(new Vector3(x - WalkOffset - 1.5f, 0f, z));
                }
            }

            for (var i = 0; i < lampSpots.Count; i++)
                PlacePrefab(lamps.transform, ScarlineUrbanTestZonePrefabFactory.StreetLampPrefab, lampSpots[i],
                    Quaternion.identity, $"Lamp {i}");

            var signSpots = new[]
            {
                new Vector3(-18f, 0f, MainCoordZ + 9f), new Vector3(18f, 0f, MainCoordZ - 9f),
                new Vector3(SideRoadA - 10f, 0f, 24f), new Vector3(SideRoadB + 10f, 0f, -24f)
            };
            for (var i = 0; i < signSpots.Length; i++)
            {
                PlacePrefab(signs.transform, ScarlineUrbanTestZonePrefabFactory.TrafficSignPrefab, signSpots[i],
                    Quaternion.Euler(0f, i * 45f, 0f), $"Sign {i}");
            }

            PlacePrefab(parent, ScarlineUrbanTestZonePrefabFactory.TrafficSignPrefab,
                new Vector3(0f, 0f, MainCoordZ + 11f), Quaternion.identity, "Sign Main Stop");
            Cube(parent, "Stop Stripe", new Vector3(0f, 0.16f, MainCoordZ + 10f), new Vector3(1.2f, 0.02f, 0.9f),
                lane, false);
        }

        static void PlaceBarriers(Transform parent)
        {
            var root = new GameObject("Urban Barriers");
            root.transform.SetParent(parent, false);
            var spots = new[]
            {
                new Vector3(-6f, 0f, 22f), new Vector3(6f, 0f, 22f),
                new Vector3(-6f, 0f, -22f), new Vector3(6f, 0f, -22f),
                new Vector3(SideRoadA, 0f, 30f), new Vector3(SideRoadB, 0f, -30f)
            };

            for (var i = 0; i < spots.Length; i++)
            {
                PlacePrefab(root.transform, ScarlineUrbanTestZonePrefabFactory.BarrierPrefab, spots[i],
                    Quaternion.Euler(0f, i * 30f, 0f), $"Barrier {i}");
            }
        }

        static void AddMarkers(Transform parent)
        {
            var root = new GameObject("Zone Markers");
            root.transform.SetParent(parent, false);

            PlacePrefab(root.transform, ScarlineUrbanTestZonePrefabFactory.PlayerStartPrefab,
                new Vector3(-42f, 0.05f, MainCoordZ), Quaternion.identity, "Player Start");
            PlacePrefab(root.transform, ScarlineUrbanTestZonePrefabFactory.GaragePrefab,
                new Vector3(46f, 0f, -30f), Quaternion.Euler(0f, -20f, 0f), "Garage Point");
            PlacePrefab(root.transform, ScarlineUrbanTestZonePrefabFactory.MissionPrefab,
                new Vector3(36f, 0.05f, 34f), Quaternion.Euler(0f, -35f, 0f), "Mission Point");
        }

        static Transform[] AddShortTrafficLoop(Transform parent)
        {
            var routeParent = new GameObject("TrafficRoute");
            routeParent.transform.SetParent(parent, false);
            var pts = new[]
            {
                new Vector3(-38f, 0.75f, 2.5f), new Vector3(-8f, 0.75f, 2.5f),
                new Vector3(20f, 0.75f, 2.5f), new Vector3(40f, 0.75f, -2.5f)
            };

            var route = new Transform[pts.Length];
            for (var i = 0; i < pts.Length; i++)
            {
                var w = new GameObject($"Traffic Route Node {i}");
                w.transform.SetParent(routeParent.transform, false);
                w.transform.position = pts[i];
                route[i] = w.transform;
            }

            return route;
        }

        static void AddLightTraffic(Transform parent, Transform[] route)
        {
            if (route == null || route.Length < 2) return;

            ScarlineTrafficMaterials.EnsureAll();
            var body = ScarlineTrafficMaterials.TrafficPalette.Length > 0
                ? ScarlineTrafficMaterials.TrafficPalette[0]
                : ScarlineTrafficMaterials.Cabin;
            var cabin = ScarlineTrafficMaterials.Cabin;

            for (var i = 0; i < 2; i++)
            {
                var pos = route[i].position + Vector3.up * 0.05f;
                var carGo = ScarlineKenneyVehicleImport.InstantiateTraffic(parent, $"Traffic Vehicle {i + 1}", pos,
                    body, cabin, i * 53, i * 40f + 90f);
                if (!carGo)
                {
                    ScarlineCityGeneratorPlaceholders.PlaceTrafficCar(parent, $"Traffic Vehicle {i + 1}", pos, body,
                        cabin, i * 53, route, 7.5f + i);
                    continue;
                }

                var ai = carGo.AddComponent<TrafficCar>();
                ai.route = route;
                ai.speed = 7.5f + i;
            }

            var directorGo = new GameObject("Police Pursuit Director");
            directorGo.transform.SetParent(parent, false);
            var director = directorGo.AddComponent<PolicePursuitDirector>();
            var policeMat = ScarlineTrafficMaterials.Police ?? ScarlineSurfaceMaterials.Police;
            var cop = ScarlineKenneyVehicleImport.InstantiatePolice(parent, "Police Interceptor",
                new Vector3(30f, 0.85f, -12f), policeMat, cabin, 180f)
                ?? ScarlineCityGeneratorPlaceholders.PlaceTrafficCar(parent, "Police Interceptor",
                    new Vector3(30f, 0.85f, -12f), policeMat, cabin, 99, route, 0f);
            if (cop)
            {
                var chaser = cop.GetComponent<PoliceChaser>() ?? cop.AddComponent<PoliceChaser>();
                chaser.director = director;
                chaser.patrolRoute = route;
            }
        }

        static void PlaceKenney(Transform parent, string label, Vector3 groundPos, float yaw, float scale,
            GameObject asset)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            inst.name = label;
            inst.transform.position = groundPos;
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scale;
            var mat = ScarlineKenneyMaterials.Commercial;
            if (mat) Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(inst, mat);
        }

        static GameObject PlacePrefab(Transform parent, string path, Vector3 pos, Quaternion rot, string instanceName)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab)
            {
                Debug.LogWarning("Scarline: falta prefab " + path);
                return null;
            }

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = instanceName;
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }

        static void AddPresentation(Transform city)
        {
            var presentationRoot = new GameObject("CityPresentation");
            presentationRoot.transform.SetParent(city, false);
            var driver = presentationRoot.AddComponent<Scarline.ScarlineReflectionDriver>();

            var probeGo = new GameObject("City Reflection Probe");
            probeGo.transform.SetParent(presentationRoot.transform, false);
            probeGo.transform.position = new Vector3(0f, 22f, 0f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.size = new Vector3(120f, 60f, 120f);
            probe.resolution = 256;
            probe.hdr = true;
            probe.boxProjection = true;
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;

            driver.probes = new[] { probe };
        }

        static void ApplyDayPresentation()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.72f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.52f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.32f, 0.28f);
            RenderSettings.ambientIntensity = 1.1f;
            RenderSettings.fog = false;
            if (ScarlineCityMaterials.Skybox) RenderSettings.skybox = ScarlineCityMaterials.Skybox;

            var sun = Object.FindAnyObjectByType<Light>();
            if (sun && sun.type == LightType.Directional)
            {
                sun.intensity = 1.15f;
                sun.color = new Color(1f, 0.94f, 0.86f);
                sun.shadows = LightShadows.Soft;
                RenderSettings.sun = sun;
            }
        }

        static void FrameScene()
        {
            var view = SceneView.lastActiveSceneView;
            if (view == null) return;
            view.Frame(new Bounds(Vector3.zero, new Vector3(110f, 30f, 110f)), false);
        }

        static void DestroyAllRootsNamed(string objectName)
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return;

            foreach (var root in scene.GetRootGameObjects())
            {
                if (root && root.name == objectName)
                    Object.DestroyImmediate(root);
            }
        }

        static void DestroyDuplicatePlayerCars()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go && go.name == "PlayerCar" && !go.transform.parent)
                    Object.DestroyImmediate(go);
            }
        }

        static GameObject Cube(Transform parent, string n, Vector3 p, Vector3 s, Material m, bool collider)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n;
            g.transform.SetParent(parent, false);
            g.transform.position = p;
            g.transform.localScale = s;
            if (m) g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }
    }

    /// <summary>Helpers de tráfico reutilizados por la zona urbana (sin invocar el generador grande).</summary>
    internal static class ScarlineCityGeneratorPlaceholders
    {
        public static GameObject PlaceTrafficCar(Transform parent, string name, Vector3 pos, Material bodyMat,
            Material cabinMat, int seed, Transform[] route, float speed)
        {
            var hero = ScarlineAssetImport.LoadHeroPrefab();
            GameObject root;
            if (hero)
            {
                root = new GameObject(name);
                root.transform.SetParent(parent, false);
                root.transform.position = pos;
                root.transform.rotation = Quaternion.Euler(0f, (seed * 37) % 360, 0f);
                var body = (GameObject)PrefabUtility.InstantiatePrefab(hero, root.transform);
                body.name = "Body";
                var s = 0.86f + (seed % 5) * 0.02f;
                Scarline.Vehicles.ScarlineVehicleVisual.AlignBody(root.transform, s);
                Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root, bodyMat, cabinMat);
                foreach (var rb in body.GetComponentsInChildren<Rigidbody>(true))
                    Object.DestroyImmediate(rb);
                foreach (var col in body.GetComponentsInChildren<Collider>(true))
                    Object.DestroyImmediate(col);
            }
            else
            {
                root = new GameObject(name);
                root.transform.SetParent(parent, false);
                root.transform.position = pos;
                PrimitiveCube(root.transform, "Body", bodyMat, true, new Vector3(2.1f, 0.75f, 4.2f), new Vector3(0f, 0.55f, 0f));
            }

            var ai = root.AddComponent<TrafficCar>();
            ai.route = route;
            ai.speed = speed;
            return root;
        }

        static void PrimitiveCube(Transform parent, string n, Material m, bool collider, Vector3 scale, Vector3 localPos)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        }
    }
}
#endif