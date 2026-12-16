namespace PedidosWeb.Application.DTOs;

/// <summary>
/// Filtros y página para listar pedidos. Todos los filtros son opcionales y se combinan.
/// </summary>
public sealed class ListarPedidosRequest
{
    /// <summary>
    /// Inicio del código del cliente, sin distinguir mayúsculas.
    /// </summary>
    public string? CodigoCliente { get; set; }

    /// <summary>
    /// Inicio del nombre del cliente, sin distinguir mayúsculas y sin ignorar tildes.
    /// </summary>
    public string? NombreCliente { get; set; }

    /// <summary>
    /// Valor numérico de EnumEstadoPedido.
    /// </summary>
    public int? Estado { get; set; }

    /// <summary>
    /// Fecha inicial del rango, inclusiva.
    /// </summary>
    public DateOnly? Desde { get; set; }

    /// <summary>
    /// Fecha final del rango, inclusiva.
    /// </summary>
    public DateOnly? Hasta { get; set; }

    /// <summary>
    /// Página solicitada, desde 1. Si no se envía, es la página 1.
    /// </summary>
    public int Pagina { get; set; } = 1;
}
