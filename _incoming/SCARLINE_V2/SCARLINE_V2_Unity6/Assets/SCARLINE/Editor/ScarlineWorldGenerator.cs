#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scarline.Vehicle;
using Scarline.AI;
using Scarline.World;
using System.IO;

namespace Scarline.Editor
{
    public static class ScarlineWorldGenerator
    {
        [MenuItem("SCARLINE/World/Generate V2 Prototype")]
        public static void Generate()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var world = new GameObject("SCARLINE_WORLD_V2");

            Material asphalt = MakeMat("M_Asphalt", new Color(.075f,.08f,.085f));
            Material concrete = MakeMat("M_Concrete", new Color(.38f,.4f,.42f));
            Material glass = MakeMat("M_Glass", new Color(.035f,.12f,.17f));
            Material lane = MakeMat("M_RoadPaint", new Color(.88f,.82f,.62f));
            Material red = MakeMat("M_Car_Red", new Color(.62f,.025f,.018f));
            Material blue = MakeMat("M_Car_Blue", new Color(.025f,.09f,.48f));
            Material white = MakeMat("M_Police_White", new Color(.82f,.84f,.86f));

            // Central highway and broad cross-city boulevard
            Cube("Highway_4Lane", new Vector3(0,-.15f,0), new Vector3(28,.3f,620), asphalt, world.transform);
            Cube("Boulevard_6Lane", new Vector3(0,-.12f,0), new Vector3(620,.3f,28), asphalt, world.transform);
            for (int z=-295; z<=295; z+=14)
            {
                Cube("Highway_Dash", new Vector3(0,.015f,z), new Vector3(.22f,.025f,6f), lane, world.transform);
                Cube("Highway_Dash_Left", new Vector3(-7,.015f,z), new Vector3(.18f,.025f,6f), lane, world.transform);
                Cube("Highway_Dash_Right", new Vector3(7,.015f,z), new Vector3(.18f,.025f,6f), lane, world.transform);
            }
            for (int x=-295; x<=295; x+=14)
                Cube("Boulevard_Dash", new Vector3(x,.015f,0), new Vector3(6f,.025f,.22f), lane, world.transform);

            // City blocks in a grid; leave road corridors free
            Random.InitState(42);
            for (int x=-12; x<=12; x++)
            for (int z=-12; z<=12; z++)
            {
                if (Mathf.Abs(x) <= 1 || Mathf.Abs(z) <= 1) continue;
                float width = Random.Range(11f,17f);
                float depth = Random.Range(11f,17f);
                float height = Random.Range(14f,62f);
                Vector3 center = new Vector3(x*23f, height*.5f, z*23f);
                GameObject building = Cube("Building_Block", center, new Vector3(width,height,depth), concrete, world.transform);
                if (Random.value > .2f)
                {
                    Cube("Facade_Glass", center + new Vector3(0,0,-depth*.505f), new Vector3(width*.78f,height*.82f,.08f), glass, building.transform);
                    Cube("Facade_Glass_Side", center + new Vector3(width*.505f,0,0), new Vector3(.08f,height*.82f,depth*.78f), glass, building.transform);
                }
            }

            // Streetlights along highway
            for (int z=-280; z<=280; z+=35)
            {
                StreetLight(new Vector3(-16,0,z), world.transform);
                StreetLight(new Vector3(16,0,z), world.transform);
            }

            GameObject player = Vehicle("PLAYER_VEHICLE_PLACEHOLDER", new Vector3(0,1.05f,-90), red, world.transform);
            Rigidbody playerBody = player.AddComponent<Rigidbody>();
            playerBody.mass = 1450f;
            player.AddComponent<ScarlineVehicleController>();

            GameObject traffic = Vehicle("TRAFFIC_VEHICLE_PLACEHOLDER", new Vector3(-9,1.05f,-130), blue, world.transform);
            var route = new Transform[4];
            Vector3[] routePos = { new(-9,1.05f,-130), new(-9,1.05f,130), new(9,1.05f,130), new(9,1.05f,-130) };
            for (int i=0;i<route.Length;i++)
            {
                var wp = new GameObject("Traffic_Waypoint_"+i);
                wp.transform.position = routePos[i];
                wp.transform.SetParent(world.transform);
                route[i] = wp.transform;
            }
            traffic.AddComponent<ScarlineWaypointDriver>().SetRoute(route);

            GameObject police = Vehicle("POLICE_VEHICLE_PLACEHOLDER", new Vector3(9,1.05f,-155), white, world.transform);
            police.AddComponent<ScarlinePolicePursuit>();

            Camera cam = Camera.main;
            cam.transform.position = player.transform.position + new Vector3(0,5,-10);
            cam.gameObject.AddComponent<ScarlineFollowCamera>().SetTarget(player.transform);

            var bootstrap = world.AddComponent<ScarlineWorldBootstrap>();
            var so = new SerializedObject(bootstrap);
            so.FindProperty("player").objectReferenceValue = player.GetComponent<ScarlineVehicleController>();
            so.FindProperty("gameplayCamera").objectReferenceValue = cam;
            so.FindProperty("policeUnits").arraySize = 1;
            so.FindProperty("policeUnits").GetArrayElementAtIndex(0).objectReferenceValue = police.GetComponent<ScarlinePolicePursuit>();
            so.ApplyModifiedProperties();

            RenderSettings.ambientLight = new Color(.48f,.5f,.54f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.56f,.62f,.69f);
            RenderSettings.fogDensity = .0015f;
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun) { sun.transform.rotation = Quaternion.Euler(48,-32,0); sun.intensity=1.15f; }

            Directory.CreateDirectory("Assets/SCARLINE/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/SCARLINE/Scenes/SCARLINE_City_Prototype.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("SCARLINE V2 city prototype generated. Import licensed art assets to replace placeholders.");
        }

        static Material MakeMat(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            var mat = new Material(shader) { name = name, color = color };
            return mat;
        }

        static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            go.transform.SetParent(parent, true);
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        static GameObject Vehicle(string name, Vector3 position, Material bodyMaterial, Transform parent)
        {
            var car = new GameObject(name);
            car.transform.position = position;
            car.transform.SetParent(parent, true);
            Cube("Body", car.transform.position, new Vector3(2f,.62f,4.4f), bodyMaterial, car.transform);
            Cube("Cabin", car.transform.position + new Vector3(0,.58f,-.2f), new Vector3(1.58f,.72f,2f), MakeMat("M_WindowTint", new Color(.025f,.055f,.07f)), car.transform);
            for (int sx=-1;sx<=1;sx+=2)
            for (int sz=-1;sz<=1;sz+=2)
            {
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Wheel_Placeholder";
                wheel.transform.SetParent(car.transform, false);
                wheel.transform.localPosition = new Vector3(sx*1.03f,-.24f,sz*1.32f);
                wheel.transform.localRotation = Quaternion.Euler(0,0,90);
                wheel.transform.localScale = new Vector3(.42f,.19f,.42f);
            }
            return car;
        }

        static void StreetLight(Vector3 p, Transform parent)
        {
            Material metal = MakeMat("M_StreetlightMetal", new Color(.12f,.13f,.14f));
            Cube("Streetlight_Pole", p + new Vector3(0,4,0), new Vector3(.18f,8f,.18f), metal, parent);
            Cube("Streetlight_Arm", p + new Vector3(1.1f,7.8f,0), new Vector3(2.2f,.14f,.14f), metal, parent);
            var lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name = "Streetlight_Lamp";
            lamp.transform.position = p + new Vector3(2.05f,7.7f,0);
            lamp.transform.localScale = Vector3.one*.32f;
            lamp.transform.SetParent(parent, true);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 13f;
            light.intensity = .8f;
        }
    }
}
#endif
