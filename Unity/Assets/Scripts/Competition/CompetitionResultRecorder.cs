using System;
using System.Collections.Generic;
using System.Linq;
namespace Strikora.Competition
{
    [Serializable]
    public sealed class GroupClubResult
    {
        public string groupId;
        public string clubId;
        public int played, won, drawn, lost, scored, conceded, points;
        public int GoalDifference => scored - conceded;
    }
    /// <summary>In-memory group standings helper. Persist the returned records through the career save layer.</summary>
    public sealed class CompetitionResultRecorder
    {
        private readonly List<GroupStageFixture> fixtures;
        private readonly Dictionary<string, GroupClubResult> standings = new Dictionary<string, GroupClubResult>(StringComparer.Ordinal);
        private readonly HashSet<string> completedFixtureKeys = new HashSet<string>(StringComparer.Ordinal);
        public CompetitionResultRecorder(IEnumerable<GroupStageFixture> schedule)
        {
            fixtures = schedule == null ? new List<GroupStageFixture>() : schedule.Where(x => x != null).ToList();
            foreach (var f in fixtures)
            {
                Ensure(f.groupId, f.homeClubId);
                Ensure(f.groupId, f.awayClubId);
            }
        }
        private void Ensure(string group, string club)
        {
            string key = group + "|" + club;
            if (!standings.ContainsKey(key)) standings.Add(key, new GroupClubResult { groupId = group, clubId = club });
        }
        public bool Record(string groupId, int round, string homeClubId, string awayClubId,
            int homeScore, int awayScore, out string error, int winPoints = 3, int drawPoints = 1)
        {
            error = null;
            if (homeScore < 0 || awayScore < 0 || string.IsNullOrWhiteSpace(groupId) ||
                string.IsNullOrWhiteSpace(homeClubId) || string.IsNullOrWhiteSpace(awayClubId) || homeClubId == awayClubId)
            { error = "Invalid result."; return false; }
            var fixture = fixtures.Find(x => x.groupId == groupId && x.round == round &&
                x.homeClubId == homeClubId && x.awayClubId == awayClubId);
            if (fixture == null) { error = "Fixture not found."; return false; }
            string fixtureKey = groupId + "|" + round + "|" + homeClubId + "|" + awayClubId;
            if (!completedFixtureKeys.Add(fixtureKey)) { error = "Fixture result already recorded."; return false; }
            Apply(standings[groupId + "|" + homeClubId], homeScore, awayScore, winPoints, drawPoints);
            Apply(standings[groupId + "|" + awayClubId], awayScore, homeScore, winPoints, drawPoints);
            return true;
        }
        private static void Apply(GroupClubResult row, int scored, int conceded, int winPoints, int drawPoints)
        {
            row.played++; row.scored += scored; row.conceded += conceded;
            if (scored > conceded) { row.won++; row.points += Math.Max(0, winPoints); }
            else if (scored == conceded) { row.drawn++; row.points += Math.Max(0, drawPoints); }
            else row.lost++;
        }
        public List<GroupClubResult> GetStandings(string groupId)
        {
            return standings.Values.Where(x => x.groupId == groupId)
                .OrderByDescending(x => x.points).ThenByDescending(x => x.GoalDifference)
                .ThenByDescending(x => x.scored).ThenBy(x => x.clubId, StringComparer.Ordinal).ToList();
        }
    }
}