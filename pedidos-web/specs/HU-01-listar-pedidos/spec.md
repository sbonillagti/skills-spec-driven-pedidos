# HU-01 · Listar pedidos con filtros

## Historia de usuario

Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.

## Objetivo

Que el vendedor pueda consultar desde el navegador los pedidos que le interesan sin entrar al sistema actual, combinando filtros por cliente (código o nombre), estado y rango de fechas sobre los 45 pedidos de ejemplo de `PedidosEjemplo.cs`. Hoy la API solo permite consultar un pedido por id (`GET api/pedidos/{id}`).

## Reglas de negocio

- **RN-01** · Todos los filtros son opcionales y se combinan: un pedido aparece solo si cumple todos los filtros enviados.
- **RN-02** · Filtro por código de cliente: coincide si el código del cliente empieza con el valor enviado, sin distinguir mayúsculas ni minúsculas (`c00` coincide con `C004`).
- **RN-03** · Filtro por nombre de cliente: coincide si el nombre del cliente empieza con el valor enviado, sin distinguir mayúsculas ni minúsculas (`dist` coincide con `Distribuidora Monteverde`). No ignora tildes (`panaderia` no coincide con `Panadería Don Pepe`). Es un parámetro distinto del código.
- **RN-04** · Filtro por estado: los estados válidos son los de `EnumEstadoPedido` (Pendiente, Confirmado, Despachado, Cancelado).
  - El estado se debe enviar como número.
  - Si llega un estado que no existe, la API responde el error `Pedido.EstadoInvalido`.
- **RN-05** · Filtro por rango de fechas sobre la fecha del pedido (`DateOnly`).
  - El rango de fechas debe ser inclusivo.
  - Se puede enviar solo una de las dos fechas.
  - Si «desde» es posterior a «hasta», la API responde el error `Pedido.FechasInvertidas`.
- **RN-06** · Paginación.
  - Tamaño de página de 5 registros.
  - Si no se envía `pagina`, se usa la página 1.
  - La respuesta devuelve, además de los pedidos, la página actual (`pagina`) y el total de pedidos que cumplen los filtros (`totalRegistros`).
- **RN-07** · Orden.
  - El orden de los resultados es por nombre del cliente ascendente y, para el mismo cliente, por fecha ascendente.
- **RN-08** · Sin filtros.
  - Una consulta sin ningún filtro lista todos los pedidos (paginados).
- **RN-09** · Texto vacío en filtros de cliente.
  - Un código o nombre vacío o con solo espacios se ignora.
- **RN-10** · Varios errores.
  - Si la consulta tiene varios errores, se devuelven todos juntos, en este orden: página, estado, fechas.

## Criterios de aceptación

Todos parten de los 45 pedidos de ejemplo de `PedidosEjemplo.cs`. Las cantidades son el total de pedidos que cumplen los filtros (antes de paginar) y los ids se listan sin implicar orden, salvo cuando el criterio dice «en este orden».

- **CA-01** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004`, entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.
- **CA-02** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `c004` (minúsculas), entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.
- **CA-03** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C00`, entonces recibo los 45 pedidos.
- **CA-04** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `dist`, entonces recibo exactamente 5 pedidos de Distribuidora Monteverde: ids 7, 15, 23, 31 y 39.
- **CA-05** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `monteverde` (texto que está en medio del nombre), entonces recibo una lista vacía (0 pedidos).
- **CA-06** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C00` y nombre de cliente `lib`, entonces recibo exactamente 5 pedidos de Librería Cervantes: ids 8, 16, 24, 32 y 40.
- **CA-07** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004` y estado Despachado, entonces recibo exactamente 2 pedidos: ids 31 y 39.
- **CA-08** · Dado los 45 pedidos de ejemplo, cuando filtro desde 2026-10-02 hasta 2026-10-30, entonces recibo exactamente 14 pedidos: ids 17 al 30.
- **CA-09** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004` desde 2026-10-02 hasta 2026-10-30, entonces recibo exactamente 1 pedido: id 23.
- **CA-10** · Dado los 45 pedidos de ejemplo, cuando filtro por estado `3` (Despachado), entonces recibo exactamente 15 pedidos: ids 3, 4, 8, 12, 13, 17, 21, 22, 26, 30, 31, 35, 39, 40 y 44.
- **CA-11** · Dado los 45 pedidos de ejemplo, cuando filtro por estado `9`, entonces recibo Fail con el error `Pedido.EstadoInvalido` (Validacion, HTTP 400).
- **CA-12** · Dado los 45 pedidos de ejemplo, cuando filtro desde 2026-10-01 hasta 2026-10-31, entonces recibo exactamente 16 pedidos: ids 16 al 31, incluidos el id 16 (1 oct) y el id 31 (31 oct).
- **CA-13** · Dado los 45 pedidos de ejemplo, cuando filtro solo desde 2026-11-20, entonces recibo exactamente 5 pedidos: ids 41 al 45.
- **CA-14** · Dado los 45 pedidos de ejemplo, cuando filtro solo hasta 2026-09-05, entonces recibo exactamente 3 pedidos: ids 1, 2 y 3.
- **CA-15** · Dado los 45 pedidos de ejemplo, cuando filtro desde 2026-10-31 hasta 2026-10-01, entonces recibo Fail con el error `Pedido.FechasInvertidas` (Validacion, HTTP 400).
- **CA-16** · Dado los 45 pedidos de ejemplo, cuando listo sin filtros y sin enviar página, entonces recibo la página 1 con totalRegistros 45 y 5 pedidos en este orden: ids 7, 15, 23, 31 y 39.
- **CA-17** · Dado los 45 pedidos de ejemplo, cuando listo sin filtros la página 3, entonces recibo 5 pedidos de Ferretería El Roble en este orden: ids 4, 12, 20, 28 y 36.
- **CA-18** · Dado los 45 pedidos de ejemplo, cuando listo sin filtros la página 20, entonces recibo 0 pedidos y totalRegistros 45.
- **CA-19** · Dado los 45 pedidos de ejemplo, cuando listo la página 0, entonces recibo Fail con el error `Pedido.PaginacionInvalida` (Validacion, HTTP 400).
- **CA-20** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente con solo espacios, entonces el filtro se ignora y recibo totalRegistros 45.
- **CA-21** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `PANADERÍA`, entonces recibo exactamente 6 pedidos: ids 1, 9, 17, 25, 33 y 41.
- **CA-22** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `panaderia` (sin tilde), entonces recibo una lista vacía (0 pedidos).
- **CA-23** · Dado los 45 pedidos de ejemplo, cuando listo la página 0 con estado `9` desde 2026-10-31 hasta 2026-10-01, entonces recibo Fail con 3 errores en este orden: `Pedido.PaginacionInvalida`, `Pedido.EstadoInvalido` y `Pedido.FechasInvertidas`.

## Ejemplos de entrada y salida

Contrato: `GET api/pedidos` con los parámetros de consulta opcionales `codigoCliente`, `nombreCliente`, `estado` (número de `EnumEstadoPedido`), `desde`, `hasta` (formato `yyyy-MM-dd`) y `pagina`. La respuesta exitosa trae `pedidos`, `pagina` y `totalRegistros`; cada pedido tiene los campos de `PedidoDto`.

Ejemplo exitoso (CA-09):

```text
GET api/pedidos?codigoCliente=C004&desde=2026-10-02&hasta=2026-10-30&pagina=1

HTTP 200
{
  "pedidos": [
    { "id": 23, "codigoCliente": "C004", "nombreCliente": "Distribuidora Monteverde",
      "codigoVendedor": "V03", "fecha": "2026-10-15", "estado": "Cancelado", "total": 389197.75 }
  ],
  "pagina": 1,
  "totalRegistros": 1
}
```

Ejemplo sin resultados (CA-05):

```text
GET api/pedidos?nombreCliente=monteverde&pagina=1

HTTP 200
{ "pedidos": [], "pagina": 1, "totalRegistros": 0 }
```

Ejemplo de página mayor que la última:

```text
GET api/pedidos?pagina=20

HTTP 200
{ "pedidos": [], "pagina": 20, "totalRegistros": 45 }
```

Ejemplo de error por fechas invertidas:

```text
GET api/pedidos?desde=2026-10-31&hasta=2026-10-01&pagina=1

HTTP 400
{ "title": "La fecha desde no puede ser posterior a la fecha hasta.", "status": 400,
  "codigo": "Pedido.FechasInvertidas",
  "errores": [ { "codigo": "Pedido.FechasInvertidas",
                 "mensaje": "La fecha desde no puede ser posterior a la fecha hasta." } ] }
```

Ejemplo de error por estado inexistente:

```text
GET api/pedidos?estado=9&pagina=1

HTTP 400
{ "title": "El estado indicado no existe.", "status": 400, "codigo": "Pedido.EstadoInvalido",
  "errores": [ { "codigo": "Pedido.EstadoInvalido", "mensaje": "El estado indicado no existe." } ] }
```

Ejemplo de error por página inválida:

```text
GET api/pedidos?pagina=0

HTTP 400
{ "title": "La página debe ser mayor o igual a 1.", "status": 400, "codigo": "Pedido.PaginacionInvalida",
  "errores": [ { "codigo": "Pedido.PaginacionInvalida", "mensaje": "La página debe ser mayor o igual a 1." } ] }
```

Ejemplo con varios errores (CA-23):

```text
GET api/pedidos?pagina=0&estado=9&desde=2026-10-31&hasta=2026-10-01

HTTP 400
{
  "title": "La consulta tiene errores de validación.",
  "status": 400,
  "codigo": "Pedido.PaginacionInvalida",
  "errores": [
    { "codigo": "Pedido.PaginacionInvalida", "mensaje": "La página debe ser mayor o igual a 1." },
    { "codigo": "Pedido.EstadoInvalido", "mensaje": "El estado indicado no existe." },
    { "codigo": "Pedido.FechasInvertidas", "mensaje": "La fecha desde no puede ser posterior a la fecha hasta." }
  ]
}
```

## Errores esperados

Formato: ProblemDetails con `codigo` (el del primer error) y la lista `errores` (`codigo` y `mensaje` de cada error). Con un solo error, `title` es su mensaje; con varios, `title` es «La consulta tiene errores de validación.». Los errores nuevos son de tipo `EnumTipoError.Validacion` → HTTP 400.

| Código | Mensaje | Cuándo |
|---|---|---|
| `Pedido.EstadoInvalido` | El estado indicado no existe. | `estado` no es un valor de `EnumEstadoPedido` (por ejemplo `9`). |
| `Pedido.FechasInvertidas` | La fecha desde no puede ser posterior a la fecha hasta. | Se envían `desde` y `hasta`, y `desde` es posterior a `hasta`. |
| `Pedido.PaginacionInvalida` | La página debe ser mayor o igual a 1. | `pagina` es 0 o negativa. |

No son errores: una página mayor que la última (HTTP 200 con lista vacía y `totalRegistros`) ni una búsqueda sin coincidencias (HTTP 200 con lista vacía).

## Fuera de alcance

- Asume que únicamente se desarrolla lo que está explicitamente definido.
- Que cada vendedor vea solo sus pedidos: requiere autenticación, que hoy no existe. El listado muestra todos los pedidos.
- El portal web: el desplegable de estados (RN-04) y la alerta de fechas invertidas (RN-05). La API cubre su parte con `Pedido.EstadoInvalido` y `Pedido.FechasInvertidas`.
- Formatos inválidos (`estado=abc`, una fecha mal escrita): reciben el 400 estándar de ASP.NET, sin `codigo`.

## Preguntas abiertas

- Ninguna.