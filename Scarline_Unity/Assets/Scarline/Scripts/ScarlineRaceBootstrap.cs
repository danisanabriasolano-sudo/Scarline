using UnityEngine;

namespace Scarline
{
    public class ScarlineRaceBootstrap : MonoBehaviour
    {
        [Header("Optional hero mesh (drag GLB import)")]
        public GameObject heroVehiclePrefab;

        public Texture2D asphaltAlbedo;
        public Texture2D asphaltNormal;

        [Header("URP materials (auto-assigned in editor)")]
        public Material groundMaterial;
        public Material roadMaterial;
        public Material kerbMaterial;
        public Material policeMaterial;

        [Header("City look (textures Kenney + calles)")]
        public ScarlineCityLookProfile cityLookProfile;

        void Start()
        {
            EnsureLighting();
            RepairCityMaterials();
            ScarlineRaceWorldBuilder.BuildWorld(this, playMode: true);
            ApplySceneLighting();

            var car = ScarlinePlayerLocator.FindPlayerCar();
            if (car)
            {
                ScarlineCityGameplayWire.Wire(car);
                SetupCamera(car.transform);
            }
            else
                SetupCamera(FindFallbackCameraTarget());
        }

        static Transform FindFallbackCameraTarget()
        {
            var city = GameObject.Find(ScarlineWorldNames.CityRoot);
            if (city) return city.transform;
            return null;
        }

        void ApplySceneLighting()
        {
            var dir = FindFirstObjectByType<Light>();
            if (dir && dir.type == LightType.Directional)
            {
                dir.intensity = 1.45f;
                dir.color = new Color(1f, 0.95f, 0.88f);
                dir.shadows = LightShadows.Soft;
                RenderSettings.sun = dir;
            }
        }

        void RepairCityMaterials()
        {
            cityLookProfile ??= Resources.Load<ScarlineCityLookProfile>("ScarlineCityLookProfile");

            var city = GameObject.Find(ScarlineWorldNames.CityRoot);
            if (!city) return;

            var repair = city.GetComponent<ScarlineCityMaterialRepair>();
            if (!repair) repair = city.AddComponent<ScarlineCityMaterialRepair>();
            if (!cityLookProfile && repair.profile)
                cityLookProfile = repair.profile;
            else if (cityLookProfile)
                repair.profile = cityLookProfile;
            repair.Apply();
        }

        void EnsureLighting()
        {
            if (!RenderSettings.skybox)
            {
                var sky = Resources.Load<Material>("Skybox");
                if (sky) RenderSettings.skybox = sky;
            }

            if (RenderSettings.skybox)
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;

            RenderSettings.sun ??= CreateSun();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.32f, 0.34f, 0.36f);
            RenderSettings.ambientGroundColor = new Color(0.08f, 0.1f, 0.09f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0018f;
            RenderSettings.fogColor = new Color(0.58f, 0.68f, 0.82f);
        }

        Light CreateSun()
        {
            var existing = GameObject.Find("Sun");
            if (existing && existing.TryGetComponent<Light>(out var existingLight))
                return existingLight;

            var go = new GameObject("Sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.35f;
            light.shadows = LightShadows.Soft;
            go.transform.rotation = Quaternion.Euler(42f, -58f, 0f);
            return light;
        }

        void SetupCamera(Transform target)
        {
            var camGo = GameObject.Find("ChaseCamera");
            if (!camGo) camGo = GameObject.FindWithTag("MainCamera");
            if (!camGo)
            {
                camGo = new GameObject("ChaseCamera");
                camGo.AddComponent<Camera>();
            }

            camGo.SetActive(true);
            camGo.tag = "MainCamera";

            if (!camGo.TryGetComponent<AudioListener>(out _))
            {
                foreach (var listener in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                    Object.Destroy(listener);
                camGo.AddComponent<AudioListener>();
            }

            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (cam.gameObject == camGo) continue;
                cam.enabled = false;
            }

            var camera = camGo.GetComponent<Camera>();
            if (camera) camera.enabled = true;

            ScarlineStartup.MakeCameraBuildSafe(camera);

            var chase = camGo.GetComponent<ScarlineChaseCamera>();
            if (!chase) chase = camGo.AddComponent<ScarlineChaseCamera>();

            if (target)
            {
                chase.SetTarget(target);
                camGo.transform.position = target.position + new Vector3(0f, 6f, -12f);
            }
        }
    }
}