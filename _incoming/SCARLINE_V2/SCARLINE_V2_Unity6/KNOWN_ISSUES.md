# Known issues / honest limitations

- The city generator creates primitive greybox geometry, not photorealistic buildings.
- The prototype vehicle is a placeholder mesh. Import a properly licensed vehicle model and configure colliders/wheels.
- The arcade controller is Rigidbody-based; it is not a tire simulation and does not yet use WheelCollider suspension.
- Traffic and police are starter AI, not production-grade driving agents.
- The prototype generator creates a single scene; world streaming and multiple cities are future milestones.
- UI uses runtime-generated basic elements where possible; a polished HUD/art pass remains.
- No compiled Windows executable is included.
- PS5 builds require official Sony developer access and platform toolchain.
