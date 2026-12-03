# STRIKORA — release blockers
This repository is systems scaffolding, not a complete compiled or device-tested game.

## Required production work
1. Human 3D athletes: commission/license rigged humanoid football and basketball models, confirm rights, import LODs/textures/skins, configure Humanoid avatars and retarget animation clips for locomotion, turns, tackles, passes, shots, dribbling, rebounds, celebrations and goalkeeping.
2. Playable scenes: run the committed scene generator or CI build, then finish team assets, realistic arena art, input actions, ball/court physics, referees/rules, advanced AI, match-end/settings screens, audio, replay and save/load.
3. Premium: implement Unity IAP for Apple/Google, desktop/web flow as applicable, server-side receipt verification, restore, refunds/revocation and entitlement persistence. Never embed secrets in the client. PremiumEntitlement.cs is a contract only, not an integration.
4. Localization: Unity Localization tables/assets for French, English, Swahili, Arabic, Spanish, Portuguese, German, Italian, Turkish, Chinese and Japanese; test RTL and CJK fonts.
5. Native builds: compile Android AAB/APK, iOS archive on macOS/Xcode, and desktop targets with compatible Unity Editor. Vercel is not a Unity native build service.
6. QA: Unity compilation, EditMode/PlayMode tests, low/mid/high device profiling, touch, offline/resume, memory, thermal, purchases/restore/refunds, accessibility, localization, crash and network-failure testing.
7. Store release: signing keys/certificates, privacy policy, age ratings, listings, screenshots, support contact and review submissions.

## Added foundations
Substitution validation/history; league table ranking; knockout fixture result validation; Premium entitlement/verifier contract; football and basketball arena scene generator; runtime touch HUD and 10/15/30-minute selector; scoring triggers; follow camera; basic ball-seeking team AI; eleven-language match HUD labels; manual GitHub Actions native build workflow and Unity CI build entry point.

## Not completed or verified
No real human 3D assets/animations imported; generated scene files are not yet confirmed; no complete production football/basketball simulation; no payment provider or receipt-verification backend connected; no Unity compilation/native builds confirmed; no physical-device QA. Source-only changes cannot honestly be marked complete.
