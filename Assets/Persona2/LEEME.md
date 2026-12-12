# Persona 2: interior de la cueva, cinemática y teleporter

## Cómo instalarlo
1. Copia la carpeta `Persona2` dentro de `Assets/` del proyecto (queda en `Assets/Persona2`).
2. Espera a que Unity compile. Arriba aparece un menú nuevo: **Persona 2**.
3. Abre la escena `CAMPALT`.
4. Usa **Persona 2 > Construir cueva completa (interior + cinemática + portal)**.
5. Guarda la escena (Ctrl+S).

## Qué genera (todo dentro del objeto `P2_Cueva`)
- **Interior**: 60 m de túnel con las piezas del paquete Mine, faroles que parpadean, minerales,
  cajas y un pico. Al fondo está la **Sala_Portal**, con rocas grandes, cristales azules y el portal.
  El interior queda fuera del mapa, a la derecha del terreno. Para verlo usa
  **Persona 2 > Ver el interior en la Scene view**.
- **Cinematica**: un trigger frente a `TunelCueva`. Cuando el jugador llega, aparecen las barras de cine,
  hay 3 tomas de cámara con subtítulos, se hace un fundido a negro y el jugador aparece en `Spawn_Interior`.
- **Zona_Cueva**: dentro de la cueva pone niebla oscura y apaga el sol. Al salir lo restaura.
- **Portal_Backrooms**: al tocarlo hace un fundido y carga la escena `BACKROOMS`.

## Ajustar
- **Tomas de cámara**: mueve los objetos `P2_Cueva/Cinematica/Tomas/T1_Desde`, `T1_Hasta`, etc.
  En la Scene view se ven como esferas celestes. Los textos y las duraciones se cambian en el componente
  `CaveDiscoveryCutscene` del objeto `Trigger_Cinematica`.
- **Si mueves la entrada de la cueva**, usa **Persona 2 > Reconstruir solo la cinemática**.
- **Escena destino**: está en el campo `Scene Name` del componente `BackroomsPortal` (`Trigger_Portal`).
  Tiene que estar en *File > Build Settings*. Para eso usa **Persona 2 > Agregar escena destino a Build Settings**.
- **Requisito opcional**: `Required Score` del portal (0 = siempre se puede pasar).
- Si prefieres que la cueva sea la escena `CUEVA` en vez del interior generado, escribe `CUEVA`
  en `Load Scene Instead` de la cinemática.

## Scripts
| Script | Para qué |
|---|---|
| `CaveDiscoveryCutscene` | Cinemática con tomas, subtítulos, fundido y teletransporte |
| `BackroomsPortal` | Teleporter que carga la escena de Backrooms con fundido |
| `ScreenFader` | Fundido a negro, barras de cine y subtítulos (se crea solo) |
| `PlayerControlLock` | Bloquea `PlayerMovement`/`MouseLook`/`HeadBob` durante la cinemática |
| `CaveZone` | Niebla y oscuridad dentro de la cueva |
| `LightFlicker` | Parpadeo de faroles y cristales |
| `Editor/Persona2CaveBuilder` | El menú **Persona 2** que arma todo |
