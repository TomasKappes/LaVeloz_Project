using LaVeloz.Application.Common;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;


namespace LaVeloz.Application.Caja;

public sealed class CajaService : ICajaService
{
    private readonly ICajaRepository _caja;

    public CajaService(ICajaRepository caja)
    {
        _caja = caja;
    }

    public async Task<CajaActualDto?> ObtenerCajaActualAsync(CancellationToken cancellationToken = default)
    {
        var abierta = await _caja.ObtenerAbiertaAsync(cancellationToken);
        if (abierta is not null)
        {
            return Mapear(abierta);
        }

        var hoy = FechaNegocio.Hoy;
        var cajaHoy = await _caja.ObtenerPorFechaAsync(hoy, cancellationToken);
        return cajaHoy is null ? null : Mapear(cajaHoy);
    }

    public async Task<MovimientoCajaDetalleDto?> ObtenerDetalleMovimientoAsync(
        int movimientoId,
        CancellationToken cancellationToken = default)
    {
        var movimiento = await _caja.ObtenerMovimientoAsync(movimientoId, cancellationToken);
        if (movimiento is null)
        {
            return null;
        }

        string? clienteNombre = null;
        string? rodadoDescripcion = null;
        List<MovimientoCajaDetalleItemDto> items = [];
        List<MovimientoCajaDetalleItemDto> manoObra = [];
        string? observacion = null;

        if (movimiento.OrigenTipo == OrigenMovimientoCaja.VentaMostrador)
        {
            if (string.IsNullOrWhiteSpace(movimiento.OrigenReferencia))
            {
                observacion = "El movimiento no tiene una venta de referencia.";
            }
            else
            {
                var venta = await _caja.ObtenerVentaPorCodigoAsync(
                    movimiento.OrigenReferencia,
                    cancellationToken);

                if (venta is null)
                {
                    observacion = "No se encontro la venta asociada a este movimiento.";
                }
                else
                {
                    clienteNombre = venta.Cliente?.Nombre ?? "Consumidor final";
                    items = venta.Items
                        .OrderBy(item => item.Id)
                        .Select(item => new MovimientoCajaDetalleItemDto(
                            $"{item.Producto.Codigo} — {item.Producto.Descripcion}",
                            item.Cantidad,
                            item.PrecioUnitario,
                            item.Subtotal))
                        .ToList();
                }
            }
        }
        else if (movimiento.OrigenTipo == OrigenMovimientoCaja.CobroTaller)
        {
            if (string.IsNullOrWhiteSpace(movimiento.OrigenReferencia))
            {
                observacion = "El movimiento no tiene una orden de trabajo de referencia.";
            }
            else
            {
                var orden = await _caja.ObtenerOrdenPorCodigoAsync(
                    movimiento.OrigenReferencia,
                    cancellationToken);

                if (orden is null)
                {
                    observacion = "No se encontro la orden de trabajo asociada a este movimiento.";
                }
                else
                {
                    clienteNombre = orden.Cliente.Nombre;
                    rodadoDescripcion = $"{orden.Rodado.Marca} {orden.Rodado.Modelo}";

                    items = orden.Repuestos
                        .OrderBy(repuesto => repuesto.Id)
                        .Select(repuesto => new MovimientoCajaDetalleItemDto(
                            $"{repuesto.Producto.Codigo} — {repuesto.Producto.Descripcion}",
                            repuesto.Cantidad,
                            repuesto.PrecioUnitario,
                            repuesto.Cantidad * repuesto.PrecioUnitario))
                        .ToList();

                    var presupuestoReferencia = orden.RequierePresupuesto
                        ? orden.Presupuestos
                            .Where(presupuesto => presupuesto.Estado == EstadoPresupuesto.Aprobado)
                            .OrderByDescending(presupuesto => presupuesto.Version)
                            .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                            .FirstOrDefault()
                        : orden.Presupuestos
                            .OrderByDescending(presupuesto => presupuesto.Version)
                            .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                            .FirstOrDefault();

                    manoObra = presupuestoReferencia?.Items
                        .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
                        .OrderBy(item => item.Id)
                        .Select(item => new MovimientoCajaDetalleItemDto(
                            item.Descripcion,
                            item.Cantidad,
                            item.PrecioUnitario,
                            item.Subtotal))
                        .ToList() ?? [];
                }
            }
        }
        else
        {
            observacion = "Movimiento manual sin comprobante asociado.";
        }

        return new MovimientoCajaDetalleDto(
            movimiento.Id,
            movimiento.FechaHora,
            movimiento.Concepto,
            movimiento.OrigenReferencia,
            movimiento.Tipo,
            movimiento.OrigenTipo,
            movimiento.MedioPago,
            movimiento.Importe,
            movimiento.Usuario.Nombre,
            clienteNombre,
            rodadoDescripcion,
            items,
            manoObra,
            observacion);
    }

    public async Task<Result<CajaActualDto>> AbrirAsync(
        AbrirCajaRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.MontoInicial < 0)
        {
            return Result<CajaActualDto>.Fallo("El monto inicial no puede ser negativo.");
        }

        if (await _caja.ExisteAbiertaAsync(cancellationToken))
        {
            return Result<CajaActualDto>.Fallo("Ya hay una caja abierta. Cerrala antes de abrir una nueva.");
        }

        var hoy = FechaNegocio.Hoy;
        if (await _caja.ExisteFechaAsync(hoy, cancellationToken))
        {
            return Result<CajaActualDto>.Fallo("Ya existe una caja registrada para la fecha de hoy.");
        }

        var ahora = DateTime.UtcNow;
        var nueva = new Domain.Entities.Caja
        {
            Fecha = ahora,
            FechaOperativa = FechaNegocio.FechaOperativa(ahora),
            MontoInicial = request.MontoInicial
        };

        try
        {
            var creada = await _caja.AbrirAsync(nueva, cancellationToken);
            return Result<CajaActualDto>.Ok(Mapear(creada));
        }
        catch (ConflictoDatosException ex)
        {
            return Result<CajaActualDto>.Fallo(ex.Message);
        }
    }

    public async Task<Result<CajaActualDto>> RegistrarMovimientoAsync(
        int usuarioId,
        RegistrarMovimientoCajaRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<CajaActualDto>.Fallo(error);
        }

        if (request.Importe <= 0)
        {
            return Result<CajaActualDto>.Fallo("El importe debe ser mayor a cero.");
        }

        if (usuarioId <= 0)
        {
            return Result<CajaActualDto>.Fallo("No se pudo identificar al usuario de la sesion.");
        }

        var errorOrigen = ValidarOrigenManual(request.Tipo, request.OrigenTipo);
        if (errorOrigen is not null)
        {
            return Result<CajaActualDto>.Fallo(errorOrigen);
        }

        var caja = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
        if (caja is null)
        {
            return Result<CajaActualDto>.Fallo("La caja seleccionada no existe.");
        }

        if (caja.Estado != EstadoCaja.Abierta)
        {
            return Result<CajaActualDto>.Fallo("La caja ya esta cerrada; no se pueden registrar movimientos.");
        }

        var movimiento = new MovimientoCaja
        {
            CajaId = request.CajaId,
            FechaHora = DateTime.UtcNow,
            Concepto = request.Concepto.Trim(),
            OrigenReferencia = string.IsNullOrWhiteSpace(request.OrigenReferencia)
                ? null
                : request.OrigenReferencia.Trim(),
            Tipo = request.Tipo,
            OrigenTipo = request.OrigenTipo,
            MedioPago = request.MedioPago,
            Importe = request.Importe,
            UsuarioId = usuarioId
        };

        try
        {
            var registrado = await _caja.RegistrarMovimientoAsync(request.CajaId, movimiento, cancellationToken);
            if (!registrado)
            {
                return Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.");
            }

            var actualizada = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
            return actualizada is null
                ? Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.")
                : Result<CajaActualDto>.Ok(Mapear(actualizada));
        }
        catch (InvalidOperationException ex)
        {
            return Result<CajaActualDto>.Fallo(ex.Message);
        }
    }

    public async Task<Result<CajaActualDto>> CerrarAsync(
        CerrarCajaRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<CajaActualDto>.Fallo(error);
        }

        if (request.DeclaradoEfectivo < 0 ||
            request.DeclaradoTarjeta < 0 ||
            request.DeclaradoTransferencia < 0)
        {
            return Result<CajaActualDto>.Fallo("Los montos declarados no pueden ser negativos.");
        }

        var caja = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
        if (caja is null)
        {
            return Result<CajaActualDto>.Fallo("La caja seleccionada no existe.");
        }

        if (caja.Estado != EstadoCaja.Abierta)
        {
            return Result<CajaActualDto>.Fallo("La caja ya esta cerrada.");
        }

        try
        {
            var cerrada = await _caja.CerrarAsync(
                request.CajaId,
                request.DeclaradoEfectivo,
                request.DeclaradoTarjeta,
                request.DeclaradoTransferencia,
                cancellationToken);

            if (!cerrada)
            {
                return Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.");
            }

            var actualizada = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
            return actualizada is null
                ? Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.")
                : Result<CajaActualDto>.Ok(Mapear(actualizada));
        }
        catch (InvalidOperationException ex)
        {
            return Result<CajaActualDto>.Fallo(ex.Message);
        }
    }

    public async Task<Result<CajaActualDto>> ReabrirAsync(
        int usuarioId,
        ReabrirCajaRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<CajaActualDto>.Fallo(error);
        }

        if (usuarioId <= 0)
        {
            return Result<CajaActualDto>.Fallo("No se pudo identificar al usuario de la sesion.");
        }

        var caja = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
        if (caja is null)
        {
            return Result<CajaActualDto>.Fallo("La caja seleccionada no existe.");
        }

        if (caja.Estado != EstadoCaja.Cerrada)
        {
            return Result<CajaActualDto>.Fallo("La caja ya esta abierta.");
        }

        if (caja.FechaReapertura.HasValue)
        {
            return Result<CajaActualDto>.Fallo("La caja ya fue reabierta una vez; no se puede reabrir nuevamente.");
        }

        var hoy = FechaNegocio.Hoy;
        if (caja.FechaOperativa != hoy)
        {
            return Result<CajaActualDto>.Fallo("Solo se puede reabrir una caja del dia actual.");
        }

        if (await _caja.ExisteAbiertaAsync(cancellationToken))
        {
            return Result<CajaActualDto>.Fallo("Ya hay una caja abierta. Cerrala antes de reabrir otra.");
        }

        try
        {
            var reabierta = await _caja.ReabrirAsync(
                request.CajaId,
                usuarioId,
                DateTime.UtcNow,
                hoy,
                cancellationToken);
            if (!reabierta)
            {
                return Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.");
            }

            var actualizada = await _caja.ObtenerPorIdAsync(request.CajaId, cancellationToken);
            return actualizada is null
                ? Result<CajaActualDto>.Fallo("La caja seleccionada ya no existe.")
                : Result<CajaActualDto>.Ok(Mapear(actualizada));
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return Result<CajaActualDto>.Fallo(ex.Message);
        }
    }

    private static string? ValidarOrigenManual(
        TipoMovimientoCaja tipo,
        OrigenMovimientoCaja origen)
    {
        if (tipo == TipoMovimientoCaja.Egreso)
        {
            return origen is OrigenMovimientoCaja.Gasto or OrigenMovimientoCaja.Retiro or OrigenMovimientoCaja.Otro
                ? null
                : "Los egresos manuales solo pueden tener origen Gasto, Retiro u Otro.";
        }

        return origen == OrigenMovimientoCaja.Otro
            ? null
            : "Los ingresos manuales deben registrarse con origen Otro; las ventas y cobros de taller se generan automaticamente.";
    }

    private static CajaActualDto Mapear(LaVeloz.Domain.Entities.Caja caja)
    {
        var movimientos = caja.Movimientos
            .OrderBy(movimiento => movimiento.FechaHora)
            .ThenBy(movimiento => movimiento.Id)
            .ToList();

        var totalIngresos = movimientos.Where(m => m.Tipo == TipoMovimientoCaja.Ingreso).Sum(m => m.Importe);
        var totalEgresos = movimientos.Where(m => m.Tipo == TipoMovimientoCaja.Egreso).Sum(m => m.Importe);

        var efectivoRegistrado = caja.MontoInicial
            + movimientos.Where(m => m.MedioPago == MedioPago.Efectivo && m.Tipo == TipoMovimientoCaja.Ingreso).Sum(m => m.Importe)
            - movimientos.Where(m => m.MedioPago == MedioPago.Efectivo && m.Tipo == TipoMovimientoCaja.Egreso).Sum(m => m.Importe);

        var tarjetaRegistrado =
            movimientos.Where(m => m.MedioPago == MedioPago.Tarjeta && m.Tipo == TipoMovimientoCaja.Ingreso).Sum(m => m.Importe)
            - movimientos.Where(m => m.MedioPago == MedioPago.Tarjeta && m.Tipo == TipoMovimientoCaja.Egreso).Sum(m => m.Importe);

        var transferenciaRegistrado =
            movimientos.Where(m => m.MedioPago == MedioPago.Transferencia && m.Tipo == TipoMovimientoCaja.Ingreso).Sum(m => m.Importe)
            - movimientos.Where(m => m.MedioPago == MedioPago.Transferencia && m.Tipo == TipoMovimientoCaja.Egreso).Sum(m => m.Importe);

        return new CajaActualDto(
            caja.Id,
            caja.Fecha,
            caja.FechaOperativa,
            caja.MontoInicial,
            caja.Estado,
            caja.FechaCierre,
            caja.DeclaradoEfectivo,
            caja.DeclaradoTarjeta,
            caja.DeclaradoTransferencia,
            totalIngresos,
            totalEgresos,
            caja.MontoInicial + totalIngresos - totalEgresos,
            efectivoRegistrado,
            tarjetaRegistrado,
            transferenciaRegistrado,
            movimientos
                .Select(movimiento => new MovimientoCajaDto(
                    movimiento.Id,
                    movimiento.FechaHora,
                    movimiento.Concepto,
                    movimiento.OrigenReferencia,
                    movimiento.Tipo,
                    movimiento.OrigenTipo,
                    movimiento.MedioPago,
                    movimiento.Importe,
                    movimiento.Usuario.Nombre))
                .ToList(),
            caja.FechaReapertura);
    }
}
