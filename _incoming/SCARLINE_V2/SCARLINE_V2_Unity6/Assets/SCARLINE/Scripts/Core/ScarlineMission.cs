using UnityEngine;
using System;

namespace Scarline.Core
{
    [CreateAssetMenu(menuName = "SCARLINE/Mission", fileName = "Mission_")]
    public class ScarlineMission : ScriptableObject
    {
        public string missionTitle = "First Run";
        [TextArea] public string briefing = "Reach the checkpoint before the timer expires.";
        public float timeLimit = 120f;
        public int rewardCredits = 500;
        public Transform[] checkpoints;
    }

    public class ScarlineMissionRuntime : MonoBehaviour
    {
        public ScarlineMission activeMission;
        public int CurrentCheckpoint { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool IsActive { get; private set; }
        public event Action MissionUpdated;

        public void StartMission(ScarlineMission mission)
        {
            activeMission = mission;
            CurrentCheckpoint = 0;
            TimeRemaining = mission ? mission.timeLimit : 0f;
            IsActive = mission != null;
            MissionUpdated?.Invoke();
        }

        void Update()
        {
            if (!IsActive) return;
            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f) { IsActive = false; MissionUpdated?.Invoke(); }
        }

        public void CompleteCheckpoint()
        {
            if (!IsActive || !activeMission) return;
            CurrentCheckpoint++;
            if (activeMission.checkpoints == null || CurrentCheckpoint >= activeMission.checkpoints.Length)
                IsActive = false;
            MissionUpdated?.Invoke();
        }
    }
}
