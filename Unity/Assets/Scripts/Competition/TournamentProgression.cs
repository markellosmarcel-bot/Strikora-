using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    /// <summary>Builds the next knockout round only when every fixture in the current round is complete.</summary>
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
            current.Sort((a,b) => string.Compare(a.matchId, b.matchId, System.StringComparison.Ordinal));
            if (current.Count % 2 != 0)
            { error = "Odd number of winners; handle a bye explicitly."; return false; }
            var winners = new List<string>();
            foreach (var match in current) winners.Add(match.winnerClubId);
            for (int i = 0; i < winners.Count; i += 2)
            {
                tournament.matches.Add(new TournamentMatch {
                    matchId = "R" + nextRound + "_M" + (i / 2 + 1),
                    round = nextRound, homeClubId = winners[i], awayClubId = winners[i + 1]
                });
            }
            return true;
        }
    }
}