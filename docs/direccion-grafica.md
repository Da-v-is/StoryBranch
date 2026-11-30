# StoryBranch: dirección gráfica (pendiente de decidir)

> Anotado el 18/11/2026. El contenido de los tres episodios ya está terminado; la parte visual queda para después. Hoy el juego tiene una interfaz funcional sin arte: fondo plano oscuro, una fuente (Liberation Sans), botones naranjas y un panel de texto.

## Qué hay que decidir

1. **Dirección de arte:** paleta, tipografía y ambiente.
2. **Fondos por escena:** hospital, apartamento, lavandería, librería, ciudad con notas flotando.
3. **Personajes:** con o sin retratos. Al estar narrado en segunda persona, funciona sin retratos o mostrando solo a los demás.
4. **Interfaz diegética:** que cada tecnología tenga su propia pantalla (Yesterday, Sol y Aval como teléfono, chat y puntuación).
5. **Movimiento y sonido:** transiciones, texto que aparece de forma progresiva, efectos y música ambiente.

## Direcciones propuestas

| Dirección | Idea | Costo de arte |
|---|---|---|
| **A · Pantalla negra** | Minimalista y oscura, con la tipografía como protagonista. Cada tecnología tiene su color: ámbar para Yesterday, rosa cálido para Sol y verde corporativo para Aval. Inspirada en las cartas de título de *Black Mirror*. | Muy bajo: casi todo es código |
| **B · El teléfono** | Todo ocurre en la pantalla del celular: notificaciones, chats y la app como interfaz. La narración aparece entre pantallas. | Bajo o medio |
| **C · Ilustrado** | Un fondo ilustrado por escena, con tonos apagados y en estilo novela visual clásica. | Alto: unas 54 escenas. Si se generan con IA, consultarlo antes con el docente |

**Recomendación:** combinar **A con elementos de B**. Es la que mejor encaja con el tono, es viable para tres personas y no depende de dibujar.

## Cómo encaja en el código

- Toda la interfaz se construye por código en `Assets/Scripts/UI/StoryBranchApp.cs` (no hay prefabs). Los colores están en constantes al principio del archivo.
- Para tener color por episodio bastaría añadir un campo `theme` en el JSON del episodio y leerlo al empezar.
- Las notificaciones de cada episodio (el número sin registrar, Candela, Aval) ya están en el texto. Una interfaz de teléfono podría detectarlas por escena con un campo nuevo, como se hizo con `signal`.

## Siguiente paso

Elegir dirección. Después, maquetar la escena E1-01 en ese estilo y compararla con la versión actual dentro del juego.
