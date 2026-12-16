# SCARLINE — Unity 6 Starter Project

Base inicial para el juego de conducción de mundo abierto: varias ciudades conectadas por autopistas, persecuciones policiales y objetivo multiplataforma.

## Incluye
- Proyecto base Unity 6 (6000.x).
- Controlador de coche arcade con Rigidbody.
- Cámara de seguimiento.
- Director de persecuciones con estados y nivel de búsqueda.
- Unidad policial básica que sigue al jugador.
- Streaming aditivo de sectores del mundo.
- Lectura de velocidad para HUD.
- Roadmap y registro de licencias.

**Esto es un starter técnico, no un juego terminado.** No incluye modelos 3D finales, mapa artístico, coches licenciados, audio ni assets de terceros. La escena inicial es mínima; monta el prototipo siguiendo los pasos de abajo.

## Abrir
1. Descomprime el ZIP.
2. Unity Hub → **Add → Add project from disk**.
3. Selecciona `Scarline_Unity6_Starter` y ábrelo con Unity 6 (6000.x).

## Probar el prototipo
En `Assets/Scarline/Scenes/Bootstrap.unity`:
1. Crea un `Plane` llamado `Ground`.
2. Crea un `Cube` llamado `PlayerCar`; añade `Rigidbody` y `VehicleController`.
3. Crea una cámara y añade `FollowCamera`; asigna `PlayerCar` a `Target`.
4. Crea un objeto vacío `PoliceDirector` y añade `PolicePursuitDirector`.
5. Crea un cubo `PoliceCar`; añade `PoliceUnit` y asigna jugador + director.
6. Play: WASD/flechas conducen, espacio frena y Shift activa el impulso.

El controlador usa el Input Manager clásico. Si el proyecto está configurado solo para el nuevo Input System, activa `Both` en Player Settings.

## Estructura
- `Core`: gestión global del jugador.
- `Vehicles`: conducción.
- `Camera`: seguimiento.
- `Police`: búsqueda y persecución.
- `World`: sectores y carga aditiva.
- `UI`: lectura de velocidad.
- `Docs`: hoja de ruta.

## Mundo abierto
El diseño divide el mapa en sectores independientes: ciudades con identidad propia, autopistas persistentes, streaming alrededor del jugador y tráfico/población activados por proximidad. La lógica y los datos del mundo se mantienen separados del arte para poder sustituir assets sin rehacer sistemas.

## Plataformas
La base deja puntos de extensión para teclado, mando y controles táctiles. La publicación en Android/iOS, PC y PS5 requiere adaptación de UI, perfiles de calidad, pruebas en hardware real y, para PS5, acceso autorizado al SDK/programa de plataforma.

## Assets gratuitos
Este ZIP no redistribuye recursos de terceros. Añade solo assets con licencia compatible y registra la procedencia en `Assets/Scarline/ThirdParty/ASSET_LICENSES.md`. Gratis no siempre significa que se permita redistribuir el archivo dentro del proyecto.
