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
- A rigidbody sports ball.
- Home and away team-lineup anchor objects.

## Required before enabling either scene for release

These are editable scene foundations, not completed production scenes. They deliberately do not create capsule athletes or claim to contain finished human art.

1. Import licensed production-quality human athlete models with valid Humanoid Avatars, skeletons, skinning and animation clips.
2. Create and assign AthleteProfile assets, team rosters, TeamDefinition and FormationDefinition assets to each TeamLineup anchor.
3. Assign the correct sport-specific kits, materials, animation controllers and player attributes.
4. Add the complete match HUD, 10/15/30-minute selection UI, pause/continue/end screens and mobile joystick/action controls.
5. Wire camera follow to the selected controlled athlete, and connect input, ball actions, AI, possession, fouls and match statistics.
6. Add the finished scenes to Build Settings only after the missing scene references are configured.
7. Run the Unity Editor release audit, compile, play-mode tests, performance profiling and device tests.

The generator adds the new scenes to Build Settings as **disabled** entries so an incomplete foundation cannot accidentally be shipped as a finished game.

## Verification status

The generator and scoring scripts are committed source code. The scenes are generated only when the menu command is run inside Unity Editor. This repository update does not itself run Unity Editor, generate .unity scene files, import 3D art, compile C#, or produce device builds.
