# SCARLINE V2 — Unity 6 Open-World Driving Foundation

SCARLINE is an open-world street-driving and police-chase game foundation.

## What is included
- Unity 6 project structure with URP, Input System and Cinemachine packages.
- Vehicle controller with keyboard/gamepad input, acceleration, braking, reverse, steering, handbrake, traction assistance and speed limiting.
- Follow camera with speed-based FOV and smoothing.
- Waypoint traffic AI with obstacle sensing and braking.
- Police pursuit AI with patrol/chase states, distance-based pursuit and simple road navigation.
- Wanted level manager, mission objective framework, vehicle HUD and world bootstrap.
- Editor tool to generate a large urban greybox prototype with roads, blocks, streetlights, player car, traffic routes and police unit.
- Cursor project instructions and free-asset integration checklist.

## Important honest scope note
This is a source project foundation, not a finished commercial game. Third-party car/city models are not redistributed in this ZIP. Import the free assets yourself from their official sources and follow each asset's current license. The generated city is a playable greybox and must be dressed with real assets for final realism. No Windows executable is included because Unity Editor/build tools are not available in this environment.

## Open in Unity
1. Install Unity Hub and Unity 6 (6000.x), including Windows Build Support (IL2CPP optional).
2. Add this folder in Unity Hub.
3. Wait for package resolution and open the project.
4. Use `SCARLINE > World > Generate V2 Prototype` from the menu.
5. Open `Assets/SCARLINE/Scenes/SCARLINE_City_Prototype.unity`.
6. Press Play. Controls: W/S or arrows to accelerate/brake/reverse, A/D or arrows to steer, Space handbrake, R reset car.

If the editor menu does not appear after first import, wait for script compilation and reopen Unity.

## Cursor
Open the project root in Cursor. Read `CURSOR_START_HERE.md` and `.cursor/rules/scarline.mdc` first.

## Build Windows
Unity: File > Build Profiles > Windows > Switch Platform > Add Open Scenes > Build.
For a first smoke test, use Development Build. Test a non-development build after performance and input are validated.

## Platform roadmap
PC first. Mobile needs a touch HUD, quality tiers, pooled traffic and aggressive LOD/occlusion. PS5 requires approved PlayStation platform access and Sony SDK/build modules; this project cannot produce a PS5 build without them.
