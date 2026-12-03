using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Competition
{
    [Serializable] public sealed class CupBracketSaveData
    {
        public string competitionId;
        public List<CupRound> rounds = new List<CupRound>();
    }
    /// <summary>Local persistence for cup bracket progression. Not a cloud or cross-device save.</summary>
    public static class CupBracketSaveService
    {
        private const string Prefix = "strikora.cup.";
        public static bool Save(string competitionId, List<CupRound> rounds)
        {
            if (string.IsNullOrWhiteSpace(competitionId) || rounds == null) return false;
            var data = new CupBracketSaveData { competitionId = competitionId, rounds = rounds };
            PlayerPrefs.SetString(Prefix + competitionId, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            return true;
        }
        public static CupBracketSaveData Load(string competitionId)
        {
            if (string.IsNullOrWhiteSpace(competitionId)) return null;
            string key = Prefix + competitionId;
            if (!PlayerPrefs.HasKey(key)) return null;
            try
            {
                var data = JsonUtility.FromJson<CupBracketSaveData>(PlayerPrefs.GetString(key));
                return data != null && data.rounds != null ? data : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("STRIKORA cup save could not be read: " + exception.Message);
                return null;
            }
        }
        public static void Delete(string competitionId)
        {
            if (string.IsNullOrWhiteSpace(competitionId)) return;
            PlayerPrefs.DeleteKey(Prefix + competitionId);
            PlayerPrefs.Save();
        }
    }
}