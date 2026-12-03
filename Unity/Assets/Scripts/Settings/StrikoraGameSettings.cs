using UnityEngine;
namespace Strikora.Settings
{
    /// <summary>Local settings for audio, quality and frame-rate targets.</summary>
    public static class StrikoraGameSettings
    {
        private const string VolumeKey = "strikora.settings.volume";
        private const string QualityKey = "strikora.settings.quality";
        private const string FpsKey = "strikora.settings.fps";
        public static float Volume => PlayerPrefs.GetFloat(VolumeKey, 1f);
        public static int QualityLevel => PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        public static int TargetFrameRate => PlayerPrefs.GetInt(FpsKey, 60);
        public static void SetVolume(float value)
        {
            float volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, volume);
            AudioListener.volume = volume;
            PlayerPrefs.Save();
        }
        public static void SetQuality(int level)
        {
            int safeLevel = Mathf.Clamp(level, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            PlayerPrefs.SetInt(QualityKey, safeLevel);
            QualitySettings.SetQualityLevel(safeLevel, true);
            PlayerPrefs.Save();
        }
        public static void SetTargetFrameRate(int fps)
        {
            int safeFps = Mathf.Clamp(fps, 30, 120);
            PlayerPrefs.SetInt(FpsKey, safeFps);
            Application.targetFrameRate = safeFps;
            PlayerPrefs.Save();
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]\n        private static void ApplyAtStartup() { ApplySavedSettings(); }\n\n        public static void ApplySavedSettings()
        {
            AudioListener.volume = Volume;
            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(Mathf.Clamp(QualityLevel, 0, QualitySettings.names.Length - 1), true);
            Application.targetFrameRate = Mathf.Clamp(TargetFrameRate, 30, 120);
        }
    }
}