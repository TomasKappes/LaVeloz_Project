# 08 - Bitacora de Implementacion por Sprint

> Registro cronologico de lo construido en cada sprint. Complementa los documentos `00` a `07` (linea base de requisitos y diseno) con lo efectivamente implementado, verificado y pendiente.
> **Ultima actualizacion:** 2026-12-29 (Sprint 18: seed completo, panel PDF con 3 tortas y desglose por medio de pago).
> Estados de HU usados: `Implementada (MVP)`, `Parcial`, `Pendiente Sprint N`, `Diferida v2.0`, `Fuera de v1.0`.

---

## Sprint 0 - Base de Arquitectura e Infraestructura

**Fechas:** 2026-12-14 | **Estado:** Cerrado
**Objetivo:** solucion en 4 capas, PostgreSQL local en Docker, healthcheck real y configuracion inicial de Blazor/MudBlazor.

### Commits
- `82b0c06` - `feat: estructura base de la solucion en 4 capas`
- `e614e6a` - `feat: infraestructura base con PostgreSQL, healthcheck y MudBlazor`

### HUs y alcance
| HU / Requerimiento | Estado | Detalle |
|---|---|---|
| Soporte de plataforma (RNF4/RNF9) | Base | Solucion `.NET 10` con 4 proyectos, PostgreSQL 17 en Docker y healthcheck de dependencia. Sin funcionalidad de negocio aun. |

### Cambios por capa
- **Domain / Application:** proyectos creados vacios, con direccion de referencias `Application -> Domain`, `Infrastructure -> Application + Domain`, `Web -> Application + Infrastructure`.
- **Infrastructure:** `AppDbContext` vacio, extension `AddInfrastructure`, `AddDbContextFactory`, `UseNpgsql` + `UseSnakeCaseNamingConvention`, healthcheck `AddNpgSql`.
- **Web:** `Program.cs` con lectura de cadena de conexion, cultura `es-AR`, `AddInteractiveServerComponents`, `AddMudServices`, mapeo `/health`; providers de MudBlazor en layout; `docker-compose.yml` solo con servicio `db`; `.env`/`.env.example`; `.gitignore`; tool manifest local con `dotnet-ef`.
- **Base de datos:** sin tablas.

### Decisiones nuevas
- ADR-001 a ADR-006 (ver `09-decisiones-arquitectura.md`).

### Verificacion
- `dotnet build` sin errores ni advertencias.
- PostgreSQL 17.12 en Docker `healthy`; `/health` respondio `200 Healthy` con BD arriba y `503 Unhealthy` con BD detenida.
- Assets CSS/JS de MudBlazor servidos con HTTP 200.

### Pendientes
- Entidades de dominio, migraciones, seed, autenticacion y pantallas funcionales.

---

## Sprint 1 - Modelo de Datos MVP, Migracion y Seed

**Fechas:** 2026-12-14 | **Estado:** Cerrado
**Objetivo:** persistir el modelo de datos del MVP en PostgreSQL y dejar datos iniciales de demostracion.

### Commits
- `2a71e9f` - `feat(domain): entidades y enums del MVP`
- `303d7cf` - `feat(infra): persistencia EF Core y migracion inicial del MVP`
- `2336a15` - `feat(infra): seed MVP idempotente`

### HUs y alcance
| HU / Requerimiento | Estado | Detalle |
|---|---|---|
| Base para HU2.1-HU2.4, HU1.1-HU1.4, HU6.1, HU6.6, HU6.7 y Venta simple | Base de datos | Entidades, tablas y seed creados. Ninguna HU de estas tiene todavia servicios ni pantallas funcionales. |

### Cambios por capa
- **Domain:** 11 enums y 14 entidades (`Usuario`, `Cliente`, `Rodado`, `Producto`, `MovimientoStock`, `OrdenTrabajo`, `Presupuesto`, `PresupuestoItem`, `OrdenTrabajoRepuesto`, `OrdenTrabajoTarea`, `Caja`, `MovimientoCaja`, `Venta`, `VentaItem`). Maquina de estados en `OrdenTrabajo`, recalculo de totales en `Presupuesto`/`Venta`, cierre de caja en `Caja`. No se modelaron proveedores, compras, reservas, devoluciones ni cuentas corrientes.
- **Application:** sin codigo aun.
- **Infrastructure:** `AppDbContext` con 14 `DbSet`, convenciones de precision/strings/enums, 14 configuraciones Fluent API con indices unicos y FKs `Restrict`/`Cascade`; `AppDbContextFactory` para `dotnet ef`; migracion `InitialCreate`; `DbSeeder` transaccional e idempotente con `PasswordHasher<Usuario>`.
- **Web:** `Program.cs` ejecuta el seed al iniciar con try/catch (si la BD no responde, registra advertencia y la app arranca); `Microsoft.EntityFrameworkCore.Design` en `Web` con `PrivateAssets=all` para `dotnet ef`.
- **Base de datos:** migracion `InitialCreate` aplicada (14 tablas + `__EFMigrationsHistory`).

### Decisiones nuevas
- ADR-007, ADR-008, ADR-009 y ADR-012 (ver `09-decisiones-arquitectura.md`).

### Verificacion
- `dotnet build` sin errores ni advertencias.
- Tablas, indices unicos y filtro de `rodado(cliente_id, numero_cuadro)` verificados en PostgreSQL.
- Seed: 4 usuarios, 4 clientes, 5 rodados, 8 productos, 8 movimientos de stock inicial, 3 OT (`OT-0142` EnReparacion con tareas, `OT-0143` PorAprobar con presupuesto v2 total `$118.400`, `OT-0144` EnDiagnostico), 1 caja abierta con 3 movimientos.
- Segundo arranque no duplico datos; hashes de contrasena de 84 caracteres (no texto plano); seed no tumba la app con PostgreSQL apagado; `/health` sigue respondiendo 200/503.

### Pendientes
- Servicios, repositorios y pantallas; autenticacion; HU2.2 automatica; demas modulos del MVP.
- Nota de seed: productos sin precio en `docs/07` quedaron con `precio_venta = 0`; no se sembraron ventas; `OT-0142` tiene tareas pero no repuestos asignados.

---

## Sprint 2 - Autenticacion/RBAC, Clientes y Bicicletas

**Fechas:** 2026-12-14 | **Estado:** Cerrado
**Objetivo:** login por rol, layout base y CRUD de Clientes/Rodados segun `docs/00` y `docs/04`.

### Commits
- `ee8833c` - `feat(auth): login con cookie, acceso demo y shell por rol`
- `b4d0813` - `feat(clientes): servicios de aplicacion y repositorios`
- `78fba53` - `feat(web): pantallas de clientes y bicicletas con RBAC`

### HUs y funcionalidades entregadas
| HU / Requerimiento | Estado | Funcionalidad implementada | Pantallas / rutas |
|---|---|---|---|
| RNF1 - Login y RBAC | Implementada (MVP) | Cookie Authentication + `PasswordHasher`; login usuario/contrasena; accesos demo por rol (solo Development); logout; menu por rol; `AuthorizeRouteView`; redireccion a `/login` y `/acceso-denegado`. | `/login`, `/`, layout principal, `/acceso-denegado` |
| HU4.1 - Clientes | Implementada (MVP) | Listado, busqueda por nombre/DNI/telefono, alta, edicion, validacion de DNI unico y mensajes de validacion. Email/domicilio/localidad opcionales. | `/clientes`, `/clientes/nuevo`, `/clientes/{id}/editar` |
| HU4.2 - Rodados por cliente | Parcial (MVP) | Listado de bicicletas del cliente, alta y edicion (Marca, Modelo, Tipo, Color, N de cuadro, Observaciones), unicidad de N de cuadro por cliente. Vendedor solo consulta; Mecanico y Dueno editan. | `/clientes/{id}/bicicletas` |

### Cambios por capa
- **Domain:** sin cambios (se reutilizaron entidades del Sprint 1).
- **Application:** `Autenticacion/` (`IAutenticacionService`, `UsuarioSesionDto`); `Clientes/` (`ClienteService`, `RodadoService`, DTOs, requests, interfaces de repositorio); `Common/` (`Result`/`Result<T>`, `Validador`).
- **Infrastructure:** `AutenticacionService`; `ClienteRepository` y `RodadoRepository` con `IDbContextFactory`; registro en `AddInfrastructure`.
- **Web:** endpoints `/auth/login`, `/auth/demo`, `/auth/logout` con antiforgery; tema MudBlazor LV; `MainLayout` con sidebar/topbar/usuario/logout; `Login`, `Home`, `AccesoDenegado`; paginas de Clientes y Bicicletas; extensiones de claims; `Formato` inicial; estilos en `wwwroot/app.css`.
- **Base de datos:** sin migraciones nuevas.

### Decisiones nuevas
- ADR-006, ADR-009 y ADR-011 (ver `09-decisiones-arquitectura.md`).

### Verificacion
- `dotnet build` sin errores ni advertencias.
- HTTP/SSR: login `lgomez`/`LaVeloz2026!`, acceso demo por rol, contrasena incorrecta con banner, logout, listado de clientes, pagina de bicicletas, acceso denegado para Compras y bloqueo sin sesion.
- Harness temporal de servicios contra PostgreSQL: 15 checks OK (alta/busqueda/edicion de clientes, DNI duplicado, email vacio, alta/edicion de rodados, cuadro duplicado). Datos de prueba eliminados.
- Validacion manual en navegador confirmada por el desarrollador.

### Pendientes
- Paneles por rol Pag. 2-5 (Home generica por ahora).
- Accion "Usar en nueva OT" en bicicletas (depende de HU1.1, Sprint 4).
- Baja logica/historial de cliente no requeridos en v1.0.
- Correccion aplicada: `[EmailAddress]` no se usa en el request porque rechazaba string vacio; el formato se valida en `ClienteService` solo si viene cargado.

---

## Sprint 3 - Catalogo de Productos, Alertas de Stock y Ajustes Manuales

**Fechas:** 2026-12-16 | **Estado:** Cerrado
**Objetivo:** gestionar catalogo de productos, stock minimo/reposicion y auditoria de inventario (HU2.1, HU2.3, HU2.4).

### Commits
- `22bfb78` - `feat(stock): dominio, migracion y servicios de productos y stock`
- `23b500d` - `feat(web): catalogo de productos`
- `0e9ecdd` - `feat(web): reposicion de stock y auditoria de ajustes`

### HUs y funcionalidades entregadas
| HU | Estado | Funcionalidad implementada | Pantallas / rutas |
|---|---|---|---|
| HU2.1 - Catalogo unificado | Implementada (MVP) | Listado con busqueda/filtro por categoria; alta y edicion con codigo unico, descripcion, categoria, marca opcional, precios, stock minimo, unidad y disponibilidad. El alta con stock inicial genera `MovimientoStock` de `Ajuste`/`Balance`. En edicion el stock no es editable. | `/stock/catalogo`, `/stock/catalogo/nuevo`, `/stock/catalogo/{id}/editar` |
| HU2.3 - Alertas y stock minimo | Implementada (MVP) | Informe de productos con `StockActual <= StockMinimo`; filtros; banner de criticidad; niveles Agotado/Critico/En el limite; configuracion de stock minimo sin generar movimiento. Sin boton de OC (v2.0). | `/stock/reposicion` |
| HU2.4 - Auditoria y ajustes manuales | Implementada (MVP) | Ajuste por conteo fisico con motivo (`Rotura`/`Perdida`/`Balance`) y justificacion obligatoria; boton deshabilitado sin justificacion; actualizacion de stock + `MovimientoStock` en una transaccion; historial con filtros y "Ver detalle". Solo Dueno. | `/stock/auditoria` |
| HU2.2 - Descuento automatico | Pendiente Sprint 4 | Entidad `MovimientoStock` y tipos listos; sin ventas ni OT que descuenten aun. La pantalla Pag. 10 se difirio a Sprint 4. | - |

### Cambios por capa
- **Domain:** enum `MotivoAjuste`; propiedad `MovimientoStock.Motivo` nullable.
- **Application:** carpeta `Stock/` con `ProductoService`, `StockService`, DTOs/requests, `NivelStock`, `IInventarioRepository`.
- **Infrastructure:** `AppDbContext` convierte enums nullable a string; migracion `AddMotivoAjusteStock` (columna `motivo` + backfill `Balance` para ajustes existentes); `InventarioRepository` con operaciones atomicas de alta con movimiento inicial y ajuste; seed actualizado con motivo `Balance` en cargas iniciales.
- **Web:** paginas `Catalogo`, `ProductoForm`, `ProductoNuevo`, `ProductoEditar`, `Reposicion`, `Auditoria`; helpers en `Formato`; `ClaimsPrincipalExtensions.ObtenerUsuarioId`; navegacion por rol en `MainLayout`; accesos en `Home`; badges CSS.
- **Base de datos:** migracion `AddMotivoAjusteStock` aplicada; 8 movimientos iniciales completados con `motivo = Balance`.

### Decisiones nuevas
- ADR-010, ADR-011 (actualizada) y ADR-012 (ver `09-decisiones-arquitectura.md`).
- Decisiones de alcance: Pag. 10 `/stock/movimientos` diferida a Sprint 4; `Marca` opcional; `StockActual` bloqueado en edicion; accion "Generar orden de compra con criticos" diferida a v2.0.

### Verificacion
- `dotnet build` sin errores ni advertencias.
- Migracion aplicada y backfill verificado en PostgreSQL.
- Harness temporal de servicios: 20/20 checks OK (alta con movimiento inicial, codigo duplicado, precios negativos, stock 0 sin movimiento, niveles de reposicion, edicion sin tocar stock, configurar minimo, ajuste sin diferencia/sin justificacion/negativo, ajuste atomico con trazabilidad y filtro por fecha). Datos de prueba eliminados; BD quedo con 8 productos y 8 movimientos.
- HTTP/SSR por rol: Compras accede a catalogo y reposicion pero es rechazado en auditoria; Dueno accede a las tres pantallas; Vendedor y Mecanico son rechazados en stock; sin errores en logs.
- Validacion manual en navegador confirmada por el desarrollador ("funciona perfecto").

### Pendientes
- HU2.2 automatica y pantalla Pag. 10 en Sprint 4.
- Accion de generar orden de compra con criticos: v2.0 (requiere Compras/Proveedores).
- Proyecto de tests automatizados aun no creado (la verificacion fue con harness temporal + HTTP/SSR + navegador).

---

## Sprint 4 - Taller: Ingreso, Presupuestos, Repuestos, Entregas y Descuento de Stock

**Fechas:** 2026-12-16 | **Estado:** Cerrado en codigo y verificacion tecnica; pendiente validacion manual en navegador
**Objetivo:** flujo completo de ordenes de trabajo (HU1.1 a HU1.4) con descuento automatico de stock (HU2.2) y cobro en caja.

### Commits
- `65122bf` - `feat(taller): servicios y repositorio transaccional de taller`
- `61ca17b` - `feat(web): panel, ingreso, presupuesto y seguimiento de taller`
- `4851521` - `feat(web): entregas y liquidacion de taller con navegacion por rol`

### HUs y funcionalidades entregadas
| HU | Estado | Funcionalidad implementada | Pantallas / rutas |
|---|---|---|---|
| HU1.1 - Ingreso de rodado | Implementada (MVP) | Seleccion de cliente/bicicleta/mecanico, falla y trabajos solicitados; codigo unico `OT-XXXX`; fecha estimada automatica (2 dias habiles); estado inicial `EnDiagnostico`. | `/taller`, `/taller/nueva-ot` (Pag. 2 y 6) |
| HU1.2 - Presupuesto | Implementada (MVP) | Presupuesto unico por OT con items Repuesto/Mano de obra/Adicional, subtotales y totales; diagnostico; edicion con justificacion obligatoria; envio a aprobacion; aprobar/rechazar; rechazo vuelve la OT a diagnostico y el presupuesto se reabre al editar. Sin historial de versiones (v1.0). | `/taller/{id}/presupuesto` (Pag. 7) |
| HU1.3 - Repuestos, tareas y estado | Implementada (MVP) | Asignar/quitar repuestos con validacion de stock y disponibilidad; tareas con estado Pendiente/EnCurso/Hecha; avance de la OT; finalizacion permitida con tareas pendientes mostrando aviso. | `/taller/{id}/seguimiento` (Pag. 8) |
| HU1.4 - Entrega y liquidacion | Implementada (MVP) | Listado de OT `Finalizado`; liquidacion con total consolidado (repuestos reales + mano de obra aprobada); medio de pago; requiere caja abierta; crea `MovimientoCaja` Ingreso/CobroTaller y pasa la OT a `Entregado`; garantia 30 dias y aviso WhatsApp simulado. | `/taller/entregas`, `/taller/{id}/entrega` (Pag. 15) |
| HU2.2 - Descuento automatico de stock | Implementada (MVP taller) | Asignar repuesto descuenta `StockActual` y registra `MovimientoStock` `SalidaOt`; quitar repuesto suma stock y registra `Reversa`; operaciones atomicas. La venta de mostrador se integrara en Sprint 5. | `/taller/{id}/seguimiento`, `/stock/movimientos` (Pag. 10) |

### Cambios por capa
- **Domain:** `Presupuesto.Reabrir()` para reutilizar el presupuesto rechazado; sin entidades nuevas.
- **Application:** `Taller/` con DTOs/requests, `ITallerRepository`, `IOrdenTrabajoService`/`OrdenTrabajoService` y `IPresupuestoService`/`PresupuestoService` (codigo de OT, validaciones, calculo de totales, maquina de estados, liquidacion).
- **Infrastructure:** `TallerRepository` con lecturas del agregado OT y operaciones atomicas (crear OT, presupuesto, asignar/quitar repuesto + stock + movimiento, tareas, finalizar, liquidar + caja); registro en DI.
- **Web:** panel `/taller`, nueva OT, presupuesto, seguimiento, entregas, liquidacion y `/stock/movimientos`; navegacion por rol en `MainLayout` y accesos en `Home`; helpers de formato.
- **Base de datos:** sin migraciones nuevas; se reutilizan las 14 tablas del Sprint 1.

### Decisiones nuevas
- ADR-013 (Taller MVP: presupuesto simple, tareas pendientes al finalizar, movimientos y liquidacion en caja abierta).

### Verificacion
- `dotnet build` sin errores ni advertencias.
- Harness temporal de servicios contra PostgreSQL: **46/46 checks OK** (OT y codigo unico, OT invalida, diagnostico, presupuesto sin items/sin justificacion/con justificacion, recalculo, enviar/aprobar/rechazar, reapertura, asignar/quitar repuesto con stock y movimientos, repuesto duplicado/sin stock/en OT finalizada, tareas, finalizacion con pendiente, liquidacion 400+35000=35400 con `MovimientoCaja` Ingreso/CobroTaller, doble liquidacion rechazada, panel). Datos de prueba eliminados.
- HTTP/SSR por rol: Mecanico/Dueno acceden a panel, nueva OT, presupuesto y seguimiento; Vendedor/Dueno acceden a entregas; Compras y Mecanico/Vendedor reciben acceso denegado donde corresponde; `/stock/movimientos` responde para los roles permitidos; sin errores en logs.
- Base quedo sin datos de prueba (`TST-%` = 0; 3 OT y 1 presupuesto del seed).
- **Pendiente:** validacion manual completa en navegador confirmada por el desarrollador.

### Pendientes
- Sprint 5: caja diaria (HU6.1), reportes basicos (HU6.2, HU6.3, HU6.6, HU6.7) y venta simple de mostrador (HU3.1 simplificada) si se habilita.
- Paneles Pag. 3-5 y detalle fino de dashboard de taller.
- Proyecto de tests automatizados (xUnit/NUnit) aun no creado.

### Ajuste posterior al cierre (2026-12-16)
- `a7505e0` - `feat(taller): alta rapida de cliente y bicicleta en nueva OT`.
- En `/taller/nueva-ot` se agregaron paneles inline para **registrar un cliente nuevo** (crea ficha con `ClienteService`, lo selecciona y abre el alta de bicicleta) y **agregar una bicicleta nueva a un cliente existente** (crea rodado con `RodadoService`, lo recarga y lo selecciona). Sin cambios de backend ni migraciones.
- Verificacion: build sin errores ni advertencias; SSR de la pantalla muestra ambos botones y ya no usa el enlace que navegaba a `/clientes/{id}/bicicletas`; validacion manual en navegador pendiente.

### Ajuste posterior al cierre (2026-12-18) â€” presupuesto previo opcional
- `203d677` - `feat(taller): presupuesto previo opcional al crear OT`.
- Se agrego `OrdenTrabajo.RequierePresupuesto` + migracion `AddRequierePresupuestoOrdenTrabajo` (columna `requiere_presupuesto`, default `true` para OT existentes). En Nueva OT hay un checkbox "El cliente solicita presupuesto previo" **desmarcado por defecto**.
- Marcado: flujo actual (`EnDiagnostico` -> presupuesto -> enviar -> aprobar/rechazar -> `EnReparacion`). Desmarcado: la OT se crea directamente en `EnReparacion` (`IniciarReparacionSinPresupuesto`) y el presupuesto pasa a ser una referencia interna opcional, editable en `EnReparacion` sin justificacion obligatoria ni aprobacion.
- Liquidacion: con presupuesto previo usa solo mano de obra `Aprobada`; sin presupuesto previo usa la mano de obra del presupuesto interno aunque quede `Pendiente` (o solo repuestos si no hay presupuesto) y la UI ajusta etiquetas/avisos.
- Verificacion: build sin errores ni advertencias; migracion aplicada; harness temporal con **23/23 checks OK** (ambos flujos, presupuesto opcional, envio/aprobacion/rechazo bloqueados sin presupuesto, liquidaciones 25.400 con presupuesto interno, 200 solo repuestos y 1.200 con presupuesto aprobado); SSR de Nueva OT y pantallas de Taller sin errores en logs. Validacion manual en navegador pendiente.

### Ajuste posterior al cierre (2026-12-18) â€” presupuesto y mano de obra en Seguimiento
- `5a496cc` - `feat(taller): presupuesto y mano de obra dentro de seguimiento`.
- En panel `/taller`, Estado `EnReparacion` muestra solo Seguimiento; se quita el boton Presupuesto para ese estado. `EnDiagnostico`/`PorAprobar` sin cambios.
- En `/taller/{id}/seguimiento` la tarjeta pasa a llamarse **"Realizar presupuesto"** con secciones "Repuestos utilizados" (tabla/alta actual con stock) y "Mano de obra" (descripcion, cantidad, precio unitario, subtotal). Para OT sin presupuesto previo se agrega/quita mano de obra y se guarda al instante en el presupuesto interno opcional sin pisar otros items; para OT con presupuesto aprobado la mano de obra es solo lectura.
- `PresupuestoService`/`TallerRepository` suman `AgregarManoObraAsync` y `QuitarManoObraAsync`; `PresupuestoOt.razor` redirige a Seguimiento si la OT no requiere presupuesto previo y esta en `EnReparacion`. Sin migraciones nuevas.
- Verificacion: build sin errores ni advertencias; harness temporal **24/24 checks OK** (alta/baja de mano de obra, presupuesto interno, preservacion de adicionales, liquidacion 3.400, bloqueo en OT formal); SSR de una OT temporal en `EnReparacion` sin presupuesto previo verifico "Realizar presupuesto", "Repuestos utilizados" y "Agregar mano de obra", y se limpio el dato temporal. Validacion manual en navegador pendiente (incluida redireccion de URL).

---

## Sprint 5 - Caja Diaria, Venta Simple y Reportes Basicos

**Fechas:** 2026-12-18 | **Estado:** Cerrado en codigo y verificacion tecnica; pendiente validacion manual en navegador
**Objetivo:** cerrar la funcionalidad de la v1.0 con control diario de caja, venta simple de mostrador y reportes basicos.

### Commits
- `ef5ab57` - `feat(caja): caja diaria con apertura, movimientos, arqueo y cierre`
- `fe437ca` - `feat(ventas): venta simple de mostrador con stock y caja`
- `fbe33b4` - `feat(reportes): informes de ingresos, egresos, sector y rotacion`

### HUs y funcionalidades entregadas
| HU | Estado | Funcionalidad implementada | Pantallas / rutas |
|---|---|---|---|
| HU6.1 - Caja diaria | Implementada (MVP) | Apertura con monto inicial (una caja abierta/una por fecha), movimientos manuales ingreso/egreso con concepto, medio y origen, filtros, saldos esperados, arqueo por medio con diferencias y cierre con declarados persistidos. Sin export PDF/Excel. | `/caja` (Pag. 11) |
| HU3.1 simplificada - Venta simple | Implementada (MVP) | Venta de mostrador: cliente opcional, productos con stock, agrupacion de lineas repetidas, codigo `V-XXXX`, precio snapshot, descuento de stock (`MovimientoStock` Venta), `MovimientoCaja` Ingreso/VentaMostrador en caja abierta, todo atomico. Sin descuentos/recargos/fiscal. | `/ventas/nueva` (Pag. 12 simplificada) |
| HU6.6 - Reporte de ingresos | Implementada (MVP) | Filtros de fecha y medio de pago; detalle de ingresos con origen, comprobante, concepto, medio, importe y usuario; subtotales por medio y total general. Solo Dueno. | `/informes/ingresos` (Pag. 31) |
| HU6.7 - Reporte de egresos | Implementada (MVP) | Filtros de fecha y categoria/origen; detalle de egresos; subtotales por categoria y total. Solo Dueno. | `/informes/egresos` (Pag. 32) |
| HU6.2 esencial - Rendimiento por sector | Implementada (MVP) | Rango de fechas; total recaudado y desglose en mano de obra taller, repuestos taller y ventas mostrador con porcentajes. Sin graficos. Solo Dueno. | `/informes/por-sector` (Pag. 25) |
| HU6.3 esencial - Rotacion | Implementada (MVP) | Rango de fechas y categoria; ranking de mayor salida (`VentaItem` + `OrdenTrabajoRepuesto`); productos sin movimiento con stock y capital inmovilizado. | `/informes/rotacion` (Pag. 26) |

### Cambios por capa
- **Domain:** sin cambios de entidades ni migraciones nuevas (se reutilizan `Caja`, `MovimientoCaja`, `Venta`, `VentaItem`, `MovimientoStock`, `OrdenTrabajo`, `Presupuesto`).
- **Application:** `Caja/` (`CajaService`, `ICajaRepository`, DTOs/requests), `Ventas/` (`VentaService`, `IVentaRepository`, DTOs/requests) y `Reportes/` (`ReporteService`, `IReporteRepository`, DTOs).
- **Infrastructure:** `CajaRepository`, `VentaRepository` (operacion atomica venta+stock+caja), `ReporteRepository`; registro en DI.
- **Web:** `/caja` (`CajaDiaria.razor`), `/ventas/nueva` (`NuevaVenta.razor`), `/informes/ingresos`, `/informes/egresos`, `/informes/por-sector`, `/informes/rotacion`; enlaces en sidebar/Home; helpers en `Formato`; inputs `date` nativos para evitar warnings del analizador de MudDatePicker.
- **Base de datos:** sin migraciones nuevas; la caja seed del `11/11/2026` sigue abierta y la UI avisa que debe cerrarse antes de abrir la del dia.

### Decisiones nuevas
- ADR-016 (reglas de caja, alcance minimo de venta simple, reportes sin graficos/exportacion y RBAC de informes).

### Verificacion
- `dotnet build` sin errores ni advertencias.
- Harness temporal de Caja contra PostgreSQL: **13/13 checks OK** (rechazo de apertura con caja abierta, egreso/ingresos con saldos por medio, validaciones de importe/concepto, cierre con arqueo, bloqueo post-cierre, doble cierre rechazado).
- Harness temporal de Venta simple: **12/12 checks OK** (codigo V-, total, descuento de stock, `MovimientoCaja` VentaMostrador, agrupacion de items repetidos, rechazo sin stock/producto solo taller/sin items/cliente inexistente, trazabilidad `MovimientoStock`).
- Harness temporal de Reportes con datos de prueba controlados: **7/7 checks OK** (ingresos 1000 por medio y filtro, egresos 150 por categoria y filtro, sector 500+200+600=1300 con porcentajes, rotacion 5 unidades y sin movimiento con capital 400). Datos de prueba limpiados.
- HTTP/SSR: Vendedor accede a `/caja` y `/ventas/nueva`; Mecanico recibe acceso denegado; Dueno accede a los 4 informes; Compras accede a rotacion pero no a ingresos; sin errores en logs.
- Validacion manual en navegador pendiente.

### Pendientes
- Sprint 6: pulido UI/UX, dashboards Pag. 3-5, graficos y exportacion PDF/Excel.
- Validacion manual integral de los 4 roles en navegador.
- Proyecto de tests automatizados (xUnit/NUnit) aun no creado.

---

## Sprint 6 - Mejoras UI/UX (en curso)

**Fechas:** 2026-12-18 | **Estado:** En curso (pulido visual integral entregado; pendientes dashboards y extras)
**Objetivo:** pulir navegacion, consistencia visual y experiencia de uso, priorizando el rol Dueno que utiliza todas las funcionalidades.

### Commits
- `1fd6270` - `feat(ui): navegacion agrupada por modulos en sidebar y home`
- `9738347` - `feat(ui): tema teal, estilos globales y pulido de layout, login y home`
- `b29ae0b` - `feat(ui): formularios MudGrid, estilos de tablas/filtros y pulido clientes/stock`
- `7815763` - `feat(ui): pulido visual de taller, ventas, caja e informes y limpieza de estilos inline`

### Entregado hasta ahora
- **Sidebar agrupado y colapsable** con `MudNavGroup`: Taller, Ventas y Caja, Stock, Clientes y Reportes; cada grupo muestra solo los accesos permitidos por rol y el grupo de la ruta activa se abre automaticamente al navegar.
- **Home `/` organizada por modulos** con componente reutilizable `ModuloCard` (`Components/Shared/ModuloCard.razor`, `AccesoModulo.cs`): cada card tiene titulo, descripcion y accesos internos (ej. Reportes contiene Por sector, Rotacion, Ingresos y Egresos). El Dueno ve las 5 cards; los demas roles solo las suyas.
- **Tema centralizado en `Theme/LaVelozTheme.cs`**: paleta teal `#0F766E` con acento de marca `#EA580C` reservado a logo/avatar, superficies neutras, bordes y estados semanticos; tipografia y `LayoutProperties`; se agregaron `Tertiary`, `LinesDefault` y `LinesInputs`.
- **`wwwroot/app.css` reescrito con tokens `--lv-*`**: topbar/sidebar, contenido, cards, toolbars, login, badges, grilla CSS `auto-fit` para KPIs/modulos, utilidades de acciones/titulos y responsive. Se agregaron estilos globales para tablas (`MudTable`), alertas, dialogos y helper text.
- **Login, MainLayout, Home y `ModuloCard`** pulidos; `ClienteForm` y `ProductoForm` migrados a `MudGrid Spacing="3"` + `MudItem`; toolbars de accion y columnas de acciones unificadas en Clientes, Stock, Taller, Ventas, Caja e Informes.
- **Limpieza visual**: eliminados colores hardcodeados y estilos inline repetidos en los Razor; paneles inline de alta rapida con borde teal y clase `.lv-inline-panel`; diferencia de arqueo con `.lv-diff`.
- Sin cambios de backend, RBAC, rutas, bindings, validaciones ni base de datos.

### Verificacion
- `dotnet build` sin errores ni advertencias en las tres partes.
- HTTP/SSR: demo Dueno -> `/` 200; `/taller`, `/taller/nueva-ot`, `/ventas/nueva`, `/caja`, `/informes/ingresos`, `/clientes/nuevo` y `/stock/catalogo/nuevo` 200 con UI renderizada; sin errores en logs.
- Verificacion previa de navegacion agrupada por rol: Dueno 5 cards; Vendedor Ventas y Caja + Clientes; Mecanico Taller + Stock (solo movimientos) + Clientes; Compras Stock + Reportes (solo rotacion); `/caja` con grupo activo.
- Validacion visual/manual en navegador pendiente.

### Pendiente Sprint 6
- Dashboards Pag. 3-5, graficos y exportacion PDF/Excel; revision de accesibilidad y validacion manual por los 4 roles.
- Luego Sprint 7: proyecto de tests automatizados (xUnit/NUnit).

### Ajustes posteriores (2026-12-21)
- **Modo oscuro global (`84f1936`):** `PaletteDark` slate en `LaVelozTheme` y tokens `--lv-*` oscuros en `app.css`; `Routes.razor` consulta la preferencia inicial del sistema y escucha cambios; `MainLayout` deja de forzar `Color.Surface` en la topbar. Verificado en Chrome headless con `prefers-color-scheme` claro/oscuro y cambio en vivo.
- **Reapertura unica de caja diaria:** caja `Cerrada` del dia actual (mismo criterio UTC existente), Vendedor y Dueno, con confirmacion inline y registro de fecha/usuario de reapertura. Conserva `Id`, `MontoInicial`, movimientos y ultimo arqueo como referencia; permite operar y volver a cerrar; rechaza otro dia, caja abierta, segunda reapertura o existencia de otra caja abierta.
- Migracion `AddReaperturaCaja` (`fecha_reapertura`, `usuario_reapertura_id` + FK), aplicada. Harness temporal de Caja: **16/16 checks OK**. SSR `/caja`: boton visible para Dueno y Vendedor, Mecanico en acceso denegado. Prueba interactiva en Chrome headless: confirmacion + reapertura OK. Sin cambios en la logica previa de cierre, ventas, taller ni reportes.

---

## Sprint 7 - Base de Tests Automatizados de la v1.0

**Fechas:** 2026-12-23 | **Estado:** Cerrado (base inicial)
**Objetivo:** cubrir con tests las funcionalidades ya validadas manualmente, antes de tocar concurrencia, fechas o UI pendiente.

### Cambios por capa
- **Tests:** nuevo proyecto `tests/LaVeloz.Tests` (`net10.0`, xUnit) agregado a `LaVeloz.sln`, con referencias a `Domain`, `Application` e `Infrastructure`.
- **Infraestructura de tests:** `PostgresTestFixture` con `IDbContextFactory` de prueba, `EnsureDeleted` + migraciones al iniciar y `TRUNCATE ... RESTART IDENTITY CASCADE` entre tests. Usa PostgreSQL real en la base `laveloz_test` mediante la variable de entorno `ConnectionStrings__TestConnection`; no toca la base `laveloz`.
- **Cobertura:** dominio (OT, presupuesto, caja/reapertura); servicios e integracion (clientes/rodados, productos/stock/ajustes, taller/presupuestos/repuestos/tareas/liquidacion, caja/venta/detalle de movimiento, reportes, autenticacion y seed idempotente).
- **Codigo productivo y base de datos:** sin cambios de codigo de aplicacion ni migraciones nuevas.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test tests/LaVeloz.Tests/LaVeloz.Tests.csproj` contra PostgreSQL `laveloz_test`: **41/41 tests OK**.
- Requiere PostgreSQL local levantado (Docker) y `ConnectionStrings__TestConnection` definida en el entorno.

### Pendientes
- Agregar tests especificos de H-02 (concurrencia) y H-03 (fecha operativa/caja) al corregirlos.
- No hay tests de UI/endpoints HTTP todavia.

---

## Sprint 8 - Correccion H-03: Fecha Operativa y Caja

**Fechas:** 2026-12-23 | **Estado:** Cerrado
**Objetivo:** unificar el dia operativo en la zona horaria de Sunchales (`America/Argentina/Buenos_Aires`) y asegurar en base la regla de una caja por dia y una sola abierta.

### Cambios por capa
- **Domain:** nuevo `Domain/Common/FechaNegocio.cs` (fecha operativa, conversion local/UTC y rangos de dia); `Caja.FechaOperativa` y `Caja.Reabrir` validan contra esa fecha.
- **Application:** `CajaService` usa `FechaNegocio.Hoy` y expone `FechaOperativa` en `CajaActualDto`; `ReporteService` calcula rangos con `FechaNegocio.RangoUtc`.
- **Infrastructure:** `CajaConfiguration` usa indice unico por `fecha_operativa` y indice parcial unico `ix_caja_una_abierta`; `CajaRepository` y `InventarioRepository` filtran por fecha operativa; seed actualizado. Migracion `FixCajaFechaOperativa` con backfill Argentina y reubicacion de cajas historicas duplicadas.
- **Web:** fechas y horas se muestran en hora Argentina via `Formato`; `CajaDiaria`, stock, informes, taller y layout usan la fecha operativa local.
- **Tests:** 47 tests en verde; se agregaron casos de limite 22:00 Argentina, filtros de stock, restricciones DB de caja y duplicados de fecha operativa.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **47/47 tests OK** contra PostgreSQL `laveloz_test`.
- Migracion `FixCajaFechaOperativa` aplicada en la base local `laveloz`; cajas historicas con `fecha_operativa` correcta.

### Pendientes
- H-02 (concurrencia en stock, caja y liquidaciones) y H-07 (codigos/errores de unicidad).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.

---

## Sprint 9 - Correccion H-02 y H-07: Concurrencia y Codigos

**Fechas:** 2026-12-23 | **Estado:** Cerrado
**Objetivo:** evitar carreras en stock/caja/liquidaciones y generar codigos correlativos sin colisiones, devolviendo conflictos de datos como `Result.Fallo`.

### Cambios por capa
- **Application:** `ConflictoDatosException` en `Common`; servicios de clientes, rodados, productos, taller y caja traducen conflictos de unicidad/concurrencia a `Result`; `CajaService.AbrirAsync` deja de capturar `Exception` generica.
- **Infrastructure:** `contador_codigo` + `ContadorCodigoStore` (`UPDATE ... RETURNING` dentro de la transaccion); migracion `AddContadorCodigo` con inicializacion por maximo existente y sincronizacion en seed; `VentaRepository`, `TallerRepository`, `CajaRepository` e `InventarioRepository` usan transacciones explicitas y `SELECT ... FOR UPDATE` con orden de bloqueo determinista; repositorios de clientes/rodados/inventario traducen `DbUpdateException`.
- **Base de datos:** migracion `AddContadorCodigo` aplicada en `laveloz`; contadores iniciales `venta=7`, `orden_trabajo=153`.
- **Tests:** `ConcurrenciaTests` cubre sobreventa de stock, doble liquidacion, venta vs cierre de caja, apertura simultanea y codigos OT concurrentes; seed verifica continuidad de codigos. Suite: 53 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **53/53 tests OK** contra PostgreSQL `laveloz_test`.
- Migracion `AddContadorCodigo` aplicada en la base local `laveloz`.

### Pendientes
- H-05 (health/despliegue), H-06/H-08/H-09/H-10 (validaciones, redundancia y limpieza).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 10 - H-06 Validacion de Caja y Sincronizacion Documental

**Fechas:** 2026-12-23 | **Estado:** Cerrado
**Objetivo:** cerrar la validacion pendiente de movimientos manuales de caja y alinear la documentacion base con las ADRs y el comportamiento implementado.

### Cambios por capa
- **Application:** `CajaService.RegistrarMovimientoAsync` valida combinacion `Tipo`/`OrigenTipo`: egresos manuales solo `Gasto`/`Retiro`/`Otro`; ingresos manuales solo `Otro` (ventas y cobros de taller se generan automaticamente).
- **Web:** el grupo Stock del sidebar y la Home incluyen a `Vendedor` con acceso de consulta a Movimientos de stock, alineado con la matriz RBAC de `docs/04`.
- **Documentacion:** notas de vigencia/ADR en `docs/03`, `docs/04` y `docs/06` (mecanico nullable, DNI/email opcionales, finalizacion con tareas pendientes, reapertura de caja, fecha operativa Argentina, paleta teal); `docs/10` y `docs/11` actualizados.
- **Tests:** nuevo test de origenes compatibles en caja; suite total: 54 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **54/54 tests OK** contra PostgreSQL `laveloz_test`.

### Pendientes
- H-08/H-09/H-10 (redundancia de calculos, deuda arquitectonica y normalizacion/paginacion).
- H-05 (health real de esquema/migraciones, Dockerfile y despliegue).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 11 - H-05 Salud Real y Despliegue en Contenedor

**Fechas:** 2026-12-23 | **Estado:** Cerrado
**Objetivo:** que `/health` refleje disponibilidad real del esquema, controlar migraciones al desplegar y dejar la app ejecutable en Docker junto a PostgreSQL.

### Cambios por capa
- **Infrastructure:** `EsquemaHealthCheck` consulta migraciones pendientes; healthchecks `live` (proceso) y `ready` (PostgreSQL + esquema). `AddInfrastructure` registra ambos.
- **Web:** `/health/live`, `/health/ready` y alias `/health`; `Database:ApplyMigrationsOnStartup` aplica migraciones antes del seed y aborta si falla; `UseForwardedHeaders` con `Proxy:KnownProxies`; cookie `Secure` obligatoria fuera de Development.
- **Despliegue:** `Dockerfile` multi-stage .NET 10 con usuario no root y `curl` para healthcheck; `.dockerignore`; `docker-compose.yml` con `app` + `db`, `depends_on` healthy, migraciones al iniciar y puerto solo en localhost hasta resolver H-01; `.env.example` y `appsettings.json` actualizados.
- **Tests:** `HealthCheckTests` (esquema sano y base inaccesible); suite total: 56 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **56/56 tests OK**.
- `docker compose config` OK; `docker compose build app` OK; `docker compose up -d` dejo `laveloz-app` y `laveloz-db` healthy; `/health/live`, `/health/ready` y `/health` respondieron 200.

### Pendientes
- H-08/H-09/H-10 (redundancia, deuda documentada, normalizacion y paginacion).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 12 - H-08 Centralizacion de Calculos de OT y Disponibilidad

**Fechas:** 2026-12-23 | **Estado:** Cerrado
**Objetivo:** eliminar reglas duplicadas de presupuesto de referencia, mano de obra y disponibilidad de productos para que cobro, caja, pantalla y reportes usen la misma fuente de verdad.

### Cambios por capa
- **Domain:** `OrdenTrabajo.ObtenerPresupuestoReferencia()`, `CalcularManoObra()` y `CalcularTotales()`; `Producto.DisponibleParaVenta` y `Producto.DisponibleParaTaller` (propiedades calculadas ignoradas por EF).
- **Application/Infrastructure:** `OrdenTrabajoService`, `TallerRepository`, `ReporteService`, `CajaService`, `PresupuestoService` y `VentaRepository` reemplazan sus copias locales por los metodos/propiedades del dominio. Sin cambios de esquema ni migraciones.
- **Tests:** nuevos tests de presupuesto de referencia/totales y disponibilidad de producto; suite total: 58 tests. Modelo EF sin cambios pendientes.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **58/58 tests OK**.
- `dotnet ef migrations has-pending-model-changes`: sin cambios.

### Pendientes
- H-09 (deuda arquitectonica documentada) y H-10 (normalizacion/paginacion).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 13 - H-10 Normalizacion de Datos y Paginacion

**Fechas:** 2026-12-28 | **Estado:** Cerrado
**Objetivo:** evitar duplicados semanticos en DNI/codigos de producto y paginar los listados principales para que la UI y las consultas escalen con volumen real.

### Cambios por capa
- **Application:** nuevo `Normalizador` (DNI solo digitos; codigo `Trim` + mayusculas); `ClienteService`, `ProductoService` y `StockService` incorporan paginacion (`BuscarPaginaAsync`/`BuscarMovimientosPaginaAsync`) con tope de 100 por pagina y DTO `PaginaDto<T>`.
- **Infrastructure:** `ClienteRepository`, `InventarioRepository` y `ProductoConfiguration` normalizan/consultan por valores canonicos; consultas paginadas con `Count + Skip/Take`; migracion `NormalizarDniYCodigos` normaliza datos existentes y aborta con mensaje claro si detecta duplicados semanticos. Seed con DNI en digitos.
- **Web:** paginacion server-side de 25 filas con botones Anterior/Siguiente en Clientes, Catalogo, Movimientos de stock y Auditoria de inventario; la busqueda vuelve a la primera pagina.
- **Tests:** tests de normalizacion de DNI/codigo, duplicados por formato, paginacion de clientes/productos/movimientos; suite total: 63 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **63/63 tests OK**.
- Migracion `NormalizarDniYCodigos` aplicada en `laveloz`; DNIs historicos normalizados a digitos y codigos en mayusculas.

### Pendientes
- H-09 (documentar deuda arquitectonica del MVP).
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 14 - H-09 Deuda Arquitectonica Documentada

**Fechas:** 2026-12-28 | **Estado:** Cerrado
**Objetivo:** dejar explicitamente documentada la decision de mantener la logica transaccional en repositorios de Infrastructure durante la v1.0 y sus criterios de revision futura.

### Cambios
- **Documentacion:** nueva ADR-027 en `docs/09-decisiones-arquitectura.md` (transaction script en repositorios, reglas puras en Domain, guardrails y criterios para refactorizar).
- **Codigo y base de datos:** sin cambios; se reutiliza la suite de 63 tests como red de seguridad para un eventual refactor.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **63/63 tests OK**.
- `docs/11` actualizado con H-09 resuelto.

### Pendientes
- Resto de Sprint 6: dashboards Pag. 3-5, graficos/exportaciones y validacion manual final.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 15 - Dashboards Pag. 3-5 y Graficos Nativos

**Fechas:** 2026-12-28 | **Estado:** Cerrado
**Objetivo:** cerrar los paneles de inicio por rol adaptados a la v1.0 real y sumar graficos sin agregar librerias ni Python.

### Alcance entregado
- **Pag. 3 - Panel de ventas y caja (`/ventas`, Vendedor/Dueno):** KPI **Cobros del dia** (suma todos los ingresos: ventas de mostrador, cobros de taller y otros ingresos manuales), caja actual, entregas pendientes y ultimas ventas. Sin senas/reservas/devoluciones (v2.0).
- **Pag. 4 - Panel de stock (`/stock`, Compras/Dueno):** productos activos, categorias, stock critico y reposicion sugerida. Sin OC/proveedores (v2.0).
- **Pag. 5 - Panel general (`/direccion`, Dueno):** facturacion y operaciones del mes, reparto Taller/Mostrador, grafico de los ultimos 6 meses y accesos a informes/modulos.
- **Graficos:** componente `GraficoBarras` en HTML/CSS (sin JS, sin paquetes nuevos) y barras de participacion en `/informes/por-sector`; incluye tabla accesible de datos.

### Cambios por capa
- **Application:** `IDashboardService`, `DashboardService`, `IDashboardRepository`, DTOs; reutiliza `ICajaService`, `IStockService`, `IProductoService` y `IReporteService` para mantener reglas unicas.
- **Infrastructure:** `DashboardRepository` con consultas EF Core (ventas por rango, conteos de entregas pendientes/operaciones).
- **Web:** paginas `PanelVentas`, `PanelStock`, `PanelDireccion`; componente `GraficoBarras`; estilos de grafico/barras en `app.css`; navegacion en sidebar/Home con RBAC.
- **Tests:** `DashboardTests` (ventas/caja/entregas, stock critico y serie mensual); suite total: 66 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **66/66 tests OK**.
- API y paginas compiladas; sin cambios de esquema ni librerias nuevas.

### Pendientes
- Exportaciones CSV/impresion PDF: definir si entran en v1.0 o se difieren a v1.1 (las binarias Excel/PDF con libreria quedan fuera salvo pedido).
- Accesibilidad y validacion manual final por los 4 roles.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 16 - Exportaciones CSV e Impresion PDF desde Navegador

**Fechas:** 2026-12-28 | **Estado:** Cerrado
**Objetivo:** exportar reportes y caja sin agregar librerias externas: CSV compatible con Excel e impresion/guardado PDF mediante el navegador.

### Alcance entregado
- **CSV:** endpoints autenticados `GET /export/informes/ingresos.csv`, `egresos.csv`, `por-sector.csv`, `rotacion.csv` y `export/caja.csv`; UTF-8 con BOM, separador `;`, importes es-AR y escape de comillas/separadores.
- **RBAC de endpoints:** Dueno para ingresos/egresos/por sector; Compras y Dueno para rotacion; Vendedor y Dueno para caja.
- **Impresion PDF:** componente `BotonImprimir` (invoca `window.print` via JS interop) y estilos `@media print` que ocultan sidebar/topbar/acciones; botones en reportes y caja.
- **UI:** botones Exportar CSV / Imprimir en Ingresos, Egresos, Por Sector, Rotacion y Caja diaria.
- **Pendiente de decision:** exportacion binaria `.xlsx`/PDF con libreria queda diferida a v1.1 salvo pedido expreso.

### Cambios por capa
- **Application:** `IExportacionService`, `ExportacionService`, `ArchivoExportacionDto`; reutiliza `IReporteService` e `ICajaService`.
- **Web:** `ExportEndpoints` minimal APIs con validacion de fechas/filtros y `RequireAuthorization`; `Formato.ParametroFecha`; `BotonImprimir`; estilos de impresion.
- **Tests:** `ExportacionTests` (CSV de ingresos con BOM, sector/rotacion y caja); suite total: 69 tests.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **69/69 tests OK**.

### Pendientes
- Accesibilidad y validacion manual final por los 4 roles.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.
- Exportacion binaria Excel/PDF con libreria (opcional v1.1).

---

## Sprint 17 - Costos Historicos, Balance General y Colores

**Fechas:** 2026-12-29 | **Estado:** Cerrado
**Objetivo:** cerrar funcionalidades de la v1.0 incorporando costo de repuestos en el resultado economico y mejorando la lectura de los graficos.

### Commits
- Incluido en el commit de cierre de Sprints 17-18 (2026-12-29).

### Alcance entregado (ver ADR-028)
- **Snapshot de costo historico:** `PrecioCostoUnitario` en `VentaItem` y `OrdenTrabajoRepuesto`, completado al vender y al asignar repuesto; migracion `AddCostoSnapshot` con backfill desde `producto.precio_costo`; costo visible en catalogo con aviso "Sin costo" cuando es cero.
- **Balance General (`/informes/balance`, solo Dueno):** base devengada; ingresos = ventas mostrador + OTs entregadas (`CalcularTotales()`); COGS por snapshot de costo; ganancia bruta; egresos operativos = `Gasto` + `Otro`; `Retiro` aparte sin reducir ganancia; ganancia neta operativa rotulada "antes de sueldos e impuestos"; detalle de costo de repuestos por producto/origen; aviso de costos en cero y nota sobre compras por ajuste de stock.
- **Periodos y grafico:** presets Semana/Mes/Año calendario actual + rango personalizado; agrupacion automatica por dia (<=31 dias), semana (<=180) o mes (>180); `GraficoBalance` nativo HTML/CSS con tres rubros y tabla accesible.
- **Exportacion e impresion:** `ExportarBalanceAsync`, endpoint `/export/informes/balance.csv` (Dueno, UTF-8 con BOM, separador `;`) y boton Imprimir reutilizando `BotonImprimir`.
- **Paleta de graficos:** tokens `--lv-chart-track`, `--lv-chart-1` (teal mano de obra), `--lv-chart-2` (ambar repuestos) y `--lv-chart-3` (azul mostrador) en claro/oscuro; aplicados en Por Sector, Balance y Direccion (`GraficoBarras`).

### Cambios por capa
- **Domain:** `VentaItem.PrecioCostoUnitario`, `OrdenTrabajoRepuesto.PrecioCostoUnitario`, enum `OrigenCostoRepuesto`.
- **Application:** `IBalanceRepository`, `IBalanceService`, `BalanceService`, DTOs de balance en `Reportes/`; `ExportacionService.ExportarBalanceAsync`; `Formato.OrigenCostoTexto` en Web.
- **Infrastructure:** `BalanceRepository` (consultas con `AsNoTracking`/`AsSplitQuery` e includes de productos); `VentaRepository` y `TallerRepository` completan el snapshot dentro de la transaccion/bloqueo; migracion `AddCostoSnapshot` + backfill.
- **Web:** pagina `Informes/Balance.razor`, componente `GraficoBalance.razor`, actualizacion de `GraficoBarras.razor` y `PorSector.razor`; enlaces en sidebar, Home y Panel Direccion; endpoint CSV; columna y badge de costo en `Catalogo.razor`.
- **Base de datos:** migracion `AddCostoSnapshot` aplicada en `laveloz` (columnas `numeric(12,2) NOT NULL DEFAULT 0` y backfill de filas historicas).
- **Tests:** nuevo `BalanceTests` (integracion, egresos/retiros, borde horario local y serie por dia/semana/mes); assertions de snapshot en `CajaYVentaTests` y `TallerTests`; CSV de balance en `ExportacionTests`. Suite total: **76 tests**.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **76/76 tests OK** contra PostgreSQL `laveloz_test`.
- `dotnet ef migrations has-pending-model-changes`: sin cambios pendientes.
- `dotnet ef database update`: migracion `AddCostoSnapshot` aplicada en `laveloz`.
- Validacion manual en navegador del Balance y la paleta queda pendiente a cargo del desarrollador.

### Pendientes
- Validacion manual en navegador de `/informes/balance`, exportacion CSV e impresion.
- Accesibilidad y validacion manual final por los 4 roles.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Sprint 18 - Seed Completo, Panel PDF y Medios de Pago

**Fechas:** 2026-12-29 | **Estado:** Cerrado
**Objetivo:** dejar una base limpia con todos los precios/costos cargados, agregar el desglose de ingresos por medio de pago y descargar un panel PDF con tres graficos circulares.

### Commits
- Incluido en el commit de cierre de Sprints 17-18 (2026-12-29).

### Alcance entregado (ver ADR-029)
- **Seed completo:** costos y precios cargados para los 8 productos del seed; test que valida `PrecioCosto > 0` y `PrecioVenta > PrecioCosto`; base de desarrollo reiniciada desde cero.
- **Aviso retirado:** se elimino el `MudAlert` de margen inflado por costos en cero y la propiedad `HayCostosCero` de DTO/servicio/tests; se mantiene la nota de compras por ajuste de stock.
- **Desglose por medio de pago:** `BalanceMedioPagoDto` en `ReporteBalanceDto`; ventas por `Venta.MedioPago`, OTs por `MovimientoCaja` CobroTaller asociado al codigo de OT (fallback `Sin especificar`); porcentajes sobre ingresos operativos y orden fijo Efectivo/Tarjeta/Transferencia.
- **Panel PDF:** `IBalancePanelPdfService`/`BalancePanelPdfService` con QuestPDF; endpoint `GET /export/informes/balance-panel.pdf` (Dueno); boton "Generar PDF" en Balance. Tres graficos circulares SVG: ingresos por origen, ingresos por medio de pago y resultado operativo (COGS + egresos + ganancia neta; negativo informado aparte). Header, KPIs y leyenda con importes/porcentajes.
- **Docker:** `libfontconfig1` y `fonts-dejavu-core` agregados a la imagen runtime para QuestPDF/SkiaSharp en Linux.

### Cambios por capa
- **Application:** `BalanceService` (medios de pago), DTOs; `IBalanceRepository`/`BalanceRepository` (cobros de taller por codigos); `IBalancePanelPdfService`/`BalancePanelPdfService`; `QuestPDF` como dependencia; se quita `HayCostosCero`.
- **Infrastructure:** seed actualizado; `BalanceRepository.ObtenerCobrosTallerAsync`.
- **Web:** endpoint PDF, boton en `Balance.razor`; se quita el aviso de costos cero.
- **Dockerfile:** fuentes/fontconfig para PDF en Linux.
- **Tests:** `BalancePanelPdfTests` (PDF con datos, sin datos y con resultado negativo), test de seed con costos/precios, test de desglose por medio de pago y fallback; suite total **80 tests**.

### Verificacion
- `dotnet build LaVeloz.sln` sin errores ni advertencias.
- `dotnet test LaVeloz.sln`: **80/80 tests OK** contra `laveloz_test`.
- `docker compose down -v` + `docker compose build` + `docker compose up -d`: BD recreada, migraciones aplicadas y seed nuevo cargado (8 productos con costo/venta, 4 usuarios, 4 clientes, 3 OTs); `app` y `db` healthy y `/health/ready` 200.
- Descarga HTTP validada en contenedor Linux con datos de prueba: `GET /export/informes/balance-panel.pdf` devuelve PDF valido (cabecera `%PDF-1.4`); luego se reinicio la BD para dejarla limpia con el seed.

### Pendientes
- Validacion manual en navegador del boton "Generar PDF" y visibilidad de las 3 tortas.
- Accesibilidad y validacion manual final por los 4 roles.
- Agregar debito/credito al enum `MedioPago` en una iteracion futura.
- H-01 seguridad/demo: ultimo paso previo a exponer/desplegar.

---

## Plantilla para Proximos Sprints

Copiar esta estructura al cerrar cada sprint:

```markdown
## Sprint N - Nombre

**Fechas:** YYYY-MM-DD | **Estado:** Cerrado
**Objetivo:** ...

### Commits
- `hash` - `mensaje`

### HUs y funcionalidades entregadas
| HU | Estado | Funcionalidad implementada | Pantallas / rutas |
|---|---|---|---|

### Cambios por capa
- Domain:
- Application:
- Infrastructure:
- Web:
- Base de datos:

### Decisiones nuevas
- ADR-00X: ...

### Verificacion
- ...

### Pendientes
- ...
```
