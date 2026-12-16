#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineCinematicMaterials
    {
        [MenuItem("Scarline/Apply Cinematic Look (All)")]
        public static void ApplyAll()
        {
            ApplySurfacePolish();
            ScarlineGraphicsSetup.ApplyPs5Presentation();
        }

        public static void ApplySurfacePolish()
        {
            TouchMat(ScarlineCityMaterials.RoadPath, 0.52f, 0.14f);
            TouchMat(ScarlineCityMaterials.FacadeAPath, 0.58f, 0.14f);
            TouchMat(ScarlineCityMaterials.FacadeBPath, 0.52f, 0.1f);
            TouchMat(ScarlineCityMaterials.GlassPath, 0.94f, 0.7f);
            ScarlineKenneyMaterials.EnsureAll();
            AssetDatabase.SaveAssets();
        }

        static void TouchMat(string path, float smooth, float metallic)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) return;
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
        }
    }
}
#endif