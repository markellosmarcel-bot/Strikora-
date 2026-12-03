using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    /// <summary>Creates the next knockout round. For an odd winner count, the first seeded winner receives a bye.</summary>
    public static class TournamentProgression
    {
        public static bool TryCreateNextRound(TournamentFixture tournament, int currentRound, out string error)
        {
            error = null;
            if (tournament == null || tournament.matches == null || currentRound < 1)
            { error = "Invalid tournament or round."; return false; }
            var current = tournament.matches.FindAll(m => m != null && m.round == currentRound);
            if (current.Count == 0) { error = "Round has no fixtures."; return false; }
            foreach (var match in current)
                if (!match.completed || string.IsNullOrWhiteSpace(match.winnerClubId))
                { error = "All matches in this round must have a winner."; return false; }
            int nextRound = currentRound + 1;
            if (tournament.matches.Exists(m => m != null && m.round == nextRound))
            { error = "Next round already exists."; return false; }
            current.Sort((a,b) => string.Compare(a.matchId, b.matchId, StringComparison.Ordinal));
            var winners = new List<string>();
            foreach (var match in current) winners.Add(match.winnerClubId);
            if (winners.Count == 1) { error = "Tournament champion is already decided."; return false; }
            // Deterministic bye: the first winner in seeded match order advances automatically.
            string byeWinner = null;
            if (winners.Count % 2 != 0) { byeWinner = winners[0]; winners.RemoveAt(0); }
            int matchIndex = 1;
            if (!string.IsNullOrEmpty(byeWinner))
                tournament.matches.Add(new TournamentMatch {
                    matchId = "R" + nextRound + "_BYE", round = nextRound,
                    homeClubId = byeWinner, awayClubId = null, winnerClubId = byeWinner, completed = true
                });
            for (int i = 0; i < winners.Count; i += 2)
                tournament.matches.Add(new TournamentMatch {
                    matchId = "R" + nextRound + "_M" + (matchIndex++),
                    round = nextRound, homeClubId = winners[i], awayClubId = winners[i + 1]
                });
            return true;
        }
    }
}