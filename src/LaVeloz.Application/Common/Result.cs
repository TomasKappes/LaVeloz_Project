namespace LaVeloz.Application.Common;

/// <summary>
/// Resultado de una operacion de aplicacion. Evita usar excepciones para
/// errores de negocio esperables (DNI duplicado, datos invalidos, etc.).
/// </summary>
public class Result
{
    public bool Exito { get; }
    public string? Error { get; }

    protected Result(bool exito, string? error)
    {
        Exito = exito;
        Error = error;
    }

    public static Result Ok() => new(true, null);

    public static Result Fallo(string error) => new(false, error);
}

public sealed class Result<T> : Result
{
    public T? Valor { get; }

    private Result(bool exito, T? valor, string? error)
        : base(exito, error)
    {
        Valor = valor;
    }

    public static Result<T> Ok(T valor) => new(true, valor, null);

    public static new Result<T> Fallo(string error) => new(false, default, error);
}
