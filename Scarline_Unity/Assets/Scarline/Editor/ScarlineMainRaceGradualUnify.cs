#if UNITY_EDITOR
using System.Collections.Generic;
using Scarline.City;
using Scarline.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scarline.Editor
{
    /// <summary>Sustitución gradual de placeholders en MainRace (10 pasos).</summary>
    public static class ScarlineMainRaceGradualUnify
    {
        const float MainLengthHalf = 52f;
        const float SideLengthHalf = 40f;
        const float MainCoordZ = 0f;
        const float SideRoadA = -22f;
        const float SideRoadB = 22f;
        const float WalkOffset = 7.75f;

        static Transform CityRoot
        {
            get
            {
                var go = GameObject.Find(Scarline.ScarlineWorldNames.CityRoot);
                return go ? go.transform : null;
            }
        }

        [MenuItem("Scarline/Phase 1/Unify/Step 1 — Main Road")]
        public static void Step01_MainRoad() => RunStep(1, () =>
        {
            var city = CityRoot;
            if (!city) return;

            var main = FindDirect(city, "Main Road");
            if (!main) return;

            HideRendererKeepCollider(main.gameObject);
            var visualRoot = GetOrCreateFolder(city, "Main Road Visual");
            ClearChildren(visualRoot);

            var step = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorld;
            var prefab = Load(ScarlineRealKenneyPrefabFactory.RoadStraight);
            for (var x = -MainLengthHalf + 4f; x <= MainLengthHalf - 4f; x += step)
            {
                if (Mathf.Abs(x) < step * 0.85f) continue;
                PlacePrefab(visualRoot, prefab, new Vector3(x, 0.02f, MainCoordZ), Quaternion.Euler(0f, 90f, 0f),
                    $"MainRoadTile_{x:0}");
            }

            DisableKenneyRoadDuplicates();
            LogTest(1,
                "Play: conduce por la carretera principal (eje X). El coche debe mantener altura; no debe caer al vacío. " +
                "Compara visual Kenney vs cubo (renderer del cubo apagado).");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 2 — Crossings & Side Roads")]
        public static void Step02_SideRoads() => RunStep(2, () =>
        {
            var city = CityRoot;
            if (!city) return;

            foreach (var n in new[] { "Side Road A", "Side Road B" })
            {
                var side = FindDirect(city, n);
                if (side) HideRendererKeepCollider(side.gameObject);
            }

            var visual = GetOrCreateFolder(city, "Side Roads Visual");
            ClearChildren(visual);

            var stepZ = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorldZ;
            var straight = Load(ScarlineRealKenneyPrefabFactory.RoadStraight);
            for (var z = -SideLengthHalf + 4f; z <= SideLengthHalf - 4f; z += stepZ)
            {
                if (Mathf.Abs(z) < 4f) continue;
                PlacePrefab(visual, straight, new Vector3(SideRoadA, 0.02f, z), Quaternion.identity,
                    $"SideA_{z:0}");
                PlacePrefab(visual, straight, new Vector3(SideRoadB, 0.02f, z), Quaternion.identity,
                    $"SideB_{z:0}");
            }

            var crossRoot = GetOrCreateFolder(city, "Intersection Visual");
            ClearChildren(crossRoot);
            var cross = Load(ScarlineRealKenneyPrefabFactory.RoadCrossroad);
            PlacePrefab(crossRoot, cross, new Vector3(0f, 0.02f, MainCoordZ), Quaternion.identity, "CenterCross");
            PlacePrefab(crossRoot, cross, new Vector3(SideRoadA, 0.02f, MainCoordZ), Quaternion.Euler(0f, 90f, 0f),
                "CrossA");
            PlacePrefab(crossRoot, cross, new Vector3(SideRoadB, 0.02f, MainCoordZ), Quaternion.Euler(0f, 90f, 0f),
                "CrossB");

            var legacyKenney = FindDirect(city, "Kenney Road Modules");
            if (legacyKenney) legacyKenney.gameObject.SetActive(false);

            LogTest(2,
                "Play: cruza las intersecciones en (-22,0) y (22,0). Tráfico AI debe seguir sin atascarse; no hundirse en cruce.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 3 — Sidewalks")]
        public static void Step03_Sidewalks() => RunStep(3, () =>
        {
            var city = CityRoot;
            if (!city) return;

            foreach (Transform t in city)
            {
                var n = t.name;
                if (n.StartsWith("Main Walk") || n.StartsWith("Side Walk"))
                    HideRendererKeepCollider(t.gameObject);
            }

            var root = GetOrCreateFolder(city, "Sidewalks Visual");
            ClearChildren(root);

            var side = Load(ScarlineRealKenneyPrefabFactory.RoadSideWalk);
            var step = ScarlineRealKenneyPrefabFactory.RoadStraightStepWorld * 0.92f;

            for (var x = -MainLengthHalf + 2f; x <= MainLengthHalf - 2f; x += step)
            {
                PlacePrefab(root, side, new Vector3(x, 0.03f, MainCoordZ + WalkOffset), Quaternion.Euler(0f, 90f, 0f),
                    $"WalkMainN_{x:0}");
                PlacePrefab(root, side, new Vector3(x, 0.03f, MainCoordZ - WalkOffset), Quaternion.Euler(0f, 90f, 0f),
                    $"WalkMainS_{x:0}");
            }

            for (var z = -SideLengthHalf + 2f; z <= SideLengthHalf - 2f; z += step)
            {
                PlacePrefab(root, side, new Vector3(SideRoadA + WalkOffset, 0.03f, z), Quaternion.identity,
                    $"WalkA_E_{z:0}");
                PlacePrefab(root, side, new Vector3(SideRoadA - WalkOffset, 0.03f, z), Quaternion.identity,
                    $"WalkA_W_{z:0}");
                PlacePrefab(root, side, new Vector3(SideRoadB + WalkOffset, 0.03f, z), Quaternion.identity,
                    $"WalkB_E_{z:0}");
                PlacePrefab(root, side, new Vector3(SideRoadB - WalkOffset, 0.03f, z), Quaternion.identity,
                    $"WalkB_W_{z:0}");
            }

            LogTest(3,
                "Scene view: aceras Kenney alineadas con bordillos. Play: opcional caminar cámara; colliders de acera siguen en cubos ocultos.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 4 — Buildings")]
        public static void Step04_Buildings() => RunStep(4, () =>
        {
            var city = CityRoot;
            if (!city) return;
            var buildings = FindDirect(city, "Buildings");
            if (!buildings) return;

            var prefab = Load(ScarlineRealKenneyPrefabFactory.BuildingLowDetail);
            var toRemove = new List<GameObject>();
            var slots = new List<(Vector3 pos, float yaw, string label)>();

            foreach (Transform child in buildings)
            {
                slots.Add((child.position, child.eulerAngles.y, child.name));
                toRemove.Add(child.gameObject);
            }

            foreach (var go in toRemove)
                Object.DestroyImmediate(go);

            for (var i = 0; i < slots.Count; i++)
            {
                var file = ScarlineKenneyCityImport.PickCommercial(i * 11, tallBlock: false);
                var variant = ScarlineKenneyCityImport.LoadCommercial(file);
                GameObject usePrefab = prefab;
                if (variant)
                {
                    var variantPath = ScarlineKenneyCityImport.CommercialPath(file);
                    var variantPrefabPath = ScarlineRealKenneyPrefabFactory.Folder + $"/Real_Building_{file}.prefab";
                    if (!AssetDatabase.LoadAssetAtPath<GameObject>(variantPrefabPath))
                    {
                        var built = BuildBuildingVariant(variantPath, file);
                        PrefabUtility.SaveAsPrefabAsset(built, variantPrefabPath);
                        Object.DestroyImmediate(built);
                    }

                    usePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(variantPrefabPath) ?? prefab;
                }

                PlacePrefab(buildings, usePrefab, slots[i].pos, Quaternion.Euler(0f, slots[i].yaw, 0f),
                    $"Building_{i}_{file}");
            }

            LogTest(4,
                "Game view: edificios low-detail (sin torres blancas gigantes). Play: colisión sigue en volumen de lotes si había collider en placeholder Kenney (solo malla).");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 5 — Street Lamps")]
        public static void Step05_Lamps() => RunStep(5, () =>
        {
            var city = CityRoot;
            if (!city) return;
            var lampsRoot = FindDirect(city, "Street Lights");
            if (!lampsRoot) return;

            var prefab = Load(ScarlineRealKenneyPrefabFactory.StreetLamp);
            SwapPrefabInstances(lampsRoot, "Lamp ", "Kenney Lamp", prefab, "RealLamp");

            LogTest(5,
                "Game view de noche/día: farolas Kenney sin bloques blancos emissivos. Play: FPS estable; sin 34 PointLights del placeholder.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 6 — Traffic Signs")]
        public static void Step06_Signs() => RunStep(6, () =>
        {
            var city = CityRoot;
            if (!city) return;
            var signsRoot = FindDirect(city, "Traffic Signs");
            var stopPrefab = Load(ScarlineRealKenneyPrefabFactory.SignStop);
            var warnPrefab = Load(ScarlineRealKenneyPrefabFactory.SignWarning);

            var positions = new List<(Vector3 p, Quaternion r, string name, bool stop)>();
            if (signsRoot)
            {
                var old = new List<Transform>();
                foreach (Transform c in signsRoot)
                    old.Add(c);
                foreach (var c in old)
                {
                    if (!c) continue;
                    var isSign = c.name.StartsWith("Sign") || c.name == "Stop Sign Kenney";
                    if (isSign)
                        positions.Add((c.position, c.rotation, c.name, c.name.IndexOf("Stop", System.StringComparison.OrdinalIgnoreCase) >= 0));
                    if (isSign)
                        Object.DestroyImmediate(c.gameObject);
                }
            }

            if (signsRoot == null) signsRoot = GetOrCreateFolder(city, "Traffic Signs");
            for (var i = 0; i < positions.Count; i++)
            {
                var entry = positions[i];
                var pf = entry.stop ? stopPrefab : (i % 2 == 0 ? stopPrefab : warnPrefab);
                PlacePrefab(signsRoot, pf, entry.p, entry.r, "Real_" + entry.name);
            }

            LogTest(6, "Scene: señales Kenney en mismos puntos. Play: rutas y spawn sin cambios.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 7 — Vegetation")]
        public static void Step07_Vegetation() => RunStep(7, () =>
        {
            var city = CityRoot;
            if (!city) return;
            var veg = FindDirect(city, "Kenney Vegetation");
            var treePrefab = Load(ScarlineRealKenneyPrefabFactory.TreeDefault);
            var bushPrefab = Load(ScarlineRealKenneyPrefabFactory.Bush);

            if (veg)
            {
                foreach (Transform c in veg)
                {
                    if (!c.name.StartsWith("Tree")) continue;
                    var p = c.position;
                    var r = c.rotation;
                    Object.DestroyImmediate(c.gameObject);
                    PlacePrefab(veg, treePrefab, p, r, "Real_" + c.name);
                }
            }

            var greens = FindDirect(city, "Green Zones");
            if (greens)
            {
                foreach (Transform c in greens)
                {
                    if (c.name.StartsWith("Green "))
                        HideRendererKeepCollider(c.gameObject);
                }

                foreach (var z in new[] { 28f, -28f })
                {
                    for (var j = -2; j <= 2; j++)
                    {
                        PlacePrefab(greens, bushPrefab,
                            new Vector3(j * 2.2f, 0f, z + 3.5f),
                            Quaternion.Euler(0f, j * 22f, 0f), $"Real_Bush_{z}_{j}");
                    }
                }
            }

            LogTest(7, "Game view: árboles/bushes Kenney. Play: sin colliders nuevos en vegetación.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 8 — Player Car")]
        public static void Step08_PlayerCar() => RunStep(8, () =>
        {
            var car = GameObject.Find("PlayerCar");
            if (!car) return;

            var pos = car.transform.position;
            var rot = car.transform.rotation;
            var box = car.GetComponent<BoxCollider>();

            foreach (Transform c in car.transform)
                Object.DestroyImmediate(c.gameObject);

            var prefab = Load(ScarlineRealKenneyPrefabFactory.PlayerHatchback);
            var bodyGo = (GameObject)PrefabUtility.InstantiatePrefab(prefab, car.transform);
            bodyGo.name = "Body";

            var profile = ScarlineCityLookSetup.EnsureProfile();
            if (profile)
                Scarline.ScarlineVehicleMaterialFix.FixHeroBody(bodyGo, profile);

            if (!car.GetComponent<ScarlineVehicleVisual>())
                car.AddComponent<ScarlineVehicleVisual>();

            car.transform.SetPositionAndRotation(pos, rot);
            if (box)
            {
                box.size = new Vector3(2.1f, 0.65f, 4.6f);
                box.center = new Vector3(0f, 0.45f, 0f);
            }

            LogTest(8,
                "Play: spawn en Player Start; velocímetro responde; ruedas sobre asfalto (no floating). BoxCollider del root intacto.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 9 — Traffic Cars")]
        public static void Step09_Traffic() => RunStep(9, () =>
        {
            var city = CityRoot;
            if (!city) return;
            ReplaceVehicleVisual(city, "Traffic Vehicle 1", ScarlineRealKenneyPrefabFactory.TrafficSedan, 0);
            ReplaceVehicleVisual(city, "Traffic Vehicle 2", ScarlineRealKenneyPrefabFactory.TrafficSedan, 1);
            LogTest(9, "Play: coches de tráfico circulan el loop; sin espectacular hundimiento en Y.");
        });

        [MenuItem("Scarline/Phase 1/Unify/Step 10 — Police Car")]
        public static void Step10_Police() => RunStep(10, () =>
        {
            var city = CityRoot;
            if (!city) return;
            ReplaceVehicleVisual(city, "Police Interceptor", ScarlineRealKenneyPrefabFactory.TrafficPolice, 2);
            RemoveRealContentLayerIfPresent();
            LogTest(10,
                "Play: provoca WANTED; policía persigue. CityWorld_Real eliminado si existía (duplicados).");
        });

        [MenuItem("Scarline/Phase 1/Unify/Run All Steps (1→10)")]
        public static void RunAllSteps()
        {
            Step01_MainRoad();
            Step02_SideRoads();
            Step03_Sidewalks();
            Step04_Buildings();
            Step05_Lamps();
            Step06_Signs();
            Step07_Vegetation();
            Step08_PlayerCar();
            Step09_Traffic();
            Step10_Police();
        }

        static void RunStep(int step, System.Action work)
        {
            if (EditorSceneManager.GetActiveScene().name != "MainRace")
                EditorSceneManager.OpenScene("Assets/Scarline/Scenes/MainRace.unity");

            ScarlineRealKenneyPrefabFactory.EnsureAll();
            work();
            var cityGo = GameObject.Find(Scarline.ScarlineWorldNames.CityRoot);
            ScarlineCityLookSetup.BindAndRepairCity(cityGo);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log($"Scarline Unify: paso {step} aplicado en MainRace.");
        }

        static void LogTest(int step, string instructions) =>
            Debug.Log($"[Scarline Unify — Prueba paso {step}] {instructions}");

        static GameObject Load(string path) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(path);

        static Transform FindDirect(Transform parent, string name)
        {
            foreach (Transform c in parent)
                if (c.name == name) return c;
            return null;
        }

        static Transform GetOrCreateFolder(Transform parent, string name)
        {
            var t = FindDirect(parent, name);
            if (t) return t;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static void ClearChildren(Transform t)
        {
            for (var i = t.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(t.GetChild(i).gameObject);
        }

        static void HideRendererKeepCollider(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                r.enabled = false;
        }

        static GameObject PlacePrefab(Transform parent, GameObject prefab, Vector3 worldPos, Quaternion rot, string name)
        {
            if (!prefab) return null;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = name;
            inst.transform.SetPositionAndRotation(worldPos, rot);
            return inst;
        }

        static void DisableKenneyRoadDuplicates()
        {
            var city = CityRoot;
            if (!city) return;
            var kenney = FindDirect(city, "Kenney Road Modules");
            if (!kenney) return;
            foreach (Transform c in kenney)
            {
                if (c.name.Contains("Straight"))
                    c.gameObject.SetActive(false);
            }
        }

        static void SwapPrefabInstances(Transform root, string namePrefix, string kenneyName, GameObject realPrefab,
            string newPrefix)
        {
            var buffer = new List<(Vector3 p, Quaternion r, string name)>();
            foreach (Transform c in root)
            {
                if (c.name.StartsWith(namePrefix) || c.name == kenneyName)
                    buffer.Add((c.position, c.rotation, c.name));
            }

            foreach (Transform c in root)
            {
                if (c.name.StartsWith(namePrefix) || c.name == kenneyName)
                    Object.DestroyImmediate(c.gameObject);
            }

            for (var i = 0; i < buffer.Count; i++)
                PlacePrefab(root, realPrefab, buffer[i].p, buffer[i].r, newPrefix + "_" + buffer[i].name);
        }

        static GameObject BuildBuildingVariant(string glbAssetPath, string fileName)
        {
            var mat = ScarlineKenneyMaterials.Commercial;
            var root = new GameObject(fileName);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(glbAssetPath);
            if (!asset) return root;
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            visual.name = "Visual";
            visual.transform.localScale = Vector3.one * ScarlineRealKenneyPrefabFactory.BuildingScale;
            if (mat) Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(visual, mat);
            var box = root.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 2.5f, 0f);
            box.size = new Vector3(8f, 5f, 8f);
            return root;
        }

        static void ReplaceVehicleVisual(Transform city, string vehicleName, string prefabPath, int trafficSeed)
        {
            Transform target = null;
            foreach (var t in city.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == vehicleName) target = t;
            }

            if (!target) return;

            var pos = target.position;
            var rot = target.rotation;
            var parent = target.parent;

            for (var i = target.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(target.GetChild(i).gameObject);

            var prefab = Load(prefabPath);
            if (!prefab) return;

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(prefab, target);
            visual.name = "KenneyVisual";
            target.SetPositionAndRotation(pos, rot);

            if (trafficSeed >= 0)
            {
                ScarlineTrafficMaterials.EnsureAll();
                var bodyMat = ScarlineTrafficMaterials.TrafficPalette.Length > 0
                    ? ScarlineTrafficMaterials.TrafficPalette[trafficSeed % ScarlineTrafficMaterials.TrafficPalette.Length]
                    : ScarlineTrafficMaterials.BodyBlue;
                Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(target.gameObject, bodyMat,
                    ScarlineTrafficMaterials.Cabin);
            }

            var body = ScarlineVehicleVisual.FindBodyTransform(target);
            if (body) ScarlineEditorVehicleFit.ApplyKenneyDriveAlignment(target);
        }

        static void RemoveRealContentLayerIfPresent() =>
            ScarlinePhase1ContentLayer.RemoveRealContentLayerMenu();

        public static void RunAllStepsBatch()
        {
            EditorSceneManager.OpenScene("Assets/Scarline/Scenes/MainRace.unity");
            RunAllSteps();
        }
    }
}
#endif