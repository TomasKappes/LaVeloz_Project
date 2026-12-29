using LaVeloz.Domain.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Persistence.Seed;

/// <summary>
/// Carga inicial de datos del MVP. Es idempotente: si ya existen usuarios,
/// no vuelve a insertar nada. Los datos son un subconjunto de docs/07;
/// las entidades diferidas a v2.0 (compras, reservas, devoluciones, cuentas
/// corrientes) no se siembran porque todavia no existen en el modelo.
/// </summary>
public static class DbSeeder
{
    public const string DemoPassword = "LaVeloz2026!";

    public static async Task SeedAsync(
        IDbContextFactory<AppDbContext> dbFactory,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Usuarios.AnyAsync(cancellationToken))
        {
            return;
        }

        // Todo el seed corre en una transaccion: si falla a mitad de camino
        // no quedan datos parciales que impidan reintentar en el proximo arranque.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var hasher = new PasswordHasher<Usuario>();

        var jp = NuevoUsuario("jp", "Juan Perez", "JP", RolUsuario.Mecanico, hasher);
        var lgomez = NuevoUsuario("lgomez", "Lucia Gomez", "LG", RolUsuario.Vendedor, hasher);
        var mr = NuevoUsuario("mr", "Martin Ruiz", "MR", RolUsuario.Compras, hasher);
        var admin = NuevoUsuario("admin", "Administrador", "AD", RolUsuario.Dueno, hasher);

        db.Usuarios.AddRange(jp, lgomez, mr, admin);
        await db.SaveChangesAsync(cancellationToken);

        var ana = new Cliente
        {
            Nombre = "Rodriguez, Ana",
            Dni = "32456789",
            Telefono = "3493 41-2345",
            Email = "ana.rodriguez@mail.com"
        };
        var pablo = new Cliente
        {
            Nombre = "Gomez, Pablo",
            Dni = "30221554",
            Telefono = "3493 43 9087"
        };
        var marcela = new Cliente
        {
            Nombre = "Sosa, Marcela",
            Dni = "28114902",
            Telefono = "3493 40 5521"
        };
        var lucas = new Cliente
        {
            Nombre = "Ferrero, Lucas",
            Dni = "35908211",
            Telefono = "3493 50 1188",
            Email = "lferrero@mail.com",
            Domicilio = "Av. Belgrano 845",
            Localidad = "Sunchales"
        };

        db.Clientes.AddRange(ana, pablo, marcela, lucas);
        await db.SaveChangesAsync(cancellationToken);

        var rodadoAnaVenzo = new Rodado
        {
            ClienteId = ana.Id,
            Marca = "Venzo",
            Modelo = "Raptor R29",
            Color = "Negro mate",
            NumeroCuadro = "VZ29-77812"
        };
        var rodadoAnaTopmega = new Rodado
        {
            ClienteId = ana.Id,
            Marca = "Topmega",
            Modelo = "Sunshine R26",
            Color = "Blanca"
        };
        var rodadoAnaRaleigh = new Rodado
        {
            ClienteId = ana.Id,
            Marca = "Raleigh",
            Modelo = "Mojave 2.0 R27.5",
            Tipo = "MTB",
            Color = "Azul",
            NumeroCuadro = "RL-5520931",
            Observaciones = "Bicicleta del hijo"
        };
        var rodadoPablo = new Rodado
        {
            ClienteId = pablo.Id,
            Marca = "Olmo",
            Modelo = "Safari R26"
        };
        var rodadoMarcela = new Rodado
        {
            ClienteId = marcela.Id,
            Marca = "Topmega",
            Modelo = "R26"
        };

        db.Rodados.AddRange(rodadoAnaVenzo, rodadoAnaTopmega, rodadoAnaRaleigh, rodadoPablo, rodadoMarcela);
        await db.SaveChangesAsync(cancellationToken);

        var cadena = new Producto
        {
            Codigo = "R-1544",
            Descripcion = "Cadena Shimano HG40 8v",
            Categoria = "Repuestos > Transmision",
            Marca = "Shimano",
            PrecioCosto = 11200,
            PrecioVenta = 18500,
            StockActual = 20,
            StockMinimo = 6,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        };
        var camara29 = new Producto
        {
            Codigo = "R-1530",
            Descripcion = "Camara 29x2.10",
            Categoria = "Repuestos > Camaras",
            Marca = "Kenda",
            PrecioCosto = 4900,
            PrecioVenta = 8200,
            StockActual = 2,
            StockMinimo = 10,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        };
        var pastillasVBrake = new Producto
        {
            Codigo = "R-0412",
            Descripcion = "Pastillas V-brake",
            Categoria = "Repuestos > Frenos",
            PrecioCosto = 3600,
            PrecioVenta = 6200,
            StockActual = 4,
            StockMinimo = 12,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        };
        var cubierta26 = new Producto
        {
            Codigo = "R-0990",
            Descripcion = "Cubierta 26x2.10",
            Categoria = "Repuestos > Cubiertas",
            PrecioCosto = 14900,
            PrecioVenta = 24500,
            StockActual = 5,
            StockMinimo = 6,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        };
        var inflador = new Producto
        {
            Codigo = "A-0221",
            Descripcion = "Inflador de mano",
            Categoria = "Accesorios",
            PrecioCosto = 6500,
            PrecioVenta = 11500,
            StockActual = 6,
            StockMinimo = 6,
            Disponibilidad = DisponibilidadProducto.Venta
        };
        var casco = new Producto
        {
            Codigo = "A-1102",
            Descripcion = "Casco Fox Mainframe M",
            Categoria = "Accesorios",
            Marca = "Fox",
            PrecioCosto = 52000,
            PrecioVenta = 89000,
            StockActual = 4,
            StockMinimo = 0,
            Disponibilidad = DisponibilidadProducto.Venta
        };
        var pastillasDisco = new Producto
        {
            Codigo = "R-1021",
            Descripcion = "Pastillas freno disco Shimano",
            Categoria = "Repuestos > Frenos",
            Marca = "Shimano",
            PrecioCosto = 9500,
            PrecioVenta = 16500,
            StockActual = 14,
            StockMinimo = 0,
            Disponibilidad = DisponibilidadProducto.VentaYTaller
        };
        var venzoLoki = new Producto
        {
            Codigo = "B-0311",
            Descripcion = "Venzo Loki R29 M",
            Categoria = "Bicicletas",
            Marca = "Venzo",
            PrecioCosto = 360000,
            PrecioVenta = 520000,
            StockActual = 3,
            StockMinimo = 0,
            Disponibilidad = DisponibilidadProducto.Venta
        };

        db.Productos.AddRange(cadena, camara29, pastillasVBrake, cubierta26, inflador, casco, pastillasDisco, venzoLoki);
        await db.SaveChangesAsync(cancellationToken);

        db.MovimientosStock.AddRange(
            MovimientoInicial(cadena, mr.Id),
            MovimientoInicial(camara29, mr.Id),
            MovimientoInicial(pastillasVBrake, mr.Id),
            MovimientoInicial(cubierta26, mr.Id),
            MovimientoInicial(inflador, mr.Id),
            MovimientoInicial(casco, mr.Id),
            MovimientoInicial(pastillasDisco, mr.Id),
            MovimientoInicial(venzoLoki, mr.Id));
        await db.SaveChangesAsync(cancellationToken);

        var ot142 = new OrdenTrabajo
        {
            Codigo = "OT-0142",
            ClienteId = ana.Id,
            RodadoId = rodadoAnaVenzo.Id,
            FallaDeclarada = "Frenos traseros no responden, cambios duros",
            FechaIngreso = Utc(2026, 11, 9, 9, 0),
            FechaEntregaEstimada = Utc(2026, 11, 11, 18, 0)
        };
        ot142.EnviarPresupuesto();
        ot142.AprobarPresupuesto();
        ot142.Tareas.Add(TareaHecha("Ajuste/purgado frenos"));
        ot142.Tareas.Add(TareaHecha("Calibracion cambios"));
        ot142.Tareas.Add(TareaEnCurso("Centrado rueda trasera"));
        ot142.Tareas.Add(new OrdenTrabajoTarea { Tarea = "Lubricacion" });

        var ot143 = new OrdenTrabajo
        {
            Codigo = "OT-0143",
            ClienteId = pablo.Id,
            RodadoId = rodadoPablo.Id,
            FallaDeclarada = "Transmision gastada",
            FechaIngreso = Utc(2026, 11, 10, 10, 0),
            FechaEntregaEstimada = Utc(2026, 11, 13, 18, 0)
        };
        ot143.RegistrarDiagnostico("Transmision gastada");

        var presupuestoOt143 = new Presupuesto
        {
            Version = 2,
            Justificacion = "Se detecto aire en el circuito del freno trasero",
            FechaCreacion = Utc(2026, 11, 11, 9, 0)
        };
        presupuestoOt143.Items.Add(ItemPresupuesto(TipoItemPresupuesto.Repuesto, "Cadena HG40 8v", 18500, cadena.Id));
        presupuestoOt143.Items.Add(ItemPresupuesto(TipoItemPresupuesto.Repuesto, "Pinon 8v", 32000));
        presupuestoOt143.Items.Add(ItemPresupuesto(TipoItemPresupuesto.ManoObra, "Service/transmision", 28000));
        presupuestoOt143.Items.Add(ItemPresupuesto(TipoItemPresupuesto.ManoObra, "Purgado freno", 15000));
        // Linea de cierre para reproducir el total de repuestos del prototipo ($75.400).
        presupuestoOt143.Items.Add(ItemPresupuesto(TipoItemPresupuesto.Repuesto, "Repuestos varios", 24900));
        presupuestoOt143.RecalcularTotales();
        ot143.Presupuestos.Add(presupuestoOt143);
        ot143.EnviarPresupuesto();

        var ot144 = new OrdenTrabajo
        {
            Codigo = "OT-0144",
            ClienteId = marcela.Id,
            RodadoId = rodadoMarcela.Id,
            FallaDeclarada = "Revision general",
            FechaIngreso = Utc(2026, 11, 11, 9, 30),
            FechaEntregaEstimada = Utc(2026, 11, 13, 18, 0)
        };

        db.OrdenesTrabajo.AddRange(ot142, ot143, ot144);
        await db.SaveChangesAsync(cancellationToken);

        var fechaCaja = Utc(2026, 11, 11, 8, 30);
        var caja = new Caja
        {
            Fecha = fechaCaja,
            FechaOperativa = FechaNegocio.FechaOperativa(fechaCaja),
            MontoInicial = 50000
        };
        caja.Movimientos.Add(new MovimientoCaja
        {
            FechaHora = Utc(2026, 11, 11, 10, 15),
            Concepto = "Venta V-2281",
            OrigenReferencia = "V-2281",
            MedioPago = MedioPago.Tarjeta,
            Tipo = TipoMovimientoCaja.Ingreso,
            OrigenTipo = OrigenMovimientoCaja.VentaMostrador,
            Importe = 189000,
            UsuarioId = lgomez.Id
        });
        caja.Movimientos.Add(new MovimientoCaja
        {
            FechaHora = Utc(2026, 11, 11, 11, 20),
            Concepto = "Cobro OT-0139",
            OrigenReferencia = "OT-0139",
            MedioPago = MedioPago.Transferencia,
            Tipo = TipoMovimientoCaja.Ingreso,
            OrigenTipo = OrigenMovimientoCaja.CobroTaller,
            Importe = 64500,
            UsuarioId = lgomez.Id
        });
        caja.Movimientos.Add(new MovimientoCaja
        {
            FechaHora = Utc(2026, 11, 11, 12, 5),
            Concepto = "Pago flete proveedor",
            MedioPago = MedioPago.Efectivo,
            Tipo = TipoMovimientoCaja.Egreso,
            OrigenTipo = OrigenMovimientoCaja.Gasto,
            Importe = 18000,
            UsuarioId = admin.Id
        });

        db.Cajas.Add(caja);
        await db.SaveChangesAsync(cancellationToken);
        await ContadorCodigoStore.SincronizarAsync(db, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static Usuario NuevoUsuario(
        string nombreUsuario,
        string nombre,
        string iniciales,
        RolUsuario rol,
        PasswordHasher<Usuario> hasher)
    {
        var usuario = new Usuario
        {
            NombreUsuario = nombreUsuario,
            Nombre = nombre,
            Iniciales = iniciales,
            Rol = rol
        };

        usuario.PasswordHash = hasher.HashPassword(usuario, DemoPassword);
        return usuario;
    }

    private static MovimientoStock MovimientoInicial(Producto producto, int usuarioId)
    {
        return new MovimientoStock
        {
            ProductoId = producto.Id,
            Tipo = TipoMovimientoStock.Ajuste,
            Motivo = MotivoAjuste.Balance,
            Justificacion = "Carga inicial de stock",
            Cantidad = producto.StockActual,
            StockAntes = 0,
            StockDespues = producto.StockActual,
            UsuarioId = usuarioId,
            Fecha = Utc(2026, 11, 10, 8, 0)
        };
    }

    private static PresupuestoItem ItemPresupuesto(
        TipoItemPresupuesto tipo,
        string descripcion,
        decimal precioUnitario,
        int? productoId = null)
    {
        var item = new PresupuestoItem
        {
            Tipo = tipo,
            Descripcion = descripcion,
            Cantidad = 1,
            PrecioUnitario = precioUnitario,
            ProductoId = productoId
        };
        item.RecalcularSubtotal();
        return item;
    }

    private static OrdenTrabajoTarea TareaHecha(string tarea)
    {
        var tareaEntidad = new OrdenTrabajoTarea { Tarea = tarea };
        tareaEntidad.MarcarHecha();
        return tareaEntidad;
    }

    private static OrdenTrabajoTarea TareaEnCurso(string tarea)
    {
        var tareaEntidad = new OrdenTrabajoTarea { Tarea = tarea };
        tareaEntidad.Iniciar();
        return tareaEntidad;
    }

    private static DateTime Utc(int year, int month, int day, int hour = 0, int minute = 0)
    {
        return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
    }
}
