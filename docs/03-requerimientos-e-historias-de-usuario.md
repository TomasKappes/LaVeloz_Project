# 03 - Requerimientos e Historias de Usuario

> Requerimientos funcionales globales (`RG`) y detallados (`RD`), no funcionales (`RNF`), matriz de trazabilidad y las **26 Historias de Usuario (`HU`)** con criterios de aceptacion.
> Metodologia de referencia del proyecto: **Scrum** (epicas -> historias de usuario -> sprints). Las pantallas Figma de cada HU estan en `05-especificacion-pantallas-ui.md`; el modelo de datos en `06-modelo-datos-y-reglas-negocio.md`.

---

## 1. Requerimientos Funcionales Globales (RG) y Detallados (RD)

### RG1 - Gestion de taller y reparaciones

**Problematicas que aborda:** P1 Gestion manual del taller; P2 Presupuestos informales.

| Codigo | Requerimiento detallado |
|---|---|
| RD1.1 | Registrar el ingreso de rodado. |
| RD1.2 | Registrar los datos del cliente asociado a cada reparacion. |
| RD1.3 | Registrar el motivo de ingreso y los trabajos solicitados. |
| RD1.4 | Registrar orden de trabajo de reparacion. |
| RD1.5 | Modificar orden de trabajo de reparacion. |
| RD1.6 | Actualizar orden de trabajo con los trabajos realizados. |
| RD1.7 | Actualizar el estado de las reparaciones. |
| RD1.8 | Consultar el estado de las reparaciones. |
| RD1.9 | Registrar la finalizacion y entrega de bicicletas reparadas. |
| RD1.10 | Registrar los cobros correspondientes a los servicios de reparacion. |
| RD1.11 | Consultar datos del cliente. |
| RD1.12 | Consultar rodado. |

### RG2 - Gestion de stock y productos

**Problematica que aborda:** P3 Control de stock visual.

| Codigo | Requerimiento detallado |
|---|---|
| RD2.1 | Registrar nuevos productos. |
| RD2.2 | Modificar los datos de los productos registrados. |
| RD2.3 | Consultar los datos de los productos. |
| RD2.4 | Consultar las existencias disponibles. |
| RD2.5 | Registro de movimientos y ajustes de stock. |
| RD2.6 | Registrar los movimientos de entrada y salida de productos. |
| RD2.7 | Configurar cantidades minimas de stock. |
| RD2.8 | Consultar los productos que requieren reposicion. |
| RD2.9 | Consultar el historial de movimientos de stock. |

> Nota de consistencia: la epica de errores en el documento fuente cita tambien `RD2.10` (auditoria de ajustes); el detalle funcional lista RD2.1-RD2.9. Implementar RD2.10 como *"consultar auditoria/historial de ajustes manuales"* (ver `HU2.4`).

### RG3 - Gestion de ventas y devoluciones

**Problematicas que aborda:** P5 Falta de integracion ventas-inventario; P8 Falta de registro de devoluciones.

| Codigo | Requerimiento detallado |
|---|---|
| RD3.1 | Registrar venta. |
| RD3.2 | Registrar senas y reservas. |
| RD3.3 | Aplicar descuentos y recargos de acuerdo con las politicas comerciales. |
| RD3.4 | Consultar el historial de ventas. |
| RD3.5 | Registrar devoluciones. |
| RD3.6 | Registrar el motivo y la fecha de cada devolucion. |
| RD3.7 | Consultar las devoluciones registradas. |

> Nota de consistencia: las historias citan RD3.5-RD3.8 para devoluciones/historial; el detalle funcional lista RD3.1-RD3.7. Implementar: RD3.5 registrar devolucion, RD3.6 motivo/fecha, RD3.7 nota de credito/impacto en caja y stock, RD3.8 consultar historial (ver `HU3.3`, `HU3.4`).

### RG4 - Gestion de clientes

**Problematica que aborda:** P7 Falta de centralizacion de datos de clientes.

| Codigo | Requerimiento detallado |
|---|---|
| RD4.1 | Registrar los datos de los clientes. |
| RD4.2 | Modificar los datos de los clientes. |
| RD4.3 | Consultar los datos de los clientes. |
| RD4.4 | Consultar el historial de compras y operaciones de cada cliente. |
| RD4.5 | Eliminar cliente. |
| RD4.6 | Registrar saldo pendiente a un cliente. |
| RD4.7 | Consultar saldo pendiente de un cliente. |

> Nota de consistencia: las historias citan RD4.5 (asociar rodados), RD4.6/RD4.7 (historial) y RD4.8/RD4.9 (cuenta corriente). Implementar RD4.8 registrar pago parcial y RD4.9 consultar estado de cuenta (ver `HU4.2`-`HU4.4`). **Eliminar cliente** debe ser baja logica (soft-delete) para no romper trazabilidad historica de OT/ventas.

### RG5 - Gestion de compras a proveedores

**Problematica que aborda:** P4 Compras dependientes de la observacion visual.

| Codigo | Requerimiento detallado |
|---|---|
| RD5.1 | Registrar los datos de los proveedores. |
| RD5.2 | Modificar los datos de los proveedores. |
| RD5.3 | Consultar los datos de los proveedores. |
| RD5.4 | Registrar ordenes de compra. |
| RD5.5 | Registrar los articulos y cantidades solicitadas en cada pedido. |
| RD5.6 | Registrar la recepcion de mercaderia. |
| RD5.7 | Registrar las cantidades de articulos recibidos. |
| RD5.8 | Consultar el estado de los pedidos realizados. |
| RD5.9 | Consultar el historial de compras realizadas. |
| RD5.10 | Actualizar estado del pedido. |

### RG6 - Gestion de caja

**Problematica que aborda:** P9 Falta de informacion historica de ventas (y control diario de caja).

| Codigo | Requerimiento detallado |
|---|---|
| RD6.1 | Registrar la apertura diaria de caja. |
| RD6.2 | Registrar los ingresos y egresos de dinero. |
| RD6.3 | Registrar los medios de pago correspondientes a los movimientos de caja. |
| RD6.4 | Registrar el cierre diario de caja. |
| RD6.5 | Consultar los movimientos de caja. |

> Nota de consistencia: la epica RG6/RG7 comparte numeracion en las historias (`HU6.2` cita RD6.6/RD6.7, `HU6.3` RD6.8). Implementar RD6.6 reportes de facturacion por sector, RD6.7 montos por rubro (mano de obra/repuestos/mostrador), RD6.8 rotacion de productos.

### RG7 - Gestion de informes

**Problematica que aborda:** P6 Falta de informacion estadistica para decidir.

| Codigo | Requerimiento detallado |
|---|---|
| RD7.1 | Generar reportes estadisticos de ventas mensuales y anuales. |
| RD7.2 | Generar reportes de los servicios realizados. |
| RD7.3 | Generar reporte sobre productos de mayor rotacion mensual y anual. |
| RD7.4 | Generar reporte de egresos. |
| RD7.5 | Generar reporte de deuda. |
| RD7.6 | Generar reporte de cobros pendientes. |
| RD7.7 | Generar reporte de ingresos. |
| RD7.8 | Emitir comprobante de venta. |

---

## 2. Matriz de trazabilidad (Problematica -> RG -> HU -> Pantalla)

| Prob. | RG | HU | Pantalla prototipo (pag.) |
|---|---|---|---|
| P1, P2 | RG1 | HU1.1 Ingreso de rodado | Pag. 6 |
| P1, P2 | RG1 | HU1.2 Presupuesto | Pag. 7 |
| P1 | RG1 | HU1.3 Repuestos y seguimiento | Pag. 8 |
| P1, P5 | RG1 | HU1.4 Entrega y liquidacion | Pag. 15 |
| P3 | RG2 | HU2.1 Catalogo unificado | Pag. 19 |
| P3, P5 | RG2 | HU2.2 Descuento automatico stock | Pag. 10 |
| P3, P4 | RG2 | HU2.3 Alertas / stock minimo | Pag. 20 |
| P3 | RG2 | HU2.4 Auditoria y ajustes | Pag. 29 |
| P5 | RG3 | HU3.1 Venta presencial | Pag. 12 |
| P5 | RG3 | HU3.2 Senas y reservas | Pag. 13 |
| P8, P5 | RG3 | HU3.3 Devoluciones | Pag. 14 |
| P9, P5 | RG3 | HU3.4 Historial comercial | Pag. 28 |
| P7 | RG4 | HU4.1 Ficha de cliente | Pag. 16 |
| P7, P1 | RG4 | HU4.2 Rodados por cliente | Pag. 9 |
| P7 | RG4 | HU4.3 Historial compras/servicios | Pag. 17 |
| P7 | RG4 | HU4.4 Cuenta corriente y saldos | Pag. 18 |
| P4 | RG5 | HU5.1 Proveedores | Pag. 21 |
| P4 | RG5 | HU5.2 Orden de compra | Pag. 22 |
| P4, P3 | RG5 | HU5.3 Recepcion e impacto en stock | Pag. 23 |
| P4 | RG5 | HU5.4 Seguimiento/historial compras | Pag. 24 |
| P9 | RG6 | HU6.1 Caja diaria | Pag. 11 |
| P6 | RG7 | HU6.2 Reportes por unidad de negocio | Pag. 25 |
| P6 | RG7 | HU6.3 Rotacion de productos | Pag. 26 |
| P6, P9 | RG7 | HU6.4 Historial de ventas/volumenes | Pag. 27 |
| P6 | RG7 | HU6.5 Reporte de deudas | Pag. 30 |
| P6 | RG7 | HU6.6 Reporte de ingresos | Pag. 31 |
| P6 | RG7 | HU6.7 Reporte de egresos | Pag. 32 |
| Transversal | RNF1 | Login y dashboards por rol | Pag. 1-5 |

---

## 3. Requerimientos No Funcionales (RNF1-RNF9)

| Codigo | Requerimiento | Criterio medible / implicancia tecnica |
|---|---|---|
| RNF1 | **Seguridad de acceso:** solo usuarios autorizados. | Login con usuario/clave; sesiones por rol (RBAC); menu y rutas segun rol; boton "Cerrar sesion" en sidebar. |
| RNF2 | **Facilidad de uso visual:** interfaz sencilla, clara e intuitiva, sin conocimientos tecnicos avanzados. | Layout consistente Sidebar+Topbar+Cards+Tablas; lenguaje operativo en espanol rioplatense; estados visibles con badges. |
| RNF3 | **Integridad de la informacion:** datos consistentes y correctamente relacionados entre ventas, stock, reparaciones y cobros. | Transacciones atomicas: venta descuenta stock y mueve caja; OT guarda repuestos y descuenta stock; devolucion reingresa stock si aplica; recepcion suma stock. |
| RNF4 | **Disponibilidad:** 24x7, acceso concurrente operativo y del dueno fuera de horario. | App web accesible en red local/internet; multiples sesiones concurrentes por rol. |
| RNF5 | **Rendimiento:** respuestas preferentemente < 1 minuto. | Consultas paginadas/filtradas; busquedas por codigo/nombre/DNI; sin bloqueos en mostrador. |
| RNF6 | **Respaldo de informacion:** copias de seguridad recuperables. | Backups programados de BD con retencion definida; exportacion de planillas/reportes (PDF/Excel). |
| RNF7 | **Confidencialidad:** proteger datos personales de clientes e informacion comercial. | RBAC estricto, contrasenas hasheadas, sin PII en logs; reportes solo para rol dueno (o autorizado). |
| RNF8 | **Capacidad de almacenamiento:** crecer con clientes, bicis, reparaciones, ventas, articulos, proveedores y movimientos economicos. | Esquema relacional normalizado + indices por fechas/estados/codigos; sin limites rigidos de catalogo. |
| RNF9 | **Compatibilidad:** usar equipos disponibles sin modificar infraestructura. | App web responsive basica en navegadores modernos; sin plugins propietarios. |

---

## 4. Historias de Usuario (26) con criterios de aceptacion

### RG1 - Epica: Gestion Integral del Taller y Reparaciones

#### HU1.1 - Registro de Ingreso de Rodados al Taller (Pag. 6)
- **Como:** Mecanico / Encargado de taller.
- **Quiero:** Registrar digitalmente la recepcion de una bicicleta asociandole la ficha del cliente, caracteristicas del rodado y motivo de ingreso.
- **Para:** Eliminar las fichas de papel, evitar la desvinculacion de bicicletas con sus duenos y mantener trazabilidad del servicio.
- **RDs asociados:** RD1.1, RD1.2, RD1.3, RD1.4.
- **Criterios de aceptacion:**
  - El sistema permite registrar/buscar al cliente que entrega el rodado (por DNI o apellido) y crear una ficha nueva si no existe.
  - Permite ingresar marca, modelo, color, numero de cuadro (si visible) y la falla declarada / trabajos solicitados, sin mecanico asignado obligatorio (ADR-021).
  - Al confirmar, genera automaticamente una **OT con codigo unico** (ej. OT-0146) con fecha estimada de entrega (48-72 h habiles).
  - Toda OT recien creada nace en estado **"En diagnostico"**, salvo que no requiera presupuesto previo, que nace **"En reparacion"** (ADR-014).
  - Las bicicletas ya asociadas al cliente se ofrecen seleccionables sin recargar datos (ver HU4.2).

#### HU1.2 - Emision y Aprobacion de Presupuestos (Pag. 7)
- **Como:** Mecanico de taller.
- **Quiero:** Generar un presupuesto digital desglosando mano de obra y repuestos, e incorporar actualizaciones ante imprevistos tecnicos.
- **Para:** Contar con un respaldo formal del monto cotizado y evitar desacuerdos con el cliente al momento del cobro.
- **RDs asociados:** RD1.5, RD1.6.
- **Criterios de aceptacion:**
  - Permite cargar items (repuestos y mano de obra) una vez diagnosticada la OT, con tipo, descripcion, cantidad, precio unitario y subtotal.
  - Calcula automaticamente en tiempo real: subtotal repuestos, subtotal mano de obra y **total presupuestado**.
  - Permite modificar el presupuesto si surgen trabajos adicionales, **exigiendo justificacion obligatoria** por cada cambio (sin justificacion el sistema no guarda: banner `!`).
  - Registra versionado del presupuesto (ej. "version 2") con historial consultable y estado de aprobacion del cliente.

#### HU1.3 - Asignacion de Repuestos y Seguimiento de Estado (Pag. 8)
- **Como:** Mecanico de taller.
- **Quiero:** Asentar los repuestos consumidos, las tareas ejecutadas y actualizar el estado de avance de la OT.
- **Para:** Informar con precision la situacion actual de cada rodado y llevar control de componentes utilizados.
- **RDs asociados:** RD1.6, RD1.7, RD1.8.
- **Criterios de aceptacion:**
  - Permite asignar/quitar repuestos durante la reparacion con cantidad y stock restante visible; al guardar, descuenta stock (ver HU2.2).
  - Permite registrar tareas de la reparacion con estado propio (Hecha / En curso / Pendiente).
  - Permite cambiar el estado de la OT (flujo: Ingreso -> Diagnostico -> Presupuesto -> Reparacion -> Finalizado -> Entregado) y, al pasar a **"Finalizado"**, registra formalmente las tareas terminadas.
  - Al finalizar, genera/envia **notificacion al cliente** (canal WhatsApp con telefono cargado) indicando que el rodado esta listo para retirar.

#### HU1.4 - Entrega y Liquidacion de Servicios de Taller (Pag. 15)
- **Como:** Cajero / Vendedor.
- **Quiero:** Consultar una OT finalizada, concretar la entrega del rodado y transferir los importes a la caja comercial.
- **Para:** Garantizar el cobro exacto de repuestos y mano de obra sin duplicar la carga de datos.
- **RDs asociados:** RD1.10, RD1.11.
- **Criterios de aceptacion:**
  - Permite registrar el retiro **unicamente** si la OT esta en estado "Finalizado"; las OT en reparacion no habilitan el boton de entrega (banner `!`).
  - Al confirmar el retiro, envia automaticamente el **total consolidado** (repuestos + mano de obra) al modulo de cobro/caja.
  - Una vez procesado el retiro y envio a cobro, actualiza la OT a **"Entregada y Liquidada"** e indica garantia de mano de obra (30 dias).

### RG2 - Epica: Gestion de Inventario, Productos y Repuestos

#### HU2.1 - Alta y Catalogo Unificado de Productos (Pag. 19)
- **Como:** Encargado de stock / Administrador.
- **Quiero:** Registrar y clasificar bicicletas, repuestos y accesorios en un catalogo digital unico con precios y caracteristicas.
- **Para:** Eliminar el control visual y disponer de una base centralizada de productos.
- **RDs asociados:** RD2.1, RD2.2, RD2.3.
- **Criterios de aceptacion:**
  - Permite registrar nuevos productos/repuestos con datos obligatorios: codigo, categoria, marca, precio de costo y precio de venta (+ descripcion, stock inicial, stock minimo, unidad).
  - Al confirmar el alta, debe quedar **habilitado automaticamente** para venta directa.
  - Todo articulo dado de alta debe quedar disponible para asignarse en reparaciones del taller (disponibilidad "Venta y taller" segun categoria/tipo).

#### HU2.2 - Descuento Automatico de Stock en Tiempo Real (Pag. 10)
- **Como:** Vendedor / Mecanico.
- **Quiero:** Que las existencias se descuenten automaticamente al realizar una venta en mostrador o asignar repuestos en taller.
- **Para:** Mantener el stock real actualizado sin intervenciones manuales posteriores.
- **RDs asociados:** RD2.4, RD2.6.
- **Criterios de aceptacion:**
  - Al confirmarse una venta directa, descuenta inmediatamente las unidades vendidas.
  - Al guardarse una OT con repuestos asignados, descuenta inmediatamente las unidades asignadas.
  - Toda actualizacion se refleja **en tiempo real** y queda en la traza de movimientos con origen (Venta/OT), hora, usuario y stock antes/despues (banner informativo `i`: "No se carga nada a mano").

#### HU2.3 - Gestion de Alertas y Stock Minimo (Pag. 20)
- **Como:** Encargado de compras / Administrador.
- **Quiero:** Configurar un nivel de stock minimo por articulo y consultar un listado de productos criticos.
- **Para:** Anticipar desabastecimiento de repuestos clave sin depender de revisiones a ojo.
- **RDs asociados:** RD2.7, RD2.8. (Informe de reposicion.)
- **Criterios de aceptacion:**
  - Permite configurar el stock minimo por producto (stock actual vs. nuevo minimo).
  - Al consultar el informe de reposicion, lista todos los productos con existencia **<= stock minimo**, con advertencia visual de criticidad (Critico / En el limite / Bajo minimo).
  - Desde el informe se puede **generar una orden de compra con los criticos**.

#### HU2.4 - Auditoria y Ajustes Manuales de Inventario (Pag. 29)
- **Como:** Administrador del comercio.
- **Quiero:** Realizar correcciones manuales en existencias fundamentando el motivo (rotura, perdida o balance fisico) y auditar el historial de movimientos.
- **Para:** Mantener confiabilidad del inventario ante discrepancias o incidentes operativos.
- **RDs asociados:** RD2.5, RD2.9 (y auditoria RD2.10 segun nota de consistencia).
- **Criterios de aceptacion:**
  - Permite ajustes manuales (stock en sistema vs. conteo fisico) con motivo (Rotura/Perdida/Balance) y **justificacion obligatoria**: sin justificacion el boton "Confirmar ajuste" no se habilita (banner `!`).
  - Al confirmar, actualiza inmediatamente la cantidad disponible.
  - Todo ajuste queda en el historial de trazabilidad con fecha, tipo, origen/justificacion, cantidad, saldo, usuario y accion "Ver detalle".

### RG3 - Epica: Gestion Comercial de Ventas y Devoluciones

#### HU3.1 - Registro de Venta Presencial y Medios de Pago (Pag. 12)
- **Como:** Vendedor / Cajero.
- **Quiero:** Procesar la venta minorista de bicicletas, repuestos y accesorios registrando importes y medios de pago.
- **Para:** Reemplazar el registro informal en Excel por comprobantes digitales consolidados.
- **RDs asociados:** RD3.1, RD3.3, RD3.4, RD7.8.
- **Criterios de aceptacion:**
  - Permite cargar articulos (por codigo/nombre y cantidad) de una venta de mostrador, con subtotal por item y total automatico.
  - Permite seleccionar el medio de pago (efectivo, tarjeta o transferencia) y descuento/recargo segun politica (ej. 5% descuento en efectivo; recargo en cuotas tarjeta). Descuentos > 10% requieren autorizacion del dueno (banner `i`).
  - Al confirmar, procesa el cobro por el monto total y emite el comprobante (Factura B si efectivo > $100.000, ticket en montos menores).
  - Toda venta cobrada actualiza inmediatamente el saldo y los movimientos de la caja activa, y descuenta stock (HU2.2).

#### HU3.2 - Registro de Senas y Reservas de Productos (Pag. 13)
- **Como:** Vendedor.
- **Quiero:** Registrar pagos parciales (senas) para congelar el precio o reservar bicicletas y repuestos a pedido.
- **Para:** Asegurar la operacion comercial y llevar control de saldos pendientes de pago.
- **RDs asociados:** RD3.2.
- **Criterios de aceptacion:**
  - Permite registrar una reserva ingresando cliente (obligatorio), producto y monto de sena, validando **sena minima del 30%** del precio (control visible: sena minima / stock libre antes-despues / precio congelado = Si).
  - Al confirmar, asocia obligatoriamente la operacion al cliente y descuenta inmediatamente la unidad del **stock libre** (no borra stock fisico hasta la venta final).
  - Calcula y registra el **saldo restante** (precio - sena) y la reserva queda accionable ("Cobrar saldo" / "Anular") en el listado de activas.

#### HU3.3 - Gestion Integral de Devoluciones (Pag. 14)
- **Como:** Vendedor / Cajero.
- **Quiero:** Procesar la devolucion parcial o total de un producto asentando motivo, fecha y resolucion del reintegro.
- **Para:** Garantizar transparencia postventa y controlar el reingreso de mercaderia al stock.
- **RDs asociados:** RD3.5, RD3.6, RD3.7 (resolucion/nota de credito segun nota de consistencia).
- **Criterios de aceptacion:**
  - Permite iniciar una devolucion validando el **comprobante de venta previo** presentado (nro., fecha dentro de 7 dias corridos, cliente).
  - Permite seleccionar el/los articulos a devolver con motivo/causa (ej. "No es compatible") y resolucion (Nota de credito / Cambio).
  - Al confirmar, reintegra automaticamente las unidades al stock **solo si la causa habilita el reingreso** (ej. empaque original = Si).
  - Genera automaticamente la nota de credito/comprobante de devolucion reflejando el movimiento en caja (egreso) y en stock.

#### HU3.4 - Consulta e Historial de Operaciones Comerciales (Pag. 28)
- **Como:** Vendedor / Administrador.
- **Quiero:** Consultar el historial de comprobantes de venta filtrando por fecha, cliente o vendedor.
- **Para:** Verificar operaciones pasadas, resolver reclamos y auditar transacciones diarias.
- **RDs asociados:** RD3.4.
- **Criterios de aceptacion:**
  - Permite buscar/filtrar ventas registradas por rango de fechas, nro. de comprobante, cliente y/o vendedor, con KPI de cantidad de comprobantes encontrados.
  - Al seleccionar una venta, despliega el **detalle completo** (productos, cantidades, precios, descuento, medio de pago y total) con accion "Reimprimir".

### RG4 - Epica: Gestion Centralizada de Clientes y Trazabilidad

#### HU4.1 - Alta y Actualizacion de Ficha de Cliente (Pag. 16)
- **Como:** Vendedor / Recepcionista de taller.
- **Quiero:** Registrar y modificar datos personales y de contacto en una base centralizada.
- **Para:** Disponer de una fuente unica de informacion y evitar perdida de datos de contacto.
- **RDs asociados:** RD4.1, RD4.2, RD4.3.
- **Criterios de aceptacion:**
  - Permite registrar un nuevo cliente con nombre/apellido y telefono obligatorios; DNI/CUIT y correo electronico son opcionales (ADR-022), al igual que domicilio y localidad.
  - Antes de confirmar, **valida que el DNI no exista** si se informa (banner de exito `✓`: "no existe en la base; se puede crear la ficha unica").
  - Al superar la validacion, crea una ficha unica identificatoria; permite buscar por nombre/DNI/telefono y acciones Ver ficha/Editar.

#### HU4.2 - Asociacion y Registro de Rodados por Cliente (Pag. 9)
- **Como:** Mecanico / Recepcionista de taller.
- **Quiero:** Vincular una o varias bicicletas (marca, modelo, numero de cuadro) a la ficha del cliente.
- **Para:** Identificar rapidamente la propiedad del rodado al momento de su ingreso al taller.
- **RDs asociados:** RD4.5 (segun nota de consistencia; detalle funcional: asociar rodado).
- **Criterios de aceptacion:**
  - Permite registrar un nuevo rodado desde la ficha de un cliente existente (marca, modelo, tipo, color, nro. de cuadro, observaciones).
  - Al confirmar, asocia permanentemente la bicicleta al perfil del cliente.
  - Los rodados asociados quedan disponibles para seleccionar al crear futuras OT sin recargar datos (banner `✓`).

#### HU4.3 - Consulta de Historial de Compras y Servicios (Pag. 17)
- **Como:** Vendedor / Mecanico.
- **Quiero:** Visualizar el historial completo de reparaciones, repuestos reemplazados y compras de un cliente.
- **Para:** Ofrecer seguimiento personalizado, verificar garantias y conocer antecedentes de cada vehiculo.
- **RDs asociados:** RD4.4 (y consulta de saldos RD4.6/RD4.7 segun nota de consistencia).
- **Criterios de aceptacion:**
  - Permite buscar y acceder al perfil completo de un cliente registrado.
  - Al ingresar, despliega en **orden cronologico** el historial de ventas/compras del cliente (fecha, comprobante, detalle, importe, ver comprobante) con KPIs (compras, OT, bicicletas, total operado, saldo pendiente).
  - Junto al historial comercial, lista todas las OT asociadas a las bicicletas del cliente (fecha, OT, bicicleta, repuestos reemplazados, garantia vigente/vencida, ver OT).

#### HU4.4 - Gestion de Cuentas Corrientes y Saldos Pendientes (Pag. 18)
- **Como:** Cajero / Administrador.
- **Quiero:** Registrar saldos adeudados o a favor de un cliente y consultar el estado de su cuenta corriente.
- **Para:** Mantener control de pagos diferidos, arreglos de taller a saldar o facilidades comerciales.
- **RDs asociados:** RD4.6, RD4.7 (segun detalle) y RD4.8/RD4.9 (segun nota de consistencia).
- **Criterios de aceptacion:**
  - Permite registrar pagos parciales sobre un saldo pendiente (importe + medio de pago) con **recalculo inmediato** del saldo (Debe/Haber/Saldo).
  - El estado de cuenta actualizado se visualiza en la ficha del cliente con leyenda de politica (banner `!`): cuenta corriente solo corporativos o autorizados por el dueno.
  - Permite imprimir el estado de cuenta.

### RG5 - Epica: Gestion de Compras y Abastecimiento

#### HU5.1 - Administracion de Proveedores (Pag. 21)
- **Como:** Encargado de compras.
- **Quiero:** Registrar y actualizar informacion de contacto, CUIT y condiciones comerciales de los proveedores.
- **Para:** Mantener un catalogo organizado de distribuidores y agilizar la emision de pedidos.
- **RDs asociados:** RD5.1, RD5.2, RD5.3.
- **Criterios de aceptacion:**
  - Permite dar de alta un nuevo distribuidor con razon social, CUIT (obligatorio), contacto, telefono/WhatsApp, correo, rubros que provee, condicion de pago y canal de pedido.
  - Al confirmar, almacena los datos del distribuidor.
  - Todo distribuidor almacenado queda disponible para seleccionarse al emitir ordenes de compra (acciones Editar / Nueva OC).

#### HU5.2 - Generacion y Emision de Ordenes de Compra (Pag. 22)
- **Como:** Encargado de compras.
- **Quiero:** Crear ordenes de compra digitales seleccionando repuestos/bicicletas y definiendo cantidades por proveedor.
- **Para:** Formalizar pedidos basandose en requerimientos reales y no en estimaciones.
- **RDs asociados:** RD5.4, RD5.5.
- **Criterios de aceptacion:**
  - Permite seleccionar un proveedor registrado y agregar articulos a reponer con cantidades solicitadas (stock actual visible por item).
  - Calcula resumen automatico (articulos, unidades, costo estimado).
  - Al confirmar, emite formalmente una OC asignandole por defecto el estado **"Pendiente / Enviada"**; permite guardar borrador.

#### HU5.3 - Recepcion de Mercaderia e Impacto Directo en Stock (Pag. 23)
- **Como:** Encargado de deposito / Stock.
- **Quiero:** Registrar la recepcion verificando cantidades contra la OC e impactar el inventario automaticamente.
- **Para:** Reemplazar el control en papel e ingresar productos al catalogo disponible de inmediato.
- **RDs asociados:** RD5.6, RD5.7 (y actualizacion de estado RD5.8 segun nota de consistencia).
- **Criterios de aceptacion:**
  - Permite registrar la recepcion de un pedido (nro. OC y remito) confirmando por item las cantidades efectivamente recibidas (control pedido vs. recibido).
  - Al confirmar, suma automaticamente las cantidades recibidas al stock disponible (stock antes -> despues visible).
  - Una vez actualizado el stock, cambia el estado de la OC asociada a **"Completada"** (mensaje `✓`); permite registrar faltantes.

#### HU5.4 - Seguimiento e Historial de Pedidos de Compra (Pag. 24)
- **Como:** Administrador / Encargado de compras.
- **Quiero:** Consultar el estado de los pedidos y auditar el historial de compras efectuadas.
- **Para:** Controlar cumplimiento de distribuidores y analizar costos de abastecimiento.
- **RDs asociados:** RD5.8, RD5.9, RD5.10.
- **Criterios de aceptacion:**
  - Permite filtrar pedidos por proveedor y/o estado (Pendiente / Parcial / Recibido) y por nro. de OC, con KPIs (pendientes, parciales, recibidas del mes, compras del mes).
  - Al aplicar filtros, despliega el listado con OC, proveedor, fecha estimada de llegada, total y estado visibles, con acciones Ver detalle / Recibir.

### RG6/RG7 - Epica: Gestion de Caja, Finanzas y Reportes Estadisticos

#### HU6.1 - Apertura, Control de Movimientos y Cierre de Caja (Pag. 11)
- **Como:** Cajero / Administrador.
- **Quiero:** Registrar el inicio de jornada con monto inicial, asentar egresos e ingresos extraordinarios y ejecutar el cierre diario de caja.
- **Para:** Auditar el flujo de dinero, conciliar montos cobrados por medio de pago y evitar inconsistencias financieras.
- **RDs asociados:** RD6.1, RD6.2, RD6.3, RD6.4, RD6.5.
- **Criterios de aceptacion:**
  - Permite abrir caja con fecha y monto inicial en efectivo; registrar ingresos/egresos extraordinarios (tipo, concepto, medio, importe) con saldo esperado.
  - Al finalizar la jornada, permite **arqueo** ingresando montos declarados (efectivo contado, tarjeta lote, transferencias) y compara automaticamente contra lo registrado por ventas+taller, mostrando diferencia por medio (ej. transferencia -$1.000).
  - Como resultado, genera formalmente la **planilla de cierre de caja** con detalle y diferencias; permite exportarla y ver comprobantes de movimientos.

#### HU6.2 - Reportes Estadisticos y Rendimiento por Unidad de Negocio (Pag. 25)
- **Como:** Dueno del comercio.
- **Quiero:** Generar reportes graficos comparativos de facturacion mensual/anual discriminando taller vs. comercial.
- **Para:** Analizar rentabilidad real de cada sector y tomar decisiones basadas en datos solidos.
- **RDs asociados:** RD6.6, RD6.7 (ver nota de consistencia RG6) / RD7.1, RD7.2.
- **Criterios de aceptacion:**
  - Permite seleccionar periodo (desde/hasta) y vista (mensual/anual) para consultar el informe consolidado.
  - Al generar, muestra el monto total recaudado del periodo y lo desagrega en **tres rubros**: mano de obra, repuestos en taller y ventas directas en mostrador (montos, % y grafico mensual).
  - Permite exportar PDF e imprimir.

#### HU6.3 - Analisis de Rotacion de Productos e Inventario (Pag. 26)
- **Como:** Dueno / Encargado de compras.
- **Quiero:** Consultar un ranking con productos de mayor y menor rotacion.
- **Para:** Optimizar decisiones de compra, evitar capital inmovilizado y planificar promociones.
- **RDs asociados:** RD6.8 / RD7.3.
- **Criterios de aceptacion:**
  - Permite consultar rotacion filtrando por rango de fechas y categoria.
  - Al ejecutar la consulta, genera ranking ordenado de mayor salida (unidades) con accion "Ver producto" y grafico de barras Top.
  - Junto al ranking, lista los articulos **sin movimiento** en el periodo con stock y capital inmovilizado.

#### HU6.4 - Auditoria e Historial de Ventas y Volumenes de Operacion (Pag. 27)
- **Como:** Dueno del comercio.
- **Quiero:** Consultar la evolucion historica de la cantidad de transacciones en diferentes dias/meses/temporadas.
- **Para:** Identificar picos de demanda, evaluar crecimiento y comparar rendimiento interanual.
- **RDs asociados:** RD7.1 (la epica cita RD6.6 / "Problematica 10" en el documento fuente; aplicar como reporte de evolucion de operaciones).
- **Criterios de aceptacion:**
  - Permite consultar informacion historica aplicando filtros comparativos entre periodos (ej. Octubre 2026 vs. Octubre 2025), agrupacion (mes) y exportacion.
  - Al comparar, calcula y muestra indicadores claros de variacion (operaciones periodo A/B, % y diferencia absoluta) y mes pico.
  - Despliega graficos comparativos de evolucion mensual por anio.

#### HU6.5 - Generacion de Reporte de Deudas y Cobros Pendientes (Pag. 30)
- **Como:** Dueno / Administrador.
- **Quiero:** Generar un reporte consolidado de deudas de clientes y cobros pendientes por ventas o taller.
- **Para:** Monitorear capital pendiente, identificar cuentas vencidas y gestionar cobranza oportunamente.
- **RDs asociados:** RD7.5, RD7.6.
- **Criterios de aceptacion:**
  - Permite generar un listado detallado de todos los clientes con saldos deudores activos/pagos pendientes a una fecha de corte, con origen (venta comercial / reserva-sena / OT), operacion, fecha y monto adeudado.
  - Calcula y exhibe el **monto total acumulado** y subtotales por origen (ventas comerciales, reservas/senas, OT) con cantidad de clientes.
  - Permite buscar por cliente/origen, exportar y acciones "Ver cuenta" / "Registrar cobro".

#### HU6.6 - Generacion de Reporte Consolidado de Ingresos (Pag. 31)
- **Como:** Dueno / Administrador.
- **Quiero:** Generar reportes detallados de ingresos de dinero en un periodo, discriminando origen y medio de pago.
- **Para:** Controlar flujo real de entradas y liquidez disponible por canal de cobro.
- **RDs asociados:** RD7.7.
- **Criterios de aceptacion:**
  - Permite filtrar por rango de fechas y por medio de pago (efectivo, transferencia, tarjeta).
  - Al generar, detalla ingresos por origen (ventas directas, cobros de taller, senas, cancelacion de saldos) con fecha, comprobante, medio e importe.
  - Presenta el **total general** del periodo junto con **subtotales por medio de pago**.

#### HU6.7 - Generacion de Reporte Consolidado de Egresos (Pag. 32)
- **Como:** Dueno / Administrador.
- **Quiero:** Generar reportes detallados de egresos y salidas de dinero en un periodo.
- **Para:** Auditar gastos operativos, compras a proveedores y devoluciones para controlar el balance financiero.
- **RDs asociados:** RD7.4.
- **Criterios de aceptacion:**
  - Permite consultar egresos filtrando por rango de fechas y categoria/concepto, con exportacion.
  - Al ejecutar la consulta, lista cada salida con fecha, concepto (pago a proveedores / reintegro por devolucion / gasto general de caja), detalle, medio de pago y monto.
  - Calcula y muestra el **total acumulado de egresos** del periodo y subtotales por categoria.

---

**Siguiente documento:** `04-sistema-diseno-y-roles.md`
