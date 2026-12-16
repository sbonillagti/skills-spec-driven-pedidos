namespace PedidosWeb.Application.DTOs;

/// <summary>
/// Página de pedidos que cumplen los filtros de un listado.
/// </summary>
public sealed class ListadoPedidosDto
{
    public IReadOnlyList<PedidoDto> Pedidos { get; set; } = [];

    public int Pagina { get; set; }

    /// <summary>
    /// Total de pedidos que cumplen los filtros, antes de paginar.
    /// </summary>
    public int TotalRegistros { get; set; }
}
