# HU-01 · Listar pedidos con filtros

## Historia de usuario

Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.

## Objetivo

Que el vendedor pueda consultar desde el navegador los pedidos que le interesan sin entrar al sistema actual, combinando filtros por cliente (código o nombre), estado y rango de fechas sobre los 45 pedidos de ejemplo de `PedidosEjemplo.cs`. Hoy la API solo permite consultar un pedido por id (`GET api/pedidos/{id}`).

## Reglas de negocio

- **RN-01** · Todos los filtros son opcionales y se combinan: un pedido aparece solo si cumple todos los filtros enviados.
- **RN-02** · Filtro por código de cliente: coincide si el código del cliente empieza con el valor enviado, sin distinguir mayúsculas ni minúsculas (`c00` coincide con `C004`).
- **RN-03** · Filtro por nombre de cliente: coincide si el nombre del cliente empieza con el valor enviado, sin distinguir mayúsculas ni minúsculas (`dist` coincide con `Distribuidora Monteverde`). Es un parámetro distinto del código.
- **RN-04** · Filtro por estado: los estados válidos son los de `EnumEstadoPedido` (Pendiente, Confirmado, Despachado, Cancelado).
  - El estado se debe enviar como número.
  - Un estado que no existe no debería aparecer en la lista desplegable de filtro.
- **RN-05** · Filtro por rango de fechas sobre la fecha del pedido (`DateOnly`).
  - El rango de fechas debe ser inclusivo.
  - Si se puede enviar solo una de las dos fechas.
  - Si «desde» es posterior a «hasta» se debe generar una alerta e impedir la consulta.
- **RN-06** · Paginación.
  - Tamaño de página de 5 registros.
  - La respuesta devuelve, además de los pedidos, la página actual (`pagina`) y el total de pedidos que cumplen los filtros (`totalRegistros`).
- **RN-07** · Orden.
  - El orden de los resultados debe ser por nombre ascendente.
- **RN-08** · Sin filtros.
  - Una consulta sin ningún filtro lista todos los pedidos (paginados).
- **RN-09** · Texto vacío en filtros de cliente.
  - Un código o nombre vacío o con solo espacios se ignora.

## Criterios de aceptación

Todos parten de los 45 pedidos de ejemplo de `PedidosEjemplo.cs`. Las cantidades son el total de pedidos que cumplen los filtros (antes de paginar) y los ids se listan sin implicar orden.

- **CA-01** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004`, entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.
- **CA-02** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `c004` (minúsculas), entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.
- **CA-03** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C00`, entonces recibo los 45 pedidos.
- **CA-04** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `dist`, entonces recibo exactamente 5 pedidos de Distribuidora Monteverde: ids 7, 15, 23, 31 y 39.
- **CA-05** · Dado los 45 pedidos de ejemplo, cuando filtro por nombre de cliente `monteverde` (texto que está en medio del nombre), entonces recibo una lista vacía (0 pedidos).
- **CA-06** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C00` y nombre de cliente `lib`, entonces recibo exactamente 5 pedidos de Librería Cervantes: ids 8, 16, 24, 32 y 40.
- **CA-07** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004` y estado Despachado, entonces recibo exactamente 2 pedidos: ids 31 y 39.
- **CA-08** · Dado los 45 pedidos de ejemplo, cuando filtro desde 2026-10-02 hasta 2026-10-30, entonces recibo exactamente 14 pedidos: ids 17 al 30.
- **CA-09** · Dado los 45 pedidos de ejemplo, cuando filtro por código de cliente `C004` desde 2026-10-02 hasta 2026-10-30, entonces recibo exactamente 1 pedido: id 23.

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
  "codigo": "Pedido.FechasInvertidas" }
```

Ejemplo de error por estado inexistente:

```text
GET api/pedidos?estado=9&pagina=1

HTTP 400
{ "title": "El estado indicado no existe.", "status": 400, "codigo": "Pedido.EstadoInvalido" }
```

Ejemplo de error por página inválida:

```text
GET api/pedidos?pagina=0

HTTP 400
{ "title": "La página debe ser mayor o igual a 1.", "status": 400, "codigo": "Pedido.PaginacionInvalida" }
```

## Errores esperados

| Código | Mensaje | Cuándo |
|---|---|---|
| `Pedido.EstadoInvalido` | El estado indicado no existe. | `estado` no es un valor de `EnumEstadoPedido` (por ejemplo `9`). |
| `Pedido.FechasInvertidas` | La fecha desde no puede ser posterior a la fecha hasta. | Se envían `desde` y `hasta`, y `desde` es posterior a `hasta`. |
| `Pedido.PaginacionInvalida` | La página debe ser mayor o igual a 1. | `pagina` es 0 o negativa. |

No son errores: una página mayor que la última (HTTP 200 con lista vacía y `totalRegistros`) ni una búsqueda sin coincidencias (HTTP 200 con lista vacía).

## Fuera de alcance

- Asume que únicamente se desarrolla lo que está explicitamente definido.

## Preguntas abiertas

- Los filtros de nombre no deben ignorar tildes.
- Un vendedor ve solo los pedidos suyos.