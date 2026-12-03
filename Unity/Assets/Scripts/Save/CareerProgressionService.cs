using System;
using UnityEngine;
namespace Strikora.Save
{
    public enum CareerMatchOutcome { Win, Draw, Loss }
    /// <summary>Applies completed-match progression to the local career profile.</summary>
    public static class CareerProgressionService
    {
        public static PlayerCareerSave RecordMatch(CareerMatchOutcome outcome, int currencyReward)
        {
            var save = CareerSaveService.Load();
            save.matchesPlayed = Mathf.Max(0, save.matchesPlayed) + 1;
            switch (outcome)
            {
                case CareerMatchOutcome.Win: save.wins = Mathf.Max(0, save.wins) + 1; break;
                case CareerMatchOutcome.Draw: save.draws = Mathf.Max(0, save.draws) + 1; break;
                case CareerMatchOutcome.Loss: save.losses = Mathf.Max(0, save.losses) + 1; break;
            }
            save.currency = Mathf.Max(0, save.currency + Mathf.Max(0, currencyReward));
            CareerSaveService.Save(save);
            return save;
        }
        public static bool UnlockItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return false;
            var save = CareerSaveService.Load();
            if (save.unlockedItems == null) save.unlockedItems = new System.Collections.Generic.List<string>();
            if (save.unlockedItems.Contains(itemId)) return false;
            save.unlockedItems.Add(itemId);
            CareerSaveService.Save(save);
            return true;
        }
    }
}