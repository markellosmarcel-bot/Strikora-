# STRIKORA development status

## Added to source
- Unity C# foundation for athlete movement and Animator parameters
- Adaptive quality manager and target frame pacing
- Virtual joystick and touch action button components
- Keyboard/mobile input bridge
- Rigidbody sports ball with capped velocity and kick impulse
- Configurable match clock and asynchronous scene loading helper

## Integration still required in Unity Editor
- Create the Unity 6 LTS project and scenes; attach scripts to GameObjects.
- Import properly licensed photoreal human athlete models with Humanoid rigs.
- Import and retarget run, sprint, turn, dribble, pass, shoot, tackle, jump and celebration animation clips.
- Build touch UI Canvas and connect joystick/action button references.
- Configure colliders, ball materials, goals/hoops, camera, lighting and stadium assets.
- Implement complete football and basketball rules, AI, teams, career, multiplayer, save data and platform purchases.
- Profile builds on representative Android/iOS/desktop hardware and fix measured bottlenecks.

## Performance caveat
These scripts provide foundations, not proof of smooth performance. FPS targets and quality scaling are initial defaults. Actual performance depends on imported character meshes, animation rigs, stadium complexity, shaders, device thermals and build settings. Do not advertise a no-lag guarantee before device testing.

## Current platform truth
The Unity folder is source code only. Vercel hosts the separate web preview and does not compile Unity native projects. Native Android, iOS and desktop builds require Unity build environments, signing and platform-specific QA.
