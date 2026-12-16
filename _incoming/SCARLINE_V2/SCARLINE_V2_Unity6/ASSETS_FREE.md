# Free asset sourcing — verify licenses before shipping

The project ZIP intentionally does not bundle third-party models. Download/import them from their official pages.

## Car model
- Unity Asset Store — Sport Car Free:
  https://assetstore.unity.com/packages/3d/vehicles/sport-car-free-304754
  Confirm current price, license and Unity 6/URP compatibility on the store page before importing.
  Suggested folder: `Assets/ThirdParty/Vehicles/SportCarFree/`

## Roads / modular city kit
- Kenney City Kit Roads:
  https://kenney-assets.itch.io/city-kit-roads
  Kenney asset packs are generally CC0; check the specific pack page/license.
  Suggested folder: `Assets/ThirdParty/Environment/KenneyRoads/`

## PBR textures / HDRI / environment
- Poly Haven: https://polyhaven.com/
- License: https://polyhaven.com/license
  Assets are CC0. Record downloaded asset names and source URLs in ThirdPartyNotices.md.

## Additional free assets
- ambientCG (PBR materials): https://ambientcg.com/
- OpenGameArt (check each asset's individual license): https://opengameart.org/

## Integration checklist
- [ ] Verify asset license and attribution requirements.
- [ ] Convert materials to URP Lit if necessary.
- [ ] Set texture import compression and max size per platform.
- [ ] Add LOD Groups to large props and vehicles.
- [ ] Configure colliders separately from visual meshes.
- [ ] Test materials in daylight, night and wet-road lighting.
