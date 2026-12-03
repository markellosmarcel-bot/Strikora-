using UnityEngine;
using System;
namespace Strikora.Teams
{
    public sealed class TeamSelection : MonoBehaviour
    {
        [SerializeField] private TeamDefinition[] availableTeams;
        public TeamDefinition HomeTeam { get; private set; }
        public TeamDefinition AwayTeam { get; private set; }
        public event Action<TeamDefinition,TeamDefinition> OnTeamsChanged;
        public bool SelectTeams(int homeIndex, int awayIndex)
        {
            if (availableTeams == null || homeIndex < 0 || awayIndex < 0 ||
                homeIndex >= availableTeams.Length || awayIndex >= availableTeams.Length ||
                homeIndex == awayIndex) return false;
            var home = availableTeams[homeIndex];
            var away = availableTeams[awayIndex];
            if (home == null || away == null || string.IsNullOrWhiteSpace(home.teamId) ||
                string.IsNullOrWhiteSpace(away.teamId) || home.teamId == away.teamId) return false;
            HomeTeam = home; AwayTeam = away;
            OnTeamsChanged?.Invoke(HomeTeam, AwayTeam);
            return true;
        }
        public TeamDefinition[] GetAvailableTeams() => availableTeams;
    }
}