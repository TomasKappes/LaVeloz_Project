using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixCajaFechaOperativa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_caja_fecha",
                table: "caja");

            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_operativa",
                table: "caja",
                type: "date",
                nullable: true);

            // Backfill con la fecha operativa Argentina. Si habia cajas
            // historicas duplicadas en el mismo dia local (creadas bajo la
            // regla anterior en UTC), se reubican en el siguiente dia libre
            // para poder aplicar la unicidad sin borrar informacion.
            migrationBuilder.Sql(
                """
                DO $$
                DECLARE
                    registro RECORD;
                    candidata date;
                BEGIN
                    FOR registro IN
                        SELECT
                            id,
                            (fecha AT TIME ZONE 'America/Argentina/Buenos_Aires')::date AS dia
                        FROM caja
                        ORDER BY fecha, id
                    LOOP
                        candidata := registro.dia;
                        WHILE EXISTS (
                            SELECT 1 FROM caja
                            WHERE id <> registro.id AND fecha_operativa = candidata
                        ) LOOP
                            candidata := candidata + 1;
                        END LOOP;

                        UPDATE caja
                        SET fecha_operativa = candidata
                        WHERE id = registro.id;
                    END LOOP;
                END $$;
                """);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "fecha_operativa",
                table: "caja",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_caja_fecha_operativa",
                table: "caja",
                column: "fecha_operativa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_caja_una_abierta",
                table: "caja",
                column: "estado",
                unique: true,
                filter: "\"estado\" = 'Abierta'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_caja_fecha_operativa",
                table: "caja");

            migrationBuilder.DropIndex(
                name: "ix_caja_una_abierta",
                table: "caja");

            migrationBuilder.DropColumn(
                name: "fecha_operativa",
                table: "caja");

            migrationBuilder.CreateIndex(
                name: "ix_caja_fecha",
                table: "caja",
                column: "fecha",
                unique: true);
        }
    }
}
