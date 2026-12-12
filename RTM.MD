# GDD Requirement Traceability Matrix

Fuentes del profesor — GDD v1.7.0, Lesson 01 v2.0.1 y Capstone Instructions v1.2.3.

`PARTIAL` indica que se verificó el alcance de las lecciones documentadas y queda cobertura del requisito completo del GDD. Las filas vacías corresponden a requisitos sin evaluación en las lecciones documentadas.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | L01 — `Room.Connect`, `RoomTests` y `RoomConnectionTests` aprobadas. M3 recorrió ambas conexiones en los dos sentidos. L02 — `Room.Connect` y pruebas heredadas de topología y conexiones. S1–S3 recorrieron las tres salas. L04 — Room y sus conexiones permanecen intactos. Las pruebas heredadas y M3 verificaron el mapa. L06 — Storage quedó al este de Gallery. M3 recorrió la conexión en ambos sentidos y las pruebas heredadas conservaron el resto del grafo. L07 — Workshop empieza desconectada y la palanca crea dos enlaces recíprocos entre las salas originales (M1–M3, E1 y LeverTests). | Tres salas conectadas. |
| AGB-FR-002 | VERIFIED | L01 — `Program.ShowRoom`. M1–M3 mostraron las descripciones al entrar y M9 volvió a mostrar Archive con `LOOK`. L02 — `ShowRoom` incluyó los objetos visibles en Entrance, Gallery y Archive en S1–S3. Queda la visibilidad en oscuridad. L03 — `ShowRoom` conservó la vista en Gallery y ocultó descripción, salidas y objetos en Archive (D1, inspección directa). Queda la iluminación activa. L04 — `LookCommand.Execute` delega en `ShowRoom`. M1, M3 y M8 verificaron la vista normal y la ocultación en oscuridad. Queda la iluminación activa. L05 — `ShowRoom(Player)` y los comandos GO y LOOK enseñaron la descripción y Brass Token con luz de una lámpara cargada o en el suelo (L05 M2–M4). Queda la cobertura de los contenidos de lecciones posteriores. L06 — `ShowRoom(Player)` mostró el estado de la puerta en Gallery y Storage, incluso con Storage sin objetos sueltos (M1, M3). M8 conservó la ocultación. Quedan los contenidos de lecciones posteriores. L07 — `ShowRoom(Player)` muestra todos los mecanismos visibles. M1–M3 mostraron Lever inactiva y activada; las pruebas también muestran dos mecanismos. Quedan los contenidos de lecciones posteriores. L10 — G1, G7 y M01–02 mostraron descripciones, contenidos, estados de puertas y cofre, mecanismos y criaturas bajo iluminación. M06 y M08 confirmaron ocultación. |  |
| AGB-FR-003 | VERIFIED | L01 — `Program.Main`, `Player.TryMove` y `PlayerTests` aprobadas. M3 completó el recorrido de ida y vuelta. L02 — `TryMove` y `GO` pasaron la regresión heredada. S3 navegó de Archive a Gallery y de vuelta. L03 — `TryMove` registró la dirección recíproca en cada movimiento exitoso (E2); D1 verificó el regreso. Quedan las puertas cerradas. L04 — `GoCommand.Execute` delega en `TryMove`. M1 y M3 verificaron movimiento exitoso y retirada. Queda el bloqueo por puertas. L06 — `TryMove` bloqueó el paso con la puerta cerrada. M1–M3 y `DoorTests` verificaron el paso en ambos sentidos tras abrir. L07 — `TryMove` heredado permitió recorrer el nuevo paso en ambos sentidos y el paso de Iron Door después de activar (M2 y M8). L08 — `TryMove` conserva los controles de vecino y puerta. M5 verificó que la salida SOUTH sigue disponible para el jugador herido. | Movimiento por salidas verificadas. Queda el bloqueo por puertas cerradas. |
| AGB-FR-004 | VERIFIED | L01 — `Player.TryMove` y `PlayerTests` aprobadas. M4 y M5 mostraron el rechazo y conservaron Entrance. L02 — `PlayerTests` verificó salidas ausentes y direcciones rechazadas. S4 y la regresión manual confirmaron que el jugador permanece en Entrance. L03 — Las pruebas de estado y E2 verificaron que el fallo preserva ubicación y retorno. D2 verificó la precedencia del Grue y la regresión iluminada mostró errores normales. Quedan los demás bloqueos. L04 — M2 conservó los mensajes de salida ausente y dirección desconocida y la ubicación en Entrance. Quedan los demás bloqueos. L06 — M1 y E2 verificaron el aviso y la conservación de Gallery y WEST al bloquearse el paso. Las pruebas heredadas cubren direcciones inválidas y ausentes. Quedan otros bloqueos del GDD. L07 — M1 confirmó aviso de salida ausente y permanencia en Storage antes de activar. Las regresiones heredadas conservan el bloqueo por puerta y los errores de dirección. Quedan los demás bloqueos del GDD. L08 — M1, M4 y E1 comprobaron que el intento bloqueado por el Goblin conserva la habitación y el retorno. Los fallos de movimiento heredados siguen pasando. L10 — M07, M11, G1 y G7 verificaron falta de salida, dirección inválida, puerta cerrada y guardia. El jugador permaneció en la sala en cada rechazo alcanzado. |  |
| AGB-FR-005 | VERIFIED | L03 — `Room.IsLit` y `ShowRoom`. D1 ocultó el contenido original. La inspección directa de `ShowRoom` comprobó que el token y el enlace se preservan. Queda la iluminación con lámpara. L04 — `ShowRoom` y `IsLit` siguen ocultando la descripción, las salidas y Brass Token en M8. Queda la iluminación activa. L05 — `HasLight` y `ShowRoom(Player)`. M2–M4 y las pruebas de luz confirmaron visibilidad con luz local y ocultación en Archive sin luz, incluso con una lámpara activa en Gallery. L06 — M7 mostró Iron Key y Brass Token con luz. M8 confirmó que la sala y la llave permanecen ocultas sin luz y que la llave conserva su ubicación. L07 — El aviso de oscuridad y el guard de `ShowRoom(Player)` se conservaron. Una traza directa en una sala oscura con un mecanismo confirmó que el mecanismo y la descripción permanecen ocultos. L08 — `ShowRoom(Player)` oculta al Goblin registrado si falta luz. M3 verificó ocultación sin retirar la referencia de la sala. L10 — M01–02 y Chest_IsHiddenInUnlitRoomAndDoesNotEnterItemCollection verificaron el cofre visible con luz y oculto sin ella. |  |
| AGB-FR-006 | VERIFIED | L03 — `ReturnDirection`, la fase de peligro, `GrueCommandTests` y D1–D6 verificaron el peligro por intento, el orden de las fases y las excepciones en oscuridad. Quedan las reglas de lámpara y pérdida de luz. L04 — Program conserva una sola comprobación del Grue tras la sintaxis. M3–M7 y `GrueCommandTests` verificaron el orden y las excepciones. Quedan las reglas de lámpara. L05 — La comprobación central usa la iluminación al iniciar la acción. M3 y M6–M10 confirmaron reactivación, precedencia frente a fallos normales, retirada y rechazo sintáctico seguro. LOOK tras apagar la lámpara fue fatal. L06 — M5 verificó que OPEN bien formado provoca derrota antes de buscar la puerta. M6 confirmó el rechazo sintáctico seguro y la retirada. Las pruebas heredadas cubren la reactivación. L07 — M6–M7 y las pruebas de consola verificaron que INTERACT malformado se rechaza antes del Grue y que un intento bien formado en Archive oscuro se interrumpe antes de ejecutar. L08 — M7 confirmó que el Grue interrumpe un GO bien formado en Archive sin luz antes del fallo normal de dirección. La retirada real sigue siendo segura. L09 — M6 y la prueba de sintaxis con ON verificaron que el Grue interrumpe USE inseguro antes de buscar el objeto y que la sintaxis inválida se rechaza primero. L10 — M06, M08–09 y G1–G6 verificaron precedencia, sintaxis segura, retirada real, reactivación, lámpara fuera de la sala y acciones interrumpidas. |  |
| AGB-FR-007 | VERIFIED | L05 — `Lamp.Toggle`, `Player.FindItem` y `UseCommand`. M1–M4 comprobaron posesión, encendido y apagado, luz tras DROP, recuperación e inspección mediante LOOK explícito. L06 — M2 y M7 confirmaron la luz de la lámpara portada. La regresión adicional y las pruebas heredadas confirmaron la lámpara en el suelo, su recuperación y la reactivación. L09 — M6 confirmó pérdida de la última luz y reactivación segura solo con USE LAMP sin objetivo. Las pruebas heredadas verificaron luz de una Lamp activa en el suelo. |  |
| AGB-FR-008 | VERIFIED | L02 — `Room.Items`, `PlaceItem` y `ShowRoom`. `ItemTests` verificó varias referencias y el rechazo de duplicados. S1 mostró cero objetos en Entrance y dos en Gallery. L04 — Las colecciones de Room permanecen intactas. M1 y `ItemTests` verificaron el contenido de Gallery y la identidad. L05 — M1 mostró Old Coin, Copper Ring y una única Lamp en Gallery. Archive conservó Brass Token y mostró Lamp tras DROP en M4. |  |
| AGB-FR-009 | VERIFIED | L02 — `Player.TryTake` y `TAKE`. `TakeTests` verificó transferencias y rechazos. S2 retiró los objetos de sus salas de origen. L04 — `TakeCommand.Execute` delega en `TryTake`. `CommandDispatchTests` verificó la instancia original y M1 mostró la recogida. L05 — `TryTake` heredado. M1 y M4 verificaron la recogida de Lamp de Gallery y su recuperación en Archive. `LampTests` verificó la referencia. L09 — M1–M3 y las pruebas de uso recogieron Potion y Weapon mediante las transferencias heredadas. L10 — M01–03 y E1 verificaron TAKE de Chest Key, rechazo prematuro y transferencia final por identidad. |  |
| AGB-FR-010 | VERIFIED | L02 — `Player.Inventory` y `ShowInventory`. `TakeTests` verificó varias referencias. S1 mostró inventario vacío y S2 mostró los objetos en orden de recogida. L04 — `InventoryCommand.Execute` delega en `ShowInventory`. M1 y la regresión iluminada mostraron el inventario y sus descripciones. L05 — M4, M5 y M11 mostraron los objetos portados y sus descripciones con INVENTORY. L09 — M1–M3 mostraron Weapon retenida y Potion presente o consumida según el resultado. L10 — M02 y G7 mostraron varias referencias en INVENTORY, incluida Chest Key después de OPEN. |  |
| AGB-FR-011 | VERIFIED | L02 — `Player.TryDrop`, `Room.PlaceItem` y `DROP`. `TakeTests` y S3 verificaron que Old Coin quedó en la sala actual y pudo recogerse de nuevo. L04 — `DropCommand.Execute` delega en `TryDrop`. M1 y E1 verificaron el depósito en la sala actual. L05 — `TryDrop` heredado. M4 y M11 verificaron que Lamp y Copper Ring se quedan en la sala actual y que el depósito no altera el interruptor. L09 — Las pruebas heredadas conservaron DROP; las nuevas clases son Item y usan las mismas colecciones y operaciones de transferencia. L10 — M10 y G1 verificaron DROP y recuperación tras volver. |  |
| AGB-FR-012 | VERIFIED | L05 — `UseCommand` permite usar la Lamp portada. M1 y M4 confirmaron rechazo normal si no se porta. Quedan los demás objetos usables. L09 — `UseCommand` selecciona un objeto portado y llama a `Item.TryUse`. M3 y M5 verificaron alcance local y rechazo de un objeto no portado. |  |
| AGB-FR-013 | VERIFIED | L05 — USE cambia la luz de Lamp y rechaza Old Coin cuando se llega a la operación normal (M1, M5). Quedan los efectos de Potion y Weapon. L09 — E1 y M1–M6 verificaron los efectos distintos de Lamp, Potion y Weapon, el uso sin objetivos donde corresponde y el rechazo de objetivos inválidos. |  |
| AGB-FR-014 | VERIFIED | L06 — Iron Door empieza cerrada y bloqueada, y bloquea el paso (M1). `DoorTests` también probó una puerta cerrada sin llave en un mundo aislado. Quedan esa puerta en el mapa de juego y el cofre. L10 — M01 y G1 verificaron Chest e Iron Door bloqueados. G1 abrió Oak Door en Archive sin llave y cruzó al Annex. |  |
| AGB-FR-015 | VERIFIED | L06 — `Door.TryOpen` comparó la llave exacta con `ReferenceEquals`. M2 y E3 comprobaron apertura sin consumo. Quedan los demás objetos cerrados con llave. L10 — M01–02 y G7 verificaron llaves compatibles retenidas y rechazo de Iron Key en el Chest. La prueba del lookalike verificó comparación por identidad. |  |
| AGB-FR-016 | VERIFIED | L06 — E1 verificó apertura de una puerta cerrada sin bloqueo y M3 verificó un segundo OPEN sin cambio. Quedan los demás objetos que pueden abrirse. L10 — G1 abrió Oak Door desde closed. G7 y M02 repitieron OPEN en Iron Door y Chest sin otro efecto. |  |
| AGB-FR-017 | VERIFIED | L07 — `Lever.TryActivate`, `PlaceLever` e `InteractCommand`. M1–M3 y E1 comprobaron la apertura recíproca una sola vez y la respuesta al repetir. L10 — G7 verificó que NORTH de Storage faltaba antes de INTERACT, apareció después y siguió disponible al repetir y volver. |  |
| AGB-FR-018 | VERIFIED | L08 — `Room.Goblins` registra criaturas por referencia. M2–M3 y GoblinTests verificaron colocación, visibilidad y varios guardias en salidas distintas. Queda el alcance completo de criaturas. L10 — GoblinTests aprobadas verificaron cero o varios guardias mediante Room.Goblins. G7 observó la eliminación del Goblin del mapa. |  |
| AGB-FR-019 | VERIFIED | L08 — Un Goblin registrado guarda Workshop EAST, y no reacciona a SOUTH, LOOK ni INVENTORY. La retirada del Goblin derrotado queda fuera de Lesson 08. L09 — El Goblin registrado guardó EAST hasta desaparecer de `Room.Goblins` por USE WEAPON. Los encuentros heredados del Grue siguieron activos. |  |
| AGB-FR-020 | VERIFIED | L08 — `ReceiveGoblinAttack` produce Wounded y luego Defeated. E1 comprobó que ambos intentos devuelven false y conservan Workshop y SOUTH. Queda el efecto sobre el guardia cuando se lo derrota. L09 — M1 y E3 verificaron el bloqueo antes de la derrota del Goblin, la eliminación de su guardia y el movimiento al Inner Hall original; las pruebas heredadas conservaron heridas y derrota. L10 — M11 verificó bloqueo, herida y derrota. V verificó recuperación, retirada del guardia y paso a Inner Hall. |  |
| AGB-FR-021 | VERIFIED | L10 — TreasureChest y Room.PlaceChest. M01 y Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey verificaron estado inicial y contención. |  |
| AGB-FR-022 | VERIFIED | L10 — TreasureChest.TryOpen invoca Room.PlaceItem. M01–03 y E1 verificaron rechazo antes de OPEN, release único y TAKE por identidad. |  |
| AGB-FR-023 | VERIFIED | L10 — Program.Main consulta player.Carries(treasure). M03 y V terminaron inmediatamente con Victory. M04 abrió y terminó por QUIT. La prueba del señuelo homónimo pasó. |  |
| AGB-FR-024 | VERIFIED | L03 — `GrueCommandTests` y D2–D4 verificaron que la derrota termina la sesión antes de ejecutar el comando. Quedan el estado de salud general y las otras causas de derrota. L04 — La derrota en M4–M6 terminó la sesión sin ejecutar la operación normal. Quedan las demás causas de derrota. L08 — M4 y M7 comprobaron el fin de sesión en ambas derrotas. Program usa un único control de `IsDefeated` tras la decisión de peligro o la ejecución normal. L10 — M06a y M11 terminaron por la misma comprobación de IsDefeated y descartaron los comandos posteriores. |  |
| AGB-FR-025 | VERIFIED | L03 — `QUIT` cerró voluntariamente desde Archive en D6. EOF siguió la misma ruta. L04 — QUIT quedó en Program. M7 y EOF cerraron desde Archive con el mensaje de salida. L10 — M04, M12 y G6 verificaron QUIT tras apertura, en Entrance y en Archive sin luz. |  |
| AGB-RULE-001 | VERIFIED | L02 — La colocación inicial y las pruebas de pertenencia verificaron una ubicación por objeto de muestra. El diseño inicial sigue a cargo del autor del mapa, sin una comprobación global entre salas. L04 — Las pruebas heredadas y de despacho verificaron las referencias y sus ubicaciones en el mapa de la lección. L05 — Una Lamp se inicializa en Gallery. `LampTests` y E1 verificaron su pertenencia al origen o al destino durante las transferencias. L06 — Se creó una sola Iron Key y M2 la recuperó de Archive. E1 verificó que los dos lados apuntan a una única Door. Quedan otros objetos del juego final. L07 — `PlaceLever` valida nombres locales y permite varias palancas distintas. M5 confirma que Lever permanece fuera de Items e Inventory. Una colocación física única sigue siendo responsabilidad del diseño del mapa. L09 — E2 comprobó identidad exacta, que Potion consumida desaparece del inventario y que la referencia no se deposita en la sala. Quedan otros objetos del juego final. L10 — E1, el constructor de Main y las pruebas de colocación verificaron el invariante de diseño y las ubicaciones sucesivas de Treasure. |  |
| AGB-RULE-002 | VERIFIED | L02 — `TryTake` y `TryDrop`. `TakeTests` verificó ausencia en origen e identidad en destino, y S2–S3 mostraron ambos sentidos de la transferencia. L04 — `CommandDispatchTests`, las pruebas de transferencia heredadas y M1 verificaron la operación delegada y la conservación de la instancia original. L05 — `TryTake` y `TryDrop` mantienen la misma referencia de Lamp entre sala e inventario, comprobada en `LampTests` y E1. L06 — TAKE transfirió Iron Key de Archive al inventario en M2. E3 comprobó que el desbloqueo conserva ambas referencias portadas. L09 — Las pruebas heredadas conservaron TAKE/DROP. M1 confirmó que Weapon queda en inventario y el consumo se aplica a Potion. L10 — M10 y E1 verificaron movimientos entre Items e Inventory conservando identidad. |  |
| AGB-RULE-003 | VERIFIED | L01 — `Player.CurrentRoom`, `RoomTests` y `PlayerTests` aprobadas. M3 y M9 confirmaron la persistencia de las conexiones y de la ubicación. L02 — `TakeTests` y S3 verificaron que Old Coin conservó su ubicación después de salir de Archive y regresar. L04 — M1 y las pruebas heredadas confirmaron que las colecciones del jugador y de las salas conservan su estado entre comandos. L05 — E1 y E3 verificaron que la lámpara conserva su estado durante el traslado, el depósito y la recuperación. L06 — La puerta se mantuvo abierta al regresar desde Storage y la llave siguió portada en M2–M3. E2 comprobó el estado tras un movimiento rechazado. L07 — E1 y E2 verificaron persistencia de enlaces y de identidades sin bandera duplicada. M8 recorrió el paso heredado y el nuevo conservando la llave. Quedan otros cambios de estado del GDD. L08 — E1–E3 y el recorrido de vuelta a Workshop confirmaron que Wounded persiste durante la retirada y las consultas. Quedan otras transiciones del juego. L09 — E2–E3 verificaron recuperación persistente, consumo y eliminación del Goblin. Quedan estados del juego final. L10 — M02 y G7 verificaron que apertura, conexión del Lever y ausencia del Goblin persistieron. | Evidencia del estado de Lesson 01. |
| AGB-RULE-004 | VERIFIED | L05 — M5 comprobó rechazo cuando un objeto ordinario no admite USE. M6 y M7 verificaron que el Grue tiene prioridad en oscuridad. L06 — M4 rechazó un objetivo de OPEN no disponible. E3 rechazó una llave de aspecto idéntico y M5 verificó la prioridad del Grue. Quedan otros usos y objetivos. L07 — M4 y E3 verificaron el rechazo local de objetivos incompatibles o ausentes cuando se alcanza la ejecución. Quedan otras capacidades del GDD. L09 — M2–M5 y las variantes de gramática comprobaron los rechazos por estado, objetivo y capacidad. Quedan otras interacciones finales. L10 — M01 y G7 verificaron rechazos por objetivo, llave, capacidad y posesión. |  |
| AGB-RULE-005 | VERIFIED | L05 — `Lamp : Item` añade un interruptor; el despacho de USE distingue una Lamp de un objeto ordinario. Quedan otros comportamientos de uso. L09 — E1 observó cuatro resultados distintos desde la misma llamada virtual. La moneda dio el rechazo base y los otros objetos ejecutaron su comportamiento. L10 — Door y TreasureChest responden por IOpenable con efectos distintos. InteractableTests comprobó dos mecanismos por IInteractable. |  |
| AGB-NFR-001 | VERIFIED | L01 — `Program.Main`. M1–M9 se ejecutaron por la consola de texto. L02 — La interfaz de consola permitió usar todas las funciones de Lesson 02 en S1–S5. L04 — La consola sigue siendo la interfaz de juego. Se verificaron los seis comandos en ejecuciones de consola. | Interfaz de texto verificada para Lesson 01. |
| AGB-NFR-002 | VERIFIED | L01 — `Program.Main`, `Player.TryMove`. M1–M9 mostraron las respuestas esperadas. L02 — S2–S5 mostraron mensajes de recogida y depósito, y avisos de objetos ausentes y sintaxis inválida. L04 — M1–M7 y la regresión iluminada conservaron mensajes de éxito, rechazo, derrota y salida. L05 — M1, M3 y M5–M10 registraron avisos de posesión, interruptor, oscuridad, incompatibilidad, sintaxis y derrota. L06 — M1–M6 registraron mensajes de bloqueo, llave ausente, desbloqueo, puerta ya abierta, objetivo desconocido, sintaxis y derrota. L07 — M1–M7 verificaron avisos de salida ausente, activación, repetición, objetivo no disponible, sintaxis y derrota. L08 — M1 muestra herida y permanencia; M4 muestra derrota terminal sin mensaje ordinario posterior. Se conserva la narración del Grue. L09 — M1–M6 mostraron mensajes de recuperación, curación innecesaria, derrota del Goblin, ausencia local, objeto incompatible y Grue. L10 — M01–12 y G1–G7 registraron respuestas de éxito, rechazo, derrota, Victory y QUIT. | Respuestas verificadas para los comandos de Lesson 01. |
| AGB-NFR-003 | VERIFIED | L01 — `Program.NormalizeInput`, `InputTests` aprobadas. M1–M2 y M4–M8 terminaron normalmente. L02 — `InputTests` heredadas y S4–S5 verificaron entradas inválidas y nombres de varias palabras sin distinción de mayúsculas. EOF después de moverse y EOF inmediato cerraron normalmente. L04 — M2, M3 y la regresión de consola verificaron sintaxis, nombres de varias palabras, entradas desconocidas, normalización y EOF. L05 — USE sin nombre se rechazó antes del peligro. La búsqueda ignora mayúsculas; los objetivos ausentes o no portados conservan las respuestas según la luz inicial. L06 — M4 y M6 probaron OPEN sin nombre. La regresión de consola verificó OPEN de varias palabras, mayúsculas mixtas, espacios y el cierre por EOF. L07 — La consola rechazó INTERACT sin argumento y verbos desconocidos, y aceptó espacios y mayúsculas mixtas. Los conflictos de conexiones se probaron como errores de configuración, con el grafo intacto. L08 — Las regresiones heredadas y una ejecución con GO malformado en Archive verificaron el rechazo sintáctico antes del peligro; EOF terminó normalmente. L09 — Las pruebas verificaron argumentos malformados, objetivos ausentes y el tratamiento de ON sin distinción de mayúsculas; M6 confirmó la precedencia. L10 — M06 y G1/G7 verificaron entradas desconocidas, malformadas, incompatibles o no disponibles. | Verificados espacios, mayúsculas, comandos inválidos y fin de entrada para Lesson 01. |
| AGB-NFR-004 | VERIFIED | L09 — M1 y M7 reprodujeron la ruta hasta Inner Hall. La demostración completa del Capstone requiere Treasure y Victory. L10 — V y las sesiones M01–12 / G1–G7 reprodujeron el recorrido ganador y los escenarios complementarios de la sección 9 del GDD. |  |
| AGB-NFR-005 | VERIFIED | L04 — La solución existente compiló con 0 errores y 0 advertencias. Las 39 pruebas del proyecto xUnit pasaron. Queda la documentación de reproducción del Capstone final. L05 — `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame` completaron correctamente. Queda la entrega final del repositorio. L06 — `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame` completaron correctamente. Queda la entrega final del repositorio. L07 — `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame` completaron correctamente. Queda la entrega final. L08 — `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame` completaron correctamente. Queda la entrega final. L09 — `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame` completaron correctamente. Queda la entrega final. L10 — Build, test, run, restore y publicación local ejecutados. README.MD documenta la reproducción. Tras el PR #13 se comprobó el [clon público de main](#verificación-del-clon-público). |  |
| AGB-NFR-006 | VERIFIED | L03 — `DescribeGrueEncounter` dio respuestas distintas a GO, TAKE, DROP, LOOK e INVENTORY en D2–D4. Los mensajes no mostraron el contenido oculto ni anunciaron un traslado completado. L04 — Cada comando aporta `DescribeInterruptedAttempt`. Los cinco encuentros produjeron la misma salida que Lesson 03. Las pruebas nuevas verificaron GO, TAKE e INVENTORY. L05 — USE interrumpido tuvo su propia narración en M6, M7 y E2; se conservaron las narraciones heredadas. Evidencia del conjunto actual de comandos. L06 — OPEN interrumpido tuvo una narración propia en M5. El texto describe el intento sin identificar un objeto oculto ni afirmar que se abrió. L07 — INTERACT interrumpido mostró en M7 una narración específica del intento, sin revelar mecanismos ocultos ni anunciar que se abrió un paso. Las narraciones heredadas se conservaron. L08 — Se conservaron las narraciones heredadas de Grue. M7 confirmó que GO interrumpido mantiene su narración y omite el error ordinario. L10 — M06a, G2–G5 mostraron narraciones distintas de OPEN, TAKE, GO y USE con derrota antes de la operación. |  |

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

## Evidencia de Lesson 04

Fuente del profesor — Lesson 04 v3.2.0, revisión 2026.11.30.1, y Capstone Instructions v1.2.3.

- En `main` pasaron las 35 pruebas heredadas. En `lesson-04`, `dotnet build` terminó con 0 errores y 0 advertencias y `dotnet test` aprobó 39 casos, con 0 fallos y 0 omitidos.
- La salida completa coincidió con `main` en diez recorridos independientes. Se compararon la navegación y los errores en salas iluminadas, las transferencias, la retirada, QUIT y EOF en oscuridad, y los cinco comandos interceptados por el Grue.
- Lesson 04 presenta dos ejemplos distintos de narración para GO (vista previa y código), ambos diferentes del texto vigente de Lesson 03. El ejemplo de DROP afirma que el objeto cayó, aunque la transferencia está interceptada. Se conservaron las frases vigentes, que describen intentos interrumpidos sin afirmar un avance o depósito ni revelar objetos ocultos. La prueba nueva de narración de GO comprueba el comienzo de esa frase vigente y conserva todas las demás aserciones.

### Escenarios manuales

| Caso | Resultado observado |
|---|---|
| M1 — Movimiento y transferencia | GO EAST llevó a Gallery. TAKE OLD COIN la quitó de la sala, INVENTORY mostró su descripción y DROP OLD COIN la devolvió a Gallery. LOOK mostró Copper Ring y Old Coin. La regresión de identidad se verificó también con pruebas. |
| M2 — Fallos de movimiento | En Entrance iluminada, GO NORTH mostró que no había salida y GO UP mostró dirección desconocida. Ambos confirmaron que el jugador permanecía en Entrance. |
| M3 — Rechazo seguro | Tras entrar en Archive, LOOK EXTRA y FLY NORTH dieron avisos de sintaxis y verbo. GO SOUTH regresó a Gallery y QUIT cerró la sesión. |
| M4 — Movimiento fatal | GO UP en Archive mostró la narración de GO y la derrota. El error normal y la despedida no aparecieron. |
| M5 — TAKE fatal | TAKE BRASS TOKEN en Archive mostró la narración de TAKE y la derrota, sin mensaje de recogida. |
| M6 — INVENTORY fatal | INVENTORY en Archive mostró su narración y la derrota, sin listar el inventario. |
| M7 — QUIT en oscuridad | QUIT en Archive mostró la despedida sin encuentro. EOF produjo la misma salida. |
| M8 — Llamada directa al ayudante | Se llamó temporalmente a `Program.ShowRoom(archive)` tras colocar los objetos. Mostró el aviso de oscuridad y ocultó la descripción, las salidas y Brass Token. La llamada se retiró. |
| M9 — Estado de TAKE interceptado | En los dos breakpoints de la rama del Grue, el jugador seguía en Archive, la sala tenía el Brass Token original y el inventario seguía vacío. |

También se probaron los errores de sintaxis y los errores de transferencia en salas iluminadas, los nombres con espacios y mayúsculas mixtas y el encuentro al intentar DROP.

### E1 — Repair a command without changing its behavior

Con `words.Length == 2`, DROP OLD COIN tiene tres palabras y fue rechazado con `Use DROP followed by an item name.`. LOOK mostró que la moneda seguía fuera de la sala e INVENTORY confirmó que seguía en posesión. Se restauró `words.Length >= 2`. Program une los argumentos como `OLD COIN` y `Player.TryDrop` comprueba si se posee el objeto. Al repetir la secuencia, la moneda volvió a Gallery y las 39 pruebas pasaron.

### E2 — Trace two interface references

El tipo estático de `selected` es `ICommand`. El objeto seleccionado por el verbo determina la implementación que se ejecuta.

```mermaid
flowchart TD
    A["ICommand.Execute(player, target)"] --> G["GO EAST · GoCommand.Execute"]
    G --> M["Player.TryMove(EAST)"]
    M --> S["CurrentRoom = Gallery · ReturnDirection = WEST"]
    A --> T["TAKE OLD COIN · TakeCommand.Execute"]
    T --> P["Player.TryTake(OLD COIN)"]
    P --> I["Old Coin sale de Gallery y su referencia entra en Inventory"]
```

```mermaid
flowchart TD
    D["Program detecta intento inseguro en Archive"] --> N["ICommand.DescribeInterruptedAttempt()"]
    N --> G["GO UP · GoCommand.DescribeInterruptedAttempt"]
    G --> R["El gruñido detiene el intento de avanzar"]
    N --> I["INVENTORY · InventoryCommand.DescribeInterruptedAttempt"]
    I --> B["Algo encuentra al jugador mientras busca entre sus pertenencias"]
    R --> F["Program imprime derrota y termina el bucle"]
    B --> F
```

### E3 — Diagnose a misplaced Grue decision

Ejecutar TAKE antes del peligro llamaría a `Player.TryTake`: Brass Token saldría de Archive, entraría en el inventario y se imprimiría el éxito de recogida antes de la derrota. Eso incumpliría AGB-FR-006 porque una acción interceptada habría ejecutado su efecto normal. Con el orden correcto se esperan la narración de TAKE y la derrota, con Brass Token en Archive, inventario vacío y la ubicación intacta.

```mermaid
flowchart TD
    A["Leer y normalizar"] --> Q{"QUIT válido"}
    Q -- Sí --> X["Despedida y fin"]
    Q -- No --> V{"Verbo y sintaxis válidos"}
    V -- No --> R["Aviso y nueva entrada"]
    V -- Sí --> H{"Oscuridad y sin retirada real"}
    H -- Sí --> G["DescribeInterruptedAttempt · derrota · fin"]
    H -- No --> E["ICommand.Execute · operación normal"]
```

### Inspecciones con breakpoints

Se ejecutó el juego con el depurador de C# en VS Code. Un ejecutable temporal fuera del repositorio suministró la entrada a `Program.Main`. Los breakpoints se retiraron tras cada sesión.

| Ejecución | Paso observado | Estado inspeccionado |
|---|---|---|
| GO EAST | Desde `selected.Execute` en `Program.cs:96`, el paso entró en `GoCommand.Execute`. | Tras `TryMove`, `CurrentRoom.Name` era Gallery y `ReturnDirection` era WEST. |
| TAKE OLD COIN | Desde el mismo punto de despacho, el paso entró en `TakeCommand.Execute`. | Tras `TryTake`, Gallery tenía un objeto y el inventario contenía Old Coin como su único objeto. |
| GO UP en Archive | Desde la llamada de narración en `Program.cs:91`, el paso entró en `GoCommand.DescribeInterruptedAttempt` y regresó a la rama fatal. | Archive y el inventario conservaron su estado en ambos breakpoints. |
| INVENTORY en Archive | Desde la misma llamada, el paso entró en `InventoryCommand.DescribeInterruptedAttempt` y regresó a la rama fatal. | Archive y el inventario conservaron su estado en ambos breakpoints. |
| TAKE BRASS TOKEN en Archive | Se detuvo en `Program.cs:91`, entró en `TakeCommand.DescribeInterruptedAttempt` y volvió al `break` en `Program.cs:93`. | En ambos puntos, `player.CurrentRoom == archive` y `archive.Items[0] == brassToken` dieron `true`. La sala tenía un objeto y `player.Inventory.Count` era 0. |

### Checkpoint de Lesson 04

- `ICommand` define el verbo, la validación, la operación normal y la narración interrumpida.
- GO, LOOK, TAKE, DROP e INVENTORY tienen sus cinco implementaciones. El coordinador busca y despacha mediante referencias de interfaz.
- Program conserva QUIT, EOF, la comprobación central del Grue y el mensaje fijo de derrota. Se retiró `DescribeGrueEncounter`.
- Las cuatro pruebas nuevas cubren despacho, narración y rechazo de verbos desconocidos. Las 35 pruebas heredadas siguen intactas.

## Evidencia de Lesson 05

Fuente del profesor — Lamp v3.4.2, revisión 2026.11.30.3, y Capstone Instructions v1.2.3.

- `main` estaba limpia y coincidía con GitHub en `3556d10`. La compilación inicial terminó con 0 errores y 0 advertencias. Pasaron las 39 pruebas heredadas.
- En `lesson-05`, `dotnet build` terminó con 0 errores y 0 advertencias. `dotnet test` aprobó 48 casos, con 0 fallos y 0 omitidos. Las nueve pruebas se tomaron del documento y las 39 existentes quedaron intactas. No había pruebas con llamadas incompatibles a `ShowRoom(Room)`.
- `dotnet run --project src/AdventureGame` ejecutó la ruta Gallery → Archive, con encendido, apagado, reactivación, LOOK explícito y salida voluntaria.
- El resumen del profesor menciona una descripción genérica al apagar. El contrato, las pruebas y el código indican el aviso `The room falls dark.` y que USE no muestra la sala. Se siguió ese contrato. El aviso de que el jugador no puede ver la sala se emite cuando se llama a `ShowRoom` sin luz, como al entrar en Archive con Lamp apagada.

### Once escenarios manuales

| Caso | Evidencia observada |
|---|---|
| M1 — Uso ordinario | En Gallery, USE LAMP sin portarla informó `You are not carrying LAMP.`. TAKE LAMP la recogió y el siguiente USE la encendió. |
| M2 — Archive iluminada | Con Lamp encendida en el inventario, tanto GO NORTH como LOOK mostraron la descripción, salidas y Brass Token. |
| M3 — Reactivación segura | USE apagó Lamp y mostró `The room falls dark.`. El siguiente USE restauró la luz sin redisplay. LOOK mostró Archive. La variante que omitió LOOK solo mostró la descripción de Archive una vez, al entrar. |
| M4 — Soltar y recuperar Lamp activa | DROP mantuvo la visibilidad. LOOK mostró `Items: Brass Token, Lamp`. TAKE la recuperó y el siguiente LOOK seguía mostrando Archive. En otra ejecución, USE con Lamp en el suelo dio un fallo normal por falta de posesión. |
| M5 — Uso incompatible con luz | USE OLD COIN con la moneda portada mostró `You cannot use the Old Coin.`; INVENTORY confirmó que seguía en posesión. |
| M6 — USE inseguro de objeto no portado | En Archive sin luz, USE OLD COIN mostró la narración de USE y la derrota, sin el aviso normal de posesión. |
| M7 — USE inseguro de objeto inexistente | En otra ejecución, USE MICROPHONE produjo la derrota sin emitir el mensaje de posesión. |
| M8 — Retirada tras apagar | USE apagó Lamp y dejó Archive a oscuras. GO SOUTH regresó a Gallery y QUIT terminó normalmente. |
| M9 — Retirada tras soltar | DROP dejó Lamp encendida en Archive. GO SOUTH y QUIT se ejecutaron sin derrota ni aviso de pérdida de luz. |
| M10 — USE sin argumento | En Archive oscuro, USE mostró el aviso de sintaxis. GO SOUTH permitió regresar y QUIT cerró la sesión. |
| M11 — Regresión anterior | GO NORTH desde Entrance falló y conservó la ubicación. En Gallery, TAKE, INVENTORY, DROP y LOOK mostraron la transferencia y devolución de Copper Ring. |

También se verificó que una Lamp activa en Gallery no ilumina Archive, que apagar la lámpara en Gallery no muestra aviso de oscuridad, que LOOK tras apagarla en Archive es fatal y que EOF desde Archive termina normalmente. La reactivación funcionó también al entrar con Lamp apagada ya en el inventario.

### E1 — Trace the same Lamp through transfers

La tabla registra el estado después de cada paso. GO EAST deja al jugador en el punto anterior a TAKE.

| Paso | Sala actual | `CurrentRoom.IsLit` | Ubicación de la Lamp original | `IsOn` | `HasLight(player)` |
|---|---|---|---|---|---|
| GO EAST, antes de TAKE | Gallery | true | Gallery.Items | false | true |
| TAKE LAMP | Gallery | true | Player.Inventory | false | true |
| USE LAMP | Gallery | true | Player.Inventory | true | true |
| GO NORTH | Archive | false | Player.Inventory | true | true |
| DROP LAMP | Archive | false | Archive.Items | true | true |
| LOOK, después de DROP | Archive | false | Archive.Items | true | true |
| TAKE LAMP, recuperación | Archive | false | Player.Inventory | true | true |

```mermaid
flowchart LR
    G["Gallery.Items · Lamp apagada"] -->|"TryTake · Room.RemoveItem y adición al inventario"| I["Player.Inventory · misma Lamp apagada"]
    I -->|"USE cambia IsOn; GO mueve al jugador"| A["Player.Inventory en Archive · misma Lamp encendida"]
    A -->|"TryDrop · Room.PlaceItem y retiro del inventario"| R["Archive.Items · misma Lamp encendida"]
    R -->|"TryTake · recuperación"| B["Player.Inventory · misma Lamp encendida"]
```

Player inicia las transferencias; Room modifica su propia colección mediante `RemoveItem` o `PlaceItem`. Cada operación mueve una referencia existente. La luz en Gallery depende de la iluminación normal. Tras el depósito en Archive, la referencia activa en la sala proporciona la luz.

### E2 — Diagnose an unsafe USE path

El fragmento propuesto busca el objeto antes de evaluar el peligro. Si el objeto no se porta, `carriesTarget` sigue en `false`, el fragmento imprime el fallo normal y su `continue` omite el Grue. El fragmento se analizó como hipótesis y no se incorporó al juego.

| Intento independiente en Archive sin luz | Salida incorrecta prevista con el fragmento | Resultado real |
|---|---|---|
| USE OLD COIN, moneda en Gallery | `You are not carrying OLD COIN.` y otro prompt. | Narración de USE y derrota; sin fallo de posesión. |
| USE LAMP, Lamp apagada en Gallery | `You are not carrying LAMP.` y otro prompt. | Narración de USE y derrota; sin fallo de posesión. |

```mermaid
flowchart TD
    A["Normalizar y reconocer verbo"] --> B{"Sintaxis válida"}
    B -- No --> R["Aviso y nuevo prompt"]
    B -- Sí --> Q{"QUIT"}
    Q -- Sí --> X["Despedida y fin"]
    Q -- No --> C{"¿Hay luz al iniciar?"}
    C -- Sí --> E["Execute · comprobar efecto normal"]
    C -- No --> D{"¿Retirada real o USE de una Lamp portada y apagada?"}
    D -- Sí --> E
    D -- No --> F["Narración del intento y derrota"]
```

USE sin argumento sale por sintaxis. La búsqueda en la rama oscura sirve para comprobar solo la excepción de reactivación. Si la sala tiene luz, la falta de posesión y el uso incompatible se resuelven en `UseCommand.Execute`.

### E3 — Explain light loss and the next command

Los dos recorridos empiezan independientemente en Archive con Lamp encendida y portada.

| Recorrido | Comando | Luz al iniciar | Excepción | ¿Ejecutó la operación? | Resultado |
|---|---|---|---|---|---|
| Apagado y reactivación | USE LAMP | Sí | Ninguna | Sí | Lamp portada, apagada. Aviso de oscuridad, sin derrota. |
| Apagado y reactivación | USE LAMP | No | Reactivación de Lamp portada y apagada | Sí | Lamp portada, encendida. La sala se ilumina sin mostrarse automáticamente. |
| Apagado y reactivación | LOOK | Sí | Ninguna | Sí | Se muestran Archive y Brass Token. |
| Depósito activo | DROP LAMP | Sí | Ninguna | Sí | Lamp encendida en Archive.Items. La sala sigue iluminada. |
| Depósito activo | LOOK | Sí | Ninguna | Sí | Se muestran Brass Token y Lamp. |
| Depósito activo | TAKE LAMP | Sí | Ninguna | Sí | La misma Lamp sigue encendida en el inventario. |

Apagar cambia la luz para el siguiente comando. El DROP activo cambia la colección que contiene la lámpara y conserva la iluminación. La variante con LOOK inmediatamente después de apagar confirmó que un siguiente intento sin excepción es fatal.

### Inspecciones con breakpoints

Se ejecutó el juego en el depurador de C# de VS Code. Un ejecutable temporal fuera del repositorio suministró la entrada a `Program.Main`. Los breakpoints se retiraron tras ambas sesiones.

| Punto de inspección | Estado observado |
|---|---|
| Llegada a Gallery, antes de TAKE | `gallery.Items[2] == lamp` dio `true`; inventario vacío, `IsOn = false` y `HasLight(player) = true`. |
| Después de TAKE en Gallery | `player.Inventory[0] == lamp` dio `true`; la lámpara seguía apagada. |
| Dentro de `Lamp.Toggle` | Antes y después de cambiar el interruptor, `this == player.Inventory[0]` dio `true`. `IsOn` cambió de `false` a `true`. |
| Llegada a Archive con Lamp portada | `CurrentRoom.IsLit = false`, `player.Inventory[0] == lamp` y `HasLight(player) = true`. |
| En `DropCommand.Execute`, después de `TryDrop` | El inventario quedó vacío, `archive.Items[1] == lamp` dio `true`, y `IsOn` y `HasLight(player)` siguieron en `true`. |
| Después de recuperar Lamp en Archive | `player.Inventory[0] == lamp` volvió a dar `true`. `IsOn` y `HasLight(player)` siguieron en `true`. |
| TAKE BRASS TOKEN fatal, en otra sesión | En la narración y justo antes del `break`, `HasLight(player) = false`, el jugador seguía en Archive, `archive.Items[0] == brassToken` dio `true`, y el inventario seguía vacío. Lamp seguía apagada en Gallery. |

### Checkpoint de Lesson 05

- Una instancia inicial de Lamp en Gallery hereda identidad y descripción de Item. Su interruptor está encapsulado. USE consulta la posesión.
- UseCommand es el sexto comando de juego registrado mediante ICommand. QUIT y el Grue siguen en Program.
- HasLight deriva la iluminación de la sala, de las lámparas portadas y de las lámparas en la sala. GO y LOOK usan un único `ShowRoom(Player)`.
- La reactivación segura, la recuperación de Lamp en el suelo, el LOOK explícito y la retirada se comprobaron mediante pruebas y consola.
- Las nueve pruebas nuevas cubren identidad, luz, USE y el peligro, junto a las 39 pruebas heredadas.

## Evidencia de Lesson 06

Fuente del profesor — Doors, Keys, and Locks v3.2.1, revisión 2026.11.30.2, y Capstone Instructions v1.2.3.

- `main` coincidía con `origin/main` en `b54f0c1`, con árbol de trabajo limpio. La compilación inicial terminó con 0 errores y 0 advertencias y pasaron las 48 pruebas heredadas.
- En `lesson-06`, `dotnet build` terminó con 0 errores y 0 advertencias y `dotnet test` aprobó 57 casos, con 0 fallos y 0 omitidos. Se añadieron siete pruebas en `DoorTests` y dos en `GrueCommandTests`.
- `dotnet run --project src/AdventureGame` completó la secuencia del profesor desde el bloqueo inicial hasta Storage, retorno a Gallery y OPEN repetido. Iron Key siguió en el inventario tras abrir.
- El ejemplo de `TryMove` repite la tabla de direcciones recíprocas. Se reutilizó `Room.GetReciprocalDirection`, ya presente en la solución, después de pasar todas las validaciones. La asignación conserva los cuatro resultados cardinales.
- En la prueba heredada de Lamp en el suelo solo se ajustó la lista esperada de Archive de `Brass Token, Lamp` a `Brass Token, Iron Key, Lamp`, según la instrucción del profesor. Se conservaron las demás aserciones y las 48 pruebas heredadas.

### Escenarios manuales

| Caso | Evidencia observada |
|---|---|
| M1 — Paso bloqueado sin llave | El segundo GO EAST informó que Iron Door estaba cerrada y conservó Gallery. OPEN respondió que hacía falta su llave y LOOK siguió mostrando `EAST door: Iron Door (locked)`. |
| M2 — Obtener la llave y abrir | Lamp permitió ver Iron Key junto a Brass Token en Archive. Tras recogerla y regresar, OPEN desbloqueó y abrió Iron Door. INVENTORY mostró Iron Key y su descripción. |
| M3 — Recorrido recíproco | Se entró en Storage y se regresó a Gallery. Se mostró `WEST door: Iron Door (open)` en Storage y `EAST door: Iron Door (open)` en Gallery. OPEN repetido informó que ya estaba abierta. |
| M4 — OPEN ausente o malformado | OPEN MICROPHONE dio el aviso de objetivo ausente en Gallery; OPEN sin nombre dio el aviso de sintaxis. LOOK confirmó que la puerta seguía bloqueada. |
| M5 — Precedencia del Grue | OPEN IRON DOOR y OPEN MICROPHONE en Archive sin luz, en ejecuciones separadas, mostraron la narración y la derrota antes de cualquier aviso normal de búsqueda o bloqueo. |
| M6 — Sintaxis y retirada segura | OPEN sin argumento en Archive sin luz mostró el aviso. GO SOUTH regresó a Gallery y QUIT terminó normalmente. |
| M7 — Regresión de luz y objetos | Con Lamp portada y activa, LOOK mostró Archive, Iron Key y Brass Token. TAKE BRASS TOKEN lo movió al inventario y siguió allí tras volver a Gallery. |
| M8 — Inspección directa de visibilidad | `Program.ShowRoom(new Player(archive))` en un montaje aislado mostró solo el aviso de oscuridad. Ocultó la descripción, la llave y la puerta de prueba, y conservó la referencia original de la llave. |

La regresión adicional verificó el depósito y la recuperación de Lamp activa, fallo normal de USE mientras estaba en el suelo, reactivación segura, fin de entrada y OPEN de varias palabras con espacios y mayúsculas mixtas. Se comprobó OPEN en los tres mensajes de ayuda.

### E1 — Trace a shared Door reference

El montaje directo creó Gallery y Storage con una conexión este/oeste y una sola puerta cerrada sin llave requerida. Las dos consultas conservaron la misma referencia antes y después de una apertura.

```mermaid
flowchart LR
    G["Gallery.GetDoor(EAST)"] --> D["La misma Iron Door"]
    S["Storage.GetDoor(WEST)"] --> D
    D --> A["Antes: IsLocked = false · IsOpen = false"]
    D --> B["Después de OPEN: IsLocked = false · IsOpen = true"]
```

| Momento | Gallery.GetDoor(EAST) | Storage.GetDoor(WEST) | Estado en ambos lados |
|---|---|---|---|
| Antes de OPEN | Iron Door original | Misma Iron Door | Cerrada y desbloqueada |
| Después de OPEN | Misma referencia de antes | Misma referencia de antes | Abierta y desbloqueada |

Las salas guardan asociaciones direccionales. `TryOpen` modifica el estado en la instancia de Door, visible desde ambas asociaciones.

### E2 — Diagnose movement that mutates state too early

El fragmento hipotético modifica la ubicación antes de consultar la puerta. Si se mueve al jugador de Gallery a Storage y consulta EAST en Storage, la búsqueda pierde la puerta del paso, que en Storage está asociada con WEST. Si se detectara otro bloqueo en destino, podría devolver `false` con el jugador ya desplazado. El ternario también omite los recíprocos NORTH/SOUTH.

Tras validar la dirección y obtener un destino existente, el orden corregido es:

```csharp
Door? door = CurrentRoom.GetDoor(direction);
if (door is not null && !door.IsOpen)
{
    message = $"The {door.Name} is closed. You cannot pass.";
    return false;
}

ReturnDirection = Room.GetReciprocalDirection(direction);
CurrentRoom = destination;
```

| Estado comprobado | Sala | Retorno | Resultado |
|---|---|---|---|
| Después de moverse desde Entrance | Gallery | WEST | EAST exitoso |
| Después del siguiente EAST con puerta cerrada | Gallery, misma referencia | WEST | `false`; aviso de puerta cerrada |

El fragmento incorrecto se analizó sin incorporarlo al juego.

### E3 — Distinguish a compatible Key from a lookalike

Se crearon dos instancias con el mismo nombre y descripción. Solo la primera era la referencia que la puerta requería.

```mermaid
flowchart LR
    D["Iron Door._requiredKey"] --> A["Item Iron Key · instancia compatible"]
    B["Player.Inventory"] --> C["Item Iron Key · instancia parecida"]
    B -->|"después del segundo TAKE"| A
```

| Llaves portadas antes de OPEN | Resultado observado | Estado del inventario después |
|---|---|---|
| Solo la instancia parecida | `false`; Iron Door sigue cerrada y bloqueada | Conservó la referencia de la instancia parecida |
| Instancia parecida y la compatible | `true`; Iron Door se desbloqueó y abrió | Conservó las dos referencias originales en el mismo orden |

### Inspecciones con breakpoints

Se ejecutó el juego con el depurador de C# de VS Code. Un ejecutable temporal fuera del repositorio suministró la entrada a `Program.Main`. Los breakpoints se retiraron tras la sesión.

| Punto de inspección | Estado observado |
|---|---|
| `Player.TryMove` en el retorno por puerta cerrada | El destino candidato era Storage, pero `player.CurrentRoom == gallery` dio `true`, `ReturnDirection` seguía en WEST e Iron Door seguía cerrada y bloqueada. |
| `Door.TryOpen`, después de buscar la llave sin portarla | `_requiredKey.Name` era Iron Key, `carriesKey = false` e inventario vacío. Tras retornar, la puerta conservó `IsLocked = true` e `IsOpen = false`. |
| `Door.TryOpen`, después de buscar la llave portada | `carriesKey = true`, el inventario tenía Lamp e Iron Key y `player.Inventory[1] == _requiredKey` dio `true`. Antes de la transición, la puerta aún estaba cerrada y bloqueada. |
| Después de OPEN exitoso en `OpenCommand.Execute` | `IsLocked = false` e `IsOpen = true`. La llave original seguía en `player.Inventory[1]`. Las consultas Gallery EAST y Storage WEST devolvieron la misma referencia de Iron Door y desde Storage se observó abierta. |

### Checkpoint de Lesson 06

- Storage iluminada está al este de Gallery. Sus asociaciones EAST/WEST apuntan a una sola Iron Door.
- Iron Key se coloca en Archive con Brass Token. La apertura comprueba identidad, conserva la llave y mantiene el invariante de que una puerta abierta está desbloqueada.
- TryMove comprueba la puerta antes de actualizar ubicación o retorno. OPEN se despacha por ICommand, con sintaxis antes del Grue y búsqueda de puerta después.
- `ShowRoom(Player)` mantiene el control de iluminación y muestra estados de puertas visibles aunque no haya objetos sueltos.
- Las pruebas de estado, identidad, comandos y movimiento pasan junto con las regresiones heredadas.

## Evidencia de Lesson 07

Fuente del profesor — Levers and World-State v3.6.0, revisión 2026.12.03.1, y Capstone Instructions v1.2.3.

- `main` estaba limpia y coincidía con `origin/main` en `1c55430`. El historial incluía Lessons 01–06. La compilación inicial terminó con 0 errores y 0 advertencias y las 57 pruebas heredadas pasaron.
- En `lesson-07`, `dotnet build` terminó con 0 errores y 0 advertencias. `dotnet test` aprobó 65 casos, con 0 fallos y 0 omitidos. Se añadieron seis pruebas en `LeverTests` y dos en `GrueCommandTests`. Las 57 heredadas quedaron intactas.
- `dotnet run --project src/AdventureGame` completó la ruta del profesor desde la recogida de Lamp y la llave hasta Workshop y el regreso por la Iron Door que seguía abierta.
- Las excepciones heredadas del Grue se aplican a la retirada real, la reactivación de Lamp y el control de sesión QUIT. Ninguna permite un INTERACT bien formado en oscuridad. La secuencia de reconocimiento, sintaxis, peligro y ejecución quedó intacta.

### Ocho escenarios manuales

| Caso | Evidencia observada |
|---|---|
| M1 — Paso inicialmente inaccesible | LOOK en Storage mostró NORTH como `(none)` y Lever inactiva. GO NORTH informó que no había salida; el jugador permaneció en Storage. |
| M2 — Activar y recorrer | INTERACT anunció el nuevo paso. LOOK mostró NORTH hacia Workshop y Lever activada. GO NORTH entró en Workshop; su salida SOUTH permitió volver a Storage. |
| M3 — Repetición | Tras volver, INTERACT informó que la palanca ya había abierto el paso. LOOK conservó Workshop al norte y el estado activado. |
| M4 — Objetivos sin interacción local | INTERACT IRON DOOR en Gallery e INTERACT MICROPHONE en Storage dieron el rechazo normal. LOOK confirmó que la puerta y el paso conservaron su estado respectivo. |
| M5 — Mecanismo no coleccionable | TAKE LEVER informó que no había tal objeto coleccionable. INVENTORY mostró Lamp e Iron Key y no mostró Lever. |
| M6 — Sintaxis y retirada segura | INTERACT sin argumento en Archive oscuro recibió un aviso de sintaxis. GO SOUTH regresó a Gallery y QUIT terminó normalmente. |
| M7 — Precedencia del Grue | INTERACT LEVER e INTERACT MICROPHONE en sesiones independientes desde Archive oscuro produjeron narración y derrota, sin aviso de búsqueda local ni activación. |
| M8 — Puerta y llave tras la activación | GO WEST volvió a Gallery por Iron Door abierta. INVENTORY conservó Iron Key; GO EAST volvió a Storage sin otro OPEN y el nuevo paso seguía disponible. |

Se verificaron la búsqueda local y el rechazo remoto de Lever, la aceptación de espacios y mayúsculas mixtas, la inclusión de INTERACT en las tres ayudas y el cierre normal por EOF. Un montaje auxiliar con Lever en una sala oscura emitió solo el aviso de oscuridad.

### E1 — Trace persistent Room references

```mermaid
flowchart LR
    subgraph Before["Antes"]
      L1["Lever original · Direction NORTH"] -->|Source| S1["Storage original"]
      L1 -->|Destination| W1["Workshop original"]
      S1 -->|North| N1["null"]
      W1 -->|South| N2["null"]
    end
    subgraph After["Después"]
      L2["Misma Lever · Direction NORTH"] -->|Source| S2["Misma Storage"]
      L2 -->|Destination| W2["Misma Workshop"]
      S2 -->|North| W2
      W2 -->|South| S2
    end
```

| Referencia o estado | Antes | Después |
|---|---|---|
| Lever.Source | Storage original | Misma Storage |
| Lever.Destination | Workshop original | Misma Workshop |
| Lever.Direction | NORTH | NORTH |
| Storage.North | null | Workshop original |
| Workshop.South | null | Storage original |
| Lever.IsActivated | false | true |
| Jugador e inventario | Storage y referencias portadas | Misma ubicación e inventario |

La prueba del profesor y el montaje directo comprobaron los dos enlaces por identidad. La palanca es un mecanismo situado en Storage: pide a Room que conecte dos habitaciones existentes y permanece fuera de `Room.Items` e inventario.

### E2 — Diagnose inconsistent activation state

El fragmento incorrecto escribe `_activated = true` antes de llamar a `Room.Connect`. Si una salida está ocupada, `Connect` lanza una excepción antes de escribir los enlaces; esa bandera seguiría indicando activación y un reintento podría dar un falso aviso de paso ya abierto. El fragmento no se incorporó a producción.

Orden corregido:

1. Consultar `ReferenceEquals(Source.GetNeighbor(Direction), Destination)`.
2. Si la conexión pretendida existe, dar el aviso de repetición y devolver `false`.
3. Pedir a `Source.Connect(Direction, Destination)` que valide y conecte ambos lados. Solo tras su retorno normal, informar que se abrió el paso. El estado se deriva de la referencia resultante.

| Montaje aislado | Antes del intento | Resultado observado | Estado derivado después |
|---|---|---|---|
| NORTH de Storage ocupada | Storage.North → Existing; Existing.South → Storage; Workshop.South = null | `InvalidOperationException`; ninguna referencia cambió | `false` |
| SOUTH de Workshop ocupada | Storage.North = null; Workshop.South → Other; Other.North → Workshop | `InvalidOperationException`; ninguna referencia cambió | `false` |
| Ambos extremos libres | Ambos enlaces null | Abrió ambos enlaces en el primer intento; el segundo devolvió `false` y conservó las referencias | `true` |

### E3 — Distinguish syntax from interaction validity

Cada condición se comprobó en una sesión de consola nueva, preparando el estado cuando la fila lo requería.

| Solicitud y estado inicial | Etapa alcanzada | Respuesta observada | ¿Cambió el grafo? |
|---|---|---|---|
| INTERACT en Archive oscuro | Validación de sintaxis | Pidió el nombre de un objeto; permitió SOUTH | No |
| INTERACT LEVER en Archive oscuro | Peligro central | Narración del intento y derrota | No |
| INTERACT MICROPHONE en Archive oscuro | Peligro central | Narración del intento y derrota, sin mensaje de objetivo ausente | No |
| INTERACT IRON DOOR en Gallery iluminada | Ejecución y búsqueda local | `You cannot interact with IRON DOOR here.` | No |
| INTERACT LEVER en Storage antes de activar | Ejecución y activación | Anunció el nuevo paso NORTH | Sí, añadió ambos enlaces |
| INTERACT LEVER en Storage ya activada | Ejecución y comprobación de repetición | Informó que el paso ya estaba abierto | No |

La sintaxis comprueba que haya nombre. La búsqueda local se hace después de la comprobación central de peligro.

### Inspecciones con breakpoints

Se ejecutó `Program.Main` con el depurador de C# de VS Code. Un ejecutable temporal fuera del repositorio suministró los comandos. Los breakpoints se retiraron tras las sesiones.

| Punto de inspección | Estado observado |
|---|---|
| Después de crear las salas, antes de instalar Lever | `storage.North == null` y `workshop.South == null` dieron `true`. |
| Después de instalar Lever, antes de crear Player | `storage.Levers.Count = 1` y `storage.Levers[0] == lever`. `Source` y `Destination` eran las instancias originales de Storage y Workshop. Dirección NORTH, ambos vecinos nulos e `IsActivated = false`. |
| En `InteractCommand.Execute`, antes y después de la primera activación | Los vecinos pasaron de nulos a `storage.North == workshop` y `workshop.South == storage`. `IsActivated` pasó de `false` a `true`. El jugador siguió en Storage con retorno WEST y las referencias originales de Lamp e Iron Key. Storage siguió sin Items e Iron Door abierta. |
| Antes y después de repetir, tras ir a Workshop y volver | Los enlaces y la referencia de Lever siguieron iguales. Tras el regreso, el retorno era NORTH y permaneció así durante la repetición. El inventario conservó ambas referencias. |
| INTERACT LEVER en oscuridad, sesión separada | En la narración del Grue y antes de su `break`, Storage NORTH y Workshop SOUTH seguían nulos, Lever inactiva y el jugador seguía en Archive con retorno SOUTH e inventario vacío. |

### Checkpoint de Lesson 07

- Workshop iluminada existe desde el inicio y se mantiene desconectada hasta la primera activación.
- `Room.Levers` es de solo lectura, acepta nombres locales distintos y rechaza nulos, nombres vacíos y nombres duplicados sin distinguir mayúsculas. El mapa contiene una sola Lever en Storage.
- `Connect` crea los enlaces recíprocos de las salas originales y rechaza conflictos. La activación se deriva de la conexión.
- INTERACT usa ICommand y el flujo heredado de sintaxis, peligro y ejecución. La vista de mecanismos respeta la iluminación.
- Las ocho pruebas nuevas y los escenarios verificaron identidad, repetición, colocación, localización, movimiento y regresiones. `Player.TryMove` permaneció intacto.

## Evidencia de Lesson 08

Fuente del profesor — Goblins v3.8.1, revisión 2026.12.03.1, y Capstone Instructions v1.2.3.

- `main` estaba limpia y coincidía con `origin/main` en `8f30252`. El historial incluía Lessons 01–07. La compilación inicial terminó con 0 errores y 0 advertencias y pasaron las 65 pruebas heredadas.
- En `lesson-08`, `dotnet build` terminó con 0 errores y 0 advertencias. `dotnet test` aprobó 76 casos, con 0 fallos y 0 omitidos. Los ocho casos de `GoblinTests` incluyen dos filas del caso parametrizado. Se añadieron tres pruebas de consola y se conservaron intactas las 65 heredadas.
- `dotnet run --project src/AdventureGame` ejecutó la ruta completa con Lamp, Iron Key, Iron Door y Lever. Workshop mostró al Goblin. El primer ataque hirió al jugador y se completó la retirada a Storage y el cierre voluntario.
- El ejemplo de `TryMove` repite la tabla de direcciones recíprocas. Se conservó `Room.GetReciprocalDirection`, ya usada por la implementación heredada, después de superar las mismas validaciones. El significado de las cuatro direcciones y la firma anterior se conservan.

### Siete escenarios manuales

| Caso | Resultado observado |
|---|---|
| M1 — Primer encuentro | LOOK en Workshop mostró al Goblin y la salida EAST hacia Inner Hall. GO EAST hizo fallar el movimiento, hirió al jugador y conservó Workshop y el retorno SOUTH. |
| M2 — Registro de la criatura | En una prueba directa, el Goblin sin registrar devolvió `false` y el jugador siguió Healthy. Tras colocar la misma referencia, devolvió `true` al bloquear EAST y dejó al jugador Wounded, sin moverlo. Un Goblin distinto con el mismo nombre y dirección no pudo atacar en su lugar. |
| M3 — Goblin oculto | `ShowRoom(new Player(darkRoom))` mostró solo el aviso de oscuridad. El Goblin original siguió registrado para EAST. |
| M4 — Encuentro terminal | En sesión nueva, el primer EAST hirió y mostró la permanencia en Workshop. El segundo imprimió la derrota. No hubo mensaje normal de permanencia después de la derrota y no se procesaron QUIT ni LOOK posteriores. |
| M5 — Retirada estando herido | En sesión nueva, tras el primer ataque, SOUTH movió al jugador a Storage. LOOK y QUIT funcionaron. En la traza de dominio, la salud siguió Wounded y el retorno pasó a NORTH. |
| M6 — Comandos sin ataque | En sesión nueva, llegar a Workshop, usar LOOK e INVENTORY y salir por SOUTH no provocó ataque. El inventario mostró Iron Key. |
| M7 — Oscuridad y regresiones | En una sesión nueva, GO UP en Archive oscuro provocó al Grue antes del aviso normal de dirección. En otras sesiones, SOUTH fue seguro y se verificaron Lamp, Iron Door, Lever, la transferencia de Iron Key y QUIT. |

Una prueba directa con una puerta cerrada y el Goblin en la misma salida confirmó que la puerta bloquea sin herir. Un recorrido adicional confirmó que la herida persiste al salir de Workshop y que volver y reintentar EAST causa derrota. También se verificaron GO malformado en oscuridad y cierre por EOF.

### E1 — Trace state after an unsuccessful movement

Se usó la firma original de `TryMove` y se verificaron los siguientes estados con llamadas de dominio. La retirada corresponde a una ejecución separada que se detuvo después del primer ataque.

| Operación | Antes | Retorno de TryMove | Mensaje observado | Después: Health / IsDefeated | Después: CurrentRoom / ReturnDirection |
|---|---|---|---|---|---|
| Inicio | — | — | — | Healthy / false | Workshop / SOUTH |
| Primer EAST | Healthy / false; Workshop / SOUTH | false | The Goblin blocks your path and strikes you. You are Wounded. | Wounded / false | Workshop / SOUTH |
| Segundo EAST | Wounded / false; Workshop / SOUTH | false | The Goblin attacks again. You have been defeated. | Defeated / true | Workshop / SOUTH |
| SOUTH tras solo el primer ataque | Wounded / false; Workshop / SOUTH | true | You move SOUTH to Storage. | Wounded / false | Storage / NORTH |

Ambos fallos conservan la referencia de ubicación y la dirección de retorno. Solo cambia la salud. La retirada sin guardia modifica la ubicación y el retorno, y preserva la herida.

### E2 — Repair a misplaced guard check

El fragmento incorrecto asigna el destino antes de buscar el guardia. En Workshop EAST, la búsqueda se haría en Inner Hall en vez de en Workshop y podría saltarse al guardia. Incluso si la consulta encontrara otro guardia, se devolvería un fallo después de haber movido al jugador. El WEST fijo tampoco representa todas las direcciones recíprocas.

Después de validar dirección, vecino y puerta, el fragmento corregido deja la consulta y el ataque antes de modificar el movimiento:

```csharp
Goblin? guard = CurrentRoom.FindGuard(direction);

if (guard is not null && guard.TryBlockPassage(this, direction, out message, out fatalEncounter))
{
    return false;
}

ReturnDirection = Room.GetReciprocalDirection(direction);
CurrentRoom = destination;
```

La prueba `GuardedMovement_WoundsThenDefeatsWithoutMoving` pasó. La primera llamada falló, hirió y conservó Workshop y SOUTH, como confirmó la traza de E1. El fragmento incorrecto se analizó sin incorporarlo a producción.

### E3 — Compare two outcomes from the same Player condition

Para cada fila se preparó un jugador Wounded en Workshop con retorno SOUTH. Las variantes EAST y SOUTH se verificaron en sesiones separadas; LOOK e INVENTORY se verificaron por separado en consola y mediante llamadas de dominio que comprobaron la condición.

| Comando | ¿Responde el Goblin? | Movimiento | Health / IsDefeated | ¿Sigue la sesión? |
|---|---|---|---|---|
| GO SOUTH | No | Sí, a Storage; retorno NORTH | Wounded / false | Sí |
| GO EAST | Sí | Fallo; Workshop y SOUTH se conservan | Defeated / true | No |
| LOOK | No | Sin movimiento; muestra Workshop y Goblin | Wounded / false | Sí |
| INVENTORY | No | Sin movimiento; muestra los objetos portados | Wounded / false | Sí |

Program reconoce y valida el comando, aplica el peligro inicial y despacha por ICommand. GoCommand pide a Player que se mueva. Player verifica salida y puerta, Room encuentra al guardia y el Goblin confirma su registro antes de pedir el cambio de salud a Player. GoCommand emite el resultado. LOOK e INVENTORY llegan a las funciones de visualización y Program termina la sesión al detectar `IsDefeated`.

### Inspecciones con breakpoints

Se ejecutó `Program.Main` en VS Code con el depurador de C# y se usó un ejecutable temporal externo para suministrar la entrada. Cada escenario terminal se inició por separado. Los breakpoints se retiraron al terminar.

| Punto observado | Valores inspeccionados |
|---|---|
| Primer EAST, antes del ataque y al volver a `Player.TryMove` | Healthy → Wounded. `IsDefeated = false`, `fatalEncounter = false`, Workshop y SOUTH permanecieron. |
| Segundo EAST, antes del ataque y al volver a `Player.TryMove` | Wounded → Defeated. `IsDefeated = true`, `fatalEncounter = true`, Workshop y SOUTH permanecieron. |
| SOUTH de retirada tras la primera herida | Tras actualizar el movimiento, el estado permaneció Wounded, `IsDefeated = false`, Storage y NORTH. |
| `Goblin.TryBlockPassage` sin registrar | `FindGuard("EAST") == null` dio `true`. La ejecución alcanzó el rechazo anterior al ataque, con Healthy, `IsDefeated = false` y `fatalEncounter = false`. |
| Grue en Archive oscuro | Tras `Defeat()` y al llegar al control compartido, Health era Defeated, `IsDefeated = true`, Archive y SOUTH. `interrupted = true` confirmó que se omitió el despacho normal. |

### Checkpoint de Lesson 08

- Inner Hall está iluminada y unida a Workshop EAST. La única instancia de Goblin del mapa guarda esa salida y la ruta Storage–Workshop sigue dependiendo de Lever.
- Player conserva una sola condición encapsulada con `IsDefeated` derivado y mantiene la firma original de `TryMove`.
- Room guarda y valida las referencias de Goblin; la búsqueda por nombre o dirección no modifica el mundo.
- Goblin aplica heridas y derrota solo en la salida registrada. GO omite el aviso de permanencia después de un ataque fatal. Program termina tanto por Grue como por Goblin.
- La vista de criaturas conserva el control de iluminación. Las pruebas nuevas y heredadas verifican el alcance de la lección.

## Evidencia de Lesson 09

Fuentes del profesor — Potions and Weapons v1.8.0, revisión 2026.12.03.1, y Capstone Instructions v1.2.3.

- `main` estaba limpia y coincidía con `origin/main` en `73a121e`. Conservaba los commits de Lessons 01–08. La compilación inicial terminó con 0 errores y 0 advertencias; pasaron las 76 pruebas heredadas.
- En `lesson-09`, `dotnet build` terminó con 0 errores y 0 advertencias. `dotnet test` aprobó 87 casos, con 0 fallos y 0 omitidos. Se añadieron siete casos de ItemUseTests y cuatro de GrueCommandTests. La única modificación heredada fue la cadena esperada para USE malformado indicada por el profesor.
- `dotnet run --project src/AdventureGame` completó la ruta de herida, recuperación, derrota del Goblin y entrada a Inner Hall. Goblin y `Player.TryMove` permanecieron intactos.
- El tercer escenario se titula «Weapon without target», pero las instrucciones de esa fila nombran un objetivo ausente en Storage. Se verificaron ambas variantes: Weapon sin nombre de objetivo pide un Goblin, y Weapon con objetivo remoto da el aviso de falta de coincidencia.

### Siete escenarios manuales

| Caso | Resultado observado |
|---|---|
| M1 — Herida, recuperación y derrota del Goblin | EAST hirió sin mover al jugador. USE POTION restableció Healthy y el inventario dejó de listar Potion. USE WEAPON ON GOBLIN quitó al guardia y EAST entró en Inner Hall. Weapon seguía portada. |
| M2 — Potion estando Healthy | El juego informó que el jugador ya estaba Healthy. INVENTORY conservó Potion. |
| M3 — Weapon y objetivo ausente | USE WEAPON ON GOBLIN en Storage dio el mensaje de falta de coincidencia y Weapon siguió portada. En Workshop, USE WEAPON sin objetivo pidió un nombre y conservó al Goblin. |
| M4 — Repetición de Weapon | El primer uso derrotó al Goblin. El segundo informó que no había un Goblin coincidente; LOOK dejó de mostrarlo y EAST funcionó. |
| M5 — Objeto ordinario o ausente | Old Coin dio el mensaje de uso incompatible. Microphone dio el mensaje normal de objeto no portado. |
| M6 — Lamp y Grue | En Archive, apagar la última luz anunció oscuridad y USE LAMP restauró la luz sin volver a mostrar la sala hasta LOOK. En otra sesión, USE POTION sin luz causó derrota antes del aviso normal de posesión. |
| M7 — Regresión de Door, Lever y movimiento | Se recorrió Iron Door, se activó la palanca, se derrotó al Goblin y se cruzó EAST. Se regresó por Workshop y Storage a Gallery y se conservó Iron Key. |

Se verificaron también ON con mayúsculas mixtas, nombres de varias palabras, el rechazo seguro de ON omitido de un lado o repetido, el rechazo de objetivos en Lamp y Potion con luz y el ataque del Grue si se intenta usar una Lamp apagada con objetivo en oscuridad.

### E1 — Trace four virtual calls

Traza directa mediante una sola llamada `Item.TryUse` para un jugador Wounded de Workshop que lleva los cuatro objetos. Workshop estaba iluminada y tenía su Goblin registrado.

| Orden | Tipo estático → tipo real | Método y operación siguiente | Booleano | Cambio observado |
|---|---|---|---|---|
| Lamp | Item → Lamp | `Lamp.TryUse` → `Toggle` | true | Lamp encendida; salud Wounded e inventario de cuatro referencias. |
| Old Coin | Item → Item | `Item.TryUse` → mensaje de uso incompatible | false | Salud Wounded e inventario intactos. |
| Potion | Item → Potion | `Potion.TryUse` → `Player.TryRecoverWithPotion` | true | Wounded → Healthy; Potion eliminada e inventario de tres referencias. |
| Weapon | Item → Weapon | `Weapon.TryUse` → `Room.FindGoblin`, `Room.RemoveGoblin` | true | Goblin retirado; salud Healthy e inventario de tres referencias. |

El despacho virtual usa el tipo real del objeto referenciado. UseCommand conserva el mismo punto de llamada para los cuatro, y solo Potion se consume.

### E2 — Diagnose a broken Potion transition

El fragmento hipotético cambia la salud antes de validar la posesión y el estado Wounded. Si falta la Potion, ignora el fallo de DROP y anuncia una recuperación. Si el jugador está Healthy, puede quitarle un objeto sin que haya recuperación. Al buscar por nombre, DROP puede mover un objeto homónimo. Además, DROP deposita la referencia en la sala, en conflicto con el consumo. El fragmento se analizó sin incorporarlo a producción.

| Estado antes, comprobado con otra Potion homónima portada | Booleano | Estado observado después |
|---|---|---|
| Wounded, Potion exacta portada | true | Healthy; se retira únicamente la seleccionada. La homónima sigue portada; la consumida no está en la sala. |
| Healthy, Potion exacta portada | false | Healthy; se conservan las dos referencias. |
| Wounded, Potion exacta en la sala | false | Wounded; la seleccionada sigue en la sala y la homónima en el inventario. |

Secuencia corregida: validar que la referencia sea no nula, localizar su índice por identidad, exigir Wounded, retirar exactamente ese índice del inventario y finalmente cambiar la salud a Healthy. Ninguna operación coloca la Potion consumida en la sala.

### E3 — Explain traversal after defeating the Goblin

Antes de USE:

```mermaid
flowchart LR
    P["Player"] -->|"CurrentRoom"| W["Workshop original"]
    P -->|"Inventory"| A["Weapon original"]
    W -->|"Goblins"| G["Goblin guardia EAST"]
    W <-->|"EAST / WEST"| H["Inner Hall original"]
```

Después de USE y antes de moverse:

```mermaid
flowchart LR
    P["Mismo Player · misma salud"] -->|"CurrentRoom"| W["Misma Workshop"]
    P -->|"Inventory"| A["Misma Weapon"]
    W -->|"Goblins"| E["Colección vacía; Goblin retirado"]
    W <-->|"EAST / WEST, misma conexión"| H["Mismo Inner Hall"]
```

UseCommand selecciona la Weapon portada; Weapon busca el Goblin por nombre en la sala del jugador y delega la eliminación a Room. Room posee la colección de Goblins y retira la referencia seleccionada. El segundo USE devuelve false y el aviso de falta de coincidencia. Salud, inventario y enlace de salas permanecen iguales.

GO EAST usa el TryMove heredado. EAST es válida, su vecino es el Inner Hall original, la puerta no impide el paso y `FindGuard(EAST)` devuelve null. El movimiento devolvió true, actualizó CurrentRoom a ese mismo Inner Hall y fijó ReturnDirection a WEST. No se creó ningún enlace durante USE.

### Inspecciones con breakpoints

Se ejecutó `Program.Main` en VS Code con un ejecutable temporal externo que suministró los comandos. Los breakpoints se retiraron al terminar.

| Punto inspeccionado | Valores observados |
|---|---|
| `UseCommand.Execute`, llamada `selectedItem.TryUse` | La variable está declarada como `Item`. Al hacer Step Into para Lamp, Old Coin, Potion y Weapon, el depurador entró en `Lamp.TryUse`, `Item.TryUse`, `Potion.TryUse` y `Weapon.TryUse`, respectivamente. |
| `Player.TryRecoverWithPotion`, antes y después de retirar el índice | `this.Carries(potion)` pasó de `true` a `false`; Health de Wounded a Healthy. `workshop.FindItem("Potion") == null` dio `true` antes y después. |
| `Weapon.TryUse`, tras seleccionar al Goblin y después de retirarlo | `Room.Goblins.Count` pasó de 1 a 0 y la referencia seleccionada dejó de ser el guardia EAST. `player.Carries(this)` siguió en `true`, Health siguió Healthy y `workshop.East == innerHall` dio `true` en ambos puntos. |

### Checkpoint de Lesson 09

- Item expone TryUse virtual. Lamp, Potion y Weapon lo sobrescriben y UseCommand delega por referencia de Item.
- Carries consulta identidad y Player valida salud y pertenencia antes de consumir una Potion.
- Weapon retira solo al Goblin local seleccionado, preserva salud e inventario y deja transitable la conexión existente.
- Weapon se coloca en Storage y Potion en Workshop. Las pruebas y la ruta de consola comprobaron el uso especializado y las regresiones.
- Se conservan Lamp.Toggle, la visibilidad, la precedencia del Grue y las interfaces de navegación y comandos heredadas.

## Evidencia de Lesson 10

- `main` limpia en `ed856b923fa254a341e82723fe4cb097fca5f19c`, igual a `origin/main` local y al SHA consultado en GitHub con `git ls-remote`. Las ramas Lesson 01–09 se conservan y sus puntas estaban integradas en esa base.
- Antes de crear `lesson-10`, `dotnet build` dio 0 errores y 0 advertencias y `dotnet test` aprobó 87 de 87, con 0 omitidas. Después de implementar, el build volvió a dar 0 errores y 0 advertencias y pasaron 98 de 98, con 0 fallos y 0 omitidas.
- Las 11 pruebas nuevas son siete en `TreasureChestTests`, una en `InteractableTests` y tres en `GrueCommandTests`. En las heredadas se cambiaron las llamadas a la API de mecanismos y el tipo del cast de colección. Las operaciones concretas de Lever y sus aserciones se conservaron.
- Se ejecutó `dotnet run --project src/AdventureGame` con la ruta V. Las demás sesiones de consola usaron la compilación verificada y entrada redirigida a `dotnet run --no-build --project src/AdventureGame`.

### Escenarios de Lesson 10

| Escenario | Prueba | Observación |
|---|---|---|
| 01 | Cofre cerrado y TAKE prematuro | `OPEN TREASURE CHEST` pidió su llave aun con Iron Key. `TAKE TREASURE` informó que no había TREASURE e Inner Hall siguió mostrando Chest Key y el cofre cerrado. |
| 02 | Llave, apertura y repetición | Se observó una liberación seguida de `The Treasure Chest is already open.`. LOOK mostró una entrada `Items: Treasure` e INVENTORY incluyó Chest Key. |
| 03 | Victory | Continuación de M02. `You take the Treasure.` precedió a `You recovered the Treasure. Victory!`. El QUIT enviado después quedó sin procesar y la salida terminó sin otro prompt. |
| 04 | Apertura sin Victory | LOOK mostró Treasure y el cofre abierto. QUIT produjo `You leave the dungeon.` sin Victory. |
| 05 | Identidad y ubicación | La prueba `Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer` verificó la referencia de origen, el único elemento de Room.Items y la posesión del mismo objeto después de TAKE. La misma secuencia se observó en el depurador. Véase E1. |
| 06 | Oscuridad y precedencia | OPEN bien formado produjo la narración del intento y derrota por Grue, sin búsqueda normal ni QUIT posterior. OPEN sin argumento dio ayuda y permitió volver a Gallery. |
| 07 | Salida inválida | `There is no exit NORTH from Entrance.` seguido por `You remain in Entrance.`. |
| 08 | Retirada segura | Archive ocultó sus contenidos. SOUTH llevó de vuelta a Gallery sin Grue. |
| 09 | Pérdida y recuperación de luz | Se observó el apagado normal, `The room falls dark.`, el reencendido seguro y el retorno a Gallery. |
| 10 | Transferencia de inventario | Old Coin apareció en INVENTORY después de TAKE y volvió a Items de Gallery después de DROP y LOOK. |
| 11 | Derrota por Goblin | El primer ataque dejó al jugador herido en Workshop. El segundo emitió `The Goblin attacks again. You have been defeated.`. QUIT no se procesó. |
| 12 | Terminación voluntaria | QUIT desde Entrance imprimió `You leave the dungeon.` y terminó. |

### Rutas ejecutadas

Cada fila empieza en una sesión nueva. Las flechas separan las entradas. `[LEVER]` corresponde a la secuencia siguiente:

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
```

`[HALL]` ejecuta `[LEVER]` y continúa con:

```text
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
```

| Ejecución | Entradas |
|---|---|
| M01 | `[HALL] → OPEN TREASURE CHEST → TAKE TREASURE → LOOK → QUIT` |
| M02–03 | `[HALL] → TAKE CHEST KEY → OPEN TREASURE CHEST → OPEN TREASURE CHEST → LOOK → INVENTORY → TAKE TREASURE → QUIT` |
| M04 | `[HALL] → TAKE CHEST KEY → OPEN TREASURE CHEST → LOOK → QUIT` |
| M06a | `GO EAST → GO NORTH → OPEN TREASURE CHEST → QUIT` |
| M06b | `GO EAST → GO NORTH → OPEN → GO SOUTH → QUIT` |
| M07 | `GO NORTH → QUIT` |
| M08 | `GO EAST → GO NORTH → GO SOUTH → QUIT` |
| M09 | `GO EAST → TAKE LAMP → USE LAMP → GO NORTH → USE LAMP → USE LAMP → GO SOUTH → QUIT` |
| M10 | `GO EAST → TAKE OLD COIN → INVENTORY → DROP OLD COIN → LOOK → QUIT` |
| M11 | `[LEVER] → GO NORTH → GO EAST → GO EAST → QUIT` |
| M12 | `QUIT` |
| V | `[HALL] → OPEN TREASURE CHEST → TAKE CHEST KEY → OPEN TREASURE CHEST → LOOK → TAKE TREASURE` |
| G1 | `GO EAST → GO EAST → OPEN IRON DOOR → TAKE LAMP → GO NORTH → FLY NORTH → LOOK EXTRA → USE LAMP → LOOK → OPEN OAK DOOR → GO WEST → GO EAST → DROP LAMP → LOOK → USE LAMP → TAKE LAMP → GO SOUTH → TAKE OLD COIN → TAKE COPPER RING → INVENTORY → DROP OLD COIN → GO WEST → GO EAST → TAKE OLD COIN → QUIT` |
| G2 | `GO EAST → TAKE LAMP → USE LAMP → DROP LAMP → GO NORTH → TAKE BRASS TOKEN → QUIT` |
| G3 | `GO EAST → TAKE LAMP → USE LAMP → GO NORTH → OPEN OAK DOOR → USE LAMP → GO WEST → QUIT` |
| G4 | `GO EAST → TAKE LAMP → USE LAMP → GO NORTH → OPEN OAK DOOR → GO WEST → TAKE SPARE LAMP → GO EAST → USE SPARE LAMP → USE LAMP → DROP LAMP → USE SPARE LAMP → TAKE LAMP → QUIT` |
| G5 | `GO EAST → TAKE LAMP → USE LAMP → GO NORTH → OPEN OAK DOOR → GO WEST → TAKE SPARE LAMP → GO EAST → USE SPARE LAMP → USE LAMP → DROP LAMP → USE SPARE LAMP → USE LAMP → QUIT` |
| G6 | `GO EAST → GO NORTH → QUIT` |
| G7 | `GO EAST → TAKE LAMP → USE LAMP → GO NORTH → TAKE IRON KEY → GO SOUTH → OPEN IRON DOOR → GO EAST → GO WEST → OPEN IRON DOOR → GO EAST → GO NORTH → TAKE LEVER → OPEN LEVER → USE WEAPON → TAKE WEAPON → USE WEAPON → USE WEAPON ON TROLL → USE LAMP ON LEVER → USE ON GOBLIN → USE WEAPON ON GOBLIN ON TROLL → GO UP → INTERACT LEVER → INTERACT LEVER → GO NORTH → TAKE POTION → USE POTION ON GOBLIN → USE POTION → INVENTORY → USE WEAPON ON GOBLIN → GO EAST → GO WEST → LOOK → GO SOUTH → LOOK → GO NORTH → GO EAST → oPeN TrEaSuRe ChEsT → QUIT` |

La ruta V incluye la herida en Workshop, la curación y el acceso a Inner Hall. La salida final observada fue:

```text
  Items: Treasure
  Container: Treasure Chest (open)
> You take the Treasure.
You recovered the Treasure. Victory!
```

### Revisión de la demostración del GDD

| Sección | Evidencia ejecutada |
|---|---|
| 9.1 Aventura exitosa | G1 comprobó el bloqueo de Iron Door, el rechazo sin llave, la lámpara, el inventario múltiple y Oak Door sin llave. G7 comprobó el paso por Iron Door, Lever y Potion conservada estando Healthy. V y M01–03 comprobaron herida, curación, Goblin retirado, Chest Key, liberación y Victory. |
| 9.2 Oscuridad | M06 y M08–09 comprobaron retirada, pérdida y recuperación de luz y OPEN interrumpido. G1 comprobó reactivación sin redibujar hasta LOOK, iluminación al soltar Lamp encendida, rechazo de USE mientras está en el suelo y recogida. G2 dejó la lámpara activa en Gallery e interrumpió TAKE BRASS TOKEN en Archive antes de la transferencia. G3 abrió Oak Door y cayó ante el Grue al intentar WEST después de haber entrado por SOUTH y apagado Lamp. G4 y G5 dejaron Lamp apagada en Archive con ayuda de Spare Lamp y comprobaron que TAKE/USE de Lamp disparan derrota sin ejecutar su operación normal. |
| 9.3 Derrota por Goblin | M11 registró los dos ataques y el fin de la partida en el segundo. |
| 9.4 Comandos e interacciones | M01–02, M06b, G1 y G7 cubrieron los rechazos y repeticiones. G7 usó `oPeN TrEaSuRe ChEsT`, probó los rechazos de Weapon, Lamp y Potion, intentó recoger Lever y repitió INTERACT. |
| 9.5 Persistencia | M10 y G1 observaron el ciclo de Old Coin. G7 volvió a cruzar Iron Door y la conexión de Lever, regresó a Workshop sin el Goblin y usó su salida EAST otra vez. |
| 9.6 QUIT | M12 y G6 cerraron voluntariamente en luz y oscuridad, respectivamente. |

El mapa añade Annex al oeste de Archive para satisfacer los recorridos del GDD. Oak Door empieza cerrada sin llave y, una vez abierta, ofrece una salida distinta de la entrada desde Gallery. Spare Lamp proporciona la segunda fuente de luz necesaria para dejar Lamp apagada en Archive antes de apagar la última fuente. Las conexiones y ubicaciones heredadas conservan su ruta.

### E1 — Una referencia de Treasure en tres ubicaciones

`T` representa la instancia creada en Main. `K` representa Chest Key. El primer diagrama se toma tras recoger K y antes del OPEN válido.

```mermaid
flowchart LR
  subgraph S1["Antes de OPEN válido"]
    C1["Chest.ContainedTreasure"] --> T1["T"]
    I1["Player.Inventory"] --> K1["K"]
    R1["Room.Items sin T"]
    P1["Carries(T) = false"]
  end
  subgraph S2["Después de OPEN"]
    C2["Chest.ContainedTreasure = null"]
    R2["Room.Items"] --> T2["T"]
    I2["Player.Inventory"] --> K2["K"]
    P2["Carries(T) = false"]
  end
  subgraph S3["Después de TAKE"]
    C3["Chest.ContainedTreasure = null"]
    R3["Room.Items sin T"]
    I3["Player.Inventory"] --> T3["T"]
    I3 --> K3["K"]
    P3["Carries(T) = true"]
  end
  T1 -. misma referencia .-> T2
  T2 -. misma referencia .-> T3
```

Se comprobaron las tres posiciones por identidad en `Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer`. Antes de recoger K, está en Inner Hall.Items. OPEN mueve T a la sala y limpia la referencia de contención. Crear un Item nuevo en OPEN dejaría el objetivo de Main fuera del inventario incluso al recoger la copia.

### E2 — Diagnóstico de una liberación doble

El ejemplo defectuoso del profesor omite la validación de la llave compatible, libera un objeto en cada OPEN y deja el Treasure original en el cofre. El método corregido es [TreasureChest.TryOpen](src/AdventureGame/TreasureChest.cs). Comprueba primero IsOpen, valida la posesión exacta de la llave y verifica que haya una referencia que liberar. Coloca la referencia original antes de limpiar el campo y cambiar el estado. Si falla la colocación, esas mutaciones todavía no han ocurrido.

| Estado inicial | Intento de OPEN | Devuelve | Ubicación resultante de T |
|---|---|---|---|
| Cerrado, T contenido | Sin llave | false | Chest |
| Cerrado, T contenido | Iron Key o llave homónima | false | Chest |
| Cerrado, T contenido | Con Chest Key portada | true | Inner Hall.Items, una sola vez |
| Abierto, T liberado | Repetir OPEN | false | Inner Hall.Items, misma referencia |

Las pruebas de Chest cubrieron la llave ausente, la llave homónima, el éxito, la repetición y la identidad. M01 observó el rechazo con Iron Key y M02 observó la repetición.

### E3 — Reconocimiento de Victory

| Decisión | Bandera escrita por TakeCommand | Consulta de Program |
|---|---|---|
| Identificar el objetivo | TakeCommand necesitaría recibir la referencia T y comprobar una transferencia exitosa antes de asignar la bandera. Una comparación por nombre aceptaría el señuelo. | `player.Carries(treasure)` comprueba identidad usando el objeto de Main. |
| Estado | La bandera duplica un hecho de Inventory y podría quedar desfasada si otra operación cambia la posesión o si se asigna tras un TAKE fallido. | La consulta refleja el inventario después de cada operación que llega a ejecutarse. |
| Interrupción por Grue | La asignación dependería de mantenerla dentro de la ruta ejecutada después del peligro. | El Grue impide Execute y el control de derrota termina la sesión antes de consultar Victory. |

Program controla el fin de la sesión. Con cofre cerrado o abierto, `Carries(T)` sigue siendo false hasta que TAKE transfiere T. La derrota se comprueba primero. La prueba `VictoryCondition_RequiresTheDesignatedTreasureReference` pasó con un Item homónimo y M04 confirmó que abrir sin tomar mantiene el juego activo.

### Inspecciones con breakpoints

Se depuró el `Program.Main` real en VS Code con un ejecutable temporal externo que solo alimentó los comandos de M02–03. Los breakpoints condicionales se alcanzaron en `selected.Execute(player, target)` y `if (player.Carries(treasure))`. Las comparaciones siguientes se evaluaron en esas pausas y se retiraron los breakpoints al terminar.

| Pausa | IsLocked | IsOpen | ContainedTreasure == treasure | FindItem("Treasure") == treasure | Carries(treasure) | Carries(chestKey) |
|---|---|---|---|---|---|---|
| Antes del OPEN válido | true | false | true | false | false | true |
| Después del OPEN válido | false | true | false | true | false | true |
| Antes y después de repetir OPEN | false | true | false | true | false | true |
| Antes de TAKE | false | true | false | true | false | true |
| Después de TAKE, antes del mensaje de Victory | false | true | false | false | true | true |

### Checkpoint de Lesson 10

- `Room.Chest` registra el cofre y Chest controla su estado. `IOpenable` invoca Door o TreasureChest según el objeto que devuelve la búsqueda local. El movimiento conserva `GetDoor(direction)`.
- `Room.Interactables` es de solo lectura. `InteractCommand` busca localmente y `Lever.TryInteract` delega en el `TryActivate` heredado, que sigue disponible para llamadas directas.
- `ShowRoom(Player)` conserva un único control de visibilidad, también para el cofre. El orden de juego sigue siendo sintaxis, Grue, ejecución, derrota, posesión de Treasure.
- TAKE conserva su responsabilidad de transferencia. Program comparte el fin por derrota entre Goblin y Grue y reconoce Victory por la referencia de inventario, sin bandera persistente.
- La verificación del clon público se completó tras integrar el PR #13.

## Evidencia del bonus MAP

El Capstone pide demostrar y explicar MAP. El GDD v1.7.0 define las reglas aplicables. El bonus no añade un identificador oficial al GDD.

| Requisitos relacionados | Evidencia ejecutable en [MapCommandTests.cs](tests/AdventureGame.Tests/MapCommandTests.cs) | Resultado observado |
|---|---|---|
| AGB-FR-001, 003, 004, 014–016 | `MixedCaseMap_TracksMovementAndHidesUnvisitedRooms`, `BothDoors_ReflectOpeningAndBlockedMovement` | El marcador sigue al jugador. Oak Door e Iron Door pasan de X y L a O. |
| AGB-FR-017, AGB-RULE-003 | `Lever_AddsNorthExitBeforeWorkshopIsExplored` | Aparece la conexión norte tras activar Lever y persiste al regresar. |
| AGB-FR-005–007, 024, AGB-NFR-002, 003, 006 | `DarkRetreat_DoesNotDiscoverArchiveOrItsDoor`, `Darkness_RejectsArgumentsThenInterruptsValidMap`, `ReactivatedAndDroppedLamp_AllowMapping` | La retirada a oscuras conserva el destino desconocido. MAP EXTRA se rechaza y MAP sin luz causa derrota antes del dibujo. La lámpara activa permite consultar el mapa. |
| AGB-RULE-001, 003, AGB-FR-020–023 | `RepeatedMap_PreservesPlayerAndWorldReferences`, `MapDuringAdventure_AllowsHealingAndVictory` | Consultas sucesivas conservan posición, regreso, salud, inventario y enlaces. La ruta termina en Victory. |
| AGB-NFR-001, 004, 005 | [Secuencia de consola](README.MD#map-y-demo-video), [Program.Main](src/AdventureGame/Program.cs), [MapCommand](src/AdventureGame/MapCommand.cs) | Ejecución local de la secuencia hasta `You recovered the Treasure. Victory!` |

Verificación local en `bonus-map` sobre `b20600b`. `dotnet build` produjo 0 errores y 0 advertencias. `dotnet test` aprobó 106 casos (98 originales y 8 nuevos), sin fallos ni omisiones. Para aislar los nuevos usa `dotnet test --filter FullyQualifiedName~MapCommandTests`.

## Verificación del clon público

AGB-NFR-005 queda VERIFIED. Las 36 filas del GDD están verificadas.

Se clonó [main en el merge del PR #13](https://github.com/Gabriel2330/AdventureGame/commit/88ca8f5e494d6165329ead6d01e8f0ba2e3111a5) por HTTPS sin autenticación en un directorio temporal independiente. Se leyeron `README.MD` y `RTM.MD`. El primer intento en un entorno restringido produjo advertencias de acceso a NuGet y al directorio del SDK. Con esos accesos habilitados y .NET SDK 10.0.400 se repitió la verificación en el mismo clon.

- `dotnet restore` completó la restauración de ambos proyectos.
- `dotnet build` terminó con 0 errores y 0 advertencias.
- `dotnet test` aprobó 106/106 pruebas, con 0 fallidas y 0 omitidas.
- `dotnet run --project src/AdventureGame` ejecutó la [secuencia del README](README.MD#map-y-demo-video). Las nueve consultas MAP mostraron la posición, los cambios de las puertas y la conexión norte tras activar Lever. La partida terminó con `You recovered the Treasure. Victory!`.
- `git status -sb` mostró `## main...origin/main` sin cambios en el clon.
