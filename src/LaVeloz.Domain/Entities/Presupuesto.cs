using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class Presupuesto
{
    public int Id { get; set; }
    public int OrdenTrabajoId { get; set; }
    public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
    public int Version { get; set; } = 1;
    public EstadoPresupuesto Estado { get; private set; } = EstadoPresupuesto.Pendiente;
    public decimal TotalRepuestos { get; private set; }
    public decimal TotalManoObra { get; private set; }
    public decimal Total { get; private set; }
    public string? Justificacion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<PresupuestoItem> Items { get; set; } = new List<PresupuestoItem>();

    public void RecalcularTotales()
    {
        TotalManoObra = Items
            .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario);

        // Los adicionales se consideran parte de los repuestos presupuestados.
        TotalRepuestos = Items
            .Where(item => item.Tipo != TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario);

        Total = TotalRepuestos + TotalManoObra;
    }

    public void Aprobar()
    {
        if (Estado != EstadoPresupuesto.Pendiente)
        {
            throw new InvalidOperationException("Solo un presupuesto pendiente puede aprobarse.");
        }

        Estado = EstadoPresupuesto.Aprobado;
    }

    public void Rechazar()
    {
        if (Estado != EstadoPresupuesto.Pendiente)
        {
            throw new InvalidOperationException("Solo un presupuesto pendiente puede rechazarse.");
        }

        Estado = EstadoPresupuesto.Rechazado;
    }

    public void Reabrir()
    {
        if (Estado != EstadoPresupuesto.Rechazado)
        {
            throw new InvalidOperationException("Solo un presupuesto rechazado puede reabrirse para edicion.");
        }

        Estado = EstadoPresupuesto.Pendiente;
    }
}
