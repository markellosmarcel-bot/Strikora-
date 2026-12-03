using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    public enum BasketballPeriodPhase { PreMatch, Playing, Break, Overtime, Paused, Finished }
    /// <summary>Four-quarter basketball flow; selected 10/15/30 minutes is the total regulation duration.</summary>
    [RequireComponent(typeof(MatchClock))]
    public sealed class BasketballMatchFlowController : MonoBehaviour
    {
        [SerializeField, Min(1)] private int totalPeriods = 4;
        [SerializeField, Min(1f)] private float overtimeDurationSeconds = 5f * 60f;
        [SerializeField] private MatchScoreboard scoreboard;
        [SerializeField] private bool playOvertimeWhenTied = true;
        private int overtimeCount;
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
        public event Action<int> OnOvertimeStarted;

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
            currentPeriod = 1; overtimeCount = 0; ConfigurePeriod(); clock.ResetClock();
            SetPhase(BasketballPeriodPhase.Playing); OnPeriodChanged?.Invoke(currentPeriod,totalPeriods); clock.StartClock();
        }
        public void ContinueAfterBreak()
        {
            if (phase != BasketballPeriodPhase.Break) return;
            if (currentPeriod >= totalPeriods)
            {
                StartOvertime();
                return;
            }
            currentPeriod++; ConfigurePeriod(); clock.ResetClock();
            SetPhase(BasketballPeriodPhase.Playing); OnPeriodChanged?.Invoke(currentPeriod,totalPeriods); clock.StartClock();
        }
        public void PauseMatch()
        {
            if(phase!=BasketballPeriodPhase.Playing && phase!=BasketballPeriodPhase.Overtime)return;
            phaseBeforePause=phase; clock.PauseClock(); SetPhase(BasketballPeriodPhase.Paused);
        }
        public void ResumeMatch()
        {
            if(phase!=BasketballPeriodPhase.Paused)return;
            SetPhase(phaseBeforePause); clock.StartClock();
        }
        public void HandlePeriodEnded()
        {
            if(phase!=BasketballPeriodPhase.Playing && phase!=BasketballPeriodPhase.Overtime)return;
            clock.PauseClock();
            if (phase == BasketballPeriodPhase.Overtime)
            {
                if (scoreboard != null && scoreboard.HomeScore == scoreboard.AwayScore) SetPhase(BasketballPeriodPhase.Break);
                else SetPhase(BasketballPeriodPhase.Finished);
            }
            else if (currentPeriod >= totalPeriods)
            {
                if (playOvertimeWhenTied && scoreboard != null && scoreboard.HomeScore == scoreboard.AwayScore)
                {
                    SetPhase(BasketballPeriodPhase.Break);
                }
                else SetPhase(BasketballPeriodPhase.Finished);
            }
            else SetPhase(BasketballPeriodPhase.Break);
        }
        private void StartOvertime()
        {
            if (scoreboard == null || scoreboard.HomeScore != scoreboard.AwayScore)
            { SetPhase(BasketballPeriodPhase.Finished); return; }
            overtimeCount++;
            clock.ConfigureDuration(overtimeDurationSeconds);
            clock.ResetClock();
            SetPhase(BasketballPeriodPhase.Overtime);
            OnOvertimeStarted?.Invoke(overtimeCount);
            clock.StartClock();
        }
        private void SetPhase(BasketballPeriodPhase next){phase=next;OnPhaseChanged?.Invoke(next);}
    }
}