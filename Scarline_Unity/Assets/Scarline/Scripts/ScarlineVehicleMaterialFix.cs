using UnityEngine;

namespace Scarline
{
    public static class ScarlineVehicleMaterialFix
    {
        public static void FixHeroBody(GameObject bodyRoot, ScarlineCityLookProfile look)
        {
            if (!bodyRoot || look == null || !look.heroVehicle) return;

            foreach (var r in bodyRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (ScarlineUrpMaterialUtil.IsBroken(r.sharedMaterial))
                {
                    r.sharedMaterial = look.heroVehicle;
                    r.SetPropertyBlock(null);
                }
            }
        }
    }
}