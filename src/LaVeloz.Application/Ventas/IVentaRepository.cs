using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Ventas;

public interface IVentaRepository
{
    Task<Venta?> RegistrarVentaAsync(
        int? clienteId,
        int vendedorId,
        MedioPago medioPago,
        IReadOnlyCollection<VentaItemSolicitado> items,
        CancellationToken cancellationToken = default);
}
