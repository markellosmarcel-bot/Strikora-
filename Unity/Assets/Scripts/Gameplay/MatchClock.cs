using UnityEngine;
using System;

namespace Strikora.Gameplay
{
    /// <summary>Match clock with configurable periods. Game clock advances only while running.</summary>
    public sealed class MatchClock : MonoBehaviour
    {
        [SerializeField] private float matchDurationSeconds = 90f * 60f;
        [SerializeField] private bool useBasketballPeriods;
        [SerializeField] private int basketballPeriods = 4;
        [SerializeField] private float basketballPeriodSeconds = 10f * 60f;
        public float Elapsed { get; private set; }
        public bool IsRunning { get; private set; }
        public event Action OnMatchEnded;

        public float Remaining => Mathf.Max(0f, (useBasketballPeriods ? basketballPeriods * basketballPeriodSeconds : matchDurationSeconds) - Elapsed);

        public void ConfigureDuration(float seconds) { matchDurationSeconds = Mathf.Max(1f, seconds); }\n        public void StartClock() => IsRunning = true;
        public void PauseClock() => IsRunning = false;
        public void ResetClock() { Elapsed = 0f; IsRunning = false; }

        private void Update()
        {
            if (!IsRunning || Remaining <= 0f) return;
            Elapsed += Time.deltaTime;
            if (Remaining <= 0f)
            {
                IsRunning = false;
                OnMatchEnded?.Invoke();
            }
        }
    }
}