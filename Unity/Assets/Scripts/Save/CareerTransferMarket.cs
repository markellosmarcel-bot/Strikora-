using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Save
{
    /// <summary>Local career transfer market. Currency is fictional and has no cash value.</summary>
    public static class CareerTransferMarket
    {
        private static PlayerCareerSave LoadSafe()
        {
            var save = CareerSaveService.Load();
            if (save.ownedAthleteIds == null) save.ownedAthleteIds = new List<string>();
            if (save.athleteRecords == null) save.athleteRecords = new List<CareerAthleteRecord>();
            return save;
        }
        public static bool TrySign(string athleteId, int transferFee, int contractSeasons, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(athleteId) || transferFee < 0 || contractSeasons < 1)
            { error = "Invalid player, fee or contract length."; return false; }
            var save = LoadSafe();
            if (save.ownedAthleteIds.Contains(athleteId))
            { error = "Player already belongs to your squad."; return false; }
            if (save.currency < transferFee)
            { error = "Not enough virtual currency."; return false; }
            save.currency -= transferFee;
            save.ownedAthleteIds.Add(athleteId);
            save.athleteRecords.Add(new CareerAthleteRecord {
                athleteId = athleteId, contractSeasonsRemaining = contractSeasons,
                transferValue = transferFee
            });
            CareerSaveService.Save(save);
            return true;
        }
        public static bool TryRenew(string athleteId, int seasons, int signingBonus, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(athleteId) || seasons < 1 || signingBonus < 0)
            { error = "Invalid renewal terms."; return false; }
            var save = LoadSafe();
            var player = save.athleteRecords.Find(x => x.athleteId == athleteId);
            if (player == null || !save.ownedAthleteIds.Contains(athleteId))
            { error = "Player is not in your squad."; return false; }
            if (save.currency < signingBonus) { error = "Not enough virtual currency."; return false; }
            save.currency -= signingBonus;
            player.contractSeasonsRemaining = Mathf.Max(0, player.contractSeasonsRemaining) + seasons;
            CareerSaveService.Save(save);
            return true;
        }
        public static bool Release(string athleteId)
        {
            if (string.IsNullOrWhiteSpace(athleteId)) return false;
            var save = LoadSafe();
            if (!save.ownedAthleteIds.Remove(athleteId)) return false;
            save.athleteRecords.RemoveAll(x => x.athleteId == athleteId);
            CareerSaveService.Save(save);
            return true;
        }
        public static bool IsOwned(string athleteId) =>
            !string.IsNullOrWhiteSpace(athleteId) && LoadSafe().ownedAthleteIds.Contains(athleteId);
    }
}