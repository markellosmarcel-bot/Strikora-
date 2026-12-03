# STRIKORA Unity 3D foundation

This folder is the native 3D game foundation. The existing Vercel page remains a separate web preview; it is not the Unity game.

## Target
- Unity 6 LTS (use the latest supported 6.x LTS patch in Unity Hub)
- Android, iOS, Windows, macOS and Linux
- Football and basketball modules sharing athlete, animation, camera, input and performance systems

## Current source foundation
- Animator-ready humanoid athlete controller
- Training pitch bootstrap
- Runtime performance manager with adaptive quality, mobile FPS cap, LOD bias and reduced shadows on lower tiers

## Required human character assets
Import licensed, rigged humanoid FBX characters with a Unity Humanoid Avatar into `Assets/Resources/Characters`, then assign a prefab to `MatchBootstrap.humanoidAthletePrefab`. The fallback capsules are development placeholders only; they are not the final human models. Add original or properly licensed skin, hair, face, uniform and animation assets. Do not ship unlicensed club badges, player likenesses or broadcast assets.

## Create the first Unity scene
1. Open Unity Hub on a computer or supported cloud build environment and create/open a Unity 6 LTS 3D project.
2. Copy this `Assets` folder into the Unity project.
3. Create a scene named `TrainingGround`; add an empty GameObject with `MatchBootstrap`.
4. Assign a pitch material and a rigged Humanoid athlete prefab.
5. Add a camera tagged MainCamera.
6. Configure quality tiers and platform settings in Project Settings.

## Performance rules
- Start with a 30 FPS mobile target and 60 FPS desktop target; raise mobile targets only after profiling.
- Use GPU/CPU profiling on low, mid and high tier devices before release.
- Use LOD groups, baked lighting, pooled effects/balls, compressed textures, capped particle counts and asynchronous scene loading.
- Keep online simulation authoritative on the server; never trust client-reported match results.
- Do not load all stadiums, teams or high-resolution assets into memory at startup.

## Important status
This is source code, not a compiled APK, IPA or desktop build. Realistic human models, animation clips, full football/basketball rules, input UI, networking, save systems, store billing and device QA still need implementation. A smooth experience cannot be guaranteed until builds are profiled on target devices.
