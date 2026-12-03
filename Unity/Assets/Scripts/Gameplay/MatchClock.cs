using UnityEngine;
using System;

namespace Strikora.Gameplay
{
    /// <summary>Elapsed-time match clock; duration is configured in real seconds.</summary>
    public sealed class MatchClock : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float matchDurationSeconds = 5f * 60f;
        public float Elapsed { get; private set; }
        public bool IsRunning { get; private set; }
        public event Action OnMatchEnded;
        public event Action<float> OnTimeChanged;
        public float Remaining => Mathf.Max(0f, matchDurationSeconds - Elapsed);
        public float DurationSeconds => matchDurationSeconds;

        public void ConfigureDuration(float seconds)
        {
            matchDurationSeconds = Mathf.Max(1f, seconds);
            Elapsed = Mathf.Min(Elapsed, matchDurationSeconds);
            OnTimeChanged?.Invoke(Remaining);
        }
        public void StartClock() { if (Remaining > 0f) IsRunning = true; }
        public void PauseClock() => IsRunning = false;
        public void ResetClock() { Elapsed = 0f; IsRunning = false; OnTimeChanged?.Invoke(Remaining); }
        private void Update()
        {
            if (!IsRunning) return;
            Elapsed = Mathf.Min(matchDurationSeconds, Elapsed + Time.deltaTime);
            OnTimeChanged?.Invoke(Remaining);
            if (Remaining <= 0f) { IsRunning = false; OnMatchEnded?.Invoke(); }
        }
    }
}