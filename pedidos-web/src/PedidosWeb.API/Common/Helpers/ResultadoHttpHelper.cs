using Microsoft.AspNetCore.Mvc;
using PedidosWeb.Application.Common.Results;

namespace PedidosWeb.API.Common.Helpers;

/// <summary>
/// Traduce los errores de negocio a respuestas ProblemDetails.
/// </summary>
public static class ResultadoHttpHelper
{
    private const string TituloVariosErrores = "La consulta tiene errores de validación.";

    public static IActionResult ProblemaDesdeError(ControllerBase controller, Error error)
    {
        return ProblemaDesdeErrores(controller, [error]);
    }

    /// <summary>
    /// ProblemDetails con el codigo del primer error y la lista errores con todos.
    /// El estado HTTP sale del tipo del primer error.
    /// </summary>
    public static IActionResult ProblemaDesdeErrores(ControllerBase controller, IReadOnlyList<Error> errores)
    {
        var primero = errores[0];
        var estado = primero.Tipo switch
        {
            EnumTipoError.Validacion => StatusCodes.Status400BadRequest,
            EnumTipoError.NoEncontrado => StatusCodes.Status404NotFound,
            EnumTipoError.Conflicto => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var problema = new ProblemDetails
        {
            Status = estado,
            Title = errores.Count == 1 ? primero.Mensaje : TituloVariosErrores
        };
        problema.Extensions["codigo"] = primero.Codigo;
        problema.Extensions["errores"] = errores
            .Select(e => new { codigo = e.Codigo, mensaje = e.Mensaje })
            .ToList();

        return controller.StatusCode(estado, problema);
    }
}
