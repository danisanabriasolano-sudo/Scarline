# Fase 1 — importación de assets

## Automático (CC0, redistribuible)

1. En PowerShell: `Scarline_Unity\Tools\Descargar-Fase1-Assets.ps1`
2. Abre Unity **6000.6.12f1** → menú **Scarline → Phase 1 → Import All**
3. Escena **MainRace** → **Play** → consola sin errores; sin materiales rosas.

| Necesidad | Pack | Licencia | Ubicación |
|-----------|------|----------|-----------|
| Coches tráfico + policía low-poly | Kenney **Car Kit** | CC0 | `ExternalAssets/CarKenney/` |
| Carreteras modulares, farolas, señales | Kenney **City Kit (Roads)** | CC0 | `ExternalAssets/RoadKenney/` |
| Árboles / vegetación | Kenney **Nature Kit** | CC0 | `ExternalAssets/NatureKenney/` |
| Edificios urbanos | Kenney **City Kit Commercial/Industrial** | CC0 | `ExternalAssets/CityKenney/` (ya en repo) |
| Coche héroe más realista | **Spectral GT RS** | CC0 (nombre de archivo) | `ExternalAssets/Vehicles/` |
| Asfalto, hormigón (aceras), HDRI | **Poly Haven** | CC0 | `ExternalAssets/PolyHaven/` |
| Cristal / URP | Materiales Scarline | Proyecto | `Assets/Scarline/Settings/Materials/` |

Kenney directo (`kenney.nl/media/...`) puede devolver HTML sin navegador; el script usa **OpenGameArt** como espejo del mismo contenido CC0.

## Unity Asset Store (manual)

La Asset Store exige **cuenta Unity** y descarga desde el Editor; no se incluye en ZIPs automáticos salvo licencia que lo permita.

Sugeridos gratuitos (importar con **Package Manager → My Assets** después de “Add to My Assets” en la web):

- Buscar packs **CC0** o **Unity Companion** con permiso de redistribución antes de commitear.
- Prioridad en Editor: **carreteras → ciudad → vehículos** (como indica el brief).

Tras importar un `.unitypackage`, ejecuta de nuevo **Scarline → Phase 1 → Import Kenney + Material Settings** y **Scan Pink Materials**.

## Verificación

- **Scarline → Phase 1 → Scan Pink Materials In Scene**
- Jerarquía `CityWorld` con módulos `Kenney Road Modules`, `Kenney Vegetation`, coches `Traffic Vehicle`, `Police Interceptor`
- `PlayerCar` = Spectral GT (o placeholder si falta GLB)