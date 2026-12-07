#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scarline.Editor
{
    public static class ScarlineGraphicsSetup
    {
        const string SettingsDir = "Assets/Scarline/Settings";
        const string UrpAssetPath = SettingsDir + "/URP-Scarline-HighFidelity.asset";
        const string RendererPath = SettingsDir + "/URP-Scarline-ForwardRenderer.asset";
        const string VolumeProfilePath = SettingsDir + "/Scarline-VolumeProfile.asset";

        [MenuItem("Scarline/Apply High Fidelity Graphics (URP)")]
        public static void ApplyHighFidelity()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scarline"))
            {
                EditorUtility.DisplayDialog("Scarline", "Falta Assets/Scarline.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder(SettingsDir))
                AssetDatabase.CreateFolder("Assets/Scarline", "Settings");

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (!renderer)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name = "URP-Scarline-ForwardRenderer";
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            renderer.renderingMode = RenderingMode.ForwardPlus;

            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (!urp)
            {
                urp = UniversalRenderPipelineAsset.Create(renderer);
                urp.name = "URP-Scarline-HighFidelity";
                AssetDatabase.CreateAsset(urp, UrpAssetPath);
            }

            AssignRendererList(urp, renderer);
            urp.supportsHDR = true;
            urp.msaaSampleCount = (int)MsaaQuality._4x;
            urp.renderScale = 1f;
            urp.shadowDistance = 180f;
            urp.mainLightShadowmapResolution = 4096;
            urp.shadowCascadeCount = 4;

            var volumeProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (!volumeProfile)
            {
                volumeProfile = BuildVolumeProfile();
                AssetDatabase.CreateAsset(volumeProfile, VolumeProfilePath);
            }

            GraphicsSettings.defaultRenderPipeline = urp;
            QualitySettings.renderPipeline = urp;
            var ultra = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(ultra, true);
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance = 180f;

            EnsureGlobalVolume(volumeProfile);

            EditorUtility.SetDirty(urp);
            EditorUtility.SetDirty(renderer);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Scarline: URP High Fidelity aplicado.");
        }

        static void AssignRendererList(UniversalRenderPipelineAsset urp, ScriptableRendererData renderer)
        {
            var so = new SerializedObject(urp);
            var list = so.FindProperty("m_RendererDataList");
            list.ClearArray();
            list.InsertArrayElementAtIndex(0);
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static VolumeProfile BuildVolumeProfile()
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.28f);
            bloom.threshold.Override(1.05f);

            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.15f);
            color.contrast.Override(12f);
            color.saturation.Override(18f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);

            var tonemap = profile.Add<Tonemapping>(true);
            tonemap.mode.Override(TonemappingMode.ACES);

            return profile;
        }

        static void EnsureGlobalVolume(VolumeProfile profile)
        {
            var existing = GameObject.Find("ScarlineGlobalVolume");
            if (!existing)
                existing = new GameObject("ScarlineGlobalVolume");

            var volume = existing.GetComponent<Volume>() ?? existing.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = profile;

            if (!existing.GetComponent<Scarline.ScarlineGraphicsRuntime>())
                existing.AddComponent<Scarline.ScarlineGraphicsRuntime>();

            EditorUtility.SetDirty(existing);
        }
    }
}
#endif