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
            if (!GameObject.Find(ScarlineWorldNames.CityRoot))
                ScarlineRaceWorldBuilder.BuildWorld(this, playMode: true);
            RepairCityMaterials();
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
                dir.intensity = 1.08f;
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
                var sky = Resources.Load<Material>("SkyboxCity") ?? Resources.Load<Material>("Skybox");
                if (sky) RenderSettings.skybox = sky;
            }

            RenderSettings.sun ??= CreateSun();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.06f;
            RenderSettings.reflectionIntensity = 0.92f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.001f;
            RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.84f);
            ScarlineCinematicLook.Apply();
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
            light.intensity = 1.08f;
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