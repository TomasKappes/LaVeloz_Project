using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class OrdenTrabajoTarea
{
    public int Id { get; set; }
    public int OrdenTrabajoId { get; set; }
    public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
    public string Tarea { get; set; } = string.Empty;
    public EstadoTarea Estado { get; private set; } = EstadoTarea.Pendiente;

    public void Iniciar()
    {
        if (Estado != EstadoTarea.Pendiente)
        {
            throw new InvalidOperationException("Solo una tarea pendiente puede iniciarse.");
        }

        Estado = EstadoTarea.EnCurso;
    }

    public void MarcarHecha()
    {
        if (Estado == EstadoTarea.Hecha)
        {
            throw new InvalidOperationException("La tarea ya esta marcada como hecha.");
        }

        Estado = EstadoTarea.Hecha;
    }
}
