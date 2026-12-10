# GDD Requirement Traceability Matrix

Fuentes del profesor — GDD v1.7.0, Lesson 01 v2.0.1 y Capstone Instructions v1.2.3.

`PARTIAL` indica que se verificó el alcance de las lecciones documentadas y queda cobertura del requisito completo del GDD. Las filas vacías corresponden a requisitos sin evaluación en las lecciones documentadas.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | L01 — `Room.Connect`, `RoomTests` y `RoomConnectionTests` aprobadas. M3 recorrió ambas conexiones en los dos sentidos. L02 — `Room.Connect` y pruebas heredadas de topología y conexiones. S1–S3 recorrieron las tres salas. | Tres salas conectadas. |
| AGB-FR-002 | PARTIAL | L01 — `Program.ShowRoom`. M1–M3 mostraron las descripciones al entrar y M9 volvió a mostrar Archive con `LOOK`. L02 — `ShowRoom` incluyó los objetos visibles en Entrance, Gallery y Archive en S1–S3. Queda la visibilidad en oscuridad. L03 — `ShowRoom` conservó la vista en Gallery y ocultó descripción, salidas y objetos en Archive (D1, inspección directa). Queda la iluminación activa. | Descripciones y salidas verificadas. Quedan los contenidos visibles del GDD. |
| AGB-FR-003 | PARTIAL | L01 — `Program.Main`, `Player.TryMove` y `PlayerTests` aprobadas. M3 completó el recorrido de ida y vuelta. L02 — `TryMove` y `GO` pasaron la regresión heredada. S3 navegó de Archive a Gallery y de vuelta. L03 — `TryMove` registró la dirección recíproca en cada movimiento exitoso (E2); D1 verificó el regreso. Quedan las puertas cerradas. | Movimiento por salidas verificadas. Queda el bloqueo por puertas cerradas. |
| AGB-FR-004 | PARTIAL | L01 — `Player.TryMove` y `PlayerTests` aprobadas. M4 y M5 mostraron el rechazo y conservaron Entrance. L02 — `PlayerTests` verificó salidas ausentes y direcciones rechazadas. S4 y la regresión manual confirmaron que el jugador permanece en Entrance. L03 — Las pruebas de estado y E2 verificaron que el fallo preserva ubicación y retorno. D2 verificó la precedencia del Grue y la regresión iluminada mostró errores normales. Quedan los demás bloqueos. | Verificadas la salida ausente y la dirección desconocida. Quedan los demás bloqueos del GDD. |
| AGB-FR-005 | PARTIAL | L03 — `Room.IsLit` y `ShowRoom`. D1 ocultó el contenido original. La inspección directa de `ShowRoom` comprobó que el token y el enlace se preservan. Queda la iluminación con lámpara. |  |
| AGB-FR-006 | PARTIAL | L03 — `ReturnDirection`, la fase de peligro, `GrueCommandTests` y D1–D6 verificaron el peligro por intento, el orden de las fases y las excepciones en oscuridad. Quedan las reglas de lámpara y pérdida de luz. |  |
| AGB-FR-007 |  |  |  |
| AGB-FR-008 | VERIFIED | L02 — `Room.Items`, `PlaceItem` y `ShowRoom`. `ItemTests` verificó varias referencias y el rechazo de duplicados. S1 mostró cero objetos en Entrance y dos en Gallery. |  |
| AGB-FR-009 | VERIFIED | L02 — `Player.TryTake` y `TAKE`. `TakeTests` verificó transferencias y rechazos. S2 retiró los objetos de sus salas de origen. |  |
| AGB-FR-010 | VERIFIED | L02 — `Player.Inventory` y `ShowInventory`. `TakeTests` verificó varias referencias. S1 mostró inventario vacío y S2 mostró los objetos en orden de recogida. |  |
| AGB-FR-011 | VERIFIED | L02 — `Player.TryDrop`, `Room.PlaceItem` y `DROP`. `TakeTests` y S3 verificaron que Old Coin quedó en la sala actual y pudo recogerse de nuevo. |  |
| AGB-FR-012 |  |  |  |
| AGB-FR-013 |  |  |  |
| AGB-FR-014 |  |  |  |
| AGB-FR-015 |  |  |  |
| AGB-FR-016 |  |  |  |
| AGB-FR-017 |  |  |  |
| AGB-FR-018 |  |  |  |
| AGB-FR-019 |  |  |  |
| AGB-FR-020 |  |  |  |
| AGB-FR-021 |  |  |  |
| AGB-FR-022 |  |  |  |
| AGB-FR-023 |  |  |  |
| AGB-FR-024 | PARTIAL | L03 — `GrueCommandTests` y D2–D4 verificaron que la derrota termina la sesión antes de ejecutar el comando. Quedan el estado de salud general y las otras causas de derrota. |  |
| AGB-FR-025 | VERIFIED | L03 — `QUIT` cerró voluntariamente desde Archive en D6. EOF siguió la misma ruta. |  |
| AGB-RULE-001 | PARTIAL | L02 — La colocación inicial y las pruebas de pertenencia verificaron una ubicación por objeto de muestra. El diseño inicial sigue a cargo del autor del mapa, sin una comprobación global entre salas. |  |
| AGB-RULE-002 | VERIFIED | L02 — `TryTake` y `TryDrop`. `TakeTests` verificó ausencia en origen e identidad en destino, y S2–S3 mostraron ambos sentidos de la transferencia. |  |
| AGB-RULE-003 | PARTIAL | L01 — `Player.CurrentRoom`, `RoomTests` y `PlayerTests` aprobadas. M3 y M9 confirmaron la persistencia de las conexiones y de la ubicación. L02 — `TakeTests` y S3 verificaron que Old Coin conservó su ubicación después de salir de Archive y regresar. | Evidencia del estado de Lesson 01. |
| AGB-RULE-004 |  |  |  |
| AGB-RULE-005 |  |  |  |
| AGB-NFR-001 | VERIFIED | L01 — `Program.Main`. M1–M9 se ejecutaron por la consola de texto. L02 — La interfaz de consola permitió usar todas las funciones de Lesson 02 en S1–S5. | Interfaz de texto verificada para Lesson 01. |
| AGB-NFR-002 | PARTIAL | L01 — `Program.Main`, `Player.TryMove`. M1–M9 mostraron las respuestas esperadas. L02 — S2–S5 mostraron mensajes de recogida y depósito, y avisos de objetos ausentes y sintaxis inválida. | Respuestas verificadas para los comandos de Lesson 01. |
| AGB-NFR-003 | PARTIAL | L01 — `Program.NormalizeInput`, `InputTests` aprobadas. M1–M2 y M4–M8 terminaron normalmente. L02 — `InputTests` heredadas y S4–S5 verificaron entradas inválidas y nombres de varias palabras sin distinción de mayúsculas. EOF después de moverse y EOF inmediato cerraron normalmente. | Verificados espacios, mayúsculas, comandos inválidos y fin de entrada para Lesson 01. |
| AGB-NFR-004 |  |  |  |
| AGB-NFR-005 |  |  |  |
| AGB-NFR-006 | VERIFIED | L03 — `DescribeGrueEncounter` dio respuestas distintas a GO, TAKE, DROP, LOOK e INVENTORY en D2–D4. Los mensajes no mostraron el contenido oculto ni anunciaron un traslado completado. |  |

## Evidencia de Lesson 01

- `dotnet build` completó con 0 advertencias y 0 errores.
- `dotnet test` ejecutó 21 casos de xUnit. Los 21 pasaron, con 0 fallos y 0 omitidos.
- Los escenarios de consola se ejecutaron desde la raíz con `dotnet run --no-build --project src/AdventureGame`, con entrada redirigida. Para las dos variantes de EOF se usaron los comandos de la lección en CMD. Todas las ejecuciones terminaron con código 0.

| Caso | Entrada | Resultado observado |
|---|---|---|
| M1 — Mayúsculas y minúsculas | `go east` | Llegó a Gallery y mostró su descripción. |
| M2 — Espacios | `   GO   EAST   ` | Llegó a Gallery y mostró su descripción. |
| M3 — Todas las conexiones | `GO EAST`, `GO NORTH`, `GO SOUTH`, `GO WEST` | Mostró las descripciones de Entrance, Gallery, Archive, Gallery y Entrance en ese orden. |
| M4 — Salida inexistente | `GO NORTH`, `LOOK` | Mostró `There is no exit NORTH from Entrance.` y `LOOK` volvió a mostrar Entrance. |
| M5 — Dirección desconocida | `GO UP`, `LOOK` | Mostró `Unknown direction UP.` seguido de las direcciones admitidas. `LOOK` volvió a mostrar Entrance. |
| M6 — Gramática | Línea vacía, `GO`, `GO NORTH NOW`, `LOOK NOW`, `JUMP`, `QUIT NOW`, `LOOK` | Mostró el aviso correspondiente a cada entrada inválida. El último `LOOK` confirmó Entrance. |
| M7 — Salida voluntaria | `QUIT` seguido de `GO EAST` en la entrada | Mostró `You leave the dungeon.` una vez y terminó la sesión antes de procesar el movimiento. |
| M8 — Fin de entrada (EOF) | `echo GO EAST \| dotnet run --project src/AdventureGame` y `dotnet run --project src/AdventureGame < NUL` | En la primera ejecución se movió a Gallery antes de salir. En la segunda salió desde Entrance al iniciar. Cada ejecución imprimió la despedida una vez. |
| M9 — Inspección tras moverse | `GO EAST`, `GO NORTH`, `LOOK` | Mostró la descripción y las salidas de Archive al llegar y volvió a mostrarlas al inspeccionar. |

## Evidencia de Lesson 02

Fuente del profesor — Lesson 02 v3.1.3, revisión 2026.12.03.1.

- En `main` al inicio, `dotnet test` aprobó 21 casos heredados.
- En `lesson-02`, `dotnet build` terminó con 0 errores y 0 advertencias. `dotnet test` aprobó 32 casos (21 heredados y 11 nuevos), con 0 fallos y 0 omitidos.

### Confirm the completed inventory model

Se ejecutó la ruta del profesor con `LOOK` e `INVENTORY` para observar los cambios. Las visitas a Gallery y Archive confirmaron la colocación de inicio.

| Paso | Gallery | Archive | Inventario |
|---|---|---|---|
| Inicio | Old Coin, Copper Ring | Brass Token | Vacío |
| `GO EAST`, `TAKE Old Coin` | Copper Ring | Brass Token | Old Coin |
| `GO NORTH`, `TAKE Brass Token` | Copper Ring | Vacío | Old Coin, Brass Token |
| `DROP Old Coin` | Copper Ring | Old Coin | Brass Token |
| `GO SOUTH`, `GO NORTH` | Copper Ring | Old Coin | Brass Token |
| `TAKE Old Coin` | Copper Ring | Vacío | Brass Token, Old Coin |

### Escenarios manuales

| Caso | Resultado observado |
|---|---|
| S1 — Inventario vacío y contenidos visibles | `INVENTORY` mostró `Inventory: (empty)`. Entrance mostró `Items: (none)` y Gallery mostró Old Coin y Copper Ring. |
| S2 — Varios objetos en inventario | Gallery quedó con Copper Ring. Archive quedó vacío tras tomar Brass Token. El inventario mostró Old Coin y Brass Token, con sus descripciones, en ese orden. |
| S3 — Soltar, viajar y volver a tomar | Old Coin apareció en Archive tras soltarlo y seguía allí al regresar. Al recogerlo de nuevo, Archive quedó vacío y el inventario mostró Brass Token seguido de Old Coin. |
| S4 — Solicitudes rechazadas | `TAKE Old Coin` y `DROP Old Coin` avisaron que el objeto no estaba disponible. `TAKE` y `DROP` solos pidieron un nombre. `INVENTORY NOW` y `LOOK NOW` rechazaron el argumento. `GO UP` fue rechazado y `LOOK` confirmó que el jugador seguía en Entrance, sin objetos y con el inventario vacío al consultar. |
| S5 — Nombres de varias palabras y mayúsculas mixtas | `go east`, `take old coin`, `inventory`, `drop OLD coin`, `look`. El inventario mostró Old Coin tras tomarlo y Gallery terminó con Copper Ring y Old Coin. |

La regresión adicional confirmó el aviso para una línea vacía y para una salida inexistente. `QUIT`, EOF tras moverse y EOF sin comandos cerraron la sesión con `You leave the dungeon.`

### Diagnose an inconsistent item transfer

| Cambio temporal aislado | Predicción y resultado observado | Por qué consultar un solo lado oculta el error |
|---|---|---|
| Comentar `_inventory.Add(item)` | Se esperaba perder Old Coin. `TAKE` informó éxito, Gallery quedó con Copper Ring y el inventario quedó vacío. Fallaron las 5 pruebas de `TakeTests`. | La ausencia en Gallery es correcta para una recogida. Hay que comprobar que el inventario recibió la referencia. |
| Comentar `CurrentRoom.RemoveItem(item)` | Se esperaba que la misma referencia quedara en ambos lados. `TAKE` informó éxito, Gallery conservó Old Coin y Copper Ring, y el inventario también mostró Old Coin. Fallaron las 5 pruebas de `TakeTests`. | La presencia en inventario es correcta para una recogida. Hay que comprobar que la referencia salió de Gallery. |

Las dos variantes incumplen la regla de una ubicación por objeto. Se restauró `Player.cs` byte por byte después de cada variante. Con ambas líneas activas, las 32 pruebas volvieron a pasar.

### Checkpoint de Lesson 02

- Las tres salas y sus enlaces recíprocos siguen disponibles. Se verificaron los comandos heredados y EOF.
- `Item` conserva identidad propia. Las colecciones de Room y Player exponen vistas de solo lectura.
- Room coloca, busca y retira referencias existentes. Se verificó el rechazo de colocar dos veces la misma referencia en una sala.
- `TAKE`, `DROP` e `INVENTORY` admiten varios objetos y los rechazos dejan el estado intacto.
- Las pruebas verificaron identidad, límites de las colecciones, transferencias y persistencia. El recorrido de consola confirmó que un objeto soltado puede volver a recogerse tras salir de la sala y regresar.

## Evidencia de Lesson 03

Fuente del profesor — Lesson 03 v4.4.2, revisión 2026.11.30.1. La tabla incluye los siete ID individuales de la sección de trazabilidad y AGB-FR-025, que aparece en los requisitos y escenarios de la lección.

En `main` se aprobaron los 32 casos heredados. En `lesson-03`, `dotnet build` terminó con 0 errores y 0 advertencias, y `dotnet test` aprobó 35 casos, con 0 fallos y 0 omitidos.

### Escenarios manuales

| Caso | Entradas y resultado observado |
|---|---|
| D1 — Entrada y retirada | `GO EAST`, `GO NORTH`, `GO SOUTH`, `LOOK`. Al entrar en Archive apareció el aviso de oscuridad, sin descripción, salidas ni objetos. El regreso y `LOOK` mostraron Gallery y sus objetos. |
| D2 — Dirección equivocada o desconocida | En ejecuciones separadas, `GO WEST` y `GO UP` desde Archive dieron narración y derrota, sin el error normal de movimiento. |
| D3 — Objeto ausente o no portado | En ejecuciones separadas, `TAKE MICROPHONE` y `DROP MICROPHONE` desde Archive dieron narración y derrota, sin mensajes normales de transferencia. También se ejecutaron `TAKE BRASS TOKEN` y, tras recoger Old Coin en Gallery, `DROP OLD COIN`. Ambos fueron interceptados. |
| D4 — LOOK e INVENTORY | En ejecuciones separadas, cada comando en Archive provocó derrota sin mostrar la descripción ni el inventario. |
| D5 — Rechazo sintáctico seguro | En Archive, `FLY NORTH`, `GO` y `LOOK EXTRA` dieron sus avisos de sintaxis. `GO SOUTH` regresó a Gallery. |
| D6 — QUIT y EOF | En ejecuciones separadas desde Archive, ambos cerraron con `You leave the dungeon.` sin encuentro. |

En Entrance iluminada, `GO NORTH` informó salida ausente, `GO UP` informó dirección desconocida, `TAKE MICROPHONE` informó que no estaba en la sala y `DROP MICROPHONE` que no se llevaba. `LOOK` e `INVENTORY` confirmaron ubicación e inventario. En Gallery se recogieron ambos objetos, se mostraron juntos y se soltó Old Coin correctamente.

### E1 — Classify malformed commands and attempted actions

Cada fila se verificó en una ejecución independiente tras entrar en Archive desde Gallery.

| Comando | Sintaxis | Grue | Efecto normal observado |
|---|---|---|---|
| `GO SOUTH` | Aceptada | No, retirada real | Regresó a Gallery. |
| `GO WEST` | Aceptada | Derrota | Sin movimiento ni mensaje de salida ausente. |
| `GO UP` | Aceptada | Derrota | Sin movimiento ni mensaje de dirección desconocida. |
| `TAKE BRASS TOKEN` | Aceptada | Derrota | Sin recogida. |
| `TAKE MICROPHONE` | Aceptada | Derrota | Sin recogida ni aviso de objeto ausente. |
| `DROP MICROPHONE` | Aceptada | Derrota | Sin depósito ni aviso de objeto no portado. |
| `INVENTORY EXTRA` | Rechazada | No se evalúa | Aviso de argumentos. Se pudo regresar. |
| `INVENTORY` | Aceptada | Derrota | Sin mostrar el inventario. |
| `FLY NORTH` | Rechazada | No se evalúa | Aviso de verbo desconocido. Se pudo regresar. |

### E2 — Trace movement and the actual return direction

Traza directa de `Player.TryMove` en el grafo de tres salas, contrastada con `Movement_RecordsReturnAndRejectsChangesAfterFailure`. El estado inicial fue Entrance y retorno nulo.

| Intento | Éxito | CurrentRoom | ReturnDirection | Cambio |
|---|---|---|---|---|
| EAST desde Entrance | Sí | Gallery | WEST | Cambiaron ambos. |
| NORTH desde Gallery | Sí | Archive | SOUTH | Cambiaron ambos. |
| WEST desde Archive | No | Archive | SOUTH | Se preservaron ambos. |
| SOUTH desde Archive | Sí | Gallery | NORTH | Cambiaron ambos. |

El retorno es la dirección recíproca del último movimiento exitoso. El fallo conserva la ubicación y el retorno. En consola, WEST desde Archive se intercepta antes de `TryMove`. SOUTH coincide con la vía de entrada y sí llega a `TryMove`.

### E3 — Diagnose premature mutation and improve narration

Llamar a `TryTake("Brass Token", out _)` antes del peligro retiraría la referencia de Archive y la añadiría al inventario antes de anunciar derrota. La secuencia correcta valida la sintaxis, comprueba el peligro y solo llega al efecto normal cuando el comando es seguro. El `break` del Grue termina el bucle antes de la fase 3.

Propuesta para `LOOK`: «Entrecierras los ojos en la oscuridad. Un gruñido te obliga a quedarte inmóvil». Describe el intento y la reacción sin identificar objetos, salidas ni un movimiento completado.

El ejemplo del profesor para `DROP` afirma que se soltó un objeto, en conflicto con la precedencia del peligro y la integridad narrativa del GDD. Se cambió por un intento de alcanzar una pertenencia. También se ajustó `GO` para que el gruñido detenga el intento antes de afirmar un avance.

#### Inspección de estado

Se ejecutó el `Program.Main` del proyecto con el depurador de C# de VS Code y breakpoints al entrar en la rama del Grue y justo antes de su `break`. Un ejecutable temporal fuera del repositorio suministró los comandos.

| Comando interceptado | Al entrar en la rama | Justo antes del `break` |
|---|---|---|
| `TAKE BRASS TOKEN` | Archive, retorno SOUTH. `archive.Items[0] == brassToken` dio `true`. Archive tenía 1 objeto y el inventario 0. | Mismo estado y misma referencia. |
| `DROP OLD COIN` tras recogerla en Gallery | Archive, retorno SOUTH. Archive tenía solo Brass Token y `player.Inventory[0] == oldCoin` dio `true`. | Mismas referencias y cantidades. |
| `TAKE MICROPHONE` y `DROP MICROPHONE`, en ejecuciones separadas | Archive, retorno SOUTH. Archive tenía solo el Brass Token original y el inventario estaba vacío. | Mismo estado y misma referencia en ambas ejecuciones. |

Una copia temporal instrumentada, fuera del repositorio, reprodujo ambos casos y comprobó también `TAKE MICROPHONE` y `DROP MICROPHONE`. El estado antes y después fue idéntico en los cuatro casos; la fase 3 no se ejecutó para el comando interceptado.

### Checkpoint de Lesson 03

- Constructores compatibles, iluminación predeterminada y Archive oscuro con sus referencias originales.
- Una inspección directa de `ShowRoom` devolvió solo el aviso de oscuridad. La referencia original a Brass Token y el enlace sur seguían presentes.
- Retorno actualizado solo después de un movimiento exitoso, verificado en E2.
- Validación de sintaxis, peligro centralizado y efectos normales en ese orden, verificados en E1 y D1–D6.
- Narración contextual y respuesta general de derrota verificadas en D2–D4.
- Se conservan las 32 pruebas heredadas y se añadieron las 3 pruebas originales de Lesson 03.
