using LaVeloz.Application.Common;

namespace LaVeloz.Application.Clientes;

public interface IClienteService
{
    Task<List<ClienteDto>> BuscarAsync(string? filtro, CancellationToken cancellationToken = default);
    Task<PaginaDto<ClienteDto>> BuscarPaginaAsync(
        string? filtro,
        int pagina = 1,
        int tamanoPagina = 25,
        CancellationToken cancellationToken = default);
    Task<ClienteDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DniDisponibleAsync(string dni, int? excluirId = null, CancellationToken cancellationToken = default);
    Task<Result<int>> CrearAsync(GuardarClienteRequest request, CancellationToken cancellationToken = default);
    Task<Result> ActualizarAsync(int id, GuardarClienteRequest request, CancellationToken cancellationToken = default);
}
