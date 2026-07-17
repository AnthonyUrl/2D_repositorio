# Documentación del Juego: 2D Platformer Adventure

## 1. Información General
- **Título del Juego**: 2D Platformer Adventure
- **Género**: Plataformas 2D de acción y aventura
- **Motor**: Unity
- **Clasificación**: Todos los públicos (E)

## 2. Historia
Explora niveles desafiantes, salta sobre obstáculos, derrota enemigos y recoge recompensas mientras te aventuras por un mundo vibrante y colorido. Tu objetivo es superar cada nivel eliminando a los enemigos y llegando a la bandera de fin de nivel en el menor tiempo posible para ganar las mejores puntuaciones.

## 3. Mecánicas Principales

### 3.1 Jugador
- **Movimiento**: 
  - Teclas A/D o flechas ←/→ para moverte horizontalmente
  - Espacio para saltar
  - Left Shift para hacer un dash (desplazamiento rápido)
- **Combate**: 
  - Clic izquierdo para atacar a los enemigos cercanos
- **Estadísticas**: 
  - Vida con barra de salud
  - Dash con cooldown (tiempo de espera entre usos)

### 3.2 Enemigos
El juego cuenta con varios tipos de enemigos con comportamientos diferentes:
1. **Slime**: Se mueve entre puntos predefinidos (waypoints) y daña al jugador al tocarlo.
2. **Wizard (Mago)**: Lanza bolas de fuego al jugador cuando está dentro de su rango de detección.
3. **Bat (Murciélago)**: Tiene un comportamiento con máquina de estados (patrulla y ataque).
- Puntuación por enemigo: Cada enemigo otorga puntos al ser derrotado.

### 3.3 Niveles y Progreso
- **Sistema de estrellas**: Al completar un nivel se te otorga entre 0 y 3 estrellas según el tiempo empleado.
- **Desbloqueo de niveles**: Al completar un nivel se desbloquea automáticamente el siguiente.
- **Datos guardados**: El juego guarda tu progreso (mejores tiempos, estrellas, puntuaciones, niveles desbloqueados).

## 4. Controles
| Acción | Tecla |
|--------|-------|
| Moverse a la izquierda | A / ← |
| Moverse a la derecha | D / → |
| Saltar | Espacio |
| Atacar | Clic izquierdo |
| Dash | Left Shift |
| Pausar | Esc |

## 5. Características Técnicas
- **Cámara**: Sistema de cámara Cinemachine que sigue al jugador
- **Sistema de guardado**: Guarda datos de progreso localmente
- **Audio**: Música ambiental por nivel y efectos de sonido (daño, ataque, explosiones, etc.)
- **Interfaz de usuario (UI)**: 
  - Barra de salud
  - Barra de dash (cooldown)
  - Tiempo transcurrido
  - Puntuación
  - Menú principal, menú de pausa, selección de niveles y pantalla de fin de nivel

## 6. Estructura del Proyecto (Unity)
- **Assets**: Contiene todos los recursos del juego (sprites, sonidos, animaciones, scripts, etc.)
  - **_Scripts**: Contiene todos los scripts de código C# organizados por categorías:
    - `Player`: Mecánicas del jugador
    - `Enemies`: Comportamientos de los enemigos
    - `Managers`: Gestores del juego (GameManager, AudioManager, UIManager)
    - `UI`: Elementos de la interfaz de usuario
    - `StateMachine`: Máquina de estados para el comportamiento de los enemigos
    - `0_SO`: ScriptableObjects para configurar datos de los niveles
  - **Animations**: Animaciones para el jugador, enemigos, proyectiles y bandera
  - **Audio**: Música de fondo y efectos de sonido
  - **Prefabs`: Prefabricados del jugador, enemigos, cámara, UI y elementos del escenario
  - **Scenes**: Escenas del juego (Menú principal y niveles)
  - **Sprites**: Sprites para el jugador, enemigos, fondos y efectos visuales

## 7. Mecánicas Adicionales
- **Coyote Time**: Permite saltar incluso un instante después de salir del suelo
- **Camera Shake**: Efecto de temblor en la cámara al recibir daño
- **Visual Damage Feedback**: Efecto visual para indicar que el jugador o un enemigo ha recibido daño

## 8. Objetivos del Juego
- Completar todos los niveles
- Derrotar a todos los enemigos en cada nivel
- Conseguir 3 estrellas en todos los niveles
- Obtener la mayor puntuación posible
