using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LaVeloz.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "caja",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    monto_inicial = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    declarado_efectivo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    declarado_tarjeta = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    declarado_transferencia = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    fecha_cierre = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_caja", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    dni = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    telefono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    domicilio = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    localidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cliente", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    marca = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    precio_costo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    precio_venta = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    stock_actual = table.Column<int>(type: "integer", nullable: false),
                    stock_minimo = table.Column<int>(type: "integer", nullable: false),
                    unidad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    disponibilidad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_producto", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre_usuario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    iniciales = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuario", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rodado",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    marca = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    modelo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    numero_cuadro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rodado", x => x.id);
                    table.ForeignKey(
                        name: "fk_rodado_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimiento_caja",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    caja_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_hora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    concepto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    origen_referencia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    medio_pago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    origen_tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    importe = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimiento_caja", x => x.id);
                    table.ForeignKey(
                        name: "fk_movimiento_caja_caja_caja_id",
                        column: x => x.caja_id,
                        principalTable: "caja",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_movimiento_caja_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimiento_stock",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    origen_referencia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    justificacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    stock_antes = table.Column<int>(type: "integer", nullable: false),
                    stock_despues = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimiento_stock", x => x.id);
                    table.ForeignKey(
                        name: "fk_movimiento_stock_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_movimiento_stock_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: true),
                    vendedor_id = table.Column<int>(type: "integer", nullable: false),
                    medio_pago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    descuento = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    recargo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_venta", x => x.id);
                    table.ForeignKey(
                        name: "fk_venta_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_venta_usuario_vendedor_id",
                        column: x => x.vendedor_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "orden_trabajo",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    rodado_id = table.Column<int>(type: "integer", nullable: false),
                    mecanico_id = table.Column<int>(type: "integer", nullable: false),
                    falla_declarada = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    trabajos_solicitados = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    diagnostico = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_ingreso = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_entrega_estimada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_finalizado = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_entregado = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orden_trabajo", x => x.id);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_rodados_rodado_id",
                        column: x => x.rodado_id,
                        principalTable: "rodado",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_usuarios_mecanico_id",
                        column: x => x.mecanico_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "venta_item",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    venta_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_venta_item", x => x.id);
                    table.ForeignKey(
                        name: "fk_venta_item_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_venta_item_venta_venta_id",
                        column: x => x.venta_id,
                        principalTable: "venta",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orden_trabajo_repuesto",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    orden_trabajo_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orden_trabajo_repuesto", x => x.id);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_repuesto_orden_trabajo_orden_trabajo_id",
                        column: x => x.orden_trabajo_id,
                        principalTable: "orden_trabajo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_repuesto_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "orden_trabajo_tarea",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    orden_trabajo_id = table.Column<int>(type: "integer", nullable: false),
                    tarea = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orden_trabajo_tarea", x => x.id);
                    table.ForeignKey(
                        name: "fk_orden_trabajo_tarea_orden_trabajo_orden_trabajo_id",
                        column: x => x.orden_trabajo_id,
                        principalTable: "orden_trabajo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presupuesto",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    orden_trabajo_id = table.Column<int>(type: "integer", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    total_repuestos = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total_mano_obra = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    justificacion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presupuesto", x => x.id);
                    table.ForeignKey(
                        name: "fk_presupuesto_orden_trabajo_orden_trabajo_id",
                        column: x => x.orden_trabajo_id,
                        principalTable: "orden_trabajo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presupuesto_item",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    presupuesto_id = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: true),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presupuesto_item", x => x.id);
                    table.ForeignKey(
                        name: "fk_presupuesto_item_presupuesto_presupuesto_id",
                        column: x => x.presupuesto_id,
                        principalTable: "presupuesto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_presupuesto_item_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_caja_fecha",
                table: "caja",
                column: "fecha",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cliente_dni",
                table: "cliente",
                column: "dni",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_movimiento_caja_caja_id_fecha_hora",
                table: "movimiento_caja",
                columns: new[] { "caja_id", "fecha_hora" });

            migrationBuilder.CreateIndex(
                name: "ix_movimiento_caja_usuario_id",
                table: "movimiento_caja",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_movimiento_stock_producto_id_fecha",
                table: "movimiento_stock",
                columns: new[] { "producto_id", "fecha" });

            migrationBuilder.CreateIndex(
                name: "ix_movimiento_stock_usuario_id",
                table: "movimiento_stock",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_cliente_id",
                table: "orden_trabajo",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_codigo",
                table: "orden_trabajo",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_estado",
                table: "orden_trabajo",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_mecanico_id",
                table: "orden_trabajo",
                column: "mecanico_id");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_rodado_id",
                table: "orden_trabajo",
                column: "rodado_id");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_repuesto_orden_trabajo_id_producto_id",
                table: "orden_trabajo_repuesto",
                columns: new[] { "orden_trabajo_id", "producto_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_repuesto_producto_id",
                table: "orden_trabajo_repuesto",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_orden_trabajo_tarea_orden_trabajo_id",
                table: "orden_trabajo_tarea",
                column: "orden_trabajo_id");

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_orden_trabajo_id_version",
                table: "presupuesto",
                columns: new[] { "orden_trabajo_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_item_presupuesto_id",
                table: "presupuesto_item",
                column: "presupuesto_id");

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_item_producto_id",
                table: "presupuesto_item",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_producto_categoria",
                table: "producto",
                column: "categoria");

            migrationBuilder.CreateIndex(
                name: "ix_producto_codigo",
                table: "producto",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_rodado_cliente_id_numero_cuadro",
                table: "rodado",
                columns: new[] { "cliente_id", "numero_cuadro" },
                unique: true,
                filter: "\"numero_cuadro\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_nombre_usuario",
                table: "usuario",
                column: "nombre_usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_venta_cliente_id",
                table: "venta",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_venta_codigo",
                table: "venta",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_venta_fecha",
                table: "venta",
                column: "fecha");

            migrationBuilder.CreateIndex(
                name: "ix_venta_vendedor_id",
                table: "venta",
                column: "vendedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_venta_item_producto_id",
                table: "venta_item",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_venta_item_venta_id",
                table: "venta_item",
                column: "venta_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "movimiento_caja");

            migrationBuilder.DropTable(
                name: "movimiento_stock");

            migrationBuilder.DropTable(
                name: "orden_trabajo_repuesto");

            migrationBuilder.DropTable(
                name: "orden_trabajo_tarea");

            migrationBuilder.DropTable(
                name: "presupuesto_item");

            migrationBuilder.DropTable(
                name: "venta_item");

            migrationBuilder.DropTable(
                name: "caja");

            migrationBuilder.DropTable(
                name: "presupuesto");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "orden_trabajo");

            migrationBuilder.DropTable(
                name: "rodado");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "cliente");
        }
    }
}
