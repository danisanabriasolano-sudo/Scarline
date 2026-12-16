# Scarline Horizon — jugar en navegador

Experiencia tipo reel (conducción infinita, clima con **Q/E**, menú **JUGAR** al cargar).

## 1. Requisitos

- Unity 6 con módulo **WebGL Build Support**
- Licencia Unity activa (batch build)

## 2. Build local

```text
Build-Scarline-WebGL.bat
Jugar-Scarline-Web.bat
```

Abre `http://127.0.0.1:8765/` (no abras `index.html` con doble clic).

## 3. GitHub Pages (online)

1. `Build-Scarline-WebGL.bat`
2. `Publicar-Scarline-Web-GitHub.bat` (empuja la rama `gh-pages` sin meter el build en `main`)
3. GitHub → **Settings → Pages** → Source: branch **gh-pages**, folder **/**

Alternativa: sube el build a `Scarline_Unity/Builds/WebGL` temporalmente y ejecuta el workflow **Scarline WebGL Pages** (Actions).

## 4. itch.io

1. `Build-Scarline-WebGL.bat`
2. `Empaquetar-Scarline-Itch.bat` → `Scarline-Horizon-Web.zip`
3. Nuevo proyecto en itch.io → **Kind: HTML** → “Played in browser” → sube el ZIP

## Controles

- **JUGAR** / Enter — empezar
- **Esc** — menú
- WASD, Espacio, Shift nitro, **R** reset, **Q/E** clima

## Windows (.exe)

`Build-Scarline-Unity.bat` y `Jugar-Scarline-Build.bat` (misma escena Horizon si está generada).