using System;
using UnityEngine;

namespace Strikora.Career {
    [Serializable] public sealed class CareerSaveData {
        public int schemaVersion = 1;
        public string managerName;
        public string clubId;
        public int season = 1;
        public int currency;
        public int experience;
        public string lastSavedUtc;
    }
    public static class CareerSaveService {
        private const string SaveKey = "STRIKORA_CAREER_V1";
        public static void Save(CareerSaveData data) {
            if (data == null) throw new ArgumentNullException(nameof(data));
            data.lastSavedUtc = DateTime.UtcNow.ToString("o");
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
        public static CareerSaveData Load() {
            if (!PlayerPrefs.HasKey(SaveKey)) return new CareerSaveData();
            try { return JsonUtility.FromJson<CareerSaveData>(PlayerPrefs.GetString(SaveKey)) ?? new CareerSaveData(); }
            catch (Exception ex) { Debug.LogError("STRIKORA save could not be read: " + ex.Message); return new CareerSaveData(); }
        }
        public static void Delete() { PlayerPrefs.DeleteKey(SaveKey); PlayerPrefs.Save(); }
    }
}