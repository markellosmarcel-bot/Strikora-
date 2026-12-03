using System;
using UnityEngine;
namespace Strikora.Save
{
    /// <summary>Stores career statistics and earned development points for a signed athlete.</summary>
    public static class CareerAthleteDevelopment
    {
        private static PlayerCareerSave LoadSafe()
        {
            var save = CareerSaveService.Load();
            if (save.athleteRecords == null) save.athleteRecords = new System.Collections.Generic.List<CareerAthleteRecord>();
            if (save.ownedAthleteIds == null) save.ownedAthleteIds = new System.Collections.Generic.List<string>();
            return save;
        }
        public static bool RecordPerformance(string athleteId, int goals, int assists, int developmentPoints)
        {
            if (string.IsNullOrWhiteSpace(athleteId) || goals < 0 || assists < 0 || developmentPoints < 0) return false;
            var save = LoadSafe();
            if (!save.ownedAthleteIds.Contains(athleteId)) return false;
            var player = save.athleteRecords.Find(x => x.athleteId == athleteId);
            if (player == null)
            {
                player = new CareerAthleteRecord { athleteId = athleteId };
                save.athleteRecords.Add(player);
            }
            player.appearances++;
            player.goals += goals;
            player.assists += assists;
            player.developmentPoints += developmentPoints;
            CareerSaveService.Save(save);
            return true;
        }
        public static bool SpendDevelopmentPoints(string athleteId, int points, int overallIncrease)
        {
            if (string.IsNullOrWhiteSpace(athleteId) || points <= 0 || overallIncrease <= 0) return false;
            var save = LoadSafe();
            var player = save.athleteRecords.Find(x => x.athleteId == athleteId);
            if (player == null || !save.ownedAthleteIds.Contains(athleteId) ||
                player.developmentPoints < points || player.overallBonus >= 20) return false;
            player.developmentPoints -= points;
            player.overallBonus = Mathf.Min(20, player.overallBonus + overallIncrease);
            CareerSaveService.Save(save);
            return true;
        }
    }
}