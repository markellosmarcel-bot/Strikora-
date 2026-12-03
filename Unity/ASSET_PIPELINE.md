# STRIKORA human-character and 3D asset pipeline

## Human athletes (required for the requested visual quality)
1. Source original or commercially licensed photorealistic human athlete meshes. Confirm redistribution rights for game builds.
2. Require full-body topology, face textures, hair, skin materials, UVs and humanoid skeleton.
3. Import FBX as Humanoid; configure Avatar mapping and validate the T-pose.
4. Retarget separate animation clips: idle, jog, sprint, stop, turn, dribble, pass, shoot, tackle, jump, land, rebound, block and celebration.
5. Use shared materials and texture atlases where practical; use LOD0/1/2/3 meshes and GPU instancing for crowds.
6. Create multiple body types, skin tones, hairstyles and uniforms. Avoid depicting real athletes without likeness rights.

## Stadiums and arenas
- Build modular pitch/court, goal/rim, stands, tunnel and lighting assets.
- Bake static lighting for mobile; use limited real-time shadows around the active play area.
- Crowd should use low-cost impostors or instanced meshes at distance.
- Keep high-resolution textures out of mobile memory budgets.

## Animation and motion quality
- Use Animator state machines with locomotion blend trees.
- Add foot IK only where profiling allows.
- Use root-motion selectively; gameplay movement remains authoritative.
- Blend upper-body actions over locomotion for passes/shots.

## Acceptance gates
- No placeholder capsule characters in a release build.
- No unlicensed models, kits, logos, player likenesses or audio.
- Profile on low/mid/high target hardware and capture CPU/GPU frame times.
- Release gate: no crash, no blocking scene loads, stable frame pacing, memory and thermal checks.
