using LaVeloz.Application.Taller;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Autenticacion;
using LaVeloz.Infrastructure.Persistence.Seed;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Infrastructure;

[Collection("Postgres")]
public class AutenticacionYSeedTests : IntegrationTestBase
{
    public AutenticacionYSeedTests(PostgresTestFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Login_valida_password_y_usuario_activo()
    {
        var usuario = await Fixture.CrearUsuarioAsync("lgomez", RolUsuario.Vendedor);
        var auth = new AutenticacionService(Fixture.Factory);

        var correcto = await auth.IniciarSesionAsync("  LGOMEZ ", PostgresTestFixture.TestPassword);
        Assert.NotNull(correcto);
        Assert.Equal(usuario.Id, correcto.Id);
        Assert.Equal(RolUsuario.Vendedor, correcto.Rol);

        Assert.Null(await auth.IniciarSesionAsync("lgomez", "password-incorrecta"));
        Assert.Null(await auth.IniciarSesionAsync("no-existe", PostgresTestFixture.TestPassword));
    }

    [Fact]
    public async Task Usuario_inactivo_no_puede_iniciar_sesion_ni_ser_demo()
    {
        await Fixture.CrearUsuarioAsync("inactivo", RolUsuario.Vendedor, activo: false);
        var auth = new AutenticacionService(Fixture.Factory);

        Assert.Null(await auth.IniciarSesionAsync("inactivo", PostgresTestFixture.TestPassword));
        Assert.Null(await auth.ObtenerUsuarioDemoAsync(RolUsuario.Vendedor));
    }

    [Fact]
    public async Task Demo_devuelve_usuario_activo_del_rol_solicitado()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("lgomez", RolUsuario.Vendedor);
        await Fixture.CrearUsuarioAsync("admin", RolUsuario.Dueno);
        var auth = new AutenticacionService(Fixture.Factory);

        var sesion = await auth.ObtenerUsuarioDemoAsync(RolUsuario.Vendedor);

        Assert.NotNull(sesion);
        Assert.Equal(vendedor.Id, sesion.Id);
        Assert.Equal(RolUsuario.Vendedor, sesion.Rol);
    }

    [Fact]
    public async Task Seed_es_idempotente_y_carga_datos_del_mvp()
    {
        await DbSeeder.SeedAsync(Fixture.Factory);
        await DbSeeder.SeedAsync(Fixture.Factory);

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(4, await db.Usuarios.CountAsync());
        Assert.Equal(4, await db.Clientes.CountAsync());
        Assert.Equal(5, await db.Rodados.CountAsync());
        Assert.Equal(8, await db.Productos.CountAsync());
        Assert.Equal(3, await db.OrdenesTrabajo.CountAsync());
        Assert.Equal(1, await db.Cajas.CountAsync());
    }

    [Fact]
    public async Task Productos_del_seed_tienen_costo_y_precio_de_venta_cargados()
    {
        await DbSeeder.SeedAsync(Fixture.Factory);

        await using var db = Fixture.Factory.CreateDbContext();
        var productos = await db.Productos.AsNoTracking().ToListAsync();

        Assert.Equal(8, productos.Count);
        Assert.All(productos, producto =>
        {
            Assert.True(producto.PrecioCosto > 0, $"{producto.Codigo} no tiene precio de costo.");
            Assert.True(producto.PrecioVenta > 0, $"{producto.Codigo} no tiene precio de venta.");
            Assert.True(producto.PrecioVenta > producto.PrecioCosto, $"{producto.Codigo} vende por debajo o igual al costo.");
        });
    }

    [Fact]
    public async Task Crear_ot_despues_del_seed_continua_desde_el_ultimo_codigo()
    {
        await DbSeeder.SeedAsync(Fixture.Factory);

        await using var db = Fixture.Factory.CreateDbContext();
        var cliente = await db.Clientes.Include(c => c.Rodados).FirstAsync();
        var rodado = cliente.Rodados.First();
        var ordenes = new OrdenTrabajoService(
            new TallerRepository(Fixture.Factory),
            new ClienteRepository(Fixture.Factory),
            new RodadoRepository(Fixture.Factory));

        var creada = await ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodado.Id,
            FallaDeclarada = "Nueva OT",
            RequierePresupuesto = false
        });

        Assert.True(creada.Exito);
        Assert.Equal("OT-0145", creada.Valor!.Codigo);
    }
}
