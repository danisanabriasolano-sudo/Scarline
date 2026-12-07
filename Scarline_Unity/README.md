# Scarline — Unity (URP, alta calidad)

Proyecto **Universal Render Pipeline (URP)** para gráficos modernos en PC y escalado a consola/móvil.

## Abrir en Unity Hub

1. **Add** → carpeta `Scarline_Unity` (esta carpeta).
2. Si Hub pide versión: **Unity 6** (6000.x) o **2022.3 LTS** con URP 17.
3. Primera apertura: deja que instale paquetes del `manifest.json`.

## Gráficos al máximo (una vez)

Menú: **Scarline → Apply High Fidelity Graphics (URP)**

Eso crea/ajusta:

- URP Asset (HDR, MSAA 4x, sombras 4K, cascadas, SSAO en renderer).
- Perfil de **Volume** global (exposición, bloom, contraste, viñeta, ambient occlusion).
- Cielo procedural + niebla atmosférica.
- `QualitySettings` en **Ultra** para Standalone.

## Assets CC0 (coche + asfalto)

Copia o enlaza desde el repo UE:

`../Scarline_UE5/Content/ExternalAssets/`

a

`Assets/ExternalAssets/`

Importa el GLB **Spectral_GT_RS_CC0.glb** y las texturas `clean_asphalt_*_2k.jpg`. Arrastra el coche a la escena; el script `ScarlineRaceBootstrap` puede usar referencias en el inspector.

## Escena de prueba

1. Crea escena `Assets/Scarline/Scenes/MainRace.unity`.
2. Añade un GameObject vacío `ScarlineBootstrap` con:
   - `ScarlineRaceBootstrap`
   - `ScarlineGraphicsRuntime` (refuerza post y cielo en Play Mode)
3. **Play** — genera pista procedural, suelo, iluminación y coche arcade.

## Controles

- **WASD** — conducir  
- **X** — boost  

## Nota vs Unreal

El build nativo UE sigue en `Scarline_UE5/`. Unity es la línea activa para iterar look **rápido** con URP + assets CC0.