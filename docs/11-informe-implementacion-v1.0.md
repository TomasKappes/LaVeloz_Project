# 11 - Informe de Revision Tecnica de la Implementacion v1.0

> **Fecha:** 2026-12-22
> **Contexto:** implementacion real para Bicicleteria "La Veloz". La demo de acceso por rol se mantiene intencionalmente mientras la aplicacion permanezca en entorno local/aislado para desarrollo y pruebas.
> **Estado:** v1.0 en desarrollo (Sprints 0-18 implementados; restan accesibilidad/validacion manual final y H-01). Este documento es un diagnostico tecnico, no un cierre de version.
> **Alcance:** revision de codigo (`src/`), documentacion (`docs/`) y configuracion del repositorio al 2026-12-22.

---

## 1. Resumen ejecutivo

La v1.0 tiene implementada la funcionalidad priorizada del MVP (Taller, Stock, Caja, Venta simple y Reportes esenciales), con build limpio (0 errores, 0 advertencias), arquitectura en 4 capas, DTOs, EF Core con `IDbContextFactory`, migraciones y RBAC por rutas. El estado funcional es bueno.

Los principales riesgos detectados no son de estructura sino de **seguridad, integridad bajo concurrencia, manejo del tiempo y sincronizacion documental**. Se registran aqui como deuda priorizada para corregir antes de desplegar o cerrar formalmente la v1.0.

---

## 2. Fortalezas actuales

- Separacion correcta de capas: `Domain` sin dependencias, `Application` con contratos/DTOs, `Infrastructure` con EF Core y `Web` como composicion.
- Entidades de dominio con maquina de estados para OT, presupuesto y caja.
- `AddDbContextFactory` en lugar de `DbContext` scoped, adecuado para Blazor Server.
- RBAC por pagina con `[Authorize(Roles = ...)]` y menu filtrado por rol.
- Contrasenas con `PasswordHasher<Usuario>`, sin secretos commiteados.
- Migraciones Code-First y seed idempotente dentro de transaccion.
- Documentacion de trazabilidad (bitacora, ADRs y matriz de HU) muy completa.

---

## 3. Hallazgos priorizados

| ID | Prioridad | Hallazgo | Referencia | Efecto |
|---|---|---|---|---|
| H-01 | P0 | `/auth/demo` se mapea siempre y permite obtener sesion de `Dueno` aunque el boton solo se muestre en Development. El seed corre siempre y crea usuarios con contrasena conocida `LaVeloz2026!`. | `Web/Auth/AuthEndpoints.cs`, `Web/Program.cs`, `Infrastructure/Persistence/Seed/DbSeeder.cs` | Si la app se expone fuera del entorno local, cualquier persona podria ingresar como administrador. |
| H-02 | P1 | **Resuelto (Sprint 9):** transacciones explicitas y `SELECT ... FOR UPDATE` en venta, asignar/quitar repuesto, ajuste de stock, liquidacion y caja, con orden de bloqueo determinista. Tests de concurrencia en verde (sobreventa, doble cobro, cierre vs venta, apertura simultanea). | `VentaRepository.cs`, `TallerRepository.cs`, `CajaRepository.cs`, `InventarioRepository.cs` | Stock, caja y liquidaciones integros bajo operaciones simultaneas. |
| H-03 | P1 | **Resuelto (Sprint 8):** dia operativo centralizado en `America/Argentina/Buenos_Aires`; `Caja.FechaOperativa` con indice unico por dia y parcial unico de caja abierta; reportes, movimientos de stock y UI usan fecha/hora Argentina. Migracion `FixCajaFechaOperativa` aplicada. | `Domain/Common/FechaNegocio.cs`, `CajaService.cs`, `ReporteService.cs`, `CajaConfiguration.cs` | Cierres y reportes diarios correctos; tests de limite 22:00 y restricciones DB en verde. |
| H-04 | P1 | **Resuelto (base inicial, Sprint 7; ampliado en Sprints 8-18):** `tests/LaVeloz.Tests` con 80 tests xUnit sobre PostgreSQL real, cubriendo dominio, servicios, repositorios, reportes, balance, panel PDF, auth, seed, concurrencia, health, paginacion, dashboards y exportaciones. | `tests/LaVeloz.Tests/` | Red de seguridad para las funcionalidades actuales; ampliar al implementar accesibilidad/validacion final. |
| H-05 | P2 | **Resuelto (Sprint 11):** `/health/live` y `/health/ready` (PostgreSQL + migraciones pendientes); `Database:ApplyMigrationsOnStartup` controla migraciones en Docker; `Dockerfile` multi-stage, `.dockerignore`, `docker-compose.yml` con app+db, forwarded headers y cookie `Secure` fuera de Development. | `Web/Program.cs`, `Infrastructure/Health/EsquemaHealthCheck.cs`, `Dockerfile`, `docker-compose.yml` | Despliegue reproducible y health real de esquema; pruebas en Docker con health 200. |
| H-06 | P2 | **Resuelto (Sprint 10):** `CajaService.RegistrarMovimientoAsync` valida la combinacion `Tipo`/`OrigenTipo`: egresos manuales solo `Gasto`/`Retiro`/`Otro`; ingresos manuales solo `Otro`. Test de origenes compatibles en verde. | `Application/Caja/CajaService.cs` | Caja, reportes y detalle de movimientos sin origenes manuales inconsistentes. |
| H-07 | P2 | **Resuelto (Sprint 9):** tabla `contador_codigo` con `UPDATE ... RETURNING` dentro de la transaccion (`AddContadorCodigo`); `ConflictoDatosException` traduce errores de unicidad a `Result.Fallo` en clientes, rodados, productos, taller y caja. | `ContadorCodigoStore.cs`, `ConflictoDatosException.cs`, repositorios | Codigos `V-XXXX`/`OT-XXXX` sin colisiones y errores de datos controlados en la UI. |
| H-08 | P3 | **Resuelto (Sprint 12):** `OrdenTrabajo.ObtenerPresupuestoReferencia()`, `CalcularManoObra()` y `CalcularTotales()` centralizan la regla de cobro; `Producto.DisponibleParaVenta`/`DisponibleParaTaller` centralizan disponibilidad. Servicios, repositorios, caja y reportes reutilizan dominio. | `Domain/Entities/OrdenTrabajo.cs`, `Domain/Entities/Producto.cs` | Cobro, pantalla, caja y reportes usan la misma regla; sin cambios de esquema. |
| H-09 | P3 | **Resuelto (Sprint 14):** deuda arquitectonica documentada en ADR-027; se acepta el patron transaction script en repositorios para el MVP, con reglas puras en Domain, guardrails y criterios de revision futura. | `docs/09-decisiones-arquitectura.md` (ADR-027) | Deuda explicita y acotada; sin refactor riesgoso en plena operacion. |
| H-10 | P3 | **Resuelto (Sprint 13):** `Normalizador` para DNI (solo digitos) y codigos (trim + mayusculas); migracion `NormalizarDniYCodigos` con deteccion de duplicados semanticos; paginacion server-side (25/pagina) en Clientes, Catalogo y Movimientos/Auditoria. | `Application/Common/Normalizador.cs`, `PaginaDto.cs`, repositorios y paginas de listados | Sin duplicados por formato y listados principales paginados; reportes quedan sin paginar. |

**Nota sobre H-01:** la demo de acceso por rol es intencional durante el desarrollo y se mantiene mientras la aplicacion corra solo en local/aislado. Se deja para el final, como ultimo cambio previo al despliegue. Condicion de seguridad: no exponer la app a LAN/Internet antes de resolver H-01; al desplegar se desactiva fuera de Development y se retiran las credenciales demo.

---

## 4. Disparidades documentacion vs implementacion

| Tema | Documento base | Implementacion / decision vigente |
|---|---|---|
| Mecanico obligatorio en OT | `docs/03`, `docs/06` | ADR-021: `MecanicoId` nullable y sin select en alta. |
| DNI obligatorio | `docs/03`, `docs/06` | ADR-022: DNI opcional, unico cuando se informa. |
| Finalizar OT con tareas pendientes | `docs/06` indica bloquear | ADR-013: se permite finalizar con aviso. |
| Reapertura de caja | `docs/06` termina en `Cerrada` | ADR-020: reapertura unica auditada. |
| Paleta primaria | `docs/04`: naranja | ADR-018: tema teal; nota de implementacion agregada en `docs/04`. |
| Vendedor y movimientos de stock | `docs/04`: consulta permitida | Implementado; sidebar y Home habilitados para Vendedor en Sprint 10. |
| Estado del proyecto | `AGENTS.md`, `docs/08`, `docs/10` | Actualizados hasta Sprint 18 (ADR-028 y ADR-029 implementadas, 80 tests). |

Actualizacion Sprint 10: se agregaron notas de vigencia/ADR en `docs/03`, `docs/04` y `docs/06`; la matriz de Vendedor/Stock se alineo con la implementacion y `AGENTS.md`, `docs/08` y `docs/10` quedaron actualizados.

---

## 5. Camino recomendado

1. **[Hecho] Sprint 7 - Tests (H-04):** proyecto xUnit con tests de dominio/servicios e integracion contra PostgreSQL.
2. **[Hecho] Fecha operativa y caja (H-03):** zona horaria `America/Argentina/Buenos_Aires`, conversion centralizada y migracion `FixCajaFechaOperativa` con unicidad por dia operativo y una caja abierta.
3. **[Hecho] Integridad concurrente (H-02, H-07):** transacciones y bloqueos `FOR UPDATE` en venta, stock, caja y liquidacion; contador transaccional de codigos y manejo de errores de unicidad como `Result`.
4. **[Hecho] Salud y despliegue (H-05):** health de proceso y de esquema, migraciones controladas, Dockerfile y docker-compose con app + PostgreSQL.
5. **[Hecho] Limpieza:** H-06 (caja), H-08 (calculos de OT/disponibilidad), H-09 (deuda arquitectonica documentada) y H-10 (normalizacion/paginacion) resueltos.
6. **[Parcial] Cierre de Sprint 6:** dashboards Pag. 3-5 y graficos nativos CSS (Sprint 15) y exportaciones CSV/impresion PDF nativa (Sprint 16) entregados; quedan accesibilidad y validacion manual final, y decision sobre exportacion binaria `.xlsx`/PDF con libreria (v1.1 sugerida).
7. **Ultimo paso antes de desplegar (H-01):** desactivar `/auth/demo` fuera de Development, no sembrar credenciales demo en produccion, cookie `Secure` y proteccion de login. Durante el desarrollo la demo se mantiene solo en entorno local/aislado.
8. **[Hecho] Sprint 17 (ADR-028):** snapshots de costo historico, `/informes/balance` con base devengada, grafico nativo y exportacion CSV, y paleta de graficos por rubro en Por Sector/Balance/Direccion; ver `docs/08` y `docs/09`.
9. **[Hecho] Sprint 18 (ADR-029):** seed con costos/precios completos y BD reiniciada; desglose de ingresos por medio de pago; panel PDF descargable con 3 graficos circulares (QuestPDF); retiro del aviso de costos en cero; ver `docs/08` y `docs/09`.

---

## 6. Checklist antes de cerrar v1.0

- [x] Build sin errores ni advertencias.
- [x] Tests automatizados de dominio, servicios e integracion en verde (80 tests).
- [x] Pruebas de concurrencia para stock, caja y liquidacion (Sprint 9).
- [x] Fechas y reportes verificados en zona horaria de Argentina (H-03, Sprint 8).
- [x] `/health/ready` refleja disponibilidad real del esquema (H-05, Sprint 11).
- [x] Documentacion base y estado del proyecto sincronizados con las ADRs vigentes (notas en docs/03, 04, 06 y 07; docs/08, 10 y 11 al dia en Sprint 18).
- [ ] Validacion manual completa por los 4 roles.
- [ ] Ultimo paso antes de desplegar: `/auth/demo` y seed demo deshabilitados fuera de Development.
