using UnityEngine;
using System;

namespace Strikora.Gameplay
{
    public sealed class MatchScoreboard : MonoBehaviour
    {
        public int HomeScore { get; private set; }
        public int AwayScore { get; private set; }
        public event Action<int, int> OnScoreChanged;

        public void AddHome(int points = 1) { HomeScore += Mathf.Max(0, points); OnScoreChanged?.Invoke(HomeScore, AwayScore); }
        public void AddAway(int points = 1) { AwayScore += Mathf.Max(0, points); OnScoreChanged?.Invoke(HomeScore, AwayScore); }
        public void ResetScores() { HomeScore = AwayScore = 0; OnScoreChanged?.Invoke(0, 0); }
    }
}