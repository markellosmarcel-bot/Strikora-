using System;
using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Basketball possession clock. An offensive rebound resets to 14 seconds.</summary>
    public sealed class BasketballShotClock : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float shotDuration = 24f;
        [SerializeField, Min(1f)] private float offensiveReboundDuration = 14f;
        public float Remaining { get; private set; }
        public bool IsRunning { get; private set; }
        public event Action OnViolation;
        public event Action<float> OnTimeChanged;
        private void Awake() { ResetClock(); }
        private void Update()
        {
            if (!IsRunning) return;
            float previous = Remaining;
            Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
            if (!Mathf.Approximately(previous, Remaining)) OnTimeChanged?.Invoke(Remaining);
            if (Remaining <= 0f) { IsRunning = false; OnViolation?.Invoke(); }
        }
        public void StartPossession() { Remaining = shotDuration; IsRunning = true; OnTimeChanged?.Invoke(Remaining); }
        public void OffensiveRebound() { Remaining = offensiveReboundDuration; IsRunning = true; OnTimeChanged?.Invoke(Remaining); }
        public void Pause() { IsRunning = false; }
        public void ResetClock() { Remaining = shotDuration; IsRunning = false; OnTimeChanged?.Invoke(Remaining); }
        public void SetRemaining(float seconds)
        {
            Remaining = Mathf.Clamp(seconds, 0f, shotDuration);
            OnTimeChanged?.Invoke(Remaining);
            if (Remaining <= 0f && IsRunning) { IsRunning = false; OnViolation?.Invoke(); }
        }
    }
}