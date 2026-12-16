using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Messages;
using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.Application.Services.Pedidos;

public sealed class PedidoService : IPedidoService
{
    /// <summary>
    /// Cantidad de pedidos por página del listado (RN-06).
    /// </summary>
    public const int TamanoPagina = 5;

    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<Result<PedidoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.ObtenerPorIdAsync(id, cancellationToken);

        if (pedido is null)
        {
            return Result<PedidoDto>.Fail(PedidoErrores.NoEncontrado);
        }

        return Result<PedidoDto>.Ok(PedidoMapper.ADto(pedido));
    }

    public async Task<Result<ListadoPedidosDto>> ListarAsync(ListarPedidosRequest request, CancellationToken cancellationToken)
    {
        var errores = Validar(request);
        if (errores.Count > 0)
        {
            return Result<ListadoPedidosDto>.Fail(errores);
        }

        var pedidos = await _pedidoRepository.ObtenerTodosAsync(cancellationToken);

        var filtrados = pedidos
            .Where(p => EmpiezaCon(p.CodigoCliente, request.CodigoCliente))
            .Where(p => EmpiezaCon(p.NombreCliente, request.NombreCliente))
            .Where(p => request.Estado is null || (int)p.Estado == request.Estado)
            .Where(p => request.Desde is null || p.Fecha >= request.Desde)
            .Where(p => request.Hasta is null || p.Fecha <= request.Hasta)
            .OrderBy(p => p.NombreCliente, StringComparer.InvariantCulture)
            .ThenBy(p => p.Fecha)
            .ToList();

        // long evita el desbordamiento con páginas muy grandes, que deben devolver una lista vacía.
        var salto = (long)(request.Pagina - 1) * TamanoPagina;
        var pagina = salto >= filtrados.Count
            ? []
            : filtrados
                .Skip((int)salto)
                .Take(TamanoPagina)
                .Select(PedidoMapper.ADto)
                .ToList();

        return Result<ListadoPedidosDto>.Ok(new ListadoPedidosDto
        {
            Pedidos = pagina,
            Pagina = request.Pagina,
            TotalRegistros = filtrados.Count
        });
    }

    /// <summary>
    /// Devuelve todos los errores del request, en orden: página, estado, fechas (RN-10).
    /// </summary>
    private static List<Error> Validar(ListarPedidosRequest request)
    {
        var errores = new List<Error>();

        if (request.Pagina < 1)
        {
            errores.Add(PedidoErrores.PaginacionInvalida);
        }

        if (request.Estado is not null && !Enum.IsDefined((EnumEstadoPedido)request.Estado.Value))
        {
            errores.Add(PedidoErrores.EstadoInvalido);
        }

        if (request.Desde is not null && request.Hasta is not null && request.Desde > request.Hasta)
        {
            errores.Add(PedidoErrores.FechasInvertidas);
        }

        return errores;
    }

    /// <summary>
    /// Filtro de texto por prefijo, sin distinguir mayúsculas y sin ignorar tildes.
    /// Un filtro vacío o con solo espacios se ignora (RN-09).
    /// </summary>
    private static bool EmpiezaCon(string valor, string? filtro)
    {
        return string.IsNullOrWhiteSpace(filtro)
            || valor.StartsWith(filtro, StringComparison.OrdinalIgnoreCase);
    }
}
