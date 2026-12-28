using UnityEngine;

namespace Scarline.City
{
    /// <summary>Plano urbano legible de MainRace: arteria E-O, laterales en x=±22, carriles en z.</summary>
    public static class ScarlineMainRaceGrid
    {
        public const float MainArteryZ = 0f;
        public const float MainRoadWidth = 12f;
        public const float SideRoadX_A = -22f;
        public const float SideRoadX_B = 22f;
        public const float MainHalfLength = 52f;
        public const float SideHalfLength = 40f;
        public const float WalkOffset = 7.75f;
        public const int LaneCount = 3;
        public static float LaneWidth => MainRoadWidth / LaneCount;

        /// <summary>Carriles paralelos a la arteria (sur → norte en +Z).</summary>
        public static float LaneCenterZ(int laneIndexFromSouth)
        {
            var southEdge = MainArteryZ - MainRoadWidth * 0.5f;
            return southEdge + LaneWidth * (laneIndexFromSouth + 0.5f);
        }

        public const int PlayerLaneSouth = 0;
        public static float PlayerDriveZ => LaneCenterZ(PlayerLaneSouth);

        public static Vector3 PlayerStartPosition => new(-46f, 0.05f, PlayerDriveZ);
        public static Vector3 MissionPosition => new(42f, 0.05f, PlayerDriveZ);
        public static Vector3 GaragePosition => new(50f, 0f, -14f);
        public static Vector3 GarageForward => Vector3.forward;

        public static readonly Vector3[] RaceWaypoints =
        {
            new(-44f, 0.12f, PlayerDriveZ),
            new(-12f, 0.12f, PlayerDriveZ),
            new(12f, 0.12f, PlayerDriveZ),
            new(36f, 0.12f, PlayerDriveZ),
            new(42f, 0.12f, PlayerDriveZ)
        };

        public static readonly Vector3[] TrafficLoop =
        {
            new(-38f, 0.75f, PlayerDriveZ),
            new(-4f, 0.75f, PlayerDriveZ),
            new(28f, 0.75f, PlayerDriveZ),
            new(46f, 0.75f, LaneCenterZ(2))
        };

        public static readonly Vector3[] PolicePatrol =
        {
            new(8f, 0.75f, -17f),
            new(34f, 0.75f, -17f),
            new(34f, 0.75f, -30f),
            new(8f, 0.75f, -30f)
        };

        public static Vector3 PoliceSpawn => new(22f, 0.85f, -22f);

        public struct BuildingLot
        {
            public Vector3 Position;
            public float YawTowardStreet;

            public BuildingLot(float x, float z, float yaw)
            {
                Position = new Vector3(x, 0f, z);
                YawTowardStreet = yaw;
            }
        }

        /// <summary>Manzanas perimetrales; yaw apunta hacia la calle más cercana.</summary>
        public static readonly BuildingLot[] BuildingBlocks =
        {
            new(-44f, 38f, 180f), new(44f, 38f, 180f),
            new(-44f, -38f, 0f), new(44f, -38f, 0f),
            new(-44f, 14f, 90f), new(-44f, -14f, 90f),
            new(44f, 14f, -90f), new(44f, -14f, -90f)
        };

        public static readonly Vector3[] GreenParkCenters = { new(0f, 0f, 30f), new(0f, 0f, -30f) };

        public static readonly (Vector3 pos, float yaw, bool stop)[] SignPlacements =
        {
            (new Vector3(-22f, 0f, -12f), 0f, true),
            (new Vector3(22f, 0f, 12f), 180f, true),
            (new Vector3(-8f, 0f, 10f), -90f, false),
            (new Vector3(8f, 0f, -10f), 90f, false),
            (new Vector3(0f, 0f, 10.5f), 180f, true)
        };
    }
}