using System.Globalization;
using LaVeloz.Infrastructure;
using LaVeloz.Infrastructure.Persistence;
using LaVeloz.Infrastructure.Persistence.Seed;
using LaVeloz.Web.Components;
using Microsoft.EntityFrameworkCore;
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

var app = builder.Build();

// Seed idempotente: solo inserta si la BD esta vacia. Si PostgreSQL no
// responde o falta migrar, se registra una advertencia y la app igual
// arranca (el endpoint /health devolvera 503).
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
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

// Endpoint de salud: 200 Healthy si PostgreSQL responde, 503 si no.
app.MapHealthChecks("/health");

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
