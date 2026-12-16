#if UNITY_EDITOR
using UnityEditor;

namespace Scarline.Editor
{
    public static class ScarlineWorldPolishMenu
    {
        [MenuItem("Scarline/Apply World Polish (6 pasos)")]
        public static void Apply()
        {
            ScarlineProjectSetup.RunAll();
            ScarlineGraphicsSetup.ApplyPs5Presentation();
        }
    }
}
#endif