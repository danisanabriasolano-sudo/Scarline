#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Scarline.City;

namespace Scarline.Editor
{
    /// <summary>Prefabs placeholder reemplazables para la zona urbana de prueba.</summary>
    public static class ScarlineUrbanTestZonePrefabFactory
    {
        public const string PrefabFolder = "Assets/Scarline/Prefabs/City";

        public const string BuildingPrefab = PrefabFolder + "/UrbanPlaceholder_Building.prefab";
        public const string StreetLampPrefab = PrefabFolder + "/UrbanPlaceholder_StreetLamp.prefab";
        public const string TrafficSignPrefab = PrefabFolder + "/UrbanPlaceholder_TrafficSign.prefab";
        public const string BarrierPrefab = PrefabFolder + "/UrbanPlaceholder_Barrier.prefab";
        public const string GreenZonePrefab = PrefabFolder + "/UrbanPlaceholder_GreenZone.prefab";
        public const string PlayerStartPrefab = PrefabFolder + "/UrbanMarker_PlayerStart.prefab";
        public const string GaragePrefab = PrefabFolder + "/UrbanMarker_Garage.prefab";
        public const string MissionPrefab = PrefabFolder + "/UrbanMarker_Mission.prefab";

        [MenuItem("Scarline/Urban Test Zone/Ensure Placeholder Prefabs")]
        public static void EnsureAll()
        {
            EnsureFolder("Assets/Scarline", "Prefabs");
            if (!AssetDatabase.IsValidFolder(PrefabFolder))
                AssetDatabase.CreateFolder("Assets/Scarline/Prefabs", "City");

            var facA = ScarlineCityMaterials.FacadeA;
            var facB = ScarlineCityMaterials.FacadeB;
            var lamp = ScarlineCityMaterials.StreetLamp;
            var park = ScarlineCityMaterials.Park;
            var lane = ScarlineCityMaterials.LaneLine;
            var glass = ScarlineCityMaterials.Glass;

            SaveIfMissing(BuildingPrefab, () => BuildBuilding(facA, 18f, 22f, 16f));
            SaveIfMissing(PrefabFolder + "/UrbanPlaceholder_Building_B.prefab",
                () => BuildBuilding(facB ?? facA, 15f, 16f, 14f));
            SaveIfMissing(StreetLampPrefab, () => BuildStreetLamp(lamp));
            SaveIfMissing(TrafficSignPrefab, () => BuildTrafficSign(lamp, lane, glass));
            SaveIfMissing(BarrierPrefab, () => BuildBarrier());
            SaveIfMissing(GreenZonePrefab, () => BuildGreenPatch(park));
            SaveIfMissing(PlayerStartPrefab, () => BuildMarker(ScarlineUrbanZoneRole.PlayerStart, lane));
            SaveIfMissing(GaragePrefab, () => BuildGarageMarker(facA, glass));
            SaveIfMissing(MissionPrefab, () => BuildMarker(ScarlineUrbanZoneRole.Mission, glass));

            AssetDatabase.SaveAssets();
            Debug.Log("Scarline: prefabs urbanos de prueba listos en " + PrefabFolder);
        }

        static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
                AssetDatabase.CreateFolder(parent, child);
        }

        static void SaveIfMissing(string path, System.Func<GameObject> build)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path))
                return;

            var root = build();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static GameObject BuildBuilding(Material facade, float w, float h, float d)
        {
            var root = new GameObject("UrbanPlaceholder_Building");
            var body = Primitive(root.transform, "Facade", PrimitiveType.Cube, facade, true);
            body.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
            body.transform.localScale = new Vector3(w, h, d);
            return root;
        }

        static GameObject BuildStreetLamp(Material lampMat)
        {
            var root = new GameObject("UrbanPlaceholder_StreetLamp");
            var pole = Primitive(root.transform, "Pole", PrimitiveType.Cube, lampMat, false);
            pole.transform.localPosition = new Vector3(0f, 3.2f, 0f);
            pole.transform.localScale = new Vector3(0.2f, 6.4f, 0.2f);
            var head = Primitive(root.transform, "Head", PrimitiveType.Cube, lampMat, false);
            head.transform.localPosition = new Vector3(0f, 6.55f, 0.35f);
            head.transform.localScale = new Vector3(0.5f, 0.22f, 0.85f);

            var lightGo = new GameObject("PointLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 6.5f, 0.45f);
            var pl = lightGo.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.range = 22f;
            pl.intensity = 1.1f;
            pl.color = new Color(1f, 0.9f, 0.72f);
            pl.shadows = LightShadows.Soft;
            return root;
        }

        static GameObject BuildTrafficSign(Material poleMat, Material signMat, Material accent)
        {
            var root = new GameObject("UrbanPlaceholder_TrafficSign");
            var pole = Primitive(root.transform, "Pole", PrimitiveType.Cube, poleMat, false);
            pole.transform.localPosition = new Vector3(0f, 1.8f, 0f);
            pole.transform.localScale = new Vector3(0.14f, 3.6f, 0.14f);
            var plate = Primitive(root.transform, "SignPlate", PrimitiveType.Cube, signMat ?? accent, false);
            plate.transform.localPosition = new Vector3(0f, 3.35f, 0f);
            plate.transform.localScale = new Vector3(0.9f, 0.9f, 0.08f);
            return root;
        }

        static GameObject BuildBarrier()
        {
            var root = new GameObject("UrbanPlaceholder_Barrier");
            var mat = Mat(new Color(1f, 0.45f, 0.08f));
            var baseBar = Primitive(root.transform, "Base", PrimitiveType.Cube, mat, true);
            baseBar.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            baseBar.transform.localScale = new Vector3(1.8f, 0.9f, 0.35f);
            var stripe = Primitive(root.transform, "Stripe", PrimitiveType.Cube, Mat(Color.white), false);
            stripe.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            stripe.transform.localScale = new Vector3(1.82f, 0.25f, 0.36f);
            return root;
        }

        static GameObject BuildGreenPatch(Material park)
        {
            var root = new GameObject("UrbanPlaceholder_GreenZone");
            var patch = Primitive(root.transform, "Grass", PrimitiveType.Cube, park, true);
            patch.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            patch.transform.localScale = new Vector3(12f, 0.16f, 10f);
            return root;
        }

        static GameObject BuildMarker(ScarlineUrbanZoneRole role, Material accent)
        {
            var root = new GameObject(role == ScarlineUrbanZoneRole.PlayerStart ? "UrbanMarker_PlayerStart" : "UrbanMarker_Mission");
            var marker = root.AddComponent<ScarlineUrbanZoneMarker>();
            marker.role = role;
            marker.forward = role == ScarlineUrbanZoneRole.PlayerStart ? Vector3.right : Vector3.forward;

            var pillar = Primitive(root.transform, "Visual", PrimitiveType.Cylinder, accent, false);
            pillar.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            pillar.transform.localScale = new Vector3(0.55f, 0.65f, 0.55f);
            return root;
        }

        static GameObject BuildGarageMarker(Material facade, Material door)
        {
            var root = new GameObject("UrbanMarker_Garage");
            var marker = root.AddComponent<ScarlineUrbanZoneMarker>();
            marker.role = ScarlineUrbanZoneRole.Garage;
            marker.forward = Vector3.right;

            var shell = Primitive(root.transform, "GarageShell", PrimitiveType.Cube, facade, true);
            shell.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            shell.transform.localScale = new Vector3(8f, 4.4f, 6f);
            var opening = Primitive(root.transform, "Door", PrimitiveType.Cube, door ?? facade, false);
            opening.transform.localPosition = new Vector3(0f, 1.2f, 3.02f);
            opening.transform.localScale = new Vector3(4.2f, 2.4f, 0.12f);
            return root;
        }

        static GameObject Primitive(Transform parent, string name, PrimitiveType type, Material mat, bool collider)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(parent, false);
            if (mat) g.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static Material Mat(Color c)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(sh);
            m.SetColor("_BaseColor", c);
            return m;
        }
    }
}
#endif