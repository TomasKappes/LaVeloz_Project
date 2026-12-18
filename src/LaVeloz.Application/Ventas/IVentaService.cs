using LaVeloz.Application.Common;

namespace LaVeloz.Application.Ventas;

public interface IVentaService
{
    Task<Result<VentaRegistradaDto>> RegistrarAsync(
        int vendedorId,
        RegistrarVentaRequest request,
        CancellationToken cancellationToken = default);
}
