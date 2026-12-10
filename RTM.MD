# GDD Requirement Traceability Matrix

Fuentes del profesor — GDD v1.7.0, Lesson 01 v2.0.1 y Capstone Instructions v1.2.3.

`PARTIAL` indica que se verificó el alcance de las lecciones documentadas y queda cobertura del requisito completo del GDD. Las filas vacías corresponden a requisitos sin evaluación en las lecciones documentadas.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | L01 — `Room.Connect`, `RoomTests` y `RoomConnectionTests` aprobadas. M3 recorrió ambas conexiones en los dos sentidos. L02 — `Room.Connect` y pruebas heredadas de topología y conexiones. S1–S3 recorrieron las tres salas. | Tres salas conectadas. |
| AGB-FR-002 | PARTIAL | L01 — `Program.ShowRoom`. M1–M3 mostraron las descripciones al entrar y M9 volvió a mostrar Archive con `LOOK`. L02 — `ShowRoom` incluyó los objetos visibles en Entrance, Gallery y Archive en S1–S3. Queda la visibilidad en oscuridad. | Descripciones y salidas verificadas. Quedan los contenidos visibles del GDD. |
| AGB-FR-003 | PARTIAL | L01 — `Program.Main`, `Player.TryMove` y `PlayerTests` aprobadas. M3 completó el recorrido de ida y vuelta. L02 — `TryMove` y `GO` pasaron la regresión heredada. S3 navegó de Archive a Gallery y de vuelta. | Movimiento por salidas verificadas. Queda el bloqueo por puertas cerradas. |
| AGB-FR-004 | PARTIAL | L01 — `Player.TryMove` y `PlayerTests` aprobadas. M4 y M5 mostraron el rechazo y conservaron Entrance. L02 — `PlayerTests` verificó salidas ausentes y direcciones rechazadas. S4 y la regresión manual confirmaron que el jugador permanece en Entrance. | Verificadas la salida ausente y la dirección desconocida. Quedan los demás bloqueos del GDD. |
| AGB-FR-005 |  |  |  |
| AGB-FR-006 |  |  |  |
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
| AGB-FR-024 |  |  |  |
| AGB-FR-025 |  |  |  |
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
| AGB-NFR-006 |  |  |  |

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
