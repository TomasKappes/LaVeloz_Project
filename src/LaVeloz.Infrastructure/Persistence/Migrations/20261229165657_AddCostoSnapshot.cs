using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCostoSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "precio_costo_unitario",
                table: "venta_item",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "precio_costo_unitario",
                table: "orden_trabajo_repuesto",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Backfill del costo historico: para filas previas al snapshot se
            // usa el costo actual del producto como mejor aproximacion disponible.
            migrationBuilder.Sql(
                """
                UPDATE venta_item AS vi
                SET precio_costo_unitario = p.precio_costo
                FROM producto AS p
                WHERE p.id = vi.producto_id;

                UPDATE orden_trabajo_repuesto AS otr
                SET precio_costo_unitario = p.precio_costo
                FROM producto AS p
                WHERE p.id = otr.producto_id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "precio_costo_unitario",
                table: "venta_item");

            migrationBuilder.DropColumn(
                name: "precio_costo_unitario",
                table: "orden_trabajo_repuesto");
        }
    }
}
