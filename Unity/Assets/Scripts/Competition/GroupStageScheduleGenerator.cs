using System;
using System.Collections.Generic;
namespace Strikora.Competition
{
    [Serializable]
    public sealed class CompetitionGroup
    {
        public string groupId;
        public List<string> clubIds = new List<string>();
    }
    [Serializable]
    public sealed class GroupStageFixture
    {
        public string groupId;
        public int round;
        public int matchNumber;
        public string homeClubId;
        public string awayClubId;
    }
    /// <summary>Builds independent round-robin schedules for each group.</summary>
    public static class GroupStageScheduleGenerator
    {
        public static bool TryGenerate(IList<CompetitionGroup> groups, bool doubleRoundRobin,
            out List<GroupStageFixture> fixtures, out string error)
        {
            fixtures = new List<GroupStageFixture>();
            error = null;
            if (groups == null || groups.Count == 0) { error = "At least one group is required."; return false; }
            var groupIds = new HashSet<string>(StringComparer.Ordinal);
            var allClubs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var group in groups)
            {
                if (group == null || string.IsNullOrWhiteSpace(group.groupId) || !groupIds.Add(group.groupId))
                { error = "Group IDs must be non-empty and unique."; return false; }
                if (group.clubIds == null || group.clubIds.Count < 2)
                { error = "Every group needs at least two clubs."; return false; }
                foreach (var clubId in group.clubIds)
                    if (string.IsNullOrWhiteSpace(clubId) || !allClubs.Add(clubId))
                    { error = "Club IDs must be non-empty and cannot appear in multiple groups."; return false; }
                List<ScheduledLeagueMatch> schedule;
                if (!LeagueScheduleGenerator.TryGenerate(group.clubIds, doubleRoundRobin, out schedule, out error))
                { fixtures.Clear(); return false; }
                foreach (var match in schedule)
                    fixtures.Add(new GroupStageFixture {
                        groupId = group.groupId, round = match.round, matchNumber = match.matchNumber,
                        homeClubId = match.homeClubId, awayClubId = match.awayClubId
                    });
            }
            return true;
        }
    }
}