using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Tests.Domain;

public class OrdenTrabajoTests
{
    private static OrdenTrabajo CrearOrden(bool requierePresupuesto = true)
    {
        return new OrdenTrabajo
        {
            ClienteId = 1,
            RodadoId = 1,
            FallaDeclarada = "Falla de prueba",
            RequierePresupuesto = requierePresupuesto
        };
    }

    [Fact]
    public void Nace_en_diagnostico_cuando_requiere_presupuesto()
    {
        var orden = CrearOrden(requierePresupuesto: true);

        Assert.Equal(EstadoOrdenTrabajo.EnDiagnostico, orden.Estado);
    }

    [Fact]
    public void Flujo_completo_con_presupuesto()
    {
        var orden = CrearOrden();

        orden.RegistrarDiagnostico("Cambio de cadena");
        orden.EnviarPresupuesto();

        Assert.Equal(EstadoOrdenTrabajo.PorAprobar, orden.Estado);
        Assert.Equal("Cambio de cadena", orden.Diagnostico);

        orden.AprobarPresupuesto();
        Assert.Equal(EstadoOrdenTrabajo.EnReparacion, orden.Estado);

        orden.Finalizar();
        Assert.Equal(EstadoOrdenTrabajo.Finalizado, orden.Estado);
        Assert.NotNull(orden.FechaFinalizado);

        orden.Entregar();
        Assert.Equal(EstadoOrdenTrabajo.Entregado, orden.Estado);
        Assert.NotNull(orden.FechaEntregado);
    }

    [Fact]
    public void Rechazar_presupuesto_vuelve_a_diagnostico()
    {
        var orden = CrearOrden();
        orden.RegistrarDiagnostico("Diagnostico");
        orden.EnviarPresupuesto();

        orden.RechazarPresupuesto();

        Assert.Equal(EstadoOrdenTrabajo.EnDiagnostico, orden.Estado);
    }

    [Fact]
    public void Iniciar_reparacion_sin_presupuesto_es_directo_solo_si_no_lo_requiere()
    {
        var orden = CrearOrden(requierePresupuesto: false);
        orden.IniciarReparacionSinPresupuesto();

        Assert.Equal(EstadoOrdenTrabajo.EnReparacion, orden.Estado);

        var ordenConPresupuesto = CrearOrden(requierePresupuesto: true);
        Assert.Throws<InvalidOperationException>(() => ordenConPresupuesto.IniciarReparacionSinPresupuesto());
    }

    [Fact]
    public void No_permite_transiciones_invalidas()
    {
        var orden = CrearOrden();

        Assert.Throws<InvalidOperationException>(() => orden.AprobarPresupuesto());
        Assert.Throws<InvalidOperationException>(() => orden.RechazarPresupuesto());
        Assert.Throws<InvalidOperationException>(() => orden.Finalizar());
        Assert.Throws<InvalidOperationException>(() => orden.Entregar());
    }

    [Fact]
    public void Diagnostico_vacio_es_rechazado()
    {
        var orden = CrearOrden();

        Assert.Throws<ArgumentException>(() => orden.RegistrarDiagnostico("   "));
    }

    [Fact]
    public void Presupuesto_de_referencia_y_totales_siguen_la_regla_del_dominio()
    {
        var orden = CrearOrden(requierePresupuesto: true);
        var aprobado = PresupuestoConManoObra(version: 1, precio: 3000m, aprobado: true);
        var pendientePosterior = PresupuestoConManoObra(version: 2, precio: 9999m, aprobado: false);
        orden.Presupuestos.Add(aprobado);
        orden.Presupuestos.Add(pendientePosterior);
        orden.Repuestos.Add(new OrdenTrabajoRepuesto { Cantidad = 2, PrecioUnitario = 500m });

        Assert.Same(aprobado, orden.ObtenerPresupuestoReferencia());
        Assert.Equal(3000m, orden.CalcularManoObra());
        Assert.Equal((1000m, 3000m, 4000m), orden.CalcularTotales());

        var sinPresupuestoPrevio = CrearOrden(requierePresupuesto: false);
        var internoAnterior = PresupuestoConManoObra(version: 1, precio: 1000m, aprobado: false);
        var internoUltimo = PresupuestoConManoObra(version: 2, precio: 2500m, aprobado: false);
        sinPresupuestoPrevio.Presupuestos.Add(internoAnterior);
        sinPresupuestoPrevio.Presupuestos.Add(internoUltimo);

        Assert.Same(internoUltimo, sinPresupuestoPrevio.ObtenerPresupuestoReferencia());
        Assert.Equal(2500m, sinPresupuestoPrevio.CalcularManoObra());
    }

    private static Presupuesto PresupuestoConManoObra(int version, decimal precio, bool aprobado)
    {
        var presupuesto = new Presupuesto { Version = version };
        var item = new PresupuestoItem
        {
            Tipo = TipoItemPresupuesto.ManoObra,
            Descripcion = "Mano de obra",
            Cantidad = 1,
            PrecioUnitario = precio
        };
        item.RecalcularSubtotal();
        presupuesto.Items.Add(item);
        presupuesto.RecalcularTotales();

        if (aprobado)
        {
            presupuesto.Aprobar();
        }

        return presupuesto;
    }
}
