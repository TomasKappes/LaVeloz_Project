namespace LaVeloz.Domain.Entities;

public class Rodado
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? Tipo { get; set; }
    public string? Color { get; set; }
    public string? NumeroCuadro { get; set; }
    public string? Observaciones { get; set; }

    public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();
}
