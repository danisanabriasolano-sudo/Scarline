# SCARLINE — licencias de assets

Registro de contenido de terceros usado en el proyecto Unity. **No modificar** los archivos fuente en `Assets/ExternalAssets/`; instanciar en prefabs/escenas propias.

| Asset / pack | Ubicación en repo | Licencia | Notas |
|--------------|-------------------|----------|--------|
| **Kenney City Kit** (commercial / industrial) | `Assets/ExternalAssets/CityKenney/` | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) — ver `LICENSE.txt` y `commercial/License.txt`, `industrial/License.txt` | Edificios low-poly para ciudad compacta (slice). |
| **Spectral GT RS** (vehículo) | `Assets/ExternalAssets/Vehicles/Spectral_GT_RS_CC0.glb` | **CC0** (nombre del asset) | Coche héroe previsto; en slice usar prefab propio sin editar el `.glb`. |
| Texturas asfalto (ambientCG-style paths) | `Assets/Scarline/Resources/Textures/` y `ExternalAssets/Textures/` | Comprobar README del pack en repo | Uso en materiales URP Scarline. |
| **Unity** URP, packages UPM | `Packages/manifest.json` | [Unity Terms](https://unity.com/legal) | `com.unity.render-pipelines.universal`, `com.unity.cloud.gltfast`, etc. |

## Placeholders del slice

Objetos marcados `[PLACEHOLDER]` en escena (p. ej. `TestGround`) son primitivas Unity **sin licencia externa**; sustituir en fases posteriores.

## Añadir nuevos assets

1. Copiar a `Assets/ExternalAssets/<Proveedor>/`.
2. Añadir fila en esta tabla con licencia y enlace al `LICENSE` del pack.
3. No commitear assets con licencia **no comercial** sin confirmación explícita.