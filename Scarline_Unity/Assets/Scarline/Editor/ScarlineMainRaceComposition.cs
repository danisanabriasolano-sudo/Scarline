#if UNITY_EDITOR
using System.Collections.Generic;
using Scarline.City;
using Scarline.Police;
using Scarline.Traffic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    /// <summary>Composición urbana legible para MainRace (sin regenerar greybox ni lógica de conducción).</summary>
    public static class ScarlineMainRaceComposition
    {
        const float RoadY = 0.02f;
        const float WalkY = 0.03f;

        [MenuItem("Scarline/MainRace/Apply Urban Composition")]
        public static void ApplyMenu() => ApplyAndSave();

        [MenuItem("Scarline/MainRace/Finalize Urban Layout (before commit)")]
        public static void FinalizeBeforeCommit()
        {
            ScarlineRealKenneyPrefabFactory.EnsureAll();
            ApplyAndSave();
            Debug.Log(
                "Scarline: layout listo para commit. Si ves placeholders, ejecuta Scarline/Phase 1/Unify Step 1-10 y vuelve a Finalize.");
        }

        public static void ApplyAndSave()
        {
            if (EditorSceneManager.GetActiveScene().name != "MainRace")
                EditorSceneManager.OpenScene("Assets/Scarline/Scenes/MainRace.unity");

            ScarlineRealKenneyPrefabFactory.EnsureAll();
            var city = GameObject.Find(Scarline.ScarlineWorldNames.CityRoot);
            if (!city)
            {
                Debug.LogError("Scarline: falta CityWorld en MainRace.");
                return;
            }

            ComposeRoadVisuals(city.transform);
            ComposeLaneMarkings(city.transform);
            ComposeSidewalks(city.transform);
            ComposeIntersections(city.transform);
            ComposeBuildings(city.transform);
            ComposeStreetLights(city.transform);
            ComposeSigns(city.transform);
            ComposeGreenZones(city.transform);
            ComposeMarkers(city.transform);
            ComposeRaceGuide(city.transform);
            ComposeTrafficAndPolice(city.transform);
            ComposeGarageBackdrop(city.transform);
            ScarlinePhase1ContentLayer.RemoveRealContentLayerMenu();

            ScarlineCityLookSetup.BindAndRepairCity(city);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log(
                "Scarline: composición urbana aplicada. Arteria E-O con 3 carriles, manzanas, ruta de carrera y zona policial.");
        }

        public static void ApplyBatch()
        {
            ApplyAndSave();
        }

        static void ComposeRoadVisuals(Transform city)
        {
            var main = FindChild(city, "Main Road");
            if (main) HideRenderer(main.gameObject);

            var root = GetOrCreate(city, "Main Road Visual");
            Clear(root);
            var straight = Load(ScarlineRealKenneyPrefabFactory.RoadStraight);
            var step = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorld;

            for (var x = -ScarlineMainRaceGrid.MainHalfLength + 4f; x <= ScarlineMainRaceGrid.MainHalfLength - 4f; x += step)
            {
                if (Mathf.Abs(x) < step * 0.8f) continue;
                Place(root, straight, new Vector3(x, RoadY, ScarlineMainRaceGrid.MainArteryZ),
                    Quaternion.Euler(0f, 90f, 0f), $"MainTile_{x:0}");
            }

            var sideRoot = GetOrCreate(city, "Side Roads Visual");
            Clear(sideRoot);
            var stepZ = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorldZ;
            for (var z = -ScarlineMainRaceGrid.SideHalfLength + 4f;
                 z <= ScarlineMainRaceGrid.SideHalfLength - 4f;
                 z += stepZ)
            {
                if (Mathf.Abs(z) < 4f) continue;
                Place(sideRoot, straight, new Vector3(ScarlineMainRaceGrid.SideRoadX_A, RoadY, z),
                    Quaternion.identity, $"SideA_{z:0}");
                Place(sideRoot, straight, new Vector3(ScarlineMainRaceGrid.SideRoadX_B, RoadY, z),
                    Quaternion.identity, $"SideB_{z:0}");
            }

            foreach (var n in new[] { "Side Road A", "Side Road B" })
            {
                var t = FindChild(city, n);
                if (t) HideRenderer(t.gameObject);
            }

            var legacy = FindChild(city, "Kenney Road Modules");
            if (legacy) legacy.gameObject.SetActive(false);
        }

        static void ComposeIntersections(Transform city)
        {
            var root = GetOrCreate(city, "Intersection Visual");
            Clear(root);
            var cross = Load(ScarlineRealKenneyPrefabFactory.RoadCrossroad);
            foreach (var x in new[]
                     {
                         ScarlineMainRaceGrid.SideRoadX_A, 0f, ScarlineMainRaceGrid.SideRoadX_B
                     })
                Place(root, cross, new Vector3(x, RoadY, ScarlineMainRaceGrid.MainArteryZ), Quaternion.identity,
                    $"Cross_{x:0}");
        }

        static void ComposeSidewalks(Transform city)
        {
            foreach (Transform t in city)
            {
                if (t.name.StartsWith("Main Walk") || t.name.StartsWith("Side Walk"))
                    HideRenderer(t.gameObject);
            }

            var root = GetOrCreate(city, "Sidewalks Visual");
            Clear(root);
            var mod = Load(ScarlineRealKenneyPrefabFactory.RoadSideWalk);
            var step = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorld * 0.92f;

            for (var x = -ScarlineMainRaceGrid.MainHalfLength + 2f; x <= ScarlineMainRaceGrid.MainHalfLength - 2f;
                 x += step)
            {
                var north = ScarlineMainRaceGrid.MainArteryZ + ScarlineMainRaceGrid.WalkOffset;
                var south = ScarlineMainRaceGrid.MainArteryZ - ScarlineMainRaceGrid.WalkOffset;
                Place(root, mod, new Vector3(x, WalkY, north), Quaternion.Euler(0f, 90f, 0f), $"WalkN_{x:0}");
                Place(root, mod, new Vector3(x, WalkY, south), Quaternion.Euler(0f, 90f, 0f), $"WalkS_{x:0}");
            }

            for (var z = -ScarlineMainRaceGrid.SideHalfLength + 2f;
                 z <= ScarlineMainRaceGrid.SideHalfLength - 2f;
                 z += step)
            {
                foreach (var sideX in new[] { ScarlineMainRaceGrid.SideRoadX_A, ScarlineMainRaceGrid.SideRoadX_B })
                {
                    Place(root, mod, new Vector3(sideX + ScarlineMainRaceGrid.WalkOffset, WalkY, z),
                        Quaternion.identity, $"Walk_{sideX}_E_{z:0}");
                    Place(root, mod, new Vector3(sideX - ScarlineMainRaceGrid.WalkOffset, WalkY, z),
                        Quaternion.identity, $"Walk_{sideX}_W_{z:0}");
                }
            }
        }

        static void ComposeLaneMarkings(Transform city)
        {
            var root = GetOrCreate(city, "Lane Markings");
            Clear(root);
            var lane = ScarlineCityMaterials.LaneLine;
            if (!lane) ScarlineCityMaterials.EnsureAll(null, null, null);

            var dashLen = 4.6f;
            var gap = 5.4f;
            for (var x = -ScarlineMainRaceGrid.MainHalfLength + 6f; x <= ScarlineMainRaceGrid.MainHalfLength - 6f;
                 x += dashLen + gap)
            {
                Cube(root, $"DashCenter_{x:0}", new Vector3(x, 0.15f, ScarlineMainRaceGrid.MainArteryZ),
                    new Vector3(dashLen, 0.02f, 0.22f), lane, false);
            }

            var z12 = ScarlineMainRaceGrid.LaneCenterZ(0) + ScarlineMainRaceGrid.LaneWidth * 0.5f;
            var z01 = ScarlineMainRaceGrid.LaneCenterZ(1) - ScarlineMainRaceGrid.LaneWidth * 0.5f;
            for (var x = -ScarlineMainRaceGrid.MainHalfLength + 6f; x <= ScarlineMainRaceGrid.MainHalfLength - 6f;
                 x += dashLen + gap)
            {
                Cube(root, $"DashLaneA_{x:0}", new Vector3(x, 0.15f, z12), new Vector3(dashLen, 0.02f, 0.16f), lane,
                    false);
                Cube(root, $"DashLaneB_{x:0}", new Vector3(x, 0.15f, z01), new Vector3(dashLen, 0.02f, 0.16f), lane,
                    false);
            }

            var southEdge = ScarlineMainRaceGrid.MainArteryZ - ScarlineMainRaceGrid.MainRoadWidth * 0.5f;
            var northEdge = ScarlineMainRaceGrid.MainArteryZ + ScarlineMainRaceGrid.MainRoadWidth * 0.5f;
            var len = ScarlineMainRaceGrid.MainHalfLength * 2f - 8f;
            Cube(root, "EdgeSouth", new Vector3(0f, 0.14f, southEdge + 0.12f),
                new Vector3(len, 0.015f, 0.12f), lane, false);
            Cube(root, "EdgeNorth", new Vector3(0f, 0.14f, northEdge - 0.12f),
                new Vector3(len, 0.015f, 0.12f), lane, false);
        }

        static void ComposeBuildings(Transform city)
        {
            var root = FindChild(city, "Buildings");
            if (!root) return;
            Clear(root);

            for (var i = 0; i < ScarlineMainRaceGrid.BuildingBlocks.Length; i++)
            {
                var lot = ScarlineMainRaceGrid.BuildingBlocks[i];
                var file = ScarlineKenneyCityImport.PickLowDetailCommercial(i * 3 + 1);
                var path = ScarlineRealKenneyPrefabFactory.Folder + $"/Real_Building_{file}.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!prefab)
                {
                    var asset = ScarlineKenneyCityImport.LoadCommercial(file);
                    if (asset)
                    {
                        var built = BuildBuildingVariant(asset, file);
                        prefab = PrefabUtility.SaveAsPrefabAsset(built, path);
                        Object.DestroyImmediate(built);
                    }
                }

                prefab ??= Load(ScarlineRealKenneyPrefabFactory.BuildingLowDetail);
                Place(root, prefab, lot.Position, Quaternion.Euler(0f, lot.YawTowardStreet, 0f), $"Block_{i}_{file}");
            }
        }

        static void ComposeStreetLights(Transform city)
        {
            var root = FindChild(city, "Street Lights") ?? GetOrCreate(city, "Street Lights");
            Clear(root);
            var lamp = Load(ScarlineRealKenneyPrefabFactory.StreetLamp);

            for (var x = -42f; x <= 42f; x += 14f)
            {
                var north = ScarlineMainRaceGrid.MainArteryZ + ScarlineMainRaceGrid.WalkOffset + 1.4f;
                var south = ScarlineMainRaceGrid.MainArteryZ - ScarlineMainRaceGrid.WalkOffset - 1.4f;
                Place(root, lamp, new Vector3(x, 0f, north), Quaternion.Euler(0f, 180f, 0f), $"Lamp_N_{x:0}");
                Place(root, lamp, new Vector3(x, 0f, south), Quaternion.identity, $"Lamp_S_{x:0}");
            }

            foreach (var sideX in new[] { ScarlineMainRaceGrid.SideRoadX_A, ScarlineMainRaceGrid.SideRoadX_B })
            {
                for (var z = -32f; z <= 32f; z += 16f)
                {
                    Place(root, lamp, new Vector3(sideX + ScarlineMainRaceGrid.WalkOffset + 1.2f, 0f, z),
                        Quaternion.Euler(0f, sideX < 0 ? 90f : -90f, 0f), $"Lamp_side_{sideX}_{z}");
                    Place(root, lamp, new Vector3(sideX - ScarlineMainRaceGrid.WalkOffset - 1.2f, 0f, z),
                        Quaternion.Euler(0f, sideX < 0 ? -90f : 90f, 0f), $"Lamp_side_W_{sideX}_{z}");
                }
            }
        }

        static void ComposeSigns(Transform city)
        {
            var root = FindChild(city, "Traffic Signs") ?? GetOrCreate(city, "Traffic Signs");
            Clear(root);
            var stop = Load(ScarlineRealKenneyPrefabFactory.SignStop);
            var warn = Load(ScarlineRealKenneyPrefabFactory.SignWarning);

            for (var i = 0; i < ScarlineMainRaceGrid.SignPlacements.Length; i++)
            {
                var s = ScarlineMainRaceGrid.SignPlacements[i];
                var pf = s.stop ? stop : warn;
                Place(root, pf, s.pos, Quaternion.Euler(0f, s.yaw, 0f), s.stop ? $"Stop_{i}" : $"Warn_{i}");
            }
        }

        static void ComposeGreenZones(Transform city)
        {
            var root = FindChild(city, "Green Zones");
            var barrierPrefab = Load(ScarlineRealKenneyPrefabFactory.Barrier);
            var bush = Load(ScarlineRealKenneyPrefabFactory.Bush);

            if (!root) return;
            Clear(root);
            foreach (var center in ScarlineMainRaceGrid.GreenParkCenters)
            {
                var patch = (GameObject)PrefabUtility.InstantiatePrefab(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        ScarlineUrbanTestZonePrefabFactory.GreenZonePrefab), root);
                patch.name = $"Park_{center.z:0}";
                patch.transform.position = center;
                HideRenderer(patch);

                for (var j = -2; j <= 2; j++)
                    Place(root, bush, center + new Vector3(j * 2.2f, 0f, 2.8f), Quaternion.Euler(0f, j * 18f, 0f),
                        $"Bush_{center.z}_{j}");

                var curbZ = center.z > 0 ? center.z - 6.5f : center.z + 6.5f;
                if (barrierPrefab)
                {
                    for (var bx = -5f; bx <= 5f; bx += 2.5f)
                        Place(root, barrierPrefab, new Vector3(bx, 0f, curbZ), Quaternion.Euler(0f, 90f, 0f),
                            $"ParkKerb_{center.z}_{bx}");
                }
            }
        }

        static void ComposeMarkers(Transform city)
        {
            ScarlineUrbanTestZonePrefabFactory.EnsureAll();
            var root = FindChild(city, "Zone Markers") ?? GetOrCreate(city, "Zone Markers");

            SetMarker(root, "Player Start", ScarlineUrbanTestZonePrefabFactory.PlayerStartPrefab,
                ScarlineMainRaceGrid.PlayerStartPosition, Quaternion.LookRotation(Vector3.right),
                ScarlineUrbanZoneRole.PlayerStart);
            SetMarker(root, "Garage Point", ScarlineUrbanTestZonePrefabFactory.GaragePrefab,
                ScarlineMainRaceGrid.GaragePosition,
                Quaternion.LookRotation(ScarlineMainRaceGrid.GarageForward, Vector3.up),
                ScarlineUrbanZoneRole.Garage);
            SetMarker(root, "Mission Point", ScarlineUrbanTestZonePrefabFactory.MissionPrefab,
                ScarlineMainRaceGrid.MissionPosition, Quaternion.LookRotation(Vector3.right),
                ScarlineUrbanZoneRole.Mission);

            var player = GameObject.Find("PlayerCar");
            if (player)
            {
                player.transform.position = ScarlineMainRaceGrid.PlayerStartPosition;
                player.transform.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);
            }
        }

        static void SetMarker(Transform root, string name, string prefabPath, Vector3 pos, Quaternion rot,
            ScarlineUrbanZoneRole role)
        {
            var t = FindChild(root, name);
            if (!t)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root);
                inst.name = name;
                t = inst.transform;
            }

            t.SetPositionAndRotation(pos, rot);
            if (t.TryGetComponent<ScarlineUrbanZoneMarker>(out var m))
            {
                m.role = role;
                m.forward = rot * Vector3.forward;
            }
        }

        static void ComposeRaceGuide(Transform city)
        {
            var root = GetOrCreate(city, "Race Guide");
            Clear(root);
            var guideRoot = new GameObject("FirstRaceRoute");
            guideRoot.transform.SetParent(root, false);
            var guide = guideRoot.AddComponent<ScarlineRaceRouteGuide>();

            var nodes = new List<Transform>();
            for (var i = 0; i < ScarlineMainRaceGrid.RaceWaypoints.Length; i++)
            {
                var w = new GameObject($"Race Node {i}");
                w.transform.SetParent(guideRoot.transform, false);
                w.transform.position = ScarlineMainRaceGrid.RaceWaypoints[i];
                nodes.Add(w.transform);
            }

            guide.SetWaypoints(nodes.ToArray());
            BuildRouteChevrons(root, laneMat: ScarlineCityMaterials.LaneLine);
        }

        static void BuildRouteChevrons(Transform parent, Material laneMat)
        {
            if (!laneMat) ScarlineCityMaterials.EnsureAll(null, null, null);
            laneMat = ScarlineCityMaterials.LaneLine ?? ScarlineCityMaterials.Road;

            var markers = new GameObject("Route Chevrons");
            markers.transform.SetParent(parent, false);

            var driveZ = ScarlineMainRaceGrid.PlayerDriveZ;
            var start = ScarlineMainRaceGrid.PlayerStartPosition;
            var end = ScarlineMainRaceGrid.MissionPosition;

            Cube(markers.transform, "StartPad", start + Vector3.up * 0.1f, new Vector3(3.2f, 0.03f, 2.8f),
                laneMat, false);
            Cube(markers.transform, "FinishPad", end + Vector3.up * 0.1f, new Vector3(3.6f, 0.03f, 3.2f),
                laneMat, false);

            const float spacing = 7f;
            for (var x = start.x + 4f; x < end.x - 2f; x += spacing)
            {
                var chevron = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chevron.name = $"Chevron_{x:0}";
                chevron.transform.SetParent(markers.transform, false);
                chevron.transform.position = new Vector3(x, 0.16f, driveZ);
                chevron.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                chevron.transform.localScale = new Vector3(1.4f, 0.02f, 0.75f);
                chevron.GetComponent<Renderer>().sharedMaterial = laneMat;
                Object.DestroyImmediate(chevron.GetComponent<Collider>());
            }
        }

        static void ComposeTrafficAndPolice(Transform city)
        {
            var routeRoot = FindChild(city, "TrafficRoute") ?? GetOrCreate(city, "TrafficRoute");
            Clear(routeRoot);
            var route = new Transform[ScarlineMainRaceGrid.TrafficLoop.Length];
            for (var i = 0; i < ScarlineMainRaceGrid.TrafficLoop.Length; i++)
            {
                var w = new GameObject($"Traffic Route Node {i}");
                w.transform.SetParent(routeRoot, false);
                w.transform.position = ScarlineMainRaceGrid.TrafficLoop[i];
                route[i] = w.transform;
            }

            foreach (var t in city.GetComponentsInChildren<TrafficCar>(true))
                t.route = route;

            var zoneRoot = GetOrCreate(city, "Police Pursuit Zone");
            Clear(zoneRoot);
            var zoneGo = new GameObject("Pursuit Area");
            zoneGo.transform.SetParent(zoneRoot, false);
            zoneGo.transform.position = new Vector3(21f, 0.05f, -23.5f);
            var zone = zoneGo.AddComponent<ScarlinePolicePursuitZone>();
            zone.Configure(zoneGo.transform.position, new Vector3(30f, 0.1f, 16f));

            var barrier = Load(ScarlineRealKenneyPrefabFactory.Barrier);
            if (barrier)
            {
                foreach (var c in new[]
                         {
                             new Vector3(8f, 0f, -16f), new Vector3(34f, 0f, -16f),
                             new Vector3(34f, 0f, -31f), new Vector3(8f, 0f, -31f)
                         })
                    Place(zoneRoot, barrier, c, Quaternion.Euler(0f, 90f, 0f), $"PursuitMarker_{c.x:0}");
            }

            var patrol = new Transform[ScarlineMainRaceGrid.PolicePatrol.Length];
            for (var i = 0; i < patrol.Length; i++)
            {
                var w = new GameObject($"Police Patrol {i}");
                w.transform.SetParent(zoneRoot, false);
                w.transform.position = ScarlineMainRaceGrid.PolicePatrol[i];
                patrol[i] = w.transform;
            }

            var cop = GameObject.Find("Police Interceptor");
            if (cop)
            {
                cop.transform.position = ScarlineMainRaceGrid.PoliceSpawn;
                cop.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
                if (cop.TryGetComponent<PoliceChaser>(out var chaser))
                    chaser.patrolRoute = patrol;
            }
        }

        static void ComposeGarageBackdrop(Transform city)
        {
            var markers = FindChild(city, "Zone Markers");
            if (!markers) return;
            var garage = FindChild(markers, "Garage Point");
            if (!garage) return;

            var existing = FindChild(markers, "Garage Shell");
            if (existing) Object.DestroyImmediate(existing.gameObject);

            var prefab = Load(ScarlineRealKenneyPrefabFactory.BuildingLowDetail);
            if (!prefab) return;
            var shell = (GameObject)PrefabUtility.InstantiatePrefab(prefab, markers);
            shell.name = "Garage Shell";
            shell.transform.position = garage.position + new Vector3(6f, 0f, 2f);
            shell.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        }

        static GameObject BuildBuildingVariant(GameObject asset, string fileName)
        {
            var mat = ScarlineKenneyMaterials.Commercial;
            var root = new GameObject(fileName);
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            visual.name = "Visual";
            visual.transform.localScale = Vector3.one * ScarlineRealKenneyPrefabFactory.BuildingScale;
            if (mat) Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(visual, mat);
            return root;
        }

        static Transform FindChild(Transform p, string name)
        {
            foreach (Transform c in p)
                if (c.name == name) return c;
            return null;
        }

        static Transform GetOrCreate(Transform p, string name)
        {
            var t = FindChild(p, name);
            if (t) return t;
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            return go.transform;
        }

        static void Clear(Transform t)
        {
            for (var i = t.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(t.GetChild(i).gameObject);
        }

        static void HideRenderer(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                r.enabled = false;
        }

        static GameObject Load(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        static GameObject Place(Transform parent, GameObject prefab, Vector3 pos, Quaternion rot, string name)
        {
            if (!prefab) return null;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = name;
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }

        static void Cube(Transform parent, string name, Vector3 pos, Vector3 scale, Material m, bool collider)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            g.transform.localScale = scale;
            if (m) g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        }
    }
}
#endif