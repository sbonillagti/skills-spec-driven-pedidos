using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Messages;
using PedidosWeb.Application.Services.Pedidos;
using PedidosWeb.Infrastructure.Persistence;
using PedidosWeb.UnitTests.Common;

namespace PedidosWeb.UnitTests.Pedidos;

/// <summary>
/// Un test por criterio de aceptación de specs/HU-01-listar-pedidos/spec.md.
/// Todos parten de los 45 pedidos de PedidosEjemplo.
/// </summary>
public sealed class PedidoServiceListarTests
{
    private readonly PedidoService _servicio = new(new PedidoRepositoryFake(PedidosEjemplo.Todos));

    [Fact] // CA-01
    public async Task ListarAsync_CodigoClienteExacto_RetornaCincoPedidos()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { CodigoCliente = "C004" });

        Assert.Equal([7, 15, 23, 31, 39], ids);
    }

    [Fact] // CA-02
    public async Task ListarAsync_CodigoClienteMinusculas_RetornaCincoPedidos()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { CodigoCliente = "c004" });

        Assert.Equal([7, 15, 23, 31, 39], ids);
    }

    [Fact] // CA-03
    public async Task ListarAsync_CodigoClientePrefijo_RetornaTodos()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { CodigoCliente = "C00" });

        Assert.Equal(Enumerable.Range(1, 45), ids);
    }

    [Fact] // CA-04
    public async Task ListarAsync_NombreClientePrefijo_RetornaPedidosDelCliente()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { NombreCliente = "dist" });

        Assert.Equal([7, 15, 23, 31, 39], ids);
    }

    [Fact] // CA-05
    public async Task ListarAsync_NombreClienteTextoIntermedio_RetornaVacio()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest { NombreCliente = "monteverde" });

        Assert.Empty(listado.Pedidos);
        Assert.Equal(0, listado.TotalRegistros);
    }

    [Fact] // CA-06
    public async Task ListarAsync_CodigoYNombreCliente_CombinaFiltros()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { CodigoCliente = "C00", NombreCliente = "lib" });

        Assert.Equal([8, 16, 24, 32, 40], ids);
    }

    [Fact] // CA-07
    public async Task ListarAsync_CodigoClienteYEstado_CombinaFiltros()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { CodigoCliente = "C004", Estado = 3 });

        Assert.Equal([31, 39], ids);
    }

    [Fact] // CA-08
    public async Task ListarAsync_RangoFechas_RetornaPedidosDelRango()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest
        {
            Desde = new DateOnly(2026, 10, 2),
            Hasta = new DateOnly(2026, 10, 30)
        });

        Assert.Equal(Enumerable.Range(17, 14), ids);
    }

    [Fact] // CA-09
    public async Task ListarAsync_CodigoClienteYRangoFechas_RetornaUnPedido()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest
        {
            CodigoCliente = "C004",
            Desde = new DateOnly(2026, 10, 2),
            Hasta = new DateOnly(2026, 10, 30)
        });

        Assert.Equal([23], ids);
    }

    [Fact] // CA-10
    public async Task ListarAsync_Estado_RetornaPedidosDelEstado()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { Estado = 3 });

        Assert.Equal([3, 4, 8, 12, 13, 17, 21, 22, 26, 30, 31, 35, 39, 40, 44], ids);
    }

    [Fact] // CA-11
    public async Task ListarAsync_EstadoInexistente_RetornaFailEstadoInvalido()
    {
        var resultado = await _servicio.ListarAsync(new ListarPedidosRequest { Estado = 9 }, CancellationToken.None);

        Assert_FailCon_Errores(resultado, PedidoErrores.EstadoInvalido);
    }

    [Fact] // CA-12
    public async Task ListarAsync_RangoFechasExtremos_IncluyeExtremos()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest
        {
            Desde = new DateOnly(2026, 10, 1),
            Hasta = new DateOnly(2026, 10, 31)
        });

        Assert.Equal(Enumerable.Range(16, 16), ids);
        Assert.Contains(16, ids);
        Assert.Contains(31, ids);
    }

    [Fact] // CA-13
    public async Task ListarAsync_SoloDesde_RetornaDesdeLaFecha()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { Desde = new DateOnly(2026, 11, 20) });

        Assert.Equal([41, 42, 43, 44, 45], ids);
    }

    [Fact] // CA-14
    public async Task ListarAsync_SoloHasta_RetornaHastaLaFecha()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { Hasta = new DateOnly(2026, 9, 5) });

        Assert.Equal([1, 2, 3], ids);
    }

    [Fact] // CA-15
    public async Task ListarAsync_FechasInvertidas_RetornaFailFechasInvertidas()
    {
        var resultado = await _servicio.ListarAsync(new ListarPedidosRequest
        {
            Desde = new DateOnly(2026, 10, 31),
            Hasta = new DateOnly(2026, 10, 1)
        }, CancellationToken.None);

        Assert_FailCon_Errores(resultado, PedidoErrores.FechasInvertidas);
    }

    [Fact] // CA-16
    public async Task ListarAsync_SinFiltrosNiPagina_RetornaPrimeraPaginaOrdenada()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest());

        Assert.Equal(1, listado.Pagina);
        Assert.Equal(45, listado.TotalRegistros);
        Assert.Equal([7, 15, 23, 31, 39], listado.Pedidos.Select(p => p.Id));
    }

    [Fact] // CA-17
    public async Task ListarAsync_TerceraPagina_OrdenaPorNombreYFecha()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest { Pagina = 3 });

        Assert.Equal([4, 12, 20, 28, 36], listado.Pedidos.Select(p => p.Id));
        Assert.All(listado.Pedidos, p => Assert.Equal("Ferretería El Roble", p.NombreCliente));
    }

    [Fact] // CA-18
    public async Task ListarAsync_PaginaMayorQueLaUltima_RetornaVacioConTotal()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest { Pagina = 20 });

        Assert.Empty(listado.Pedidos);
        Assert.Equal(20, listado.Pagina);
        Assert.Equal(45, listado.TotalRegistros);
    }

    [Fact] // CA-19
    public async Task ListarAsync_PaginaCero_RetornaFailPaginacionInvalida()
    {
        var resultado = await _servicio.ListarAsync(new ListarPedidosRequest { Pagina = 0 }, CancellationToken.None);

        Assert_FailCon_Errores(resultado, PedidoErrores.PaginacionInvalida);
    }

    [Fact] // CA-20
    public async Task ListarAsync_CodigoClienteSoloEspacios_SeIgnora()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest { CodigoCliente = "   " });

        Assert.Equal(45, listado.TotalRegistros);
    }

    [Fact] // CA-21
    public async Task ListarAsync_NombreClienteMayusculasConTilde_RetornaPedidos()
    {
        var ids = await ListarTodosLosIdsAsync(new ListarPedidosRequest { NombreCliente = "PANADERÍA" });

        Assert.Equal([1, 9, 17, 25, 33, 41], ids);
    }

    [Fact] // CA-22
    public async Task ListarAsync_NombreClienteSinTilde_RetornaVacio()
    {
        var listado = await ListarExitosoAsync(new ListarPedidosRequest { NombreCliente = "panaderia" });

        Assert.Empty(listado.Pedidos);
        Assert.Equal(0, listado.TotalRegistros);
    }

    [Fact] // CA-23
    public async Task ListarAsync_VariosErrores_RetornaTodosLosErrores()
    {
        var resultado = await _servicio.ListarAsync(new ListarPedidosRequest
        {
            Pagina = 0,
            Estado = 9,
            Desde = new DateOnly(2026, 10, 31),
            Hasta = new DateOnly(2026, 10, 1)
        }, CancellationToken.None);

        Assert_FailCon_Errores(
            resultado,
            PedidoErrores.PaginacionInvalida,
            PedidoErrores.EstadoInvalido,
            PedidoErrores.FechasInvertidas);
    }

    private async Task<ListadoPedidosDto> ListarExitosoAsync(ListarPedidosRequest request)
    {
        var resultado = await _servicio.ListarAsync(request, CancellationToken.None);

        Assert.True(resultado.EsExitoso);
        Assert.NotNull(resultado.Valor);
        return resultado.Valor;
    }

    /// <summary>
    /// Recorre todas las páginas y devuelve los ids ordenados de menor a mayor, para comparar
    /// con los criterios que cuentan pedidos antes de paginar.
    /// </summary>
    private async Task<List<int>> ListarTodosLosIdsAsync(ListarPedidosRequest request)
    {
        var ids = new List<int>();
        request.Pagina = 1;

        while (true)
        {
            var listado = await ListarExitosoAsync(request);
            Assert.True(listado.Pedidos.Count <= PedidoService.TamanoPagina);
            ids.AddRange(listado.Pedidos.Select(p => p.Id));

            if (ids.Count >= listado.TotalRegistros || listado.Pedidos.Count == 0)
            {
                Assert.Equal(listado.TotalRegistros, ids.Count);
                break;
            }

            request.Pagina++;
        }

        ids.Sort();
        return ids;
    }

    private static void Assert_FailCon_Errores(Result resultado, params Error[] esperados)
    {
        Assert.False(resultado.EsExitoso);
        Assert.Equal(esperados.Select(e => e.Codigo), resultado.Errores.Select(e => e.Codigo));
        Assert.All(resultado.Errores, e => Assert.Equal(EnumTipoError.Validacion, e.Tipo));
    }
}

