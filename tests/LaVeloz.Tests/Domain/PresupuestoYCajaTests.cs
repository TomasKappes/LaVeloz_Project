using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Tests.Domain;

public class PresupuestoYCajaTests
{
    [Fact]
    public void Presupuesto_calcula_repuestos_mano_obra_y_adicionales()
    {
        var presupuesto = new Presupuesto();
        presupuesto.Items.Add(Item(TipoItemPresupuesto.Repuesto, 2, 1000m));
        presupuesto.Items.Add(Item(TipoItemPresupuesto.Adicional, 1, 500m));
        presupuesto.Items.Add(Item(TipoItemPresupuesto.ManoObra, 3, 2000m));

        presupuesto.RecalcularTotales();

        Assert.Equal(2500m, presupuesto.TotalRepuestos);
        Assert.Equal(6000m, presupuesto.TotalManoObra);
        Assert.Equal(8500m, presupuesto.Total);
    }

    [Fact]
    public void Presupuesto_aprobar_rechazar_y_reabrir_respetan_estados()
    {
        var aprobado = new Presupuesto();
        aprobado.Aprobar();
        Assert.Equal(EstadoPresupuesto.Aprobado, aprobado.Estado);
        Assert.Throws<InvalidOperationException>(() => aprobado.Rechazar());
        Assert.Throws<InvalidOperationException>(() => aprobado.Reabrir());

        var rechazado = new Presupuesto();
        rechazado.Rechazar();
        Assert.Equal(EstadoPresupuesto.Rechazado, rechazado.Estado);
        rechazado.Reabrir();
        Assert.Equal(EstadoPresupuesto.Pendiente, rechazado.Estado);
    }

    [Fact]
    public void Caja_se_cierra_y_solo_puede_reabrirse_una_vez_el_mismo_dia()
    {
        var fecha = new DateTime(2026, 12, 22, 10, 0, 0, DateTimeKind.Utc);
        var caja = new Caja
        {
            Fecha = fecha,
            FechaOperativa = DateOnly.FromDateTime(fecha),
            MontoInicial = 1000m
        };

        caja.Cerrar(50000m, 20000m, 10000m, fecha.AddHours(8));

        Assert.Equal(EstadoCaja.Cerrada, caja.Estado);
        Assert.Equal(50000m, caja.DeclaradoEfectivo);
        Assert.Equal(20000m, caja.DeclaradoTarjeta);
        Assert.Equal(10000m, caja.DeclaradoTransferencia);

        caja.Reabrir(usuarioId: 1, fechaReapertura: fecha.AddHours(9), fechaActual: DateOnly.FromDateTime(fecha));

        Assert.Equal(EstadoCaja.Abierta, caja.Estado);
        Assert.Equal(1, caja.UsuarioReaperturaId);
        Assert.NotNull(caja.FechaReapertura);

        caja.Cerrar(50000m, 20000m, 10000m, fecha.AddHours(10));
        Assert.Throws<InvalidOperationException>(
            () => caja.Reabrir(1, fecha.AddHours(11), DateOnly.FromDateTime(fecha)));
    }

    [Fact]
    public void Caja_no_puede_reabrirse_otro_dia()
    {
        var fecha = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);
        var caja = new Caja { Fecha = fecha, FechaOperativa = DateOnly.FromDateTime(fecha) };
        caja.Cerrar(0, 0, 0, fecha.AddHours(1));

        Assert.Throws<InvalidOperationException>(
            () => caja.Reabrir(1, fecha.AddDays(1), DateOnly.FromDateTime(fecha.AddDays(1))));
    }

    private static PresupuestoItem Item(TipoItemPresupuesto tipo, int cantidad, decimal precio)
    {
        var item = new PresupuestoItem
        {
            Tipo = tipo,
            Descripcion = tipo.ToString(),
            Cantidad = cantidad,
            PrecioUnitario = precio
        };
        item.RecalcularSubtotal();
        return item;
    }
}
