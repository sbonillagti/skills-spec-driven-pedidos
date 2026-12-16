# AGENTS.md · Pedidos Web

## Proyecto
Portal web de pedidos para vendedores: API REST en ASP.NET Core (.NET 10) con Clean Architecture.
Los datos son de ejemplo y viven en memoria (45 pedidos en `PedidosEjemplo.cs`); no hay base de datos.

## Comandos
Desde la carpeta `pedidos-web/`:
- Compilar: `dotnet build` (las advertencias son errores: `TreatWarningsAsErrors`).
- Testear: `dotnet test`
- Ejecutar la API: `dotnet run --project src/PedidosWeb.API` (escucha en http://localhost:5080).

## Arquitectura
- Dependencias: Domain ← Application ← Infrastructure; la API referencia Application e Infrastructure.
- Domain: entidades y enums. Application: servicios, DTOs, `Result` y errores. Infrastructure: repositorios en memoria. API: controllers delgados.
- Nombres en español; los enums llevan el prefijo `Enum` (`EnumEstadoPedido`, `EnumTipoError`).
- Dinero con `decimal`; fechas con `DateOnly`.
- Los servicios devuelven `Result` / `Result<T>`; los errores esperables van con `Result.Fail`, no con excepciones.
- Errores centralizados en `Application/Messages/` (`PedidoErrores`), con código `Pedido.Xxx` y un `EnumTipoError`.
- El controller solo traduce el `Result` a HTTP con `ResultadoHttpHelper`: ProblemDetails con `codigo` y la lista `errores` (Validacion → 400, NoEncontrado → 404, Conflicto → 409).
- Las versiones de los paquetes NuGet se declaran en `Directory.Packages.props`.

## Tests
- xUnit en `tests/PedidosWeb.UnitTests/`; se prueban los servicios de Application, no los controllers.
- Fakes escritos a mano (`Common/PedidoRepositoryFake.cs`); sin librerías de mocks.
- Nombre: `Metodo_Escenario_Resultado`. Los errores se comparan con la constante de `PedidoErrores`, nunca con texto literal.

## Seguridad
- Nunca secretos, claves, tokens ni cadenas de conexión en el código.

## Reglas de trabajo
- Toda funcionalidad parte de una spec aprobada en `specs/<historia>/spec.md`.
- Un test xUnit por criterio de aceptación.
- No hacer commit sin tests en verde.
- Antes de desarrollar, proponer la solución y esperar la aprobación del desarrollador.
- No asumir funcionalidades: lo que no está en la spec no se construye.
- El agente nunca hace commits ni PRs: los hace el desarrollador.
- Con la solución aprobada, el agente puede editar archivos y ejecutar `dotnet build`, `dotnet test` y `dotnet run` sin preguntar.
- Preguntar antes de cualquier cambio que altere el resultado acordado o que actúe sobre el equipo fuera del proyecto (instalar software, cambiar configuración del sistema, borrar archivos).