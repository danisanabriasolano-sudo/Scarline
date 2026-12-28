#if UNITY_EDITOR
using Scarline.City;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    /// <summary>
    /// Coloca todos los meshes CC0 de Fase 1 en una capa paralela (sin borrar greybox de CityWorld).
    /// Paso siguiente: menú de unificación / sustitución de placeholders.
    /// </summary>
    public static class ScarlinePhase1ContentLayer
    {
        const float MainLengthHalf = 52f;
        const float SideLengthHalf = 40f;
        const float MainCoordZ = 0f;
        const float SideRoadA = -22f;
        const float SideRoadB = 22f;
        const float WalkOffset = 7.75f;
        const float RoadModuleScale = 2.05f;
        const float PropScale = 2.1f;
        const float BuildingScale = 2.0f;

        [MenuItem("Scarline/Phase 1/Add Real Content Layer (keep placeholders)")]
        public static void AddRealContentLayerMenu()
        {
            ScarlinePhase1AssetImport.ImportKenneyAndMaterials();
            var root = BuildRealContentLayer();
            if (!root)
            {
                Debug.LogError("Scarline: no se pudo crear CityWorld_Real — revisa ExternalAssets.");
                return;
            }

            ScarlineCityLookSetup.BindAndRepairCity(root);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log(
                "Scarline: capa CityWorld_Real añadida (placeholders intactos). Siguiente paso: unificar con CityWorld.");
        }

        /// <summary>Batchmode: abre MainRace y añade la capa real.</summary>
        public static void AddRealContentLayerBatch()
        {
            EditorSceneManager.OpenScene("Assets/Scarline/Scenes/MainRace.unity");
            AddRealContentLayerMenu();
            EditorSceneManager.SaveOpenScenes();
        }

        [MenuItem("Scarline/Phase 1/Remove Real Content Layer")]
        public static void RemoveRealContentLayerMenu()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go && go.name == Scarline.ScarlineWorldNames.CityRealRoot && !go.transform.parent)
                    Object.DestroyImmediate(go);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Scarline: CityWorld_Real eliminada.");
        }

        public static GameObject BuildRealContentLayer()
        {
            RemoveExistingRealRoot();

            var kenney = ScarlineKenneyMaterials.Commercial;
            if (!kenney)
            {
                ScarlineKenneyMaterials.EnsureAll();
                kenney = ScarlineKenneyMaterials.Commercial;
            }

            if (!ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-straight.glb"))
            {
                Debug.LogWarning("Scarline: falta RoadKenney — ejecuta Descargar-Fase1-Assets.ps1");
                return null;
            }

            var root = new GameObject(Scarline.ScarlineWorldNames.CityRealRoot);
            var layer = root.AddComponent<ScarlineRealContentLayerTag>();

            PlaceRoadKit(root.transform, kenney);
            PlaceSidewalkKit(root.transform, kenney);
            PlaceBuildingsLowDetail(root.transform, kenney);
            PlaceStreetLights(root.transform, kenney);
            PlaceTrafficSigns(root.transform, kenney);
            PlaceBarriers(root.transform, kenney);
            PlaceVegetation(root.transform, kenney);
            PlaceVehiclePreviews(root.transform);

            layer.MarkBuilt();
            return root;
        }

        static void RemoveExistingRealRoot()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go && go.name == Scarline.ScarlineWorldNames.CityRealRoot && !go.transform.parent)
                    Object.DestroyImmediate(go);
            }
        }

        static void PlaceRoadKit(Transform parent, Material kenney)
        {
            var roads = new GameObject("Roads");
            roads.transform.SetParent(parent, false);

            var straight = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-straight.glb");
            var cross = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-crossroad.glb");
            var tileLow = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/tile-low.glb");

            if (cross)
                PlaceGlb(roads.transform, cross, "Real Road Crossroad", Vector3.zero, 0f, RoadModuleScale, kenney);

            if (straight)
            {
                const float step = 8.2f;
                for (var x = -MainLengthHalf + 4f; x <= MainLengthHalf - 4f; x += step)
                {
                    if (Mathf.Abs(x) < 9f) continue;
                    PlaceGlb(roads.transform, straight, $"Real Main Straight {x:0}",
                        new Vector3(x, 0f, MainCoordZ), 90f, RoadModuleScale, kenney);
                }

                for (var z = -SideLengthHalf + 4f; z <= SideLengthHalf - 4f; z += step)
                {
                    if (Mathf.Abs(z) < 5f) continue;
                    PlaceGlb(roads.transform, straight, $"Real Side A Straight {z:0}",
                        new Vector3(SideRoadA, 0f, z), 0f, RoadModuleScale, kenney);
                    PlaceGlb(roads.transform, straight, $"Real Side B Straight {z:0}",
                        new Vector3(SideRoadB, 0f, z), 0f, RoadModuleScale, kenney);
                }
            }

            if (tileLow)
            {
                foreach (var x in new[] { SideRoadA, 0f, SideRoadB })
                {
                    PlaceGlb(roads.transform, tileLow, $"Real Crosswalk Tile {x}",
                        new Vector3(x, 0.04f, MainCoordZ), 0f, RoadModuleScale * 0.85f, kenney);
                }
            }
        }

        static void PlaceSidewalkKit(Transform parent, Material kenney)
        {
            var walks = new GameObject("Sidewalks");
            walks.transform.SetParent(parent, false);
            var sideModule = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-side.glb");
            if (!sideModule) return;

            const float step = 7.5f;
            for (var x = -MainLengthHalf + 2f; x <= MainLengthHalf - 2f; x += step)
            {
                PlaceGlb(walks.transform, sideModule, $"Real Walk N {x:0}",
                    new Vector3(x, 0.02f, MainCoordZ + WalkOffset), 90f, RoadModuleScale, kenney);
                PlaceGlb(walks.transform, sideModule, $"Real Walk S {x:0}",
                    new Vector3(x, 0.02f, MainCoordZ - WalkOffset), 90f, RoadModuleScale, kenney);
            }

            for (var z = -SideLengthHalf + 2f; z <= SideLengthHalf - 2f; z += step)
            {
                PlaceGlb(walks.transform, sideModule, $"Real Walk EA {z:0}",
                    new Vector3(SideRoadA + WalkOffset, 0.02f, z), 0f, RoadModuleScale, kenney);
                PlaceGlb(walks.transform, sideModule, $"Real Walk WA {z:0}",
                    new Vector3(SideRoadA - WalkOffset, 0.02f, z), 0f, RoadModuleScale, kenney);
                PlaceGlb(walks.transform, sideModule, $"Real Walk EB {z:0}",
                    new Vector3(SideRoadB + WalkOffset, 0.02f, z), 0f, RoadModuleScale, kenney);
                PlaceGlb(walks.transform, sideModule, $"Real Walk WB {z:0}",
                    new Vector3(SideRoadB - WalkOffset, 0.02f, z), 0f, RoadModuleScale, kenney);
            }
        }

        static void PlaceBuildingsLowDetail(Transform parent, Material kenney)
        {
            if (!ScarlineKenneyCityImport.HasCityMeshes) return;

            var root = new GameObject("Buildings");
            root.transform.SetParent(parent, false);

            var lots = new[]
            {
                new Vector3(-44f, 0f, 34f), new Vector3(44f, 0f, 34f),
                new Vector3(-44f, 0f, -34f), new Vector3(44f, 0f, -34f),
                new Vector3(-44f, 0f, 0f), new Vector3(44f, 0f, 0f),
                new Vector3(0f, 0f, 44f), new Vector3(0f, 0f, -44f)
            };

            for (var i = 0; i < lots.Length; i++)
            {
                var file = ScarlineKenneyCityImport.PickCommercial(i * 11, tallBlock: false);
                var asset = ScarlineKenneyCityImport.LoadCommercial(file);
                if (!asset) continue;

                PlaceGlb(root.transform, asset, $"Real Building {i} ({file})",
                    lots[i], i * 41f, BuildingScale, kenney);
            }
        }

        static void PlaceStreetLights(Transform parent, Material kenney)
        {
            var lampAsset = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/light-curved.glb");
            if (!lampAsset) return;

            var root = new GameObject("Street Lights");
            root.transform.SetParent(parent, false);

            for (var x = -42f; x <= 42f; x += 14f)
            {
                PlaceGlb(root.transform, lampAsset, $"Real Lamp Main N {x:0}",
                    new Vector3(x, 0f, MainCoordZ + WalkOffset + 1.6f), 0f, PropScale, kenney);
                PlaceGlb(root.transform, lampAsset, $"Real Lamp Main S {x:0}",
                    new Vector3(x, 0f, MainCoordZ - WalkOffset - 1.6f), 180f, PropScale, kenney);
            }

            foreach (var x in new[] { SideRoadA, SideRoadB })
            {
                for (var z = -32f; z <= 32f; z += 16f)
                {
                    PlaceGlb(root.transform, lampAsset, $"Real Lamp Side {x} {z:0}",
                        new Vector3(x + WalkOffset + 1.5f, 0f, z), 90f, PropScale, kenney);
                    PlaceGlb(root.transform, lampAsset, $"Real Lamp Side {x} W {z:0}",
                        new Vector3(x - WalkOffset - 1.5f, 0f, z), -90f, PropScale, kenney);
                }
            }
        }

        static void PlaceTrafficSigns(Transform parent, Material kenney)
        {
            var stop = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-sign-stop.glb");
            var warn = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/road-sign-warning.glb");
            if (!stop && !warn) return;

            var root = new GameObject("Traffic Signs");
            root.transform.SetParent(parent, false);

            var signSpots = new[]
            {
                new Vector3(-18f, 0f, MainCoordZ + 9f), new Vector3(18f, 0f, MainCoordZ - 9f),
                new Vector3(SideRoadA - 10f, 0f, 24f), new Vector3(SideRoadB + 10f, 0f, -24f)
            };

            for (var i = 0; i < signSpots.Length; i++)
            {
                var asset = i % 2 == 0 ? stop : warn;
                if (!asset) asset = stop ?? warn;
                PlaceGlb(root.transform, asset, $"Real Sign {i}",
                    signSpots[i], i * 45f, PropScale, kenney);
            }

            if (stop)
                PlaceGlb(root.transform, stop, "Real Sign Main Stop",
                    new Vector3(0f, 0f, MainCoordZ + 11f), 180f, PropScale * 1.05f, kenney);
        }

        static void PlaceBarriers(Transform parent, Material kenney)
        {
            var barrier = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.RoadRoot}/construction-barrier.glb");
            if (!barrier) return;

            var root = new GameObject("Barriers");
            root.transform.SetParent(parent, false);
            var spots = new[]
            {
                new Vector3(-6f, 0f, 22f), new Vector3(6f, 0f, 22f),
                new Vector3(-6f, 0f, -22f), new Vector3(6f, 0f, -22f),
                new Vector3(SideRoadA, 0f, 30f), new Vector3(SideRoadB, 0f, -30f)
            };

            for (var i = 0; i < spots.Length; i++)
                PlaceGlb(root.transform, barrier, $"Real Barrier {i}",
                    spots[i], i * 30f, PropScale, kenney);
        }

        static void PlaceVegetation(Transform parent, Material kenney)
        {
            var tree = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.NatureRoot}/tree_default.glb");
            var treeSmall = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.NatureRoot}/tree_small_dark.glb");
            var bush = ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.NatureRoot}/plant_bush.glb");

            var root = new GameObject("Vegetation");
            root.transform.SetParent(parent, false);

            var spots = new[]
            {
                new Vector3(-8f, 0f, 28f), new Vector3(8f, 0f, 28f),
                new Vector3(-8f, 0f, -28f), new Vector3(8f, 0f, -28f),
                new Vector3(0f, 0f, 34f), new Vector3(-30f, 0f, 18f)
            };

            for (var i = 0; i < spots.Length; i++)
            {
                var asset = tree ?? treeSmall;
                if (!asset) break;
                PlaceGlb(root.transform, asset, $"Real Tree {i}", spots[i], i * 29f,
                    1.6f + (i % 3) * 0.15f, kenney);
            }

            foreach (var plot in new[] { new Vector3(0f, 0f, 28f), new Vector3(0f, 0f, -28f) })
            {
                if (!bush) continue;
                for (var j = -2; j <= 2; j++)
                {
                    PlaceGlb(root.transform, bush, $"Real Bush {plot.z}_{j}",
                        plot + new Vector3(j * 2.2f, 0f, 3.5f), j * 22f, 1.35f, kenney);
                }
            }
        }

        static void PlaceVehiclePreviews(Transform parent)
        {
            ScarlineTrafficMaterials.EnsureAll();
            var body = ScarlineTrafficMaterials.TrafficPalette.Length > 0
                ? ScarlineTrafficMaterials.TrafficPalette[0]
                : ScarlineTrafficMaterials.Cabin;
            var cabin = ScarlineTrafficMaterials.Cabin;
            var police = ScarlineTrafficMaterials.Police ?? body;

            var root = new GameObject("Vehicles Preview");
            root.transform.SetParent(parent, false);

            var basePos = new Vector3(-54f, 0.05f, 8f);
            SpawnVehiclePreview(root.transform, "Preview Hatchback",
                ScarlineKenneyGlbImport.LoadGlb($"{ScarlineKenneyGlbImport.CarRoot}/hatchback-sports.glb"),
                basePos, body, cabin, 0f);
            SpawnVehiclePreview(root.transform, "Preview Sedan",
                ScarlineKenneyGlbImport.LoadGlb(ScarlineKenneyVehicleImport.SedanGlb),
                basePos + new Vector3(0f, 0f, 5f), body, cabin, 15f);
            SpawnVehiclePreview(root.transform, "Preview Police",
                ScarlineKenneyGlbImport.LoadGlb(ScarlineKenneyVehicleImport.PoliceGlb),
                basePos + new Vector3(0f, 0f, 10f), police, cabin, 30f);

            var hero = ScarlineKenneyVehicleImport.LoadHero();
            if (hero)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(hero, root.transform);
                go.name = "Preview Spectral GT";
                go.transform.position = basePos + new Vector3(0f, 0f, 16f);
                go.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
                Scarline.Vehicles.ScarlineVehicleVisual.AlignBody(go.transform, 1f);
            }
        }

        static void SpawnVehiclePreview(Transform parent, string label, GameObject asset, Vector3 pos, Material bodyMat,
            Material cabinMat, float yaw)
        {
            if (!asset) return;
            var root = new GameObject(label);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var body = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            body.name = "Body";
            body.transform.localScale = Vector3.one * 2.2f;
            Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root, bodyMat, cabinMat);
            StripCollidersAndPhysics(body);
        }

        static void StripCollidersAndPhysics(GameObject go)
        {
            foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true))
                Object.DestroyImmediate(rb);
            foreach (var col in go.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);
        }

        static GameObject PlaceGlb(Transform parent, GameObject asset, string instanceName, Vector3 groundPos,
            float yawDegrees, float scale, Material kenneyMat)
        {
            if (!asset) return null;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            inst.name = instanceName;
            inst.transform.position = groundPos + Vector3.up * 0.02f;
            inst.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            inst.transform.localScale = Vector3.one * scale;
            if (kenneyMat)
                Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(inst, kenneyMat);
            return inst;
        }
    }
}
#endif