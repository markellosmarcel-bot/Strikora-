using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strikora.Localization
{
    public enum StrikoraLanguage { French, English, Swahili, Arabic, Spanish, Portuguese, German, Italian, Turkish, Chinese, Japanese }

    /// <summary>Lightweight built-in UI localization. Expand this table as screens are implemented.</summary>
    public sealed class StrikoraLocalization : MonoBehaviour
    {
        private const string PreferenceKey = "STRIKORA_LANGUAGE";
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "menu.play", new[] { "Jouer", "Play", "Cheza", "العب", "Jugar", "Jogar", "Spielen", "Gioca", "Oyna", "开始游戏", "プレイ" } },
            { "menu.settings", new[] { "Paramètres", "Settings", "Mipangilio", "الإعدادات", "Ajustes", "Definições", "Einstellungen", "Impostazioni", "Ayarlar", "设置", "設定" } },
            { "menu.premium", new[] { "Premium", "Premium", "Premium", "بريميوم", "Premium", "Premium", "Premium", "Premium", "Premium", "高级版", "プレミアム" } },
            { "menu.quit", new[] { "Quitter", "Quit", "Toka", "خروج", "Salir", "Sair", "Beenden", "Esci", "Çıkış", "退出", "終了" } },
            { "match.pause", new[] { "Pause", "Pause", "Simama", "إيقاف مؤقت", "Pausa", "Pausa", "Pause", "Pausa", "Duraklat", "暂停", "一時停止" } },
            { "match.resume", new[] { "Reprendre", "Resume", "Endelea", "استئناف", "Continuar", "Retomar", "Fortsetzen", "Riprendi", "Devam et", "继续", "再開" } },
            { "match.home", new[] { "Domicile", "Home", "Nyumbani", "الفريق المضيف", "Local", "Casa", "Heim", "Casa", "Ev sahibi", "主队", "ホーム" } },
            { "match.away", new[] { "Extérieur", "Away", "Ugenini", "الفريق الضيف", "Visitante", "Visitante", "Auswärts", "Ospite", "Deplasman", "客队", "アウェイ" } },
            { "match.halftime", new[] { "Mi-temps", "Half-time", "Mapumziko", "استراحة الشوطين", "Descanso", "Intervalo", "Halbzeit", "Intervallo", "Devre arası", "中场休息", "ハーフタイム" } },
            { "match.finished", new[] { "Match terminé", "Match finished", "Mechi imeisha", "انتهت المباراة", "Partido finalizado", "Jogo terminado", "Spiel beendet", "Partita terminata", "Maç bitti", "比赛结束", "試合終了" } },
            { "common.confirm", new[] { "Confirmer", "Confirm", "Thibitisha", "تأكيد", "Confirmar", "Confirmar", "Bestätigen", "Conferma", "Onayla", "确认", "確認" } },
            { "common.cancel", new[] { "Annuler", "Cancel", "Ghairi", "إلغاء", "Cancelar", "Cancelar", "Abbrechen", "Annulla", "İptal", "取消", "キャンセル" } }
        };

        public StrikoraLanguage CurrentLanguage { get; private set; } = StrikoraLanguage.English;
        public bool IsRightToLeft => CurrentLanguage == StrikoraLanguage.Arabic;
        public event Action<StrikoraLanguage> OnLanguageChanged;

        private void Awake()
        {
            int saved = PlayerPrefs.GetInt(PreferenceKey, (int)StrikoraLanguage.English);
            SetLanguage((StrikoraLanguage)Mathf.Clamp(saved, 0, 10), false);
        }
        public void SetLanguage(StrikoraLanguage language) { SetLanguage(language, true); }
        private void SetLanguage(StrikoraLanguage language, bool save)
        {
            CurrentLanguage = language;
            if (save) { PlayerPrefs.SetInt(PreferenceKey, (int)language); PlayerPrefs.Save(); }
            OnLanguageChanged?.Invoke(language);
        }
        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (!Table.TryGetValue(key, out var values)) return key;
            int index = (int)CurrentLanguage;
            return index >= 0 && index < values.Length ? values[index] : values[1];
        }
        public static IReadOnlyCollection<string> AvailableKeys => Table.Keys;
    }
}
