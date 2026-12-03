using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strikora.Save
{
    public static class CareerSaveService
    {
        private const string SaveKey = "strikora.career.v1";
        private const int CurrentSchemaVersion = 2;

        public static void Save(PlayerCareerSave data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            Normalize(data);
            data.lastSavedUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static PlayerCareerSave Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return CreateNewSave();
            try
            {
                PlayerCareerSave data = JsonUtility.FromJson<PlayerCareerSave>(PlayerPrefs.GetString(SaveKey));
                if (data == null) return CreateNewSave();
                Normalize(data);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning("STRIKORA save could not be read; a fresh career was loaded. " + e.Message);
                return CreateNewSave();
            }
        }

        private static PlayerCareerSave CreateNewSave()
        {
            var data = new PlayerCareerSave();
            Normalize(data);
            return data;
        }

        private static void Normalize(PlayerCareerSave data)
        {
            // Keep older saves readable while bringing missing collections to a safe state.
            data.schemaVersion = CurrentSchemaVersion;
            if (string.IsNullOrWhiteSpace(data.selectedSport)) data.selectedSport = "football";
            data.selectedSport = data.selectedSport.Trim().ToLowerInvariant();
            if (data.season < 1) data.season = 1;
            data.currency = Math.Max(0, data.currency);
            data.matchesPlayed = Math.Max(0, data.matchesPlayed);
            data.wins = Math.Max(0, data.wins);
            data.draws = Math.Max(0, data.draws);
            data.losses = Math.Max(0, data.losses);
            if (data.unlockedItems == null) data.unlockedItems = new List<string>();
            if (data.ownedAthleteIds == null) data.ownedAthleteIds = new List<string>();
            if (data.freeAgentIds == null) data.freeAgentIds = new List<string>();
            if (data.athleteRecords == null) data.athleteRecords = new List<CareerAthleteRecord>();

            RemoveInvalidDuplicates(data.unlockedItems);
            RemoveInvalidDuplicates(data.ownedAthleteIds);
            RemoveInvalidDuplicates(data.freeAgentIds);
            data.freeAgentIds.RemoveAll(id => data.ownedAthleteIds.Contains(id));

            var seenRecords = new HashSet<string>();
            data.athleteRecords.RemoveAll(record =>
                record == null || string.IsNullOrWhiteSpace(record.athleteId) ||
                !seenRecords.Add(record.athleteId) || !data.ownedAthleteIds.Contains(record.athleteId));
            foreach (var record in data.athleteRecords)
            {
                record.appearances = Math.Max(0, record.appearances);
                record.goals = Math.Max(0, record.goals);
                record.assists = Math.Max(0, record.assists);
                record.developmentPoints = Math.Max(0, record.developmentPoints);
                record.overallBonus = Math.Max(0, record.overallBonus);
                record.contractSeasonsRemaining = Math.Max(0, record.contractSeasonsRemaining);
                record.transferValue = Math.Max(0, record.transferValue);
            }
        }

        private static void RemoveInvalidDuplicates(List<string> values)
        {
            var seen = new HashSet<string>();
            values.RemoveAll(value => string.IsNullOrWhiteSpace(value) || !seen.Add(value));
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}