# STRIKORA — Arena scene foundations

The Unity Editor now contains a scene generator at:

**STRIKORA → Scenes → Generate Football and Basketball Foundations**

It creates:
- `Assets/STRIKORA/Scenes/STRIKORA_Football.unity`
- `Assets/STRIKORA/Scenes/STRIKORA_Basketball.unity`

## Included in the generated foundations

- Separate football pitch and basketball court layouts.
- Field/court boundary markings and basic arena stand geometry.
- Directional lighting and a playable camera starting position.
- Football goal volumes connected to the football scoreboard.
- Basketball hoop scoring volumes connected to the basketball scoreboard. Basketball scores are only counted when the ball enters while descending.
- Match clock, scoreboard and sport-specific match-flow controllers.
- A rigidbody sports ball with football/basketball scoring triggers.
- Home and away team-lineup anchors configured to pass the ball target into the lightweight team AI.
- Runtime touch HUD with movement joystick, sprint, pass, shoot, score, match clock, pause/resume and 10/15/30-minute pre-match selection.
- A follow camera that binds to the first spawned home athlete; the HUD disables AI on that controlled athlete.
- Basic ball-seeking AI for the remaining spawned athletes.

## Required before enabling either scene for release

These are editable scene foundations, not completed production scenes. They deliberately do not create capsule athletes or claim to contain finished human art.

1. Import licensed production-quality human athlete models with valid Humanoid Avatars, skeletons, skinning and animation clips.
2. Create and assign AthleteProfile assets, team rosters, TeamDefinition and FormationDefinition assets to each TeamLineup anchor.
3. Assign the correct sport-specific kits, materials, animation controllers and player attributes.
4. Assign the home and away TeamDefinition and FormationDefinition assets to each TeamLineup anchor; import valid Humanoid player prefabs first.
5. Connect team tactics, possession, referee/foul logic, statistics, match end screens, audio, replays and robust player switching.
6. Add the finished scenes to Build Settings only after all team assets and production art are configured.
7. Run the Unity Editor release audit, compile, play-mode tests, performance profiling and device tests.

The generator adds the new scenes to Build Settings as **disabled** entries so an incomplete foundation cannot accidentally be shipped as a finished game.

## Verification status

The generator, runtime HUD and scoring/AI wiring are committed source code. The scenes are generated only when the menu command is run inside Unity Editor. This repository update does not itself run Unity Editor, generate .unity scene files, import 3D art, compile C#, or produce device builds. The lightweight AI and HUD are first playable foundations, not finished simulation systems.
