using System;
using UnityEngine;

namespace Strikora.Gameplay
{
    public enum MatchPhase { PreMatch, FirstPeriod, HalfTime, SecondPeriod, ExtraTime, Finished, Paused }

    /// <summary>Controls a two-half football match lifecycle using MatchClock.</summary>
    [RequireComponent(typeof(MatchClock))]
    public sealed class MatchFlowController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float halfDurationSeconds = 45f * 60f;
        [SerializeField] private bool allowExtraTime;
        [SerializeField, Min(1f)] private float extraTimeDurationSeconds = 15f * 60f;
        private MatchClock clock;
        private MatchPhase phase = MatchPhase.PreMatch;
        private MatchPhase phaseBeforePause;

        public MatchPhase Phase => phase;
        public event Action<MatchPhase> OnPhaseChanged;

        private void Awake()
        {
            clock = GetComponent<MatchClock>();
            clock.OnMatchEnded += HandleClockEnded;
            clock.ConfigureDuration(halfDurationSeconds);
        }
        private void OnDestroy()
        {
            if (clock != null) clock.OnMatchEnded -= HandleClockEnded;
        }
        public void StartMatch()
        {
            if (phase != MatchPhase.PreMatch) return;
            clock.ConfigureDuration(halfDurationSeconds);
            clock.ResetClock();
            SetPhase(MatchPhase.FirstPeriod);
            clock.StartClock();
        }
        public void PauseMatch()
        {
            if (phase == MatchPhase.Paused || phase == MatchPhase.Finished || phase == MatchPhase.PreMatch) return;
            phaseBeforePause = phase;
            clock.PauseClock();
            SetPhase(MatchPhase.Paused);
        }
        public void ResumeMatch()
        {
            if (phase != MatchPhase.Paused) return;
            SetPhase(phaseBeforePause);
            clock.StartClock();
        }
        public void ContinueAfterHalfTime()
        {
            if (phase != MatchPhase.HalfTime) return;
            clock.ConfigureDuration(halfDurationSeconds);
            clock.ResetClock();
            SetPhase(MatchPhase.SecondPeriod);
            clock.StartClock();
        }
        public void StartExtraTime()
        {
            if (!allowExtraTime || phase != MatchPhase.Finished) return;
            clock.ConfigureDuration(extraTimeDurationSeconds);
            clock.ResetClock();
            SetPhase(MatchPhase.ExtraTime);
            clock.StartClock();
        }
        public void HandleClockEnded()
        {
            if (phase == MatchPhase.FirstPeriod)
            {
                clock.PauseClock();
                clock.ResetClock();
                SetPhase(MatchPhase.HalfTime);
            }
            else if (phase == MatchPhase.SecondPeriod || phase == MatchPhase.ExtraTime)
            {
                clock.PauseClock();
                SetPhase(MatchPhase.Finished);
            }
        }
        private void SetPhase(MatchPhase next) { phase = next; OnPhaseChanged?.Invoke(next); }
    }
}
