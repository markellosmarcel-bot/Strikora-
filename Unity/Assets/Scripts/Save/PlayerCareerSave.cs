using System; using System.Collections.Generic;
namespace Strikora.Save {
 [Serializable] public sealed class PlayerCareerSave {
  public int schemaVersion=1; public string profileId; public string selectedSport="football"; public string selectedClubId;
  public int season=1; public int currency; public int matchesPlayed,wins,draws,losses; public List<string> unlockedItems=new List<string>();
  public long lastSavedUnix;
 }
}