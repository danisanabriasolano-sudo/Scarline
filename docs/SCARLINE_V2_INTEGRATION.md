# SCARLINE V2 (Unity 6 zip) — integración en Scarline_Unity

Origen: `SCARLINE_V2_Unity6` del zip del usuario (diciembre 2025).

## Qué se importó al repo principal

| V2 original | En Scarline_Unity |
|-------------|-------------------|
| Tráfico con raycast anti-obstáculos | `TrafficCar.cs` |
| Policía patrol/search/pursuit | `PoliceChaser.cs` + `PolicePursuitDirector` |
| Wanted + HUD | `ScarlineV2Hud` + director |
| Misiones ScriptableObject | `Scarline/Core/ScarlineMission.cs` |
| Generador ciudad V2 (marcas viales) | Mezcla en `ScarlineCityGenerator` |
| Bootstrap mundo | `ScarlineV2GameplayBootstrap` en escena |

## Qué sigue usando el proyecto principal (no reemplazado)

- Ciudad **Kenney** + Spectral GT + pipeline URP / post / build Windows.
- Escena **MainRace** (no la escena vacía `SCARLINE_City_Prototype` del zip).
- `VehicleController` arcade (nitro, grip) en lugar del controller del zip.

## Menús Unity

- **Scarline/** — gráficos, ciudad Kenney, build (existente).
- **SCARLINE/World/Refresh Main Race (V2)** — regenera ciudad + wire V2.

## Roadmap V2 (del brief)

Ver `CURSOR_START_HERE.md` en `_incoming/SCARLINE_V2/` para milestones 1–5.