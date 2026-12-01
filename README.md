# Capitán Noah: La noche del cementerio

![Capitán Noah](Assets/_CapitanNoah/UI/Fondo_Menu_puerta.png)

Juego de acción en tercera persona desarrollado en Unity como proyecto final de **Desarrollo de Videojuegos**.

El **Capitán Noah**, un perro soldado con armadura, espada y escudo, aparece en un cementerio colonial en una noche de tormenta. Debe sobrevivir a oleadas de zombies, juntar oro para abrir las puertas bloqueadas y enfrentarse al **Capitán Oscuro**, el jefe final que lo espera en su arena.

---

## Cómo se juega

1. **Sobrevive a las rondas.** Los zombies aparecen por oleadas en el cementerio. Cada ronda trae más enemigos, con más vida y más velocidad.
2. **Junta el botín.** Al morir, los zombies pueden soltar **oro** o una **poción de vida**.
3. **Abre las puertas.** Las barreras rojas bloquean el paso a nuevas zonas. Acércate y mantén **E** para pagar con oro y abrirlas.
4. **Derrota al jefe.** Al entrar a la arena comienza una cinemática y aparece el Capitán Oscuro. Vencerlo es la victoria.
5. Si tu vida llega a 0, pierdes y se muestra el resumen de la partida.

## Controles

| Acción | Tecla |
| --- | --- |
| Moverse | W A S D / flechas |
| Mover la cámara | Mouse |
| Correr | Shift izquierdo |
| Atacar (combo) | Clic izquierdo |
| Defenderse con el escudo | Clic derecho (mantener) |
| Abrir puerta / interactuar | E (mantener) |
| Usar poción | Q |
| Saltar cinemática | Espacio |
| Pausa | Esc |

## Características

- **Combate cuerpo a cuerpo** con combo de ataques y escudo que bloquea el 80 % del daño.
- **Enemigos con IA:** los zombies detectan al jugador por vista (rango y ángulo de visión) y por oído, lo persiguen con NavMesh, lo atacan y pueden dejarlo **mareado** por unos segundos.
- **Sistema de rondas** con dificultad creciente: 5 zombies en la primera ronda, 2 más en cada ronda siguiente y hasta 8 vivos a la vez.
- **Economía estilo Black Ops Zombies:** el oro se usa para abrir puertas (150 y 160 de oro).
- **Inventario:** oro y hasta 4 pociones (cada una recupera 30 de vida).
- **Jefe final** con barra de vida propia, ataques especiales y arena que se cierra al entrar.
- **Cinemáticas** de introducción y de aparición del jefe, que se pueden saltar.
- **Ambientación:** lluvia, niebla, relámpagos con truenos, faroles y música de terror.
- **Interfaz completa:** menú principal, pantalla de carga, HUD (vida, oro, pociones, ronda), menú de pausa y pantallas de victoria y derrota con resumen.

## Tecnologías

- **Unity 6000.3.21f1** con Universal Render Pipeline (URP)
- Input System
- Cinemachine
- AI Navigation (NavMesh)
- TextMeshPro

## Cómo abrir el proyecto

1. Clonar el repositorio:
   ```
   git clone https://github.com/Matisito-beep/CapitanNoah.git
   ```
2. Abrir la carpeta con **Unity Hub** usando la versión **6000.3.21f1**. La primera vez tarda unos minutos mientras Unity genera la carpeta `Library`.
3. Abrir la escena `Assets/_CapitanNoah/Scene/MenuPrincipal` y presionar **Play**.

### Generar el ejecutable

**File → Build Profiles → Windows → Build**. Las escenas del build ya están configuradas en orden: `MenuPrincipal` y `Level01`.

## Estructura del proyecto

Todo el contenido propio del juego está en `Assets/_CapitanNoah`. Las demás carpetas de `Assets` son assets externos.

```
Assets/_CapitanNoah/
├── Animations/   Animator Controllers de Noah, zombies y jefe
├── Audios/       Música, efectos y ambiente
├── Materiales/   Materiales propios (barrera de las puertas, etc.)
├── Models/       Modelos de Noah y los zombies
├── Prefabs/      Jugador, zombies, jefe, oro y pociones
├── Scene/        MenuPrincipal y Level01
├── Scripts/
│   ├── Enemigos/ IA de zombies, ataques del jefe y botín
│   ├── Juego/    Gestores del juego, rondas, puertas, cinemáticas
│   ├── Jugador/  Movimiento, combate, inventario y efectos
│   └── UI/       Menús, HUD, carga y pantalla de resumen
└── UI/           Fuentes, ícono y fondo del menú
```

### Scripts principales

| Script | Función |
| --- | --- |
| `ControladorNoah` | Movimiento, cámara, ataque en combo y defensa del jugador |
| `InventarioJugador` | Oro y pociones del jugador |
| `EstadisticasPersonaje` | Vida, daño y bloqueo con escudo (jugador y enemigos) |
| `ControladorZombie` | IA del zombie: detectar, perseguir, atacar y morir |
| `AtaqueJefe` | Ataques del Capitán Oscuro |
| `Botin` | Oro o poción que suelta un zombie al morir |
| `GestorRondas` | Aparición de zombies por rondas y dificultad creciente |
| `PuertaCompra` | Puertas que se abren pagando oro |
| `PeleaJefe` | Inicio, cierre de la arena y fin de la pelea contra el jefe |
| `GestorCinematica` | Cinemáticas con opción de saltarlas |
| `GestorJuego` | Estado de la partida, victoria, derrota y tiempo jugado |
| `GestorAudio` | Música y efectos de sonido |
| `HUDJuego` | Vida, oro, pociones, ronda y barra del jefe |
| `MenuPrincipal`, `MenuPausa`, `CargadorEscenas`, `PantallaResumen` | Menús y pantallas del juego |

## Opción para la presentación

El menú de pausa incluye un botón que entrega **+500 de oro**, para mostrar rápidamente la apertura de puertas y la pelea contra el jefe durante una demostración en vivo.

## Assets utilizados

| Asset | Uso |
| --- | --- |
| Colonial City LittlePack – Church Graveyard Environment (3DShapes) | Mapa del cementerio e iglesia |
| DogKnight | Capitán Noah y Capitán Oscuro |
| GAMWILL Zombie, Supercyan Character Pack Zombie Sample | Zombies |
| BTM Assets (Items Gems) | Oro y pociones |
| Rain Particles, Fog Particles | Lluvia y niebla |
| JMO Assets (Cartoon FX Remaster), Farming Game FX | Efectos visuales |
| Bike01 | Motocicleta de la cinemática |
| Ultimate Sound Pro (material del curso) | Sonidos y ambiente |
| Starter Assets – Third Person (Unity) | Base del control en tercera persona |
| Cinzel y Cinzel Decorative (Google Fonts) | Tipografías del menú y la interfaz |

## Integrantes

- **Matías Zúñiga Henriquez** ([@Matisito-beep](https://github.com/Matisito-beep)): mapa, ambientación, integración de assets y sonidos.
- **Camila Rivera Vasquez**   ([@mileron](https://github.com/mileron)): programación del jugador, enemigos, rondas, jefe, cinemáticas e interfaz.
