using UnityEngine;

namespace Strikora.Monetization {
    // Entitlement gate only. Real store purchase/restore must be supplied by platform billing adapters.
    public static class PremiumAccess {
        private const string PremiumKey = "STRIKORA_PREMIUM_ENTITLEMENT";
        public static bool HasPremium => PlayerPrefs.GetInt(PremiumKey, 0) == 1;
        public static void SetVerifiedEntitlement(bool active) {
            PlayerPrefs.SetInt(PremiumKey, active ? 1 : 0);
            PlayerPrefs.Save();
        }
        public static bool CanUsePremiumFeature(string featureId) {
            return HasPremium && !string.IsNullOrEmpty(featureId);
        }
    }
}