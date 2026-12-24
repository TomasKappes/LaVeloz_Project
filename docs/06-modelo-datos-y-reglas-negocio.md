# 06 - Modelo de Datos y Reglas de Negocio

> Esquema relacional inferido de los prototipos y las HU, listo para migraciones ORM/SQL. Incluye DER en Mermaid, diccionario de entidades, maquinas de estado y formulas/reglas exactas.
> **Convenciones:** PK `id` autoincremental salvo codigos visibles (`codigo`, `nro_ot`, `nro_venta`...); dinero `DECIMAL(12,2)`; fechas `TIMESTAMP`; baja logica `activo BOOLEAN`.

---

## 1. Diagrama Entidad-Relacion (DER)

```mermaid
erDiagram
    USUARIO ||--o{ ORDEN_TRABAJO : "mecanico_asignado"
    USUARIO ||--o{ VENTA : "vende"
    USUARIO ||--o{ MOVIMIENTO_STOCK : "registra"
    USUARIO ||--o{ MOVIMIENTO_CAJA : "registra"
    ROL ||--o{ USUARIO : tiene

    CLIENTE ||--o{ RODADO : posee
    CLIENTE ||--o{ ORDEN_TRABAJO : entrega
    CLIENTE ||--o{ VENTA : compra
    CLIENTE ||--o{ RESERVA : reserva
    CLIENTE ||--o{ CUENTA_MOVIMIENTO : debe_haber

    RODADO ||--o{ ORDEN_TRABAJO : entra_a

    ORDEN_TRABAJO ||--o{ PRESUPUESTO : versiona
    PRESUPUESTO ||--o{ PRESUPUESTO_ITEM : contiene
    ORDEN_TRABAJO ||--o{ OT_REPUESTO : consume
    ORDEN_TRABAJO ||--o{ OT_TAREA : tiene
    PRESUPUESTO_ITEM }o--|| PRODUCTO : referencia_opcional

    PRODUCTO ||--o{ MOVIMIENTO_STOCK : genera
    PRODUCTO ||--o{ VENTA_ITEM : se_vende
    PRODUCTO ||--o{ OT_REPUESTO : se_asigna
    PRODUCTO ||--o{ RESERVA : se_reserva
    PRODUCTO ||--o{ OC_ITEM : se_pide
    PRODUCTO ||--o{ RECEPCION_ITEM : se_recibe

    VENTA ||--o{ VENTA_ITEM : contiene
    VENTA ||--o{ DEVOLUCION : puede_generar
    VENTA }o--o| ORDEN_TRABAJO : liquida
    DEVOLUCION ||--o{ DEVOLUCION_ITEM : contiene

    PROVEEDOR ||--o{ ORDEN_COMPRA : recibe
    ORDEN_COMPRA ||--o{ OC_ITEM : contiene
    ORDEN_COMPRA ||--o{ RECEPCION : tiene

    CAJA ||--o{ MOVIMIENTO_CAJA : contiene
    VENTA }o--o| MOVIMIENTO_CAJA : genera_ingreso
    ORDEN_TRABAJO }o--o| MOVIMIENTO_CAJA : genera_cobro
    DEVOLUCION }o--o| MOVIMIENTO_CAJA : genera_egreso

    USUARIO {
        int id PK
        string usuario UK
        string nombre
        string rol FK
        string iniciales
        string password_hash
        bool activo
    }
    ROL {
        int id PK
        string nombre UK
    }
    CLIENTE {
        int id PK
        string nombre
        string dni UK
        string telefono
        string email
        string domicilio
        string localidad
        bool activo
    }
    RODADO {
        int id PK
        int cliente_id FK
        string marca
        string modelo
        string tipo
        string color
        string nro_cuadro
        string observaciones
    }
    ORDEN_TRABAJO {
        int id PK
        string codigo UK
        int cliente_id FK
        int rodado_id FK
        int? mecanico_id FK
        string falla_declarada
        string trabajos_solicitados
        string diagnostico
        string estado
        date fecha_ingreso
        date fecha_entrega_estimada
        timestamp fecha_finalizado
        timestamp fecha_entregado
    }
    PRESUPUESTO {
        int id PK
        int ot_id FK
        int version
        string estado_aprobacion
        decimal total_repuestos
        decimal total_mano_obra
        decimal total
        string justificacion
    }
    PRESUPUESTO_ITEM {
        int id PK
        int presupuesto_id FK
        string tipo
        int producto_id FK
        string descripcion
        int cantidad
        decimal precio_unitario
        decimal subtotal
    }
    OT_REPUESTO {
        int id PK
        int ot_id FK
        int producto_id FK
        int cantidad
    }
    OT_TAREA {
        int id PK
        int ot_id FK
        string tarea
        string estado
    }
    PRODUCTO {
        int id PK
        string codigo UK
        string descripcion
        string categoria
        string marca
        decimal precio_costo
        decimal precio_venta
        int stock_actual
        int stock_reservado
        int stock_minimo
        string unidad
        string disponible_en
        bool activo
    }
    MOVIMIENTO_STOCK {
        int id PK
        int producto_id FK
        string tipo
        string origen_tipo
        string origen_ref
        string justificacion
        int cantidad
        int stock_antes
        int stock_despues
        int usuario_id FK
        timestamp fecha
    }
    PROVEEDOR {
        int id PK
        string razon_social
        string cuit UK
        string contacto
        string telefono
        string email
        string rubros
        string condicion_pago
        string canal_pedido
        bool activo
    }
    ORDEN_COMPRA {
        int id PK
        string codigo UK
        int proveedor_id FK
        date entrega_estimada
        string estado
        decimal total_estimado
    }
    OC_ITEM {
        int id PK
        int oc_id FK
        int producto_id FK
        int cantidad_solicitada
        decimal costo_estimado
    }
    RECEPCION {
        int id PK
        int oc_id FK
        string nro_remito
        date fecha_recepcion
    }
    RECEPCION_ITEM {
        int id PK
        int recepcion_id FK
        int producto_id FK
        int cantidad_pedida
        int cantidad_recibida
        bool confirmado
    }
    VENTA {
        int id PK
        string codigo UK
        int cliente_id FK
        int vendedor_id FK
        string medio_pago
        string comprobante_tipo
        decimal subtotal
        decimal descuento
        decimal recargo
        decimal total
        string estado
        timestamp fecha
    }
    VENTA_ITEM {
        int id PK
        int venta_id FK
        int producto_id FK
        int cantidad
        decimal precio_unitario
        decimal subtotal
    }
    RESERVA {
        int id PK
        string codigo UK
        int cliente_id FK
        int producto_id FK
        decimal precio
        decimal sena
        decimal saldo
        string estado
        timestamp fecha
    }
    DEVOLUCION {
        int id PK
        string codigo UK
        int venta_id FK
        int cliente_id FK
        string motivo
        string resolucion
        bool reingresa_stock
        date fecha
    }
    DEVOLUCION_ITEM {
        int id PK
        int devolucion_id FK
        int producto_id FK
        int venta_item_id FK
        int cantidad
        decimal importe
    }
    CUENTA_MOVIMIENTO {
        int id PK
        int cliente_id FK
        date fecha
        string concepto
        string operacion_ref
        decimal debe
        decimal haber
        decimal saldo
        string medio_pago
    }
    CAJA {
        int id PK
        date fecha UK
        decimal monto_inicial
        string estado
        decimal esperado_efectivo
        decimal declarado_efectivo
        decimal declarado_tarjeta
        decimal declarado_transferencia
        timestamp fecha_cierre
    }
    MOVIMIENTO_CAJA {
        int id PK
        int caja_id FK
        timestamp fecha_hora
        string concepto
        string origen_ref
        string medio_pago
        string tipo
        decimal importe
        int usuario_id FK
    }
```

---

## 2. Diccionario de entidades (atributos clave)

### 2.1 `USUARIO` / `ROL`

| Campo | Tipo | Regla |
|---|---|---|
| `usuario` | VARCHAR UNIQUE | Login (`lgomez`). |
| `nombre` | VARCHAR | Juan Perez / Lucia Gomez / Martin Ruiz / Administrador. |
| `rol` | FK `ROL.nombre` | `MECANICO`, `VENDEDOR`, `COMPRAS`, `DUENO` (ver `04` §5). |
| `iniciales` | VARCHAR(4) | JP, LG, MR, AD (avatar/topbar). |
| `password_hash` | VARCHAR | Nunca texto plano (RNF7). |

### 2.2 `CLIENTE`

| Campo | Tipo | Regla |
|---|---|---|
| `nombre` | VARCHAR NOT NULL | Nombre y apellido. |
| `dni` | VARCHAR UNIQUE NULL | **Validacion HU4.1:** opcional; si se informa no puede existir. Formato prototipo `32.456.789` (ADR-022). |
| `telefono` | VARCHAR NOT NULL | Principal (WhatsApp). |
| `email` | VARCHAR NULL | Opcional en alta; si se informa se valida formato (ADR-022). |
| `domicilio`, `localidad` | VARCHAR | Opcionales. |
| `activo` | BOOLEAN | Baja logica RD4.5. |

### 2.3 `RODADO` (bicicleta del cliente)

`cliente_id` FK NOT NULL; `marca`, `modelo` requeridos; `tipo` (MTB/Ruta/Urbana/...), `color`, `nro_cuadro` (puede ser NULL si no visible), `observaciones`. **Unico por (cliente_id, nro_cuadro) cuando nro_cuadro no es NULL.**

### 2.4 `ORDEN_TRABAJO` (OT)

| Campo | Regla |
|---|---|
| `codigo` | Unico visible `OT-0143`; generado por secuencia al confirmar ingreso (HU1.1). |
| `cliente_id`, `rodado_id` | FK requeridos; el rodado debe pertenecer al cliente (o crearse en el alta). |
| `mecanico_id` | Usuario asignado; nullable, sin asignacion obligatoria en v1.0 (ADR-021). |
| `falla_declarada`, `trabajos_solicitados` | Texto de ingreso. |
| `diagnostico` | Posterior a "En diagnostico" (ej. "Transmision gastada"). |
| `estado` | Maquina de estado §4.1. Nace **"En diagnostico"** o **"En reparacion"** si no requiere presupuesto previo (ADR-014). |
| `fecha_entrega_estimada` | Ingreso + 48-72 h habiles por defecto (politica de taller). |

### 2.5 `PRESUPUESTO` + `PRESUPUESTO_ITEM`

- Versionado: cada modificacion con justificacion crea **nueva version** (o actualiza con historial); `justificacion` NOT NULL para cambios adicionales (HU1.2): sin ella, `400` + banner.
- `estado_aprobacion`: `Pendiente | Aprobado | Rechazado`.
- Items: `tipo` ∈ {`Repuesto`, `Mano de obra`, `Adicional`}; `precio_unitario` snapshot al crear (si es repuesto, default = `PRODUCTO.precio_venta`); `subtotal = cantidad * precio_unitario`.
- Totales persistidos para la liquidacion: `total_repuestos`, `total_mano_obra`, `total`.

### 2.6 `OT_REPUESTO` y `OT_TAREA`

- `OT_REPUESTO`: repuesto consumido en la reparacion; al **guardar** ingreso/actualizacion descuenta stock (HU2.2) registrando `MOVIMIENTO_STOCK` tipo `Salida`, origen `OT`.
- `OT_TAREA`: `tarea` texto; `estado` ∈ {`Pendiente`,`En curso`,`Hecha`}. Al pasar OT a Finalizado se exigen/registran las tareas terminadas (HU1.3).

### 2.7 `PRODUCTO` (catalogo unificado)

| Campo | Regla |
|---|---|
| `codigo` | Unico (`R-1530`, `B-0311`) NOT NULL. |
| `categoria`, `marca` | NOT NULL. Jerarquia ej. `Repuestos › Transmision`. |
| `precio_costo`, `precio_venta` | NOT NULL, >= 0. |
| `stock_actual` | Entero >= 0 (fisico total). |
| `stock_reservado` | Unidades con sena activa (HU3.2). |
| `stock_libre` | **Calculado:** `stock_actual - stock_reservado`. Nunca vender por debajo de 0 libre. |
| `stock_minimo` | Umbral HU2.3; alerta si `stock_actual <= stock_minimo`. |
| `disponible_en` | `Venta` / `Venta y taller` segun tipo (bicis solo venta; repuestos ambos). |
| `activo` | Baja logica; nunca borrar con movimientos historicos. |

### 2.8 `MOVIMIENTO_STOCK` (auditoria de inventario)

Documento inmutable por cada cambio de stock. `tipo` ∈ {`Venta`, `Salida OT`, `Ingreso recepcion`, `Ajuste`, `Devolucion ingreso`, `Reserva ajuste`}; `origen_ref` (ej. `V-2281`, `OT-0142`, `OC-0052`); `cantidad` con signo (salida negativa en UI `-2`); `stock_antes`/`stock_despues`; `justificacion` obligatoria si `tipo = Ajuste` (HU2.4); `usuario_id`, `fecha`.

### 2.9 `PROVEEDOR`

`razon_social` y `cuit` UNIQUE NOT NULL; `rubros` texto/lista; `condicion_pago` (ej. "Transferencia 30 dias"); `canal_pedido` (`Web`, `WhatsApp`).

### 2.10 `ORDEN_COMPRA` + `OC_ITEM` + `RECEPCION`/`RECEPCION_ITEM`

- OC: `codigo` unico (`OC-0055`), `proveedor_id`, `entrega_estimada`, `estado` (ver §4.2), `total_estimado = SUM(cantidad_solicitada * costo_estimado)`.
- Algun `RECEPCION_ITEM.confirmado = false` permite recepcion parcial (estado `Parcial`).

### 2.11 `VENTA` + `VENTA_ITEM`

- `codigo` unico (`V-2282`), `cliente_id` NULL = "Consumidor final"; `vendedor_id`.
- `medio_pago` ∈ {`Efectivo`,`Tarjeta`,`Transferencia`}.
- `comprobante_tipo`: `Factura B` si `medio = Efectivo AND total > 100000`; si no, `Ticket` (politica fiscal; ver reglas §5).
- `total = subtotal - descuento + recargo`; items con precio snapshot.
- Al confirmar: descuenta `stock_actual` por item, crea `MOVIMIENTO_STOCK` (origen Venta) y `MOVIMIENTO_CAJA` tipo Ingreso en la caja del dia (atomicidad RNF3).
- Un `VENTA` liquidada desde taller referencia `ot_id` y no duplica items (reusa totales del presupuesto/repuestos OT).

### 2.12 `RESERVA`

- `codigo` unico (`R-0051`); `precio` congelado al crear; **validacion `sena >= 0.30 * precio`** (bloqueante); `saldo = precio - sena`.
- Al crear: `PRODUCTO.stock_reservado += 1` (stock libre baja) + movimiento de caja por la sena (Ingreso).
- Al cobrar saldo: crea `VENTA` por el saldo, pasa `stock_actual -= 1` y `stock_reservado -= 1`, reserva -> `Completada`.
- Al anular: `stock_reservado -= 1` y reversa de caja segun politica (egreso/nota interna con comprobante).

### 2.13 `DEVOLUCION` + `DEVOLUCION_ITEM`

- Requiere `venta_id` existente y dentro de **7 dias corridos** desde la venta (banner de validez); `motivo` ∈ taxonomia libre/select (ej. `No es compatible`, `Talle incorrecto`, `Falla`, `Arrepentimiento`); `resolucion` ∈ {`Nota de credito`, `Cambio`}; `reingresa_stock` booleano segun empaque/estado.
- Al confirmar: por item devuelve stock si `reingresa_stock`, genera `MOVIMIENTO_STOCK` y egreso de caja por el importe reembolsado (nota de credito).

### 2.14 `CUENTA_MOVIMIENTO` (cuenta corriente)

Libro mayor por cliente: `debe` (cargo venta/OT/reserva), `haber` (pago parcial), `saldo` acumulado corrido. **Politica:** solo corporativos o autorizacion del dueno (banner `!`); particulares no generan saldo salvo excepcion autorizada. El reporte de deudas (HU6.5) lee `saldo > 0` por cliente agrupado por origen.

### 2.15 `CAJA` + `MOVIMIENTO_CAJA`

- Una caja por dia (`fecha` UNIQUE). Al abrir: `monto_inicial`. Movimientos: ventas, cobros OT, senas, pagos parciales, egresos extraordinarios (ej. flete), reintegros por devolucion, pagos a proveedores.
- **Arqueo al cierre:** `declarado_*` por medio vs. `SUM` registrado en `MOVIMIENTO_CAJA` (tipo Ingreso/Egreso) por medio; diferencia = declarado - registrado. Genera planilla/export (HU6.1).
- Saldo esperado global: `monto_inicial + SUM(ingresos) - SUM(egresos)`.

---

## 3. Relaciones y cardinalidades (resumen textual)

- Un `CLIENTE` posee 0..N `RODADO`; 0..N OT, ventas, reservas y movimientos de cuenta.
- Una OT pertenece a 1 cliente y 1 rodado (de ese cliente); tiene 1..N versiones de `PRESUPUESTO`, 0..N `OT_REPUESTO`, 0..N `OT_TAREA`.
- Un `PRODUCTO` participa en movimientos, items de presupuesto/venta/OT, reservas, items de OC y recepciones (con snapshot de precio/costo en cada item).
- Una `ORDEN_COMPRA` es de 1 proveedor y tiene 1..N items; puede tener 0..N recepciones (parciales).
- Una caja diaria contiene 0..N movimientos; una venta/cobro OT/devpcion genera como maximo 1 movimiento de caja en la caja abierta del dia.

---

## 4. Maquinas de estado

### 4.1 Orden de Trabajo

```mermaid
stateDiagram-v2
    [*] --> En_diagnostico : Confirmar ingreso (HU1.1)
    En_diagnostico --> Por_aprobar : Enviar presupuesto (HU1.2)
    Por_aprobar --> En_reparacion : Cliente aprueba presupuesto
    Por_aprobar --> En_diagnostico : Cliente rechaza / pide ajuste
    En_reparacion --> Finalizado : Finalizar y notificar (HU1.3)
    Finalizado --> Entregado_y_Liquidada : Registrar retiro y cobro (HU1.4)
    Entregado_y_Liquidada --> [*]
```

| Estado | Significado | Acciones permitidas |
|---|---|---|
| `En diagnostico` | Recien ingresada; mecanico evalua. | Editar diagnostico; crear presupuesto. |
| `Por aprobar` | Presupuesto enviado; espera del cliente. | Ver/versionar presupuesto con justificacion. |
| `En reparacion` | Aprobada; se ejecutan tareas y se asignan repuestos. | Asignar/quitar repuestos; tareas; cambiar estado. |
| `Finalizado` | Reparacion completa; cliente avisado. | *Solo ahora* registrar retiro/liquidacion (HU1.4). |
| `Entregado y Liquidada` | Cobrada y entregada. | Consulta/impresion; garantia mano de obra 30 dias. |

Reglas: transiciones **prohibidas** fuera del diagrama (ej. `En reparacion -> Entregado` directo bloqueado con banner `!`). Al pasar a `Finalizado`: registrar tareas y notificar (en v1.0 la notificacion WhatsApp es simulada en UI). Implementacion: si `RequierePresupuesto = false`, la OT nace en `En reparacion` sin pasar por diagnostico/aprobacion (ADR-014); se permite finalizar con tareas pendientes mostrando aviso (ADR-013).

### 4.2 Orden de Compra

```mermaid
stateDiagram-v2
    [*] --> Pendiente_O_Enviada : Emitir OC (HU5.2)
    Pendiente_O_Enviada --> Parcial : Recepcion parcial / faltante (HU5.3)
    Parcial --> Completada : Recepcion total restante
    Pendiente_O_Enviada --> Completada : Recepcion total (HU5.3)
    Completada --> [*]
```

| Estado | Significado |
|---|---|
| `Pendiente / Enviada` | Emitida, aun sin recepcion (o borrador con flag separado si aplica). |
| `Parcial` | Recibida una parte; faltante reclamado/pendiente. |
| `Completada` ( alias "Recibido" en listados) | Todo lo pedido recepcionado y confirmado; stock actualizado. |

### 4.3 Stock (por producto, derivado)

```mermaid
stateDiagram-v2
    [*] --> Disponible
    Disponible --> Critico : stock_actual <= stock_minimo
    Critico --> Disponible : ingreso por recepcion / ajuste positivo
    Disponible --> Agotado : stock_actual = 0
    Critico --> Agotado : stock_actual = 0
    Agotado --> Disponible : ingreso por recepcion / ajuste positivo
```

Grados de advertencia en UI (HU2.3): `Critico` (stock < minimo), `En el limite` (stock == minimo), `Bajo minimo` (stock levemente bajo segun prototipo), `Disponible` (stock > minimo). Implementar como funcion `nivel_stock(producto)`.

### 4.4 Caja diaria

```mermaid
stateDiagram-v2
    [*] --> Abierta : Abrir caja con monto inicial (HU6.1)
    Abierta --> Abierta : Registrar movimiento / venta / cobro OT
    Abierta --> Cerrada : Arqueo + Cerrar caja y generar planilla
    Cerrada --> Abierta : Reapertura manual unica del dia (ADR-020)
    Cerrada --> [*]
```

Invariante: como maximo **una caja `Abierta` por fecha** y solo una abierta a la vez. Venta/OT/reserva/devolucion sin caja abierta => error bloqueante ("Abrir caja" primero) o apertura asistida segun implementacion. En implementacion la fecha es operativa en `America/Argentina/Buenos_Aires`, la unicidad por dia y la caja abierta unica se garantizan con indices en base (migracion `FixCajaFechaOperativa`); la reapertura manual unica se audita con fecha y usuario (ADR-020).

### 4.5 Reserva (complementaria, HU3.2)

`Activa --cobrar saldo--> Completada (-> Venta)` | `Activa --anular--> Anulada`. En `Activa` ocupa `stock_reservado`.

---

## 5. Reglas de negocio y formulas exactas

### 5.1 Politicas comerciales y taller (codificar)

| # | Regla | Formula / validacion |
|---|---|---|
| R1 | Factura vs ticket | `IF medio_pago = Efectivo AND total > 100000 THEN 'Factura B' ELSE 'Ticket'` (Monotributista; exigir datos de cliente en Factura B). |
| R2 | Tope de descuento | `descuento_pct > 10%` => requiere `autorizacion_dueno = true` (rol AD). Caso prototipo: 5% efectivo. |
| R3 | Recargo cuotas tarjeta | `recargo = total * 0.15` por defecto segun cantidad de cuotas (parametrizable por plan de cuotas). |
| R4 | Sena minima | `sena >= ROUND(precio * 0.30, 2)`; si no, bloquear confirmacion. Saldo = `precio - sena`. |
| R5 | Devolucion valida | `fecha_devolucion - fecha_venta <= 7 dias corridos` AND producto con empaque original AND ticket/comprobante presentado. |
| R6 | Garantias | Bici nueva: 6 meses; repuestos: 30 dias; mano de obra OT: **30 dias** desde entrega/liquidacion. |
| R7 | Plazo taller | Fecha estimada = ingreso + 48-72 h **habiles** (salvo falta de repuestos). |
| R8 | Abandono | Si `hoy > fecha_finalizado + 90 dias` sin retiro: marcar `Abandonada` y desvincular responsabilidad (CCyC 1340). |
| R9 | Cuenta corriente | Saldo > 0 solo si cliente es corporativo o hay autorizacion AD; particlares: bloquear cargo a cuenta. |
| R10 | Cierre de caja diario | Conciliacion por medio (efectivo/tarjeta/transferencia) antes de cerrar; persistir diferencias. |

### 5.2 Calculos automaticos

```
Presupuesto:
  subtotal_item   = cantidad * precio_unitario
  total_repuestos = SUM(subtotal_item WHERE tipo = 'Repuesto' OR 'Adicional' segun clasificacion)
  total_mano_obra = SUM(subtotal_item WHERE tipo = 'Mano de obra')
  total_presupuesto = total_repuestos + total_mano_obra

Liquidacion OT (HU1.4):
  total_consolidado = SUM(OT_REPUESTO.cantidad * PRODUCTO.precio_venta snapshot)
                    + SUM(mano de obra aprobada en presupuesto)
  Ej. prototipo OT-0139: 36.500 + 28.000 = 64.500

Venta mostrador (HU3.1):
  subtotal = SUM(item.cantidad * item.precio_unitario)
  descuento = subtotal * descuento_pct        (ej. 651.000 * 5% = 32.550)
  recargo   = subtotal * recargo_pct          (ej. cuotas tarjeta 15%)
  total     = subtotal - descuento + recargo  (ej. 618.450)

Stock libre:
  stock_libre = stock_actual - stock_reservado
  vender/asignar exige cantidad <= stock_libre (o stock_actual para OT segun operacion);
  reservar exige stock_libre >= 1 y suma a stock_reservado.

Orden de compra:
  total_estimado_OC = SUM(OC_ITEM.cantidad_solicitada * OC_ITEM.costo_estimado)
  Ej. prototipo: 98.000 + 178.800 + 86.400 = 363.200

Recepcion:
  nuevo_stock = stock_antes + cantidad_recibida_confirmada   (por item)

Arqueo de caja:
  registrado_medio = monto_inicial(solo efectivo) + SUM(ingresos_medio) - SUM(egresos_medio)
  diferencia_medio = declarado_medio - registrado_medio
  Ej. prototipo: Transferencia registrado 129.500 vs declarado 128.500 => diferencia -1.000

Saldo cuenta corriente:
  saldo_nuevo = saldo_anterior + debe - haber
```

### 5.3 Integridad transaccional (RNF3)

Operaciones **atomicas** (todo o nada), con `MOVIMIENTO_STOCK` y `MOVIMIENTO_CAJA` en la misma transaccion:

1. **Confirmar venta:** valida stock libre -> descuenta `stock_actual` -> crea venta/items -> movimiento stock -> movimiento caja (Ingreso) -> comprobante.
2. **Guardar OT con repuestos:** valida stock -> descuenta -> crea/actualiza `OT_REPUESTO` -> movimientos stock (origen OT). Quitar un repuesto **reversa** el descuento con movimiento compensatorio (nunca editar historial).
3. **Confirmar reserva:** valida sena 30% y stock libre -> `stock_reservado += n` -> caja ingreso por sena.
4. **Cancelar reserva:** `stock_reservado -= n` -> caja egreso/nota interna justificada.
5. **Confirmar devolucion:** valida 7 dias -> si reingresa, `stock_actual += n` y movimiento; egreso caja por reintegro; nota de credito.
6. **Confirmar recepcion:** por item confirmado, `stock_actual += cantidad_recibida` y movimiento (origen Recepcion/OC); actualiza estado OC.
7. **Ajuste manual:** exige `motivo` + `justificacion`; `stock_actual = conteo_fisico`; movimiento tipo Ajuste con delta.
8. **Liquidacion OT:** exige estado `Finalizado`; crea cobro en caja por `total_consolidado`; OT -> `Entregado y Liquidada`.
9. **Pago parcial cuenta:** `haber += importe`; recalculo de saldo; movimiento de caja ingreso.

### 5.4 Validaciones de formularios (resumen por pantalla)

- **Cliente:** DNI unico si se informa; nombre/telefono obligatorios; email opcional con formato validado (ADR-022).
- **Producto:** codigo unico; costo y venta obligatorios; enteros >= 0 en stocks.
- **Presupuesto:** `cantidad >= 1`; `precio_unitario >= 0`; justificacion obligatoria en modificaciones/adicionales.
- **OT:** cliente + rodado obligatorios; mecanico opcional (ADR-021); se permite finalizar con tareas pendientes mostrando aviso (ADR-013).
- **Venta:** al menos 1 item; cantidades <= stock libre; medio obligatorio; descuento >10% con autorizacion.
- **Reserva:** cliente obligatorio; sena >= 30%; producto con stock libre >= 1.
- **Proveedor:** razon social + CUIT unicos/obligatorios.
- **OC/Recepcion:** proveedor valido; cantidades >= 1; recibido entre 0 y pedido (con registro de faltante si menor).
- **Ajuste stock:** justificacion obligatoria; conteo fisico entero >= 0.
- **Caja:** monto inicial >= 0; egresos extraordinarios con concepto+medio+importe; arqueo por los 3 medios.

### 5.5 Consultas de redaccion para reportes (HU6.x)

| Reporte | Agregacion necesaria |
|---|---|
| HU6.2 Por sector (periodo) | SUM por categoria de ingreso: mano de obra OT, repuestos OT, ventas mostrador; agrupado por mes. |
| HU6.3 Rotacion (periodo) | COUNT/SUM cantidades vendidas/consumidas por producto (desde VENTA_ITEM + OT_REPUESTO); LEFT JOIN productos sin movimiento con `stock_actual * precio_costo` = capital inmovilizado. |
| HU6.4 Volumen operaciones | COUNT ventas por mes; comparacion periodo A vs B con variacion %. |
| HU6.5 Deudas | Saldo por cliente (`CUENTA_MOVIMIENTO` + reservas activas + OT finalizadas sin liquidar) agrupado por origen con total. |
| HU6.6 Ingresos (periodo, medio) | SUM `MOVIMIENTO_CAJA` tipo Ingreso por medio y origen. |
| HU6.7 Egresos (periodo, categoria) | SUM `MOVIMIENTO_CAJA` tipo Egreso por categoria (proveedores/devoluciones/gastos generales). |

---

**Siguiente documento:** `07-datos-semilla-prototipos.md`
