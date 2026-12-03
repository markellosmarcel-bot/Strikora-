using UnityEngine;
using Strikora.Gameplay;
namespace Strikora.Save
{
    /// <summary>Records one completed result per match-flow instance. Attach alongside the match flow and scoreboard.</summary>
    public sealed class MatchCareerRecorder : MonoBehaviour
    {
        [SerializeField] private MatchFlowController footballFlow;
        [SerializeField] private BasketballMatchFlowController basketballFlow;
        [SerializeField] private MatchScoreboard scoreboard;
        [SerializeField] private string sport = "football";
        [SerializeField, Min(0)] private int winReward = 100;
        [SerializeField, Min(0)] private int drawReward = 40;
        [SerializeField, Min(0)] private int lossReward = 20;
        private bool recorded;

        private void Awake()
        {
            if (scoreboard == null) scoreboard = GetComponent<MatchScoreboard>();
            if (footballFlow == null) footballFlow = GetComponent<MatchFlowController>();
            if (basketballFlow == null) basketballFlow = GetComponent<BasketballMatchFlowController>();
        }
        private void OnEnable()
        {
            if (footballFlow != null) footballFlow.OnPhaseChanged += HandleFootballPhase;
            if (basketballFlow != null) basketballFlow.OnPhaseChanged += HandleBasketballPhase;
        }
        private void OnDisable()
        {
            if (footballFlow != null) footballFlow.OnPhaseChanged -= HandleFootballPhase;
            if (basketballFlow != null) basketballFlow.OnPhaseChanged -= HandleBasketballPhase;
        }
        private void HandleFootballPhase(MatchPhase phase)
        {
            if (phase == MatchPhase.Finished) RecordFinalResult(true);
        }
        private void HandleBasketballPhase(BasketballPeriodPhase phase)
        {
            if (phase == BasketballPeriodPhase.Finished) RecordFinalResult(false);
        }
        /// <summary>Basketball ties are not recorded as draws; resolve overtime or a winner first.</summary>
        public bool RecordFinalResult(bool drawsAllowed)
        {
            if (recorded || scoreboard == null) return false;
            int home = scoreboard.HomeScore, away = scoreboard.AwayScore;
            if (home == away && !drawsAllowed) return false;
            CareerMatchOutcome outcome = home > away ? CareerMatchOutcome.Win :
                home < away ? CareerMatchOutcome.Loss : CareerMatchOutcome.Draw;
            int reward = outcome == CareerMatchOutcome.Win ? winReward :
                outcome == CareerMatchOutcome.Draw ? drawReward : lossReward;
            var save = CareerSaveService.Load();
            save.selectedSport = string.IsNullOrWhiteSpace(sport) ? "football" : sport.ToLowerInvariant();
            CareerSaveService.Save(save);
            CareerProgressionService.RecordMatch(outcome, reward);
            recorded = true;
            return true;
        }
        public void ResetRecorder() { recorded = false; }
    }
}