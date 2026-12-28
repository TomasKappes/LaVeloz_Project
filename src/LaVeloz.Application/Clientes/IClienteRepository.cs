using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Clientes;

/// <summary>
/// Contrato de persistencia que Application necesita. La implementacion
/// concreta vive en Infrastructure (EF Core + PostgreSQL).
/// </summary>
public interface IClienteRepository
{
    Task<List<Cliente>> BuscarAsync(string? filtro, CancellationToken cancellationToken = default);
    Task<(List<Cliente> Items, int Total)> BuscarPaginaAsync(
        string? filtro,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);
    Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExisteDniAsync(string dni, int? excluirId, CancellationToken cancellationToken = default);
    Task<int> CrearAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task<bool> ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default);
}
