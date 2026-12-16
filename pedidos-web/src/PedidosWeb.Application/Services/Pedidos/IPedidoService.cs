using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;

namespace PedidosWeb.Application.Services.Pedidos;

/// <summary>
/// Consultas de pedidos para el portal web de vendedores.
/// </summary>
public interface IPedidoService
{
    /// <summary>
    /// Obtiene un pedido por su identificador.
    /// </summary>
    Task<Result<PedidoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Lista una página de pedidos que cumplen los filtros, ordenados por nombre del cliente y fecha.
    /// </summary>
    Task<Result<ListadoPedidosDto>> ListarAsync(ListarPedidosRequest request, CancellationToken cancellationToken);
}
