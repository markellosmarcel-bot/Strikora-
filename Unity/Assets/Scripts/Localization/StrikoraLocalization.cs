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
            { "match.prematch", new[] { "Avant-match", "Pre-match", "Kabla ya mechi", "قبل المباراة", "Antes del partido", "Pré-jogo", "Vor dem Spiel", "Pre-partita", "Maç öncesi", "赛前", "試合前" } },
            { "match.firstperiod", new[] { "Première mi-temps", "First half", "Kipindi cha kwanza", "الشوط الأول", "Primera parte", "Primeiro tempo", "Erste Halbzeit", "Primo tempo", "İlk yarı", "上半场", "前半" } },
            { "match.secondperiod", new[] { "Deuxième mi-temps", "Second half", "Kipindi cha pili", "الشوط الثاني", "Segunda parte", "Segundo tempo", "Zweite Halbzeit", "Secondo tempo", "İkinci yarı", "下半场", "後半" } },
            { "match.playing", new[] { "En cours", "Playing", "Inachezwa", "جاري اللعب", "En juego", "Em jogo", "Im Spiel", "In corso", "Oynanıyor", "比赛中", "試合中" } },
            { "match.break", new[] { "Pause", "Break", "Mapumziko", "استراحة", "Descanso", "Intervalo", "Pause", "Intervallo", "Mola", "休息", "休憩" } },
            { "match.quarter", new[] { "Quart", "Quarter", "Robo", "الربع", "Cuarto", "Quarto", "Viertel", "Quarto", "Çeyrek", "节", "クォーター" } },
            { "common.confirm", new[] { "Confirmer", "Confirm", "Thibitisha", "تأكيد", "Confirmar", "Confirmar", "Bestätigen", "Conferma", "Onayla", "确认", "確認" } },
            { "common.cancel", new[] { "Annuler", "Cancel", "Ghairi", "إلغاء", "Cancelar", "Cancelar", "Abbrechen", "Annulla", "İptal", "取消", "キャンセル" } },
            { "menu.football", new[] { "Football", "Football", "Kandanda", "كرة القدم", "Fútbol", "Futebol", "Fußball", "Calcio", "Futbol", "足球", "サッカー" } },
            { "menu.basketball", new[] { "Basketball", "Basketball", "Mpira wa kikapu", "كرة السلة", "Baloncesto", "Basquetebol", "Basketball", "Pallacanestro", "Basketbol", "篮球", "バスケットボール" } },
            { "menu.career", new[] { "Carrière", "Career", "Kazi", "المسيرة", "Carrera", "Carreira", "Karriere", "Carriera", "Kariyer", "生涯模式", "キャリア" } },
            { "menu.tournament", new[] { "Tournoi", "Tournament", "Mashindano", "بطولة", "Torneo", "Torneio", "Turnier", "Torneo", "Turnuva", "锦标赛", "大会" } },
            { "match.duration", new[] { "Durée du match", "Match duration", "Muda wa mechi", "مدة المباراة", "Duración del partido", "Duração da partida", "Spieldauer", "Durata della partita", "Maç süresi", "比赛时长", "試合時間" } },
            { "match.minutes10", new[] { "10 minutes", "10 minutes", "Dakika 10", "١٠ دقائق", "10 minutos", "10 minutos", "10 Minuten", "10 minuti", "10 dakika", "10分钟", "10分" } },
            { "match.minutes15", new[] { "15 minutes", "15 minutes", "Dakika 15", "١٥ دقيقة", "15 minutos", "15 minutos", "15 Minuten", "15 minuti", "15 dakika", "15分钟", "15分" } },
            { "match.minutes30", new[] { "30 minutes", "30 minutes", "Dakika 30", "٣٠ دقيقة", "30 minutos", "30 minutos", "30 Minuten", "30 minuti", "30 dakika", "30分钟", "30分" } },
            { "match.start", new[] { "Démarrer", "Start", "Anza", "ابدأ", "Iniciar", "Iniciar", "Starten", "Inizia", "Başlat", "开始", "開始" } },
            { "match.continue", new[] { "Continuer", "Continue", "Endelea", "متابعة", "Continuar", "Continuar", "Weiter", "Continua", "Devam et", "继续", "続ける" } },
            { "match.pass", new[] { "Passe", "Pass", "Pasi", "تمرير", "Pase", "Passe", "Pass", "Passaggio", "Pas", "传球", "パス" } },
            { "match.shoot", new[] { "Tirer", "Shoot", "Piga shuti", "تسديد", "Disparar", "Arremessar", "Schießen", "Tira", "Şut", "射门", "シュート" } },
            { "match.sprint", new[] { "Sprint", "Sprint", "Kimbia", "انطلاق", "Sprint", "Sprint", "Sprint", "Scatto", "Sprint", "冲刺", "ダッシュ" } },
            { "match.length", new[] { "Durée du match", "Match length", "Muda wa mechi", "مدة المباراة", "Duración del partido", "Duração da partida", "Spieldauer", "Durata della partita", "Maç süresi", "比赛时长", "試合時間" } },
            { "match.overtime", new[] { "Prolongation", "Overtime", "Muda wa ziada", "وقت إضافي", "Prórroga", "Prolongamento", "Verlängerung", "Supplementari", "Uzatma", "加时赛", "延長戦" } },
            { "common.loading", new[] { "Chargement…", "Loading…", "Inapakia…", "جارٍ التحميل…", "Cargando…", "A carregar…", "Wird geladen…", "Caricamento…", "Yükleniyor…", "正在加载…", "読み込み中…" } },
            { "common.error", new[] { "Une erreur est survenue", "Something went wrong", "Hitilafu imetokea", "حدث خطأ", "Se ha producido un error", "Ocorreu um erro", "Ein Fehler ist aufgetreten", "Si è verificato un errore", "Bir hata oluştu", "发生错误", "エラーが発生しました" } }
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
