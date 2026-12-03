# STRIKORA release readiness

This checklist is intentionally strict. A GitHub commit or Vercel preview is not a native game release.

## Implemented source foundations in this repository
- Football/basketball shared athlete, input, ball, camera and performance scripts.
- Team profiles, formations, lineup spawning, substitutions and tactical settings.
- League standings, fixture result recording and knockout tie result recording.
- Basketball period/score rules foundation.
- Local career save data and player progression foundation.
- Eleven-language localization data structure.
- Premium entitlement flag/gate (no store payment processing).

## Required before a playable alpha
- [ ] Unity project metadata, package manifest and pinned package versions.
- [ ] Open every scene and resolve all compiler errors and missing references.
- [ ] Build playable football and basketball scenes with real game objects and UI.
- [ ] Add original or commercially licensed humanoid models, rigs, motion capture/animation, uniforms and stadium/court assets.
- [ ] Complete and validate sport-specific rules, AI, fouls, offsides, substitutions, overtime, possession, shot clock and match flow.
- [ ] Add input remapping, accessibility, audio, pause/resume and settings.
- [ ] Add localization content for every user-facing string; validate Arabic RTL layout.
- [ ] Add automated edit/play mode tests and save migration tests.
- [ ] Profile on low-, mid- and high-tier devices; fix crashes, thermal throttling and frame drops.

## Required before public paid launch
- [ ] Secure accounts, server-authoritative online matches, anti-cheat and moderation if multiplayer is offered.
- [ ] Implement and test Google Play Billing and Apple StoreKit, receipt verification, restore purchases and entitlement synchronization.
- [ ] Prepare signed AAB, IPA and desktop installers with platform-specific privacy declarations.
- [ ] Complete store screenshots, age rating, content declarations, support contact and review submissions.
- [ ] Complete legal, privacy, security and payment compliance review.

## Current state
No Unity compilation, native build, signing, device QA, billing verification or store submission has been performed in this workflow. Do not tell players that STRIKORA is ready to download or that Premium purchases work until these gates are passed.
