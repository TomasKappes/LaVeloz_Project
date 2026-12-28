using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

/// <summary>
/// Orden de Trabajo del taller. La maquina de estados vive en la entidad
/// (no en la UI) para que ninguna pantalla pueda saltarse transiciones.
/// </summary>
public class OrdenTrabajo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int RodadoId { get; set; }
    public Rodado Rodado { get; set; } = null!;
    public int? MecanicoId { get; set; }
    public Usuario? Mecanico { get; set; }
    public string FallaDeclarada { get; set; } = string.Empty;
    public string? TrabajosSolicitados { get; set; }
    public string? Diagnostico { get; set; }
    public bool RequierePresupuesto { get; set; } = true;
    public EstadoOrdenTrabajo Estado { get; private set; } = EstadoOrdenTrabajo.EnDiagnostico;
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
    public DateTime FechaEntregaEstimada { get; set; }
    public DateTime? FechaFinalizado { get; private set; }
    public DateTime? FechaEntregado { get; private set; }

    public ICollection<Presupuesto> Presupuestos { get; set; } = new List<Presupuesto>();
    public ICollection<OrdenTrabajoRepuesto> Repuestos { get; set; } = new List<OrdenTrabajoRepuesto>();
    public ICollection<OrdenTrabajoTarea> Tareas { get; set; } = new List<OrdenTrabajoTarea>();

    // Unica fuente de verdad para saber que presupuesto define el cobro:
    // con presupuesto previo solo vale el Aprobado mas reciente; sin el,
    // se usa el ultimo presupuesto interno aunque quede Pendiente.
    public Presupuesto? ObtenerPresupuestoReferencia()
    {
        return RequierePresupuesto
            ? Presupuestos
                .Where(presupuesto => presupuesto.Estado == EstadoPresupuesto.Aprobado)
                .OrderByDescending(presupuesto => presupuesto.Version)
                .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                .FirstOrDefault()
            : Presupuestos
                .OrderByDescending(presupuesto => presupuesto.Version)
                .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                .FirstOrDefault();
    }

    public decimal CalcularManoObra()
    {
        return ObtenerPresupuestoReferencia()?.Items
            .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario) ?? 0m;
    }

    public (decimal Repuestos, decimal ManoObra, decimal Total) CalcularTotales()
    {
        var repuestos = Repuestos.Sum(repuesto => repuesto.Cantidad * repuesto.PrecioUnitario);
        var manoObra = CalcularManoObra();
        return (repuestos, manoObra, repuestos + manoObra);
    }

    public void RegistrarDiagnostico(string diagnostico)
    {
        if (Estado != EstadoOrdenTrabajo.EnDiagnostico)
        {
            throw new InvalidOperationException("El diagnostico solo se registra mientras la OT esta en diagnostico.");
        }

        if (string.IsNullOrWhiteSpace(diagnostico))
        {
            throw new ArgumentException("El diagnostico es obligatorio.", nameof(diagnostico));
        }

        Diagnostico = diagnostico.Trim();
    }

    public void EnviarPresupuesto()
    {
        if (Estado != EstadoOrdenTrabajo.EnDiagnostico)
        {
            throw new InvalidOperationException("Solo una OT en diagnostico puede enviarse a aprobacion.");
        }

        Estado = EstadoOrdenTrabajo.PorAprobar;
    }

    public void AprobarPresupuesto()
    {
        if (Estado != EstadoOrdenTrabajo.PorAprobar)
        {
            throw new InvalidOperationException("Solo una OT pendiente de aprobacion puede pasar a reparacion.");
        }

        Estado = EstadoOrdenTrabajo.EnReparacion;
    }

    public void RechazarPresupuesto()
    {
        if (Estado != EstadoOrdenTrabajo.PorAprobar)
        {
            throw new InvalidOperationException("Solo una OT pendiente de aprobacion puede rechazarse.");
        }

        Estado = EstadoOrdenTrabajo.EnDiagnostico;
    }

    public void IniciarReparacionSinPresupuesto()
    {
        if (RequierePresupuesto)
        {
            throw new InvalidOperationException("Esta OT requiere presupuesto previo; no puede pasar directo a reparacion.");
        }

        if (Estado != EstadoOrdenTrabajo.EnDiagnostico)
        {
            throw new InvalidOperationException("Solo una OT en diagnostico puede pasar directamente a reparacion.");
        }

        Estado = EstadoOrdenTrabajo.EnReparacion;
    }

    public void Finalizar(DateTime? fecha = null)
    {
        if (Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            throw new InvalidOperationException("Solo una OT en reparacion puede finalizarse.");
        }

        Estado = EstadoOrdenTrabajo.Finalizado;
        FechaFinalizado = fecha ?? DateTime.UtcNow;
    }

    public void Entregar(DateTime? fecha = null)
    {
        if (Estado != EstadoOrdenTrabajo.Finalizado)
        {
            throw new InvalidOperationException("Solo una OT finalizada puede entregarse.");
        }

        Estado = EstadoOrdenTrabajo.Entregado;
        FechaEntregado = fecha ?? DateTime.UtcNow;
    }
}
