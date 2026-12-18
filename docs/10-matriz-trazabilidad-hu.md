# 10 - Matriz de Trazabilidad HU, Funcionalidad y Estado

> Responde a: **que HU se implementaron, con que funcionalidad concreta, en que archivos/pantallas y con que verificacion**.
> La linea base de requisitos es `docs/00` (recorte MVP) y `docs/03` (criterios). Cuando hay diferencias, manda `docs/00`.
> **Ultima actualizacion:** 2026-12-18 (cierre Sprint 4 + ajustes de alta rapida y presupuesto previo opcional).
>
> **Estados:** `Implementada (MVP)` | `Parcial` | `Pendiente Sprint N` | `Diferida v2.0` | `Fuera de v1.0`.

---

## 1. HUs y requerimientos implementados o parciales

| HU / Req | Prioridad | Estado | Funcionalidad implementada | Rutas / pantallas | Capas / archivos clave | Verificacion | Commits |
|---|---|---|---|---|---|---|---|
| **RNF1** - Login, roles y control de acceso | P0 | Implementada (MVP) | Cookie Authentication + `PasswordHasher`; login usuario/contrasena; selector demo de 4 roles (solo Development); logout; sidebar/topbar por rol; `AuthorizeRouteView`; bloqueo por URL y `/acceso-denegado`. | `/login`, `/`, `/acceso-denegado`, layout principal | `Web/Auth/`, `Login.razor`, `Routes.razor`, `MainLayout.razor`; `Application/Autenticacion/`; `Infrastructure/Autenticacion/` | HTTP/SSR: login ok/mal, demo por rol, logout, acceso denegado; navegador confirmado por el desarrollador | `ee8833c`, `78fba53` |
| **HU4.1** - Alta y actualizacion de cliente | P0 | Implementada (MVP) | Listado, busqueda por nombre/DNI/telefono, alta, edicion, validacion de DNI unico y mensajes de error/exito. Email, domicilio y localidad opcionales. | `/clientes`, `/clientes/nuevo`, `/clientes/{id}/editar` (Pag. 16) | `Application/Clientes/ClienteService.cs`, DTOs/requests, `IClienteRepository`; `Infrastructure/Repositories/ClienteRepository.cs`; `Web/Components/Pages/Clientes/` | Harness 15 checks OK (alta, DNI duplicado, busqueda, edicion, email vacio); HTTP/SSR; navegador confirmado | `b4d0813`, `78fba53` |
| **HU4.2** - Asociacion de rodados por cliente | P0 | Parcial | Listado de bicicletas del cliente, alta y edicion (Marca, Modelo, Tipo, Color, N de cuadro, Observaciones), unicidad de N de cuadro por cliente. Vendedor solo consulta; Mecanico y Dueno editan. | `/clientes/{id}/bicicletas` (Pag. 9) | `Application/Clientes/RodadoService.cs`; `Infrastructure/Repositories/RodadoRepository.cs`; `Web/Components/Pages/Clientes/ClienteBicicletas.razor` | Harness (alta/edicion/cuadro duplicado) OK; HTTP/SSR por rol; navegador confirmado | `b4d0813`, `78fba53` |
| **HU2.1** - Catalogo unificado de productos | P1 | Implementada (MVP) | Listado con busqueda/filtro por categoria; alta y edicion con codigo unico, descripcion, categoria, marca opcional, precios, stock minimo, unidad y disponibilidad. Alta con stock inicial genera movimiento `Ajuste`/`Balance`. Stock actual no editable en edicion. | `/stock/catalogo`, `/stock/catalogo/nuevo`, `/stock/catalogo/{id}/editar` (Pag. 19) | `Application/Stock/ProductoService.cs`, DTOs/requests; `Infrastructure/Repositories/InventarioRepository.cs`; `Web/Components/Pages/Stock/Catalogo.razor`, `ProductoForm.razor`, `ProductoNuevo.razor`, `ProductoEditar.razor` | Harness 20 checks OK (alta+movimiento, codigo duplicado, precios negativos, stock 0, edicion sin tocar stock); HTTP/SSR por rol; navegador confirmado | `22bfb78`, `23b500d` |
| **HU2.3** - Alertas y stock minimo | P1 | Implementada (MVP) | Informe de productos con `StockActual <= StockMinimo`; filtros por texto/categoria; banner de criticidad; niveles Agotado/Critico/En el limite; configuracion de stock minimo sin movimiento. Sin generacion de OC (v2.0). | `/stock/reposicion` (Pag. 20) | `Application/Stock/StockService.cs`, `ProductoReposicionDto`, `NivelStock`; `InventarioRepository.ObtenerProductosReposicionAsync`/`ActualizarStockMinimoAsync`; `Web/Components/Pages/Stock/Reposicion.razor` | Harness: niveles Agotado/Critico/EnElLimite y configuracion de minimo OK; HTTP/SSR por rol; navegador confirmado | `22bfb78`, `0e9ecdd` |
| **HU2.4** - Auditoria y ajustes manuales | P2 | Implementada (MVP) | Ajuste por conteo fisico con motivo (`Rotura`/`Perdida`/`Balance`) y justificacion obligatoria; boton deshabilitado sin justificacion; actualiza stock + `MovimientoStock` en una transaccion; historial con filtros (producto, tipo, periodo) y "Ver detalle". Solo Dueno. | `/stock/auditoria` (Pag. 29) | `Domain/Enums/MotivoAjuste.cs`, `MovimientoStock.Motivo`; migracion `AddMotivoAjusteStock`; `StockService.RegistrarAjusteAsync`/`BuscarMovimientosAsync`; `InventarioRepository.RegistrarAjusteAsync`; `Web/Components/Pages/Stock/Auditoria.razor` | Harness: rechaza sin diferencia/sin justificacion/negativo, ajuste atomico con trazabilidad y filtro por fecha; HTTP/SSR roles; navegador confirmado | `22bfb78`, `0e9ecdd` |

| **HU1.1** - Ingreso de rodado al taller | P1 | Implementada (MVP) | Seleccion de cliente/bicicleta/mecanico; alta rapida inline de cliente nuevo y de bicicleta nueva para cliente existente; falla y trabajos; codigo unico `OT-XXXX`; fecha estimada automatica (2 dias habiles); checkbox "solicita presupuesto previo" desmarcado por defecto: marcado nace `EnDiagnostico` con presupuesto obligatorio, desmarcado nace directo `EnReparacion` con presupuesto interno opcional. | `/taller`, `/taller/nueva-ot` (Pag. 2, 6) | `Application/Taller/OrdenTrabajoService.cs`; `Infrastructure/Repositories/TallerRepository.cs`; `Web/Components/Pages/Taller/PanelTaller.razor`, `NuevaOt.razor` | Harness 46 checks OK (OT/codigo unico/OT invalida/fecha); HTTP/SSR por rol; SSR de alta rapida; navegador pendiente | `65122bf`, `61ca17b`, `a7505e0`, `203d677` |
| **HU1.2** - Presupuesto de reparacion | P1 | Implementada (MVP) | Presupuesto unico por OT con items y totales; diagnostico; edicion con justificacion obligatoria; enviar/aprobar/rechazar; rechazo vuelve a EnDiagnostico y reabre al editar. Sin historial de versiones. Para OT sin presupuesto previo el presupuesto es opcional/de referencia interna, editable en EnReparacion sin justificacion obligatoria ni aprobacion. En `EnReparacion` la mano de obra se gestiona desde Seguimiento (solo lectura si el presupuesto fue aprobado). | `/taller/{id}/presupuesto` (Pag. 7) | `PresupuestoService.cs`; `TallerRepository.GuardarPresupuestoAsync`/`Enviar`/`Aprobar`/`Rechazar`; `Presupuesto.Reabrir()`; `Web/.../Taller/PresupuestoOt.razor` | Harness (sin items, sin justificacion, con justificacion, recalculo, aprobar/rechazar/reabrir); HTTP/SSR; navegador pendiente | `65122bf`, `61ca17b` |
| **HU1.3** - Repuestos, tareas y seguimiento OT | P1 | Implementada (MVP) | Asignar/quitar repuestos con stock y movimientos atomicos; tareas Pendiente/EnCurso/Hecha; finalizacion permitida con tareas pendientes mostrando aviso. En `EnReparacion` la tarjeta "Realizar presupuesto" concentra "Repuestos utilizados" y "Mano de obra"; el panel solo muestra Seguimiento en ese estado. | `/taller/{id}/seguimiento` (Pag. 8) | `OrdenTrabajoService.cs`; `TallerRepository.AsignarRepuesto`/`QuitarRepuesto`/tareas/`Finalizar`; `Web/.../Taller/SeguimientoOt.razor` | Harness (stock, duplicado, sin stock, quita/reversa, tareas, finalizacion); HTTP/SSR; navegador pendiente | `65122bf`, `61ca17b` |
| **HU1.4** - Entrega y liquidacion de taller | P2 | Implementada (MVP) | Listado de OT `Finalizado`; total consolidado (repuestos reales + mano de obra aprobada); medio de pago; requiere caja abierta; crea `MovimientoCaja` Ingreso/CobroTaller; OT `Entregado`; garantia 30 dias y WhatsApp simulado. Si la OT no requiere presupuesto previo, la mano de obra se toma del presupuesto interno opcional aunque quede Pendiente. | `/taller/entregas`, `/taller/{id}/entrega` (Pag. 15) | `OrdenTrabajoService.LiquidarAsync`; `TallerRepository.LiquidarOrdenAsync`; `Web/.../Taller/EntregasTaller.razor`, `EntregaOt.razor` | Harness (total 35400, MovimientoCaja, doble liquidacion rechazada); HTTP/SSR; navegador pendiente | `65122bf`, `4851521` |
| **HU2.2** - Descuento automatico de stock | P1 | Implementada (MVP taller) | Asignar repuesto descuenta stock y registra `SalidaOt`; quitar repuesto restaura stock y registra `Reversa`; vista read-only de movimientos y existencias. La venta de mostrador se integra en Sprint 5. | `/taller/{id}/seguimiento`, `/stock/movimientos` (Pag. 10) | `TallerRepository.AsignarRepuestoAsync`/`QuitarRepuestoAsync`; `StockService.BuscarMovimientosAsync`; `Web/.../Stock/Movimientos.razor` | Harness (SalidaOt/Reversa, stock antes/despues); HTTP/SSR por rol; navegador pendiente | `65122bf`, `61ca17b` |

---

## 2. HUs pendientes de la v1.0

| HU | Sprint | Funcionalidad pendiente | Base ya preparada | Pantalla prototipo |
|---|---|---|---|---|
| **HU6.1** - Caja diaria | Sprint 5 | Apertura con monto inicial, ingresos/egresos manuales, integracion con cobros de taller/venta, cierre con arqueo por medio de pago. | `Caja`, `MovimientoCaja`, `EstadoCaja`, `MedioPago`, seed de caja abierta con 3 movimientos. | Pag. 11 |
| **HU6.2** - Rendimiento Taller vs Mostrador | Sprint 5 | Reporte esencial de recaudacion por sector en periodo. | `MovimientoCaja.OrigenTipo`, `Venta`, `OrdenTrabajo`, `Presupuesto`. | Pag. 25 |
| **HU6.3** - Rotacion de productos | Sprint 5 | Ranking de mayor rotacion y productos con stock critico. | `MovimientoStock` (origen Venta/OT), `Producto`. | Pag. 26 |
| **HU6.6** - Reporte de ingresos | Sprint 5 | Ingresos por rango de fechas, origen y medio de pago. | `MovimientoCaja` (`Tipo`, `OrigenTipo`, `MedioPago`, `Importe`, `FechaHora`). | Pag. 31 |
| **HU6.7** - Reporte de egresos | Sprint 5 | Egresos por rango de fechas y categoria. | `MovimientoCaja` (`Tipo = Egreso`, `OrigenTipo = Gasto/Retiro/Otro`). | Pag. 32 |
| **HU3.1 (simplificada)** - Venta simple de mostrador | Sprint 5 (si se habilita) | Venta basica con items, descuento/recargo simple, medio de pago, descuento de stock y movimiento de caja. Sin logica fiscal compleja. | `Venta`, `VentaItem`, recalculo de totales, `MovimientoStock`, `MovimientoCaja`. | Pag. 12 (simplificada) |

---

## 3. HUs diferidas a v2.0 o fuera de la v1.0

| HU | Estado | Motivo / notas |
|---|---|---|
| **HU3.2** - Senas y reservas | Diferida v2.0 | `docs/00` §3: ventas avanzadas diferidas. |
| **HU3.3** - Devoluciones y notas de credito | Diferida v2.0 | `docs/00` §3: ventas avanzadas diferidas. |
| **HU4.4** - Cuentas corrientes y saldos | Diferida v2.0 | `docs/00` §3: finanzas avanzadas diferidas. |
| **HU6.5** - Reporte de deudas y cobros pendientes | Diferida v2.0 | Depende de cuentas corrientes/reservas. |
| **HU5.1 a HU5.4** - Proveedores, ordenes de compra, recepcion y seguimiento | Diferida v2.0 | `docs/00` §3: compras y proveedores diferidos; el ingreso de stock en v1.0 se hace por ajuste manual (HU2.4). |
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
| Pag. 3 a 5 - Paneles Ventas/Compras/Direccion | `/` | Placeholder | Home generica por rol; se completa en Sprint 5 |

---

## 5. Requerimientos no funcionales

| RNF | Estado | Detalle |
|---|---|---|
| **RNF1** - Seguridad de acceso | Implementado | Cookie Auth, `PasswordHasher`, RBAC, rutas protegidas, logout. |
| **RNF2** - Facilidad de uso visual | Parcial | Tema LV, sidebar/topbar, cards, tablas, badges y banners; falta pulir dashboards y algunos componentes. |
| **RNF3** - Integridad de la informacion | Parcial | Transacciones en seed, alta de producto + movimiento, ajuste de stock, OT/presupuesto, asignacion/quita de repuestos y liquidacion + caja; falta atomicidad de venta simple y caja diaria (Sprint 5). |
| **RNF4** - Disponibilidad | Parcial | `/health` real y arranque con BD caida; falta despliegue Docker de la app y monitoreo. |
| **RNF5** - Rendimiento | Parcial | Consultas filtradas y `AsNoTracking`; sin paginacion avanzada. |
| **RNF6** - Respaldo / exportacion | Pendiente | No implementado; fuera del alcance actual. |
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

**Nota:** no existe todavia un proyecto de tests automatizados (xUnit/NUnit). La evidencia proviene de harness temporales contra PostgreSQL (eliminados al finalizar), pruebas HTTP/SSR con cookies por rol y validacion manual del desarrollador.
