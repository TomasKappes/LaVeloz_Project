namespace LaVeloz.Application.Common;

/// <summary>
/// Conflicto de datos esperable (por ejemplo una clave unica duplicada o una
/// operacion concurrente). Los repositorios la lanzan y los servicios la
/// convierten en Result.Fallo, sin tumbar la interfaz.
/// </summary>
public sealed class ConflictoDatosException : InvalidOperationException
{
    public ConflictoDatosException(string message)
        : base(message)
    {
    }
}
