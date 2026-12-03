using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    [Serializable]
    public sealed class CupTie
    {
        public string tieId;
        public int round;
        public string homeClubId;
        public string awayClubId;
        public string winnerClubId;
        public int homeScore, awayScore;
        public bool completed;
        public bool isBye;
    }
    [Serializable]
    public sealed class CupRound
    {
        public int roundNumber;
        public List<CupTie> ties = new List<CupTie>();
        public List<string> qualifiedClubIds = new List<string>();
    }
    /// <summary>Standalone cup bracket model with byes for non-power-of-two entry counts.</summary>
    public static class CupBracketGenerator
    {
        public static bool TryCreate(IList<string> clubIds, out List<CupRound> rounds, out string error)
        {
            rounds = new List<CupRound>();
            error = null;
            if (clubIds == null || clubIds.Count < 2)
            { error = "At least two clubs are required."; return false; }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var entrants = new List<string>();
            foreach (var id in clubIds)
            {
                if (string.IsNullOrWhiteSpace(id) || !seen.Add(id))
                { error = "Club IDs must be non-empty and unique."; return false; }
                entrants.Add(id);
            }
            int bracketSize = 1;
            while (bracketSize < entrants.Count) bracketSize *= 2;
            int byeCount = bracketSize - entrants.Count;
            var firstRound = new CupRound { roundNumber = 1 };
            int cursor = 0;
            for (int i = 0; i < byeCount; i++)
            {
                string byeClub = entrants[cursor++];
                firstRound.ties.Add(new CupTie {
                    tieId = "R1_B" + (i + 1), round = 1,
                    homeClubId = byeClub, winnerClubId = byeClub,
                    completed = true, isBye = true
                });
                firstRound.qualifiedClubIds.Add(byeClub);
            }
            int tieNumber = 1;
            while (cursor < entrants.Count)
            {
                string home = entrants[cursor++];
                string away = entrants[cursor++];
                firstRound.ties.Add(new CupTie {
                    tieId = "R1_M" + tieNumber++, round = 1,
                    homeClubId = home, awayClubId = away
                });
            }
            rounds.Add(firstRound);
            return true;
        }

        public static bool RecordResult(CupRound round, string tieId, int homeScore, int awayScore, out string error)
        {
            error = null;
            if (round == null || string.IsNullOrWhiteSpace(tieId) || homeScore < 0 || awayScore < 0)
            { error = "Invalid tie or score."; return false; }
            var tie = round.ties.Find(x => x != null && x.tieId == tieId);
            if (tie == null || tie.isBye || tie.completed)
            { error = "Tie unavailable or already completed."; return false; }
            if (homeScore == awayScore)
            { error = "A cup tie must have a winner after extra time or penalties."; return false; }
            tie.homeScore = homeScore;
            tie.awayScore = awayScore;
            tie.winnerClubId = homeScore > awayScore ? tie.homeClubId : tie.awayClubId;
            tie.completed = true;
            round.qualifiedClubIds.Add(tie.winnerClubId);
            return true;
        }

        public static bool TryAdvance(List<CupRound> rounds, out string error)
        {
            error = null;
            if (rounds == null || rounds.Count == 0)
            { error = "Cup bracket is empty."; return false; }
            var current = rounds[rounds.Count - 1];
            if (current.qualifiedClubIds.Count != current.ties.Count)
            { error = "Complete every tie before advancing."; return false; }
            if (current.qualifiedClubIds.Count < 2)
            { error = "Tournament has reached its champion."; return false; }
            var next = new CupRound { roundNumber = current.roundNumber + 1 };
            for (int i = 0; i < current.qualifiedClubIds.Count; i += 2)
            {
                if (i + 1 >= current.qualifiedClubIds.Count)
                {
                    string bye = current.qualifiedClubIds[i];
                    next.ties.Add(new CupTie {
                        tieId = "R" + next.roundNumber + "_B" + (i + 1),
                        round = next.roundNumber, homeClubId = bye,
                        winnerClubId = bye, completed = true, isBye = true
                    });
                    next.qualifiedClubIds.Add(bye);
                }
                else
                {
                    next.ties.Add(new CupTie {
                        tieId = "R" + next.roundNumber + "_M" + (i / 2 + 1),
                        round = next.roundNumber,
                        homeClubId = current.qualifiedClubIds[i],
                        awayClubId = current.qualifiedClubIds[i + 1]
                    });
                }
            }
            rounds.Add(next);
            return true;
        }
    }
}