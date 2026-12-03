using UnityEngine;
using System;
namespace Strikora.Teams {
 public sealed class TeamSelection : MonoBehaviour {
  [SerializeField] private TeamDefinition[] availableTeams;
  public TeamDefinition HomeTeam { get; private set; }
  public TeamDefinition AwayTeam { get; private set; }
  public event Action<TeamDefinition,TeamDefinition> OnTeamsChanged;
  public bool SelectTeams(int homeIndex,int awayIndex) {
   if(availableTeams==null || homeIndex<0 || awayIndex<0 || homeIndex>=availableTeams.Length || awayIndex>=availableTeams.Length) return false;
   if(availableTeams[homeIndex]==null || availableTeams[awayIndex]==null) return false;
   HomeTeam=availableTeams[homeIndex]; AwayTeam=availableTeams[awayIndex];
   OnTeamsChanged?.Invoke(HomeTeam,AwayTeam); return true;
  }
  public TeamDefinition[] GetAvailableTeams() => availableTeams;
 }
}