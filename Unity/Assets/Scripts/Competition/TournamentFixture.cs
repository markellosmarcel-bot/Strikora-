using System; using System.Collections.Generic; using UnityEngine;
namespace Strikora.Competition {
 [Serializable] public class TournamentMatch { public string matchId,homeClubId,awayClubId,winnerClubId; public int round,homeScore,awayScore; public bool completed; }
 [CreateAssetMenu(menuName="STRIKORA/Competition/Tournament")] public class TournamentFixture:ScriptableObject {
 public string competitionName; public List<TournamentMatch> matches=new List<TournamentMatch>();
 public bool RecordResult(string id,int home,int away,out string error){error=null;var m=matches.Find(x=>x.matchId==id);if(m==null){error="Match not found.";return false;}if(m.completed){error="Already recorded.";return false;}if(string.IsNullOrWhiteSpace(m.homeClubId)||string.IsNullOrWhiteSpace(m.awayClubId)||m.homeClubId==m.awayClubId){error="Invalid fixture.";return false;}if(home<0||away<0||home==away){error="Knockout match requires a decisive score.";return false;}m.homeScore=home;m.awayScore=away;m.winnerClubId=home>away?m.homeClubId:m.awayClubId;m.completed=true;return true;}
 }} 