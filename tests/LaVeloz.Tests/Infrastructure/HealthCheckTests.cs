using LaVeloz.Infrastructure.Health;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LaVeloz.Tests.Infrastructure;

[Collection("Postgres")]
public class HealthCheckTests : IntegrationTestBase
{
    public HealthCheckTests(PostgresTestFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Esquema_esta_sano_cuando_las_migraciones_estan_aplicadas()
    {
        var check = new EsquemaHealthCheck(Fixture.Factory);
        var contexto = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("esquema", check, HealthStatus.Unhealthy, [])
        };

        var resultado = await check.CheckHealthAsync(contexto);

        Assert.Equal(HealthStatus.Healthy, resultado.Status);
    }

    [Fact]
    public async Task Esquema_no_esta_sano_si_no_se_puede_verificar_la_base()
    {
        var factory = new TestDbContextFactory(
            "Host=127.0.0.1;Port=1;Database=laveloz_test;Username=no;Password=no;Timeout=1;Command Timeout=1");
        var check = new EsquemaHealthCheck(factory);
        var contexto = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("esquema", check, HealthStatus.Unhealthy, [])
        };

        var resultado = await check.CheckHealthAsync(contexto);

        Assert.Equal(HealthStatus.Unhealthy, resultado.Status);
    }
}
