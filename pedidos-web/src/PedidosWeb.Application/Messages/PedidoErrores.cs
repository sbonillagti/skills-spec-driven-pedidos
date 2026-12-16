using PedidosWeb.Application.Common.Results;

namespace PedidosWeb.Application.Messages;

/// <summary>
/// Errores de negocio de la funcionalidad de pedidos.
/// </summary>
public static class PedidoErrores
{
    public static readonly Error NoEncontrado = new(
        "Pedido.NoEncontrado",
        "El pedido solicitado no existe.",
        EnumTipoError.NoEncontrado);

    public static readonly Error EstadoInvalido = new(
        "Pedido.EstadoInvalido",
        "El estado indicado no existe.",
        EnumTipoError.Validacion);

    public static readonly Error FechasInvertidas = new(
        "Pedido.FechasInvertidas",
        "La fecha desde no puede ser posterior a la fecha hasta.",
        EnumTipoError.Validacion);

    public static readonly Error PaginacionInvalida = new(
        "Pedido.PaginacionInvalida",
        "La página debe ser mayor o igual a 1.",
        EnumTipoError.Validacion);
}
