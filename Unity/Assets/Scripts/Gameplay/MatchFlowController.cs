using System;
using UnityEngine;

namespace Strikora.Gameplay
{
    public enum MatchPhase { PreMatch, FirstPeriod, HalfTime, SecondPeriod, ExtraTime, Finished, Paused }

    /// <summary>Football match flow. Selected duration is the complete regulation match length.</summary>
    [RequireComponent(typeof(MatchClock))]
    public sealed class MatchFlowController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float extraTimeDurationSeconds = 15f * 60f;
        [SerializeField] private bool allowExtraTime;
        private MatchClock clock;
        private MatchPhase phase = MatchPhase.PreMatch;
        private MatchPhase phaseBeforePause;
        private int durationMinutes = 10;
        public MatchPhase Phase => phase;
        public int DurationMinutes => durationMinutes;
        public event Action<MatchPhase> OnPhaseChanged;
        public event Action<int> OnDurationChanged;

        private void Awake()
        {
            clock = GetComponent<MatchClock>();
            clock.OnMatchEnded += HandleClockEnded;
            durationMinutes = MatchDurationSettings.SelectedMinutes;
            ConfigureCurrentPeriod();
        }
        private void OnDestroy() { if (clock != null) clock.OnMatchEnded -= HandleClockEnded; }

        /// <summary>Call from pre-match UI buttons: 10, 15 or 30 minutes for the whole match.</summary>
        public bool SetMatchDurationMinutes(int minutes)
        {
            if (phase != MatchPhase.PreMatch || !MatchDurationSettings.IsSupported(minutes)) return false;
            durationMinutes = minutes;
            MatchDurationSettings.Select(minutes);
            ConfigureCurrentPeriod();
            OnDurationChanged?.Invoke(durationMinutes);
            return true;
        }
        private void ConfigureCurrentPeriod() => clock.ConfigureDuration(durationMinutes * 60f / 2f);

        public void StartMatch()
        {
            if (phase != MatchPhase.PreMatch) return;
            ConfigureCurrentPeriod();
            clock.ResetClock();
            SetPhase(MatchPhase.FirstPeriod);
            clock.StartClock();
        }
        public void PauseMatch()
        {
            if (phase == MatchPhase.Paused || phase == MatchPhase.Finished || phase == MatchPhase.PreMatch) return;
            phaseBeforePause = phase; clock.PauseClock(); SetPhase(MatchPhase.Paused);
        }
        public void ResumeMatch()
        {
            if (phase != MatchPhase.Paused) return;
            SetPhase(phaseBeforePause); clock.StartClock();
        }
        public void ContinueAfterHalfTime()
        {
            if (phase != MatchPhase.HalfTime) return;
            ConfigureCurrentPeriod(); clock.ResetClock(); SetPhase(MatchPhase.SecondPeriod); clock.StartClock();
        }
        public void StartExtraTime()
        {
            if (!allowExtraTime || phase != MatchPhase.Finished) return;
            clock.ConfigureDuration(extraTimeDurationSeconds); clock.ResetClock();
            SetPhase(MatchPhase.ExtraTime); clock.StartClock();
        }
        public void HandleClockEnded()
        {
            if (phase == MatchPhase.FirstPeriod)
            {
                clock.PauseClock(); clock.ResetClock(); SetPhase(MatchPhase.HalfTime);
            }
            else if (phase == MatchPhase.SecondPeriod || phase == MatchPhase.ExtraTime)
            {
                clock.PauseClock(); SetPhase(MatchPhase.Finished);
            }
        }
        private void SetPhase(MatchPhase next) { phase = next; OnPhaseChanged?.Invoke(next); }
    }
}