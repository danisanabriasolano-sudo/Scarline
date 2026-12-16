#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
    public static class ScarlineV2Integration
    {
        [MenuItem("SCARLINE/World/Refresh Main Race (V2)")]
        public static void RefreshMainRaceV2()
        {
            ScarlineSceneFactory.RefreshMainRaceScene();
            EnsureV2BootstrapInScene();
            Debug.Log("SCARLINE V2: MainRace actualizada (Kenney + gameplay V2).");
        }

        public static void EnsureV2BootstrapInScene()
        {
            var boot = GameObject.Find("ScarlineBootstrap");
            if (!boot) boot = new GameObject("ScarlineBootstrap");

            if (!boot.GetComponent<Scarline.ScarlineV2GameplayBootstrap>())
                boot.AddComponent<Scarline.ScarlineV2GameplayBootstrap>();

            EditorUtility.SetDirty(boot);
        }
    }
}
#endif