using System; using System.Collections.Generic; using UnityEngine;
namespace Strikora.Teams {
 [Serializable] public class SubstitutionRecord { public string outgoingPlayerId,incomingPlayerId; public float matchMinute; }
 public class SubstitutionManager:MonoBehaviour {
 [SerializeField,Min(0)] int maximumSubstitutions=5; readonly List<SubstitutionRecord> history=new List<SubstitutionRecord>(); readonly HashSet<string> substitutedOut=new HashSet<string>();
 public IReadOnlyList<SubstitutionRecord> History=>history;
 public bool TrySubstitute(TeamLineup lineup,string outgoingId,string incomingId,float minute,out string error) {
 error=null; if(lineup==null){error="Lineup missing.";return false;} if(string.IsNullOrWhiteSpace(outgoingId)||string.IsNullOrWhiteSpace(incomingId)||outgoingId==incomingId){error="Invalid selection.";return false;}
 if(history.Count>=maximumSubstitutions){error="Substitution limit reached.";return false;} if(substitutedOut.Contains(outgoingId)){error="Player already left.";return false;}
 if(!lineup.ContainsOnField(outgoingId)||!lineup.ContainsOnBench(incomingId)){error="Choose an active player and a bench player.";return false;}
 if(!lineup.SwapFieldAndBench(outgoingId,incomingId)){error="Lineup rejected substitution.";return false;}
 history.Add(new SubstitutionRecord{outgoingPlayerId=outgoingId,incomingPlayerId=incomingId,matchMinute=Mathf.Max(0,minute)}); substitutedOut.Add(outgoingId); return true;
 }} }