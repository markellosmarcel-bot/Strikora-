# STRIKORA consolidated release handoff

## Implemented source foundations
- Football and basketball match clock, match phases, selected match duration (10, 15 or 30 minutes), scoreboard, runtime touch HUD, scoring triggers, follow camera and lightweight ball-seeking AI foundations.
- Team/formation/lineup foundations, substitution validation, tactical profiles and lightweight AI steering.
- League schedule and standings, knockout progression, group-stage schedule and group result standings.
- Career local save, virtual-currency transfer market, athlete progression and season progression.
- Starter localization labels and match HUD controls for French, English, Swahili, Arabic, Spanish, Portuguese, German, Italian, Turkish, Chinese and Japanese.
- Premium entitlement contract and performance settings.

## Mandatory remaining production work
1. Open the project in the exact supported Unity Editor version, generate the two arena scenes and resolve compiler/package errors.
2. Import licensed rigged humanoid athlete models, animation controllers, uniforms, stadiums, pitch, court, ball and audio assets.
3. Finish the generated football and basketball arena scenes, add team assets, advanced match screens, tutorials, settings, possession and complete sport-specific rules.
4. Complete sport-specific movement, ball physics, team formations/roles, referee logic, basketball rules, AI decision making and replay.
5. Finish all translated strings, font assets, Arabic RTL and CJK layout verification.
6. Deploy authoritative multiplayer, account service and revision-safe cloud save backend if online play is offered.
7. Integrate Apple/Google billing and server receipt verification; test purchase, restore, refund and expiry.
8. Add the UNITY_LICENSE GitHub Actions secret, run the manual native build workflow, run EditMode/PlayMode tests, profile devices, fix crashes and test offline/network edge cases.
9. Complete signing, privacy policy, age rating, store listing, support contact and store review.

## Build and test status
No Unity build, native Android package, iOS archive, desktop installer, payment verification, multiplayer backend or physical-device QA is confirmed by this repository update. Do not label the game release-ready until each relevant acceptance item is evidenced.
