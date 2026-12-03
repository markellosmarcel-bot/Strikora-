using System;
using System.Collections.Generic;
namespace Strikora.Save
{
    [Serializable] public sealed class CareerAthleteRecord
    {
        public string athleteId;
        public int appearances, goals, assists, developmentPoints, overallBonus;
        public int contractSeasonsRemaining;
        public int transferValue;
    }
    [Serializable] public sealed class PlayerCareerSave
    {
        public int schemaVersion = 2;
        public string profileId;
        public string selectedSport = "football";
        public string selectedClubId;
        public int season = 1;
        public int currency;
        public int matchesPlayed, wins, draws, losses;
        public List<string> unlockedItems = new List<string>();
        public List<string> ownedAthleteIds = new List<string>();
        public List<string> freeAgentIds = new List<string>();
        public List<CareerAthleteRecord> athleteRecords = new List<CareerAthleteRecord>();
        public long lastSavedUnix;
    }
}