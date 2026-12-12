# Adventure Game

Juego de aventura por consola desarrollado en las Lessons 01–10 de COMP2400. El objetivo es recoger el Treasure de Inner Hall.

## Compilar, probar y ejecutar

Requisitos: Git y el SDK de .NET 10. La verificación local usó el SDK 10.0.400. Desde una terminal con acceso al repositorio:

```powershell
git clone --branch main https://github.com/Gabriel2330/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/AdventureGame
```

El clon de main en b20600b contiene las 98 pruebas originales. Para probar MAP antes de su publicación, usa la copia local de bonus-map desde dotnet restore. Con el bonus se esperan 106 pruebas. Una vez integrado en main, el clon anterior también incluirá MAP.

Para generar y ejecutar una publicación local desde la raíz del repositorio:

```powershell
dotnet publish src/AdventureGame -c Release -o ./bin/publish
dotnet ./bin/publish/AdventureGame.dll
```

## Demostración

Consulta los [escenarios reproducibles y la evidencia del GDD](RTM.MD#evidencia-de-lesson-10). Las sesiones empiezan en Entrance. Introduce un comando por línea. `LOOK` muestra la sala si hay luz, `INVENTORY` muestra los objetos portados y `QUIT` termina la sesión.

## MAP y Demo Video

`MAP` acepta mayúsculas o minúsculas y se usa sin argumentos. El norte queda arriba. `@` señala tu posición y `[?]` indica una salida conocida hacia una sala aún sin explorar con luz. Las líneas unen salas. En ellas, `L` indica una puerta cerrada con llave, `X` una cerrada sin llave y `O` una abierta. Una conexión puede estar vigilada por un Goblin. El mapa omite criaturas, objetos y descripciones.

Esta secuencia muestra el bonus hasta Victory. Para la demostración completa del GDD, incluye también los escenarios de la RTM.

```text
MAP
GO EAST
MAP
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
MAP
OPEN OAK DOOR
MAP
GO WEST
GO EAST
GO SOUTH
OPEN IRON DOOR
MAP
GO EAST
TAKE WEAPON
MAP
INTERACT LEVER
MAP
GO NORTH
GO EAST
MAP
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
MAP
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```

Compara Oak Door antes y después de abrirla (`X` cambia a `O`) y luego Iron Door (`L` cambia a `O`). En Storage, observa cómo aparece una línea al norte hacia `[?]` al activar Lever. El intento de salir hacia el este bajo vigilancia deja `@` en Workshop. Tras vencer al Goblin, el marcador avanza a Inner Hall.

En otra partida, prueba la precedencia del Grue.

```text
GO EAST
GO NORTH
MAP EXTRA
MAP
```

La sintaxis incorrecta se rechaza sin peligro. El siguiente intento válido termina la partida sin mostrar el mapa (AGB-FR-006).

## Code Walkthrough de MAP

1. En [Program.Main](src/AdventureGame/Program.cs), localiza el mundo y la lista de `ICommand`. Cada partida crea un conjunto de referencias a salas. Al comenzar cada turno, `HasLight` determina si se recuerda la sala actual. Esto incluye la luz de una lámpara en el suelo y evita registrar una visita a oscuras.
2. Sigue `NormalizeInput`, la separación del verbo y `FindCommand`. El despacho polimórfico llama a [MapCommand.HasValidArguments](src/AdventureGame/MapCommand.cs). Un argumento extra devuelve el control al bucle antes de evaluar peligros.
3. Sin luz, `Main` llama a `DescribeInterruptedAttempt` y aplica la derrota sin ejecutar `Execute`. Con luz, `Execute` imprime el mapa sin alterar al jugador ni al mundo.
4. En `Draw`, sigue la cola desde la sala actual. El recorrido en anchura consulta `Room.GetNeighbor` y `GetDoor` en cada dibujo. Las salas ocupan coordenadas pares y las conexiones quedan entre ellas. El conjunto local `placed` evita recorrer dos veces la misma sala. El recorrido se detiene en cada destino desconocido. La cuadrícula supone la distribución cardinal sin solapamientos del juego actual.
5. `PrintGrid` alinea las etiquetas. Al regresar a `Main`, se comprueban derrota y posesión del Treasure antes del siguiente turno. Como segundo ciclo, sigue `INTERACT LEVER` hasta `Room.Connect` y vuelve a mostrar el mapa.

Usa estos puntos como guía visual y explica el código con tus propias palabras.
