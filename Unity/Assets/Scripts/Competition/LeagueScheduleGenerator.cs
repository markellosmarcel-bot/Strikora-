using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    [Serializable]
    public sealed class ScheduledLeagueMatch
    {
        public int round;
        public int matchNumber;
        public string homeClubId;
        public string awayClubId;
        public bool secondLeg;
    }

    /// <summary>Generates a round-robin league schedule using the circle method.</summary>
    public static class LeagueScheduleGenerator
    {
        public static bool TryGenerate(IList<string> clubIds, bool doubleRoundRobin,
            out List<ScheduledLeagueMatch> schedule, out string error)
        {
            schedule = new List<ScheduledLeagueMatch>();
            error = null;
            if (clubIds == null || clubIds.Count < 2)
            { error = "At least two clubs are required."; return false; }
            var unique = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < clubIds.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(clubIds[i]) || !unique.Add(clubIds[i]))
                { error = "Club IDs must be non-empty and unique."; return false; }
            }

            var rotation = new List<string>(clubIds);
            if (rotation.Count % 2 != 0) rotation.Add(null);
            int slots = rotation.Count;
            int rounds = slots - 1;
            int matchesPerRound = slots / 2;
            for (int round = 0; round < rounds; round++)
            {
                for (int match = 0; match < matchesPerRound; match++)
                {
                    string first = rotation[match];
                    string second = rotation[slots - 1 - match];
                    if (first == null || second == null) continue;
                    bool swap = (round + match) % 2 != 0;
                    schedule.Add(new ScheduledLeagueMatch {
                        round = round + 1, matchNumber = match + 1,
                        homeClubId = swap ? second : first,
                        awayClubId = swap ? first : second,
                        secondLeg = false
                    });
                }
                string last = rotation[slots - 1];
                rotation.RemoveAt(slots - 1);
                rotation.Insert(1, last);
            }

            if (doubleRoundRobin)
            {
                int firstLegCount = schedule.Count;
                for (int i = 0; i < firstLegCount; i++)
                {
                    var first = schedule[i];
                    schedule.Add(new ScheduledLeagueMatch {
                        round = first.round + rounds, matchNumber = first.matchNumber,
                        homeClubId = first.awayClubId, awayClubId = first.homeClubId,
                        secondLeg = true
                    });
                }
            }
            return true;
        }
    }
}