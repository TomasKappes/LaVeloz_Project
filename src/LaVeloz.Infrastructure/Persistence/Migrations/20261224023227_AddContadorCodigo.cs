using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContadorCodigo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "contador_codigo",
                columns: table => new
                {
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ultimo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contador_codigo", x => x.nombre);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO contador_codigo (nombre, ultimo)
                VALUES
                    ('venta', COALESCE((SELECT MAX(substring(codigo from 3)::int) FROM venta WHERE UPPER(codigo) ~ '^V-[0-9]+$'), 0)),
                    ('orden_trabajo', COALESCE((SELECT MAX(substring(codigo from 4)::int) FROM orden_trabajo WHERE UPPER(codigo) ~ '^OT-[0-9]+$'), 0));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contador_codigo");
        }
    }
}
