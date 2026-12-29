using LaVeloz.Application.Caja;
using LaVeloz.Application.Taller;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class TallerTests : IntegrationTestBase
{
    private readonly OrdenTrabajoService _ordenes;
    private readonly PresupuestoService _presupuestos;
    private readonly CajaService _caja;

    public TallerTests(PostgresTestFixture fixture) : base(fixture)
    {
        var taller = new TallerRepository(fixture.Factory);
        _ordenes = new OrdenTrabajoService(
            taller,
            new ClienteRepository(fixture.Factory),
            new RodadoRepository(fixture.Factory));
        _presupuestos = new PresupuestoService(taller, new InventarioRepository(fixture.Factory));
        _caja = new CajaService(new CajaRepository(fixture.Factory));
    }

    [Fact]
    public async Task Crear_ot_sin_presupuesto_previo_nace_en_reparacion_y_con_codigo_correlativo()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);

        var creada = await _ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodado.Id,
            FallaDeclarada = "Frenos flojos",
            RequierePresupuesto = false
        });

        Assert.True(creada.Exito);
        Assert.Equal("OT-0001", creada.Valor!.Codigo);

        var detalle = await _ordenes.ObtenerAsync(creada.Valor.Id);
        Assert.Equal(EstadoOrdenTrabajo.EnReparacion, detalle!.Estado);
        Assert.True(detalle.FechaEntregaEstimada > detalle.FechaIngreso);
    }

    [Fact]
    public async Task Crear_ot_con_presupuesto_previo_nace_en_diagnostico_y_valida_rodado_del_cliente()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var otroCliente = await Fixture.CrearClienteAsync("Otro cliente");
        var rodadoAjeno = await Fixture.CrearRodadoAsync(otroCliente.Id);

        var invalida = await _ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodadoAjeno.Id,
            FallaDeclarada = "Falla",
            RequierePresupuesto = true
        });
        Assert.False(invalida.Exito);
        Assert.Contains("no pertenece", invalida.Error);

        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var creada = await _ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodado.Id,
            FallaDeclarada = "Falla",
            RequierePresupuesto = true
        });

        Assert.True(creada.Exito);
        var detalle = await _ordenes.ObtenerAsync(creada.Valor!.Id);
        Assert.Equal(EstadoOrdenTrabajo.EnDiagnostico, detalle!.Estado);
    }

    [Fact]
    public async Task Presupuesto_requiere_justificacion_al_modificar_y_sigue_el_flujo_aprobar_rechazar()
    {
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: true);

        var sinItems = await _presupuestos.GuardarAsync(ot.Id, new GuardarPresupuestoRequest());
        Assert.False(sinItems.Exito);

        var request = PresupuestoConManoObra("Service frenos", 30000m);
        var guardado = await _presupuestos.GuardarAsync(ot.Id, request);
        Assert.True(guardado.Exito);

        var sinJustificar = await _presupuestos.GuardarAsync(ot.Id, request);
        Assert.False(sinJustificar.Exito);
        Assert.Contains("justificacion", sinJustificar.Error);

        request.Justificacion = "Se agrego una tarea adicional";
        var justificado = await _presupuestos.GuardarAsync(ot.Id, request);
        Assert.True(justificado.Exito);

        Assert.True((await _presupuestos.EnviarAsync(ot.Id)).Exito);
        Assert.Equal(EstadoOrdenTrabajo.PorAprobar, (await _ordenes.ObtenerAsync(ot.Id))!.Estado);

        Assert.True((await _presupuestos.RechazarAsync(ot.Id)).Exito);
        var rechazada = await _ordenes.ObtenerAsync(ot.Id);
        Assert.Equal(EstadoOrdenTrabajo.EnDiagnostico, rechazada!.Estado);
        Assert.Equal(EstadoPresupuesto.Rechazado, rechazada.Presupuesto!.Estado);

        Assert.False((await _presupuestos.EnviarAsync(ot.Id)).Exito);
        Assert.True((await _presupuestos.GuardarAsync(ot.Id, request)).Exito);
        Assert.True((await _presupuestos.EnviarAsync(ot.Id)).Exito);
        Assert.True((await _presupuestos.AprobarAsync(ot.Id)).Exito);
        var aprobada = await _ordenes.ObtenerAsync(ot.Id);
        Assert.Equal(EstadoOrdenTrabajo.EnReparacion, aprobada!.Estado);
        Assert.Equal(EstadoPresupuesto.Aprobado, aprobada.Presupuesto!.Estado);
    }

    [Fact]
    public async Task Mano_de_obra_interna_se_agrega_y_quita_solo_en_ot_sin_presupuesto_previo()
    {
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: false);

        var agregado = await _presupuestos.AgregarManoObraAsync(ot.Id, new AgregarManoObraRequest
        {
            Descripcion = "Ajuste general",
            Cantidad = 1,
            PrecioUnitario = 12000m
        });
        Assert.True(agregado.Exito);

        var conManoObra = await _ordenes.ObtenerAsync(ot.Id);
        Assert.Equal(12000m, conManoObra!.TotalManoObraAprobada);

        var quitado = await _presupuestos.QuitarManoObraAsync(ot.Id, agregado.Valor);
        Assert.True(quitado.Exito);
        var sinManoObra = await _ordenes.ObtenerAsync(ot.Id);
        Assert.Null(sinManoObra!.Presupuesto);

        var otConPresupuesto = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: true);
        var rechazado = await _presupuestos.AgregarManoObraAsync(otConPresupuesto.Id, new AgregarManoObraRequest
        {
            Descripcion = "No permitida",
            Cantidad = 1,
            PrecioUnitario = 1000m
        });
        Assert.False(rechazado.Exito);
    }

    [Fact]
    public async Task Asignar_y_quitar_repuesto_descuenta_y_revierte_stock_con_movimientos()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var producto = await Fixture.CrearProductoAsync("R-010", precioVenta: 2500m, stockActual: 10);
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: false);

        var asignado = await _ordenes.AsignarRepuestoAsync(ot.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = producto.Id,
            Cantidad = 3
        });
        Assert.True(asignado.Exito);

        var duplicado = await _ordenes.AsignarRepuestoAsync(ot.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = producto.Id,
            Cantidad = 1
        });
        Assert.False(duplicado.Exito);

        var sinStock = await _ordenes.AsignarRepuestoAsync(ot.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = (await Fixture.CrearProductoAsync("R-011", stockActual: 1)).Id,
            Cantidad = 2
        });
        Assert.False(sinStock.Exito);

        var detalle = await _ordenes.ObtenerAsync(ot.Id);
        var repuesto = Assert.Single(detalle!.Repuestos);
        Assert.Equal(7500m, detalle.TotalRepuestosAsignados);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            Assert.Equal(7, (await db.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
            var salida = await db.MovimientosStock.SingleAsync(m => m.ProductoId == producto.Id && m.Tipo == TipoMovimientoStock.SalidaOt);
            Assert.Equal(-3, salida.Cantidad);
        }

        var quitado = await _ordenes.QuitarRepuestoAsync(ot.Id, repuesto.Id, usuario.Id);
        Assert.True(quitado.Exito);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            Assert.Equal(10, (await db.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
            Assert.True(await db.MovimientosStock.AnyAsync(m => m.ProductoId == producto.Id && m.Tipo == TipoMovimientoStock.Reversa));
        }
    }

    [Fact]
    public async Task Repuesto_asignado_conserva_el_costo_historico()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var producto = await Fixture.CrearProductoAsync("R-030", precioCosto: 400m, precioVenta: 900m, stockActual: 5);
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: false);

        Assert.True((await _ordenes.AsignarRepuestoAsync(ot.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = producto.Id,
            Cantidad = 2
        })).Exito);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var guardado = await db.Productos.SingleAsync(p => p.Id == producto.Id);
            guardado.PrecioCosto = 5000m;
            await db.SaveChangesAsync();
        }

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var repuesto = await db.OrdenesTrabajoRepuestos.SingleAsync(r => r.OrdenTrabajoId == ot.Id);
            Assert.Equal(400m, repuesto.PrecioCostoUnitario);
        }
    }

    [Fact]
    public async Task Tareas_se_pueden_gestionar_y_finalizar_ot_aunque_queden_pendientes()
    {
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: false);

        var tarea = await _ordenes.AgregarTareaAsync(ot.Id, new AgregarTareaRequest { Tarea = "Centrar rueda" });
        Assert.True(tarea.Exito);
        Assert.True((await _ordenes.IniciarTareaAsync(ot.Id, tarea.Valor)).Exito);
        Assert.True((await _ordenes.MarcarTareaHechaAsync(ot.Id, tarea.Valor)).Exito);

        var segunda = await _ordenes.AgregarTareaAsync(ot.Id, new AgregarTareaRequest { Tarea = "Lubricar" });
        Assert.True(segunda.Exito);

        var finalizar = await _ordenes.FinalizarAsync(ot.Id);
        Assert.True(finalizar.Exito);
        var detalle = await _ordenes.ObtenerAsync(ot.Id);
        Assert.Equal(EstadoOrdenTrabajo.Finalizado, detalle!.Estado);
        Assert.Equal(2, detalle.Tareas.Count);
    }

    [Fact]
    public async Task Liquidar_ot_finalizada_genera_ingreso_en_caja_y_no_se_puede_liquidar_dos_veces()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var (cliente, rodado) = await CrearClienteConRodadoAsync();
        var producto = await Fixture.CrearProductoAsync("R-010", precioVenta: 2000m, stockActual: 5);
        var ot = await CrearOtAsync(cliente.Id, rodado.Id, requierePresupuesto: false);

        Assert.True((await _ordenes.AsignarRepuestoAsync(ot.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = producto.Id,
            Cantidad = 2
        })).Exito);
        Assert.True((await _presupuestos.AgregarManoObraAsync(ot.Id, new AgregarManoObraRequest
        {
            Descripcion = "Service completo",
            Cantidad = 1,
            PrecioUnitario = 15000m
        })).Exito);
        Assert.True((await _ordenes.FinalizarAsync(ot.Id)).Exito);

        var sinCaja = await _ordenes.LiquidarAsync(ot.Id, usuario.Id, new LiquidarOrdenRequest { MedioPago = MedioPago.Efectivo });
        Assert.False(sinCaja.Exito);

        var apertura = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 5000m });
        Assert.True(apertura.Exito);

        var liquidacion = await _ordenes.LiquidarAsync(ot.Id, usuario.Id, new LiquidarOrdenRequest { MedioPago = MedioPago.Efectivo });

        Assert.True(liquidacion.Exito);
        Assert.Equal(4000m, liquidacion.Valor!.TotalRepuestos);
        Assert.Equal(15000m, liquidacion.Valor.TotalManoObra);
        Assert.Equal(19000m, liquidacion.Valor.Total);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var movimiento = await db.MovimientosCaja.SingleAsync(m => m.Id == liquidacion.Valor.MovimientoCajaId);
            Assert.Equal(OrigenMovimientoCaja.CobroTaller, movimiento.OrigenTipo);
            Assert.Equal(19000m, movimiento.Importe);
            Assert.Equal(EstadoOrdenTrabajo.Entregado, (await db.OrdenesTrabajo.SingleAsync(o => o.Id == ot.Id)).Estado);
        }

        var detalleCaja = await _caja.ObtenerDetalleMovimientoAsync(liquidacion.Valor.MovimientoCajaId);
        Assert.NotNull(detalleCaja);
        Assert.Equal(cliente.Nombre, detalleCaja.ClienteNombre);
        Assert.Single(detalleCaja.Items);
        Assert.Single(detalleCaja.ManoObra);
        Assert.Equal(15000m, detalleCaja.ManoObra[0].Subtotal);

        var segunda = await _ordenes.LiquidarAsync(ot.Id, usuario.Id, new LiquidarOrdenRequest { MedioPago = MedioPago.Efectivo });
        Assert.False(segunda.Exito);
    }

    private async Task<(Cliente Cliente, Rodado Rodado)> CrearClienteConRodadoAsync()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        return (cliente, rodado);
    }

    private async Task<OrdenTrabajoCreadaDto> CrearOtAsync(int clienteId, int rodadoId, bool requierePresupuesto)
    {
        var creada = await _ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = clienteId,
            RodadoId = rodadoId,
            FallaDeclarada = "Falla de prueba",
            RequierePresupuesto = requierePresupuesto
        });
        Assert.True(creada.Exito);
        return creada.Valor!;
    }

    private static GuardarPresupuestoRequest PresupuestoConManoObra(string descripcion, decimal precio)
    {
        return new GuardarPresupuestoRequest
        {
            Items =
            [
                new PresupuestoItemRequest
                {
                    Tipo = TipoItemPresupuesto.ManoObra,
                    Descripcion = descripcion,
                    Cantidad = 1,
                    PrecioUnitario = precio
                }
            ]
        };
    }
}
