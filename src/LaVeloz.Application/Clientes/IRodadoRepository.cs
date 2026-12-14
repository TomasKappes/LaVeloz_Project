using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Clientes;

public interface IRodadoRepository
{
    Task<List<Rodado>> ObtenerPorClienteAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<Rodado?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroCuadroAsync(
        int clienteId,
        string numeroCuadro,
        int? excluirId,
        CancellationToken cancellationToken = default);
    Task<int> CrearAsync(Rodado rodado, CancellationToken cancellationToken = default);
    Task<bool> ActualizarAsync(Rodado rodado, CancellationToken cancellationToken = default);
}
