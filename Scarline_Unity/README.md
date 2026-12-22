# SCARLINE — Unity 6 (URP)

Vertical slice de carreras mundo abierto (ciudad compacta, tráfico, policía, misiones). Este README cubre la **estructura inicial** del proyecto.

## Requisitos

- **Unity 6** (6000.x) con **Universal Render Pipeline (URP)**
- Módulos: Windows/Mac/Linux Build Support (para builds locales; opcional al inicio)
- Repo: `Scarline_Unity/`

## Instalación

1. Instala **Unity Hub** y el Editor **6000.6.12f1** (debe coincidir con `ProjectSettings/ProjectVersion.txt`).
2. En Hub: **Add** → carpeta **`…/Scarline/Scarline_Unity`** (no la raíz `Scarline`, no otro proyecto llamado “Scarline” con tutorial *Get started*).
3. Atajo Windows (repo): doble clic en **`Abrir-Scarline-Unity.bat`** en la raíz del repositorio.

### Si no ves el menú SCARLINE ni la carpeta `Assets/Scarline`

Tienes abierto **otro** proyecto Unity (p. ej. escena `GetStarted_Scene`, carpetas `Tutorials/`). Ciérralo y abre solo:

`C:\Users\Dynabook\Projects\Scarline\Scarline_Unity`

En **Project** debe existir `Assets/Scarline/Scenes/DrivingTest.unity`.
3. Abre el proyecto y espera a que termine la importación (primera vez puede tardar varios minutos).
4. Menú **SCARLINE → Project → Create Initial Slice Structure**  
   - Crea o valida carpetas de la slice.  
   - Genera **MainCity.unity** y **DrivingTest.unity** si no existen.  
   - Registra esas escenas en **File → Build Settings**.

> Si las escenas ya están en `Assets/Scarline/Scenes/`, el menú no las sobrescribe.

## Estructura de `Assets/Scarline`

| Carpeta | Uso |
|--------|-----|
| `Scenes/` | **MainCity** (juego), **DrivingTest** (pruebas) |
| `Scripts/` | Código por sistema (`Core`, `Vehicles`, `City`, …) |
| `Prefabs/` | Prefabs por sistema |
| `Materials/` | Materiales Scarline (no editar Kenney en su sitio) |
| `City/`, `Vehicles/`, `Traffic/`, `Police/`, `Missions/`, `UI/` | Contenido y placeholders del slice |
| `Data/` | ScriptableObjects (misiones, catálogos) — fases posteriores |
| `Settings/` | URP y perfiles existentes |
| `ExternalAssets/` (en `Assets/`) | Assets de terceros — **solo instanciar, no modificar fuentes** |

Escenas legacy (`MainRace`, `ScarlineHorizon`) pueden seguir en el repo; la slice nueva usa **MainCity** / **DrivingTest**.

## Cómo probar ahora (sin gameplay)

1. **SCARLINE → Project → Create Initial Slice Structure** (si acabas de clonar).
2. **Project** → `Assets/Scarline/Scenes/DrivingTest.unity` → doble clic.
3. Pulsa **Play** ▶  
   - Debes ver luz direccional, cámara y un plano `[PLACEHOLDER] TestGround`.  
   - No hay coche ni controles todavía (Fase 1).
4. Abre **MainCity.unity**  
   - Jerarquía con `_World` → `_City`, `_Traffic`, `_Police`, `_Missions`, `_Player`, `_UI` (vacíos, listos para prefabs).

Consola: **0 errores** (warnings de importación ajenos pueden aparecer).

## Licencias de assets

Ver **[ASSET_LICENSES.md](./ASSET_LICENSES.md)** en esta carpeta.

## Siguiente fase (no incluida aún)

- Fase 1: coche controlable + cámara tercera persona en **DrivingTest**.