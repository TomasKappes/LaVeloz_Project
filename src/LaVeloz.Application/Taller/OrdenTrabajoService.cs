using LaVeloz.Application.Clientes;
using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed class OrdenTrabajoService : IOrdenTrabajoService
{
    private static readonly EstadoOrdenTrabajo[] EstadosActivos =
    [
        EstadoOrdenTrabajo.EnDiagnostico,
        EstadoOrdenTrabajo.PorAprobar,
        EstadoOrdenTrabajo.EnReparacion,
        EstadoOrdenTrabajo.Finalizado
    ];

    private readonly ITallerRepository _taller;
    private readonly IClienteRepository _clientes;
    private readonly IRodadoRepository _rodados;

    public OrdenTrabajoService(
        ITallerRepository taller,
        IClienteRepository clientes,
        IRodadoRepository rodados)
    {
        _taller = taller;
        _clientes = clientes;
        _rodados = rodados;
    }

    public async Task<TallerPanelDto> ObtenerPanelAsync(
        string? filtro,
        CancellationToken cancellationToken = default)
    {
        var ordenes = await _taller.BuscarOrdenesAsync(filtro, EstadosActivos, cancellationToken);

        return new TallerPanelDto(
            ordenes.Count(orden => orden.Estado == EstadoOrdenTrabajo.EnDiagnostico),
            ordenes.Count(orden => orden.Estado == EstadoOrdenTrabajo.PorAprobar),
            ordenes.Count(orden => orden.Estado == EstadoOrdenTrabajo.EnReparacion),
            ordenes.Count(orden => orden.Estado == EstadoOrdenTrabajo.Finalizado),
            ordenes.Select(MapearResumen).ToList());
    }

    public async Task<List<OrdenTrabajoResumenDto>> ObtenerEntregasPendientesAsync(
        string? filtro,
        CancellationToken cancellationToken = default)
    {
        var ordenes = await _taller.BuscarOrdenesAsync(
            filtro,
            [EstadoOrdenTrabajo.Finalizado],
            cancellationToken);

        return ordenes.Select(MapearResumen).ToList();
    }

    public async Task<OrdenTrabajoDetalleDto?> ObtenerAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var orden = await _taller.ObtenerOrdenAsync(id, cancellationToken);
        return orden is null ? null : MapearDetalle(orden);
    }

    public async Task<List<MecanicoDto>> ObtenerMecanicosAsync(
        CancellationToken cancellationToken = default)
    {
        var mecanicos = await _taller.ObtenerMecanicosAsync(cancellationToken);
        return mecanicos.Select(mecanico => new MecanicoDto(mecanico.Id, mecanico.Nombre)).ToList();
    }

    public async Task<Result<OrdenTrabajoCreadaDto>> CrearAsync(
        CrearOrdenTrabajoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<OrdenTrabajoCreadaDto>.Fallo(error);
        }

        var cliente = await _clientes.ObtenerPorIdAsync(request.ClienteId, cancellationToken);
        if (cliente is null)
        {
            return Result<OrdenTrabajoCreadaDto>.Fallo("El cliente seleccionado no existe.");
        }

        var rodado = await _rodados.ObtenerPorIdAsync(request.RodadoId, cancellationToken);
        if (rodado is null)
        {
            return Result<OrdenTrabajoCreadaDto>.Fallo("La bicicleta seleccionada no existe.");
        }

        if (rodado.ClienteId != request.ClienteId)
        {
            return Result<OrdenTrabajoCreadaDto>.Fallo("La bicicleta seleccionada no pertenece al cliente.");
        }

        if (!await _taller.EsMecanicoActivoAsync(request.MecanicoId, cancellationToken))
        {
            return Result<OrdenTrabajoCreadaDto>.Fallo("El mecanico seleccionado no es valido.");
        }

        var ahora = DateTime.UtcNow;
        var orden = new OrdenTrabajo
        {
            ClienteId = request.ClienteId,
            RodadoId = request.RodadoId,
            MecanicoId = request.MecanicoId,
            FallaDeclarada = request.FallaDeclarada.Trim(),
            TrabajosSolicitados = LimpiarOpcional(request.TrabajosSolicitados),
            RequierePresupuesto = request.RequierePresupuesto,
            FechaIngreso = ahora,
            FechaEntregaEstimada = CalcularEntregaEstimada(ahora)
        };

        if (!request.RequierePresupuesto)
        {
            // El cliente no pidio presupuesto previo: la OT arranca
            // directamente en reparacion (se saltea diagnostico/PorAprobar).
            orden.IniciarReparacionSinPresupuesto();
        }

        var creada = await _taller.CrearOrdenAsync(orden, cancellationToken);
        return Result<OrdenTrabajoCreadaDto>.Ok(
            new OrdenTrabajoCreadaDto(creada.Id, creada.Codigo, creada.FechaEntregaEstimada));
    }

    public async Task<Result> RegistrarDiagnosticoAsync(
        int ordenId,
        RegistrarDiagnosticoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnDiagnostico)
        {
            return Result.Fallo("El diagnostico solo se registra mientras la OT esta en diagnostico.");
        }

        try
        {
            var actualizada = await _taller.RegistrarDiagnosticoAsync(
                ordenId,
                request.Diagnostico.Trim(),
                cancellationToken);

            return actualizada
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result> AsignarRepuestoAsync(
        int ordenId,
        int usuarioId,
        AsignarRepuestoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            return Result.Fallo("Solo se pueden asignar repuestos a una OT en reparacion.");
        }

        if (orden.Repuestos.Any(repuesto => repuesto.ProductoId == request.ProductoId))
        {
            return Result.Fallo("El repuesto ya esta asignado a esta OT. Quitalo antes de volver a asignarlo.");
        }

        try
        {
            var asignado = await _taller.AsignarRepuestoAsync(
                ordenId,
                request.ProductoId,
                request.Cantidad,
                usuarioId,
                cancellationToken);

            return asignado
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result> QuitarRepuestoAsync(
        int ordenId,
        int repuestoId,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            return Result.Fallo("Solo se pueden quitar repuestos de una OT en reparacion.");
        }

        if (orden.Repuestos.All(repuesto => repuesto.Id != repuestoId))
        {
            return Result.Fallo("El repuesto seleccionado no esta asignado a esta OT.");
        }

        try
        {
            var quitado = await _taller.QuitarRepuestoAsync(
                ordenId,
                repuestoId,
                usuarioId,
                cancellationToken);

            return quitado
                ? Result.Ok()
                : Result.Fallo("El repuesto seleccionado ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result<int>> AgregarTareaAsync(
        int ordenId,
        AgregarTareaRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result<int>.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            return Result<int>.Fallo("Solo se pueden agregar tareas a una OT en reparacion.");
        }

        try
        {
            var id = await _taller.AgregarTareaAsync(ordenId, request.Tarea.Trim(), cancellationToken);
            return Result<int>.Ok(id);
        }
        catch (InvalidOperationException ex)
        {
            return Result<int>.Fallo(ex.Message);
        }
    }

    public async Task<Result> IniciarTareaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default)
    {
        return await CambiarTareaAsync(
            ordenId,
            tareaId,
            _taller.IniciarTareaAsync,
            cancellationToken);
    }

    public async Task<Result> MarcarTareaHechaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default)
    {
        return await CambiarTareaAsync(
            ordenId,
            tareaId,
            _taller.MarcarTareaHechaAsync,
            cancellationToken);
    }

    public async Task<Result> FinalizarAsync(
        int ordenId,
        CancellationToken cancellationToken = default)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            return Result.Fallo("Solo una OT en reparacion puede finalizarse.");
        }

        try
        {
            var finalizada = await _taller.FinalizarOrdenAsync(ordenId, cancellationToken);
            return finalizada
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result<LiquidacionDto>> LiquidarAsync(
        int ordenId,
        int usuarioId,
        LiquidarOrdenRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<LiquidacionDto>.Fallo(error);
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result<LiquidacionDto>.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.Finalizado)
        {
            return Result<LiquidacionDto>.Fallo("Solo se puede entregar y liquidar una OT finalizada.");
        }

        var totales = CalcularTotales(orden);
        if (totales.Total <= 0)
        {
            return Result<LiquidacionDto>.Fallo("La OT no tiene importes a cobrar. Asigna repuestos o registra mano de obra en el presupuesto.");
        }

        try
        {
            var movimiento = await _taller.LiquidarOrdenAsync(
                ordenId,
                request.MedioPago,
                usuarioId,
                cancellationToken);

            if (movimiento is null)
            {
                return Result<LiquidacionDto>.Fallo("La orden de trabajo ya no existe.");
            }

            return Result<LiquidacionDto>.Ok(new LiquidacionDto(
                orden.Id,
                orden.Codigo,
                totales.Repuestos,
                totales.ManoObra,
                totales.Total,
                request.MedioPago,
                movimiento.Id));
        }
        catch (InvalidOperationException ex)
        {
            return Result<LiquidacionDto>.Fallo(ex.Message);
        }
    }

    private async Task<Result> CambiarTareaAsync(
        int ordenId,
        int tareaId,
        Func<int, int, CancellationToken, Task<bool>> accion,
        CancellationToken cancellationToken)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            return Result.Fallo("Las tareas solo se actualizan mientras la OT esta en reparacion.");
        }

        if (orden.Tareas.All(tarea => tarea.Id != tareaId))
        {
            return Result.Fallo("La tarea seleccionada no pertenece a esta OT.");
        }

        try
        {
            var actualizada = await accion(ordenId, tareaId, cancellationToken);
            return actualizada
                ? Result.Ok()
                : Result.Fallo("La tarea seleccionada ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    private static OrdenTrabajoResumenDto MapearResumen(OrdenTrabajo orden)
    {
        return new OrdenTrabajoResumenDto(
            orden.Id,
            orden.Codigo,
            orden.Cliente.Nombre,
            $"{orden.Rodado.Marca} {orden.Rodado.Modelo}",
            orden.Mecanico.Nombre,
            orden.RequierePresupuesto,
            orden.Estado,
            orden.FechaIngreso,
            orden.FechaEntregaEstimada,
            orden.FechaFinalizado);
    }

    private static OrdenTrabajoDetalleDto MapearDetalle(OrdenTrabajo orden)
    {
        var presupuesto = orden.Presupuestos
            .OrderByDescending(candidato => candidato.Version)
            .ThenByDescending(candidato => candidato.FechaCreacion)
            .FirstOrDefault();

        PresupuestoDto? presupuestoDto = null;
        if (presupuesto is not null)
        {
            presupuestoDto = new PresupuestoDto(
                presupuesto.Id,
                presupuesto.Version,
                presupuesto.Estado,
                presupuesto.Justificacion,
                presupuesto.FechaCreacion,
                presupuesto.TotalRepuestos,
                presupuesto.TotalManoObra,
                presupuesto.Total,
                presupuesto.Items
                    .OrderBy(item => item.Id)
                    .Select(item => new PresupuestoItemDto(
                        item.Id,
                        item.Tipo,
                        item.ProductoId,
                        item.Descripcion,
                        item.Cantidad,
                        item.PrecioUnitario,
                        item.Subtotal))
                    .ToList());
        }

        var repuestos = orden.Repuestos
            .Select(repuesto => new RepuestoAsignadoDto(
                repuesto.Id,
                repuesto.ProductoId,
                repuesto.Producto.Codigo,
                repuesto.Producto.Descripcion,
                repuesto.Cantidad,
                repuesto.PrecioUnitario,
                repuesto.Cantidad * repuesto.PrecioUnitario,
                repuesto.Producto.StockActual))
            .ToList();

        var tareas = orden.Tareas
            .OrderBy(tarea => tarea.Id)
            .Select(tarea => new TareaDto(tarea.Id, tarea.Tarea, tarea.Estado))
            .ToList();

        var totales = CalcularTotales(orden);

        return new OrdenTrabajoDetalleDto(
            orden.Id,
            orden.Codigo,
            orden.ClienteId,
            orden.Cliente.Nombre,
            orden.Cliente.Telefono,
            orden.RodadoId,
            $"{orden.Rodado.Marca} {orden.Rodado.Modelo}",
            orden.Rodado.NumeroCuadro,
            orden.MecanicoId,
            orden.Mecanico.Nombre,
            orden.FallaDeclarada,
            orden.TrabajosSolicitados,
            orden.Diagnostico,
            orden.RequierePresupuesto,
            orden.Estado,
            orden.FechaIngreso,
            orden.FechaEntregaEstimada,
            orden.FechaFinalizado,
            orden.FechaEntregado,
            presupuestoDto,
            repuestos,
            tareas,
            totales.Repuestos,
            totales.ManoObra,
            totales.Total);
    }

    private static (decimal Repuestos, decimal ManoObra, decimal Total) CalcularTotales(OrdenTrabajo orden)
    {
        var repuestos = orden.Repuestos.Sum(repuesto => repuesto.Cantidad * repuesto.PrecioUnitario);

        // Con presupuesto previo solo cuenta la mano de obra aprobada.
        // Sin presupuesto previo, el presupuesto es una referencia interna
        // opcional y su mano de obra cuenta aunque quede Pendiente.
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

        var manoObra = presupuestoReferencia?.Items
            .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario) ?? 0m;

        return (repuestos, manoObra, repuestos + manoObra);
    }

    private static DateTime CalcularEntregaEstimada(DateTime ingresoUtc)
    {
        var fecha = ingresoUtc;
        var diasHabiles = 0;

        while (diasHabiles < 2)
        {
            fecha = fecha.AddDays(1);
            if (fecha.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
            {
                diasHabiles++;
            }
        }

        return new DateTime(fecha.Year, fecha.Month, fecha.Day, 18, 0, 0, DateTimeKind.Utc);
    }

    private static string? LimpiarOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
