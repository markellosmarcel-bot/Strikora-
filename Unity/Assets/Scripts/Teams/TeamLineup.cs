using UnityEngine;
using Strikora.Gameplay;
using System.Collections.Generic;
namespace Strikora.Teams {
 [System.Serializable] public sealed class LineupSlot {
  public int rosterIndex;
  public Vector2 normalizedPosition;
 }
 public sealed class TeamLineup : MonoBehaviour {
  [SerializeField] private TeamDefinition team;
  [SerializeField] private FormationDefinition formation;
  [SerializeField] private Transform playerRoot;
  [SerializeField] private Vector2 pitchHalfSize=new Vector2(24f,38f);
  private readonly List<GameObject> spawned=new List<GameObject>();
  public TeamDefinition Team => team;
  public void Configure(TeamDefinition value,FormationDefinition shape) { team=value; formation=shape; }
  public void Clear() {
   foreach(var player in spawned) if(player!=null) Destroy(player);
   spawned.Clear();
  }
  public void SpawnLineup() {
   Clear();
   if(team==null || formation==null || team.roster==null) { Debug.LogError("STRIKORA: team, formation or roster missing."); return; }
   int count=Mathf.Min(team.roster.Length,formation.playerPositions.Length);
   for(int i=0;i<count;i++) {
    var profile=team.roster[i]; if(profile==null) continue;
    Vector2 p=formation.playerPositions[i];
    Vector3 pos=new Vector3(p.x*pitchHalfSize.x,0f,p.y*pitchHalfSize.y);
    Transform parent=playerRoot!=null?playerRoot:transform;
    var player=AthleteProfileSpawner.Spawn(profile,parent.TransformPoint(pos),parent.rotation);
    if(player!=null) { player.transform.SetParent(parent,true); spawned.Add(player); }
   }
  }
 }
}