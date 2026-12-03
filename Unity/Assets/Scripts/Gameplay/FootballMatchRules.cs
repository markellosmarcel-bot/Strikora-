using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Gameplay
{
    public enum MatchSide { Home, Away }
    public enum CardType { Yellow, Red }
    [Serializable] public sealed class PlayerDiscipline { public string playerId; public int yellowCards; public bool sentOff; }
    /// <summary>Records referee decisions; foul detection is supplied by the gameplay/referee layer.</summary>
    public sealed class FootballMatchRules : MonoBehaviour
    {
        private readonly Dictionary<string, PlayerDiscipline> discipline = new Dictionary<string, PlayerDiscipline>();
        public int HomeFouls { get; private set; }
        public int AwayFouls { get; private set; }
        public event Action<MatchSide, string> OnFoul;
        public event Action<MatchSide, string, CardType> OnCard;
        public event Action<MatchSide, string> OnPlayerSentOff;
        public event Action<MatchSide, string> OnPenaltyAwarded;

        public bool RegisterFoul(MatchSide offendingSide, string playerId, bool insideOwnPenaltyArea)
        {
            if (string.IsNullOrWhiteSpace(playerId)) return false;
            if (offendingSide == MatchSide.Home) HomeFouls++; else AwayFouls++;
            OnFoul?.Invoke(offendingSide, playerId);
            if (insideOwnPenaltyArea)
                OnPenaltyAwarded?.Invoke(offendingSide == MatchSide.Home ? MatchSide.Away : MatchSide.Home, playerId);
            return true;
        }
        public bool IssueCard(MatchSide side, string playerId, CardType card)
        {
            if (string.IsNullOrWhiteSpace(playerId)) return false;
            if (!discipline.TryGetValue(playerId, out var record))
            { record = new PlayerDiscipline { playerId = playerId }; discipline.Add(playerId, record); }
            if (record.sentOff) return false;

            if (card == CardType.Red)
            {
                record.sentOff = true;
                OnCard?.Invoke(side, playerId, CardType.Red);
                OnPlayerSentOff?.Invoke(side, playerId);
                return true;
            }

            record.yellowCards++;
            OnCard?.Invoke(side, playerId, CardType.Yellow);
            if (record.yellowCards >= 2)
            {
                record.sentOff = true;
                OnPlayerSentOff?.Invoke(side, playerId);
            }
            return true;
        }
        public bool IsSentOff(string playerId) =>
            !string.IsNullOrWhiteSpace(playerId) && discipline.TryGetValue(playerId, out var record) && record.sentOff;
        public int YellowCardsFor(string playerId) =>
            !string.IsNullOrWhiteSpace(playerId) && discipline.TryGetValue(playerId, out var record) ? record.yellowCards : 0;
        public void ResetMatch() { discipline.Clear(); HomeFouls = AwayFouls = 0; }
    }
}