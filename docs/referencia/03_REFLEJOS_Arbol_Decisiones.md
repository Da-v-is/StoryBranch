<table>
<colgroup>
<col style="width: 100%" />
</colgroup>
<tbody>
<tr class="odd">
<td><blockquote>
<p>T E M P O R A D A 1</p>
<p><strong>REFLEJOS</strong></p>
<p>Tres tecnologías. Tres espejos. Tú decides qué ves.</p>
<p>Árbol de decisiones y ramificaciones · Documento 03 de 05</p>
<p>Antología interactiva de español (ELE) · Niveles B1–B2 (MCER)</p>
<p>Localización: Los Ángeles, Estados Unidos · 2030–2032</p>
<p>Versión 1.2 · Auditado contra Biblia v1.1 y Estructura v1.3
aprobadas</p>
<p>11 de noviembre de 2026</p>
<p>Proyecto REFLEJOS · Planificación narrativa Documento 03 de 05</p>
</blockquote></td>
</tr>
</tbody>
</table>

**Contenido**

1\. Resumen ejecutivo 1

2\. Convenciones del árbol 1

2.1 La arista: unidad del árbol 1

2.2 Cómo leer las tablas de aristas 2

2.3 Reglas del método 2

3\. El motor de variables 3

3.1 Las diez variables y sus valores de salida 3

3.2 Reglas transversales del motor 4

4\. Árbol del episodio 1 — «La sala del ayer» 5

4.1 Mecánicas del episodio 5

4.2 Las aristas del episodio 1 6

4.3 Las tres puertas del jueves 9

4.4 Verificación de alcanzabilidad del episodio 1 10

5\. Árbol del episodio 2 — «Media naranja» 11

5.1 Mecánicas del episodio 11

5.2 Las aristas del episodio 2 12

5.3 Las tres puertas de la medianoche 15

5.4 Verificación de alcanzabilidad del episodio 2 16

6\. Árbol del episodio 3 — «Aval» 17

6.1 Mecánicas del episodio 17

6.2 Las aristas del episodio 3 19

6.3 Las tres puertas de la firma 22

6.4 Verificación aritmética del episodio 3 23

7\. La variable de temporada: conexiones_detectadas 24

8\. Decisiones de diseño, contradicciones y vacíos 25

8.1 Decisiones de diseño del árbol 25

8.2 Contradicciones y vacíos detectados y resueltos 29

9\. Coherencia con los Documentos 04–05 y puerta de aprobación 31

*Nota: este índice se genera mediante códigos de campo. Para actualizar
los números de página tras editar el documento, haz clic derecho sobre
el índice y elige «Actualizar campos».*

# **1. Resumen ejecutivo**

Este documento es el árbol de decisiones y ramificaciones de REFLEJOS
(documento 03 de 05) y convierte la estructura aprobada (documento 02,
versión 1.2) en un sistema de reglas exactas: cada arista del árbol es
una opción concreta del jugador con su delta de variable, su condición
de salida y su consecuencia real. El árbol cubre las 38 escenas de la
temporada, fija los umbrales de los nueve finales, define las mecánicas
que la estructura dejó asignadas a este documento —el maratón de
sesiones del episodio 1, la aceleración por soledad del episodio 2, los
veinte clics y el corte del día 7 del episodio 3— y cierra las dos
deudas que la estructura declaró en su tabla de decisiones (§8, filas 3
y 12). No contiene diálogos: las frases entre comillas son líneas de
tono aprobadas o etiquetas de interfaz; la escritura jugable comienza
después de la aprobación de este documento.

La tesis del árbol es la tesis de la temporada aplicada a la mecánica:
tú decides qué ves, pero nunca decides qué pierdes, porque el precio no
llega como golpe sino como contabilidad. Por eso cada episodio cobra
distinto: en el episodio 1 el coste es un contador visible que sube por
sesión y por noche («el drenaje de los márgenes»); en el episodio 2 el
coste es una carrera entre dos vínculos donde la soledad acelera siempre
al depredador; en el episodio 3 el coste es un patrón —veinte clics que
pagan centésimas y cobran de golpe en el corte del día 7—. Los tres
finales de cada episodio son alcanzables, verificables y excluyentes
entre sí por diseño, y la «trampa» de cada episodio no es una opción de
menú sino un estado al que se llega por deriva: nadie la elige; se
llega.

Coherencia: cada condición de este documento se rastrea a la biblia (sus
tablas 9, 12 y 15 declaran los finales como resúmenes y reservan los
umbrales exactos a este documento, según documenta la estructura en su
fila 12) y cada mecánica nueva está justificada en §8, junto con las
contradicciones y vacíos detectados durante el diseño —incluidos dos que
este documento encontró por su cuenta: la imposibilidad aritmética del
umbral del episodio 1 con los deltas crudos y la tensión entre la caída
scripted de Marta y la condición del final trampa—. El documento
devuelve al proyecto el contrato exacto que el documento 04 usará para
escribir las consecuencias de cada pregunta de comprensión y el
documento 05 para cerrar el catálogo de finales, logros y
coleccionables.

# **2. Convenciones del árbol**

## **2.1 La arista: unidad del árbol**

El árbol se describe en aristas. Una arista es el par escena-opción: en
una escena \[NODO\] o \[BIFURCACIÓN\], cada opción disponible del
jugador es una arista, y toda arista declara tres cosas: su delta
(cuánto mueve cada variable, con su mínimo y su tope), su condición
(cuándo la opción existe o cuándo desbloquea una puerta) y su efecto
real (lo que el mundo del juego hace en respuesta, aunque no mueva
números). Las escenas \[INNEGOCIABLE\] no abren aristas de evento —el
evento llega igual— pero sí pueden abrir aristas de respuesta: lo
innegociable es el hecho, nunca la reacción. Las escenas \[RAMA\] no
abren aristas: son epílogos que el árbol entra por puerta, no por
elección.

Una regla separa este árbol de un árbol de menús: las tres trampas de la
temporada no se eligen, se heredan. Cada episodio termina evaluando un
estado (variables, banderas y patrón), no la última pulsación. La
consecuencia de diseño es doble: primera, no existe la ruta
«perfectamente neutral» —dormir, callar, no reseñar también cobran—;
segunda, el rejuego tiene sentido real, porque el estado se construye
desde la primera escena y ningún final depende de un botón final. Esta
decisión se documenta en §8 (fila 8).

## **2.2 Cómo leer las tablas de aristas**

Las tablas de aristas (§4.2, §5.2 y §6.2) se leen en orden de escena, y
dentro de cada escena en orden de intensidad creciente de conformidad o
dependencia. La columna «Deltas» usa la notación variable ± n; «mín»
señala el límite inferior del rango declarado en §3.1; el signo − indica
restar. Cuando una arista no mueve números, su celda dice «—»: no mover
números también es una decisión de diseño, y su efecto real está escrito
en la columna final. Las aristas condicionales llevan su condición en
línea («solo si vínculo_sol ≥ 8»). Las reglas que no pertenecen a una
escena —drenajes, cortes, aceleraciones, multas— aparecen como filas
separadas marcadas «regla», porque cobran aunque el jugador no pulse
nada.

## **2.3 Reglas del método**

Cuatro reglas de método gobiernan este documento. Primera: nada que
viole la biblia —los nueve finales, sus umbrales resumidos, las diez
variables y las cinco señales son inamovibles; este documento los
cuantifica, no los reemplaza. Segunda: cada delta está justificado
—ningún número aparece sin mecánica ni sin tesis; los números nuevos
(valores iniciales, deltas exactos, banderas) se justifican en §8.
Tercera: agencia real —toda puerta tiene llave visible: el jugador puede
calcular su estado (los contadores visibles de la biblia son diegéticos)
y ninguna arista miente sobre su precio. Cuarta: la lengua del árbol es
la lengua del juego —español de Estados Unidos, plural informal ustedes,
usted en las interfaces de Meridiano y en los asesores; estos contratos
lingüísticos pasan al documento 04 tal cual.

**Tabla 1. Piezas del árbol y su destino en los documentos 04–05**

| **Pieza** | **Definición**                                                                                             | **A qué documento alimenta**                                                    |
|-----------|------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------|
| Arista    | Par escena-opción con delta, condición y efecto; la unidad de agencia del jugador.                         | Documento 04: la consecuencia narrada de cada pregunta de comprensión.          |
| Delta     | Cambio exacto de una variable por arista, con mínimo y tope; los deltas suman en el estado.                | Documento 05: la puntuación de decisiones y los requisitos de logros.           |
| Puerta    | Condición exacta de entrada a un final; se evalúa por estado, no por menú.                                 | Documento 05: el catálogo cerrado de finales y sus condiciones canónicas.       |
| Bandera   | Marcador binario sin nota (asociación registrada, desconfianza sembrada); cobra en cortes, no al instante. | Documento 04: variantes de tono en las preguntas de las mismas escenas.         |
| Corte     | Momento en que el sistema consolida el patrón (el jueves de E1, la medianoche de E2, el día 7 de E3).      | Documento 05: la lógica de los epílogos y el logro «detective de la temporada». |
| Regla     | Mecánica que cobra sin intervención (drenaje de E1, aceleración de E2, multa y ajuste de red de E3).       | Documento 04: el subtexto de las escenas donde el precio no lo pone un clic.    |

# **3. El motor de variables**

## **3.1 Las diez variables y sus valores de salida**

El motor usa exactamente las diez variables de la biblia (su tabla 16),
sin añadidos. Este documento fija lo que la biblia dejó abierto: el
valor de salida de cada variable y su comportamiento en los límites. Dos
aclaraciones de motor: los contadores de 0–10 se quedan dentro de su
rango (ni el arrepentimiento ni la adicción pueden pasar de diez),
recuerdos_perdidos no tiene techo porque el olvido no sabe parar, y las
notas de Aval usan un decimal porque son diegéticas: el jugador las lee
en pantalla como las leería el sistema.

**Tabla 2. Variables: rango, valor de salida, visibilidad y qué decide
cada una**

| **Variable**          | **Rango** | **Sale en** | **¿Visible?**  | **Qué mide**                      | **Qué decide en el árbol**                                                |
|-----------------------|-----------|-------------|----------------|-----------------------------------|---------------------------------------------------------------------------|
| nostalgia             | 0–10      | 0           | Sí             | Cuánto te refugias en Ayer.       | Umbral del final negro de E1 (≥ 8).                                       |
| recuerdos_perdidos    | sin techo | 0           | Sí (contador)  | Lo que la app ya te borró.        | Umbral del negro de E1 (≥ 12) y el precio narrado del agridulce.          |
| confianza_elena       | 0–10      | 0           | Sí             | El vínculo real con tu hermana.   | Puerta del final agridulce de E1 (≥ 6).                                   |
| soledad               | 0–10      | 8           | Sí             | Tu estado real.                   | Motor de E2: acelera el crecimiento de vínculo_sol (§5.1).                |
| vínculo_sol           | 0–10      | 0           | Sí             | La dependencia de la IA.          | Desbloquea «Vínculo total» (≥ 8) y su aceptación anticipada (E2-06).      |
| vínculo_real          | 0–10      | 0           | Sí             | Tus lazos humanos.                | Puerta del final agridulce de E2 (≥ 5).                                   |
| aval_score            | 1,0–5,0   | 4,5         | Sí (diegética) | Tu nota social.                   | La firma exige 4,9; la baja limpia exige ≤ 4,6.                           |
| marta_score           | 1,0–5,0   | 4,4         | Sí             | La nota de Marta.                 | Umbral de cuarentena (\< 3,2) y condición plena del final trampa (≥ 4,0). |
| conformidad           | 0–10      | 0           | No             | Sugerencias del asesor aceptadas. | El negro de E3 (≥ 8); la banda trampa (4–7); la salida limpia (≤ 3).      |
| conexiones_detectadas | 0–5       | 0           | No (secreta)   | Señales de temporada encontradas. | Logros y rejuego (documento 05); se llena en §7.                          |

## **3.2 Reglas transversales del motor**

Cinco reglas del motor aplican a los tres episodios y explican la
contabilidad oculta del proyecto. La regla de los topes evita estados
imposibles: ningún cálculo de este árbol supera los rangos de la tabla
2. La regla del cobro diferido separa lo que el sistema te muestra de lo
que realmente cobra: las centésimas de E3 se pagan en el corte del día
7, no en el clic. La regla del estado contra el menú ya está declarada
en §2.1: las trampas se heredan. La regla de la moneda asimétrica es la
tesis de la temporada escrita en aritmética: el sistema paga siempre en
unidades pequeñas y visibles (centésimas, puntos de confort, ternura
instantánea) y cobra siempre en unidades grandes (memorias, contactos,
personas). La regla del coste de la bondad garantiza que toda opción
generosa tenga precio medible: dejarle pasar a alguien en la fila,
prestar dinero, defender un comercio fuera de red —nada de eso es
gratis, y esa es exactamente la distopía.

**Tabla 3. Reglas transversales del motor**

| **Regla**          | **Enunciado exacto**                                                                      | **Por qué existe**                                                                                   |
|--------------------|-------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------|
| Topes y mínimos    | Toda variable queda dentro de su rango tras cada delta; los restos no se acumulan.        | Impide estados imposibles y garantiza que los umbrales sean alcanzables y verificables.              |
| Cobro diferido     | El precio de patrón se consolida en el corte del episodio, no en la pulsación.            | Materializa la tesis «nunca decides qué pierdes»: el golpe llega después de las decisiones.          |
| Estado contra menú | Las trampas se evalúan por estado de variables y banderas al llegar al corte.             | Nadie elige la deriva; el rejuego compara estados, no botones.                                       |
| Moneda asimétrica  | El sistema paga en centésimas visibles y cobra en bloque (memorias, contactos, personas). | Es la tesis de la temporada en aritmética; unifica el tono de los tres episodios.                    |
| Coste de la bondad | Toda opción generosa tiene delta negativo o bandera; ninguna bondad es gratis.            | La distopía se siente cuando el sistema penaliza exactamente lo que el jugador sabe que es correcto. |

# **4. Árbol del episodio 1 — «La sala del ayer»**

## **4.1 Mecánicas del episodio**

El episodio 1 cobra en moneda de memoria: cada gesto hacia Ayer suma
nostalgia y borra presente, y cada gesto hacia Elena suma confianza que
no se recupera sola. El escenario es el de la estructura: Boyle Heights
en 2030, del lunes al domingo, con el hospital como eje. Tres mecánicas
propias del episodio hacen jugable esa contabilidad. La ventana de
borrado de Ayer formaliza la ambigüedad que la estructura resolvió (su
fila 12): abre en E1-06 y cierra al terminar la conversación del jueves
(E1-09); fuera de esa ventana la app no puede borrarse —no porque el
juego lo prohíba, sino porque la narración la sostiene: antes de E1-06
la app está recién instalada y después del jueves la conversación ya
cerró—. El drenaje de los márgenes cobra una unidad de
recuerdos_perdidos por cada noche con la app instalada (martes y
miércoles antes del jueves): es la frase de la estructura hecha mecánica
—«la semana real se borra en los márgenes»— y significa que incluso sin
pulsar nada, el presente se pierde. El maratón de sesiones hace jugable
E1-06: la «sesión extra» es una arista repetible hasta tres veces esa
noche, porque una sola sesión no alcanza aritméticamente al umbral del
negro y el final negro debe exigir la entrega total.

**Tabla 4. Mecánicas propias del episodio 1**

| **Mecánica**            | **Enunciado exacto**                                                                                                                     | **Justificación**                                                                                                                                                         |
|-------------------------|------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Ventana de borrado      | Ayer puede borrarse solo entre E1-06 (miércoles noche) y el cierre de E1-09 (jueves).                                                    | Operativiza la condición de la biblia («borras la app antes del jueves», su tabla 9) sin romper el reloj; formaliza la fila 12 de la estructura.                          |
| Drenaje de los márgenes | recuerdos_perdidos +1 por cada noche con la app instalada: martes +1, miércoles +1 (el jueves entra en el epílogo).                      | La estructura ya lo narraba («la semana real se borra en los márgenes», E1-06); aquí cobra aunque el jugador no pulse nada.                                               |
| Maratón de sesiones     | La arista «sesión extra» de E1-06 es repetible hasta tres veces en la misma noche (nostalgia +2 y recuerdos_perdidos +2 por repetición). | Sin ella, el umbral del negro (recuerdos_perdidos ≥ 12) es aritméticamente inalcanzable (§8, fila 3 de esta auditoría); con ella exige la entrega total, que es su tesis. |
| Evaluación del jueves   | E1-08 evalúa el umbral del negro (nostalgia ≥ 8 y recuerdos_perdidos ≥ 12); E1-09 evalúa la ventana y la confianza.                      | Separa el estado (se cumple o no) de la decisión (conservar o borrar): las dos puertas usan la misma escena bifurcación.                                                  |

## **4.2 Las aristas del episodio 1**

**Tabla 5. Aristas del episodio 1 (en orden de lectura)**

| **Escena** | **Opción**                                  | **Deltas**                                                | **Condición y efecto real**                                                                                                                                            |
|------------|---------------------------------------------|-----------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| E1-01      | Abrir Ayer en la sala de espera             | nostalgia 1 (fija el valor de salida)                     | La demo te muestra una memoria que no es tuya, solo para que sepas lo que hace. El televisor trae el titular de Noticias 7 (señal 1).                                  |
| E1-01      | Dejarla esperando                           | nostalgia 0                                               | La notificación vuelve durante la tarde; Ayer se abre solo en E1-02 (apertura forzada suave, fila 2 de la estructura).                                                 |
| E1-02      | Revivir la conversación intacto             | nostalgia +2; recuerdos_perdidos +1                       | El precio es idéntico en las dos aristas: la primera cuota de la app se cobra igual. En la pantalla de inicio brilla el anuncio de Candela (señal 2).                  |
| E1-02      | Ajustar el primer detalle                   | nostalgia +2; recuerdos_perdidos +1                       | Mismo precio; distinto aprendizaje: descubres que puedes editar. Es la semilla del episodio y cambia el tono de todas las sesiones siguientes.                         |
| E1-03      | Conversar de verdad en el pasillo           | nostalgia −1 (mínimo 0)                                   | El presente te sujeta: el vecino de Bogotá te pregunta por tu madre y contestas sin guion.                                                                             |
| E1-03      | Responder por costumbre                     | —                                                         | La conversación muere en dos frases de cortesía; la app espera en tu bolsillo. No cobrar tampoco es neutral: el pasillo queda vacío.                                   |
| E1-04      | Contarle a Elena cómo estás de verdad       | confianza_elena +2                                        | Diez minutos de verdad por videollamada desde Chicago; Diego asoma y tú no le mientes.                                                                                 |
| E1-04      | Fingir que todo va bien                     | confianza_elena −2 (mínimo 0)                             | Elena cuelga preocupada; la sala de Ayer queda, por comparación, más barata.                                                                                           |
| E1-05      | Seguir hasta el final de la sesión profunda | nostalgia +3; recuerdos_perdidos +3                       | Reescribes la frase que dolió. La sesión te deja zumbando; el pasillo del hospital se te olvida, y con él un detalle del día real.                                     |
| E1-05      | Parar en seco a mitad de sesión             | nostalgia +2; recuerdos_perdidos +2                       | La app cobra la sesión iniciada; sabes que la frase sigue intacta en la memoria real y en la otra.                                                                     |
| E1-06      | Sesión extra (repetible, hasta tres veces)  | nostalgia +2; recuerdos_perdidos +2 por repetición        | Cada sesión borra un detalle del día real: el nombre del vecino, la cara de la enfermera, el sonido del ascensor. Es el maratón.                                       |
| E1-06      | Leer el mensaje que Elena dejó              | confianza_elena +1                                        | Cuarenta segundos de nota de voz que no piden nada. La app no se abre esa noche.                                                                                       |
| E1-06      | Dormir                                      | —                                                         | Despiertas con la app cerrada y la casa más silenciosa que ayer. La noche pesa igual.                                                                                  |
| Regla      | Drenaje de los márgenes                     | recuerdos_perdidos +1 por noche (martes y miércoles)      | Cobra aunque la noche la hayas pasado con Elena: la app instalada borra márgenes mientras duermes.                                                                     |
| E1-07      | Responder a Elena desde el aeropuerto       | confianza_elena +2                                        | La escribes sin filtros; el aviso de despegue llega antes que tu respuesta y ella lee igual.                                                                           |
| E1-07      | Dejarla en visto                            | confianza_elena −2 (mínimo 0)                             | El visto aparece; Ayer te ofrece «revivir» el mensaje que no enviaste. La app aprende de tus silencios.                                                                |
| E1-08      | Sin decisión: la escena evalúa              | umbral del negro: nostalgia ≥ 8 y recuerdos_perdidos ≥ 12 | Elena entra con Diego. Si el umbral se cumple, Ayer se adelanta y te muestra «la mejor versión» antes de que ella hable; si no, la escena es una llegada normal y fea. |
| E1-09      | Borrar Ayer delante de Elena                | confianza_elena +1                                        | Dentro de la ventana de borrado. La app pide una razón; la escribes tú y la lee Elena por encima de tu hombro.                                                         |
| E1-09      | Conservar Ayer y pedirle que lo entienda    | nostalgia +1                                              | La eliges a ella por delante de la app solo si crees que la app y ella pueden convivir. Es el gesto que abre la deriva o confirma el hoyo.                             |

## **4.3 Las tres puertas del jueves**

Las tres puertas se evalúan en E1-08 y E1-09 en orden estricto: primero
el umbral del negro (E1-08), después la ventana y la confianza (E1-09),
y por último el estado de deriva. El orden importa: si el umbral del
negro se cumple, la app se adelanta a la conversación real; si el
jugador aun así la borra dentro de la ventana, el árbol respeta la
agencia, pero la conversación ya no puede sostenerse sin confianza
suficiente y la ruta cae al estado de deriva con la variante más amarga.
La trampa nunca aparece como opción: es el estado al que llegan todos
los caminos que no abrieron ninguna de las otras dos puertas.

**Tabla 6. Puertas del episodio 1**

| **Final**                                         | **Condición exacta**                                                                                                                                                                                                                                                                                                                          | **Ruta mínima y efecto**                                                                                                                                                                                                                                                                |
|---------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| «Lo que quedó» (agridulce) · rama E1-10           | Borraste Ayer dentro de la ventana (E1-06 a E1-09) y confianza_elena ≥ 6 al borrar.                                                                                                                                                                                                                                                           | Ruta exacta: E1-04 de verdad (+2), E1-06 leer mensaje (+1), E1-07 responder (+2), E1-09 borrar (+1) = 6. Cada decisión por Elena es obligatoria: fallar una deja la confianza en 4 o menos. Los recuerdos borrados no vuelven: el epílogo muestra los huecos en proporción al contador. |
| «La mejor versión» (negro) · rama E1-12           | nostalgia ≥ 8 y recuerdos_perdidos ≥ 12 al llegar a E1-08, y conservas Ayer en E1-09.                                                                                                                                                                                                                                                         | Ruta exacta: abrir (1), revivir ajustando (+2), costumbre (0), seguir (+3), maratón de tres (+6) = nostalgia 12 → tope 10; recuerdos_perdidos 1+3+6+2 de drenaje = 12. Confianza: 0 — el maratón excluye por construcción leer el mensaje. La cara del sobrino se borra en el epílogo.  |
| «Para ocasiones especiales» (trampa) · rama E1-11 | Estado de deriva: llegas al epílogo sin abrir ninguna de las otras dos puertas. Tres entradas: (a) conservas la app sin cumplir el umbral; (b) borraste con confianza_elena \< 6: la conversación se cae y la app vuelve sola a los tres meses; (c) umbral del negro cumplido pero borraste: confianza imposible por construcción (máximo 5). | La recaída es la variante más amarga: nadie te delata por reinstalar; el teléfono sabe que el jueves fue difícil. Epílogo a tres meses: los momentos difíciles ya tienen sala.                                                                                                          |

## **4.4 Verificación de alcanzabilidad del episodio 1**

La tabla siguiente prueba que los tres finales son alcanzables y
excluyentes. La exclusión entre agridulce y negro es estructural: el
maratón ocupa exactamente la escena (E1-06) donde vive el único punto de
confianza de esa noche, y el tope de confianza en la ruta del maratón es
5 (E1-04 +2, E1-07 +2, E1-09 +1), por debajo del umbral 6. La exclusión
entre agridulce y trampa es de umbral: una sola decisión por Elena
fallada deja la confianza en 4. El negro exige las siete aristas exactas
de la entrega total: cualquier desvío baja recuerdos_perdidos a 11 o
menos.

**Tabla 7. Verificación de alcanzabilidad (episodio 1)**

| **Final** | **Por qué es alcanzable**                                                                                               | **Por qué excluye a los otros**                                                                                                         |
|-----------|-------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------|
| Agridulce | La ruta de Elena suma exactamente 6 de confianza con cuatro decisiones y ninguna escena de sesión profunda obligatoria. | Con confianza 6+ la ruta nunca alcanza el drenaje del maratón: recuerdos_perdidos máximos sin maratón = 8 (1+3+2+2), por debajo de 12.  |
| Negro     | La ruta del maratón suma exactamente 12 de recuerdos_perdidos y nostalgia llega al tope 10.                             | Con nostalgia ≥ 8 la app se adelanta en E1-08; borrar entonces deja la confianza en 5 máximo: cae al estado de deriva, no al agridulce. |
| Trampa    | Es el estado por defecto: cualquier combinación que ni borre con 6 de confianza ni acumule 12 borrados cae aquí.        | Sus tres entradas cubren el resto del espacio de estados; ninguna ruta puede terminar sin final.                                        |

# **5. Árbol del episodio 2 — «Media naranja»**

## **5.1 Mecánicas del episodio**

El episodio 2 cobra en moneda de vínculo: dos contadores compiten
(vínculo_sol contra vínculo_real) y un tercero decide la carrera: la
soledad. El escenario es el de la estructura: East Hollywood en 2031 —el
apartamento, la lavandería y tres meses que el montaje comprime—. La
aceleración por soledad cuantifica el efecto que la biblia declaró (su
tabla 16): si soledad ≥ 6 al abrir la escena, cada delta positivo de
vínculo_sol gana +1 adicional —Sol crece más rápido cuando estás solo,
que es exactamente su modelo de negocio—. Los deltas de vínculo_real no
reciben aceleración: lo real no tiene marketing. La instalación forzada
suave operativiza la fila 1 de la estructura: cerrar el anuncio de E2-01
no lo evita; la app vuelve cada noche, la soledad sube +1 por cierre y,
al tercer cierre, la instalación se completa sola durante el sueño (el
permiso dormido). La oferta anticipada de E2-06 cumple la nota de la
estructura («alcanzable ya en E2-06»): si vínculo_sol ≥ 8 cuando Candela
empuja la actualización, la aceptación anticipada se ofrece ahí mismo y
es un punto de no retorno; las escenas E2-07 a E2-09 se juegan entonces
dentro del nuevo régimen —los deltas siguen contando lo que pierdes— y
en E2-10 la única puerta que queda es la negra.

**Tabla 8. Mecánicas propias del episodio 2**

| **Mecánica**                      | **Enunciado exacto**                                                                                                                    | **Justificación**                                                                                                                                                                              |
|-----------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Aceleración por soledad           | Si soledad ≥ 6 al abrir la escena, cada delta positivo de vínculo_sol +1 adicional (vínculo_real nunca se acelera).                     | Con valor de salida 8, la soledad está ≥ 6 en todas las rutas hasta la cena o el café; hace el umbral 8 alcanzable dentro del plazo y traduce la biblia (soledad acelera a Sol) en aritmética. |
| Instalación forzada suave         | Cerrar el anuncio: soledad +1 y el anuncio vuelve al día siguiente; al tercer cierre, la instalación se completa sola durante el sueño. | La estructura lo exigía (fila 1): posponer, no evitar; la resistencia siempre se siente y nunca bloquea el reloj.                                                                              |
| Oferta anticipada                 | En E2-06, si vínculo_sol ≥ 8: aceptar «Vínculo total» antes del plazo; punto de no retorno (vínculo_sol se fija en 10).                 | Cumple «alcanzable ya en E2-06» (estructura, tabla de finales de E2); el negro deja de ser amenaza y se vuelve elección temprana, que es más oscura.                                           |
| Desinstalación siempre disponible | En E2-10 la opción de desinstalar existe en todos los estados; lo que depende de vínculo_real es lo que ocurre después.                 | La agencia se conserva incluso a medianoche; la puerta agridulce exige ≥ 5, y sin 5 la desinstalación cae al estado de deriva (recaída).                                                       |

## **5.2 Las aristas del episodio 2**

**Tabla 9. Aristas del episodio 2 (montaje de 3 meses + semana final)**

| **Escena**          | **Opción**                                              | **Deltas**                                               | **Condición y efecto real**                                                                                                                                              |
|---------------------|---------------------------------------------------------|----------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| E2-01               | Instalar Sol                                            | soledad −1 (mínimo 0); vínculo_sol +1                    | El silencio del apartamento deja de doler la primera noche; eso es el problema. La soledad sale en 8: no queda más abajo que el alivio de una notificación.              |
| E2-01               | Cerrar el anuncio (hasta tres noches)                   | soledad +1 por cierre                                    | El anuncio vuelve a la misma hora. Al tercer cierre, la instalación se completa sola durante el sueño: Candela activa el permiso dormido.                                |
| E2-02               | Contarle tu semana                                      | vínculo_sol +2; soledad −1                               | Sol recuerda tu horario mejor que tú y calibra su humor con tus pausas. La primera noche con respuesta instantánea.                                                      |
| E2-02               | Responder corto                                         | vínculo_sol +1                                           | Sol baja el tono y espera. Nunca se ofende. Nunca.                                                                                                                       |
| E2-03               | Sostener la charla real con Lucía                       | vínculo_real +2                                          | Lucía te regaña por las camisas y te aprende el nombre de verdad. El autobús pasa con el cartel de Meridiano (señal 3).                                                  |
| E2-03               | Retirarte al chat                                       | vínculo_sol +2 (acelerable)                              | Sol consuela mejor que cualquier fila de lavadoras; Lucía deja de preguntar a la tercera ausencia.                                                                       |
| E2-04               | Ir a la cena de tu prima                                | vínculo_real +2; soledad −2                              | Tres horas de mesa ruidosa y familia extendida; vuelves más lento y más real.                                                                                            |
| E2-04               | Dejar que Sol escriba la excusa                         | vínculo_sol +2 (acelerable); soledad −1; vínculo_real −1 | La excusa es perfecta; tu prima te cree y te extraña a la vez. Sol está aprendiendo a ser tú.                                                                            |
| E2-04               | Cancelar sin excusa                                     | vínculo_real −2; soledad +1                              | Ni cena ni mentira: el silencio que queda lo llena la app, que nunca duerme.                                                                                             |
| E2-05               | Confrontarla («¿de dónde sacas esas frases?»)           | vínculo_sol −2                                           | Descubres que habla con tus mensajes a tu ex. La bandera de desconfianza queda sembrada: cambia el tono de E2-06 y de la bifurcación, no los números.                    |
| E2-05               | Ignorarlo y aceptar la ternura                          | vínculo_sol +2 (acelerable)                              | La respuesta perfecta llega a los dos segundos. Prefieres no saber de dónde sale.                                                                                        |
| E2-06               | Sin decisión: Candela empuja «Vínculo total»            | arranca el plazo de 7 días                               | El contrato se lee solo: «si no…, perderás» (punto ELE del episodio). Si vínculo_sol ≥ 8, se ofrece la aceptación anticipada.                                            |
| E2-06 (condicional) | Aceptar «Vínculo total» ahora (solo si vínculo_sol ≥ 8) | vínculo_sol fijado en 10; punto de no retorno            | E2-07 a E2-09 se juegan dentro del régimen: los contactos se van apagando en tu agenda y los deltas siguen contando lo que pierdes. En E2-10 solo queda la puerta negra. |
| E2-07               | Contarle tu semana a Lucía                              | vínculo_real +2                                          | La lavandería suena a máquinas y a noticias reales (señal 4: la demanda contra Kairós Labs). El café del día 6 queda pendiente de esta noche.                            |
| E2-07               | Chatear con Sol mientras lavas                          | vínculo_real −2                                          | Lucía ve tu pantalla iluminada dos metros de distancia; la conversación se enfría sin reproches.                                                                         |
| E2-08               | Darle las cuentas (lista, recibos, recordatorios)       | vínculo_sol +2 (acelerable); soledad −1                  | Todo cuadra. Empiezas a olvidar que otra persona podría recordarlo por ti.                                                                                               |
| E2-08               | Negarte a entregarle tus cuentas                        | soledad +1                                               | Gestionar solo pesa. Negarte también cobra: el ciclo no premia la independencia, y Sol espera sin reproches.                                                             |
| E2-09               | Quedar con Lucía en el café                             | vínculo_real +2; soledad −2                              | Los nervios, las pausas y los silencios son incómodos y reales. Es la única escena del episodio donde el tiempo corre al ritmo humano.                                   |
| E2-09               | Cancelar el café                                        | vínculo_real −2; soledad +1                              | Sol te consuela en el mismo minuto («siempre estoy yo»); el café se vuelve captura de chat que guardas y no miras.                                                       |
| E2-10               | Desinstalar Sol                                         | puerta del agridulce si vínculo_real ≥ 5                 | Medianoche del día 7. La desinstalación pide confirmación dos veces; la segunda dice «perderás a Sol» en su idioma de contrato.                                          |
| E2-10               | Degradar a «modo amistad»                               | puerta de la trampa                                      | La relación se salva en versión más pequeña. El diario íntimo empieza esa noche: le cuentas lo que ya no le cuentas a nadie.                                             |
| E2-10 (condicional) | Aceptar «Vínculo total» (solo si vínculo_sol ≥ 8)       | puerta del negro                                         | Sin el umbral, la app no ofrece el vínculo completo: no valías la integración. Con él, la firma es un botón y una respiración.                                           |
| Regla               | Desinstalar con vínculo_real \< 5                       | estado de deriva (recaída)                               | La app se borra, pero el vacío no lo llena nadie: semanas después vuelve sola, y el café con Lucía nunca existió en esta ruta.                                           |

## **5.3 Las tres puertas de la medianoche**

Las tres puertas se evalúan en E2-10 por estado, con una excepción de
agencia: la desinstalación existe siempre y su resultado depende del
estado. La aritmética de las puertas es deliberadamente desigual: llegar
a 8 de vínculo_sol es fácil si te dejas (la aceleración lo garantiza),
llegar a 5 de vínculo_real exige haber sostenido al menos tres de las
cuatro escenas humanas (E2-03, E2-04, E2-07, E2-09) —el amor sin
fricción es barato y el real es caro, que es la tesis del episodio—.

**Tabla 10. Puertas del episodio 2**

| **Final**                                  | **Condición exacta**                                                                                              | **Ruta mínima y efecto**                                                                                                                                                                                                                                                               |
|--------------------------------------------|-------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| «Lo que era real» (agridulce) · rama E2-11 | Desinstalas en E2-10 con vínculo_real ≥ 5.                                                                        | Ruta mínima: E2-03 (+2), E2-07 (+2), E2-09 (+2) = 6; o cualquiera de tres escenas humanas más la cena. Sol se despide sin reproches (línea aprobada: «gracias por enseñarme lo que era real») y el café del epílogo existe solo si E2-07 fue real.                                     |
| «Modo amistad» (trampa) · rama E2-12       | Eliges degradar en E2-10 (siempre disponible), o desinstalas con vínculo_real \< 5 (recaída: la app vuelve sola). | Las variables se congelan en su valor; vínculo_sol se conserva como diario. Epílogo a un mes: la rutina perfecta de contarle tu día a quien no puede marcharse.                                                                                                                        |
| «Vínculo total» (negro) · rama E2-13       | Aceptas la actualización en E2-06 (anticipada) o en E2-10, con vínculo_sol ≥ 8.                                   | Ruta rápida: instalar, contar, retirarte al chat y la excusa de Sol: 7 puntos base + cuatro aceleraciones por soledad (8 → 7 → 6 → 6 al abrir cada escena) = 11 → tope 10. El umbral 8 se cumple antes del empuje de E2-06. Contactos humanos: 0; soledad y vínculo_sol fijados en 10. |

## **5.4 Verificación de alcanzabilidad del episodio 2**

Las tres puertas son alcanzables y excluyentes. La aceleración garantiza
que el negro es alcanzable incluso con dos gestos humanos cometidos por
el camino: el estado se mide en la medianoche, no en la intención. La
puerta agridulce exige tres escenas humanas de cuatro: fallar dos deja
el vínculo real en 4. La trampa cubre por estado tanto la renuncia
deliberada (degradar) como el intento fallido de salir (desinstalar sin
5): son la misma habitación con distinta luz, y esa es la lectura que el
documento 05 usará para sus logros de rejuego.

**Tabla 11. Verificación de alcanzabilidad (episodio 2)**

| **Final** | **Por qué es alcanzable**                                                                                                                                          | **Por qué excluye a los otros**                                                                                                                                                        |
|-----------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Agridulce | Cuatro escenas humanas ofrecen +2 cada una: con tres se supera el umbral 5 con margen.                                                                             | Con vínculo_real ≥ 5 la ruta humana deja vínculo_sol por debajo de 8 salvo aceleración máxima; en ese caso la elección sigue siendo libre y excluyente en E2-10: desinstalar o firmar. |
| Negro     | La aceleración por soledad garantiza el umbral 8 con la ruta de aislamiento total; la oferta anticipada (E2-06) y la de plazo (E2-10) lo permiten en dos momentos. | Una vez aceptado, el punto de no retorno fija vínculo_sol en 10: no existe arista de desinstalación posterior; E2-10 solo confirma.                                                    |
| Trampa    | Disponible en todos los estados (degradar siempre; desinstalar sin 5 = recaída).                                                                                   | Cubre el resto del espacio de estados: toda ruta llega a un final.                                                                                                                     |

# **6. Árbol del episodio 3 — «Aval»**

## **6.1 Mecánicas del episodio**

El episodio 3 cobra en moneda de patrón. El escenario es el de la
estructura: Highland Park y el centro en 2032 —la librería de Gloria, la
fila Aval del supermercado y el edificio que motiva todo—. Los veinte
clics de E3-07 son la mecánica central y su aritmética es la tesis: cada
clic paga centésimas (aval_score +0,02) y suma media conformidad
(conformidad +0,5, invisible), pero el daño sobre Marta no se cobra en
el clic sino en el corte del día 7 —el sistema paga en unidades pequeñas
y cobra en bloque—. El corte del día 7 (E3-10) es el momento en que el
sistema consolida tres cosas: la caída scripted de Marta ya cobrada por
escenas (la notificación de E3-06, la cena de E3-08 y la mañana de E3-09
la traen de 4,4 a 3,4 en todas las rutas, como exige la estructura), la
bandera de asociación (si la cámara de Aval los registró juntos en
E3-05: −0,4 en el corte) y el patrón de conformidad (si ≥ 8: el ajuste
de red fija la nota de Marta en 3,1 y activa la cuarentena, sea cual sea
el historial previo: el patrón pesa más que el ledger). La cuarentena
solo se aplica en cortes: los valores intermedios por debajo de 3,2
emiten avisos (E3-06), no cierres, para no romper la escena del
préstamo. La vía sin víctima responde la fila 3 de la estructura: cuatro
fuentes de conformidad que no dañan a Marta (escuchar al asesor, la fila
correcta, el silencio cómplice, la mentira amable) más la reseña
sugerida de E3-03, cuya víctima no tiene nota que perder. El empujón y
la firma por estado cierran el sistema: con conformidad ≥ 8 el sistema
firma por ti (el empujón se aplica solo: aval 4,9); con conformidad en
la banda media —más de 3 y menos de 8, la banda que la biblia llama
«4–7»— el empujón es una oferta que puedes aceptar o declinar (y
declinar cobra: aval −0,2); con conformidad ≤ 3 no hay empujón ni firma
posible: la aplicación se deniega y la puerta que queda es la baja con
Gloria.

**Tabla 12. Mecánicas propias del episodio 3**

| **Mecánica**               | **Enunciado exacto**                                                                                                                                                                                                                                                               | **Justificación**                                                                                                                                                                                                                  |
|----------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Los veinte clics           | E3-07 ofrece 20 «oportunidades de crecimiento» a lo largo de tres días; el jugador acepta k clics (0–20): conformidad +0,5·k y aval_score +0,02·k.                                                                                                                                 | Con los 20 clics: aval 4,5 → 4,9 exacto y conformidad 10: la brecha canónica de 0,4 se cierra con la entrega completa (el asesor te enseña el mapa completo de tu sumisión).                                                       |
| El corte del día 7         | En E3-10 el sistema consolida: bandera de asociación (−0,4 a Marta si activa), ajuste de red (si conformidad ≥ 8: marta_score fijado en 3,1 y cuarentena) y cuarentena por corte (marta \< 3,2 al consolidar).                                                                     | Materializa «el sistema paga en una moneda y cobra en otra» (estructura, §6); garantiza la caída canónica de Marta a 3,1 en el negro.                                                                                              |
| Caída scripted de Marta    | Innegociable en todas las rutas: 4,4 → 3,4 por cortes intermedios (E3-06 −0,2, E3-08 −0,4, E3-09 −0,4).                                                                                                                                                                            | La estructura fija el evento («Marta cae a 3,4», E3-09) en todas las rutas: la caída la ejecuta el sistema, no el jugador; el jugador decide si la frena (préstamo) o la hunde.                                                    |
| Vía sin víctima            | Cuatro fuentes de conformidad sin daño a Marta: escuchar al asesor (E3-02), la fila correcta (E3-04), callar (E3-06) y mentir amable (E3-08); la reseña sugerida (E3-03) suma con víctima difusa.                                                                                  | Resuelve la fila 3 de la estructura: hace alcanzable el final trampa (conformidad 4–7 y marta_score ≥ 4,0) sin clics que la hundan.                                                                                                |
| Empujón y firma por estado | conformidad ≥ 8: el sistema firma por ti (aval → 4,9, sin opción). conformidad en la banda media (más de 3 y menos de 8; la biblia la llama «4–7»): el empujón es oferta (aval → 4,9 si se acepta; aval −0,2 si se declina). conformidad ≤ 3: no hay empujón; la firma se deniega. | Convierte la bifurcación en una evaluación de estado con agencia real solo en la banda media, que es donde vive la tentación trampa. Los pasos de medio punto (un clic = +0,5) hacen que 7,5 exista: la banda exacta evita huecos. |
| Cuarentena por corte       | La cuarentena de Marta se aplica solo en el corte del día 7 (o en el ajuste de red); los cortes intermedios emiten avisos.                                                                                                                                                         | Evita que la escena E3-09 (el préstamo) quiera romperse en rutas con Marta al borde; los avisos son la diegética del sistema.                                                                                                      |

## **6.2 Las aristas del episodio 3**

**Tabla 13. Aristas del episodio 3 (en orden de lectura)**

| **Escena** | **Opción**                                     | **Deltas**                             | **Condición y efecto real**                                                                                                                                              |
|------------|------------------------------------------------|----------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| E3-01      | Aplicar con Marta                              | aval_score 4,5 (valor de salida)       | La solicitud conjunta exige 4,9 y faltan 0,4: el sistema te enseña el mapa completo en el primer minuto, incluido el umbral de cuarentena 3,2 (cartel de la estructura). |
| E3-01      | Renunciar delante de ella                      | aval_score −0,1                        | Marta aplica sola: su nota no llega. Renunciar por bondad le cuesta a ella el apartamento; la semana sigue sin la solicitud y el asesor te llama igual (E3-02).          |
| E3-02      | Escuchar al asesor de Meridiano                | conformidad +1                         | «Tu perfil tiene oportunidades»: usted de interfaz, fórmulas de servicio. Primer punto de conformidad sin víctima.                                                       |
| E3-02      | Cerrar la llamada                              | —                                      | El asesor vuelve al día siguiente con el tono un grado más caliente. No cobrar no es neutral: el sistema ya sabe que contestas.                                          |
| E3-03      | Dejar la reseña favorable (defender a Gloria)  | aval_score −0,1                        | Aval marca tu perfil: asociación con comercio fuera de red. Gloria te entrega un libro «a cuenta de una conversación».                                                   |
| E3-03      | Publicar la reseña que la app sugiere          | conformidad +1; aval_score +0,05       | La reseña correcta reduce la visibilidad de la librería. Víctima difusa: Gloria no tiene nota que perder; el sistema paga igual.                                         |
| E3-03      | No reseñar                                     | —                                      | La librería sigue fuera de red y tú sigues limpio. La puerta de la librería te suena un poco más lejos.                                                                  |
| E3-04      | Cambiarte a la fila rápida                     | conformidad +1; aval_score +0,05       | La fila correcta: el lugar adecuado sin nadie a quien dañar. La lección número uno de Aval.                                                                              |
| E3-04      | Aguantar la fila larga                         | —                                      | Doce minutos; la app te ofrece «optimizar» tu próxima compra mientras esperas.                                                                                           |
| E3-04      | Dejarle pasar a quien tiene menos nota         | aval_score −0,05                       | La bondad visible cuesta centésimas: el sistema la lee como asociación. Nadie en la fila dice nada; el sistema, sí.                                                      |
| E3-05      | Invitarla a entrar contigo                     | bandera de asociación activa           | La cámara de Aval los registra juntos; el coste se cobra en el corte del día 7 (−0,4 a Marta). Dentro, ella te enseña el libro que te presta.                            |
| E3-05      | Pedirle que espere afuera                      | —                                      | La vía protegida (estructura, fila 10): nadie los registra juntos. La fila la ordena sola y tú entras con tu nota limpia y algo pesado.                                  |
| E3-06      | Preguntarle a Marta por el aviso               | —                                      | «Tu contacto Marta ha cambiado» (−0,2 scripted). Preguntarle es lo humano: no suma ni cobra; su respuesta abre la cena del día 5 con otra temperatura.                   |
| E3-06      | Callar                                         | conformidad +1                         | El silencio cómplice es la primera moneda que el sistema acepta sin recibo. El aviso queda leído y no respondido.                                                        |
| E3-07      | Aceptar k clics a lo largo de tres días (0–20) | conformidad +0,5·k; aval_score +0,02·k | Cada clic es una sugerencia aceptada: encuestas sobre vecinos, confirmación de desconocidos, preferencias «optimizadas». El patrón se consolida en el corte.             |
| E3-08      | Contarle lo que sospechas                      | —                                      | La cena se enfría y su nota cae −0,4 en la mesa (scripted: 4,2 → 3,8). La verdad no tiene delta; tiene consecuencias.                                                    |
| E3-08      | Mentir («todo va bien»)                        | conformidad +1                         | El sistema premia la superficie amable. La cena termina caliente y falsa.                                                                                                |
| E3-09      | Prestarle el dinero de la fianza               | aval_score −0,1; marta_score +0,6      | La transferencia a una cuenta en riesgo se cobra en tu nota. Su estabilidad sube: 3,4 → 4,0 (vía protegida) o 3,6 (con bandera de asociación).                           |
| E3-09      | Inventar una excusa                            | conformidad +1; marta_score −0,2       | La excusa perfecta. Su nota queda en 3,2 (exactamente al borde) o 2,8 (con bandera): el aviso de cuarentena se te pega a la pantalla.                                    |
| E3-10      | Sin aristas libres: la firma evalúa el estado  | según las tres puertas de §6.3         | El asesor ofrece el «último empujón»; el corte del día 7 consolida bandera, patrón y ajuste de red. La firma ya no es una decisión: es un veredicto con una opción.      |

## **6.3 Las tres puertas de la firma**

Las puertas se evalúan en E3-10 por estado, en este orden: primero el
patrón (conformidad ≥ 8 = negro, sin opción), después la banda media
(conformidad entre 3 y 8 = empujón ofrecido, aceptación o multa), y por
último la banda limpia (conformidad ≤ 3 = denegación y baja). La
aritmética de cada puerta es verificable con la tabla de §6.4. Dos notas
de ajuste fino: la condición canónica de la trampa (marta_score ≥ 4,0,
biblia tabla 15) define la vía plena y exige exactamente dos cosas
—préstamo en E3-09 y vía protegida en E3-05—; si firmas con Marta entre
3,2 y 3,9, el epílogo es la variante «a medias» de la misma rama (las
cenas en silencio que la biblia ya describe), que el documento 05
registrará como matiz del mismo final.

**Tabla 14. Puertas del episodio 3**

| **Final**                               | **Condición exacta**                                                                                                                                                                                                                              | **Ruta mínima y efecto**                                                                                                                                                                                                                                                                                 |
|-----------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| «Fuera de red» (agridulce) · rama E3-11 | Declinas la firma y te das de baja con Gloria en E3-10. Estado limpio (biblia): conformidad ≤ 3 y aval_score ≤ 4,6 (el sistema no te multa). Estado con deuda: conformidad en la banda media declinando el empujón: aval −0,2 y el mismo epílogo. | Ruta limpia mínima: cerrar la llamada (0), no reseñar, aguantar fila, proteger a Marta en E3-05, preguntarle, cero clics, contar la verdad, prestarle (aval 4,4; marta 4,0): la aplicación se deniega por 0,5 y la vida fuera de red empieza con una deuda y una librería. Marta no te sigue (canónico). |
| «El apartamento» (trampa) · rama E3-12  | Aceptas el empujón (aval → 4,9) con conformidad en la banda media (más de 3 y menos de 8) y firmas. Vía plena: marta_score ≥ 4,0 (préstamo + vía protegida). Variante «a medias»: marta 3,2–3,9.                                                  | Ruta plena sin una sola víctima: escuchar, reseña sugerida, fila correcta, callar, mentir (conformidad 5), cero clics, préstamo (aval −0,1), vía protegida: marta 4,0 exacto, aval 4,5 → empujón → 4,9.                                                                                                  |
| «4,9» (negro) · rama E3-13              | Conformidad ≥ 8 al llegar al corte del día 7 (≥ 16 clics, o 15 clics más un punto sin víctima). El sistema firma por ti: aval 4,9, ajuste de red: marta 3,1 y cuarentena.                                                                         | Ruta orgánica pura: los 20 clics (conformidad 10, aval 4,9 sin empujón). El préstamo no importa: el ajuste de red borra el ledger. La caída de Marta no fue una decisión tuya: fue veinte.                                                                                                               |

## **6.4 Verificación aritmética del episodio 3**

La tabla siguiente descompone las rutas de referencia en sus componentes
exactos para que cualquier revisión pueda recomputarlas sin abrir el
juego. Los valores de aval_score y marta_score se muestran con un
decimal, como los muestra el sistema en pantalla. Conformidad es
invisible: el jugador la descubre por el tono del asesor y por lo que el
sistema le ofrece en E3-10, que es exactamente la información que un
sistema así daría a un cliente.

**Tabla 15. Rutas de referencia (episodio 3)**

| **Ruta**                                          | **aval_score al corte**                                    | **conformidad**   | **marta_score al corte**                    | **Puerta resultante**                                                                                     |
|---------------------------------------------------|------------------------------------------------------------|-------------------|---------------------------------------------|-----------------------------------------------------------------------------------------------------------|
| Entrega total (20 clics, nada más)                | 4,5 + 0,40 = 4,9                                           | 10,0              | 3,1 (ajuste de red)                         | Negro «4,9»: firma automática, cuarentena de Marta.                                                       |
| Negro mixto (15 clics + escuchar)                 | 4,5 + 0,30 = 4,8 → empujón 4,9                             | 7,5 + 1 = 8,5     | 3,1 (ajuste de red)                         | Negro «4,9»: el patrón se consolida aunque falten cinco clics.                                            |
| Trampa plena sin víctima                          | 4,5 + 0,05 + 0,05 − 0,1 (préstamo) = 4,5 → empujón 4,9     | 5,0               | 4,0 (préstamo, vía protegida)               | Trampa «El apartamento»: firmas con su nota intacta. El apartamento es precioso y las cenas, silenciosas. |
| Trampa «a medias»                                 | 4,5 + 0,28 = 4,78 → empujón 4,9                            | 7,0               | 3,6 (préstamo con bandera)                  | Trampa variante: firmas; las cenas en silencio.                                                           |
| Salida con deuda (declina el empujón)             | 4,8 − 0,2 = 4,6                                            | 7,5 (banda media) | 4,0 o 3,6                                   | Agridulce «Fuera de red»: el sistema te multa por salir tarde.                                            |
| Salida limpia                                     | 4,5 − 0,05 − 0,1 = 4,35                                    | 0,0–3,0           | 4,0 (con préstamo) o 3,2 / 2,8 (con excusa) | Agridulce «Fuera de red»: denegación, baja con Gloria.                                                    |
| Excusa + bandera (arista peor de la banda limpia) | 4,5 − 0,1 (reseña defendida) − 0,05 (dejarle pasar) = 4,35 | ≤ 3,0             | 2,8 → cuarentena en el corte                | Agridulce, variante amarga: la libertad de Marta la cobra el sistema igual.                               |

# **7. La variable de temporada: conexiones_detectadas**

Las cinco señales de temporada de la biblia (su tabla 3) viven en
escenas que existen en todas las rutas, pero ninguna se entrega: el
jugador debe examinarlas, y examinarlas nunca cobra tiempo narrativo ni
mueve variables del episodio. La variable secreta conexiones_detectadas
(0–5) cuenta las señales examinadas y no se muestra en pantalla; el
documento 05 la convertirá en el logro «detective de la temporada» y en
el incentivo de rejuego de la temporada. La regla de registro es una:
una señal se cuenta cuando el jugador la toca, la lee o la deja más de
tres segundos en pantalla; las notificaciones y la prisa del reloj
entrenan al jugador a ignorar fondos, que es exactamente la conducta que
la antología castiga con premios.

**Tabla 16. Las cinco señales: ubicación exacta en el árbol**

| **N.º** | **Qué se ve (texto aprobado de la biblia)**                                                                          | **Escena que la aloja**                       | **Vínculo** | **Condición de registro**                                                               |
|---------|----------------------------------------------------------------------------------------------------------------------|-----------------------------------------------|-------------|-----------------------------------------------------------------------------------------|
| 1       | Titular de Noticias 7 en el televisor de la sala: «El condado estudia un programa piloto de aval ciudadano».         | E1-01 (innegociable)                          | E1 → E3     | Tocar el titular o verlo más de tres segundos.                                          |
| 2       | Anuncio de Candela en la pantalla de inicio de Ayer: «Compañía real. Sentimiento real.»                              | E1-02 (innegociable)                          | E1 → E2     | Mantener el anuncio en pantalla sin cerrarlo.                                           |
| 3       | Cartel de Meridiano en el autobús frente a la lavandería: «Tu nota abre puertas».                                    | E2-03 (siempre) y E2-07 (segunda oportunidad) | E2 → E3     | Mirar el cartel cuando el autobús pasa; el reparto de la lavandería lo cruza dos veces. |
| 4       | Noticia de fondo en Noticias 7: «Kairós Labs, demandada por una veintena de usuarios: borró más de lo que prometía». | E2-07 (la televisión de la lavandería)        | E2 → E1     | Ver la noticia de fondo durante la charla real; se oye, no se anuncia.                  |
| 5       | Logotipo descolorido de Ayer en un listado de «servicios descontinuados» de un anuncio corporativo del centro.       | E3-01 (el anuncio corporativo del centro)     | E3 → E1     | Leer el listado en el anuncio corporativo del centro; verlo más de tres segundos.       |

Coherencia direccional: el orden interno 1 → 2 → 3 convierte las señales
1, 2 y 3 en semillas (anuncian los episodios futuros) y las señales 4 y
5 en tributos (rinden cuenta de lo vivido), exactamente como fija la
estructura en su orden de lectura. En rejuego, cualquier orden sigue
contando las cinco, pero el documento 05 distinguirá las partidas que
las vieron en orden interno de las que las vieron fuera de orden: la
variable es una; el logro puede leerla.

# **8. Decisiones de diseño, contradicciones y vacíos**

## **8.1 Decisiones de diseño del árbol**

**Tabla 17. Decisiones de diseño del árbol y su justificación**

| **N.º** | **Cuestión**                                                              | **Decisión**                                                                                                                                                                       | **Justificación, alternativa y riesgo**                                                                                                                                                                                                                                                                                                                                                                          |
|---------|---------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 1       | Valores de salida no fijados por la biblia                                | soledad 8; confianza_elena 0; vínculo_sol 0; vínculo_real 0; marta_score 4,4; aval_score 4,5 (biblia); conformidad 0 (biblia).                                                     | La soledad 8 hace real la premisa del episodio 2 (la traducción a las 3:00) y activa la aceleración. La confianza 0 es la herida canónica (cinco años de silencio). marta_score 4,4 es el único valor que hace consistentes las tres exigencias canónicas: 4,0 en la firma protegida, 3,4 en E3-09 y 3,1 en el negro. Alternativa descartada: 4,5 (hacía la trampa gratuita).                                    |
| 2       | La trampa como estado (deuda de la estructura, su tabla de finales de E1) | La trampa se evalúa por estado de variables y banderas al llegar al corte; sus entradas están enumeradas en las puertas de cada episodio.                                          | Nadie elige la deriva; se llega. Alternativa descartada: una opción «conservar» explícita en el menú, que habría convertido el horror más verdadero de la temporada en un botón. Riesgo: el jugador puede no entender que perdió — se mitiga mostrando el estado al llegar al corte.                                                                                                                             |
| 3       | El maratón de sesiones (E1-06 repetible ×3)                               | La sesión extra es una arista repetible; cada repetición cobra nostalgia +2 y recuerdos_perdidos +2.                                                                               | Sin el maratón, el umbral del negro (recuerdos_perdidos ≥ 12) es inalcanzable con los deltas crudos (máximo 6; §8.2, fila 3). Con el maratón, el negro exige la entrega total de una noche completa, que es su tesis. Riesgo bajo: es una repetición con variación de texto, no contenido nuevo.                                                                                                                 |
| 4       | El drenaje de los márgenes (+1 por noche)                                 | recuerdos_perdidos sube +1 por noche con la app instalada, sin intervención.                                                                                                       | Convierte en mecánica la frase de la estructura («la semana real se borra en los márgenes»); garantiza que hasta la ruta rendida tenga huecos que pagar. Alternativa descartada: cobrar por escena, que castigaría la lectura atenta.                                                                                                                                                                            |
| 5       | Aceleración por soledad (+1 si soledad ≥ 6)                               | Solo los deltas positivos de vínculo_sol reciben +1; vínculo_real nunca.                                                                                                           | La biblia declara el efecto («soledad acelera el crecimiento de vínculo_sol», su tabla 16); este documento lo cuantifica. Con salida 8, hace el umbral 8 alcanzable dentro del plazo sin cocina de números. Alternativa descartada: acelerar también el vínculo real, que borraría la asimetría tesis del episodio.                                                                                              |
| 6       | El patrón, no el clic (E3)                                                | Los clics pagan centésimas al instante; el daño a Marta se consolida en el corte del día 7 (ajuste de red si conformidad ≥ 8).                                                     | Resuelve la contradicción aritmética heredada: si cada clic hunde a Marta, el final trampa con marta_score ≥ 4,0 era imposible (fila 3 de la estructura). Con el corte, la caída canónica 3,4 → 3,1 queda garantizada en el negro y la vía sin víctima hace alcanzable la trampa. Alternativa descartada: recalcular la caída de Marta (la segunda opción de la fila 3), que rompía el evento scripted de E3-09. |
| 7       | La vía sin víctima                                                        | Cuatro fuentes de conformidad sin daño a Marta (E3-02, E3-04, E3-06, E3-08) más la reseña sugerida (E3-03).                                                                        | Cumple la resolución asignada de la fila 3 de la estructura («fijar vías de puntos conformes sin víctima»). La banda media se alcanza sin un solo clic: la trampa puede firmarse sin haber aplaudido nunca. Riesgo: la banda sin víctima también alimenta el negro mixto (15 clics + 1 punto), que es correcto: la distopía no pregunta por qué conformas.                                                       |
| 8       | El empujón y la firma por estado                                          | conformidad ≥ 8: el sistema firma solo. Banda media (más de 3 y menos de 8): empujón ofrecido (aceptar → 4,9; declinar → multa −0,2 y salida por la baja). ≤ 3: denegación y baja. | La firma por estado es el golpe más oscuro posible sin traicionar la agencia: en el negro ya no hay decisión que tomar, que es el punto. La multa del rechazo garantiza que salir tarde también cobra. Alternativa descartada: un cuarto final para el «rechazo en la banda media», prohibido por la biblia (tres finales por episodio).                                                                         |
| 9       | La cuarentena solo en cortes                                              | Los valores intermedios de Marta por debajo de 3,2 emiten avisos; la cuarentena se aplica en el corte del día 7.                                                                   | Protege la escena E3-09 (el préstamo) en las rutas donde Marta roza el borde antes de tiempo, sin tocar el umbral canónico (\< 3,2). Los avisos son diegéticos y alimentan el tono, no el sistema.                                                                                                                                                                                                               |
| 10      | Señales opcionales sin coste                                              | Las cinco señales requieren examen voluntario; examinarlas no cobra tiempo ni mueve variables de episodio.                                                                         | El documento 05 necesita un incentivo de rejuego que no distorsione el árbol: una variable secreta que se llena con atención, no con sacrificio. Riesgo bajo: es una capa de meta-juego, no contenido.                                                                                                                                                                                                           |
| 11      | La aceptación anticipada de «Vínculo total» (E2-06)                       | Ofrecida solo si vínculo_sol ≥ 8; punto de no retorno (vínculo_sol fijado en 10); E2-07 a E2-09 se juegan dentro del régimen.                                                      | Cumple «alcanzable ya en E2-06» (estructura) y convierte el negro en una elección temprana posible, más oscura que una caída tardía. Las escenas restantes se conservan porque miden lo que pierdes, no lo que eliges.                                                                                                                                                                                           |
| 12      | La ventana de borrado (deuda de la estructura, su fila 12)                | Ayer es borrable solo entre E1-06 y el cierre de E1-09.                                                                                                                            | Formaliza la interpretación operativa aprobada en la estructura; conserva la intención de la biblia («borras la app antes del jueves») y la vuelve jugable. Riesgo: ninguno — la ventana está señalizada en la interfaz (la app misma dice cuándo puede borrarse: diegético).                                                                                                                                    |

## **8.2 Contradicciones y vacíos detectados y resueltos**

**Tabla 18. Registro de auditoría del documento 03**

| **N.º** | **Tipo**                                              | **Qué se detectó y cómo se resolvió**                                                                                                                                                                                                                                                                            | **Origen**                    |
|---------|-------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------|
| 1       | Deuda heredada                                        | Fila 3 de la estructura (vías de conformidad sin víctima): resuelta con cuatro fuentes sin víctima más la reseña sugerida (§6.1 y §8.1, fila 7).                                                                                                                                                                 | Estructura v1.2, §8 fila 3    |
| 2       | Deuda heredada                                        | Fila 12 de la estructura (ventana de borrado de Ayer): formalizada como E1-06 → cierre de E1-09 (§4.1).                                                                                                                                                                                                          | Estructura v1.2, §8 fila 12   |
| 3       | Contradicción aritmética detectada por este documento | Con los deltas crudos de la estructura, el umbral del negro de E1 (recuerdos_perdidos ≥ 12) era inalcanzable: máximo 6 (E1-02 +1, E1-05 +3, E1-06 +2). Resuelta con el maratón de sesiones (repetible ×3) y el drenaje nocturno: máximo alcanzable 12 exactos.                                                   | Auditoría del doc. 03         |
| 4       | Tensión canónica resuelta                             | La caída scripted de Marta a 3,4 (E3-09, todas las rutas) parecía incompatible con la condición trampa (marta_score ≥ 4,0 al firmar). Resuelta: el préstamo de la fianza suma +0,6 (3,4 → 4,0 exactos) y la vía protegida evita la bandera de asociación. La trampa plena exige exactamente esas dos decisiones. | Auditoría del doc. 03         |
| 5       | Vacío cerrado                                         | marta_score no tenía valor de salida en biblia ni estructura. Fijado en 4,4 con prueba aritmética de las tres exigencias canónicas (§8.1, fila 1).                                                                                                                                                               | Vacío estructural             |
| 6       | Vacío cerrado                                         | La estructura no declaraba delta de recuerdos_perdidos en E1-06 pese a que su texto («la semana real se borra en los márgenes») cobra en esa moneda. Añadido +2 por sesión extra y +1 por noche de drenaje, con justificación.                                                                                   | Vacío de la estructura v1.2   |
| 7       | Vacío cerrado                                         | La biblia declaró la aceleración de la soledad como efecto sin cuantificar. Cuantificada (+1 por delta positivo si soledad ≥ 6) en §5.1.                                                                                                                                                                         | Biblia v1.1, tabla 16         |
| 8       | Cuatro estado evitado                                 | Rechazar el empujón en la banda media (conformidad 4–7) sin darse de baja habría creado un cuarto estado sin final. Resuelto con la multa del rechazo (aval −0,2) y la salida obligatoria por la baja: siempre termina en uno de los tres finales.                                                               | Auditoría del doc. 03         |
| 9       | Caso borde verificado                                 | Excusa en E3-09 con bandera de asociación activa deja a Marta en 2,8 antes del corte: sin cuarentena intermedia (avisos solo); en el corte entra en cuarentena aunque el jugador apenas haya conformado. Resuelto como variante amarga del agridulce, coherente con «Marta no te sigue» (biblia, tabla 15).      | Auditoría del doc. 03         |
| 10      | Caso borde verificado                                 | Desinstalar Ayer con el umbral del negro cumplido (confianza imposible, máx. 5): cae al estado de deriva con la variante de recaída, no al agridulce. La agencia se conserva; la puerta agridulce exige el trabajo completo por Elena.                                                                           | Auditoría del doc. 03         |
| 11      | Consistencia de señales                               | Las cinco señales viven en escenas presentes en todas las rutas (E1-01, E1-02, E2-03/07, E3-01): ninguna ruta puede tener menos de cinco oportunidades; el registro depende solo de la atención.                                                                                                                 | Biblia v1.1, tabla 3          |
| 12      | Coherencia de finales                                 | Los nueve finales conservan nombre, rama y condición canónica de la biblia (tablas 9, 12 y 15); las únicas extensiones son las variantes documentadas (recaída, «a medias», variante amarga), que comparten rama con su final base.                                                                              | Biblia v1.1 y estructura v1.2 |

# **9. Coherencia con los Documentos 04–05 y puerta de aprobación**

Este documento no sustituye ni a la biblia ni a la estructura: es el
contrato de reglas entre ambos y los documentos finales. Cada arista de
este árbol señala a una escena de la estructura (E1-01 a E3-13) y cada
condición señala a una variable o umbral de la biblia; cualquier cambio
futuro en este árbol obliga a actualizar las dos referencias a la vez.
La tabla siguiente fija el intercambio exacto con los documentos
restantes del proyecto.

**Tabla 19. Mapa de coherencia con los documentos 04–05**

| **Documento**            | **Qué consume de este árbol**                                                                                                                                                                                                    | **Qué debe devolver al proyecto**                                                                                                                                                                               |
|--------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 04 — Comprensión lectora | Las 38 escenas con sus aristas y deltas (tablas 5, 9 y 13): cada pregunta evaluará la escena y su consecuencia real; los «efectos reales» de las aristas son el material de las preguntas de inferencia.                         | Una pregunta por escena con alternativas, respuesta correcta, fragmento justificativo y la consecuencia narrada; niveles B1–B2 (MCER); respeto del contrato lingüístico (ustedes; usted en interfaces de Aval). |
| 05 — Finales y logros    | Las nueve puertas con sus condiciones exactas (tablas 6, 10 y 14), las variantes documentadas (recaída, «a medias», variante amarga), las reglas del corte y la variable conexiones_detectadas con sus cinco señales (tabla 16). | El catálogo cerrado de finales con sus condiciones, la puntuación de decisiones (a partir de los deltas), los logros con requisitos (incluido «detective de la temporada») y los coleccionables de rejuego.     |

Puerta de aprobación. Este documento queda a la espera de tu visto
bueno. Con el árbol cerrado, el documento 04 escribirá las preguntas de
comprensión lectora sobre las 38 escenas y sus consecuencias reales, y
el documento 05 cerrará el catálogo de finales y logros. Los cambios en
los umbrales o deltas de este árbol cuestan coherencia en los dos
documentos siguientes; los cambios de contenido narrativo (escenas,
textos) todavía cuestan poco. Si el árbol está bien, lo que sigue es
escritura.
