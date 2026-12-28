# Proyecto: Sistema de Informacion Integral - Bicicleteria "La Veloz"

Este repositorio contiene la documentacion funcional, de negocio, de diseno UI/UX y de arquitectura de datos para el **Sistema de Gestion Integral de Bicicleteria "La Veloz"** (Sunchales, Santa Fe, Argentina).

Toda la informacion contenida en los documentos PDF originales del proyecto (`PBLV-export.pdf` y `La_Veloz_Prototipos.pdf`) ha sido extraida, estructurada y formalizada en archivos Markdown dentro del directorio `docs/` para que modelos de lenguaje (LLMs), agentes de programacion y desarrolladores puedan consultar e implementar el sistema sin necesidad de procesar archivos PDF ni imagenes.

---

## 1. Resumen Ejecutivo del Sistema

- **Organizacion:** Bicicleteria "La Veloz" (Comercio minorista de bicicletas, repuestos, accesorios e indumentaria + Taller mecanico especializado).
- **Ubicacion:** Sunchales, Provincia de Santa Fe, Argentina (Radio de influencia: 40-50 km).
- **Condicion Fiscal:** Monotributista (ARCA / AFIP).
- **Objetivo del Sistema:** Reemplazar las fichas manuales en papel del taller, el control visual de stock y la planilla Excel aislada de caja por un sistema web centralizado con trazabilidad completa en tiempo real entre **Taller**, **Mostrador/Ventas**, **Stock/Compras**, **Clientes**, **Caja Diaria** y **Reportes Directivos**.
- **Roles del Sistema (4 perfiles operativos):**
  1. `Mecanico / Taller` (Usuario demo: Juan Perez - `JP`)
  2. `Vendedor / Cajero` (Usuario demo: Lucia Gomez - `lgomez` / `LG`)
  3. `Compras y Stock` (Usuario demo: Martin Ruiz - `MR`)
  4. `Dueno / Administrador` (Usuario demo: Administrador - `AD`, con acceso gerencial y acceso total a los 3 modulos operativos)

---

## 2. Indice de Documentacion Tecnica (`docs/`)

Este proyecto es una implementacion real para un negocio en operacion (no un prototipo academico). Para abordar cualquier tarea de desarrollo, diseno de base de datos, construccion de APIs, maquetacion frontend o documentacion tecnica, consulta los siguientes documentos segun la necesidad:

| Archivo | Contenido Principal | Cuando consultarlo |
| :--- | :--- | :--- |
| [`docs/00-alcance-mvp-v1.md`](docs/00-alcance-mvp-v1.md) | **Recorte funcional y prioridades de la Versión 1.0 (MVP)**: define qué módulos entran ahora (`Taller`, `Stock`, `Caja/Reportes`), cuáles se difieren a v2.0 y el orden de Sprints. | **SIEMPRE antes de crear entidades, servicios o pantallas**, para respetar el alcance priorizado de la v1.0 sin implementar módulos diferidos. |
| [`docs/01-contexto-negocio-y-politicas.md`](docs/01-contexto-negocio-y-politicas.md) | Ficha del negocio, historia, modelo de negocio, alcance de servicios, organigrama completo, **politicas comerciales/taller/administrativas**, marco legal (Ley 24.240, ARCA/AFIP, CCyC Art. 1340), glosario y las 51 preguntas/respuestas del cuestionario de relevamiento. | Al implementar reglas de negocio, validaciones legales/fiscales o redactar documentacion funcional/tecnica. |
| [`docs/02-procesos-asis-y-problematicas.md`](docs/02-procesos-asis-y-problematicas.md) | Relevamiento de los **5 procesos actuales (AS-IS)** con sus **diagramas BPMN traducidos a Mermaid**, puntos de dolor, las **9 problematicas** diagnosticadas y los objetivos generales y especificos del sistema. | Al analizar flujos de trabajo, comparar AS-IS vs. TO-BE o disenar casos de uso y diagramas de procesos. |
| [`docs/03-requerimientos-e-historias-de-usuario.md`](docs/03-requerimientos-e-historias-de-usuario.md) | **Requerimientos Funcionales Globales (`RG1` a `RG7`)**, **Requerimientos Detallados (`RD1.1` a `RD7.8`)**, **Matriz de Trazabilidad**, **Requerimientos No Funcionales (`RNF1` a `RNF9`)** y las **26 Historias de Usuario (`HU1.1` a `HU6.7`)** con sus criterios de aceptacion exactos. | Al desarrollar endpoints, logica de dominio, validaciones de formularios y pruebas de aceptacion (QA/Testing). |
| [`docs/04-sistema-diseno-y-roles.md`](docs/04-sistema-diseno-y-roles.md) | **Design System extraido de Figma**: paleta de colores hexadecimal, tipografia, layout general (Sidebar + Topbar + Cards + Tablas + Badges), componentes UI y **Matriz de Navegacion y Permisos por Rol**. | Al configurar el tema visual en MudBlazor (colores/tipografia), layout principal, rutas protegidas (RBAC) y barra lateral de navegacion. |
| [`docs/05-especificacion-pantallas-ui.md`](docs/05-especificacion-pantallas-ui.md) | **Especificacion pantalla por pantalla de las 32 vistas del prototipo Figma** (Paginas 1 a 32): ruta, rol, HU asociada, KPIs, filtros, campos de formulario exactos, columnas de tablas, banners de alerta/validacion y botones de accion. | Al programar cualquiera de las 32 pantallas del frontend o definir los contratos de datos (DTOs) que alimentan cada vista. |
| [`docs/06-modelo-datos-y-reglas-negocio.md`](docs/06-modelo-datos-y-reglas-negocio.md) | **Diagrama Entidad-Relacion (DER en Mermaid)**, diccionario detallado de todas las tablas/entidades, **maquinas de estado** (Ordenes de Trabajo, Ordenes de Compra, Stock, Caja) y **formulas/reglas de negocio exactas**. | Al crear migraciones SQL/ORM, modelos de dominio, servicios transaccionales y triggers de stock/caja. |
| [`docs/07-datos-semilla-prototipos.md`](docs/07-datos-semilla-prototipos.md) | **Dataset completo de prueba (Seed Data)** extraido literalmente de las 32 pantallas (usuarios, clientes, bicicletas, ordenes de trabajo, presupuestos, productos, proveedores, ordenes de compra, ventas, reservas, devoluciones, caja y metricas). | Al poblar la base de datos inicial (`seed`) para que la aplicacion luzca y funcione exactamente igual que en las capturas del prototipo. |
| [`docs/08-bitacora-sprints.md`](docs/08-bitacora-sprints.md) | **Bitacora cronologica por sprint**: objetivo, commits, HUs entregadas, cambios por capa, decisiones, verificacion y pendientes. | Al iniciar una tarea (para ver que se hizo y que falta) y al cerrar cada sprint (para actualizarla). |
| [`docs/09-decisiones-arquitectura.md`](docs/09-decisiones-arquitectura.md) | **Registro de decisiones de arquitectura (ADR)**: contexto, decision, alternativas, consecuencias y referencias. | Antes de proponer cambios de stack, datos, seguridad o alcance; agregar una ADR nueva si se toma una decision relevante. |
| [`docs/10-matriz-trazabilidad-hu.md`](docs/10-matriz-trazabilidad-hu.md) | **Matriz de trazabilidad**: cada HU/RNF con estado, funcionalidad implementada, rutas/pantallas, capas/archivos, verificacion y commits; ademas HUs pendientes, diferidas y estado de pantallas. | Para saber exactamente que HU esta implementada, parcial, pendiente o diferida y donde buscar su codigo. |
| [`docs/11-informe-implementacion-v1.0.md`](docs/11-informe-implementacion-v1.0.md) | **Informe de revision tecnica de la v1.0 en desarrollo**: fortalezas, hallazgos priorizados (seguridad, concurrencia, fechas, salud, validaciones, redundancia), disparidades documentacion-implementacion, camino recomendado y checklist de cierre. | Antes de corregir deuda tecnica, endurecer seguridad, tocar concurrencia/fechas o cerrar la v1.0; el desarrollador pedira corregir estos puntos de a uno. |

---

## 3. Mapa Rapido de Epicas e Historias de Usuario

- **RG1 - Gestion Integral del Taller y Reparaciones**
  - `HU1.1`: Registro de Ingreso de Rodados al Taller (Pantalla Pag. 6)
  - `HU1.2`: Emision y Aprobacion de Presupuestos (Pantalla Pag. 7)
  - `HU1.3`: Asignacion de Repuestos y Seguimiento de Estado (Pantalla Pag. 8)
  - `HU1.4`: Entrega y Liquidacion de Servicios de Taller (Pantalla Pag. 15)
- **RG2 - Gestion de Inventario, Productos y Repuestos**
  - `HU2.1`: Alta y Catalogo Unificado de Productos (Pantalla Pag. 19)
  - `HU2.2`: Descuento Automatico de Stock en Tiempo Real (Pantalla Pag. 10)
  - `HU2.3`: Gestion de Alertas y Stock Minimo (Pantalla Pag. 20)
  - `HU2.4`: Auditoria y Ajustes Manuales de Inventario (Pantalla Pag. 29)
- **RG3 - Gestion Comercial de Ventas y Devoluciones**
  - `HU3.1`: Registro de Venta Presencial y Medios de Pago (Pantalla Pag. 12)
  - `HU3.2`: Registro de Senas y Reservas de Productos (Pantalla Pag. 13)
  - `HU3.3`: Gestion Integral de Devoluciones (Pantalla Pag. 14)
  - `HU3.4`: Consulta e Historial de Operaciones Comerciales (Pantalla Pag. 28)
- **RG4 - Gestion Centralizada de Clientes y Trazabilidad**
  - `HU4.1`: Alta y Actualizacion de Ficha de Cliente (Pantalla Pag. 16)
  - `HU4.2`: Asociacion y Registro de Rodados por Cliente (Pantalla Pag. 9)
  - `HU4.3`: Consulta de Historial de Compras y Servicios (Pantalla Pag. 17)
  - `HU4.4`: Gestion de Cuentas Corrientes y Saldos Pendientes (Pantalla Pag. 18)
- **RG5 - Gestion de Compras y Abastecimiento**
  - `HU5.1`: Administracion de Proveedores (Pantalla Pag. 21)
  - `HU5.2`: Generacion y Emision de Ordenes de Compra (Pantalla Pag. 22)
  - `HU5.3`: Recepcion de Mercaderia e Impacto Directo en Stock (Pantalla Pag. 23)
  - `HU5.4`: Seguimiento e Historial de Pedidos de Compra (Pantalla Pag. 24)
- **RG6 / RG7 - Gestion de Caja, Finanzas y Reportes Estadisticos**
  - `HU6.1`: Apertura, Control de Movimientos y Cierre de Caja (Pantalla Pag. 11)
  - `HU6.2`: Reportes Estadisticos y Rendimiento por Unidad de Negocio (Pantalla Pag. 25)
  - `HU6.3`: Analisis de Rotacion de Productos e Inventario (Pantalla Pag. 26)
  - `HU6.4`: Auditoria e Historial de Ventas y Volumenes de Operacion (Pantalla Pag. 27)
  - `HU6.5`: Generacion de Reporte de Deudas y Cobros Pendientes (Pantalla Pag. 30)
  - `HU6.6`: Generacion de Reporte Consolidado de Ingresos (Pantalla Pag. 31)
  - `HU6.7`: Generacion de Reporte Consolidado de Egresos (Pantalla Pag. 32)
- **Pantallas Transversales (Acceso y Dashboards)**
  - Login y Accesos de Demostracion por Rol (`RNF1` - Pantalla Pag. 1)
  - Panel del Taller (Pantalla Pag. 2)
  - Panel de Ventas y Caja (Pantalla Pag. 3)
  - Panel de Stock y Compras (Pantalla Pag. 4)
  - Panel General del Negocio / Direccion (Pantalla Pag. 5)

---

## 4. Stack Tecnologico y Arquitectura Definida

No introducir librerias, frameworks ni motores alternativos sin consultar previamente al desarrollador:

- **Plataforma y Lenguaje:** .NET 10 (LTS) con C#. Es el SDK instalado en la maquina de desarrollo (`10.0.401`); .NET 8 salio de soporte en noviembre de 2026 y .NET 9 era STS, por lo que no deben usarse como target.
- **Arquitectura:** Monolito Modular / En Capas dividido en 4 proyectos dentro de la solucion (`LaVeloz.sln`):
  1. `LaVeloz.Domain`: Entidades de negocio, enums de estado, reglas de dominio e interfaces base. Sin dependencias externas.
  2. `LaVeloz.Application`: Casos de uso / Servicios de aplicacion, DTOs, validaciones e interfaces de persistencia.
  3. `LaVeloz.Infrastructure`: `AppDbContext` (Entity Framework Core), configuraciones Fluent API, migraciones y carga de datos semilla (`Seed`).
  4. `LaVeloz.Web`: Interfaz de usuario web e inyeccion de dependencias (`Program.cs`).
- **Frontend Web:** **Blazor Web App (Interactive Server)** con un unico render mode global (`InteractiveServer`) + **MudBlazor** (ultima version estable compatible con `net10.0`) para componentes de interfaz (tablas, formularios, modales, badges y notificaciones), adaptando la paleta de colores y layout definidos en `docs/04-sistema-diseno-y-roles.md`. Cultura `es-AR` para formateo de montos (`$ 618.450`). Evitar JavaScript personalizado salvo estricta necesidad.
- **Base de Datos y ORM:** **PostgreSQL** con **Entity Framework Core** (`Npgsql.EntityFrameworkCore.PostgreSQL`), enfoque Code-First con migraciones controladas.
  - **Convenciones EF Core:** `UseSnakeCaseNamingConvention()` (`EFCore.NamingConventions`) para que las tablas/columnas coincidan con el DER de `docs/06`; propiedades `decimal` con `HasPrecision(12,2)` (`numeric(12,2)`); timestamps en UTC (`timestamptz`); seed idempotente (solo inserta si la tabla/BD esta vacia).
  - **Ciclo de vida de `DbContext` en Blazor Server:** registrar `AddDbContextFactory<AppDbContext>()` y crear contextos de vida corta por operacion dentro de servicios `Scoped`. Nunca registrar `DbContext` como Singleton ni capturarlo en componentes/servicios de larga vida (el circuit de Blazor vive toda la sesion y `DbContext` no es thread-safe).
  - **Migraciones:** viven en `LaVeloz.Infrastructure`; el proyecto startup para `dotnet ef` es `LaVeloz.Web`; el design-time factory lee la cadena de conexion desde variable de entorno.
- **Autenticacion y RBAC:** usar **ASP.NET Core Cookie Authentication** + `PasswordHasher<T>` (nunca sesiones ni hashing propios); login en SSR estatico y `AuthorizeRouteView` para proteger rutas y menus por rol. Definir esto antes del layout/routing.
- **Infraestructura y Despliegue (Docker 24/7):** El proyecto se desplegara a futuro en contenedores Docker sobre un servidor remoto Linux. Por lo tanto, desde el dia uno:
  - Toda configuracion sensible (cadenas de conexion, credenciales) debe leerse por variables de entorno (`ConnectionStrings__DefaultConnection`), nunca hardcodeada. En desarrollo local usar `.env` (ignorado por Git) + `.env.example` versionado, o `dotnet user-secrets`; nunca commitear secretos.
  - PostgreSQL en Docker Compose con **tag de version fijo** (no `latest`), volumen nombrado para persistencia, healthcheck `pg_isready` y `depends_on: condition: service_healthy`.
  - La aplicacion debe mantenerse *stateless* (sin guardar archivos en carpetas locales efimeras del contenedor).
  - Healthcheck real de dependencias con `AddHealthChecks().AddNpgSql(...)` y `MapHealthChecks("/health")` (opcional separar `/health/live` y `/health/ready`), no un endpoint que devuelva texto fijo.
- **Control de versiones:** repositorio Git inicializado con rama `main`. El primer commit contiene solo documentacion (`AGENTS.md` y `docs/`). No commitear `bin/`, `obj/`, `.env`, secretos ni archivos locales del IDE.

---

## 5. Jerarquia de Prioridades (Reglas Inviolables para el Agente)

Toda accion, generacion de codigo o propuesta tecnica debe respetar estrictamente este orden de prioridad:

1. **Prioridad 1 — Aprendizaje del Desarrollador (Maxima prioridad):**
   - El desarrollador es estudiante de Analisis de Sistemas con base en POO, C#, arquitectura en capas y SQL, que esta aprendiendo **Blazor**, **PostgreSQL** y **Docker** sobre la marcha. **No escribira codigo manualmente en esta etapa**, sino que dirigira, leera y auditara cada pieza generada.
   - No optimizar por velocidad ni generar codigo masivo de golpe. Explicar de forma clara y tecnica *que* se va a hacer antes de hacerlo, *por que* se eligio esa solucion y *como* se conectan las piezas (ej. inyeccion de dependencias, ciclo de vida de Blazor, traduccion de LINQ a SQL).
   - Incluir comentarios didacticos en español en partes clave del codigo donde aparezcan patrones nuevos de .NET, Blazor o EF Core.
2. **Prioridad 2 — Calidad Tecnica y Buenas Practicas:**
   - Codigo limpio, desacoplado, tipado fuerte, manejo adecuado de excepciones, validaciones claras y respeto estricto por la separacion de responsabilidades entre capas (nunca exponer entidades de `Domain` directamente en las vistas de `Web`, usar DTOs). Nada de atajos ni parches rapidos.
3. **Prioridad 3 — Transparencia y Control Paso a Paso:**
   - Trabajar exclusivamente mediante **cortes verticales pequeños** (una funcionalidad completa de punta a punta por vez).
   - Antes de crear o modificar archivos, presentar un breve plan de accion y esperar confirmacion si el cambio abarca multiples capas.
   - Al finalizar cada paso, indicar exactamente como compilar, ejecutar y probar en el navegador para verificar que funciona.
4. **Prioridad 4 — Flexibilidad de Alcance (El Desarrollador Define el MVP):**
   - La documentacion en `docs/` refleja el sistema completo relevado en Confluence, pero **no todo se implementara en la primera version**.
   - El desarrollador decidira que modulos o historias de usuario entran en el MVP, cuales se simplifican y cuales se posponen. Nunca implementar funcionalidades no solicitadas "por adelantado".

---

## 6. Protocolo de Ejecucion por Tarea

Cada vez que el desarrollador pida avanzar con un paso o modulo, seguir este flujo:
1. **Propuesta breve:** Explicar que capas y archivos se van a crear/modificar y cual es el concepto tecnico principal involucrado.
2. **Implementacion incremental:** Generar codigo limpio, bien estructurado y comentado en español en los puntos clave.
3. **Resumen de aprendizaje + Verificacion:** Explicar brevemente como fluyen los datos en lo que se acaba de construir y detallar los pasos concretos para compilar, aplicar migraciones (si corresponde) y probar la pantalla en el navegador.

---

## 7. Estado Actual del Proyecto

- **Ultimo sprint cerrado:** Sprint 5 (Caja diaria HU6.1, venta simple HU3.1 simplificada, reportes HU6.2/HU6.3/HU6.6/HU6.7). Con esto queda implementada toda la funcionalidad priorizada de la v1.0.
- **Implementado acumulado (Sprints 0-5):** RNF1, HU4.1, HU4.2 (parcial), HU1.1-HU1.4, HU2.1-HU2.4, HU3.1 simplificada, HU6.1, HU6.2 esencial, HU6.3 esencial, HU6.6 y HU6.7. Base de datos con 14 entidades + `contador_codigo` y seed idempotente.
- **Sprint en curso:** Sprint 6 — Mejoras UI/UX. Entregado: navegacion agrupada (sidebar colapsable + Home con `ModuloCard`), tema teal claro centralizado, modo oscuro slate automatico por sistema (ADR-019), estilos globales, pulido de layout/login/home, formularios `MudGrid`, tablas/acciones y limpieza de estilos inline. Ajuste posterior: reapertura manual unica de caja cerrada del dia actual para Vendedor/Dueno con auditoria y confirmacion (ADR-020, migracion `AddReaperturaCaja`). Pendientes: dashboards Pag. 3-5, graficos/exportaciones, accesibilidad y validacion manual.
- **Sprint 7 — Tests:** base inicial entregada en `tests/LaVeloz.Tests` (xUnit, PostgreSQL real `laveloz_test`): dominio, servicios, repositorios, reportes, auth y seed.
- **Sprint 8 — H-03 resuelto:** `FechaNegocio` con zona `America/Argentina/Buenos_Aires`, `Caja.FechaOperativa` con unicidad por dia y caja abierta unica, migracion `FixCajaFechaOperativa`, reportes/stock/UI en hora local.
- **Sprint 9 — H-02/H-07 resueltos:** transacciones y bloqueos `FOR UPDATE` en venta, stock, caja y liquidacion; `contador_codigo` transaccional (`AddContadorCodigo`), `ConflictoDatosException` como `Result`, tests de concurrencia. Ver ADR-025.
- **Sprint 10 — H-06 resuelto:** validacion de `Tipo`/`OrigenTipo` en movimientos manuales de caja; Vendedor con Stock en menu; notas de vigencia ADR en docs base.
- **Sprint 11 — H-05 resuelto:** `/health/live` y `/health/ready` con validacion de esquema/migraciones; migraciones controladas por `Database__ApplyMigrationsOnStartup`; `Dockerfile`, `.dockerignore`, `docker-compose.yml` con app+db, forwarded headers y cookie `Secure`; ADR-026.
- **Sprint 12 — H-08 resuelto:** `OrdenTrabajo.ObtenerPresupuestoReferencia()`/`CalcularManoObra()`/`CalcularTotales()` y `Producto.DisponibleParaVenta`/`DisponibleParaTaller` como unica fuente de verdad; servicios, caja, reportes y repositorios reutilizan dominio.
- **Sprint 13 — H-10 resuelto:** `Normalizador` de DNI (digitos) y codigos (trim + mayusculas); migracion `NormalizarDniYCodigos`; paginacion server-side (25/pagina) en Clientes, Catalogo y Movimientos/Auditoria.
- **Sprint 14 — H-09 resuelto:** deuda arquitectonica documentada en ADR-027 (transaction script en repositorios, reglas puras en Domain, guardrails y criterios de refactor).
- **Sprint 15 — Dashboards y graficos nativos:** paginas `/ventas`, `/stock`, `/direccion` con KPIs reales adaptados a v1.0; componente `GraficoBarras` CSS (sin JS/Python) y barras por sector; navegacion/RBAC actualizados.
- **Sprint 16 — Exportaciones CSV e impresion PDF nativa:** endpoints autenticados `/export/informes/*.csv` y `/export/caja.csv` (UTF-8 con BOM, separador `;`), componente `BotonImprimir` (window.print via JS interop) y estilos `@media print`. Suite actual: 69 tests. Binarias `.xlsx`/PDF con libreria quedan para v1.1 salvo pedido.
- **Sprint 17 — Planificado (sin implementar, ADR-028):** snapshot `PrecioCostoUnitario` en `VentaItem`/`OrdenTrabajoRepuesto` (migracion `AddCostoSnapshot`), informe `/informes/balance` base devengada con COGS/egresos/ganancia neta y grafico nativo, y paleta diferenciada de barras por rubro. Ver `docs/08` Sprint 17 y `docs/09` ADR-028.
- **Siguiente foco:** implementar Sprint 17 (costos/balance/colores) y luego accesibilidad + validacion manual final; cerrar con H-01 seguridad/demo antes de exponer/desplegar.
- **Referencias de estado:** `docs/08-bitacora-sprints.md`, `docs/09-decisiones-arquitectura.md` (ADR-017 a ADR-028), `docs/10-matriz-trazabilidad-hu.md`, `docs/11-informe-implementacion-v1.0.md`.
- **Deuda tecnica registrada:** ver `docs/11-informe-implementacion-v1.0.md`. H-02 a H-10 resueltos/documentados. H-01 seguridad/demo queda para el final, como ultimo cambio antes de desplegar; la demo se mantiene intencionalmente solo en entorno local/aislado y no debe exponerse a LAN/Internet sin resolverla.
- **Verificacion:** build sin warnings, migraciones aplicadas (incluidas `FixCajaFechaOperativa`, `AddContadorCodigo` y `NormalizarDniYCodigos`), suite `dotnet test` 69/69 OK contra PostgreSQL `laveloz_test`, `docker compose config/build/up` con `app` y `db` healthy y health 200, pruebas HTTP/SSR por rol y validacion manual del desarrollador. Queda implementar Sprint 17, ampliar tests de UI/endpoints HTTP y validar accesibilidad/exportaciones.