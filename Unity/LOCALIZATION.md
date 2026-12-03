# STRIKORA localization

The built-in `StrikoraLocalization` service currently includes a starter set of common menu and match labels in eleven languages:

- French
- English
- Swahili
- Arabic
- Spanish
- Portuguese
- German
- Italian
- Turkish
- Chinese (Simplified)
- Japanese

English is the fallback language for missing keys. The selected language is stored locally. Arabic is identified as right-to-left through `IsRightToLeft`; each UI screen must apply RTL text direction, alignment, shaping and mirrored navigation deliberately. This service does not automatically translate text or configure every Unity UI component.

When adding a screen, add every user-facing string to the table and have UI components call `Get(key)` rather than hard-coding visible text. Native review by fluent speakers and layout validation remain required before release.
