using UnityEngine;
namespace Strikora.Gameplay
{
    /// <summary>Shared match-length choices for both sports: total real-time match duration.</summary>
    public static class MatchDurationSettings
    {
        private const string Key = "STRIKORA_MATCH_DURATION_MINUTES";
        public static int SelectedMinutes => Normalize(PlayerPrefs.GetInt(Key, 10));
        public static bool IsSupported(int minutes) => minutes == 10 || minutes == 15 || minutes == 30;
        public static bool Select(int minutes)
        {
            if (!IsSupported(minutes)) return false;
            PlayerPrefs.SetInt(Key, minutes);
            PlayerPrefs.Save();
            return true;
        }
        private static int Normalize(int value) => IsSupported(value) ? value : 10;
    }
}