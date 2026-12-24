using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LaVeloz.Infrastructure.Persistence;

public static class ContadorCodigoStore
{
    public const string Venta = "venta";
    public const string OrdenTrabajo = "orden_trabajo";

    public static async Task<int> SiguienteAsync(
        AppDbContext db,
        string nombre,
        CancellationToken cancellationToken = default)
    {
        var conexion = db.Database.GetDbConnection();
        if (conexion.State != ConnectionState.Open)
        {
            await conexion.OpenAsync(cancellationToken);
        }

        await using var comando = conexion.CreateCommand();
        comando.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
        comando.CommandText =
            "UPDATE contador_codigo SET ultimo = ultimo + 1 WHERE nombre = @nombre RETURNING ultimo";

        var parametro = comando.CreateParameter();
        parametro.ParameterName = "@nombre";
        parametro.Value = nombre;
        comando.Parameters.Add(parametro);

        var resultado = await comando.ExecuteScalarAsync(cancellationToken);
        if (resultado is null or DBNull)
        {
            throw new InvalidOperationException($"No existe el contador de codigos '{nombre}'.");
        }

        return Convert.ToInt32(resultado);
    }

    public static Task SincronizarAsync(
        AppDbContext db,
        CancellationToken cancellationToken = default)
    {
        return db.Database.ExecuteSqlRawAsync(
            """
            UPDATE contador_codigo
            SET ultimo = GREATEST(
                ultimo,
                COALESCE((
                    SELECT MAX(substring(codigo from 3)::int)
                    FROM venta
                    WHERE UPPER(codigo) ~ '^V-[0-9]+$'
                ), 0)
            )
            WHERE nombre = 'venta';

            UPDATE contador_codigo
            SET ultimo = GREATEST(
                ultimo,
                COALESCE((
                    SELECT MAX(substring(codigo from 4)::int)
                    FROM orden_trabajo
                    WHERE UPPER(codigo) ~ '^OT-[0-9]+$'
                ), 0)
            )
            WHERE nombre = 'orden_trabajo';
            """,
            cancellationToken);
    }
}
