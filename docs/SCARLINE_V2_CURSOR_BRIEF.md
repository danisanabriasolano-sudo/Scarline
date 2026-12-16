# Cursor task brief — SCARLINE V2

You are continuing an existing Unity 6 C# game project. Do not replace the project with a web game or another engine.

## First actions
1. Inspect the entire Assets/SCARLINE folder and this README.
2. Check Unity compile errors before changing code.
3. Keep the project compatible with Unity 6 and URP.
4. Do not add paid assets, paid plugins, copyrighted vehicle brands/logos, or unlicensed content.
5. Do not claim a feature works unless it has been implemented and tested.

## Development priorities
### Milestone 1 — playable driving vertical slice
- Validate player vehicle Rigidbody setup and ground contact.
- Add wheel colliders or a clearly documented arcade physics alternative.
- Add mobile touch controls without breaking keyboard/gamepad input.
- Add speedometer, gear indicator, minimap placeholder and pause menu.
- Add camera collision and camera recentering.

### Milestone 2 — believable city
- Replace greybox blocks with imported free modular city assets.
- Build a streaming-friendly city district system; avoid loading one enormous scene.
- Add sidewalks, road markings, traffic lights, street furniture, streetlights, vegetation and varied facades.
- Add baked lighting where practical, reflection probes, LOD Groups and occlusion culling.

### Milestone 3 — traffic and police
- Add lane-based traffic navigation, intersection rules, obstacle avoidance and pooling.
- Add police spawn director, escalation levels, search state, roadblocks and pursuit cooldown.
- Ensure police do not teleport or drive through buildings.
- Add clear gameplay feedback for wanted level.

### Milestone 4 — missions and progression
- Add mission data as ScriptableObjects.
- Add checkpoint races, delivery jobs, time trials and escape pursuits.
- Add garage, vehicle selection and save system.

### Milestone 5 — performance and builds
- PC quality presets and profiling.
- Mobile low/medium/high presets, touch input, memory budget and thermal testing.
- Prepare console abstraction; do not claim PS5 support without official SDK access.

## Rules
- Keep systems modular and documented.
- Prefer serialized references over FindObjectOfType in runtime loops.
- Avoid allocations in Update.
- Pool frequently spawned traffic and VFX.
- Use Addressables only if it is justified and configured.
- Use Git-friendly text assets and meaningful commits.
- Keep a `KNOWN_ISSUES.md` updated.
