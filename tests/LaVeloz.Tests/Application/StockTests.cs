using LaVeloz.Application.Stock;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class StockTests : IntegrationTestBase
{
    private readonly ProductoService _productos;
    private readonly StockService _stock;

    public StockTests(PostgresTestFixture fixture) : base(fixture)
    {
        var inventario = new InventarioRepository(fixture.Factory);
        _productos = new ProductoService(inventario);
        _stock = new StockService(inventario);
    }

    [Fact]
    public async Task Crear_producto_con_stock_inicial_registra_movimiento_de_balance()
    {
        var usuario = await Fixture.CrearUsuarioAsync();

        var resultado = await _productos.CrearAsync(usuario.Id, new CrearProductoRequest
        {
            Codigo = "R-001",
            Descripcion = "Cadena de prueba",
            Categoria = "Repuestos",
            PrecioCosto = 100m,
            PrecioVenta = 200m,
            StockInicial = 5,
            StockMinimo = 1,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        });

        Assert.True(resultado.Exito);
        await using var db = Fixture.Factory.CreateDbContext();
        var producto = await db.Productos.SingleAsync(p => p.Id == resultado.Valor);
        var movimiento = await db.MovimientosStock.SingleAsync(m => m.ProductoId == producto.Id);

        Assert.Equal(5, producto.StockActual);
        Assert.Equal(TipoMovimientoStock.Ajuste, movimiento.Tipo);
        Assert.Equal(MotivoAjuste.Balance, movimiento.Motivo);
        Assert.Equal(5, movimiento.Cantidad);
        Assert.Equal(0, movimiento.StockAntes);
        Assert.Equal(5, movimiento.StockDespues);
    }

    [Fact]
    public async Task Producto_rechaza_codigo_duplicado_y_precios_negativos()
    {
        await Fixture.CrearProductoAsync("R-001");
        var usuario = await Fixture.CrearUsuarioAsync();

        var duplicado = await _productos.CrearAsync(usuario.Id, new CrearProductoRequest
        {
            Codigo = "R-001",
            Descripcion = "Otro producto",
            Categoria = "Repuestos",
            PrecioCosto = 10m,
            PrecioVenta = 20m
        });
        Assert.False(duplicado.Exito);
        Assert.Contains("codigo", duplicado.Error);

        var negativo = await _productos.CrearAsync(usuario.Id, new CrearProductoRequest
        {
            Codigo = "R-002",
            Descripcion = "Producto negativo",
            Categoria = "Repuestos",
            PrecioCosto = -1m,
            PrecioVenta = 20m
        });
        Assert.False(negativo.Exito);
        Assert.Contains("negativos", negativo.Error);
    }

    [Fact]
    public async Task Codigo_de_producto_se_normaliza_a_mayusculas_sin_espacios()
    {
        var usuario = await Fixture.CrearUsuarioAsync();

        var creado = await _productos.CrearAsync(usuario.Id, new CrearProductoRequest
        {
            Codigo = " r-900 ",
            Descripcion = "Codigo normalizado",
            Categoria = "Repuestos",
            PrecioCosto = 10m,
            PrecioVenta = 20m
        });

        Assert.True(creado.Exito);
        var producto = await _productos.ObtenerAsync(creado.Valor);
        Assert.Equal("R-900", producto!.Codigo);

        var duplicado = await _productos.CrearAsync(usuario.Id, new CrearProductoRequest
        {
            Codigo = "R-900",
            Descripcion = "Duplicado",
            Categoria = "Repuestos",
            PrecioCosto = 10m,
            PrecioVenta = 20m
        });
        Assert.False(duplicado.Exito);
    }

    [Fact]
    public async Task Productos_se_pagina_con_total_y_tamano_controlado()
    {
        await Fixture.CrearProductoAsync("P-001", "Producto A");
        await Fixture.CrearProductoAsync("P-002", "Producto B");
        await Fixture.CrearProductoAsync("P-003", "Producto C");

        var pagina1 = await _productos.BuscarPaginaAsync(null, null, pagina: 1, tamanoPagina: 2);
        var pagina2 = await _productos.BuscarPaginaAsync(null, null, pagina: 2, tamanoPagina: 2);

        Assert.Equal(3, pagina1.Total);
        Assert.Equal(2, pagina1.TotalPaginas);
        Assert.Equal(2, pagina1.Items.Count);
        Assert.Single(pagina2.Items);
    }

    [Fact]
    public async Task Editar_producto_no_modifica_el_stock_actual()
    {
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 7);

        var resultado = await _productos.ActualizarAsync(producto.Id, new ActualizarProductoRequest
        {
            Codigo = "R-001",
            Descripcion = "Cadena editada",
            Categoria = "Repuestos",
            PrecioCosto = 150m,
            PrecioVenta = 250m,
            StockMinimo = 3,
            Unidad = "Unidad",
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        });

        Assert.True(resultado.Exito);
        var actualizado = await _productos.ObtenerAsync(producto.Id);
        Assert.Equal("Cadena editada", actualizado!.Descripcion);
        Assert.Equal(7, actualizado.StockActual);
    }

    [Fact]
    public async Task Reposicion_clasifica_productos_agotados_criticos_y_en_el_limite()
    {
        await Fixture.CrearProductoAsync("A-001", "Agotado", stockActual: 0, stockMinimo: 5);
        await Fixture.CrearProductoAsync("A-002", "Critico", stockActual: 2, stockMinimo: 5);
        await Fixture.CrearProductoAsync("A-003", "Limite", stockActual: 5, stockMinimo: 5);
        await Fixture.CrearProductoAsync("A-004", "Disponible", stockActual: 10, stockMinimo: 5);

        var reposicion = await _stock.ObtenerReposicionAsync(null, null);

        Assert.Equal(3, reposicion.Count);
        Assert.Equal(NivelStock.Agotado, reposicion.Single(p => p.Codigo == "A-001").Nivel);
        Assert.Equal(NivelStock.Critico, reposicion.Single(p => p.Codigo == "A-002").Nivel);
        Assert.Equal(NivelStock.EnElLimite, reposicion.Single(p => p.Codigo == "A-003").Nivel);
        Assert.DoesNotContain(reposicion, p => p.Codigo == "A-004");
    }

    [Fact]
    public async Task Configurar_stock_minimo_y_registrar_ajuste_actualizan_correctamente()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 5, stockMinimo: 2);

        var minimo = await _stock.ConfigurarStockMinimoAsync(new ConfigurarStockMinimoRequest
        {
            ProductoId = producto.Id,
            NuevoStockMinimo = 4
        });
        Assert.True(minimo.Exito);

        var ajuste = await _stock.RegistrarAjusteAsync(usuario.Id, new RegistrarAjusteRequest
        {
            ProductoId = producto.Id,
            ConteoFisico = 8,
            Motivo = MotivoAjuste.Balance,
            Justificacion = "Conteo fisico mensual"
        });
        Assert.True(ajuste.Exito);

        await using var db = Fixture.Factory.CreateDbContext();
        var actualizado = await db.Productos.SingleAsync(p => p.Id == producto.Id);
        var movimiento = await db.MovimientosStock.SingleAsync(m => m.Id == ajuste.Valor);
        Assert.Equal(8, actualizado.StockActual);
        Assert.Equal(3, movimiento.Cantidad);
        Assert.Equal(5, movimiento.StockAntes);
        Assert.Equal(8, movimiento.StockDespues);
        Assert.Equal("Conteo fisico mensual", movimiento.Justificacion);
    }

    [Fact]
    public async Task Ajuste_sin_diferencia_o_sin_justificacion_es_rechazado()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 5);

        var sinDiferencia = await _stock.RegistrarAjusteAsync(usuario.Id, new RegistrarAjusteRequest
        {
            ProductoId = producto.Id,
            ConteoFisico = 5,
            Motivo = MotivoAjuste.Balance,
            Justificacion = "Sin diferencia"
        });
        Assert.False(sinDiferencia.Exito);

        var sinJustificacion = await _stock.RegistrarAjusteAsync(usuario.Id, new RegistrarAjusteRequest
        {
            ProductoId = producto.Id,
            ConteoFisico = 4,
            Motivo = MotivoAjuste.Rotura,
            Justificacion = "   "
        });
        Assert.False(sinJustificacion.Exito);
    }

    [Fact]
    public async Task Movimientos_de_stock_filtran_por_dia_operativo_argentino()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 1);
        await using (var db = Fixture.Factory.CreateDbContext())
        {
            db.MovimientosStock.Add(new MovimientoStock
            {
                ProductoId = producto.Id,
                UsuarioId = usuario.Id,
                Fecha = new DateTime(2026, 12, 23, 1, 0, 0, DateTimeKind.Utc),
                Tipo = TipoMovimientoStock.Ajuste,
                Motivo = MotivoAjuste.Balance,
                Justificacion = "Movimiento nocturno",
                Cantidad = 1,
                StockAntes = 0,
                StockDespues = 1
            });
            await db.SaveChangesAsync();
        }

        var dia22 = await _stock.BuscarMovimientosAsync(
            null, null, new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 22), producto.Id);
        var dia23 = await _stock.BuscarMovimientosAsync(
            null, null, new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 23), producto.Id);

        Assert.Single(dia22);
        Assert.Empty(dia23);
    }

    [Fact]
    public async Task Movimientos_de_stock_se_pagina_con_total()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 3);
        await using (var db = Fixture.Factory.CreateDbContext())
        {
            for (var i = 0; i < 3; i++)
            {
                db.MovimientosStock.Add(new MovimientoStock
                {
                    ProductoId = producto.Id,
                    UsuarioId = usuario.Id,
                    Fecha = new DateTime(2026, 12, 23, 10 + i, 0, 0, DateTimeKind.Utc),
                    Tipo = TipoMovimientoStock.Ajuste,
                    Motivo = MotivoAjuste.Balance,
                    Justificacion = $"Movimiento {i}",
                    Cantidad = 1,
                    StockAntes = i,
                    StockDespues = i + 1
                });
            }

            await db.SaveChangesAsync();
        }

        var pagina1 = await _stock.BuscarMovimientosPaginaAsync(
            null, null, null, null, pagina: 1, tamanoPagina: 2, producto.Id);
        var pagina2 = await _stock.BuscarMovimientosPaginaAsync(
            null, null, null, null, pagina: 2, tamanoPagina: 2, producto.Id);

        Assert.Equal(3, pagina1.Total);
        Assert.Equal(2, pagina1.TotalPaginas);
        Assert.Equal(2, pagina1.Items.Count);
        Assert.Single(pagina2.Items);
    }

    [Fact]
    public async Task Movimientos_de_stock_se_pueden_filtrar_por_producto_y_tipo()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var producto = await Fixture.CrearProductoAsync("R-001", stockActual: 5);
        await _stock.RegistrarAjusteAsync(usuario.Id, new RegistrarAjusteRequest
        {
            ProductoId = producto.Id,
            ConteoFisico = 3,
            Motivo = MotivoAjuste.Rotura,
            Justificacion = "Rotura"
        });

        var movimientos = await _stock.BuscarMovimientosAsync("R-001", TipoMovimientoStock.Ajuste, null, null, producto.Id);

        var movimiento = Assert.Single(movimientos);
        Assert.Equal(MotivoAjuste.Rotura, movimiento.Motivo);
        Assert.Equal(-2, movimiento.Cantidad);
    }
}
