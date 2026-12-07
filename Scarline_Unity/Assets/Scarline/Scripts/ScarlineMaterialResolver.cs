using UnityEngine;

namespace Scarline
{
    public static class ScarlineMaterialResolver
    {
        static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        static readonly int BumpMapId = Shader.PropertyToID("_BumpMap");
        static readonly int BaseMapStId = Shader.PropertyToID("_BaseMap_ST");

        public static Material Ground(ScarlineRaceBootstrap boot)
        {
            if (boot.groundMaterial) return boot.groundMaterial;
            return ScarlineMaterialFactory.FallbackSurface(new Color(0.06f, 0.09f, 0.07f), 0.2f, 0f);
        }

        public static Material Road(ScarlineRaceBootstrap boot)
        {
            if (boot.roadMaterial) return boot.roadMaterial;
            return ScarlineMaterialFactory.FallbackRoad(boot.asphaltAlbedo, boot.asphaltNormal);
        }

        public static Material Kerb(ScarlineRaceBootstrap boot)
        {
            if (boot.kerbMaterial) return boot.kerbMaterial;
            return ScarlineMaterialFactory.FallbackSurface(new Color(0.85f, 0.12f, 0.16f), 0.25f, 0f);
        }

        public static Material Police(ScarlineRaceBootstrap boot)
        {
            if (boot.policeMaterial) return boot.policeMaterial;
            return ScarlineMaterialFactory.FallbackSurface(new Color(0.92f, 0.92f, 0.96f), 0.55f, 0.2f);
        }

        public static void ApplyRoadTiling(Renderer renderer, ScarlineRaceBootstrap boot, float alongScale = 22f, float acrossScale = 3f)
        {
            var mat = Road(boot);
            renderer.sharedMaterial = mat;

            if (!boot.asphaltAlbedo) return;

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetTexture(BaseMapId, boot.asphaltAlbedo);
            if (boot.asphaltNormal) block.SetTexture(BumpMapId, boot.asphaltNormal);
            block.SetVector(BaseMapStId, new Vector4(acrossScale, alongScale, 0f, 0f));
            renderer.SetPropertyBlock(block);
        }

        public static void ApplyGroundTiling(Renderer renderer, ScarlineRaceBootstrap boot)
        {
            renderer.sharedMaterial = Ground(boot);
            if (!boot.asphaltAlbedo) return;

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetTexture(BaseMapId, boot.asphaltAlbedo);
            block.SetVector(BaseMapStId, new Vector4(80f, 80f, 0f, 0f));
            block.SetColor(Shader.PropertyToID("_BaseColor"), new Color(0.35f, 0.38f, 0.4f));
            renderer.SetPropertyBlock(block);
        }
    }
}