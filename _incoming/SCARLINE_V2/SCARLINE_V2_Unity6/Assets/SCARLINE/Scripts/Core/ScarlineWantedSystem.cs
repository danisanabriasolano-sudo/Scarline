using UnityEngine;
using System;

namespace Scarline.Core
{
    public class ScarlineWantedSystem : MonoBehaviour
    {
        public static ScarlineWantedSystem Instance { get; private set; }
        [Range(0,5)] [SerializeField] int wantedLevel;
        [SerializeField] float decayDelay = 25f;
        float quietTimer;
        public int WantedLevel => wantedLevel;
        public event Action<int> WantedLevelChanged;

        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void AddHeat(int amount = 1)
        {
            quietTimer = 0f;
            SetLevel(Mathf.Clamp(wantedLevel + amount, 0, 5));
        }

        public void ClearHeat() { quietTimer = 0f; SetLevel(0); }

        void Update()
        {
            if (wantedLevel <= 0) return;
            quietTimer += Time.deltaTime;
            if (quietTimer >= decayDelay)
            {
                quietTimer = 0f;
                SetLevel(wantedLevel - 1);
            }
        }

        void SetLevel(int value)
        {
            if (value == wantedLevel) return;
            wantedLevel = value;
            WantedLevelChanged?.Invoke(wantedLevel);
        }
    }
}
