using System;
using UnityEngine;

namespace Strikora.Gameplay
{
    public enum MatchPhase { PreMatch, FirstPeriod, HalfTime, SecondPeriod, ExtraTime, Finished, Paused }

    /// <summary>Controls a simple two-half match lifecycle. Attach to the same object as MatchClock.</summary>
    [RequireComponent(typeof(MatchClock))]
    public sealed class MatchFlowController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float halfDurationSeconds = 45f * 60f;
        [SerializeField] private bool allowExtraTime;
        [SerializeField, Min(1f)] private float extraTimeDurationSeconds = 15f * 60f;
        private MatchClock clock;
        private MatchPhase phase = MatchPhase.PreMatch;
        private MatchPhase phaseBeforePause;
        private float phaseElapsed;

        public MatchPhase Phase => phase;
        public float PhaseElapsed => phaseElapsed;
        public event Action<MatchPhase> OnPhaseChanged;

        private void Awake() { clock = GetComponent<MatchClock>(); }
        public void StartMatch()
        {
            if (phase != MatchPhase.PreMatch) return;
            phaseElapsed = 0f;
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
            phaseElapsed = 0f;
            SetPhase(MatchPhase.SecondPeriod);
            clock.StartClock();
        }
        public void StartExtraTime()
        {
            if (!allowExtraTime || phase != MatchPhase.Finished) return;
            phaseElapsed = 0f;
            SetPhase(MatchPhase.ExtraTime);
            clock.StartClock();
        }
        public void FinishExtraTime()
        {
            if (phase != MatchPhase.ExtraTime) return;
            clock.PauseClock();
            SetPhase(MatchPhase.Finished);
        }
        /// <summary>Call from the match clock's OnMatchEnded event.</summary>
        public void HandleClockEnded()
        {
            if (phase == MatchPhase.FirstPeriod)
            {
                clock.PauseClock();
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
