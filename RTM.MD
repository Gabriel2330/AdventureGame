# GDD Requirement Traceability Matrix

Fuentes del profesor — GDD v1.7.0, Lesson 01 v2.0.1 y Capstone Instructions v1.2.3.

`PARTIAL` indica que se verificó el alcance de Lesson 01 y queda cobertura del requisito completo del GDD. Las filas vacías corresponden a requisitos sin evaluación en esta lección.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | `Room.Connect`, `RoomTests` y `RoomConnectionTests` aprobadas. M3 recorrió ambas conexiones en los dos sentidos. | Tres salas conectadas. |
| AGB-FR-002 | PARTIAL | `Program.ShowRoom`. M1–M3 mostraron las descripciones al entrar y M9 volvió a mostrar Archive con `LOOK`. | Descripciones y salidas verificadas. Quedan los contenidos visibles del GDD. |
| AGB-FR-003 | PARTIAL | `Program.Main`, `Player.TryMove` y `PlayerTests` aprobadas. M3 completó el recorrido de ida y vuelta. | Movimiento por salidas verificadas. Queda el bloqueo por puertas cerradas. |
| AGB-FR-004 | PARTIAL | `Player.TryMove` y `PlayerTests` aprobadas. M4 y M5 mostraron el rechazo y conservaron Entrance. | Verificadas la salida ausente y la dirección desconocida. Quedan los demás bloqueos del GDD. |
| AGB-FR-005 |  |  |  |
| AGB-FR-006 |  |  |  |
| AGB-FR-007 |  |  |  |
| AGB-FR-008 |  |  |  |
| AGB-FR-009 |  |  |  |
| AGB-FR-010 |  |  |  |
| AGB-FR-011 |  |  |  |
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
| AGB-RULE-001 |  |  |  |
| AGB-RULE-002 |  |  |  |
| AGB-RULE-003 | PARTIAL | `Player.CurrentRoom`, `RoomTests` y `PlayerTests` aprobadas. M3 y M9 confirmaron la persistencia de las conexiones y de la ubicación. | Evidencia del estado de Lesson 01. |
| AGB-RULE-004 |  |  |  |
| AGB-RULE-005 |  |  |  |
| AGB-NFR-001 | PARTIAL | `Program.Main`. M1–M9 se ejecutaron por la consola de texto. | Interfaz de texto verificada para Lesson 01. |
| AGB-NFR-002 | PARTIAL | `Program.Main`, `Player.TryMove`. M1–M9 mostraron las respuestas esperadas. | Respuestas verificadas para los comandos de Lesson 01. |
| AGB-NFR-003 | PARTIAL | `Program.NormalizeInput`, `InputTests` aprobadas. M1–M2 y M4–M8 terminaron normalmente. | Verificados espacios, mayúsculas, comandos inválidos y fin de entrada para Lesson 01. |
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
