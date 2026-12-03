using UnityEngine;
using Strikora.Gameplay;
using System.Collections.Generic;
namespace Strikora.Teams {
 [System.Serializable] public sealed class LineupSlot { public int rosterIndex; public Vector2 normalizedPosition; }
 public sealed class TeamLineup : MonoBehaviour {
  [SerializeField] private TeamDefinition team;
  [SerializeField] private FormationDefinition formation;
  [SerializeField] private Transform playerRoot;
  [SerializeField] private Vector2 pitchHalfSize=new Vector2(24f,38f);
  private readonly List<GameObject> spawned=new List<GameObject>();
  private readonly Dictionary<string,GameObject> activeById=new Dictionary<string,GameObject>();
  private readonly HashSet<string> benchIds=new HashSet<string>();
  public TeamDefinition Team=>team;
  public void Configure(TeamDefinition value,FormationDefinition shape){team=value;formation=shape;}
  public void Clear(){foreach(var player in spawned)if(player!=null)Destroy(player);spawned.Clear();activeById.Clear();benchIds.Clear();}
  public void SpawnLineup(){
   Clear(); if(team==null||formation==null||team.roster==null){Debug.LogError("STRIKORA: team, formation or roster missing.");return;}
   var activeCount=Mathf.Min(team.roster.Length,formation.playerPositions.Length);
   for(int i=0;i<team.roster.Length;i++){var profile=team.roster[i];if(profile==null)continue;var id=GetId(profile);if(i>=activeCount){benchIds.Add(id);continue;}
    Vector2 p=formation.playerPositions[i];Vector3 pos=new Vector3(p.x*pitchHalfSize.x,0f,p.y*pitchHalfSize.y);Transform parent=playerRoot!=null?playerRoot:transform;
    var player=AthleteProfileSpawner.Spawn(profile,parent.TransformPoint(pos),parent.rotation);
    if(player!=null){player.transform.SetParent(parent,true);spawned.Add(player);activeById[id]=player;}
   }
  }
  public bool ContainsOnField(string id)=>!string.IsNullOrEmpty(id)&&activeById.ContainsKey(id);
  public bool ContainsOnBench(string id)=>!string.IsNullOrEmpty(id)&&benchIds.Contains(id);
  public bool SwapFieldAndBench(string outgoingId,string incomingId){
   if(!ContainsOnField(outgoingId)||!ContainsOnBench(incomingId)||team==null||team.roster==null)return false;
   AthleteProfile incoming=null;foreach(var p in team.roster)if(p!=null&&GetId(p)==incomingId){incoming=p;break;}if(incoming==null)return false;
   var outgoing=activeById[outgoingId];Vector3 position=outgoing.transform.position;Quaternion rotation=outgoing.transform.rotation;Transform parent=playerRoot!=null?playerRoot:transform;
   var replacement=AthleteProfileSpawner.Spawn(incoming,position,rotation);if(replacement==null)return false;
   replacement.transform.SetParent(parent,true);spawned.Remove(outgoing);if(outgoing!=null)Destroy(outgoing);spawned.Add(replacement);
   activeById.Remove(outgoingId);activeById[incomingId]=replacement;benchIds.Remove(incomingId);benchIds.Add(outgoingId);return true;
  }
  private static string GetId(AthleteProfile profile)=>string.IsNullOrWhiteSpace(profile.athleteId)?profile.name:profile.athleteId;
 }
}