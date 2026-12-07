using System;
using UnityEngine;

namespace Scarline.Police
{
    public enum PursuitState { Calm, Suspicious, Searching, Pursuit, Lost }

    public sealed class PolicePursuitDirector : MonoBehaviour
    {
        [SerializeField, Range(0, 5)] int wantedLevel;
        [SerializeField] float searchDuration = 12f;
        [SerializeField] float coolOffInterval = 18f;

        public PursuitState State { get; private set; } = PursuitState.Calm;
        public int WantedLevel => wantedLevel;
        public event Action<PursuitState, int> OnPursuitChanged;

        float lastSeenTime;
        float searchStarted;

        public void ReportCrime(int severity)
        {
            wantedLevel = Mathf.Clamp(wantedLevel + Mathf.Max(1, severity), 0, 5);
            lastSeenTime = Time.time;
            SetState(wantedLevel > 0 ? PursuitState.Pursuit : PursuitState.Calm);
        }

        public void ReportPlayerSeen() => Seen();
        public void ReportPlayerLost() => LostSight();

        public void Seen()
        {
            lastSeenTime = Time.time;
            if (wantedLevel == 0) wantedLevel = 1;
            SetState(PursuitState.Pursuit);
        }

        public void LostSight()
        {
            if (wantedLevel > 0 && State == PursuitState.Pursuit)
            {
                searchStarted = Time.time;
                SetState(PursuitState.Searching);
            }
        }

        void Update()
        {
            if (State == PursuitState.Searching && Time.time - searchStarted >= searchDuration)
                SetState(PursuitState.Lost);

            if ((State == PursuitState.Lost || State == PursuitState.Searching) &&
                Time.time - lastSeenTime >= coolOffInterval)
            {
                wantedLevel = Mathf.Max(0, wantedLevel - 1);
                lastSeenTime = Time.time;
                if (wantedLevel == 0) SetState(PursuitState.Calm);
                else if (State == PursuitState.Lost) searchStarted = Time.time;
            }
        }

        void SetState(PursuitState next)
        {
            if (State == next) return;
            State = next;
            OnPursuitChanged?.Invoke(State, wantedLevel);
        }
    }
}