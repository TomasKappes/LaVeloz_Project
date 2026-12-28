using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NormalizarDniYCodigos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Normaliza datos existentes antes de que los servicios empiecen a
            // comparar siempre en formato canonico. Si hay duplicados semanticos
            // la migracion falla con un mensaje claro para resolverlos a mano.
            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM (
                            SELECT regexp_replace(dni, '[^0-9]', '', 'g') AS normalizado
                            FROM cliente
                            WHERE dni IS NOT NULL
                        ) t
                        WHERE normalizado <> ''
                        GROUP BY normalizado
                        HAVING COUNT(*) > 1
                    ) THEN
                        RAISE EXCEPTION 'No se puede normalizar DNI: existen clientes con el mismo DNI al quitar puntos o espacios.';
                    END IF;

                    IF EXISTS (
                        SELECT 1
                        FROM (
                            SELECT UPPER(BTRIM(codigo)) AS normalizado
                            FROM producto
                        ) t
                        GROUP BY normalizado
                        HAVING COUNT(*) > 1
                    ) THEN
                        RAISE EXCEPTION 'No se puede normalizar codigos de producto: existen codigos duplicados al ignorar mayusculas o espacios.';
                    END IF;
                END $$;

                UPDATE cliente
                SET dni = NULLIF(regexp_replace(dni, '[^0-9]', '', 'g'), '')
                WHERE dni IS NOT NULL;

                UPDATE producto
                SET codigo = UPPER(BTRIM(codigo));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
