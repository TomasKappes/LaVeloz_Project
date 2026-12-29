using System.Text;
using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class BalancePanelPdfTests : IntegrationTestBase
{
    private readonly BalancePanelPdfService _panelPdf;

    public BalancePanelPdfTests(PostgresTestFixture fixture) : base(fixture)
    {
        var balance = new BalanceService(new BalanceRepository(fixture.Factory));
        _panelPdf = new BalancePanelPdfService(balance);
    }

    [Fact]
    public async Task Panel_pdf_se_genera_con_datos_del_periodo()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 20, 15, 0, 0, DateTimeKind.Utc);
        var dia = new DateOnly(2026, 12, 20);
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);
        var producto = await Fixture.CrearProductoAsync("PDF-1", precioCosto: 400m, precioVenta: 1000m, stockActual: 10);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var venta = new Venta
            {
                Codigo = "V-9201",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var itemVenta = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 2,
                PrecioUnitario = 1000m,
                PrecioCostoUnitario = 400m
            };
            itemVenta.RecalcularSubtotal();
            venta.Items.Add(itemVenta);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);

            var orden = new OrdenTrabajo
            {
                Codigo = "OT-9201",
                ClienteId = cliente.Id,
                RodadoId = rodado.Id,
                FallaDeclarada = "Service",
                RequierePresupuesto = false,
                FechaIngreso = fecha.AddDays(-1),
                FechaEntregaEstimada = fecha
            };
            orden.IniciarReparacionSinPresupuesto();
            orden.Repuestos.Add(new OrdenTrabajoRepuesto
            {
                ProductoId = producto.Id,
                Cantidad = 1,
                PrecioUnitario = 1000m,
                PrecioCostoUnitario = 400m
            });
            var presupuesto = new Presupuesto { Version = 1 };
            var manoObra = new PresupuestoItem
            {
                Tipo = TipoItemPresupuesto.ManoObra,
                Descripcion = "Mano de obra",
                Cantidad = 1,
                PrecioUnitario = 2000m
            };
            manoObra.RecalcularSubtotal();
            presupuesto.Items.Add(manoObra);
            presupuesto.RecalcularTotales();
            orden.Presupuestos.Add(presupuesto);
            orden.Finalizar(fecha);
            orden.Entregar(fecha);
            db.OrdenesTrabajo.Add(orden);

            db.MovimientosCaja.AddRange(
                new MovimientoCaja
                {
                    CajaId = caja.Id,
                    UsuarioId = usuario.Id,
                    FechaHora = fecha,
                    Concepto = "Cobro OT-9201",
                    OrigenReferencia = "OT-9201",
                    MedioPago = MedioPago.Transferencia,
                    Tipo = TipoMovimientoCaja.Ingreso,
                    OrigenTipo = OrigenMovimientoCaja.CobroTaller,
                    Importe = 3000m
                },
                new MovimientoCaja
                {
                    CajaId = caja.Id,
                    UsuarioId = usuario.Id,
                    FechaHora = fecha,
                    Concepto = "Flete",
                    MedioPago = MedioPago.Efectivo,
                    Tipo = TipoMovimientoCaja.Egreso,
                    OrigenTipo = OrigenMovimientoCaja.Gasto,
                    Importe = 500m
                });

            await db.SaveChangesAsync();
        }

        var archivo = await _panelPdf.GenerarAsync(dia, dia);

        Assert.Equal("application/pdf", archivo.ContentType);
        Assert.Equal("panel_balance_20261220_20261220.pdf", archivo.NombreArchivo);
        Assert.True(archivo.Contenido.Length > 1000);
        var texto = Encoding.ASCII.GetString(archivo.Contenido);
        Assert.StartsWith("%PDF-", texto);
        Assert.Contains("%%EOF", texto);
    }

    [Fact]
    public async Task Panel_pdf_sin_datos_y_con_resultado_negativo_se_genera_sin_errores()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 21, 15, 0, 0, DateTimeKind.Utc);
        var dia = new DateOnly(2026, 12, 21);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            db.MovimientosCaja.Add(new MovimientoCaja
            {
                CajaId = caja.Id,
                UsuarioId = usuario.Id,
                FechaHora = fecha,
                Concepto = "Gasto sin ventas",
                MedioPago = MedioPago.Efectivo,
                Tipo = TipoMovimientoCaja.Egreso,
                OrigenTipo = OrigenMovimientoCaja.Gasto,
                Importe = 750m
            });
            await db.SaveChangesAsync();
        }

        var conNegativo = await _panelPdf.GenerarAsync(dia, dia);
        var sinDatos = await _panelPdf.GenerarAsync(new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 22));

        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(conNegativo.Contenido));
        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(sinDatos.Contenido));
    }
}
