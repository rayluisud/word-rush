# Word Rush

Videojuego de **Tower Defense educativo** desarrollado en Unity. El jugador defiende una torre respondiendo preguntas: cada respuesta correcta dispara la ballesta contra las hordas de enemigos que avanzan. Combina mecánicas de defensa, conocimiento y progresión RPG.

Desarrollado con estética low-poly y desplegado para web en itch.io.

## Demo jugable

🎮 **[Jugar en itch.io](https://rayluis-ud.itch.io/word-rush)**

> Este repositorio contiene únicamente el código fuente (scripts en C#). Los assets gráficos (modelos 3D, texturas, paquetes del Asset Store) no se incluyen por motivos de licencia y peso. Para jugar, usa la versión publicada en itch.io.

## Mecánica de juego

El núcleo del juego conecta el conocimiento con la acción:

1. Aparece una **pregunta** con opciones múltiples mientras los enemigos avanzan hacia la torre.
2. Una **respuesta correcta** dispara la ballesta contra los enemigos y otorga monedas. Responder rápido (menos de 5 segundos) da monedas extra.
3. Una **respuesta incorrecta** no ataca, dejando que los enemigos se acerquen.
4. Al acertar un número objetivo de preguntas se gana el nivel.
5. Entre niveles, la **tienda** permite gastar monedas en mejoras.

## Sistemas implementados

- **Banco de preguntas dinámico:** las preguntas se seleccionan aleatoriamente sin repetición dentro de un nivel.
- **Sistema de progresión y economía:** monedas ganadas por respuestas correctas, con bonificación por velocidad.
- **Tienda de mejoras:** distintos niveles de ballesta (básica, doble, perforante), mejoras de vida de la torre, escudo arcano y lluvia de flechas.
- **Defensa de torre:** sistema de salud, escudo activable y recepción de daño de los enemigos.
- **Generación de enemigos por oleadas:** spawning temporizado de hordas.
- **IA de movimiento enemigo:** desplazamiento de los enemigos hacia la torre.
- **Selector de niveles con progresión bloqueada:** los niveles se desbloquean conforme se superan los anteriores.
- **Persistencia de datos entre escenas:** monedas, mejoras y progreso se mantienen mediante un singleton de datos del juego.

## Arquitectura del código

| Script | Responsabilidad |
|--------|-----------------|
| `ControladorJuego.cs` | Lógica central: preguntas, puntuación, victoria/derrota, disparo con mejoras |
| `GameData.cs` | Estado persistente entre escenas (monedas, mejoras, progreso) — patrón Singleton |
| `TiendaManager.cs` | Sistema de tienda y compra de mejoras |
| `GeneradorEnemigos.cs` | Spawning de enemigos por oleadas |
| `MovimientoEnemigo.cs` | IA de desplazamiento de enemigos |
| `Proyectil.cs` | Comportamiento de los proyectiles de la ballesta |
| `SaludTorre.cs` | Vida de la torre, escudo y daño recibido |
| `SelectorNiveles.cs` | Menú de selección y desbloqueo de niveles |
| `MenuPrincipal.cs` | Menú principal del juego |

## Stack técnico

- **Motor:** Unity
- **Lenguaje:** C#
- **UI:** TextMeshPro
- **Estética:** Low-poly 3D
- **Distribución:** itch.io (build web)

## Contexto

Proyecto desarrollado durante la formación en Ingeniería en Sistemas Computacionales en el Instituto Tecnológico de Veracruz, aplicando programación orientada a objetos, gestión de estado y diseño de sistemas de juego.

## Autor

**Rayluis Uscanga Delgado**
[rayluis.dev](https://rayluis.dev) · [LinkedIn](https://www.linkedin.com/in/rayluis-ud/)

## Licencia

Código distribuido con fines educativos y de portafolio. Los assets gráficos de terceros usados en el juego publicado pertenecen a sus respectivos autores y no se incluyen en este repositorio.