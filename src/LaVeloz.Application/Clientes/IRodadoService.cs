using LaVeloz.Application.Common;

namespace LaVeloz.Application.Clientes;

public interface IRodadoService
{
    Task<List<RodadoDto>> ObtenerPorClienteAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<RodadoDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CrearAsync(int clienteId, GuardarRodadoRequest request, CancellationToken cancellationToken = default);
    Task<Result> ActualizarAsync(int id, GuardarRodadoRequest request, CancellationToken cancellationToken = default);
}
