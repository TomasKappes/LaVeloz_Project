using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReaperturaCaja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_reapertura",
                table: "caja",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "usuario_reapertura_id",
                table: "caja",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_caja_usuario_reapertura_id",
                table: "caja",
                column: "usuario_reapertura_id");

            migrationBuilder.AddForeignKey(
                name: "fk_caja_usuarios_usuario_reapertura_id",
                table: "caja",
                column: "usuario_reapertura_id",
                principalTable: "usuario",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_caja_usuarios_usuario_reapertura_id",
                table: "caja");

            migrationBuilder.DropIndex(
                name: "ix_caja_usuario_reapertura_id",
                table: "caja");

            migrationBuilder.DropColumn(
                name: "fecha_reapertura",
                table: "caja");

            migrationBuilder.DropColumn(
                name: "usuario_reapertura_id",
                table: "caja");
        }
    }
}
