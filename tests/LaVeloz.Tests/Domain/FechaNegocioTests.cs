using LaVeloz.Domain.Common;

namespace LaVeloz.Tests.Domain;

public class FechaNegocioTests
{
    [Fact]
    public void Una_operacion_de_las_22_en_Argentina_pertenece_al_dia_anterior_en_utc()
    {
        var utc = new DateTime(2026, 12, 23, 1, 0, 0, DateTimeKind.Utc);

        var fecha = FechaNegocio.FechaOperativa(utc);

        Assert.Equal(new DateOnly(2026, 12, 22), fecha);
        Assert.Equal(22, FechaNegocio.AHoraLocal(utc).Hour);
    }

    [Fact]
    public void Rango_del_dia_argentino_se_convierte_a_utc_correctamente()
    {
        var (desdeUtc, hastaExclusivaUtc) = FechaNegocio.RangoUtc(
            new DateOnly(2026, 12, 22),
            new DateOnly(2026, 12, 22));

        Assert.Equal(new DateTime(2026, 12, 22, 3, 0, 0, DateTimeKind.Utc), desdeUtc);
        Assert.Equal(new DateTime(2026, 12, 23, 3, 0, 0, DateTimeKind.Utc), hastaExclusivaUtc);
    }
}
