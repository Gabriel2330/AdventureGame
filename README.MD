# Adventure Game

Juego de aventura por consola desarrollado en las Lessons 01–10 de COMP2400. El objetivo es recoger el Treasure de Inner Hall.

## Compilar, probar y ejecutar

Requisitos: Git y el SDK de .NET 10. La verificación local usó el SDK 10.0.400. Desde una terminal con acceso al repositorio:

```powershell
git clone --branch lesson-10 https://github.com/Gabriel2330/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/AdventureGame
```

El ejemplo selecciona la rama de entrega Lesson 10. El resultado esperado es 98 pruebas aprobadas.

Para generar y ejecutar una publicación local desde la raíz del repositorio:

```powershell
dotnet publish src/AdventureGame -c Release -o ./bin/publish
dotnet ./bin/publish/AdventureGame.dll
```

## Demostración

Consulta los [escenarios reproducibles y la evidencia del GDD](RTM.MD#evidencia-de-lesson-10). Las sesiones empiezan en Entrance. Introduce un comando por línea. `LOOK` muestra la sala si hay luz, `INVENTORY` muestra los objetos portados y `QUIT` termina la sesión.
