using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strikora.Competition {
    [Serializable] public sealed class KnockoutTie {
        public string homeTeamId, awayTeamId, winnerTeamId;
        public int homeGoals, awayGoals;
        public bool completed;
    }
    [CreateAssetMenu(fileName = "KnockoutTournament", menuName = "STRIKORA/Knockout Tournament")]
    public sealed class KnockoutTournament : ScriptableObject {
        public string tournamentId;
        public string tournamentName;
        public List<KnockoutTie> ties = new List<KnockoutTie>();
        public bool RecordTie(string homeId, string awayId, int homeGoals, int awayGoals, string winnerAfterTiebreak) {
            if (homeGoals < 0 || awayGoals < 0 || homeId == awayId) return false;
            var tie = ties.Find(x => !x.completed && x.homeTeamId == homeId && x.awayTeamId == awayId);
            if (tie == null) return false;
            if (homeGoals == awayGoals && winnerAfterTiebreak != homeId && winnerAfterTiebreak != awayId) return false;
            tie.homeGoals = homeGoals; tie.awayGoals = awayGoals;
            tie.winnerTeamId = homeGoals > awayGoals ? homeId : awayGoals > homeGoals ? awayId : winnerAfterTiebreak;
            tie.completed = true;
            return true;
        }
    }
}