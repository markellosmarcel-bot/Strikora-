using UnityEngine;

namespace Strikora.Gameplay {
    public sealed class BasketballMatchRules : MonoBehaviour {
        [SerializeField, Min(1)] private int periods = 4;
        [SerializeField, Min(1)] private int periodLengthSeconds = 600;
        [SerializeField, Min(0)] private int homeScore;
        [SerializeField, Min(0)] private int awayScore;
        [SerializeField] private int currentPeriod = 1;
        public int HomeScore => homeScore;
        public int AwayScore => awayScore;
        public int CurrentPeriod => currentPeriod;
        public int PeriodCount => periods;
        public int PeriodLengthSeconds => periodLengthSeconds;
        public bool IsRegulationComplete => currentPeriod > periods && homeScore != awayScore;
        public void AddPoints(bool homeTeam, int points) {
            if (points != 1 && points != 2 && points != 3) return;
            if (homeTeam) homeScore += points; else awayScore += points;
        }
        public bool AdvancePeriod() {
            if (currentPeriod > periods || (currentPeriod == periods && homeScore != awayScore)) return false;
            currentPeriod++;
            return true;
        }
        public void Configure(int periodCount, int secondsPerPeriod) {
            periods = Mathf.Max(1, periodCount);
            periodLengthSeconds = Mathf.Max(1, secondsPerPeriod);
            ResetMatch();
        }
        public void ResetMatch() { homeScore = 0; awayScore = 0; currentPeriod = 1; }
    }
}