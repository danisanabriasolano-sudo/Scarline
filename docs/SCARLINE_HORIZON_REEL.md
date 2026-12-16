# Scarline Horizon — referencia del reel

- **Enlace:** [Instagram @setupsai `Dg41d5CNbmr`](https://www.instagram.com/reel/Dg41d5CNbmr/)
- Instagram no permite ver el vídeo desde herramientas automáticas; el reel es del canal **SetupsAI**, que habitualmente promociona experiencias de conducción en navegador (p. ej. [Slow Roads](https://slowroads.io/): carretera infinita, paisaje limpio, atardecer).

## Qué construimos en Unity

Escena **`ScarlineHorizon`**: carretera procedural infinita, colinas suaves, cielo dorado, coche Spectral GT (CC0), assets Kenney/asfalto gratuitos ya en el repo.

## Cómo generar y jugar

### Navegador (como en el reel)

1. Unity Hub: instala **WebGL Build Support** en tu versión de Unity 6.
2. Cierra el Editor y ejecuta `Build-Scarline-WebGL.bat`  
   (o en Unity: **Scarline → Build WebGL Player (navegador)**).
3. `Jugar-Scarline-Web.bat` — abre `http://127.0.0.1:8765/` (no abras `index.html` con doble clic; el navegador necesita un servidor local).

### Windows (.exe)

1. Unity: **SCARLINE → World → Generate Horizon Drive (reel style)**
2. `Build-Scarline-Unity.bat` o **Scarline → Build Windows Player**
3. `Jugar-Scarline-Build.bat`

Controles: menú **JUGAR**, WASD, Espacio freno, Shift nitro, **R** reset, **Q/E** clima, **Esc** menú.

Publicación online: ver `Docs/SCARLINE_WEB_PLAY.md`.

## Si el reel era otra cosa

Si el vídeo era ciudad persecución (GTA) y no carretera infinita, envía captura o descripción y priorizamos **MainRace** en el build en lugar de Horizon.