using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Save
{
    /// <summary>Advances one career season and expires contracts that reach zero.</summary>
    public static class CareerSeasonService
    {
        public static List<string> AdvanceSeason()
        {
            var save = CareerSaveService.Load();
            if (save.ownedAthleteIds == null) save.ownedAthleteIds = new List<string>();
            if (save.athleteRecords == null) save.athleteRecords = new List<CareerAthleteRecord>();
            save.season = Mathf.Max(1, save.season) + 1;
            var expired = new List<string>();
            for (int i = save.athleteRecords.Count - 1; i >= 0; i--)
            {
                var player = save.athleteRecords[i];
                if (player == null) { save.athleteRecords.RemoveAt(i); continue; }
                player.contractSeasonsRemaining = Mathf.Max(0, player.contractSeasonsRemaining - 1);
                if (player.contractSeasonsRemaining == 0)
                {
                    expired.Add(player.athleteId);
                    save.ownedAthleteIds.Remove(player.athleteId);
                    save.athleteRecords.RemoveAt(i);
                }
            }
            CareerSaveService.Save(save);
            return expired;
        }
    }
}