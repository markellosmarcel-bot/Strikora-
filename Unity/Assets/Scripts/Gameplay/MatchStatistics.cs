using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    [Serializable] public sealed class TeamMatchStats
    {
        public int shots, shotsOnTarget, passes, completedPasses, tackles, possessionSeconds;
        public int corners, offsides, fouls, saves;
    }
    /// <summary>Gameplay systems report confirmed events to this match-statistics component.</summary>
    public sealed class MatchStatistics : MonoBehaviour
    {
        public TeamMatchStats Home { get; private set; } = new TeamMatchStats();
        public TeamMatchStats Away { get; private set; } = new TeamMatchStats();
        public event Action OnStatisticsChanged;
        public void RecordShot(bool home, bool onTarget) { var s=Select(home); s.shots++; if(onTarget)s.shotsOnTarget++; Notify(); }
        public void RecordPass(bool home, bool completed) { var s=Select(home); s.passes++; if(completed)s.completedPasses++; Notify(); }
        public void RecordTackle(bool home) { Select(home).tackles++; Notify(); }
        public void RecordCorner(bool home) { Select(home).corners++; Notify(); }
        public void RecordOffside(bool home) { Select(home).offsides++; Notify(); }
        public void RecordFoul(bool home) { Select(home).fouls++; Notify(); }
        public void RecordSave(bool homeGoalkeeperTeam) { Select(homeGoalkeeperTeam).saves++; Notify(); }
        public void AddPossessionTime(bool home, float seconds) { if(seconds<=0f)return; Select(home).possessionSeconds+=Mathf.RoundToInt(seconds); Notify(); }
        public float HomePossessionPercent { get { int total=Home.possessionSeconds+Away.possessionSeconds; return total<=0?50f:100f*Home.possessionSeconds/total; } }
        public void ResetStats() { Home=new TeamMatchStats(); Away=new TeamMatchStats(); Notify(); }
        private TeamMatchStats Select(bool home) => home ? Home : Away;
        private void Notify() => OnStatisticsChanged?.Invoke();
    }
}