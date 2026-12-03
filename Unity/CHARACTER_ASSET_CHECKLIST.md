# STRIKORA human athlete asset checklist

The repository contains integration code, not photoreal character model files. Obtain or commission game-ready human athletes with commercial redistribution rights.

## Each athlete prefab must include
- Realistic full-body mesh, face, hair, skin, footwear and texture maps
- Humanoid skeleton and valid Unity Humanoid Avatar
- SkinnedMeshRenderer and optimized material slots
- LODGroup with multiple levels for mobile/desktop
- Animator Controller with locomotion blend tree and action layers
- Idle, walk, jog, sprint, turn, dribble, pass, shoot, jump, land and celebration clips
- Team kit and skin material variants, unique profile ID and gameplay attributes

## Integration
- Put prefabs in Unity/Assets/Characters/
- Create profiles via Create > STRIKORA > Athlete Profile
- Assign prefab, materials and Animator Controller
- Run Unity > STRIKORA > Validate Human Athlete Assets
- Never ship development capsules or unrigged placeholders.

## Performance
Use LODs, baked lighting, shared materials, compressed textures and crowd impostors. Stream arenas and high-resolution assets. Profile CPU, GPU, memory, thermal state and frame pacing on real devices before release.
