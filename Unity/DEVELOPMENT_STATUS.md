# STRIKORA development status

## Source foundations committed
- Shared athlete movement, Animator bridge, mobile joystick, touch action input and keyboard/mobile input bridge.
- Rigidbody sports ball, match clock, camera follow, asynchronous scene loading and adaptive performance defaults.
- Team definitions, formations, lineup spawning, Humanoid asset validation, substitution rules and tactical profiles.
- League standings, fixture result recording and knockout tournament tie result foundation.
- Basketball period and scoring foundation.
- Career save/load data and player progression.
- Eleven-language localization table structure: French, English, Swahili, Arabic, Spanish, Portuguese, German, Italian, Turkish, Chinese and Japanese.
- Premium entitlement gate, intentionally separate from real store billing.

## Still required to make it a playable complete game
- Create and configure a complete Unity 6 LTS project, package manifest, scenes, prefabs, UI, audio and platform input.
- Import original or properly licensed realistic humanoid athlete models, rigs, uniforms, stadiums/courts and animation clips.
- Complete football and basketball simulation, advanced sport-specific AI, referee/foul detection, tactics behavior, match-end screens and polished match flow.
- Add all translated strings and validate Arabic right-to-left layout.
- Integrate secure online services, multiplayer and cloud saves if those modes are included.
- Integrate Google Play Billing and Apple StoreKit with server-side receipt validation and restore purchases.
- Compile, run automated tests, profile and fix issues on physical Android, iPhone and desktop devices.

## Release status — not ready for public launch
This repository contains source foundations, not a finished playable game. No Unity compilation, native APK/AAB, iOS IPA or desktop installer has been built or signed. No gameplay QA, device performance test, payment verification or store review has been completed. Vercel hosts the separate web preview; it does not compile Unity native games.

Do not promise zero crashes, no lag, working Premium purchases, multiplayer, or earnings before the relevant systems are implemented and tested.


## Additional foundations added 2026-12-03
- Team lineup now tracks active roster IDs and bench IDs and supports validated field/bench swaps for substitutions.
- SubstitutionManager records player changes and enforces a configurable maximum count.
- LeagueTable calculates standings and deterministic tiebreak order.
- TournamentFixture validates knockout fixtures and records decisive results.
- BasketballShotClock provides possession countdown, violation event and offensive-rebound reset.
- PlayerCareerSave and CareerSaveService provide a local JSON save foundation.
- PremiumEntitlement defines the data contract for a server-verified store entitlement; it is not a live store integration.

## Release gate remains closed
No rigged realistic human models or animation libraries have been imported; full production football and basketball scenes are not assembled; the Unity project has not been compiled; no Android/iOS/desktop native package has been generated; store billing is not connected; and no device QA has been performed. Vercel deployments host the web project only and do not certify or compile the Unity game.

- MatchFlowController now coordinates first half, half-time, second half, pause/resume and optional extra time through MatchClock.
- MatchClock exposes a configurable duration for period-based football flow.
- BasketballScoring provides validated 1/2/3-point scoring calls through MatchScoreboard.
- StrikoraLocalization includes starter UI labels in all eleven requested languages, saves language choice locally and exposes Arabic RTL state.

- FootballMatchRules tracks confirmed fouls, penalty awards and player cautions/send-offs; foul detection must be supplied by the referee/gameplay layer.
- MatchStatistics tracks shots, passes, tackles, corners, offsides, fouls, saves and possession time.
- BasketballPossession coordinates team possession, turnovers, offensive rebounds and shot-clock violations.
- BasketballShotClock now resets to 14 seconds on an offensive rebound and emits remaining-time updates.
- SubstitutionManager now tracks the five-substitution limit and three substitution windows; half-time can be opened without consuming a window.

- CareerProgressionService records completed match outcomes, non-negative in-game rewards and unique unlocks in the local career save.
- StrikoraGameSettings persists volume, quality and target frame rate and applies saved values before the first scene.

- MatchDurationSettings adds persistent 10, 15 and 30 minute total-match choices shared by football and basketball.
- MatchDurationSelector exposes simple methods for pre-match UI buttons.
- FootballMatchFlowController divides the chosen total duration into two equal halves.
- BasketballMatchFlowController divides the chosen total duration into four equal periods, with breaks and pause/resume.
- MatchClock now reports remaining time and pauses cleanly; all match durations use real elapsed seconds.

- Football discipline now reports a yellow card for each caution and a separate send-off event on the second yellow; a direct red card reports a red card and send-off.
- Basketball possession distinguishes same-team offensive rebounds (14-second reset) from defensive rebounds (new 24-second possession).
- Failed substitution validation no longer consumes one of the three substitution windows; a window is opened only after the requested player change is validated.

- TacticalInstructions assets now define pressing intensity, attacking approach, pressure range, width and defensive-line settings; TeamTacticsController applies the supported runtime settings to team AI.
- SimpleTeamAI now accepts runtime tactical targets and pressure/movement parameters.
- MatchCareerRecorder connects completed football and basketball scores to the local career progression and virtual currency reward system; tied basketball games await a winner/overtime resolution.
- TeamSelection now rejects selecting the same club for both sides and validates club IDs.
- LeagueTable ranking handles null entries and clamps invalid negative score/point inputs.
- LeagueScheduleGenerator creates single- or double-round-robin schedules, including odd-sized leagues with a bye.

- Career save schema now stores owned athlete IDs, individual career statistics, development points, contract duration and transfer value.
- CareerTransferMarket supports virtual-currency signings, contract renewals and squad releases.
- CareerAthleteDevelopment tracks appearances, goals, assists and earned development points, with career-only rating bonuses.
- CareerSeasonService advances seasons and expires contracts that reach zero remaining seasons.
- TournamentProgression creates knockout rounds only after every fixture has a winner and rejects duplicate or unresolved rounds.

- CupBracketGenerator builds knockout brackets for arbitrary entrant counts and assigns automatic byes; played ties require a decisive score.
- CupBracketSaveService persists cup bracket state locally in PlayerPrefs.
- CompetitionSeason records league results for registered clubs and exposes a ranked table.
- Competition UI, fixture duplicate prevention, cloud synchronization, and live online multiplayer transport are not implemented yet.

- BasketballMatchFlowController supports repeated five-minute overtime periods when regulation or overtime ends tied, provided a MatchScoreboard is assigned in the Inspector.
- Career save schema includes free-agent IDs. CareerTransferMarket requires players to be registered before signing and returns released players to free agency; expired contracts also enter free agency.
- These additions are source-level only and have not been compiled or exercised in Unity.


## Consolidated development pass — 2026-12-03
- Knockout progression now supports a deterministic bye for an odd number of advancing clubs and stops once one champion remains.
- Added group-stage round-robin schedule generation with validation against duplicate clubs/groups.
- Added group result recording with duplicate-result protection and standings ordered by points, goal difference and goals scored.
- Added online services/Premium integration contract and consolidated release handoff documentation.
- These additions are source-level only; they have not been compiled or tested in Unity.

## Remaining hard blockers
The project still requires real humanoid 3D assets and animation clips, complete assembled football/basketball scenes and UI, full localization tables, multiplayer/cloud backend, live Apple/Google billing with server receipt verification, Unity compilation, native platform builds, device QA, signing and store review. A Vercel web preview does not satisfy any native Unity build or gameplay QA requirement.

- Added MatchDurationMenu UI bridge for 10/15/30-minute pre-match buttons; it must still be wired to actual Unity scene Button/Text references.

- Added Unity project bootstrap: package manifest, Unity 6.0 LTS editor baseline, generated-file ignore rules and first-import instructions. Editor/package resolution and compilation remain unverified.


## Release tooling added — 2026-12-03
- Added a Unity Editor readiness audit at STRIKORA/Release/Run Full Readiness Audit. It checks enabled build scenes, humanoid athlete prefabs, animation clips, environment assets, localization source labels and key packages, then writes a blocker report to BuildReports.
- Added Unity Editor build entry points for Android APK, Windows 64-bit, macOS, Linux 64-bit and an iOS Xcode project. Builds stop when no valid scenes are configured; iOS requires macOS and Xcode.
- Removed the unverified editor revision suffix from ProjectVersion.txt; the editor baseline remains 6000.0.65f1 and still requires local editor/package verification.
- These tools have been committed but cannot execute or validate a Unity build from GitHub/Vercel. No build or test result is implied.


## Latest source hardening — 3 December 2026

- Football discipline is now tracked by team and player ID, preventing same-ID players on opposing teams from sharing yellow/red-card state. Side-aware queries are available while legacy query overloads remain.
- Team lineup creation now rejects duplicate/empty roster IDs, handles failed humanoid prefab spawns safely, and keeps failed-to-spawn athletes on the bench rather than silently losing them. Substitutions validate the outgoing instance before replacing it.
- Career save loading now normalizes older/malformed saves, initializes missing collections, removes duplicate/invalid IDs and orphan athlete records, clamps invalid statistics and monetary values, and preserves a versioned schema marker.
- These are source-level changes committed to GitHub. They have not yet been compiled or exercised in Unity Editor or on physical devices.


## Arena foundations and scoring — 3 December 2026

- Added `StrikoraArenaSceneBuilder.cs`, an Editor command that generates separate editable football and basketball arena foundations with pitch/court geometry, lighting, camera, match systems, ball, team-lineup anchors, and goal/hoop scoring triggers.
- Added `GoalScoringTrigger.cs`; football goals award points to the configured side through the match scoreboard.
- Updated `BasketballHoop.cs` to award points through the scoreboard only when the ball enters the hoop trigger while descending.
- Updated the legacy training bootstrap to reject missing or invalid Humanoid prefabs. Capsule placeholder athletes are no longer generated.
- The scene generator registers its scenes as disabled Build Settings entries. Human 3D assets, full HUD, player/team assignments, touch controls, AI/possession wiring, compilation and device tests remain release blockers.
- The Editor menu must be run in Unity to create the actual `.unity` files. The source code has been committed; no generated scene or native binary is claimed in this GitHub-only workflow.


## Athlete ball actions (source committed)

- Added `AthleteBallActions.cs` with public `Pass()`, `Shoot()`, and `SetBasketballMode(bool)` methods for mobile HUD buttons or other UI.
- The component finds the closest `SportsBall` within its interaction radius, applies a directional impulse through the existing ball controller, and uses optional `Pass` / `Shoot` Animator triggers only when those triggers exist.
- Keyboard fallback: `E` pass, `F` shoot, `Q` toggle basketball mode. The profile spawner attaches this component to validated Humanoid athletes.
- This is source-level integration only. The action buttons still need to be connected in the generated scene/HUD, and the actual feel, animations, and physics need Unity play-mode testing.

- Added `AthleteActionButtonBinder.cs` to connect Unity UI buttons to pass, shoot, football mode, and basketball mode. Assign the four Button references and call `Bind()` with the active athlete's `AthleteBallActions` when the controlled player changes.

## Runtime match interface and arena wiring — source committed 2026-12-03
- RuntimeMatchHUD.cs builds a touch-oriented HUD at runtime: movement joystick, sprint, pass, shoot, scoreboard, clock, pause/resume and match-period continuation.
- The pre-match panel exposes the requested 10/15/30-minute choices and hides after starting a match.
- Generated football and basketball scenes now wire the HUD to their own scoreboards, clocks and match-flow controllers.
- FollowCamera is attached to each generated camera and binds to the first spawned home athlete when available.
- TeamLineup exposes its first active player, auto-spawns configured lineups and attaches lightweight ball-seeking AI to spawned athletes. The HUD disables AI on the controlled home athlete.
- Team lineup ball targets are serialized into generated scenes; the release audit checks for the two generated arena scene files.
- AthleteActionButtonBinder.cs and AthleteBallActions.cs provide callable pass/shoot actions for mobile UI and keyboard fallback.

- Added StrikoraBuildAutomation.cs and a manual GitHub Actions workflow for Android APK/AAB, Windows, Linux, macOS and iOS Xcode-project builds. It requires generated scene files and a UNITY_LICENSE repository secret; the workflow has not yet been run.
- Expanded the match HUD translation table and runtime labels for the eleven requested languages, including football periods and basketball quarters.

## Verification boundary
All changes above are committed source code only. The Unity Editor has not been run in this environment: .unity scene files are not confirmed generated, no Humanoid character models or animation packs have been imported, and C# compilation/play-mode tests have not been executed. The runtime HUD and AI therefore remain unverified until opened and tested in Unity 6. Premium store billing and receipt verification are still not connected.
