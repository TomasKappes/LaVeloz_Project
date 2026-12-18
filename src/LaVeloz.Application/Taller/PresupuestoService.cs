using LaVeloz.Application.Common;
using LaVeloz.Application.Stock;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed class PresupuestoService : IPresupuestoService
{
    private readonly ITallerRepository _taller;
    private readonly IInventarioRepository _inventario;

    public PresupuestoService(ITallerRepository taller, IInventarioRepository inventario)
    {
        _taller = taller;
        _inventario = inventario;
    }

    public async Task<Result> GuardarAsync(
        int ordenId,
        GuardarPresupuestoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return Result.Fallo("Agrega al menos un item al presupuesto.");
        }

        foreach (var item in request.Items)
        {
            var errorItem = Validador.Validar(item);
            if (errorItem is not null)
            {
                return Result.Fallo(errorItem);
            }

            if (item.PrecioUnitario < 0)
            {
                return Result.Fallo("El precio unitario de los items no puede ser negativo.");
            }

            if (item.Tipo == TipoItemPresupuesto.Repuesto && item.ProductoId.HasValue)
            {
                var producto = await _inventario.ObtenerProductoAsync(item.ProductoId.Value, cancellationToken);
                if (producto is null)
                {
                    return Result.Fallo("Uno de los repuestos seleccionados no existe.");
                }

                if (producto.Disponibilidad == DisponibilidadProducto.Venta)
                {
                    return Result.Fallo($"El producto {producto.Descripcion} no esta disponible para taller.");
                }
            }
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        var estadoPermitido = orden.RequierePresupuesto
            ? orden.Estado is EstadoOrdenTrabajo.EnDiagnostico or EstadoOrdenTrabajo.PorAprobar
            : orden.Estado is EstadoOrdenTrabajo.EnDiagnostico or EstadoOrdenTrabajo.EnReparacion;

        if (!estadoPermitido)
        {
            return Result.Fallo("El presupuesto ya no se puede editar en el estado actual de la OT.");
        }

        var existente = orden.Presupuestos
            .OrderByDescending(presupuesto => presupuesto.Version)
            .FirstOrDefault();

        if (existente is not null)
        {
            if (existente.Estado == EstadoPresupuesto.Aprobado)
            {
                return Result.Fallo("El presupuesto ya fue aprobado y no se puede modificar.");
            }

            if (orden.RequierePresupuesto && string.IsNullOrWhiteSpace(request.Justificacion))
            {
                return Result.Fallo("La justificacion es obligatoria para modificar un presupuesto.");
            }
        }

        var datos = new Presupuesto
        {
            Version = existente?.Version ?? 1,
            Justificacion = string.IsNullOrWhiteSpace(request.Justificacion) ? null : request.Justificacion.Trim()
        };

        foreach (var itemRequest in request.Items)
        {
            var item = new PresupuestoItem
            {
                Tipo = itemRequest.Tipo,
                ProductoId = itemRequest.Tipo == TipoItemPresupuesto.Repuesto ? itemRequest.ProductoId : null,
                Descripcion = itemRequest.Descripcion.Trim(),
                Cantidad = itemRequest.Cantidad,
                PrecioUnitario = itemRequest.PrecioUnitario
            };
            item.RecalcularSubtotal();
            datos.Items.Add(item);
        }

        datos.RecalcularTotales();

        try
        {
            var guardado = await _taller.GuardarPresupuestoAsync(ordenId, datos, cancellationToken);
            return guardado
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result> EnviarAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (!orden.RequierePresupuesto)
        {
            return Result.Fallo("Esta OT no requiere presupuesto previo.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnDiagnostico)
        {
            return Result.Fallo("Solo una OT en diagnostico puede enviar su presupuesto a aprobacion.");
        }

        var presupuesto = orden.Presupuestos
            .OrderByDescending(candidato => candidato.Version)
            .FirstOrDefault();

        if (presupuesto is null || presupuesto.Items.Count == 0)
        {
            return Result.Fallo("Primero guarda el presupuesto con al menos un item.");
        }

        if (presupuesto.Estado != EstadoPresupuesto.Pendiente)
        {
            return Result.Fallo("Guarda nuevamente el presupuesto antes de enviarlo a aprobacion.");
        }

        try
        {
            var enviado = await _taller.EnviarPresupuestoAsync(ordenId, cancellationToken);
            return enviado
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    public async Task<Result> AprobarAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        return await ResolverAprobacionAsync(ordenId, aprobar: true, cancellationToken);
    }

    public async Task<Result> RechazarAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        return await ResolverAprobacionAsync(ordenId, aprobar: false, cancellationToken);
    }

    public async Task<Result<int>> AgregarManoObraAsync(
        int ordenId,
        AgregarManoObraRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        if (request.PrecioUnitario < 0)
        {
            return Result<int>.Fallo("El precio unitario de la mano de obra no puede ser negativo.");
        }

        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result<int>.Fallo("La orden de trabajo no existe.");
        }

        if (orden.RequierePresupuesto)
        {
            return Result<int>.Fallo("La mano de obra de esta OT se define en el presupuesto previo y no se edita desde seguimiento.");
        }

        if (orden.Estado is not (EstadoOrdenTrabajo.EnDiagnostico or EstadoOrdenTrabajo.EnReparacion))
        {
            return Result<int>.Fallo("La mano de obra solo se puede cargar mientras la OT esta en diagnostico o reparacion.");
        }

        if (orden.Presupuestos.Any(presupuesto => presupuesto.Estado == EstadoPresupuesto.Aprobado))
        {
            return Result<int>.Fallo("El presupuesto ya fue aprobado y no se puede modificar.");
        }

        try
        {
            var id = await _taller.AgregarManoObraAsync(
                ordenId,
                request.Descripcion.Trim(),
                request.Cantidad,
                request.PrecioUnitario,
                cancellationToken);

            return id is null
                ? Result<int>.Fallo("La orden de trabajo ya no existe.")
                : Result<int>.Ok(id.Value);
        }
        catch (InvalidOperationException ex)
        {
            return Result<int>.Fallo(ex.Message);
        }
    }

    public async Task<Result> QuitarManoObraAsync(
        int ordenId,
        int itemId,
        CancellationToken cancellationToken = default)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (orden.RequierePresupuesto)
        {
            return Result.Fallo("La mano de obra de esta OT se define en el presupuesto previo y no se edita desde seguimiento.");
        }

        if (orden.Estado is not (EstadoOrdenTrabajo.EnDiagnostico or EstadoOrdenTrabajo.EnReparacion))
        {
            return Result.Fallo("La mano de obra solo se puede editar mientras la OT esta en diagnostico o reparacion.");
        }

        try
        {
            var quitado = await _taller.QuitarManoObraAsync(ordenId, itemId, cancellationToken);
            return quitado
                ? Result.Ok()
                : Result.Fallo("El item de mano de obra no existe o no pertenece a esta OT.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    private async Task<Result> ResolverAprobacionAsync(
        int ordenId,
        bool aprobar,
        CancellationToken cancellationToken)
    {
        var orden = await _taller.ObtenerOrdenAsync(ordenId, cancellationToken);
        if (orden is null)
        {
            return Result.Fallo("La orden de trabajo no existe.");
        }

        if (!orden.RequierePresupuesto)
        {
            return Result.Fallo("Esta OT no requiere presupuesto previo.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.PorAprobar)
        {
            return Result.Fallo("La OT no esta pendiente de aprobacion del presupuesto.");
        }

        var presupuesto = orden.Presupuestos
            .OrderByDescending(candidato => candidato.Version)
            .FirstOrDefault();

        if (presupuesto is null || presupuesto.Estado != EstadoPresupuesto.Pendiente)
        {
            return Result.Fallo("El presupuesto no esta pendiente de aprobacion.");
        }

        try
        {
            var actualizado = aprobar
                ? await _taller.AprobarPresupuestoAsync(ordenId, cancellationToken)
                : await _taller.RechazarPresupuestoAsync(ordenId, cancellationToken);

            return actualizado
                ? Result.Ok()
                : Result.Fallo("La orden de trabajo ya no existe.");
        }
        catch (InvalidOperationException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }
}
