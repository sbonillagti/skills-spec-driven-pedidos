using System.Diagnostics.CodeAnalysis;

namespace PedidosWeb.Application.Common.Results;

/// <summary>
/// Resultado de una operación que puede fallar por una o varias reglas de negocio.
/// </summary>
public class Result
{
    protected Result(bool esExitoso, IReadOnlyList<Error> errores)
    {
        EsExitoso = esExitoso;
        Errores = errores;
    }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool EsExitoso { get; }

    /// <summary>
    /// Primer error del resultado; null cuando la operación es exitosa.
    /// </summary>
    public Error? Error => Errores.Count > 0 ? Errores[0] : null;

    /// <summary>
    /// Todos los errores del resultado, en el orden en que se detectaron.
    /// </summary>
    public IReadOnlyList<Error> Errores { get; }

    public static Result Ok() => new(true, []);

    public static Result Fail(Error error) => new(false, [error]);

    public static Result Fail(IReadOnlyList<Error> errores) => new(false, ValidarErrores(errores));

    protected static IReadOnlyList<Error> ValidarErrores(IReadOnlyList<Error> errores)
    {
        if (errores.Count == 0)
        {
            throw new ArgumentException("Un resultado fallido necesita al menos un error.", nameof(errores));
        }

        return errores.ToArray();
    }
}

/// <summary>
/// Resultado de una operación que devuelve un valor cuando es exitosa.
/// </summary>
public sealed class Result<T> : Result
{
    private Result(T? valor, bool esExitoso, IReadOnlyList<Error> errores)
        : base(esExitoso, errores)
    {
        Valor = valor;
    }

    public T? Valor { get; }

    public static Result<T> Ok(T valor) => new(valor, true, []);

    public static new Result<T> Fail(Error error) => new(default, false, [error]);

    public static new Result<T> Fail(IReadOnlyList<Error> errores) => new(default, false, ValidarErrores(errores));
}
