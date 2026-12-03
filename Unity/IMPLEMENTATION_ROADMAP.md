# STRIKORA — implementation and release checklist

## Source foundations added
- Match substitution validation and configurable substitution limits.
- Team tactical profile (pressing, build-up, defensive line, width, tempo, aggression).
- League standings and fixture-result recording with points, goal difference and goals-for tie-breaks.
- Local career save/load service with a schema version.
- Eleven-language localization table data structure (French, English, Swahili, Arabic, Spanish, Portuguese, German, Italian, Turkish, Chinese and Japanese).
- Premium entitlement gate, deliberately separated from store billing.

## Not implemented or verified
These are not finished game features yet; they require actual Unity project integration and device testing:
1. Full Unity project configuration, package manifest, scenes, prefabs, UI, audio and input wiring.
2. Original or licensed photoreal humanoid football/basketball models, face/body customization, kits, stadiums and animation libraries.
3. Complete football and basketball simulation rules, referee logic, match AI, tactics behavior and competition scheduling.
4. Localization content for every screen, commentary, tutorials, accessibility strings and right-to-left Arabic layout.
5. Cloud saves, accounts, multiplayer networking, anti-cheat, moderation and server-authoritative results.
6. Google Play Billing, Apple StoreKit in-app purchases, desktop/web commerce, receipt validation, restore purchases and regional tax handling.
7. Unity compilation, automated tests, profiling, security review, accessibility checks and QA on physical Android/iPhone/desktop devices.
8. Signed Android App Bundle/APK, iOS archive/IPA and desktop installers, store listing assets, privacy disclosures and store review.

## Release gates
- Do not publish a paid release until platform billing is integrated and verified by each store.
- Do not advertise multiplayer or cross-platform account sync until server infrastructure exists and is tested.
- Do not promise crash-free or lag-free operation; establish measurable quality targets and test on representative low-, mid- and high-tier devices.
- Vercel deployment is a web preview and does not build native Unity binaries.
