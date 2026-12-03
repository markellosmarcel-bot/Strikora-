using UnityEngine;

namespace Strikora.Performance
{
    /// <summary>Runtime quality scaling for stable frame pacing on mobile and desktop.</summary>
    public sealed class PerformanceManager : MonoBehaviour
    {
        [SerializeField] private int mobileTargetFps = 30;
        [SerializeField] private int desktopTargetFps = 60;
        [SerializeField] private float lowFpsThreshold = 27f;
        [SerializeField] private float recoveryFpsThreshold = 43f;
        [SerializeField] private float sampleInterval = 2f;

        private float sampleTime;
        private int tier = 1; // 0 low, 1 medium, 2 high
        private float smoothedFps;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = Application.isMobilePlatform ? mobileTargetFps : desktopTargetFps;
            QualitySettings.vSyncCount = 0;
            QualitySettings.maxQueuedFrames = 2;
            QualitySettings.streamingMipmapsActive = true;
            ApplyTier();
        }

        private void Update()
        {
            float instant = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            smoothedFps = smoothedFps <= 0 ? instant : Mathf.Lerp(smoothedFps, instant, 0.08f);
            sampleTime += Time.unscaledDeltaTime;
            if (sampleTime < sampleInterval) return;
            sampleTime = 0;

            if (smoothedFps < lowFpsThreshold && tier > 0) { tier--; ApplyTier(); }
            else if (smoothedFps > recoveryFpsThreshold && tier < 2) { tier++; ApplyTier(); }
        }

        private void ApplyTier()
        {
            int mobileTier = Application.isMobilePlatform ? Mathf.Min(tier, 1) : tier;
            QualitySettings.SetQualityLevel(mobileTier, true);
            QualitySettings.antiAliasing = mobileTier == 2 ? 2 : 0;
            QualitySettings.shadowResolution = mobileTier == 2 ? ShadowResolution.Medium : ShadowResolution.Low;
            QualitySettings.shadows = mobileTier == 0 ? ShadowQuality.Disable : ShadowQuality.HardOnly;
            QualitySettings.lodBias = mobileTier == 2 ? 1.2f : mobileTier == 1 ? 0.8f : 0.55f;
            QualitySettings.maximumLODLevel = mobileTier == 0 ? 1 : 0;
        }
    }
}