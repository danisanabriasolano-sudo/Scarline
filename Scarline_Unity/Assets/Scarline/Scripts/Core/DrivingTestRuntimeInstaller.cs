using Scarline.Vehicles;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace Scarline.Core
{
    /// <summary>Fase 1: en DrivingTest, monta coche + cámara si la escena está vacía.</summary>
    public static class DrivingTestRuntimeInstaller
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.name.Contains("DrivingTest"))
                return;

            EnsureLighting();
            EnsureGround();
            var car = EnsurePlayerCar();
            EnsureChaseCamera(car.transform);
            Debug.Log("SCARLINE DrivingTest: listo. WASD conducir, Espacio freno, R reset.");
        }

        static void EnsureLighting()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (light.type == LightType.Directional)
                {
                    light.intensity = 1.1f;
                    return;
                }
            }

            var sun = new GameObject("Directional Light");
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.1f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        static void EnsureGround()
        {
            var ground = GameObject.Find("[PLACEHOLDER] TestGround");
            if (!ground)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "[PLACEHOLDER] TestGround";
                ground.transform.localScale = new Vector3(8f, 1f, 8f);
            }

            var r = ground.GetComponent<Renderer>();
            if (r)
                r.sharedMaterial = CreateLit(new Color(0.35f, 0.38f, 0.42f));
        }

        static GameObject EnsurePlayerCar()
        {
            var existing = GameObject.Find("PlayerCar");
            if (existing)
                return existing;

            var spawn = GameObject.Find("[PLACEHOLDER] PlayerSpawn");
            var pos = spawn ? spawn.transform.position : new Vector3(0f, 0.5f, 0f);

            var car = new GameObject("PlayerCar");
            car.transform.position = pos;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(car.transform, false);
            body.transform.localScale = new Vector3(1.8f, 0.6f, 4f);
            body.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            Object.Destroy(body.GetComponent<Collider>());

            var rb = car.AddComponent<Rigidbody>();
            rb.mass = 1200f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            car.AddComponent<BoxCollider>().size = new Vector3(1.9f, 0.7f, 4.1f);
            car.AddComponent<VehicleController>();

            var mr = body.GetComponent<Renderer>();
            if (mr)
                mr.sharedMaterial = CreateLit(new Color(0.15f, 0.35f, 0.72f));

            return car;
        }

        static void EnsureChaseCamera(Transform target)
        {
            var camGo = Camera.main ? Camera.main.gameObject : new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            if (!camGo.TryGetComponent<AudioListener>(out _))
                camGo.AddComponent<AudioListener>();

            var cam = camGo.GetComponent<Camera>();
            if (!cam) cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;

            var data = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (!data) data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;

            var chase = camGo.GetComponent<ScarlineChaseCamera>() ?? camGo.AddComponent<ScarlineChaseCamera>();
            chase.SetTarget(target);
            chase.offset = new Vector3(0f, 3.5f, -9f);
            chase.fovBase = 55f;
        }

        static Material CreateLit(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit")
                         ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            var m = new Material(shader);
            m.SetColor("_BaseColor", color);
            return m;
        }
    }
}