# Career progression and settings

## Career progression
- `CareerProgressionService.RecordMatch` records one completed match, updates win/draw/loss totals and applies a non-negative in-game currency reward.
- `UnlockItem` records a unique unlocked cosmetic or career item.
- The current save is local PlayerPrefs JSON. It is not cloud-backed, tamper-proof or shared across devices.

## Settings
- `StrikoraGameSettings` stores volume, quality level and target frame rate locally.
- Call `ApplySavedSettings()` during application startup.
- Quality levels depend on the quality tiers configured in the final Unity project. Device profiling is still required before selecting release defaults.
