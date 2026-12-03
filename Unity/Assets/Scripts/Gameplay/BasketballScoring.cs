using System;
using UnityEngine;

namespace Strikora.Gameplay
{
    public enum BasketballShotType { FreeThrow, TwoPoint, ThreePoint }

    /// <summary>Central scoring API for basketball. The caller determines whether a shot is valid.</summary>
    public sealed class BasketballScoring : MonoBehaviour
    {
        [SerializeField] private MatchScoreboard scoreboard;
        public event Action<bool, BasketballShotType, int> OnBasketScored;

        private void Awake()
        {
            if (scoreboard == null) scoreboard = GetComponent<MatchScoreboard>();
        }
        public bool RegisterShot(bool homeTeam, BasketballShotType shotType)
        {
            if (scoreboard == null) return false;
            int points = shotType == BasketballShotType.FreeThrow ? 1 :
                         shotType == BasketballShotType.ThreePoint ? 3 : 2;
            if (homeTeam) scoreboard.AddHome(points); else scoreboard.AddAway(points);
            OnBasketScored?.Invoke(homeTeam, shotType, points);
            return true;
        }
        public void ResetScore()
        {
            if (scoreboard != null) scoreboard.ResetScores();
        }
    }
}
