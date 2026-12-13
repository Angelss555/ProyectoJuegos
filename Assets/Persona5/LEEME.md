# Persona 5: Dimensión de la entidad, jefe final y cinemáticas

## Instalación (2 minutos)

1. Copia la carpeta `Persona5` dentro de `Assets/` del proyecto (queda `Assets/Persona5/...`).
2. Abre Unity y espera a que compile. En la barra de arriba aparece el menú **Persona 5**.
3. Usa **Persona 5 > 3. Construir las dos escenas**.
   - Crea `Assets/Scenes/DIMENSION_JEFE.unity` y `Assets/Scenes/P5_FINAL.unity`.
   - Crea los materiales en `Assets/Persona5/Materials`.
   - Agrega las dos escenas a *File > Build Settings*.
4. Queda abierta DIMENSION_JEFE: dale **Play**.

Si se cambia algo de los scripts del constructor, se puede volver a correr el menú y la escena se regenera.

## Recorrido de la dimensión

| Zona | Qué hay |
|---|---|
| Llegada | Plataforma con columnas rotas y el símbolo de la secta (sin cinemática) |
| Piedras flotantes | Saltos cortos entre rocas (punto de control al final) |
| Puente | 2 barras de energía que giran: hay que saltarlas (20 de daño) |
| Plataforma C | Descanso, punto de control y agua de almendras (+40 de vida) |
| Baldosas | Tiemblan y caen al pisarlas |
| Santuario | 2 **Devotos** patrullando (persiguen y hacen daño). En el altar está la **Gema del Vacío** (E). Al tomarla, los Devotos desaparecen |
| Puente de luz | Aparece al tomar la gema (sin cinemática, solo un aviso) |
| Arena | Al entrar despierta la **entidad cósmica** y empieza la pelea (sin cinemática) |

**Pelea final:** la entidad lanza orbes que persiguen y meteoros (círculo rojo en el suelo). Para vencerla hay que acercarse a cada uno de los 3 sellos y **mantener E** para canalizar la gema. Un golpe baja el progreso.

**Condición de victoria:** activar los 3 sellos. Entonces la entidad colapsa, la realidad se desmorona y se carga `P5_FINAL`.

**Escena final:** el papel con las coordenadas aparece frente a la casa, la madre lo entrega, el rescate llega a la laguna, el mensaje final y los créditos. Al final vuelve a `MENU`. Esc la salta.

- Caer al vacío o quedarse sin vida: el jugador reaparece en el último punto de control.
- La barra de vida es la misma de BACKROOMS (Slider arriba a la izquierda con el texto "Vida: X/Y").
- La única cinemática dentro de la dimensión es la de la derrota del jefe.
- No hay ventana de objetivo: al acercarse a la gema sale "Ahí está la última gema. Con ella puedo escapar."
- La barra de la entidad solo aparece durante la pelea (se apaga con `P5_Director > Mostrar Barra Jefe`).
- Controles: WASD, Shift para correr, Espacio para saltar, Ctrl para agacharse y E para interactuar.

## Conectar con el templo

Abre la escena TEMPLO, pon la vista donde va el portal y usa
**Persona 5 > Agregar portal hacia la dimensión en la escena abierta**.
Usa el mismo `BackroomsPortal` de Persona 2, con `sceneName = DIMENSION_JEFE`. El jugador del templo necesita el tag `Player`.

## Qué reutiliza del equipo

- `ScreenFader` y `PlayerControlLock` (Persona 2): fundidos, barras de cine y subtítulos.
- `PlayerMovement`, `MouseLook` y `PlayerCrouchCamera` (scripts base): el jugador de esta dimensión.
- Audio que ya existe en el proyecto. Si alguno no se encuentra, se omite con un aviso en consola.
  Se puede cambiar en `P5_Director > MusicaAmbiente / MusicaJefe`.

## Scripts

| Script | Función |
|---|---|
| `P5_DirectorDimension` | Controla todo el flujo, la condición de victoria y el desmoronamiento |
| `P5_Cinematica` | Tomas de cámara dentro de la dimensión |
| `P5_CinematicaFinal` | Desenlace y créditos |
| `P5_EntidadCosmica` | Jefe (animación sin forma fija y ataques) |
| `P5_ProyectilVacio` | Orbe de la entidad que persigue al jugador |
| `P5_Meteoro` | Meteoro de la entidad (círculo rojo y caída) |
| `P5_PilarSello` | Sellos que se canalizan con la gema |
| `P5_Gema` | Gema del Vacío |
| `P5_Devoto` | Enemigo del santuario |
| `P5_VidaJugador` | Vida, empuje, caída al vacío y puntos de control |
| `P5_HUD` | HUD estilo Windows 95 (objetivo, barra de la entidad, mensajes) |
| `P5_Peligro` | Daño de las barras giratorias |
| `P5_PlataformaInestable` | Baldosas que caen |
| `P5_Checkpoint` | Puntos de control |
| `P5_AguaAlmendras` | Recurso que cura |
| `P5_Girar`, `P5_Flotar`, `P5_Parpadeo` | Animaciones simples |
| `P5_TriggerArena` | Inicia la pelea al entrar a la arena |
| `Editor/Persona5Builder` | Menú que construye las escenas |
