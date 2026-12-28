#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    /// <summary>Prefabs Kenney CC0 con escala medida, materiales URP y collider de apoyo.</summary>
    public static class ScarlineRealKenneyPrefabFactory
    {
        public const string Folder = "Assets/Scarline/Prefabs/City/Real";

        public const string RoadStraight = Folder + "/Real_Road_Straight.prefab";
        public const string RoadCrossroad = Folder + "/Real_Road_Crossroad.prefab";
        public const string RoadSideWalk = Folder + "/Real_Road_Sidewalk.prefab";
        public const string StreetLamp = Folder + "/Real_StreetLamp.prefab";
        public const string SignStop = Folder + "/Real_Sign_Stop.prefab";
        public const string SignWarning = Folder + "/Real_Sign_Warning.prefab";
        public const string TreeDefault = Folder + "/Real_Tree_Default.prefab";
        public const string Bush = Folder + "/Real_Plant_Bush.prefab";
        public const string Barrier = Folder + "/Real_Barrier.prefab";
        public const string BuildingLowDetail = Folder + "/Real_Building_LowDetail.prefab";
        public const string TrafficSedan = Folder + "/Real_Traffic_Sedan.prefab";
        public const string TrafficPolice = Folder + "/Real_Traffic_Police.prefab";
        public const string PlayerHatchback = Folder + "/Real_Player_Hatchback.prefab";

        public const float RoadScale = 2.05f;
        public const float PropScale = 2.1f;
        public const float BuildingScale = 2.0f;
        public const float TrafficScale = 2.35f;
        public const float PoliceScale = 2.4f;
        public const float PlayerScale = 2.25f;

        [MenuItem("Scarline/Phase 1/Unify/Ensure Real Kenney Prefabs")]
        public static void EnsureAll()
        {
            ScarlinePhase1AssetImport.ImportKenneyAndMaterials();
            EnsureFolder();
            var kenney = ScarlineKenneyMaterials.Commercial;
            var industrial = ScarlineKenneyMaterials.Industrial;

            SavePrefab(RoadStraight, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/road-straight.glb", RoadScale, kenney, true, 0.14f));
            SavePrefab(RoadCrossroad, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/road-crossroad.glb", RoadScale, kenney, true, 0.16f));
            SavePrefab(RoadSideWalk, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/road-side.glb", RoadScale, kenney, true, 0.12f));
            SavePrefab(StreetLamp, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/light-curved.glb", PropScale, kenney, false, 0f));
            SavePrefab(SignStop, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/road-sign-stop.glb", PropScale, kenney, false, 0f));
            SavePrefab(SignWarning, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/road-sign-warning.glb", PropScale, kenney, false, 0f));
            SavePrefab(TreeDefault, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.NatureRoot}/tree_default.glb", 1.75f, kenney, false, 0f));
            SavePrefab(Bush, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.NatureRoot}/plant_bush.glb", 1.35f, kenney, false, 0f));
            SavePrefab(Barrier, BuildGlbSegment(
                $"{ScarlineKenneyGlbImport.RoadRoot}/construction-barrier.glb", PropScale, kenney, false, 0f));
            SavePrefab(BuildingLowDetail, BuildGlbSegment(
                ScarlineKenneyCityImport.CommercialPath("low-detail-building-c"), BuildingScale,
                kenney ?? industrial, true, 0.2f));

            SavePrefab(TrafficSedan, BuildVehicle(
                ScarlineKenneyVehicleImport.SedanGlb, TrafficScale, true));
            SavePrefab(TrafficPolice, BuildVehicle(
                ScarlineKenneyVehicleImport.PoliceGlb, PoliceScale, true));
            SavePrefab(PlayerHatchback, BuildPlayerBody(
                $"{ScarlineKenneyGlbImport.CarRoot}/hatchback-sports.glb", PlayerScale));

            AssetDatabase.SaveAssets();
            Debug.Log("Scarline: prefabs reales en " + Folder);
        }

        public static float RoadStraightStepWorld =>
            MeasureHorizontalSpan(RoadStraight, true) > 0.5f
                ? MeasureHorizontalSpan(RoadStraight, true)
                : 8.2f;

        public static float RoadStraightStepWorldZ =>
            MeasureHorizontalSpan(RoadStraight, false) > 0.5f
                ? MeasureHorizontalSpan(RoadStraight, false)
                : 8.2f;

        static float MeasureHorizontalSpan(string prefabPath, bool alongLocalX)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (!prefab) return 0f;
            var temp = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                var filters = temp.GetComponentsInChildren<MeshFilter>();
                if (filters.Length == 0) return 0f;
                var b = new Bounds(temp.transform.position, Vector3.zero);
                var first = true;
                foreach (var f in filters)
                {
                    if (!f.sharedMesh) continue;
                    var wb = f.transform.TransformBounds(f.sharedMesh.bounds);
                    if (first)
                    {
                        b = wb;
                        first = false;
                    }
                    else b.Encapsulate(wb);
                }

                return alongLocalX ? b.size.x : b.size.z;
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }
        }

        static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scarline/Prefabs/City"))
                AssetDatabase.CreateFolder("Assets/Scarline/Prefabs", "City");
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Scarline/Prefabs/City", "Real");
        }

        static GameObject BuildGlbSegment(string glbPath, float scale, Material mat, bool collider, float colliderHeight)
        {
            var asset = ScarlineKenneyGlbImport.LoadGlb(glbPath);
            if (!asset)
            {
                Debug.LogWarning("Scarline: falta " + glbPath);
                return new GameObject("Missing_" + System.IO.Path.GetFileNameWithoutExtension(glbPath));
            }

            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(glbPath));
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            visual.name = "Visual";
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * scale;
            if (mat) Scarline.ScarlineUrpMaterialUtil.ApplyToAllRenderers(visual, mat);

            if (collider)
                AddFootprintBoxCollider(root, visual.transform, colliderHeight);

            return root;
        }

        static GameObject BuildVehicle(string glbPath, float scale, bool trafficMaterials)
        {
            var asset = ScarlineKenneyGlbImport.LoadGlb(glbPath);
            var root = new GameObject("VehicleRoot");
            if (!asset) return root;

            var body = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            body.name = "Body";
            body.transform.localScale = Vector3.one * scale;

            ScarlineTrafficMaterials.EnsureAll();
            if (trafficMaterials)
                Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root,
                    ScarlineTrafficMaterials.BodyBlue, ScarlineTrafficMaterials.Cabin);

            foreach (var rb in body.GetComponentsInChildren<Rigidbody>(true))
                Object.DestroyImmediate(rb);
            foreach (var col in body.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);

            ScarlineEditorVehicleFit.GroundBodyLocalY(root.transform, body.transform);
            return root;
        }

        static GameObject BuildPlayerBody(string glbPath, float scale)
        {
            var asset = ScarlineKenneyGlbImport.LoadGlb(glbPath);
            var root = new GameObject("Body");
            if (!asset) return root;

            var mesh = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
            mesh.name = "Mesh";
            mesh.transform.localScale = Vector3.one * scale;
            ScarlineHeroVehicleMaterials.Ensure();

            foreach (var rb in mesh.GetComponentsInChildren<Rigidbody>(true))
                Object.DestroyImmediate(rb);
            foreach (var col in mesh.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);

            root.transform.localRotation = Quaternion.Euler(0f,
                Scarline.Vehicles.ScarlineVehicleVisual.GltfDriveYawDegrees, 0f);
            ScarlineEditorVehicleFit.GroundBodyLocalY(root.transform, mesh.transform);
            return root;
        }

        static void AddFootprintBoxCollider(GameObject root, Transform visual, float height)
        {
            var renderers = visual.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            var b = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);

            var box = root.AddComponent<BoxCollider>();
            var localCenter = root.transform.InverseTransformPoint(b.center);
            var localSize = root.transform.InverseTransformVector(b.size);
            box.center = localCenter;
            box.size = new Vector3(Mathf.Abs(localSize.x), Mathf.Max(height, Mathf.Abs(localSize.y)), Mathf.Abs(localSize.z));
        }

        static void SavePrefab(string path, GameObject root)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }

    internal static class ScarlineEditorVehicleFit
    {
        public static void GroundBodyLocalY(Transform relativeTo, Transform meshRoot = null)
        {
            meshRoot ??= relativeTo;
            if (!meshRoot) return;
            var minLocalY = float.PositiveInfinity;
            foreach (var f in meshRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (!f.sharedMesh) continue;
                var meshBounds = f.sharedMesh.bounds;
                for (var ix = -1; ix <= 1; ix += 2)
                for (var iy = -1; iy <= 1; iy += 2)
                for (var iz = -1; iz <= 1; iz += 2)
                {
                    var c = meshBounds.center + Vector3.Scale(meshBounds.extents, new Vector3(ix, iy, iz));
                    var local = relativeTo.InverseTransformPoint(f.transform.TransformPoint(c));
                    if (local.y < minLocalY) minLocalY = local.y;
                }
            }

            if (float.IsPositiveInfinity(minLocalY)) return;
            var lp = relativeTo.localPosition;
            relativeTo.localPosition = new Vector3(lp.x, lp.y - minLocalY + 0.05f, lp.z);
        }

        public static void ApplyKenneyDriveAlignment(Transform vehicleRoot)
        {
            if (!vehicleRoot) return;
            var body = Scarline.Vehicles.ScarlineVehicleVisual.FindBodyTransform(vehicleRoot);
            if (!body) return;
            body.localRotation = Quaternion.Euler(0f, Scarline.Vehicles.ScarlineVehicleVisual.GltfDriveYawDegrees, 0f);
            GroundBodyLocalY(body);
        }
    }

    internal static class TransformBoundsUtil
    {
        public static Bounds TransformBounds(this Transform t, Bounds localBounds)
        {
            var center = t.TransformPoint(localBounds.center);
            var ext = localBounds.extents;
            var worldExt = new Vector3(
                Mathf.Abs(t.lossyScale.x * ext.x),
                Mathf.Abs(t.lossyScale.y * ext.y),
                Mathf.Abs(t.lossyScale.z * ext.z));
            return new Bounds(center, worldExt * 2f);
        }
    }
}
#endif