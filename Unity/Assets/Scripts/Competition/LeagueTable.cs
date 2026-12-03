using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Strikora.Competition
{
    [Serializable]
    public class ClubStanding
    {
        public string clubId;
        public int played, won, drawn, lost, goalsFor, goalsAgainst, points;
        public int GoalDifference => goalsFor - goalsAgainst;
        public void ApplyResult(int scored, int conceded, int winPoints = 3, int drawPoints = 1)
        {
            scored = Mathf.Max(0, scored); conceded = Mathf.Max(0, conceded);
            played++; goalsFor += scored; goalsAgainst += conceded;
            if (scored > conceded) { won++; points += Mathf.Max(0, winPoints); }
            else if (scored == conceded) { drawn++; points += Mathf.Max(0, drawPoints); }
            else lost++;
        }
    }
    public static class LeagueTable
    {
        public static List<ClubStanding> Rank(IEnumerable<ClubStanding> clubs)
        {
            if (clubs == null) return new List<ClubStanding>();
            return clubs.Where(c => c != null)
                .OrderByDescending(c => c.points)
                .ThenByDescending(c => c.GoalDifference)
                .ThenByDescending(c => c.goalsFor)
                .ThenBy(c => c.clubId, StringComparer.Ordinal)
                .ToList();
        }
    }
}