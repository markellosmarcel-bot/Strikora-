using System;
using UnityEngine;

namespace Strikora.Localization {
    [Serializable] public sealed class LocalizedEntry {
        public string key;
        [TextArea] public string[] translations = new string[11];
    }
    [CreateAssetMenu(fileName = "LocalizationTable", menuName = "STRIKORA/Localization Table")]
    public sealed class LocalizationTable : ScriptableObject {
        // Index order: fr, en, sw, ar, es, pt, de, it, tr, zh, ja.
        public string[] languageCodes = { "fr", "en", "sw", "ar", "es", "pt", "de", "it", "tr", "zh", "ja" };
        public LocalizedEntry[] entries;
        public string Get(string key, string languageCode) {
            if (entries == null) return key;
            int languageIndex = Array.IndexOf(languageCodes, languageCode);
            foreach (var entry in entries) {
                if (entry == null || entry.key != key) continue;
                if (languageIndex >= 0 && entry.translations != null && languageIndex < entry.translations.Length && !string.IsNullOrEmpty(entry.translations[languageIndex])) return entry.translations[languageIndex];
                return key;
            }
            return key;
        }
    }
}