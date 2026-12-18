using LaVeloz.Application.Clientes;
using LaVeloz.Application.Common;

namespace LaVeloz.Application.Ventas;

public sealed class VentaService : IVentaService
{
    private readonly IVentaRepository _ventas;
    private readonly IClienteRepository _clientes;

    public VentaService(IVentaRepository ventas, IClienteRepository clientes)
    {
        _ventas = ventas;
        _clientes = clientes;
    }

    public async Task<Result<VentaRegistradaDto>> RegistrarAsync(
        int vendedorId,
        RegistrarVentaRequest request,
        CancellationToken cancellationToken = default)
    {
        if (vendedorId <= 0)
        {
            return Result<VentaRegistradaDto>.Fallo("No se pudo identificar al usuario de la sesion.");
        }

        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<VentaRegistradaDto>.Fallo(error);
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return Result<VentaRegistradaDto>.Fallo("Agrega al menos un producto a la venta.");
        }

        foreach (var item in request.Items)
        {
            var errorItem = Validador.Validar(item);
            if (errorItem is not null)
            {
                return Result<VentaRegistradaDto>.Fallo(errorItem);
            }
        }

        if (request.ClienteId.HasValue)
        {
            var cliente = await _clientes.ObtenerPorIdAsync(request.ClienteId.Value, cancellationToken);
            if (cliente is null)
            {
                return Result<VentaRegistradaDto>.Fallo("El cliente seleccionado no existe.");
            }
        }

        try
        {
            var venta = await _ventas.RegistrarVentaAsync(
                request.ClienteId,
                vendedorId,
                request.MedioPago,
                request.Items,
                cancellationToken);

            if (venta is null)
            {
                return Result<VentaRegistradaDto>.Fallo("No se pudo registrar la venta.");
            }

            return Result<VentaRegistradaDto>.Ok(new VentaRegistradaDto(
                venta.Id,
                venta.Codigo,
                venta.Fecha,
                venta.Subtotal,
                venta.Descuento,
                venta.Recargo,
                venta.Total,
                venta.MedioPago,
                venta.Items.Count));
        }
        catch (InvalidOperationException ex)
        {
            return Result<VentaRegistradaDto>.Fallo(ex.Message);
        }
    }
}
