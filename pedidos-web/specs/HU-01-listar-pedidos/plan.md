# Plan · HU-01 Listar pedidos con filtros

## Contexto

Los vendedores necesitan listar pedidos desde el portal filtrando por cliente (código y nombre), estado y rango de fechas. Hoy la API solo tiene `GET api/pedidos/{id}`. La spec `specs/HU-01-listar-pedidos/spec.md` define las reglas (RN-01 a RN-09), 9 criterios (CA-01 a CA-09), el contrato y los tres errores nuevos. El resultado es un endpoint `GET api/pedidos` con la lógica en el servicio de Application y un test xUnit por criterio.

Decisiones tomadas al revisar el plan, que se escriben primero en la spec (paso 1):
- **RN-06:** si no se envía `pagina`, se usa la página 1.
- **RN-07:** el orden es por **nombre del cliente** ascendente y, para el mismo cliente, por fecha ascendente.
- **RN-03:** se le agrega «no ignora tildes», que hoy está en «Preguntas abiertas». Esa sección queda como «Ninguna».
- **Varios errores:** si la consulta trae varios errores, se devuelven todos juntos, en el orden `pagina` → `estado` → fechas.
- **Formato del 400:** toda respuesta de error mantiene `codigo` (el del primer error) y agrega la lista `errores` con `codigo` y `mensaje` de cada uno.
  - Con un solo error, `title` es su mensaje.
  - Con varios, `title` es «La consulta tiene errores de validación.».
  - El 404 de `GET api/pedidos/{id}` también agrega la lista: solo suma un campo.
- **Pasan a «Fuera de alcance»:**
  - Que el vendedor vea solo sus pedidos, hasta que exista autenticación.
  - El desplegable de estados (RN-04) y la alerta de fechas invertidas (RN-05): son del portal web. La API cubre su parte con `Pedido.EstadoInvalido` y `Pedido.FechasInvertidas`.
  - Los formatos inválidos (`estado=abc`, fecha mal escrita): reciben el 400 estándar de ASP.NET, sin `codigo`.
- **Datos de los tests:** el proyecto de tests referencia Infrastructure y usa `PedidosEjemplo.Todos`, que es la única fuente de los 45 pedidos.

## Enfoque

- **Repositorio:** devuelve todos los pedidos. El servicio valida, filtra, ordena y pagina en Application.
- **Validación:** el servicio acumula los errores (`pagina` < 1, `estado` no definido, `desde` > `hasta`). Si hay alguno, devuelve `Result<ListadoPedidosDto>.Fail(errores)`. No se lanzan excepciones.
- **`Result`:** se extiende para llevar una lista de errores (`Errores`). `Error` sigue existiendo y devuelve el primero, así que `ObtenerPorIdAsync` y sus tests no cambian.
- **Filtros de texto:**
  - Usan `StartsWith(valor, StringComparison.OrdinalIgnoreCase)`, que no distingue mayúsculas ni ignora tildes.
  - Un valor vacío o con solo espacios se ignora (RN-09).
  - Un valor con texto no se recorta.
- **Estado:** llega como `int?` y se valida con `Enum.IsDefined((EnumEstadoPedido)estado)`.
- **Fechas:** son `DateOnly?` e inclusivas, y se puede enviar solo una de las dos.
- **Orden:** `OrderBy(NombreCliente, StringComparer.InvariantCulture).ThenBy(Fecha)`, para que no dependa de la cultura de la máquina.
- **Paginación:** tamaño fijo de 5 (`TamanoPagina = 5` en el servicio). `TotalRegistros` se cuenta antes de paginar. Una página mayor que la última devuelve una lista vacía sin error.
- **Controller:** solo traduce el `Result` a HTTP con `ResultadoHttpHelper`, que arma el ProblemDetails con `codigo` y `errores`.

## Archivos afectados por capa

**Domain:** sin cambios.

**Application**
- `Common/Results/Result.cs`: se agrega `IReadOnlyList<Error> Errores`. `Error` pasa a ser el primero de la lista y conserva `MemberNotNullWhen`. Se agrega `Fail(IReadOnlyList<Error>)` en `Result` y `Result<T>`; `Fail(Error)` se mantiene.
- `Messages/PedidoErrores.cs`: se agregan `EstadoInvalido`, `FechasInvertidas` y `PaginacionInvalida`, de tipo `EnumTipoError.Validacion`.
- `DTOs/ListarPedidosRequest.cs` (nuevo): `CodigoCliente`, `NombreCliente`, `Estado` (`int?`), `Desde` y `Hasta` (`DateOnly?`), y `Pagina` (`int`, 1 por defecto).
- `DTOs/ListadoPedidosDto.cs` (nuevo): `Pedidos` (`IReadOnlyList<PedidoDto>`), `Pagina` y `TotalRegistros`.
- `Abstractions/Repositories/IPedidoRepository.cs`: se agrega `ObtenerTodosAsync(CancellationToken)`.
- `Services/Pedidos/IPedidoService.cs` y `PedidoService.cs`: se agrega `ListarAsync(ListarPedidosRequest, CancellationToken)`, que devuelve `Result<ListadoPedidosDto>` y reutiliza `PedidoMapper.ADto`.

**Infrastructure**
- `Repositories/PedidoRepository.cs`: se agrega `ObtenerTodosAsync`, que devuelve `PedidosEjemplo.Todos`.

**API**
- `Common/Helpers/ResultadoHttpHelper.cs`:
  - Nuevo `ProblemaDesdeErrores(controller, IReadOnlyList<Error>)`. El estado HTTP sale del tipo del primer error y arma `codigo` y `errores` con el formato de arriba.
  - `ProblemaDesdeError` lo reutiliza.
- `Pedidos/PedidosController.cs`:
  - Se agrega `[HttpGet] ListarAsync([FromQuery] ListarPedidosRequest, CancellationToken)`, con `ProducesResponseType` 200 (`ListadoPedidosDto`) y 400 (`ProblemDetails`).
  - `ObtenerPorIdAsync` no cambia.

**Tests**
- `PedidosWeb.UnitTests.csproj`: se agrega la referencia a `PedidosWeb.Infrastructure`.
- `Common/PedidoRepositoryFake.cs`: se agrega `ObtenerTodosAsync`.
- `Pedidos/PedidoServiceListarTests.cs` (nuevo):
  - Un `[Fact]` por criterio, con `// CA-xx`, contra `new PedidoService(new PedidoRepositoryFake(PedidosEjemplo.Todos))`.
  - Un helper privado recorre todas las páginas para comparar ids.
  - En los CA de error se verifican el `Codigo` contra la constante de `PedidoErrores` y `Tipo == EnumTipoError.Validacion`, que es lo que la API convierte en 400.

**Documentación**
- `specs/HU-01-listar-pedidos/spec.md`:
  - Las decisiones de arriba.
  - Los ejemplos de error con la lista `errores`, más un ejemplo con varios errores.
  - «Errores esperados» con el formato de varios errores.
  - Los criterios CA-10 a CA-23.
- `AGENTS.md` (una línea): la línea de ProblemDetails pasa a decir «con `codigo` y la lista `errores`».

## Criterios nuevos (CA-10 a CA-23) que se agregan a la spec

Todos parten de los 45 pedidos de ejemplo. Las cifras están verificadas contra `PedidosEjemplo.cs`.

| CA | Dado / Cuando | Entonces |
|---|---|---|
| CA-10 | estado `3` (Despachado) | 15 pedidos: 3, 4, 8, 12, 13, 17, 21, 22, 26, 30, 31, 35, 39, 40, 44 |
| CA-11 | estado `9` | `Fail` con `Pedido.EstadoInvalido` (Validacion, HTTP 400) |
| CA-12 | desde 2026-10-01 hasta 2026-10-31 | 16 pedidos: ids 16 al 31 (extremos incluidos) |
| CA-13 | solo desde 2026-11-20 | 5 pedidos: ids 41 al 45 |
| CA-14 | solo hasta 2026-09-05 | 3 pedidos: ids 1, 2 y 3 |
| CA-15 | desde 2026-10-31 hasta 2026-10-01 | `Fail` con `Pedido.FechasInvertidas` (Validacion, HTTP 400) |
| CA-16 | sin filtros y sin `pagina` | página 1, `totalRegistros` 45, en este orden: 7, 15, 23, 31, 39 |
| CA-17 | sin filtros, página 3 | en este orden: 4, 12, 20, 28, 36 (Ferretería El Roble, por fecha) |
| CA-18 | sin filtros, página 20 | 0 pedidos y `totalRegistros` 45 |
| CA-19 | página 0 | `Fail` con `Pedido.PaginacionInvalida` (Validacion, HTTP 400) |
| CA-20 | código de cliente `"   "` | se ignora: `totalRegistros` 45 |
| CA-21 | nombre de cliente `PANADERÍA` | 6 pedidos: 1, 9, 17, 25, 33, 41 |
| CA-22 | nombre de cliente `panaderia` (sin tilde) | lista vacía (0 pedidos) |
| CA-23 | página 0, estado 9 y desde 2026-10-31 hasta 2026-10-01 | `Fail` con 3 errores en este orden: `Pedido.PaginacionInvalida`, `Pedido.EstadoInvalido`, `Pedido.FechasInvertidas` |

## Tests por criterio (CA-01 a CA-23)

| CA | Test xUnit |
|---|---|
| CA-01 | `ListarAsync_CodigoClienteExacto_RetornaCincoPedidos` |
| CA-02 | `ListarAsync_CodigoClienteMinusculas_RetornaCincoPedidos` |
| CA-03 | `ListarAsync_CodigoClientePrefijo_RetornaTodos` |
| CA-04 | `ListarAsync_NombreClientePrefijo_RetornaPedidosDelCliente` |
| CA-05 | `ListarAsync_NombreClienteTextoIntermedio_RetornaVacio` |
| CA-06 | `ListarAsync_CodigoYNombreCliente_CombinaFiltros` |
| CA-07 | `ListarAsync_CodigoClienteYEstado_CombinaFiltros` |
| CA-08 | `ListarAsync_RangoFechas_RetornaPedidosDelRango` |
| CA-09 | `ListarAsync_CodigoClienteYRangoFechas_RetornaUnPedido` |
| CA-10 | `ListarAsync_Estado_RetornaPedidosDelEstado` |
| CA-11 | `ListarAsync_EstadoInexistente_RetornaFailEstadoInvalido` |
| CA-12 | `ListarAsync_RangoFechasExtremos_IncluyeExtremos` |
| CA-13 | `ListarAsync_SoloDesde_RetornaDesdeLaFecha` |
| CA-14 | `ListarAsync_SoloHasta_RetornaHastaLaFecha` |
| CA-15 | `ListarAsync_FechasInvertidas_RetornaFailFechasInvertidas` |
| CA-16 | `ListarAsync_SinFiltrosNiPagina_RetornaPrimeraPaginaOrdenada` |
| CA-17 | `ListarAsync_TerceraPagina_OrdenaPorNombreYFecha` |
| CA-18 | `ListarAsync_PaginaMayorQueLaUltima_RetornaVacioConTotal` |
| CA-19 | `ListarAsync_PaginaCero_RetornaFailPaginacionInvalida` |
| CA-20 | `ListarAsync_CodigoClienteSoloEspacios_SeIgnora` |
| CA-21 | `ListarAsync_NombreClienteMayusculasConTilde_RetornaPedidos` |
| CA-22 | `ListarAsync_NombreClienteSinTilde_RetornaVacio` |
| CA-23 | `ListarAsync_VariosErrores_RetornaTodosLosErrores` |

## Riesgos

- **Cambio en `Result` y en el helper:** es código compartido. Se mitiga manteniendo `Error` y `Fail(Error)`, para que `ObtenerPorIdAsync` y sus 2 tests no cambien. El 404 existente agrega el campo `errores`; es un cambio que solo suma.
- **Formato HTTP sin test automático:** el armado del ProblemDetails (`codigo` y `errores`) vive en la API, y según AGENTS.md no se testean controllers. Se verifica a mano con los ejemplos de la spec (ver Verificación).
- **Formatos inválidos fuera de alcance:** `estado=abc` o una fecha mal escrita reciben el 400 estándar de ASP.NET, sin `codigo`. Queda escrito en «Fuera de alcance».
- **Filtrado en memoria:** sirve con datos en memoria; con una base de datos real, el filtrado tendría que bajar al repositorio.
- **Referencia de tests a Infrastructure:** acopla los tests a los datos de ejemplo. Es una decisión aceptada: si cambian los datos, cambian también los CA.
- **`TreatWarningsAsErrors`:** cualquier advertencia de nullability rompe la compilación, así que los DTO nuevos inicializan sus colecciones y textos.
- **Sin paquetes nuevos:** no se agrega ningún NuGet.

## Pasos

1. **Spec y AGENTS.md:** escribir en `spec.md` las decisiones, los ejemplos y «Errores esperados» con `errores`, mover a «Fuera de alcance» lo que corresponde y agregar CA-10 a CA-23. Ajustar la línea de ProblemDetails en `AGENTS.md`.
2. **Application:** `Result` con `Errores`, errores en `PedidoErrores`, los dos DTO nuevos, `ObtenerTodosAsync` en `IPedidoRepository` y `ListarAsync` en el servicio. Ejecutar `dotnet build`.
3. **Infrastructure:** `ObtenerTodosAsync` en `PedidoRepository`. Ejecutar `dotnet build`.
4. **Tests:** referencia a Infrastructure, `ObtenerTodosAsync` en el fake y los 23 tests con `// CA-xx`. Ejecutar `dotnet test`.
5. **API:** `ProblemaDesdeErrores` en el helper y el endpoint `ListarAsync` en el controller. Ejecutar `dotnet build` y `dotnet test`.
6. **Plan:** guardar este plan aprobado en `specs/HU-01-listar-pedidos/plan.md`.
7. **Commit:** preparar los archivos del commit y el mensaje. El commit lo crea el desarrollador.

## Verificación

- `dotnet build` sin advertencias y `dotnet test` en verde: los 2 tests existentes y los 23 nuevos.
- Prueba de mutación de la guía: cambiar `<=` por `<` en la comparación de `Hasta` hace fallar CA-12. Después se revierte.
- `dotnet run --project src/PedidosWeb.API` y probar los ejemplos de la spec contra `http://localhost:5080`, incluido el de varios errores y el 404 de `api/pedidos/99` (con `codigo` y `errores`). Al final se detiene la API.
- Recorrer la tabla CA → test y confirmar que cada CA tiene su test y su comentario `// CA-xx`.
