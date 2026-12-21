using UnityEngine;

namespace Scarline
{
    /// <summary>Player tuning: SDR-safe post, softer sky, shadows on.</summary>
    public static class ScarlinePlayerGraphicsSafety
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AfterSceneLoad()
        {
#if !UNITY_EDITOR
            ApplyPlayerPresentation();
#endif
        }

        public static void ApplyPlayerPresentation()
        {
            if (ScarlineWebGlPresentation.Active)
            {
                ScarlineWebGlPresentation.Apply();
                return;
            }

            QualitySettings.antiAliasing = 2;
            QualitySettings.shadowDistance = 150f;
            ScarlineCinematicLook.Apply();
        }
    }
}