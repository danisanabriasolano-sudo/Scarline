using UnityEngine;
namespace Scarline.World {
 [CreateAssetMenu(menuName="Scarline/World Sector")] public sealed class WorldSector:ScriptableObject { public string sectorId,displayName,sceneName; public Vector2 worldCoordinate; [Min(0f)] public float activationRadius=900f; }
}
