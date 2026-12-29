# 09 - Registro de Decisiones de Arquitectura (ADR)

> Cada decision tecnica relevante queda registrada con contexto, decision, alternativas y consecuencias. Formato inspirado en ADR (Architecture Decision Records).
> **Ultima actualizacion:** 2026-12-22 (Sprint 6 en curso).

---

### ADR-001 — Plataforma .NET 10 LTS y solucion en 4 capas

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** el proyecto debe construirse en .NET con arquitectura en capas y el desarrollador esta aprendiendo Blazor, EF Core, PostgreSQL y Docker. En la maquina habia SDK de .NET 10 disponible.
- **Decision:** target `net10.0` (LTS) y solucion `LaVeloz.sln` con proyectos dentro de `src/`: `LaVeloz.Domain`, `LaVeloz.Application`, `LaVeloz.Infrastructure` y `LaVeloz.Web`. Direccion de referencias: `Application -> Domain`, `Infrastructure -> Application + Domain`, `Web -> Application + Infrastructure` (sin `Web -> Domain` directo).
- **Alternativas:** .NET 8/9 (fuera de soporte o STS al momento de decidir); proyectos en la raiz (menos prolijo).
- **Consecuencias:** dependencias apuntan hacia adentro; `Web` no expone entidades de `Domain`; migrar de tecnologia afecta solo infraestructura/Web.
- **Referencias:** `AGENTS.md` §4, commit `82b0c06`.

### ADR-002 — Acceso a datos con EF Core, PostgreSQL y DbContextFactory

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** Blazor Server mantiene el circuit vivo durante toda la sesion y `DbContext` no es thread-safe.
- **Decision:** `Npgsql.EntityFrameworkCore.PostgreSQL` con Code-First; `AddDbContextFactory<AppDbContext>()` y contextos de vida corta por operacion en repositorios `Scoped`; `UseSnakeCaseNamingConvention()`; `decimal` con `HasPrecision(12,2)`; timestamps UTC (`timestamptz`); enums persistidos como string (incluidos enums nullable); `AsNoTracking` en lecturas.
- **Alternativas:** `AddDbContext` scoped (riesgo en Blazor Server); guardar enums como int (menos legible en BD).
- **Consecuencias:** consultas legibles y trazables en SQL; hay que crear/liberar contextos por operacion; las transacciones se resuelven dentro de un mismo contexto/repositorio.
- **Referencias:** `src/LaVeloz.Infrastructure/Persistence/AppDbContext.cs`, `DependencyInjection.cs`.

### ADR-003 — Migraciones, herramientas EF y alineacion de versiones

- **Fecha:** 2026-12-14 (actualizada 2026-12-16)
- **Estado:** Aceptada
- **Contexto:** se necesita reproducir el esquema en distintos entornos y evitar conflictos de versiones entre EF Core, Npgsql e Identity.
- **Decision:** migraciones viven en `LaVeloz.Infrastructure`; startup project para `dotnet ef` es `LaVeloz.Web`; `AppDbContextFactory` de design-time lee `ConnectionStrings__DefaultConnection` del entorno; `dotnet-ef` se instala como tool local en `dotnet-tools.json`; `Microsoft.EntityFrameworkCore.Design` se referencia en Infrastructure y en Web con `PrivateAssets=all`. Versiones fijadas: Npgsql EF Core `10.0.4`, EF Core/Design `10.0.15`, `EFCore.NamingConventions` `10.0.1`, `Microsoft.Extensions.Identity.Core` `10.0.16`, MudBlazor `9.15.0`, `dotnet-ef` `10.0.16`.
- **Alternativas:** instalar `dotnet-ef` global (menos reproducible); usar versiones mas nuevas de EF/Design (generaban conflicto MSB3277 con Npgsql 10.0.4).
- **Consecuencias:** el build queda sin warnings de conflicto; para correr `dotnet ef` hay que definir la variable de entorno y restaurar tools.
- **Referencias:** `dotnet-tools.json`, `src/LaVeloz.Infrastructure/Persistence/AppDbContextFactory.cs`, migraciones en `Persistence/Migrations/`.

### ADR-004 — PostgreSQL local en Docker y healthcheck real

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** desde el dia uno se apunta a despliegue en contenedores y se necesita saber si la base responde.
- **Decision:** `docker-compose.yml` solo con servicio `db` usando `postgres:17-alpine`, volumen nombrado `laveloz_pgdata`, puerto `5432:5432`, credenciales por variables de entorno y healthcheck `pg_isready`. En la app, `AddHealthChecks().AddNpgSql(...)` y `MapHealthChecks("/health")` (200 Healthy / 503 Unhealthy). La app arranca aunque la BD este caida; el seed captura el error y registra advertencia.
- **Alternativas:** tag `latest` (no reproducible); endpoint que devuelva texto fijo (no verifica dependencia).
- **Consecuencias:** `/health` refleja el estado real; Docker Desktop debe estar iniciado en desarrollo; `docker compose down -v` borra datos.
- **Referencias:** `docker-compose.yml`, `src/LaVeloz.Infrastructure/DependencyInjection.cs`, `src/LaVeloz.Web/Program.cs`.

### ADR-005 — Configuracion y secretos fuera del repositorio

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** no se deben commitear credenciales y el despliegue usara variables de entorno.
- **Decision:** desarrollo local con `dotnet user-secrets` (`ConnectionStrings:DefaultConnection`); produccion/Docker con `ConnectionStrings__DefaultConnection`; `.env` solo para interpolacion de Docker Compose y queda ignorado por Git; se versiona `.env.example`. La app falla al arrancar si falta la cadena de conexion.
- **Alternativas:** cadena de conexion hardcodeada en `appsettings.json` (insegura); `.env` leido por la app (no es automatico en .NET).
- **Consecuencias:** cada maquina nueva requiere configurar user-secrets o la variable de entorno; no hay secretos en el repo.
- **Referencias:** `.gitignore`, `.env.example`, `docker-compose.yml`, `Program.cs`.

### ADR-006 — Autenticacion cookie, accesos demo y roles

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** RNF1 exige login, RBAC y cierre de sesion, con usuarios demo por rol en el prototipo.
- **Decision:** ASP.NET Core Cookie Authentication + `PasswordHasher<Usuario>` (sin sesiones ni hashing propios). Endpoints `POST /auth/login`, `/auth/demo` y `/auth/logout` con antiforgery, consumidos por formularios HTML/SSR. `AuthorizeRouteView` protege rutas; roles como enum `RolUsuario` en claim `ClaimTypes.Role`; acentos/labels de rol en claims auxiliares. Botones demo solo visibles en `Development`. `AccessDeniedPath = "/acceso-denegado"`. Usuarios seed: `jp`, `lgomez`, `mr`, `admin` con contrasena demo `LaVeloz2026!`.
- **Alternativas:** ASP.NET Core Identity completo (mayor peso para el MVP); sesiones manuales (fuera de buenas practicas).
- **Consecuencias:** login requiere postback SSR para emitir la cookie; menus y rutas se controlan por rol; en produccion los botones demo se ocultan automaticamente.
- **Referencias:** `src/LaVeloz.Web/Auth/`, `Components/Pages/Login.razor`, `Components/Routes.razor`, `Components/Layout/MainLayout.razor`.

### ADR-007 — Alcance del modelo de datos MVP y extensiones controladas

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** `docs/06` describe el sistema completo, pero `docs/00` recorta la v1.0. Hay que evitar tablas diferidas sin impedir la evolucion.
- **Decision:** modelar solo entidades del MVP: `Usuario`, `Cliente`, `Rodado`, `Producto`, `MovimientoStock`, `OrdenTrabajo`, `Presupuesto`, `PresupuestoItem`, `OrdenTrabajoRepuesto`, `OrdenTrabajoTarea`, `Caja`, `MovimientoCaja`, `Venta`, `VentaItem`. No crear tablas de proveedores, compras, recepcion, reservas, devoluciones ni cuentas corrientes. Simplificaciones/extensiones: `Usuario.Rol` como enum sin tabla `Rol`; `Venta` simple incluida; `Presupuesto.Version`/`Justificacion` reservados; snapshots de `PrecioUnitario` en repuestos/items/venta; `MovimientoCaja.OrigenTipo` para reportes; `Activo` para baja logica cuando aplica.
- **Alternativas:** crear el DER completo (contradice el alcance v1.0 y suma complejidad); omitir Venta (dejaria sin base los reportes de mostrador).
- **Consecuencias:** el esquema queda preparado para v2.0 con migraciones aditivas; algunas entidades (Venta) existen antes de su UI.
- **Referencias:** `docs/00-alcance-mvp-v1.md`, `src/LaVeloz.Domain/Entities/`, `AppDbContext.cs`.

### ADR-008 — Seed idempotente con subconjunto del prototipo

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** se necesitan datos de demostracion sin duplicar al reiniciar y sin inventar entidades fuera del MVP.
- **Decision:** `DbSeeder` corre al iniciar si `Usuarios` esta vacia, dentro de una transaccion; usa `PasswordHasher<Usuario>`; carga usuarios demo, clientes/rodados/productos del subconjunto MVP, movimientos iniciales, 3 OT, 1 presupuesto, 1 caja abierta con 3 movimientos. No se siembran datos de entidades diferidas; productos sin precio en `docs/07` quedan en 0; no se siembran ventas. Si la BD no responde, `Program.cs` registra advertencia y la app arranca igual.
- **Alternativas:** importar el JSON completo de `docs/07` (incluye tablas inexistentes en v1.0); seed manual por SQL (menos reproducible).
- **Consecuencias:** demo funcional desde el primer arranque; algunos datos quedan incompletos a proposito; el seed se repite automaticamente si se recrea la BD.
- **Referencias:** `src/LaVeloz.Infrastructure/Persistence/Seed/DbSeeder.cs`, `Program.cs`.

### ADR-009 — Validacion, resultados y DTOs en Application

- **Fecha:** 2026-12-14
- **Estado:** Aceptada
- **Contexto:** las validaciones no deben depender solo de la UI y los errores de negocio esperables no deben manejarse con excepciones.
- **Decision:** DataAnnotations en request DTOs + `Validador` en Application; errores esperables con `Result`/`Result<T>`; servicios de Application orquestan y mapean a DTOs; `Web` nunca recibe entidades de `Domain`. En el MVP, `Email` y `Marca` de producto son opcionales; el formato de email se valida en `ClienteService` solo si viene cargado (DataAnnotations rechazaba string vacio); precios negativos se validan en `ProductoService` (evita problema de cultura del `RangeAttribute` decimal); `StockActual` no se edita en actualizacion de producto.
- **Alternativas:** lanzar excepciones para reglas de negocio (menos claro); validar solo en la UI (inseguro).
- **Consecuencias:** reglas consistentes aun sin UI; mensajes de error centralizados; algunas validaciones de formulario se muestran como banner de error del servicio.
- **Referencias:** `src/LaVeloz.Application/Common/`, `Application/Clientes/`, `Application/Stock/`.

### ADR-010 — Reglas y alcance de stock en v1.0

- **Fecha:** 2026-12-16
- **Estado:** Aceptada
- **Contexto:** HU2.1, HU2.3 y HU2.4 entran en Sprint 3; HU2.2 depende de Taller/Venta. `docs/06` pide auditoria de inventario y el prototipo distingue motivo de justificacion.
- **Decision:** agregar enum `MotivoAjuste` (`Rotura`, `Perdida`, `Balance`) y `MovimientoStock.Motivo` nullable con migracion; alta de producto con stock inicial > 0 crea movimiento `Ajuste`/`Balance`; configurar stock minimo no crea movimiento; ajuste manual requiere motivo y justificacion, rechaza conteo negativo o sin diferencia, actualiza stock y crea movimiento en una transaccion; niveles simples `Agotado`/`Critico`/`EnElLimite`/`Disponible`; `StockActual` bloqueado en edicion; `Marca` opcional; Pag. 10 `/stock/movimientos` diferida a Sprint 4; "Generar OC con criticos" diferida a v2.0.
- **Alternativas:** permitir editar stock desde el formulario de producto (rompe auditoria); implementar movimientos con motivo embebido en justificacion (menos estructurado); niveles de 4 escalas del prototipo con reglas ambiguas.
- **Consecuencias:** toda variacion de stock queda auditada; Compras no puede corregir stock directo, solo Dueno via ajuste; la pantalla de movimientos se hara cuando existan movimientos automaticos reales.
- **Referencias:** `docs/05` Pag. 19/20/29, `MotivoAjuste.cs`, migration `AddMotivoAjusteStock`, `ProductoService.cs`, `StockService.cs`, `InventarioRepository.cs`.

### ADR-011 — RBAC fino y accesos por modulo

- **Fecha:** 2026-12-14 (actualizada 2026-12-16)
- **Estado:** Aceptada
- **Contexto:** `docs/04` define matriz de permisos por rol; hay que ocultar menus y bloquear URLs.
- **Decision:** Clientes y Bicicletas: `Mecanico`, `Vendedor` y `Dueno`; rodados editables solo por `Mecanico` y `Dueno` (Vendedor consulta). Catalogo y Reposicion: `Compras` y `Dueno`. Auditoria/ajustes: solo `Dueno`. El menu solo muestra opciones habilitadas; cada pagina usa `[Authorize(Roles = ...)]`; accesos no autorizados van a `/acceso-denegado`; sin sesion va a `/login`. `Compras` no accede a Clientes; `Mecanico`/`Vendedor` no acceden a Stock.
- **Alternativas:** controlar permisos solo en la UI (inseguro); mostrar todos los menus con errores al entrar (peor UX).
- **Consecuencias:** el menu por rol crece con cada sprint; cualquier ruta nueva debe llevar sus atributos `[Authorize]`; los roles se mantienen alineados con `docs/04`.
- **Referencias:** `docs/04` §5.2-5.4, `MainLayout.razor`, paginas de `Clientes/` y `Stock/`.

### ADR-012 — Documentacion viva, trazabilidad y verificacion de cierre

- **Fecha:** 2026-12-16
- **Estado:** Aceptada
- **Contexto:** el proyecto es academico y el desarrollador necesita constancia de que se hizo, que HU se implementaron y por que se decidio cada cosa.
- **Decision:** mantener `docs/00`-`docs/07` como linea base de requisitos; agregar `docs/08-bitacora-sprints.md` (cronologia por sprint), `docs/09-decisiones-arquitectura.md` (ADRs) y `docs/10-matriz-trazabilidad-hu.md` (HU vs funcionalidad/archivos/verificacion); actualizar `AGENTS.md` con indice y estado actual. Antes de cerrar cada sprint: build limpio, migraciones aplicadas, harness/servicios, pruebas HTTP/SSR por rol, validacion manual en navegador y actualizacion de los tres documentos.
- **Alternativas:** documentar solo en commits (poco visible para defensa academica); un unico README gigante (dificil de mantener).
- **Consecuencias:** cada sprint suma actualizaciones documentales; el estado es consultable rapidamente por el desarrollador y por agentes; aun no hay proyecto de tests automatizados, por lo que la evidencia es harness temporal + HTTP/SSR + navegador.
- **Referencias:** `docs/08`, `docs/09`, `docs/10`, `AGENTS.md`.

### ADR-013 — Reglas y alcance del Taller en v1.0

- **Fecha:** 2026-12-16
- **Estado:** Aceptada
- **Contexto:** HU1.1 a HU1.4 y HU2.2 son el nucleo operativo del MVP. Las entidades del Sprint 1 ya existian, pero habia que definir el flujo de presupuestos, stock y cobro sin sobreconstruir versionado ni integraciones externas.
- **Decision:**
  - **Ingreso (HU1.1):** codigo `OT-XXXX` generado en repositorio a partir del maximo existente; fecha de entrega estimada automatica sumando 2 dias habiles; mecanico debe estar activo con rol `Mecanico`; la bicicleta debe pertenecer al cliente.
  - **Presupuesto (HU1.2):** un presupuesto activo por OT; items Repuesto/Mano de obra/Adicional con subtotales y totales en dominio; modificarlo exige justificacion; enviar requiere al menos un item y estado Pendiente; aprobar pasa OT y presupuesto a Aprobado/EnReparacion; rechazar vuelve la OT a EnDiagnostico y el presupuesto se reabre al editarlo; sin historial de versiones en v1.0.
  - **Repuestos y stock (HU1.3/HU2.2):** asignar/quitar repuestos solo en `EnReparacion`, con stock suficiente, producto activo y disponible para taller; la asignacion descuenta stock y registra `MovimientoStock` `SalidaOt`; la quita suma stock y registra `Reversa`; todo en el mismo guardado. No se permite repetir el mismo producto en la OT.
  - **Tareas y finalizacion:** tareas en `EnReparacion`; se permite finalizar con tareas pendientes, mostrando un aviso en UI; no se bloquea la finalizacion.
  - **Liquidacion (HU1.4):** solo OT `Finalizado`; total = repuestos realmente asignados (snapshot de precio) + mano de obra del presupuesto aprobado; requiere una caja `Abierta`; crea `MovimientoCaja` Ingreso/CobroTaller y pasa la OT a `Entregado`; si el total es 0 se rechaza; garantia de mano de obra 30 dias solo informativa.
  - **Notificacion al cliente:** simulada con banner/mensaje usando el telefono cargado; sin integracion con WhatsApp.
  - **Pantallas y permisos:** `/taller`, `/taller/nueva-ot`, `/taller/{id}/presupuesto` y `/taller/{id}/seguimiento` para `Mecanico` y `Dueno`; `/taller/entregas` y `/taller/{id}/entrega` para `Vendedor` y `Dueno`; `/stock/movimientos` para los 4 roles. La logica atomica vive en `TallerRepository` y los servicios de Application validan y mapean a DTOs.
- **Alternativas:** versionado completo de presupuestos (complejidad extra no requerida por `docs/00`); bloquear finalizacion con tareas pendientes (mas restrictivo); usar siempre el total del presupuesto para liquidar (no reflejaria repuestos reales); integracion real de WhatsApp (fuera de alcance).
- **Consecuencias:** flujo operativo completo con trazabilidad de stock y caja; el presupuesto conserva un solo registro por OT; la liquidacion depende de que exista una caja abierta (en Sprint 5 se implementa la gestion diaria de caja); el aviso al cliente es informativo.
- **Referencias:** `docs/00` §2, `docs/05` Pag. 2/6/7/8/10/15, `src/LaVeloz.Application/Taller/`, `src/LaVeloz.Infrastructure/Repositories/TallerRepository.cs`, commits `65122bf`, `61ca17b`, `4851521`.

### ADR-014 — Presupuesto previo opcional al crear la OT

- **Fecha:** 2026-12-18
- **Estado:** Aceptada
- **Contexto:** exigir siempre un presupuesto enviado y aprobado antes de reparar resultaba demasiado rigido para trabajos donde el cliente autoriza verbalmente. Se necesita distinguir ambos casos desde el ingreso sin romper el flujo formal de presupuestos.
- **Decision:**
  - Agregar `OrdenTrabajo.RequierePresupuesto` (default de entidad/migracion `true` para preservar las OT existentes) y columna `requiere_presupuesto` (`boolean NOT NULL DEFAULT true`).
  - En el request/UI de Nueva OT el checkbox "El cliente solicita presupuesto previo" queda **desmarcado por defecto** (`RequierePresupuesto = false`).
  - **Marcado (true):** flujo actual sin cambios: la OT nace `EnDiagnostico`, requiere presupuesto con items, enviar a `PorAprobar`, aprobar o rechazar; la liquidacion usa solo la mano de obra del presupuesto `Aprobado`.
  - **Desmarcado (false):** el servicio llama a `OrdenTrabajo.IniciarReparacionSinPresupuesto()` y la OT se persiste directamente en `EnReparacion` (no pasa por diagnostico ni aprobacion; el diagnostico queda opcional/no cargado en este flujo).
  - Para OT sin presupuesto previo, el presupuesto es **opcional y de referencia interna**: editable en `EnDiagnostico`/`EnReparacion`, sin justificacion obligatoria, sin enviar/aprobar/rechazar. La liquidacion toma la mano de obra del ultimo presupuesto aunque quede `Pendiente`; si no hay presupuesto, solo se cobran repuestos y la UI lo advierte.
  - `PresupuestoService` rechaza enviar/aprobar/rechazar presupuestos de OT que no requieren presupuesto previo. La UI muestra badges/avisos "Sin presupuesto previo" y etiquetas "Mano de obra registrada" vs "aprobada".
- **Alternativas:** mantener `EnDiagnostico` y agregar un boton manual de transicion directa (descartado: el desarrollador prefirio menos clics creando directo en `EnReparacion`); agregar un campo manual de mano de obra en la OT (mas modelo y UI); cobrar solo repuestos sin posibilidad de mano de obra (limitado para el negocio).
- **Consecuencias:** las OT nuevas sin check arrancan en `EnReparacion`, lo que flexibiliza HU1.1 respecto de "toda OT nace EnDiagnostico"; las OT existentes conservan `RequierePresupuesto = true`. Requiere nueva migracion `AddRequierePresupuestoOrdenTrabajo`. La formula de liquidacion queda condicionada por el flag en `OrdenTrabajoService` y `TallerRepository`.
- **Referencias:** `docs/00` §2, `docs/03` HU1.1/HU1.2, migration `AddRequierePresupuestoOrdenTrabajo`, `OrdenTrabajo.cs`, `OrdenTrabajoService.cs`, `PresupuestoService.cs`, `TallerRepository.cs`, `NuevaOt.razor`, `PresupuestoOt.razor`, commit `203d677`.

### ADR-015 — Presupuesto y mano de obra dentro de Seguimiento en reparacion

- **Fecha:** 2026-12-18
- **Estado:** Aceptada
- **Contexto:** en estado `EnReparacion` habia dos pantallas relacionadas (Presupuesto y Seguimiento) y el mecanico debia saltar entre ellas para cargar repuestos/matizar la mano de obra. Se busca reducir pantallas y concentrar la carga en un solo lugar.
- **Decision:**
  - En el panel `/taller`, las OT `EnReparacion` muestran **solo la accion Seguimiento** (se quita el boton Presupuesto para ese estado). `EnDiagnostico` y `PorAprobar` quedan sin cambios.
  - En `/taller/{id}/seguimiento` (solo `EnReparacion`) la tarjeta "Repuestos asignados" pasa a llamarse **"Realizar presupuesto"** y agrupa:
    - **Repuestos utilizados**: la tabla/alta actual, que descuenta stock y genera `SalidaOt`/`Reversa`.
    - **Mano de obra**: tabla de items (descripcion, cantidad, precio unitario, subtotal).
  - Para OT **sin presupuesto previo** (`RequierePresupuesto = false`): agregar/quitar mano de obra se **persiste al instante** en el presupuesto interno opcional (`Pendiente`) mediante metodos especificos que no reemplazan los demas items del presupuesto. Si se quita el ultimo item, se elimina el presupuesto vacio. La liquidacion ya usa la mano de obra del presupuesto interno.
  - Para OT **con presupuesto previo aprobado** (`RequierePresupuesto = true`): la mano de obra se muestra **solo lectura** en Seguimiento; `PresupuestoService` rechaza agregar/quitar mano de obra en ese flujo.
  - El enlace "Ver presupuesto" de la cabecera se oculta para OT sin presupuesto previo en `EnReparacion`. Si se accede por URL a `/taller/{id}/presupuesto` en ese caso, `PresupuestoOt` redirige a Seguimiento.
  - No hay cambios de entidades ni migraciones nuevas: se reutilizan `Presupuesto` y `PresupuestoItem` con `Tipo = ManoObra`.
- **Alternativas:** mantener la pantalla separada de presupuesto (mas pantallas); editar localmente y guardar con un boton extra (mas pasos); permitir editar mano de obra despues de la aprobacion del cliente (rompe el acuerdo comercial aprobado).
- **Consecuencias:** menos pantallas y flujo mas directo para reparacion; la mano de obra de OT formales mantiene integridad respecto del presupuesto aprobado; la logica de items individuales queda en `PresupuestoService`/`TallerRepository` (`AgregarManoObraAsync`/`QuitarManoObraAsync`).
- **Referencias:** `docs/05` Pag. 8 y 15, `AgregarManoObraRequest.cs`, `PresupuestoService.cs`, `TallerRepository.cs`, `PanelTaller.razor`, `SeguimientoOt.razor`, `PresupuestoOt.razor`, commit `5a496cc`.

### ADR-016 — Caja diaria, venta simple minima y reportes basicos del MVP

- **Fecha:** 2026-12-18
- **Estado:** Aceptada
- **Contexto:** Sprint 5 cierra la funcionalidad de la v1.0. Habia que implementar caja diaria, cobro de mostrador y reportes esenciales sin introducir logica fiscal, versionado de comprobantes ni exportaciones que exceden el MVP.
- **Decision:**
  - **Caja diaria (HU6.1):** una sola caja abierta a la vez y una por fecha (validado en servicio; indice unico ya existente); apertura con monto inicial >= 0; movimientos manuales requieren caja abierta, concepto, importe > 0, medio de pago y origen (`Gasto`/`Retiro`/`Otro` para egresos, `Otro` para ingresos manuales); saldo esperado = monto inicial + ingresos - egresos; registrado por medio segun corresponda (efectivo incluye monto inicial); cierre con declarados por medio persistidos en `Caja`; sin exportacion/PDF. La caja seed abierta se muestra y debe cerrarse antes de abrir la del dia.
  - **Venta simple (HU3.1 simplificada):** alcance minimo sin descuentos, recargos ni Factura B; codigo unico `V-XXXX`; agrupa productos repetidos; precio unitario snapshot del catalogo; valida producto activo y disponible para venta y stock suficiente; en una sola transaccion descuenta stock, crea `Venta`/`VentaItem`, `MovimientoStock` tipo `Venta` y `MovimientoCaja` Ingreso/VentaMostrador en la caja abierta; requiere caja abierta.
  - **Reportes (HU6.6, HU6.7, HU6.2 y HU6.3 esenciales):** solo tablas/KPIs, sin graficos ni exportacion PDF/Excel. Ingresos y egresos se construyen desde `MovimientoCaja` por rango de fechas con filtros de medio/origen; por sector suma OTs `Entregado` (repuestos snapshot + mano de obra del presupuesto aprobado o interno segun `RequierePresupuesto`) y `Venta.Total` de mostrador; rotacion suma `VentaItem` + `OrdenTrabajoRepuesto` de OTs entregadas y lista productos activos sin movimiento con `stock * precio_costo`.
  - **RBAC:** `/caja` y `/ventas/nueva` para Vendedor y Dueno; `/informes/ingresos`, `/informes/egresos` y `/informes/por-sector` solo Dueno; `/informes/rotacion` para Compras y Dueno.
  - **UI de fechas:** inputs `date` nativos en lugar de `MudDatePicker` para evitar warnings del analizador en la version actual de MudBlazor.
- **Alternativas:** venta con descuentos/recargos/Factura B (descartado para v1.0); reportes con graficos/exportacion (diferidos al pulido/version posterior); reabrir caja automaticamente al inicio (descartado por auditoria).
- **Consecuencias:** MVP funcional de punta a punta sin migraciones nuevas; la caja seed condiciona la primera apertura hasta cerrarla; los reportes muestran solo datos existentes y sin exportacion; quedan para Sprint 6 el pulido visual, dashboards y graficos/exportaciones.
- **Referencias:** `docs/00` §2, `docs/05` Pag. 11/12/25/26/31/32, `Application/Caja/`, `Application/Ventas/`, `Application/Reportes/`, `Infrastructure/Repositories/CajaRepository.cs`, `VentaRepository.cs`, `ReporteRepository.cs`, commits `ef5ab57`, `fe437ca`, `fbe33b4`.

### ADR-017 — Navegacion agrupada por modulos y Home con tarjetas de modulo

- **Fecha:** 2026-12-18
- **Estado:** Aceptada
- **Contexto:** el rol Dueno utiliza todas las funcionalidades y el menu lateral/Home tenian demasiados accesos planos mezclados, dificultando ubicar cada pantalla.
- **Decision:** agrupar la navegacion por modulos (Taller, Ventas y Caja, Stock, Clientes, Reportes) en el sidebar mediante `MudNavGroup` colapsable con auto-apertura del grupo de la ruta activa; reemplazar la grilla plana de Home por tarjetas de modulo reutilizables (`ModuloCard` + `AccesoModulo`) que listan los accesos internos; filtrar grupos y accesos por los mismos roles ya existentes. No se cambian rutas, permisos ni backend.
- **Alternativas:** mantener las listas planas (problema de desorden); usar solo encabezados fijos (mas ruido visual para el Dueno); crear una pantalla `/direccion` separada (duplicaria la Home).
- **Consecuencias:** la Home y el sidebar quedan consistentes y escalables para futuras pantallas; cualquier nuevo acceso debe agregarse al grupo correspondiente y a la matriz de roles; el pulido visual/dashboards continua en Sprint 6.
- **Referencias:** `Components/Layout/MainLayout.razor`, `Components/Pages/Home.razor`, `Components/Shared/ModuloCard.razor`, `Components/Shared/AccesoModulo.cs`, `wwwroot/app.css`, commit `1fd6270`.

### ADR-018 — Pulido visual centralizado: paleta teal y componentes compartidos

- **Fecha:** 2026-12-18
- **Estado:** Aceptada
- **Contexto:** el MVP ya era funcional, pero las pantallas mezclaban estilos inline repetidos, naranjas heredados y grillas de formulario ad hoc; se priorizo una identidad visual coherente sin tocar logica ni backend.
- **Decision:** centralizar la identidad visual en `Theme/LaVelozTheme.cs` (paleta teal `#0F766E`, acento de marca `#EA580C` solo en logo/avatar, superficies neutras, bordes, estados semanticos, tipografia y `LinesDefault`/`LinesInputs`/`Tertiary`) y en `wwwroot/app.css` (tokens `--lv-*`, layout, cards, toolbars, login, tablas, alertas y responsive). Migrar los formularios base (`ClienteForm`, `ProductoForm`) a `MudGrid`/`MudItem`, reemplazar estilos inline repetidos por clases utilitarias y eliminar colores hardcodeados en Razor. No se modifican bindings, validaciones, rutas, RBAC ni backend.
- **Alternativas:** mantener el naranja original como color primario (competia con botones de accion y alertas); estilizar pantalla por pantalla con CSS aislado (duplicacion e inconsistencia); reescribir componentes con JavaScript (innecesario y fuera del stack).
- **Consecuencias:** las pantallas comparten tema, espaciados y jerarquia visual; los ajustes futuros se hacen en el tema/`app.css`; el acento naranja queda reservado a marca; MudBlazor aporta inputs, selects, alertas y tablas estilizadas globalmente. Queda pendiente la validacion manual y completar dashboards/graficos/exportaciones en Sprint 6.
- **Referencias:** `src/LaVeloz.Web/Theme/LaVelozTheme.cs`, `src/LaVeloz.Web/wwwroot/app.css`, `Components/Shared/ModuloCard.razor`, `Components/Pages/Clientes/ClienteForm.razor`, `Components/Pages/Stock/ProductoForm.razor`, commits `9738347`, `b29ae0b`, `7815763`.

### ADR-019 — Modo oscuro slate automatico segun el sistema

- **Fecha:** 2026-12-21
- **Estado:** Aceptada
- **Contexto:** `MudThemeProvider` aplica la paleta oscura por defecto cuando el sistema operativo esta en oscuro, pero el proyecto solo definia `PaletteLight` y `app.css` tenia tokens/colores claros fijos; el resultado mezclaba controles oscuros con fondos y tarjetas claros o casi negros sin separacion.
- **Decision:** definir `PaletteDark` propia en `LaVelozTheme` (fondo `#263548`, tarjetas `#364A63`, bordes `#556C8E`, barras/inputs `#0F172A`, primario teal `#0D9488`/hover `#14B8A6`, semanticos brillantes y contraste oscuro) y tokens `--lv-*` con bloque `@media (prefers-color-scheme: dark)`. `Routes.razor` consulta `GetSystemDarkModeAsync` en la primera hidratacion y mantiene `@bind-IsDarkMode`; `MainLayout` quita el forzado `Color.Surface` del `MudAppBar`. Los estilos globales y de formularios/tablas/alertas/botones usan los tokens; los unicos hardcodeos restantes son marca/sidebar/login-brand intencionales.
- **Alternativas:** dejar solo la paleta oscura por defecto de MudBlazor (bajo contraste y sin responder a los tokens propios); fijar la app siempre oscura (pierde el modo claro); agregar toggle manual (fuera del alcance pedido). Se eligio seguir automaticamente al SO.
- **Consecuencias:** el modo claro queda igual y el oscuro usa capas diferenciadas en todas las pantallas; el tema se centraliza en `LaVelozTheme` + `app.css`; cualquier color nuevo debe usar tokens. Verificado con Chrome headless en claro/oscuro y cambio de preferencia en vivo.
- **Referencias:** `src/LaVeloz.Web/Theme/LaVelozTheme.cs`, `src/LaVeloz.Web/wwwroot/app.css`, `src/LaVeloz.Web/Components/Routes.razor`, `src/LaVeloz.Web/Components/Layout/MainLayout.razor`, commit `84f1936`.

### ADR-020 — Reapertura manual unica de la caja diaria cerrada

- **Fecha:** 2026-12-21
- **Estado:** Aceptada
- **Contexto:** un cierre accidental o un movimiento de ultima hora dejaba la caja del dia cerrada e inoperable hasta la jornada siguiente; reabrir automaticamente al inicio se habia descartado por auditoria.
- **Decision:** permitir una unica reapertura manual de una caja `Cerrada`, solo si su fecha calendario coincide con el dia actual (mismo criterio UTC usado por `CajaService`), para roles Vendedor y Dueno, mediante boton con confirmacion inline en `/caja`. La transicion de dominio `Caja.Reabrir` conserva `Id`, `MontoInicial`, movimientos y ultimo arqueo declarado como referencia, deja `Estado = Abierta`, y audita `fecha_reapertura` y `usuario_reapertura_id` (FK a `usuario`, `DeleteBehavior.Restrict`). El servicio rechaza caja inexistente/abierta, otro dia, segunda reapertura o existencia de otra caja abierta. El nuevo cierre recalcula y sobrescribe declarados, manteniendo la trazabilidad de la reapertura.
- **Alternativas:** mantener caja cerrada sin reapertura (problema operativo); permitir reaperturas ilimitadas (mayor riesgo de auditoria); limitar a Dueno (menos resolutivo para el cajero). Se eligio una reapertura maxima con auditoria.
- **Consecuencias:** se corrigen cierres accidentales y movimientos de ultima hora sin duplicar/borrar movimientos; tras el segundo cierre la caja ya no puede reabrirse; requiere migracion `AddReaperturaCaja`; reportes y flujos existentes no cambian.
- **Referencias:** `src/LaVeloz.Domain/Entities/Caja.cs`, `src/LaVeloz.Application/Caja/` (`CajaService`, `ReabrirCajaRequest`, `CajaActualDto`), `src/LaVeloz.Infrastructure/Repositories/CajaRepository.cs`, `CajaConfiguration.cs`, migracion `AddReaperturaCaja`, `src/LaVeloz.Web/Components/Pages/Caja/CajaDiaria.razor`.

### ADR-021 — Ingreso de OT sin mecanico asignado (columna nullable reservada para v2.0)

- **Fecha:** 2026-12-22
- **Estado:** Aceptada
- **Contexto:** el negocio indico que en el taller ningun mecanico toma la responsabilidad individual de una OT: el trabajo es responsabilidad de todos. La asignacion de un mecanico responsable se deja para la v2.0 o posterior. La columna `orden_trabajo.mecanico_id` era `NOT NULL` con FK y participaba del alta y de la validacion del ingreso.
- **Decision:**
  - Quitar el select "Mecanico asignado" de `NuevaOt.razor`, la propiedad `MecanicoId` de `CrearOrdenTrabajoRequest` y la validacion `EsMecanicoActivoAsync` en `OrdenTrabajoService.CrearAsync`; la OT se crea con `MecanicoId = null`.
  - Quitar `MecanicoDto` y los metodos `ObtenerMecanicosAsync`/`EsMecanicoActivoAsync` de servicio e interfaz de repositorio (quedan sin uso; se restauran facilmente en v2.0).
  - En `OrdenTrabajo`, `MecanicoId` pasa a `int?` y `Mecanico` a `Usuario?`; en `OrdenTrabajoConfiguration` la relacion queda opcional (`IsRequired(false)`, `DeleteBehavior.Restrict`). Se conserva la columna `mecanico_id`, la FK y el indice para no perder datos ni trabajo futuro.
  - Migracion `MakeMecanicoNullableOrdenTrabajo` solo altera la columna a nullable (no elimina columna ni datos). Seed: `OT-0142`, `OT-0143` y `OT-0144` quedan con `MecanicoId = null`.
  - Los DTOs de resumen/detalle conservan `MecanicoNombre` con fallback `"Sin asignar"` para que panel, seguimiento, presupuesto y entrega sigan funcionando sin cambios.
  - El rol `Mecanico` y el usuario de sesion no se modifican: son autenticacion/RBAC, no asignacion de OT.
- **Alternativas:** eliminar la columna y la FK (perdida de datos y retrabajo en v2.0); dejar `NOT NULL` con un mecanico por defecto (forzaria una asignacion ficticia); quitar tambien las columnas "Mecanico" de las demas pantallas (cambio visual mayor al pedido). Se eligio nullable para preservar la evolucion.
- **Consecuencias:** el alta de OT ya no exige mecanico; las OT nuevas y el seed muestran "Sin asignar" en las pantallas existentes; la asignacion queda reservada para v2.0; no se modifica la maquina de estados ni el cobro.
- **Referencias:** `src/LaVeloz.Domain/Entities/OrdenTrabajo.cs`, `src/LaVeloz.Application/Taller/` (`CrearOrdenTrabajoRequest`, `OrdenTrabajoService`, `OrdenTrabajoDetalleDto`), `src/LaVeloz.Infrastructure/Persistence/Configurations/OrdenTrabajoConfiguration.cs`, `Seed/DbSeeder.cs`, `Repositories/TallerRepository.cs`, migracion `MakeMecanicoNullableOrdenTrabajo`, `src/LaVeloz.Web/Components/Pages/Taller/NuevaOt.razor`.

### ADR-022 — DNI opcional en la ficha de cliente

- **Fecha:** 2026-12-22
- **Estado:** Aceptada
- **Contexto:** el cliente pidio que el DNI no sea obligatorio para guardar una ficha; para contactar alcanza con nombre y telefono, y el DNI suele no estar disponible en el momento del alta.
- **Decision:**
  - `Cliente.Dni` pasa a `string?` y la columna `cliente.dni` a nullable; en `ClienteConfiguration` se quita `IsRequired()` y se mantiene el indice unico `ix_cliente_dni` (PostgreSQL permite multiples `NULL`, por lo que varios clientes sin DNI conviven sin conflicto).
  - En `GuardarClienteRequest` se quita `[Required]` del DNI y se conserva `StringLength(20)`. `ClienteService` normaliza vacio a `null` y solo valida duplicado cuando el DNI fue informado, tanto en alta como en edicion. Nombre y telefono siguen obligatorios.
  - `ClienteDto.Dni` pasa a `string?`; `ClienteRepository` busca por DNI con guarda de `null`; en la UI el campo se muestra como "DNI / CUIT (opcional)" y los listados/selects muestran "—" o solo el nombre cuando no hay DNI.
  - Migracion `MakeDniNullableCliente` solo altera la columna a nullable; los DNI existentes se conservan.
- **Alternativas:** guardar cadena vacia y eliminar el indice unico (peor integridad y rompe el control de duplicados); eliminar el campo DNI (perdida de dato e imposibilidad de volver a usarlo); permitir DNI duplicados (rompe la ficha unica). Se eligio nullable manteniendo unicidad cuando el DNI se informa.
- **Consecuencias:** se pueden crear clientes solo con nombre y telefono; si se carga DNI sigue habiendo control de duplicados; los clientes sin DNI se muestran con "—" en listados y selects.
- **Referencias:** `src/LaVeloz.Domain/Entities/Cliente.cs`, `src/LaVeloz.Application/Clientes/` (`ClienteDto`, `GuardarClienteRequest`, `ClienteService`), `src/LaVeloz.Infrastructure/Persistence/Configurations/ClienteConfiguration.cs`, `Repositories/ClienteRepository.cs`, migracion `MakeDniNullableCliente`, `Components/Pages/Clientes/` y `NuevaOt.razor`/`NuevaVenta.razor`.

### ADR-023 — Desglose de repuestos y mano de obra en entrega y liquidacion de taller

- **Fecha:** 2026-12-22
- **Estado:** Aceptada
- **Contexto:** en la pantalla de entrega y liquidacion se mostraban los importes de repuestos, mano de obra y total a cobrar, pero el cobrador no tenia a mano el detalle de que repuestos se cambiaron ni que trabajos de mano de obra se realizaron para explicar el cobro al cliente.
- **Decision:** en `EntregaOt.razor` agregar debajo de cada importe el desglose en lineas compactas: repuestos asignados como `Cant. × Descripcion — Subtotal` y mano de obra como `Descripcion — Subtotal` (o `Cant. × Descripcion — Subtotal` si la cantidad es mayor a 1). Se reutilizan `OrdenTrabajoDetalleDto.Repuestos` y los items `ManoObra` del presupuesto de referencia ya incluido en el DTO; cuando no hay items se muestra "Sin repuestos asignados" o "Sin mano de obra registrada". El mismo desglose se muestra en la tarjeta de OT ya entregada. Se agregan solo estilos `.lv-detail-lines`/`.lv-detail-line` en `app.css`; no se toca el calculo de totales ni la logica de cobro.
- **Alternativas:** crear un endpoint/DTO nuevo de desglose (innecesario: los datos ya estaban en el detalle de la OT); ampliar solo la tabla existente de repuestos (no cubria la mano de obra); exportar un PDF al cliente (fuera del alcance). Se eligio extender la UI reutilizando los DTOs actuales.
- **Consecuencias:** el cobrador ve el detalle antes de confirmar el cobro y tambien en el resumen posterior; no hay migraciones ni cambios de contrato; si en el futuro cambia el criterio de seleccion del presupuesto que define los totales, conviene unificar ese criterio en el DTO.
- **Referencias:** `src/LaVeloz.Web/Components/Pages/Taller/EntregaOt.razor`, `src/LaVeloz.Application/Taller/OrdenTrabajoDetalleDto.cs`, `OrdenTrabajoService.cs`, `src/LaVeloz.Web/wwwroot/app.css`.

### ADR-024 — Detalle de movimientos de caja bajo demanda en dialogo

- **Fecha:** 2026-12-22
- **Estado:** Aceptada
- **Contexto:** en Caja diaria los movimientos mostraban hora, concepto, origen, medio, importe y usuario, pero no el detalle de los productos vendidos ni de la OT cobrada (repuestos y mano de obra), informacion que el cobrador necesita para explicar cada ingreso.
- **Decision:**
  - Hacer clickeables las filas de "Movimientos de la jornada" en `CajaDiaria.razor` (`MudTable.OnRowClick`) y abrir un `MudDialog` (`DetalleMovimientoDialog`) con los datos del movimiento y su desglose.
  - Agregar `ICajaService.ObtenerDetalleMovimientoAsync(int movimientoId)` y el DTO `MovimientoCajaDetalleDto` (datos del movimiento + `Items` + `ManoObra` + observacion). El servicio resuelve el detalle con `OrigenTipo` + `OrigenReferencia`: `VentaMostrador` busca la `Venta` por codigo y devuelve productos (descripcion, cantidad, precio unitario, subtotal) y cliente; `CobroTaller` busca la `OrdenTrabajo` por codigo y devuelve cliente, bicicleta, repuestos asignados y mano de obra del presupuesto de referencia (mismo criterio `RequierePresupuesto`/`Aprobado` que la liquidacion); movimientos manuales o referencias inexistentes devuelven solo los datos del movimiento y una observacion informativa.
  - `CajaRepository` agrega consultas de lectura `ObtenerMovimientoAsync`, `ObtenerVentaPorCodigoAsync` y `ObtenerOrdenPorCodigoAsync`; no se agregan columnas, FKs ni migraciones, y no se modifica la creacion de movimientos ni el cierre de caja.
  - El dialogo muestra hora, medio de pago, usuario, importe, cliente/bicicleta y tablas de productos, repuestos y mano de obra; las filas clickeables usan cursor pointer (`.lv-clickable-rows`).
- **Alternativas:** precargar el detalle de todos los movimientos en `CajaActualDto` (mas consultas y payload en cada carga); agregar FKs `venta_id`/`orden_trabajo_id` en `MovimientoCaja` (migracion y cambios en creacion/seed innecesarios porque los codigos son unicos); navegar a la pantalla de venta/OT (mas pasos para el cajero). Se eligio carga bajo demanda usando la referencia existente.
- **Consecuencias:** la pantalla de caja mantiene una carga liviana y el detalle se consulta solo al hacer clic; movimientos historicos sin comprobante asociado (por ejemplo los del seed `V-2281`/`OT-0139`) muestran un aviso en lugar de fallar; si se agregan nuevos origenes de movimiento habra que extender el mapeo del servicio y del dialogo.
- **Referencias:** `src/LaVeloz.Application/Caja/` (`ICajaService`, `CajaService`, `ICajaRepository`, `MovimientoCajaDetalleDto`, `MovimientoCajaDetalleItemDto`), `src/LaVeloz.Infrastructure/Repositories/CajaRepository.cs`, `src/LaVeloz.Web/Components/Pages/Caja/CajaDiaria.razor`, `DetalleMovimientoDialog.razor`, `wwwroot/app.css`.

### ADR-025 - Concurrencia con bloqueos FOR UPDATE y contadores transaccionales

- **Fecha:** 2026-12-23
- **Estado:** Aceptada
- **Contexto:** H-02 y H-07 del informe de revision: ventas, repuestos, ajustes, liquidaciones y caja podian pisarse bajo concurrencia; los codigos `V-XXXX`/`OT-XXXX` se generaban leyendo todos los registros y calculando el maximo, y los errores de unicidad podian llegar sin manejar a la UI.
- **Decision:**
  - Las operaciones criticas se ejecutan en una transaccion explicita dentro del repositorio y bloquean las filas necesarias con `SELECT ... FOR UPDATE`: venta (caja abierta y productos ordenados por id), asignar/quitar repuesto (OT y producto), ajuste de stock (producto), liquidacion (OT y caja abierta) y caja (movimiento, cierre y reapertura).
  - Se fija un orden de bloqueo consistente (caja -> productos ordenados; OT -> producto; OT -> caja abierta) para evitar deadlocks.
  - Se agrega la tabla `contador_codigo` con `UPDATE ... RETURNING ultimo` dentro de la misma transaccion que crea la venta u OT. La migracion `AddContadorCodigo` inicializa los contadores con el maximo existente y el seed los sincroniza.
  - Se agrega `ConflictoDatosException` en Application: los repositorios traducen `DbUpdateException` de unicidad y los servicios lo devuelven como `Result.Fallo` con mensaje de negocio.
- **Alternativas:** tokens de concurrencia optimistas (`xmin`) con reintentos (mas cambios en entidades y reintentos de UI); aislamiento serializable (mas errores de serializacion a manejar); secuencias PostgreSQL (simples pero dejan huecos por rollback); mantener generacion por maximo (sigue siendo propensa a colisiones). Se eligio bloqueo pesimista por operacion y contador transaccional sin huecos.
- **Consecuencias:** las operaciones simultaneas se serializan solo sobre las filas afectadas; una venta no puede sobregirar stock, una OT no se cobra dos veces y no se registran movimientos despues de cerrar caja. Los tests de concurrencia cubren venta/stock, doble liquidacion, cierre con venta, apertura simultanea y correlatividad de codigos. La contencion es aceptable para un comercio minorista de un solo local.
- **Referencias:** `VentaRepository.cs`, `TallerRepository.cs`, `CajaRepository.cs`, `InventarioRepository.cs`, `ContadorCodigoStore.cs`, migracion `AddContadorCodigo`, `tests/LaVeloz.Tests/Application/ConcurrenciaTests.cs`.

### ADR-026 - Salud real, migraciones controladas y despliegue en contenedor

- **Fecha:** 2026-12-23
- **Estado:** Aceptada
- **Contexto:** H-05 del informe de revision: `/health` solo verificaba conexion a PostgreSQL, el seed ocultaba fallas de esquema, no habia Dockerfile de la aplicacion ni politica explicita para aplicar migraciones en despliegue y no se configuraban cabeceras reenviadas detras de un proxy.
- **Decision:**
  - Separar salud en `/health/live` (proceso vivo) y `/health/ready` (PostgreSQL responde + esquema con migraciones al dia); `/health` se mantiene como alias de readiness. El chequeo de esquema consulta migraciones pendientes via `IDbContextFactory<AppDbContext>`.
  - Migraciones controladas por configuracion `Database:ApplyMigrationsOnStartup` (env `Database__ApplyMigrationsOnStartup`): deshabilitado por defecto en desarrollo; habilitado en Docker Compose. Si la migracion falla, el arranque se aborta.
  - Imagen multi-stage .NET 10 (`Dockerfile`) sin secretos, usuario no root, puerto interno 8080 y `docker-compose.yml` con `app` + `db`, `depends_on: service_healthy`, healthcheck contra `/health/ready` y puerto publicado solo en localhost hasta resolver H-01.
  - `UseForwardedHeaders` para `X-Forwarded-For`/`X-Forwarded-Proto` con proxies confiables configurables (`Proxy:KnownProxies`), cookie `Secure` obligatoria fuera de Development.
- **Alternativas:** mantener `AddNpgSql` como unico health (no detecta esquema incompleto); aplicar migraciones siempre al iniciar (riesgoso en entornos con varios replicas); ejecutar `dotnet ef` manualmente en cada despliegue (mas fragil para un contenedor unico); confiar en todas las cabeceras reenviadas (riesgo de spoofing).
- **Consecuencias:** el contenedor no se reporta listo con base sin migrar; el despliegue local con Compose aplica migraciones y valida salud real; la app queda preparada para proxy/HTTPS. H-01 sigue siendo requisito antes de exponer la demo/seed fuera de localhost.
- **Referencias:** `Web/Program.cs`, `Infrastructure/Health/EsquemaHealthCheck.cs`, `Infrastructure/DependencyInjection.cs`, `Dockerfile`, `.dockerignore`, `docker-compose.yml`, `appsettings.json`, `tests/LaVeloz.Tests/Infrastructure/HealthCheckTests.cs`.

### ADR-027 - Deuda arquitectonica aceptada: logica transaccional en repositorios

- **Fecha:** 2026-12-28
- **Estado:** Aceptada
- **Contexto:** H-09 del informe de revision: las operaciones con transacciones y bloqueos (`FOR UPDATE`) viven en `Infrastructure/Repositories` (por ejemplo `TallerRepository`, `VentaRepository`, `CajaRepository`), mientras `Application` valida y mapea y `Domain` concentra estado y calculos. Es un enfoque de *transaction script* y no un repositorio/Unit of Work clasico.
- **Decision:**
  - Se acepta y documenta como deuda arquitectonica consciente del MVP para no refactorizar en plena operacion.
  - Las reglas de negocio puras siguen en `Domain` (maquinas de estado, totales de OT, disponibilidad de producto); las transacciones y bloqueos quedan en el repositorio que ejecuta el caso de uso completo.
  - No se agregan nuevas reglas de negocio en `Application` ni en `Web`; cualquier flujo nuevo debe reutilizar metodos de dominio y agregar tests de servicio/integracion.
  - Criterio para revisar la decision: aparicion de API publica/multiples clientes, mas de una instancia de aplicacion, procesos en background o necesidad de reutilizar la misma transaccion entre varios servicios.
- **Alternativas:** introducir Unit of Work y repositorios genericos ahora (mayor riesgo y tiempo sin beneficio operativo inmediato); mover toda la logica transaccional a Application (requiere exponer EF Core o abstraer transacciones); dejar la deuda sin documentar (dificil de explicar en mantenimiento). Se eligio documentar y acotar.
- **Consecuencias:** el codigo sigue siendo directo y testeable de punta a punta con PostgreSQL real; los repositorios grandes (`TallerRepository`) deben mantenerse con tests y sin duplicar reglas ya centralizadas en Domain. Un refactor futuro sera posible con la suite actual como red de seguridad.
- **Referencias:** `docs/11-informe-implementacion-v1.0.md` (H-09), `src/LaVeloz.Infrastructure/Repositories/`, `src/LaVeloz.Application/`, `src/LaVeloz.Domain/`, ADR-025.

### ADR-028 - Costos historicos, Balance General y paleta de graficos

- **Fecha:** 2026-12-28
- **Estado:** Aceptada e implementada (Sprint 17, 2026-12-29)
- **Contexto:** se definieron tres mejoras para cerrar la v1.0: usar el costo de productos en un informe de ganancia neta, guardar el costo historico de lo vendido/usado y diferenciar visualmente las barras de participacion por sector.
- **Decision:**
  - **Precio de costo:** `Producto.PrecioCosto`, el formulario y la columna en base ya existen. Se agrega `PrecioCostoUnitario` como snapshot en `VentaItem` y `OrdenTrabajoRepuesto` para que el costo historico no cambie si luego se edita el producto; se completa al vender/asignar y se backfillea desde el costo actual del producto en la migracion. Se mostrara el costo en el catalogo y se recordara cargar costos reales (varios productos seed estan en cero).
  - **Balance General (`/informes/balance`, solo Dueno):** base devengada. Ingresos operativos = ventas de mostrador (`Venta.Total`) + OTs entregadas (repuestos + mano de obra con la regla unica de `OrdenTrabajo`). Costo de repuestos (COGS) = `VentaItem.Cantidad * PrecioCostoUnitario` + `OrdenTrabajoRepuesto.Cantidad * PrecioCostoUnitario` de OTs entregadas. Ganancia bruta = ingresos - COGS. Egresos operativos = `MovimientoCaja` Egreso con origen `Gasto` u `Otro`; `Retiro` se muestra aparte y no reduce la ganancia por ser retiro del dueno. Ganancia neta operativa = ganancia bruta - egresos operativos, rotulada como "antes de sueldos e impuestos". Se incluye detalle de costo de repuestos por producto/origen.
  - **Periodos:** semana calendario, mes calendario, ano calendario y rango personalizado; el grafico agrupa por dia/semana/mes segun el periodo (SVG/CSS nativo, sin Python ni librerias de graficos).
  - **Compras de stock en v1.0:** el ingreso de mercaderia se registra por ajuste de stock, no como `Gasto` de caja, para evitar doble conteo con COGS. Si en el futuro se agrega un origen `Compra`, debera excluirse de los egresos operativos del balance.
  - **Colores de graficos:** fondo de barra neutro (`--lv-chart-track`) y tokens por rubro (`--lv-chart-1` teal mano de obra, `--lv-chart-2` ambar repuestos, `--lv-chart-3` azul mostrador) en claro/oscuro; leyenda y contraste; misma paleta para Balance y Direccion.
- **Alternativas:** usar el costo actual del producto (distorsiona historicos); calcular el balance por caja cobrada (desalinea COGS con ventas/OT); restar `Retiro` como gasto (mezcla distribucion del dueno con resultado); agregar Python/Chart.js (innecesario para graficos simples y suma otra tecnologia al despliegue).
- **Consecuencias:** requiere migracion `AddCostoSnapshot` y backfill; los productos con costo cero daran margen inflado hasta cargar su costo real. El balance sera consistente con `PorSector` y `Balance` reutilizara dominio y snapshots. La UI de reportes suma `/informes/balance` con exportacion CSV e impresion PDF reutilizando los servicios existentes.
- **Referencias:** `docs/08` (Sprint 17 implementado), `docs/11`, `Domain/Entities/VentaItem.cs`, `OrdenTrabajoRepuesto.cs`, `Producto.cs`, `Application/Reportes/BalanceService.cs`, `Infrastructure/Repositories/BalanceRepository.cs`, `Web/Components/Pages/Informes/Balance.razor`, `Web/Components/Pages/Informes/PorSector.razor`, `wwwroot/app.css`.
- **Actualizacion Sprint 18 (ADR-029):** el seed ya carga costo y precio de los 8 productos y se retiro el aviso de margen inflado por costos en cero.

### ADR-029 - Panel PDF con QuestPDF, desglose por medio de pago y seed completo

- **Fecha:** 2026-12-29
- **Estado:** Aceptada e implementada (Sprint 18)
- **Contexto:** se pidio un panel descargable en PDF con tres graficos circulares (origen de ingresos, medios de pago y resultado operativo), completar costos/precios del seed para una base limpia y retirar el aviso de margen inflado del Balance.
- **Decision:**
  - **PDF:** se usa **QuestPDF** en `LaVeloz.Application` para generar un PDF A4 real descargable (sin pasar por el dialogo de impresion del navegador). Se fija `LicenseType.Community`; los graficos son tortas SVG generadas por codigo con la misma paleta de la app. El Dockerfile instala `libfontconfig1` y `fonts-dejavu-core` para SkiaSharp/QuestPDF en Linux.
  - **Tres tortas:** (1) ingresos por origen (mano de obra, repuestos taller, mostrador); (2) ingresos por medio de pago (Efectivo, Tarjeta, Transferencia y `Sin especificar` si falta el movimiento de cobro de una OT); (3) resultado operativo con Costo de repuestos + Egresos operativos + Ganancia neta final, mostrando los ingresos operativos totales como titulo/KPI. Si la ganancia neta es negativa se grafican solo COGS + egresos y el resultado negativo se informa en rojo (no puede ser una porcion).
  - **Medio de pago de OTs:** la OT no guarda `MedioPago`; se obtiene del `MovimientoCaja` Ingreso/`CobroTaller` enlazado por `OrigenReferencia = Codigo`. Las ventas usan `Venta.MedioPago`. Queda preparado para sumar debito/credito cuando se amplie el enum `MedioPago`.
  - **Grafico de evolucion de `/informes/balance`:** se mantiene de barras (decision explicita del desarrollador); solo el panel PDF usa tortas.
  - **Seed:** se completan costos y precios de los 8 productos con valores estimados realistas (ver `docs/07` y `DbSeeder`); el seed se valida en tests (`PrecioCosto > 0`, `PrecioVenta > PrecioCosto`). Se reinicia la BD de desarrollo desde cero con `docker compose down -v` + `up -d --build`.
  - **Aviso de costos en cero:** se retira del Balance y se elimina `HayCostosCero` del DTO/servicio/tests.
- **Alternativas:** PDF a mano sin librerias (mas codigo y layout fijo); pagina imprimible con guardar como PDF (no es descarga directa); graficar Ingresos totales como porcion junto a costos/ganancia (no suman 100%).
- **Consecuencias:** el reporte suma un endpoint autenticado (`Dueno`) `/export/informes/balance-panel.pdf` y un boton en Balance; agregar una dependencia NuGet y paquetes de fuentes en la imagen. La base de desarrollo queda limpia con todos los importes cargados para probar ventas, taller, CSVs y PDF.
- **Referencias:** `docs/08` (Sprint 18), `docs/07`, `src/LaVeloz.Application/Reportes/BalancePanelPdfService.cs`, `Web/Exportacion/ExportEndpoints.cs`, `Web/Components/Pages/Informes/Balance.razor`, `Dockerfile`, `Infrastructure/Persistence/Seed/DbSeeder.cs`.