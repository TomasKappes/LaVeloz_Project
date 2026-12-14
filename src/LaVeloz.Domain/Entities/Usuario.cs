using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Iniciales { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<OrdenTrabajo> OrdenesTrabajoAsignadas { get; set; } = new List<OrdenTrabajo>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
