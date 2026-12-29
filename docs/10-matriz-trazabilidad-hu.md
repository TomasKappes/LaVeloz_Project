# 10 - Matriz de Trazabilidad HU, Funcionalidad y Estado

> Responde a: **que HU se implementaron, con que funcionalidad concreta, en que archivos/pantallas y con que verificacion**.
> La linea base de requisitos es `docs/00` (recorte MVP) y `docs/03` (criterios). Cuando hay diferencias, manda `docs/00`.
> **Ultima actualizacion:** 2026-12-29 (Sprint 18: seed completo, panel PDF con 3 tortas y desglose por medio de pago).
>
> **Estados:** `Implementada (MVP)` | `Parcial` | `Pendiente Sprint N` | `Diferida v2.0` | `Fuera de v1.0`.

---

## 1. HUs y requerimientos implementados o parciales

| HU / Req | Prioridad | Estado | Funcionalidad implementada | Rutas / pantallas | Capas / archivos clave | Verificacion | Commits |
|---|---|---|---|---|---|---|---|
| **RNF1** - Login, roles y control de acceso | P0 | Implementada (MVP) | Cookie Authentication + `PasswordHasher`; login usuario/contrasena; selector demo de 4 roles (solo Development); logout; sidebar/topbar por rol; `AuthorizeRouteView`; bloqueo por URL y `/acceso-denegado`. | `/login`, `/`, `/acceso-denegado`, layout principal | `Web/Auth/`, `Login.razor`, `Routes.razor`, `MainLayout.razor`; `Application/Autenticacion/`; `Infrastructure/Autenticacion/` | HTTP/SSR: login ok/mal, demo por rol, logout, acceso denegado; navegador confirmado por el desarrollador | `ee8833c`, `78fba53` |
| **HU4.1** - Alta y actualizacion de cliente | P0 | Implementada (MVP) | Listado, busqueda por nombre/DNI/telefono, alta, edicion, validacion de DNI unico y mensajes de error/exito. Email, domicilio y localidad opcionales. | `/clientes`, `/clientes/nuevo`, `/clientes/{id}/editar` (Pag. 16) | `Application/Clientes/ClienteService.cs`, DTOs/requests, `IClienteRepository`; `Infrastructure/Repositories/ClienteRepository.cs`; `Web/Components/Pages/Clientes/` | Harness 15 checks OK (alta, DNI duplicado, busqueda, edicion, email vacio); HTTP/SSR; navegador confirmado | `b4d0813`, `78fba53` |
| **HU4.2** - Asociacion de rodados por cliente | P0 | Parcial | Listado de bicicletas del cliente, alta y edicion (Marca, Modelo, Tipo, Color, N de cuadro, Observaciones), unicidad de N de cuadro por cliente. Vendedor solo consulta; Mecanico y Dueno editan. | `/clientes/{id}/bicicletas` (Pag. 9) | `Application/Clientes/RodadoService.cs`; `Infrastructure/Repositories/RodadoRepository.cs`; `Web/Components/Pages/Clientes/ClienteBicicletas.razor` | Harness (alta/edicion/cuadro duplicado) OK; HTTP/SSR por rol; navegador confirmado | `b4d0813`, `78fba53` |
| **HU2.1** - Catalogo unificado de productos | P1 | Implementada (MVP) | Listado con busqueda/filtro por categoria; alta y edicion con codigo unico, descripcion, categoria, marca opcional, precios, stock minimo, unidad y disponibilidad. Alta con stock inicial genera movimiento `Ajuste`/`Balance`. Stock actual no editable en edicion. Muestra precio de costo y badge "Sin costo" cuando es cero; cada venta o repuesto asignado guarda snapshot `PrecioCostoUnitario` (Sprint 17). | `/stock/catalogo`, `/stock/catalogo/nuevo`, `/stock/catalogo/{id}/editar` (Pag. 19) | `Application/Stock/ProductoService.cs`, DTOs/requests; `Infrastructure/Repositories/InventarioRepository.cs`; `Web/Components/Pages/Stock/Catalogo.razor`, `ProductoForm.razor`, `ProductoNuevo.razor`, `ProductoEditar.razor` | Harness 20 checks OK (alta+movimiento, codigo duplicado, precios negativos, stock 0, edicion sin tocar stock); HTTP/SSR por rol; navegador confirmado | `22bfb78`, `23b500d` |
| **HU2.3** - Alertas y stock minimo | P1 | Implementada (MVP) | Informe de productos con `StockActual <= StockMinimo`; filtros por texto/categoria; banner de criticidad; niveles Agotado/Critico/En el limite; configuracion de stock minimo sin movimiento. Sin generacion de OC (v2.0). | `/stock/reposicion` (Pag. 20) | `Application/Stock/StockService.cs`, `ProductoReposicionDto`, `NivelStock`; `InventarioRepository.ObtenerProductosReposicionAsync`/`ActualizarStockMinimoAsync`; `Web/Components/Pages/Stock/Reposicion.razor` | Harness: niveles Agotado/Critico/EnElLimite y configuracion de minimo OK; HTTP/SSR por rol; navegador confirmado | `22bfb78`, `0e9ecdd` |
| **HU2.4** - Auditoria y ajustes manuales | P2 | Implementada (MVP) | Ajuste por conteo fisico con motivo (`Rotura`/`Perdida`/`Balance`) y justificacion obligatoria; boton deshabilitado sin justificacion; actualiza stock + `MovimientoStock` en una transaccion; historial con filtros (producto, tipo, periodo) y "Ver detalle". Solo Dueno. | `/stock/auditoria` (Pag. 29) | `Domain/Enums/MotivoAjuste.cs`, `MovimientoStock.Motivo`; migracion `AddMotivoAjusteStock`; `StockService.RegistrarAjusteAsync`/`BuscarMovimientosAsync`; `InventarioRepository.RegistrarAjusteAsync`; `Web/Components/Pages/Stock/Auditoria.razor` | Harness: rechaza sin diferencia/sin justificacion/negativo, ajuste atomico con trazabilidad y filtro por fecha; HTTP/SSR roles; navegador confirmado | `22bfb78`, `0e9ecdd` |

| **HU1.1** - Ingreso de rodado al taller | P1 | Implementada (MVP) | Seleccion de cliente/bicicleta/mecanico; alta rapida inline de cliente nuevo y de bicicleta nueva para cliente existente; falla y trabajos; codigo unico `OT-XXXX`; fecha estimada automatica (2 dias habiles); checkbox "solicita presupuesto previo" desmarcado por defecto: marcado nace `EnDiagnostico` con presupuesto obligatorio, desmarcado nace directo `EnReparacion` con presupuesto interno opcional. | `/taller`, `/taller/nueva-ot` (Pag. 2, 6) | `Application/Taller/OrdenTrabajoService.cs`; `Infrastructure/Repositories/TallerRepository.cs`; `Web/Components/Pages/Taller/PanelTaller.razor`, `NuevaOt.razor` | Harness 46 checks OK (OT/codigo unico/OT invalida/fecha); HTTP/SSR por rol; SSR de alta rapida; navegador pendiente | `65122bf`, `61ca17b`, `a7505e0`, `203d677` |
| **HU1.2** - Presupuesto de reparacion | P1 | Implementada (MVP) | Presupuesto unico por OT con items y totales; diagnostico; edicion con justificacion obligatoria; enviar/aprobar/rechazar; rechazo vuelve a EnDiagnostico y reabre al editar. Sin historial de versiones. Para OT sin presupuesto previo el presupuesto es opcional/de referencia interna, editable en EnReparacion sin justificacion obligatoria ni aprobacion. En `EnReparacion` la mano de obra se gestiona desde Seguimiento (solo lectura si el presupuesto fue aprobado). | `/taller/{id}/presupuesto` (Pag. 7) | `PresupuestoService.cs`; `TallerRepository.GuardarPresupuestoAsync`/`Enviar`/`Aprobar`/`Rechazar`; `Presupuesto.Reabrir()`; `Web/.../Taller/PresupuestoOt.razor` | Harness (sin items, sin justificacion, con justificacion, recalculo, aprobar/rechazar/reabrir); HTTP/SSR; navegador pendiente | `65122bf`, `61ca17b` |
| **HU1.3** - Repuestos, tareas y seguimiento OT | P1 | Implementada (MVP) | Asignar/quitar repuestos con stock y movimientos atomicos (guardando snapshot `PrecioCostoUnitario` al asignar, Sprint 17); tareas Pendiente/EnCurso/Hecha; finalizacion permitida con tareas pendientes mostrando aviso. En `EnReparacion` la tarjeta "Realizar presupuesto" concentra "Repuestos utilizados" y "Mano de obra"; el panel solo muestra Seguimiento en ese estado. | `/taller/{id}/seguimiento` (Pag. 8) | `OrdenTrabajoService.cs`; `TallerRepository.AsignarRepuesto`/`QuitarRepuesto`/tareas/`Finalizar`; `Web/.../Taller/SeguimientoOt.razor` | Harness (stock, duplicado, sin stock, quita/reversa, tareas, finalizacion); HTTP/SSR; navegador pendiente | `65122bf`, `61ca17b` |
| **HU1.4** - Entrega y liquidacion de taller | P2 | Implementada (MVP) | Listado de OT `Finalizado`; total consolidado (repuestos reales + mano de obra aprobada); medio de pago; requiere caja abierta; crea `MovimientoCaja` Ingreso/CobroTaller; OT `Entregado`; garantia 30 dias y WhatsApp simulado. Si la OT no requiere presupuesto previo, la mano de obra se toma del presupuesto interno opcional aunque quede Pendiente. | `/taller/entregas`, `/taller/{id}/entrega` (Pag. 15) | `OrdenTrabajoService.LiquidarAsync`; `TallerRepository.LiquidarOrdenAsync`; `Web/.../Taller/EntregasTaller.razor`, `EntregaOt.razor` | Harness (total 35400, MovimientoCaja, doble liquidacion rechazada); HTTP/SSR; navegador pendiente | `65122bf`, `4851521` |
| **HU2.2** - Descuento automatico de stock | P1 | Implementada (MVP taller) | Asignar repuesto descuenta stock y registra `SalidaOt`; quitar repuesto restaura stock y registra `Reversa`; vista read-only de movimientos y existencias. La venta de mostrador se integra en Sprint 5. | `/taller/{id}/seguimiento`, `/stock/movimientos` (Pag. 10) | `TallerRepository.AsignarRepuestoAsync`/`QuitarRepuestoAsync`; `StockService.BuscarMovimientosAsync`; `Web/.../Stock/Movimientos.razor` | Harness (SalidaOt/Reversa, stock antes/despues); HTTP/SSR por rol; navegador pendiente | `65122bf`, `61ca17b` |

| **HU6.1** - Caja diaria | P3 | Implementada (MVP) | Apertura con monto inicial (una abierta/una por fecha operativa Argentina), movimientos manuales ingreso/egreso, filtros, saldos esperados, arqueo por medio con diferencias y cierre con declarados persistidos. Reapertura manual unica de caja cerrada del dia actual para Vendedor/Dueno con confirmacion, conservando movimientos/monto/ultimo arqueo y auditando fecha y usuario; rechaza otro dia, segunda reapertura u otra caja abierta. Sin export PDF. | `/caja` (Pag. 11) | `Application/Caja/` (`CajaService`, `ReabrirCajaRequest`); `Domain/Entities/Caja.cs`, `Domain/Common/FechaNegocio.cs`; `Infrastructure/Repositories/CajaRepository.cs`, migraciones `AddReaperturaCaja` y `FixCajaFechaOperativa`; `Web/Components/Pages/Caja/CajaDiaria.razor` | Tests de caja/reapertura/fecha local y restricciones DB OK (Sprint 8); validacion manual confirmada | `ef5ab57`, `6b3d2e7` |
| **HU3.1 simplificada** - Venta simple de mostrador | P3 | Implementada (MVP) | Venta minima sin descuentos/recargos/fiscal: cliente opcional, productos con stock, agrupacion de repetidos, codigo `V-XXXX`, snapshot de precio y de costo (`PrecioCostoUnitario`, Sprint 17), descuento de stock (`MovimientoStock` Venta), `MovimientoCaja` Ingreso/VentaMostrador en caja abierta, atomico. | `/ventas/nueva` (Pag. 12 simplificada) | `Application/Ventas/`; `Infrastructure/Repositories/VentaRepository.cs`; `Web/Components/Pages/Ventas/NuevaVenta.razor` | Harness 12 checks OK; HTTP/SSR por rol; navegador pendiente | `fe437ca` |
| **HU6.6** - Reporte de ingresos | P3 | Implementada (MVP) | Filtros de fecha y medio; detalle de ingresos (origen, comprobante, concepto, medio, importe, usuario); subtotales por medio y total general. Solo Dueno. | `/informes/ingresos` (Pag. 31) | `Application/Reportes/`; `ReporteRepository.cs`; `Web/Components/Pages/Informes/Ingresos.razor` | Harness 7 checks de reportes OK; HTTP/SSR por rol; navegador pendiente | `fbe33b4` |
| **HU6.7** - Reporte de egresos | P3 | Implementada (MVP) | Filtros de fecha y categoria/origen; detalle de egresos; subtotales por categoria y total. Solo Dueno. | `/informes/egresos` (Pag. 32) | `Application/Reportes/`; `ReporteRepository.cs`; `Web/Components/Pages/Informes/Egresos.razor` | Harness 7 checks de reportes OK; HTTP/SSR por rol; navegador pendiente | `fbe33b4` |
| **HU6.2 esencial** - Rendimiento por sector | P3 | Implementada (MVP) | Rango de fechas; total recaudado y desglose en mano de obra taller, repuestos taller y ventas mostrador con porcentajes y barras de participacion con paleta por rubro (Sprint 17). Solo Dueno. | `/informes/por-sector` (Pag. 25) | `ReporteService.ObtenerPorSectorAsync`; `ReporteRepository`; `Web/Components/Pages/Informes/PorSector.razor` | Harness 7 checks (500+200+600=1300, porcentajes); HTTP/SSR; navegador pendiente | `fbe33b4` |
| **Balance General** (complemento HU6.2/HU6.6/HU6.7) | P3 | Implementada (MVP) | Base devengada: ingresos mostrador + OTs entregadas; COGS por snapshot de costo; ganancia bruta; egresos operativos (`Gasto`/`Otro`); `Retiro` informado aparte; ganancia neta operativa antes de sueldos e impuestos; detalle de costo por producto/origen; desglose de ingresos por medio de pago (Efectivo/Tarjeta/Transferencia y `Sin especificar`; preparado para debito/credito); periodos semana/mes/año/personalizado; grafico de evolucion de barras en pantalla; panel PDF descargable con 3 tortas (origen, medio de pago y resultado) via QuestPDF; CSV e impresion. Solo Dueno. | `/informes/balance`, `/export/informes/balance.csv`, `/export/informes/balance-panel.pdf` | `Application/Reportes/BalanceService.cs`, `IBalanceService`, `IBalanceRepository`, DTOs, `BalancePanelPdfService.cs`; `Infrastructure/Repositories/BalanceRepository.cs`; migracion `AddCostoSnapshot`; `Web/Components/Pages/Informes/Balance.razor`, `GraficoBalance.razor`; `ExportacionService`; `app.css`; `Dockerfile` (fontconfig/DejaVu) | Tests de integracion `BalanceTests` (ingresos/COGS, gasto/otro/retiro, borde horario local, agrupaciones, medios de pago y fallback), `BalancePanelPdfTests` (PDF con datos/sin datos/negativo), seed con costos/precios y CSV; suite total 80/80 OK | Incluido en commit de cierre Sprints 17-18 |
| **HU6.3 esencial** - Rotacion de productos | P3 | Implementada (MVP) | Rango de fechas y categoria; ranking de mayor salida (`VentaItem` + `OrdenTrabajoRepuesto`); productos sin movimiento con stock y capital inmovilizado. Compras y Dueno. | `/informes/rotacion` (Pag. 26) | `ReporteService.ObtenerRotacionAsync`; `ReporteRepository`; `Web/Components/Pages/Informes/Rotacion.razor` | Harness 7 checks (5 unidades y sin movimiento capital 400); HTTP/SSR; navegador pendiente | `fbe33b4` |

---

## 2. HUs pendientes de la v1.0

Todas las HUs priorizadas de la v1.0 segun `docs/00` quedaron implementadas en el MVP. Los dashboards Pag. 3-5, graficos, exportaciones y el Balance General se completaron en Sprints 15-17; resta accesibilidad y validacion manual final. La suite automatizada actual tiene 76 tests (Sprints 7-17).

---

## 3. HUs diferidas a v2.0 o fuera de la v1.0

| HU | Estado | Motivo / notas |
|---|---|---|
| **HU3.2** - Senas y reservas | Diferida v2.0 | `docs/00` Â§3: ventas avanzadas diferidas. |
| **HU3.3** - Devoluciones y notas de credito | Diferida v2.0 | `docs/00` Â§3: ventas avanzadas diferidas. |
| **HU4.4** - Cuentas corrientes y saldos | Diferida v2.0 | `docs/00` Â§3: finanzas avanzadas diferidas. |
| **HU6.5** - Reporte de deudas y cobros pendientes | Diferida v2.0 | Depende de cuentas corrientes/reservas. |
| **HU5.1 a HU5.4** - Proveedores, ordenes de compra, recepcion y seguimiento | Diferida v2.0 | `docs/00` Â§3: compras y proveedores diferidos; el ingreso de stock en v1.0 se hace por ajuste manual (HU2.4). |
| **HU3.4** - Historial comercial de comprobantes | Fuera de v1.0 | No listada en prioridades de `docs/00`. |
| **HU4.3** - Historial de compras y servicios del cliente | Fuera de v1.0 | `docs/00` solo pide clientes/rodados minimos. |
| **HU6.4** - Evolucion historica de ventas | Fuera de v1.0 | No listada en prioridades de `docs/00`. |
| Extras: notificacion WhatsApp, Factura B / logica fiscal, versionado historico completo de presupuestos, exportacion PDF/Excel | Fuera de v1.0 | Recortados para mantener el MVP operativo y auditable. |

---

## 4. Pantallas del prototipo implementadas

| Pagina prototipo | Ruta | Estado | HU |
|---|---|---|---|
| Pag. 1 - Login | `/login` | Implementada | RNF1 |
| Pag. 2 - Panel del taller | `/taller` | Implementada (MVP) | HU1.1-HU1.3 (KPIs y OT activas) |
| Pag. 6 - Ingreso de rodado | `/taller/nueva-ot` | Implementada (MVP) | HU1.1 |
| Pag. 7 - Presupuesto de reparacion | `/taller/{id}/presupuesto` | Implementada (MVP, sin historial de versiones) | HU1.2 |
| Pag. 8 - Seguimiento de la OT | `/taller/{id}/seguimiento` | Implementada (MVP) | HU1.3, HU2.2 |
| Pag. 9 - Bicicletas del cliente | `/clientes/{id}/bicicletas` | Implementada (MVP) | HU4.2 |
| Pag. 10 - Movimientos de stock | `/stock/movimientos` | Implementada (MVP) | HU2.2 |
| Pag. 15 - Entregas de taller / Liquidacion | `/taller/entregas`, `/taller/{id}/entrega` | Implementada (MVP) | HU1.4 |
| Pag. 16 - Alta y actualizacion de cliente | `/clientes`, `/clientes/nuevo`, `/clientes/{id}/editar` | Implementada (MVP) | HU4.1 |
| Pag. 19 - Catalogo / Nuevo producto | `/stock/catalogo`, `/stock/catalogo/nuevo`, `/stock/catalogo/{id}/editar` | Implementada (MVP) | HU2.1 |
| Pag. 20 - Stock minimo e informe de reposicion | `/stock/reposicion` | Implementada (MVP) | HU2.3 |
| Pag. 29 - Ajustes manuales e historial | `/stock/auditoria` | Implementada (MVP) | HU2.4 |
| Pag. 11 - Caja diaria | `/caja` | Implementada (MVP, sin export) | HU6.1 |
| Pag. 12 - Nueva venta | `/ventas/nueva` | Implementada (MVP simplificada, sin descuentos/fiscal) | HU3.1 simplificada |
| Pag. 25 - Reporte por sector | `/informes/por-sector` | Implementada (MVP, con barras por rubro y paleta Sprint 17) | HU6.2 |
| Pag. 26 - Rotacion de inventario | `/informes/rotacion` | Implementada (MVP, sin graficos) | HU6.3 |
| Pag. 31 - Reporte de ingresos | `/informes/ingresos` | Implementada (MVP) | HU6.6 |
| Pag. 32 - Reporte de egresos | `/informes/egresos` | Implementada (MVP) | HU6.7 |
| Informe adicional - Balance General | `/informes/balance` | Implementada (MVP, Sprint 17) | Complemento HU6.2/HU6.6/HU6.7 |
| Pag. 3 a 5 - Paneles Ventas/Stock/Direccion | `/ventas`, `/stock`, `/direccion` | Implementada (MVP adaptada) | Paneles por rol con KPIs reales de v1.0 (sin senas/OC/proveedores de v2.0), accesos rapidos y grafico CSS de facturacion mensual |

---

## 5. Requerimientos no funcionales

| RNF | Estado | Detalle |
|---|---|---|
| **RNF1** - Seguridad de acceso | Implementado | Cookie Auth, `PasswordHasher`, RBAC, rutas protegidas, logout. |
| **RNF2** - Facilidad de uso visual | Parcial | Tema teal centralizado (`LaVelozTheme` + `app.css`), sidebar/topbar, cards, tablas, badges, banners, formularios `MudGrid`, modo oscuro slate automatico (ADR-019); navegacion agrupada (`ModuloCard`) y dashboards Pag. 3-5 con graficos nativos CSS; falta validacion manual final y accesibilidad. |
| **RNF3** - Integridad de la informacion | Implementado (MVP) | Transacciones en seed, alta de producto + movimiento, ajuste de stock, OT/presupuesto, asignacion/quita de repuestos, liquidacion + caja y venta simple. H-02/H-07 resueltos con transacciones, bloqueos `FOR UPDATE`, contador transaccional de codigos y traduccion de conflictos a `Result`; H-06 valida origenes de movimientos manuales de caja; H-08 centraliza totales/disponibilidad en Domain; H-10 normaliza DNI/codigos con migracion. Cobertura: 80 tests automatizados, incluidos 5 de concurrencia, 3 de dashboards, 5 de balance y 2 de panel PDF. |
| **RNF4** - Disponibilidad | Implementado (MVP) | `/health/live` (proceso), `/health/ready` y `/health` (PostgreSQL + migraciones al dia); arranque con BD caida sin tumbar la app; `Dockerfile` multi-stage y `docker-compose.yml` con app + db, migraciones controladas al iniciar y healthchecks. Falta monitoreo externo y backups. |
| **RNF5** - Rendimiento | Parcial | Consultas filtradas, `AsNoTracking` y paginacion server-side (25 filas) en clientes, catalogo y movimientos de stock; reportes y otros listados siguen sin paginar. |
| **RNF6** - Respaldo / exportacion | Parcial | CSV UTF-8 compatible con Excel para ingresos, egresos, por sector, rotacion, balance y caja; panel PDF descargable del Balance con 3 tortas via QuestPDF; impresion/guardado PDF via navegador con estilos `@media print` y `BotonImprimir`. Backups/restauracion y exportacion binaria `.xlsx` quedan fuera de v1.0 salvo pedido. |
| **RNF7** - Confidencialidad | Parcial | Contrasenas hasheadas, RBAC, sin secretos en repo; falta revisar logs/PII y configuracion TLS productiva. |
| **RNF8** - Capacidad de almacenamiento | Base | 14 tablas normalizadas con indices y FKs; preparado para crecer. |
| **RNF9** - Compatibilidad | Base | Blazor Web App + MudBlazor responsive basico en navegadores modernos. |

---

## 6. Evidencia de verificacion acumulada

| Sprint | Evidencia | Resultado |
|---|---|---|
| 0 | `dotnet build`, Docker Compose, `/health` con BD arriba/abajo, assets MudBlazor | OK |
| 1 | Migracion `InitialCreate` aplicada, 15 tablas, seed idempotente, `/health`, hash de prueba | OK |
| 2 | HTTP/SSR login/RBAC, harness de servicios (15 checks), prueba manual en navegador | OK |
| 3 | Migracion `AddMotivoAjusteStock` + backfill, harness de servicios (20 checks), HTTP/SSR por rol, prueba manual en navegador | OK |
| 4 | Harness de servicios de Taller (46 checks: OT, presupuesto, stock, tareas, liquidacion y caja), HTTP/SSR por rol; ajustes posteriores `a7505e0` (alta rapida cliente/bicicleta inline), `203d677` (presupuesto previo opcional, harness 23 checks: ambos flujos y liquidaciones) y `5a496cc` (mano de obra y presupuesto dentro de Seguimiento, harness 24 checks) verificados por build/SSR | OK en codigo; validacion manual en navegador pendiente |
| 5 | Harness Caja (13 checks), Venta simple (12 checks), Reportes (7 checks con datos controlados); HTTP/SSR de `/caja`, `/ventas/nueva` y los 4 informes por rol; sin migraciones nuevas | OK en codigo; validacion manual en navegador pendiente |
| 6 | Navegacion agrupada, tema teal/estilos globales, formularios `MudGrid` y limpieza de estilos inline; `dotnet build` limpio; HTTP/SSR Dueno en `/`, `/taller`, `/taller/nueva-ot`, `/ventas/nueva`, `/caja`, `/informes/ingresos`, `/clientes/nuevo`, `/stock/catalogo/nuevo`; sin cambios backend/DB | OK en codigo; validacion manual en navegador pendiente |
| 6 (ajustes) | Modo oscuro slate automatico verificado en Chrome headless (claro/oscuro y cambio en vivo); reapertura unica de caja: migracion `AddReaperturaCaja`, harness 16/16, HTTP/SSR `/caja` por rol y prueba interactiva headless del boton/confirmacion | OK en codigo; validacion manual confirmada por el desarrollador |
| 7 | Proyecto `tests/LaVeloz.Tests` (xUnit) con PostgreSQL real `laveloz_test`; dominio, servicios, repositorios, reportes, auth y seed; `dotnet build` limpio y `dotnet test` | **41/41 tests OK** |
| 8 | H-03: `FechaNegocio` Argentina, `Caja.FechaOperativa`, migracion `FixCajaFechaOperativa` (indices unicos + backfill), filtros locales de stock/reportes y UI en hora Argentina; tests de limite horario y restricciones DB | **47/47 tests OK**; migracion aplicada en `laveloz` |
| 9 | H-02/H-07: transacciones y `SELECT ... FOR UPDATE` en venta/stock/caja/liquidacion, `contador_codigo` con `AddContadorCodigo`, conflicto de unicidad como `Result`; tests de concurrencia | **53/53 tests OK**; migracion aplicada en `laveloz` |
| 10 | H-06: validacion de `Tipo`/`OrigenTipo` en movimientos manuales de caja; Vendedor con Stock en menu; notas ADR en docs base y sync documental | **54/54 tests OK** |
| 11 | H-05: `/health/live`, `/health/ready` (esquema migrado), migraciones controladas por configuracion, Dockerfile, compose app+db, forwarded headers y cookie Secure; tests de health | **56/56 tests OK**; build y `docker compose up` con health 200 |
| 12 | H-08: presupuesto de referencia, mano de obra y totales centralizados en `OrdenTrabajo`; disponibilidad de producto centralizada en `Producto`; servicios/reportes/caja/repositorios reutilizan dominio | **58/58 tests OK**; sin cambios de modelo EF |
| 13 | H-10: normalizacion de DNI (digitos) y codigos de producto (mayusculas) con migracion `NormalizarDniYCodigos`; paginacion server-side en clientes, catalogo, movimientos y auditoria | **63/63 tests OK**; migracion aplicada en `laveloz` |
| 14 | H-09: ADR-027 documenta la deuda arquitectonica aceptada (logica transaccional en repositorios, reglas puras en Domain, criterios de revision) | Documentacion; **63/63 tests OK** |
| 15 | Dashboards Pag. 3-5 (`/ventas`, `/stock`, `/direccion`), graficos nativos CSS (`GraficoBarras` y barras por sector), navegacion/RBAC y `DashboardService`/`DashboardRepository` | **66/66 tests OK** |
| 16 | Exportaciones CSV con BOM y separador `;` (endpoints autenticados de ingresos, egresos, sector, rotacion y caja) + impresion/PDF via navegador (`BotonImprimir`, `@media print`) | **69/69 tests OK** |
| 17 | Snapshots `PrecioCostoUnitario` + migracion `AddCostoSnapshot` con backfill; `/informes/balance` en base devengada con detalle de costos, periodos/agrupacion y exportacion CSV; paleta de graficos `--lv-chart-*` en Por Sector, Balance y Direccion | **76/76 tests OK**; migracion aplicada en `laveloz`; validacion manual en navegador pendiente |
| 18 | Seed con costo/venta en los 8 productos + test; BD reiniciada con `docker compose down -v`; desglose por medio de pago en Balance; panel PDF con QuestPDF y 3 tortas (`/export/informes/balance-panel.pdf`) + boton en Balance; aviso de costos en cero retirado; fuentes en Dockerfile | **80/80 tests OK**; build y Docker healthy; validacion manual del PDF en navegador pendiente |

**Nota:** la suite automatizada actual cubre las funcionalidades implementadas hasta la fecha, incluidas fecha operativa argentina (H-03), concurrencia/codigos (H-02/H-07), validacion de caja (H-06), healthcheck de esquema (H-05), reglas de dominio (H-08), normalizacion/paginacion (H-10), deuda arquitectonica documentada (H-09), dashboards, exportaciones CSV/impresion, costos historicos, Balance General, medios de pago y panel PDF.
