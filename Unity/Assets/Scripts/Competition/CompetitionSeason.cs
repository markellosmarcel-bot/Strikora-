using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    [Serializable]
    public sealed class CompetitionClubEntry
    {
        public string clubId;
        public ClubStanding standing = new ClubStanding();
    }
    [CreateAssetMenu(fileName="CompetitionSeason",menuName="STRIKORA/Competition/Season")]
    public sealed class CompetitionSeason : ScriptableObject
    {
        public string competitionId;
        public string competitionName;
        [Min(1)] public int seasonNumber = 1;
        public List<CompetitionClubEntry> clubs = new List<CompetitionClubEntry>();
        public bool RecordLeagueResult(string homeClubId, string awayClubId, int homeScore, int awayScore, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(homeClubId) || string.IsNullOrWhiteSpace(awayClubId) ||
                homeClubId == awayClubId || homeScore < 0 || awayScore < 0)
            { error = "Invalid clubs or score."; return false; }
            var home = clubs.Find(x => x != null && x.clubId == homeClubId);
            var away = clubs.Find(x => x != null && x.clubId == awayClubId);
            if (home == null || away == null)
            { error = "Both clubs must belong to this competition."; return false; }
            if (home.standing == null) home.standing = new ClubStanding { clubId = homeClubId };
            if (away.standing == null) away.standing = new ClubStanding { clubId = awayClubId };
            home.standing.clubId = homeClubId;
            away.standing.clubId = awayClubId;
            home.standing.ApplyResult(homeScore, awayScore);
            away.standing.ApplyResult(awayScore, homeScore);
            return true;
        }
        public List<ClubStanding> GetRankedTable()
        {
            var table = new List<ClubStanding>();
            foreach (var club in clubs)
                if (club != null && club.standing != null) table.Add(club.standing);
            return LeagueTable.Rank(table);
        }
    }
}