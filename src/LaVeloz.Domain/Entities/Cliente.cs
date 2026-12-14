namespace LaVeloz.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Domicilio { get; set; }
    public string? Localidad { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Rodado> Rodados { get; set; } = new List<Rodado>();
    public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
