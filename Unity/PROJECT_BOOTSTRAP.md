# STRIKORA Unity project bootstrap

## Editor baseline
The repository is pinned to the Unity 6.0 LTS line (6000.0.65f1) as a starting baseline. Confirm that this exact editor revision is available to the build machine before opening the project. The package manifest pins the Input System, UGUI, Localization and Unity Test Framework packages.

## First editor pass
1. Open the Unity/ directory in Unity Hub with the pinned editor revision.
2. Allow Package Manager to resolve the manifest and commit the generated Packages/packages-lock.json.
3. Resolve all compiler and serialization errors before scene assembly.
4. Configure Active Input Handling to Both while migrating any legacy input components.
5. Create and commit the actual football and basketball scenes, prefabs, UI assets, input action asset, render pipeline settings and build profiles.
6. Run EditMode and PlayMode tests; record editor version, platform, device, logs and results.

## Important
This is project scaffolding, not evidence of a successful Unity import or build. The editor revision and package versions must be verified by opening the project in Unity. Do not infer that native builds exist from the presence of this manifest.
