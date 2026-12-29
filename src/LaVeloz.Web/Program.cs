using System.Globalization;
using System.Net;
using LaVeloz.Application.Caja;
using LaVeloz.Application.Clientes;
using LaVeloz.Application.Dashboard;
using LaVeloz.Application.Exportacion;
using LaVeloz.Application.Reportes;
using LaVeloz.Application.Stock;
using LaVeloz.Application.Taller;
using LaVeloz.Application.Ventas;
using LaVeloz.Infrastructure;
using LaVeloz.Infrastructure.Persistence;
using LaVeloz.Infrastructure.Persistence.Seed;
using LaVeloz.Web.Auth;
using LaVeloz.Web.Components;
using LaVeloz.Web.Exportacion;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexion NO se hardcodea. En desarrollo local viene de
// dotnet user-secrets; en produccion/Docker, de la variable de entorno
// ConnectionStrings__DefaultConnection. Si falta, la app falla al arrancar.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Falta ConnectionStrings:DefaultConnection. Configurala con user-secrets o con la variable de entorno ConnectionStrings__DefaultConnection.");

// Cultura argentina para toda la app: montos ($ 618.450) y fechas locales.
var culture = new CultureInfo("es-AR");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddInfrastructure(connectionString);

// Detras de un proxy inverso (Nginx/Traefik/Caddy) la peticion llega por HTTP
// interno; estas cabeceras permiten reconstruir el esquema original (https).
// Si el proxy no es loopback, configurar Proxy:KnownProxies con IPs separadas por coma.
var knownProxies = builder.Configuration["Proxy:KnownProxies"];
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    if (!string.IsNullOrWhiteSpace(knownProxies))
    {
        options.KnownProxies.Clear();
        options.KnownIPNetworks.Clear();
        foreach (var proxy in knownProxies.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (IPAddress.TryParse(proxy, out var direccion))
            {
                options.KnownProxies.Add(direccion);
            }
        }
    }
});

// Servicios de aplicacion (orquestan Domain + interfaces de persistencia).
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IRodadoService, RodadoService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<IOrdenTrabajoService, OrdenTrabajoService>();
builder.Services.AddScoped<IPresupuestoService, PresupuestoService>();
builder.Services.AddScoped<ICajaService, CajaService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddScoped<IBalancePanelPdfService, BalancePanelPdfService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IExportacionService, ExportacionService>();

// Autenticacion por cookie + RBAC. La cookie se emite en /auth/* (formularios
// SSR) y AuthorizeRouteView protege rutas y componentes en el resto de la app.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/acceso-denegado";
        options.Cookie.Name = "LaVeloz.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Migraciones controladas: en desarrollo se aplican manualmente con dotnet ef;
// en Docker/produccion se habilitan con Database__ApplyMigrationsOnStartup=true.
// Si la migracion falla, el arranque se aborta para no servir una app rota.
if (builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    try
    {
        await using var migrationScope = app.Services.CreateAsyncScope();
        var migrationFactory = migrationScope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var migrationDb = await migrationFactory.CreateDbContextAsync();
        await migrationDb.Database.MigrateAsync();
        app.Logger.LogInformation("Migraciones de base de datos aplicadas al iniciar.");
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex, "Fallo la aplicacion de migraciones al iniciar.");
        throw;
    }
}

// Seed idempotente: solo inserta si la BD esta vacia. Si PostgreSQL no
// responde o falta migrar, se registra una advertencia y la app igual
// arranca (el endpoint /health/ready devolvera 503).
try
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    await DbSeeder.SeedAsync(dbFactory);
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "No se pudo ejecutar el seed inicial de la base de datos.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Salud: /health (compatibilidad) y /health/ready validan PostgreSQL + esquema;
// /health/live solo confirma que el proceso esta vivo.
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = registro => registro.Tags.Contains("ready")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registro => registro.Tags.Contains("ready")
});
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = registro => registro.Tags.Contains("live")
});

app.MapAuthEndpoints();
app.MapExportEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
