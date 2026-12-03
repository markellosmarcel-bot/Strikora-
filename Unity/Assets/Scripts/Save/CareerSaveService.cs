using System; using UnityEngine;
namespace Strikora.Save {
 public static class CareerSaveService {
  private const string SaveKey="strikora.career.v1";
  public static void Save(PlayerCareerSave data){if(data==null)throw new ArgumentNullException(nameof(data));data.lastSavedUnix=DateTimeOffset.UtcNow.ToUnixTimeSeconds();PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(data));PlayerPrefs.Save();}
  public static PlayerCareerSave Load(){if(!PlayerPrefs.HasKey(SaveKey))return new PlayerCareerSave();try{return JsonUtility.FromJson<PlayerCareerSave>(PlayerPrefs.GetString(SaveKey))??new PlayerCareerSave();}catch(Exception e){Debug.LogWarning("STRIKORA save could not be read: "+e.Message);return new PlayerCareerSave();}}
  public static void Delete(){PlayerPrefs.DeleteKey(SaveKey);PlayerPrefs.Save();}
 }
}