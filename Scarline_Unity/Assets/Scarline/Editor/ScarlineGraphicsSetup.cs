#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Rendering;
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
        const string SsaoFeaturePath = SettingsDir + "/Scarline-SSAO.asset";
        const string PostProcessDataPackagePath =
            "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";

        [MenuItem("Scarline/Apply PS5 Presentation (All)")]
        public static void ApplyPs5Presentation()
        {
            ScarlineHdriSetup.Ensure();
            ScarlineCityLookSetup.EnsureProfile();
            ApplyHighFidelity(forceRebuildVolume: true);
            ScarlineSceneFactory.RefreshMainRaceScene();
        }

        [MenuItem("Scarline/Apply High Fidelity Graphics (URP)")]
        public static void ApplyHighFidelity() => ApplyHighFidelity(forceRebuildVolume: false);

        public static void ApplyHighFidelity(bool forceRebuildVolume)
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
            PruneNullRendererFeatures(renderer);
            WireRendererPostAndSsao(renderer);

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
            ConfigureUrpAsset(urp);

            var volumeProfile = forceRebuildVolume ? RebuildVolumeProfileAsset() : EnsureVolumeProfileAsset();

            GraphicsSettings.defaultRenderPipeline = urp;
            QualitySettings.renderPipeline = urp;
            var ultra = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(ultra, true);
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance = 180f;

            EnsureGlobalVolume(volumeProfile);
            if (ScarlineHdriSetup.HdriSkybox)
                RenderSettings.skybox = ScarlineHdriSetup.HdriSkybox;
            else
                ScarlineCityMaterials.EnsureSkyboxOnly();

            EditorUtility.SetDirty(urp);
            EditorUtility.SetDirty(renderer);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Scarline: URP High Fidelity (post + SSAO + volumen) aplicado.");
        }

        static void ConfigureUrpAsset(UniversalRenderPipelineAsset urp)
        {
            var so = new SerializedObject(urp);
            so.FindProperty("m_RequireDepthTexture").boolValue = true;
            so.FindProperty("m_RequireOpaqueTexture").boolValue = false;
            so.FindProperty("m_ReflectionProbeBlending").boolValue = true;
            so.FindProperty("m_ReflectionProbeBoxProjection").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireRendererPostAndSsao(UniversalRendererData renderer)
        {
            var postData = AssetDatabase.LoadAssetAtPath<PostProcessData>(PostProcessDataPackagePath);
            if (postData)
            {
                var rendererSo = new SerializedObject(renderer);
                rendererSo.FindProperty("postProcessData").objectReferenceValue = postData;
                rendererSo.ApplyModifiedPropertiesWithoutUndo();
            }
            else
                Debug.LogWarning("Scarline: no se encontró PostProcessData del paquete URP; el bloom/ACES no funcionará en build.");

            PruneNullRendererFeatures(renderer);
            EnsureSsaoFeature(renderer);
        }

        static void PruneNullRendererFeatures(UniversalRendererData renderer)
        {
            if (!renderer)
                return;

            var rendererSo = new SerializedObject(renderer);
            var features = rendererSo.FindProperty("m_RendererFeatures");
            var map = rendererSo.FindProperty("m_RendererFeatureMap");
            if (features == null)
                return;

            for (var i = features.arraySize - 1; i >= 0; i--)
            {
                if (features.GetArrayElementAtIndex(i).objectReferenceValue != null)
                    continue;

                features.DeleteArrayElementAtIndex(i);
                if (map != null && i < map.arraySize)
                    map.DeleteArrayElementAtIndex(i);
            }

            rendererSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
        }

        static void EnsureSsaoFeature(UniversalRendererData renderer)
        {
            var ssao = AssetDatabase.LoadAssetAtPath<ScreenSpaceAmbientOcclusion>(SsaoFeaturePath);
            if (!ssao)
            {
                ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                ssao.name = "Scarline_SSAO";
                AssetDatabase.CreateAsset(ssao, SsaoFeaturePath);
            }

            var ssaoSo = new SerializedObject(ssao);
            var settings = ssaoSo.FindProperty("m_Settings");
            if (settings != null)
            {
                settings.FindPropertyRelative("Intensity").floatValue = 0.42f;
                settings.FindPropertyRelative("Radius").floatValue = 0.28f;
                settings.FindPropertyRelative("DirectLightingStrength").floatValue = 0.55f;
            }

            ssaoSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(ssao);

            var rendererSo = new SerializedObject(renderer);
            var features = rendererSo.FindProperty("m_RendererFeatures");
            var already = false;
            for (var i = 0; i < features.arraySize; i++)
            {
                if (features.GetArrayElementAtIndex(i).objectReferenceValue == ssao)
                {
                    already = true;
                    break;
                }
            }

            if (!already)
            {
                features.InsertArrayElementAtIndex(features.arraySize);
                features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = ssao;
                rendererSo.ApplyModifiedPropertiesWithoutUndo();
            }

            PruneNullRendererFeatures(renderer);
            EditorUtility.SetDirty(renderer);
        }

        static VolumeProfile EnsureVolumeProfileAsset()
        {
            var volumeProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (volumeProfile != null && VolumeProfileIsValid(volumeProfile))
                return volumeProfile;

            return RebuildVolumeProfileAsset();
        }

        static VolumeProfile RebuildVolumeProfileAsset()
        {
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath) != null)
                AssetDatabase.DeleteAsset(VolumeProfilePath);

            var profile = VolumeProfileFactory.CreateVolumeProfileAtPath(VolumeProfilePath);
            ConfigurePs5Volume(profile, saveAsset: true);
            return profile;
        }

        static void ConfigurePs5Volume(VolumeProfile profile, bool saveAsset)
        {
            var bloom = VolumeProfileFactory.CreateVolumeComponent<Bloom>(profile, true, false);
            bloom.intensity.Override(0.42f);
            bloom.threshold.Override(0.85f);
            bloom.scatter.Override(0.72f);
            bloom.highQualityFiltering.Override(true);

            var color = VolumeProfileFactory.CreateVolumeComponent<ColorAdjustments>(profile, true, false);
            color.postExposure.Override(0.28f);
            color.contrast.Override(18f);
            color.saturation.Override(26f);
            color.colorFilter.Override(new Color(1f, 0.97f, 0.92f));

            var vignette = VolumeProfileFactory.CreateVolumeComponent<Vignette>(profile, true, false);
            vignette.intensity.Override(0.2f);
            vignette.smoothness.Override(0.48f);

            var tonemap = VolumeProfileFactory.CreateVolumeComponent<Tonemapping>(profile, true, false);
            tonemap.mode.Override(TonemappingMode.ACES);

            var lift = VolumeProfileFactory.CreateVolumeComponent<LiftGammaGain>(profile, true, false);
            lift.lift.Override(new Vector4(1f, 1f, 1.02f, -0.02f));
            lift.gamma.Override(new Vector4(1.02f, 1f, 0.98f, 0f));
            lift.gain.Override(new Vector4(1.06f, 1.03f, 0.97f, 0f));

            var grain = VolumeProfileFactory.CreateVolumeComponent<FilmGrain>(profile, true, false);
            grain.intensity.Override(0.14f);
            grain.response.Override(0.65f);

            var chroma = VolumeProfileFactory.CreateVolumeComponent<ChromaticAberration>(profile, true, false);
            chroma.intensity.Override(0.06f);

            if (saveAsset)
            {
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
        }

        static bool VolumeProfileIsValid(VolumeProfile profile)
        {
            if (profile == null || profile.components == null || profile.components.Count == 0)
                return false;
            return profile.components.All(c => c != null);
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