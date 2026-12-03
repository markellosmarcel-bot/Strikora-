using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Strikora.Competition {
    [Serializable] public sealed class ClubStanding {
        public string teamId;
        public string teamName;
        public int played, won, drawn, lost, goalsFor, goalsAgainst, points;
        public int GoalDifference => goalsFor - goalsAgainst;
        public void ApplyResult(int scored, int conceded, int winPoints = 3, int drawPoints = 1) {
            played++; goalsFor += Mathf.Max(0, scored); goalsAgainst += Mathf.Max(0, conceded);
            if (scored > conceded) { won++; points += winPoints; }
            else if (scored == conceded) { drawn++; points += drawPoints; }
            else lost++;
        }
    }
    [Serializable] public sealed class Fixture {
        public string homeTeamId, awayTeamId;
        public int round;
        public bool completed;
        public int homeGoals, awayGoals;
    }
    [CreateAssetMenu(fileName = "LeagueCompetition", menuName = "STRIKORA/League Competition")]
    public sealed class LeagueCompetition : ScriptableObject {
        public string competitionId;
        public string competitionName;
        public List<ClubStanding> table = new List<ClubStanding>();
        public List<Fixture> fixtures = new List<Fixture>();
        public IReadOnlyList<ClubStanding> GetOrderedTable() => table.OrderByDescending(x => x.points).ThenByDescending(x => x.GoalDifference).ThenByDescending(x => x.goalsFor).ThenBy(x => x.teamName).ToList();
        public bool RecordResult(string homeId, string awayId, int homeGoals, int awayGoals) {
            if (homeGoals < 0 || awayGoals < 0 || homeId == awayId) return false;
            var fixture = fixtures.FirstOrDefault(f => !f.completed && f.homeTeamId == homeId && f.awayTeamId == awayId);
            var home = table.FirstOrDefault(t => t.teamId == homeId);
            var away = table.FirstOrDefault(t => t.teamId == awayId);
            if (fixture == null || home == null || away == null) return false;
            fixture.completed = true; fixture.homeGoals = homeGoals; fixture.awayGoals = awayGoals;
            home.ApplyResult(homeGoals, awayGoals); away.ApplyResult(awayGoals, homeGoals);
            return true;
        }
    }
}