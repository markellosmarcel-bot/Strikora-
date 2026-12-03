using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    public enum BasketballPeriodPhase { PreMatch, Playing, Break, Paused, Finished }
    /// <summary>Four-quarter basketball flow; selected 10/15/30 minutes is the total regulation duration.</summary>
    [RequireComponent(typeof(MatchClock))]
    public sealed class BasketballMatchFlowController : MonoBehaviour
    {
        [SerializeField, Min(1)] private int totalPeriods = 4;
        private MatchClock clock;
        private BasketballPeriodPhase phase = BasketballPeriodPhase.PreMatch;
        private BasketballPeriodPhase phaseBeforePause;
        private int selectedMinutes = 10;
        private int currentPeriod;
        public BasketballPeriodPhase Phase => phase;
        public int CurrentPeriod => currentPeriod;
        public int TotalPeriods => totalPeriods;
        public int DurationMinutes => selectedMinutes;
        public event Action<BasketballPeriodPhase> OnPhaseChanged;
        public event Action<int, int> OnPeriodChanged;
        public event Action<int> OnDurationChanged;

        private void Awake()
        {
            clock = GetComponent<MatchClock>();
            clock.OnMatchEnded += HandlePeriodEnded;
            selectedMinutes = MatchDurationSettings.SelectedMinutes;
            ConfigurePeriod();
        }
        private void OnDestroy() { if(clock!=null) clock.OnMatchEnded-=HandlePeriodEnded; }
        public bool SetMatchDurationMinutes(int minutes)
        {
            if (phase != BasketballPeriodPhase.PreMatch || !MatchDurationSettings.IsSupported(minutes)) return false;
            selectedMinutes = minutes;
            MatchDurationSettings.Select(minutes);
            ConfigurePeriod();
            OnDurationChanged?.Invoke(minutes);
            return true;
        }
        private void ConfigurePeriod() => clock.ConfigureDuration(selectedMinutes * 60f / Mathf.Max(1, totalPeriods));
        public void StartMatch()
        {
            if (phase != BasketballPeriodPhase.PreMatch) return;
            currentPeriod = 1; ConfigurePeriod(); clock.ResetClock();
            SetPhase(BasketballPeriodPhase.Playing); OnPeriodChanged?.Invoke(currentPeriod,totalPeriods); clock.StartClock();
        }
        public void ContinueAfterBreak()
        {
            if (phase != BasketballPeriodPhase.Break || currentPeriod >= totalPeriods) return;
            currentPeriod++; ConfigurePeriod(); clock.ResetClock();
            SetPhase(BasketballPeriodPhase.Playing); OnPeriodChanged?.Invoke(currentPeriod,totalPeriods); clock.StartClock();
        }
        public void PauseMatch()
        {
            if(phase!=BasketballPeriodPhase.Playing)return;
            phaseBeforePause=phase; clock.PauseClock(); SetPhase(BasketballPeriodPhase.Paused);
        }
        public void ResumeMatch()
        {
            if(phase!=BasketballPeriodPhase.Paused)return;
            SetPhase(phaseBeforePause); clock.StartClock();
        }
        public void HandlePeriodEnded()
        {
            if(phase!=BasketballPeriodPhase.Playing)return;
            clock.PauseClock();
            if(currentPeriod>=totalPeriods) SetPhase(BasketballPeriodPhase.Finished);
            else SetPhase(BasketballPeriodPhase.Break);
        }
        private void SetPhase(BasketballPeriodPhase next){phase=next;OnPhaseChanged?.Invoke(next);}
    }
}