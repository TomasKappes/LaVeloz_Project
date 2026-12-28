using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Tests.Domain;

public class ProductoDisponibilidadTests
{
    [Fact]
    public void Disponibilidad_se_deriva_del_tipo_y_estado_activo()
    {
        var venta = new Producto { Disponibilidad = DisponibilidadProducto.Venta };
        Assert.True(venta.DisponibleParaVenta);
        Assert.False(venta.DisponibleParaTaller);

        var taller = new Producto { Disponibilidad = DisponibilidadProducto.Taller };
        Assert.False(taller.DisponibleParaVenta);
        Assert.True(taller.DisponibleParaTaller);

        var ambos = new Producto { Disponibilidad = DisponibilidadProducto.VentaYTaller };
        Assert.True(ambos.DisponibleParaVenta);
        Assert.True(ambos.DisponibleParaTaller);

        var inactivo = new Producto { Disponibilidad = DisponibilidadProducto.VentaYTaller, Activo = false };
        Assert.False(inactivo.DisponibleParaVenta);
        Assert.False(inactivo.DisponibleParaTaller);
    }
}
