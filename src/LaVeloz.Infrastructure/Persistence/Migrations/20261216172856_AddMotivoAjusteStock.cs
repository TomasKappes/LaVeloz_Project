using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMotivoAjusteStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "motivo",
                table: "movimiento_stock",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE movimiento_stock SET motivo = 'Balance' WHERE tipo = 'Ajuste' AND motivo IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "motivo",
                table: "movimiento_stock");
        }
    }
}
