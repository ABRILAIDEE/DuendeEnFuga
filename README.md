# Duende en Fuga: El Taller Maldito

Carrera de obstáculos en 3D (Unity 6, URP, nuevo Input System) para el Mini Game Jam *"Una Navidad diferente"*. Tiene 2 niveles: **El Taller Maldito** y **Los Tejados del Pueblo** (se desbloquea al ganar el primero).

Una maldición congeló el taller de Santa y despertó a **Escarcha**, un muñeco de nieve malvado.
**Pino**, el último duende libre, debe llevar el último regalo al **Árbol de la Luz** antes de medianoche.

## Cómo jugar
1. Abre `Assets/Escenas/MenuInicio.unity` y presiona **Play**.
2. Controles: **W A S D / flechas** para moverte, **mouse** para girar la cámara, **Espacio** para saltar y **Esc** para pausar (también funciona con mando; el stick derecho gira la cámara).
3. Tienes **3 vidas** y **3 minutos**. Los faroles son puntos de control. Hay **14 regalos** que dan puntos extra.

**Puntuación** = regalos × 500 + segundos restantes × 10 + vidas × 1000. El récord se guarda con `PlayerPrefs`.

## Recorrido
| Zona | Obstáculos |
|---|---|
| Inicio | Punto de control y arco de entrada |
| 1. La Fábrica de Juguetes | Banda transportadora, cajas de regalo que empujan, martillos que quitan vida |
| 2. El Lago Congelado | Hielo resbaloso, bastones de caramelo giratorios, galletas que se caen |
| 3. El Bosque Maldito | Rampa con bolas de nieve gigantes, puente angosto con huecos y Escarcha (NavMesh + máquina de estados) |
| Meta | El Árbol de la Luz: se enciende al tocarlo |

## Scripts (`Assets/Scripts`)
- **Jugador:** `JugadorMovimiento` (CharacterController, salto, hielo, banda y empujones), `CamaraSeguimiento`, `VidaJugador`.
- **Juego:** `GameManager` (cuenta regresiva, tiempo, vidas, regalos, checkpoints, victoria/derrota), `Regalo`, `Checkpoint`, `Meta`, `LucesNavidad`, `Rotador`.
- **Obstáculos:** `ObstaculoMovil`, `ObstaculoGiratorio`, `Trampa`, `PlataformaQueCae`, `PisoHielo`, `BandaTransportadora`, `GeneradorBolasNieve`, `BolaNieve`.
- **Enemigo:** `MunecoNieveIA`, con los estados Esperar → Aparecer → Perseguir → Atacar → Regresar.
- **Interfaz:** `HUD`, `MenuPausa`, `PantallaFinal`, `MenuInicio`.
- **Audio:** `AudioJuego` y `Sintetizador`. Toda la música y los efectos se generan por código; la música es una versión movida de *Jingle Bells* (dominio público), con batería, bajo y cascabeles.
- **Editor:** `ConstructorJuego`, `ConstructorPrefabs`, `ConstructorNivel` y `ConstructorUI`.

## Reconstruir el juego
Menú **Duende en Fuga > Construir juego**. Vuelve a generar texturas, materiales, prefabs, las dos escenas, la interfaz y el NavMesh.
⚠️ Reemplaza las escenas `MenuInicio` y `Nivel`: si las editaste a mano, perderás esos cambios.

## Créditos
Todo (modelos con formas básicas, texturas, música y sonidos) se hizo dentro del proyecto. No se usaron recursos externos.

## Nivel 2: Los Tejados del Pueblo
| Zona | Obstáculos |
|---|---|
| 1. Los Tejados | Techos de dos aguas (uno resbaloso), chimenea trampolín y carámbanos que caen |
| 2. La Calle de los Adornos | Esferas gigantes que se balancean sobre un puente y trineos que te llevan encima |
| 3. La Plaza Congelada | Muñequitos que lanzan bolas de nieve y Escarcha |
| Meta | El trineo de Santa: despega al tocarlo |

Scripts nuevos: `Trampolin`, `Carambano`, `Pendulo`, `PlataformaMovil`, `ProyectilNieve`, `MunecoLanzador` e `IObstaculoConVelocidad`. El nivel lo construye `ConstructorNivel2`.
