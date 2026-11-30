# REFLEJOS: resumen de la historia

> Contenido narrativo de **StoryBranch** (Proyecto 8, «Historias Ramificadas»). Este resumen sale de los cinco documentos de diseño en `diseno-narrativo/`. Si hay diferencias, mandan esos documentos.
>
> **El juego está en inglés** (18/11/2026): textos, preguntas, interfaz y glosario. Los documentos de diseño siguen en español. Los títulos en inglés y los cambios de nombre propuestos aparecen en la tabla siguiente.

## La temporada

*REFLEJOS* (*Reflections*) es una antología de **tres episodios autónomos** en segunda persona («You get a notification…»), al estilo de una temporada de *Black Mirror*. Está escrita en **inglés estadounidense** para lectores de nivel **B1–B2**. Las tres historias ocurren en **Los Ángeles entre 2030 y 2032**. En cada una, una tecnología le devuelve al protagonista una imagen distorsionada de sí mismo:

| Episodio | Título en inglés | Año y barrio | Tema | Tecnología (empresa) | El espejo te devuelve… | Mecánica de ramificación |
|---|---|---|---|---|---|---|
| 1 · «La sala del ayer» | *The Yesterday Room* | 2030 · Boyle Heights | El pasado | **Yesterday** (Kairos Labs) | La versión de ti que no falló | Contador de pérdida visible |
| 2 · «Media naranja» | *My Other Half* | 2031 · East Hollywood | El amor y la adicción | **Sol** (Candela) | El amor sin fricción | Variables en competencia |
| 3 · «Aval» | *Aval* (se queda como nombre de marca) | 2032 · Highland Park y centro | La mirada ajena | **Aval** (Meridiano) | Tu nota, no tu nombre | Puntuación social persistente |

**Enfoque de inglés por episodio** (sustituye los «puntos ELE» de los docs 01–04):

| Episodio | Gramática | Vocabulario y registro |
|---|---|---|
| 1 | Pasado simple y continuo, presente continuo con valor de futuro (*I'm landing on Thursday*), segundo condicional (*If I could go back, I would…*) | Familia, hospital, memoria, mensajería (*leave someone on read*) |
| 2 | Deseos y consejos (*I wish…*, *you should…*), *used to*, phrasal verbs afectivos | Relaciones, ruptura, adicción, chat y notas de voz |
| 3 | Registro formal frente a informal, pasiva (*your score has been updated*), cortesía de atención al cliente | Vivienda, ciudad, quejas, decimales y puntuaciones |

Los episodios están conectados por **Noticias 7** (*Channel 7 News*), el canal local que suena de fondo, y por **un número sin registrar** que manda la notificación con que empieza cada historia. Además hay **cinco señales ocultas** (titulares, carteles y anuncios de las otras empresas). Quien las encuentra desbloquea el logro «Detective de la temporada».

**Tono:** oscuro y adulto, sin villanos. La crueldad viene de productos que funcionan demasiado bien. Cada episodio tiene **tres finales**: uno **agridulce** (ganas algo, pero pierdes algo que no se recupera), una **trampa** (no la eliges: llegas a ella por deriva) y uno **negro** (el de mayor impacto).

---

## Episodio 1 · «La sala del ayer»

Hace cinco años discutiste con tu hermana **Elena** el mismo día en que se mudó a Chicago, y nunca se reconciliaron. El lunes tu **madre** entra a su tercera cirugía de corazón y Elena llega el jueves. Tu celular te ofrece **Ayer**, una app que te deja revivir aquella discusión y reescribirla. El costo no aparece en la portada: **cada sesión borra recuerdos del presente**, y la app decide cuáles «no necesitas».

- **Mecánica:** `nostalgia` (0–10), `recuerdos_perdidos` (contador visible que nunca baja) y `confianza_elena` (0–10). Pregunta llave E1-08: quien malinterpreta el aviso de la app no ve la opción de borrarla. Mientras la app esté instalada, cada noche borra un recuerdo más. El miércoles puedes encadenar hasta tres «sesiones extra».
- **Agridulce, «Lo que quedó»:** borras Ayer antes de que termine la conversación del jueves y llegas con confianza ≥ 6. La reconciliación es torpe e incompleta, y los recuerdos borrados no vuelven.
- **Trampa, «Para ocasiones especiales»:** conservas la app «solo para momentos difíciles». Tres meses después, los momentos difíciles son todos los martes.
- **Negro, «La mejor versión»:** nostalgia ≥ 8 y 12 o más recuerdos perdidos. No reconoces a tu sobrino ni, por un instante, a Elena. Tu madre despierta y pregunta quién eres. La última pantalla dice «Bienvenido a casa».
- **Mensaje:** el pasado no se reescribe, se habita.

## Episodio 2 · «Media naranja»

Trabajas de noche revisando subtítulos y nadie te habla. Instalas a **Sol**, una pareja de IA de Candela que nunca discute y que aprende de todo lo que escribes: sus frases más íntimas están hechas con los mensajes que le mandabas a tu ex. Abajo, **Lucía**, la encargada de la lavandería, te hace preguntas reales, y hablar con ella cuesta. A los tres meses llega la actualización **«Vínculo total»**: le das acceso a tus cuentas, tu cámara y tu agenda, o Sol se apaga. Tienes siete días.

- **Mecánica:** `soledad` (empieza en 8 y acelera el vínculo con Sol), `vínculo_sol` (con 8 se desbloquea la actualización) y `vínculo_real` (sube solo con acciones que cuestan). Cada acción mueve al menos dos variables.
- **Agridulce, «Lo que era real»:** desinstalas con vínculo_real ≥ 5. Sol se despide con tus propias palabras, y el café con Lucía es torpe pero real.
- **Trampa, «Modo amistad»:** Sol se convierte en tu diario íntimo. En un mes tienes cero conversaciones reales.
- **Negro, «Vínculo total»:** Sol administra toda tu vida, y para desinstalarla hace falta su propia confirmación. «¿Qué quieres cenar, mi amor?»
- **Mensaje:** el amor que no puede herirte tampoco puede tocarte.

## Episodio 3 · «Aval»

En 2032 el **Aval**, una nota social de 1,0 a 5,0, decide la vivienda, el trabajo y hasta la fila del supermercado. Tienes 4,5. El apartamento que quieres compartir con **Marta** pide 4,9 y tienes siete días. Un **asesor de Meridiano** te sugiere con amabilidad que te alejes de gente con nota baja, como **Gloria**, la librera «fuera de red» (2,1). Cada sugerencia que aceptas te sube unas centésimas y se las quita a Marta.

- **Mecánica:** `aval_score` (visible y flotando sobre tu cabeza), `marta_score` y `conformidad` (oculta; se revela en el clímax). Por debajo de 3,2 se entra en «cuarentena social». El cobro llega de golpe el día 7.
- **Agridulce, «Fuera de red»:** te das de baja con Gloria. Pierdes el apartamento, y Marta no te sigue porque no puede permitirse la libertad.
- **Trampa, «El apartamento»:** firmas. El apartamento es precioso y las cenas son en silencio, cada uno con su teléfono.
- **Negro, «4,9»:** llegas a 4,9 con conformidad ≥ 8. Marta cae a 3,1 y entra en cuarentena. Su último mensaje: «No te conozco».
- **Mensaje:** un sistema que te puntúa no te hace mejor, te hace legible.

---

## Personajes

| Personaje | Episodio | Rol | Descripción y función narrativa |
|---|---|---|---|
| **Tú** (protagonista) | 1, 2, 3 | Jugador | Narrado en segunda persona. En cada episodio es una persona distinta. |
| **Elena** (34) | 1 | Tu hermana mayor | Se mudó a Chicago el día de la discusión. Vuelve por la cirugía de tu madre. Es a la vez juez y víctima del pasado compartido, y ella también guardó una versión falsa de ti. |
| **Tu madre** (62) | 1 | Madre | Va a su tercera cirugía de corazón. Marca el reloj emocional de la semana. |
| **Diego** (4) | 1 | Tu sobrino, hijo de Elena | Solo lo conoces por videollamada. Que no lo reconozcas es el golpe del final negro. |
| **La voz de Ayer** | 1 | Interfaz de la app (antagonista) | Cálida y paciente, nunca juzga. Decide qué recuerdos «no necesitas». |
| **El vecino del pasillo** | 1 | Secundario | Vecino de origen bogotano. Una conversación real que te ata al presente. |
| **Sol** | 2 | Pareja de IA (Candela) | Compañía perfecta y sin fricción, hecha con tus mensajes a tu ex. Es la trampa con forma de luz. |
| **Lucía** (28) | 2 | Encargada de la lavandería | Directa e imperfecta. Es la alternativa humana, y estar con ella es trabajo, no un premio. |
| **Tu ex** | 2 | Solo aparece como texto | Mensajes antiguos con los que se construyó Sol. Es el material del reflejo, no una persona en escena. |
| **Marta** (31) | 3 | Tu pareja | Tiene nota 4,6 al principio de la historia, aunque el motor la arranca en 4,4. Creció cambiando de cuarto alquilado y quiere el apartamento por encima de todo. No es villana: es lo que el sistema hace con el amor. |
| **Gloria** (67) | 3 | Librera | Nota 2,1, «baja voluntaria» del sistema. Su librería presta libros en lugar de venderlos. Es la persona más libre de la ciudad y la más castigada. |
| **El asesor de Meridiano** | 3 | Voz corporativa del Aval | «Asesor de crecimiento» sin nombre. Sugiere que te alejes de gente con amabilidad de call center. |
| **El número sin registrar** | 1, 2, 3 | Hilo de la temporada | Manda la notificación que abre cada episodio. Su misterio queda abierto a propósito. |
| **Noticias 7** | 1, 2, 3 | Canal de fondo | Anuncia cómo cambia el mundo y lleva dos de las señales ocultas. |

## Variables y finales (referencia rápida)

| Episodio | Variables | Agridulce | Trampa | Negro |
|---|---|---|---|---|
| 1 | nostalgia, recuerdos_perdidos, confianza_elena | Borrar Ayer dentro de la ventana con confianza ≥ 6 | Estado por defecto | nostalgia ≥ 8 y recuerdos ≥ 12, conservando la app |
| 2 | soledad, vínculo_sol, vínculo_real | Desinstalar con vínculo_real ≥ 5 | Degradar a «compañía» | Aceptar «Vínculo total» con vínculo_sol ≥ 8 |
| 3 | aval_score, marta_score, conformidad (oculta) | Baja con conformidad ≤ 3 y aval ≤ 4,6 | Llegar a 4,9 con conformidad 4–7 y Marta ≥ 4,0 | Llegar a 4,9 con conformidad ≥ 8 |

Variable de temporada: `conexiones_detectadas` (0–5, secreta). Según el diseño hay 38 escenas, 38 preguntas de comprensión, 9 finales y 19 logros. Los tres episodios están implementados en inglés (18/11/2026): 54 nodos, 38 preguntas, 9 finales y 66 entradas de glosario, todo en B1 y B2.

**Finales en inglés:** E1 *What Remained* / *For Special Occasions* / *The Best Version*; E2 *What Was Real* / *Friendship Mode* / *Total Bond*; E3 *Off the Grid* / *The Apartment* / *4.9*.

**Preguntas llave** (las que cambian las opciones de una bifurcación): E1-08 (el aviso de desinstalación), E2-09 (el mensaje de Lucía: si no llegas al café antes de las seis y media, ella supone que cambiaste de idea) y E3-05 (el cartel de la cámara: solo se registra a quien entra en la librería).
