using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Infrastructure;

/// <summary>
/// Factory de DbContext para tests: apunta a PostgreSQL real (base laveloz_test)
/// usando la cadena definida en ConnectionStrings__TestConnection.
/// </summary>
public sealed class TestDbContextFactory : IDbContextFactory<AppDbContext>
{
    private readonly string _connectionString;

    public TestDbContextFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }

    public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(CreateDbContext());
    }
}

public sealed class PostgresTestFixture : IAsyncLifetime
{
    public const string TestPassword = "TestLaVeloz2026!";

    private readonly string _connectionString;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public PostgresTestFixture()
    {
        _connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__TestConnection")
            ?? throw new InvalidOperationException(
                "Falta ConnectionStrings__TestConnection. Definila apuntando a la base de pruebas PostgreSQL (por ejemplo laveloz_test).");

        Factory = new TestDbContextFactory(_connectionString);
    }

    public IDbContextFactory<AppDbContext> Factory { get; }

    public async Task InitializeAsync()
    {
        await using var db = Factory.CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    public async Task ResetAsync()
    {
        await using var db = Factory.CreateDbContext();
        await db.Database.ExecuteSqlRawAsync(
            """
            TRUNCATE TABLE
                venta_item,
                venta,
                movimiento_caja,
                caja,
                presupuesto_item,
                presupuesto,
                orden_trabajo_repuesto,
                orden_trabajo_tarea,
                orden_trabajo,
                movimiento_stock,
                producto,
                rodado,
                cliente,
                usuario
            RESTART IDENTITY CASCADE;

            UPDATE contador_codigo SET ultimo = 0;
            """);
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    public async Task<Usuario> CrearUsuarioAsync(
        string nombreUsuario = "tester",
        RolUsuario rol = RolUsuario.Dueno,
        bool activo = true)
    {
        await using var db = Factory.CreateDbContext();
        var usuario = new Usuario
        {
            NombreUsuario = nombreUsuario,
            Nombre = $"Usuario {nombreUsuario}",
            Iniciales = "TS",
            Rol = rol,
            Activo = activo
        };
        usuario.PasswordHash = _hasher.HashPassword(usuario, TestPassword);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return usuario;
    }

    public async Task<Cliente> CrearClienteAsync(
        string nombre = "Cliente Prueba",
        string? dni = null,
        string telefono = "3493 40-0000")
    {
        await using var db = Factory.CreateDbContext();
        var cliente = new Cliente
        {
            Nombre = nombre,
            Dni = Normalizador.Dni(dni),
            Telefono = telefono
        };
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();
        return cliente;
    }

    public async Task<Rodado> CrearRodadoAsync(
        int clienteId,
        string marca = "Venzo",
        string modelo = "Raptor R29",
        string? numeroCuadro = null)
    {
        await using var db = Factory.CreateDbContext();
        var rodado = new Rodado
        {
            ClienteId = clienteId,
            Marca = marca,
            Modelo = modelo,
            NumeroCuadro = numeroCuadro
        };
        db.Rodados.Add(rodado);
        await db.SaveChangesAsync();
        return rodado;
    }

    public async Task<Producto> CrearProductoAsync(
        string codigo = "P-001",
        string descripcion = "Producto de prueba",
        decimal precioCosto = 100m,
        decimal precioVenta = 200m,
        int stockActual = 10,
        int stockMinimo = 2,
        DisponibilidadProducto disponibilidad = DisponibilidadProducto.VentaYTaller,
        bool activo = true)
    {
        await using var db = Factory.CreateDbContext();
        var producto = new Producto
        {
            Codigo = codigo,
            Descripcion = descripcion,
            Categoria = "Prueba",
            PrecioCosto = precioCosto,
            PrecioVenta = precioVenta,
            StockActual = stockActual,
            StockMinimo = stockMinimo,
            Disponibilidad = disponibilidad,
            Activo = activo
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();
        return producto;
    }

    public async Task<Caja> CrearCajaAsync(decimal montoInicial = 1000m, DateTime? fecha = null)
    {
        await using var db = Factory.CreateDbContext();
        var fechaCaja = fecha ?? DateTime.UtcNow;
        var caja = new Caja
        {
            Fecha = fechaCaja,
            FechaOperativa = LaVeloz.Domain.Common.FechaNegocio.FechaOperativa(fechaCaja),
            MontoInicial = montoInicial
        };
        db.Cajas.Add(caja);
        await db.SaveChangesAsync();
        return caja;
    }
}

[CollectionDefinition("Postgres")]
public sealed class PostgresCollection : ICollectionFixture<PostgresTestFixture>
{
}

public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected IntegrationTestBase(PostgresTestFixture fixture)
    {
        Fixture = fixture;
    }

    protected PostgresTestFixture Fixture { get; }

    public Task InitializeAsync() => Fixture.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
