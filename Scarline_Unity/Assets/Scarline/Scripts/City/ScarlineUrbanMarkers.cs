using UnityEngine;

namespace Scarline.City
{
    public static class ScarlineUrbanMarkers
    {
        public static ScarlineUrbanZoneMarker Find(ScarlineUrbanZoneRole role)
        {
            foreach (var marker in Object.FindObjectsByType<ScarlineUrbanZoneMarker>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                if (marker && marker.role == role)
                    return marker;
            }

            return null;
        }

        public static bool TryGetSpawn(out Vector3 position, out Quaternion rotation)
        {
            var start = Find(ScarlineUrbanZoneRole.PlayerStart);
            if (start)
            {
                position = start.transform.position;
                rotation = start.SpawnRotation;
                return true;
            }

            position = new Vector3(-42f, 0.9f, 0f);
            rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);
            return false;
        }
    }
}