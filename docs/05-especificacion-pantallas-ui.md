# 05 - Especificacion de Pantallas UI (32 vistas)

> Especificacion exhaustiva de las 32 pantallas de `La_Veloz_Prototipos.pdf` (export Figma).
> Cada ficha indica: **Pagina Figma | Ruta sugerida | Rol activo | HU | Titulo/breadcrumb**, luego KPIs, filtros, campos exactos, tabla, banners `✓/i/!` y botones.
> Las rutas son **sugeridas** (el prototipo no las expone); usarlas como contrato frontend->backend. Datos de ejemplo en cada pantalla: ver `07-datos-semilla-prototipos.md`.

Convenciones: `*` = obligatorio. `▾` = select. 🔍 = accion de busqueda con input asociado. Montos en `$` ARS.

---

## Pag. 1 - Login
- **Ruta:** `/login` | **Rol:** publico | **HU:** transversal (RNF1)
- **Titulo:** "LV Bicicleteria La Veloz - Sistema de Informacion integral: taller, ventas, stock, compras, caja y reportes. Sunchales, Santa Fe." Lista de modulos: Taller y reparaciones / Ventas y devoluciones / Stock y compras a proveedores / Caja e informes estadisticos.
- **Formulario:** Usuario (precargado `lgomez`), Contrasena (password), boton primario **"Ingresar al sistema"**, link "¿Olvidaste tu contrasena?" (texto sin accion en prototipo), textos "Ingresa con tu usuario. El sistema muestra el menu segun tu rol."
- **Bloque demo:** "ACCESOS DE DEMOSTRACION POR ROL" con 4 botones: Ingresar como Mecanico/Taller, Vendedor/Cajero, Compras y Stock, Dueno/Administrador. En implementacion real, estos accesos solo en modo demo (flag de entorno).
- **Nota:** `RNF1 Solo usuarios autorizados acceden al sistema.`

## Pag. 2 - Panel del taller (dashboard Mecanico)
- **Ruta:** `/taller` | **Rol:** JP (y AD via modulo) | **HU:** transversal RG1
- **Breadcrumb:** `Taller` | **Titulo:** "Panel del taller" | Topbar: Estado: Todos ▾, 🔍 Buscar, **+ Nuevo ingreso**
- **KPIs:** En diagnostico **4** (2 ingresaron hoy) | En reparacion **7** (Plazo 48-72 h habiles) | Esperando aprobacion **3** (Presupuestos enviados) | Listas para entregar **5** (Cliente avisado)
- **Accesos rapidos:** 🚲 Nuevo ingreso ("Registrar rodado y generar OT"), 🧾 Presupuestos ("Cargar o modificar presupuesto"), 🔧 Ordenes en curso ("Repuestos, tareas y estados")
- **Buscador:** "Buscar OT por numero, cliente o bicicleta" + Limpiar filtros
- **Tabla "Ordenes de trabajo activas":** OT | CLIENTE | BICICLETA | ESTADO | ACCION (Ver OT). Filas: OT-0142 Rodriguez Ana / Venzo Raptor R29 / En reparacion; OT-0143 Gomez Pablo / Olmo Safari R26 / Por aprobar; OT-0144 Sosa Marcela / Topmega R26 / En diagnostico; OT-0139 Bianchi Julia / Raleigh Mojave 2.0 / Finalizado.

## Pag. 3 - Panel de ventas y caja (dashboard Vendedor)
- **Ruta:** `/ventas` (mostrador) | **Rol:** LG (y AD) | **HU:** transversal RG3/RG6
- **Breadcrumb:** `Mostrador` | **Titulo:** "Panel de ventas y caja" | Topbar: Medio de pago ▾, **Abrir / ver caja**, 🔍 Buscar, **+ Nueva venta**
- **KPIs:** Ventas del dia **$486.300** (12 operaciones) | Caja **Abierta** (Desde 08:30 $50.000) | Senas activas **6** ($312.000 por cobrar) | Bicis listas p/ entregar **5** (Cobro pendiente)
- **Accesos rapidos:** 🛒 Nueva venta, 🚲 Entregar bici de taller ("Cobrar OT finalizada"), ↩️ Devolucion ("Registrar motivo y reintegro"), 🏷️ Registrar sena ("Reservar producto")
- **Buscador:** "Buscar comprobante por numero o cliente" + Limpiar filtros
- **Tabla "Ultimas ventas":** COMPROBANTE | CLIENTE | TOTAL | MEDIO | ACCION (Ver). V-2282 Ferrero Lucas $618.450 Efectivo; V-2281 Paz Diego $189.000 Tarjeta; V-2280 Consumidor final $24.600 Efectivo; V-2279 Lopez Carla $56.000 Transferencia.

## Pag. 4 - Panel de stock y compras (dashboard Compras)
- **Ruta:** `/stock` | **Rol:** MR (y AD) | **HU:** transversal RG2/RG5
- **Breadcrumb:** `Stock y compras` | **Titulo:** "Panel de stock y compras" | Topbar: **+ Nuevo producto**, **+ Nueva orden de compra**
- **KPIs:** Productos en catalogo **1.248** (32 categorias) | Stock critico **18** (Bajo el minimo) | OC pendientes **4** (2 llegan esta semana) | Proveedores activos **14** (Repuestos, bicis, indumentaria)
- **Banner `!`:** "18 productos estan por debajo del stock minimo. Revisa el informe de reposicion antes de armar el pedido."
- **Buscador:** "Buscar producto por codigo o nombre" + Estado: Criticos ▾ + 🔍 Buscar + Limpiar filtros
- **Accesos rapidos:** 📦 Catalogo, ⚠️ Stock minimo ("Alertas y reposicion"), 📝 Orden de compra, 🚚 Recepcion
- **Tabla "Reposicion sugerida":** CODIGO | PRODUCTO | STOCK | MIN. | ESTADO | ACCION (Pedir). Camara 29x2.10 R-1530 3/10 Critico; Pastillas V-brake R-0412 4/12 Critico; Cubierta 26x2.10 R-0990 5/6 Bajo minimo; Inflador de mano A-0221 6/6 En el minimo.

## Pag. 5 - Panel general del negocio (dashboard Dueno)
- **Ruta:** `/direccion` | **Rol:** AD | **HU:** transversal RG7
- **Breadcrumb:** `Direccion` | **Titulo:** "Panel general del negocio" | Topbar boton **Generar reportes**
- **KPIs:** Facturacion del mes **$9.840.000** (▲12% vs. octubre) | Operaciones del mes **412** (▲8% interanual) | Taller **$3.120.000** (32% del total) | Ventas mostrador **$6.720.000** (68% del total)
- **Grafico:** "Facturacion mensual 2026 (miles de $)" barras Jun-Nov, series Taller / Mostrador.
- **Informes (cards):** 📊 Reportes por sector ("Taller vs. ventas"), 🔁 Rotacion ("Mas y menos vendidos"), 📈 Evolucion de ventas ("Comparativo interanual"), 🧾 Reporte de deudas ("Saldos y cobros pendientes"), 💰 Reporte de ingresos ("Por origen y medio de pago"), 📤 Reporte de egresos ("Gastos, proveedores, reintegros").
- **Acceso total (cards):** 🔧 Modulo Taller, 💵 Modulo Ventas y Caja, 📦 Modulo Compras y Stock. Nota: "Acceso total a modulos".

## Pag. 6 - Ingreso de rodado al taller  ⏵ HU1.1
- **Ruta:** `/taller/nueva-ot` | **Rol:** JP | **Breadcrumb:** `Taller / Nueva orden de trabajo` | **Titulo:** "Ingreso de rodado al taller"
- **ProgressSteps:** 1 Ingreso (activo) 2 Diagnostico 3 Presupuesto 4 Reparacion 5 Finalizado 6 Entregado. Tag `HU1.1`.
- **Paso 1 Cliente:** Buscar cliente por DNI o apellido (input `32.456.789` + 🔍 Buscar cliente). Nombre y apellido (`Ana Rodriguez`), Telefono/WhatsApp (`3493 41-2345`), Correo (`ana.rodriguez@mail.com`), link **+ Registrar cliente nuevo**.
- **Paso 2 Bicicleta:** Bicicletas del cliente (select: `Venzo Raptor R29 Negra ▾`), Marca (`Venzo`), Modelo (`Raptor R29`), Color (`Negro mate`), N° de cuadro (`VZ29-77812`), boton **Seleccionar**, link **+ Agregar bicicleta nueva**.
- **Paso 3 Motivo de ingreso:** Falla declarada por el cliente (textarea: "Frenos traseros no responden, cambios duros"), Fecha estimada de entrega (`13/11/2026 (48 72 h habiles)`), Trabajos solicitados ("Service completo + revision de frenos"), Mecanico asignado (select `Juan Perez ▾`).
- **Banner `✓`:** "Al confirmar se genera la OT 0146 (codigo unico automatico) con estado inicial 'En diagnostico'."
- **Botones:** Cancelar | Limpiar formulario | **Confirmar ingreso y generar OT** (primario).

## Pag. 7 - Presupuesto de reparacion  ⏵ HU1.2
- **Ruta:** `/taller/:otId/presupuesto` | **Rol:** JP | **Breadcrumb:** `Taller / OT-0143 / Presupuesto` | **Titulo:** "Presupuesto de reparacion"
- **Buscador OT:** N° de OT o cliente (input `OT-0143 · Gomez, Pablo` + 🔍 Buscar OT); panel OT: OT-0143, Bicicleta Olmo Safari R26, Diagnostico "Transmision gastada", Estado "Por aprobar".
- **Tabla items (version 2):** TIPO | DESCRIPCION | CANT. | SUBTOTAL | ACCION (Quitar). Repuesto Cadena Shimano HG40 8v 1 $18.500; Repuesto Pinon 8v 11-32 1 $32.000; Mano de obra Service + transmision 1 $28.000; Adicional Purgado freno hidraulico 1 $15.000.
- **Agregar item:** Tipo de item (select Repuesto▾), Repuesto o tarea (input `Cubierta 26x2.10` + 🔍 Buscar repuesto), Cantidad (1), Precio unitario (`$24.900`), **+ Agregar item**.
- **Resumen automatico:** Repuestos **$75.400** | Mano de obra **$43.000** | Total presupuestado **$118.400**.
- **Modificacion:** "Justificacion del cambio (obligatoria) *" ("Se detecto aire en el circuito del freno trasero"), Aprobacion del cliente (select Pendiente▾), **Guardar modificacion**. **Banner `!`:** "Sin justificacion el sistema no permite guardar una modificacion del presupuesto."
- **Botones:** Ver historial de versiones | Enviar presupuesto al cliente | **Guardar presupuesto**.

## Pag. 8 - Seguimiento de la orden de trabajo  ⏵ HU1.3
- **Ruta:** `/taller/:otId/seguimiento` | **Rol:** JP | **Breadcrumb:** `Taller / Ordenes en curso / OT-0142` | **Titulo:** "Seguimiento de la orden de trabajo"
- **Buscador:** N° de OT (input `OT-0142 · Rodriguez, Ana · Venzo Raptor R29` + 🔍 Buscar OT).
- **Estado actual OT-0142 + ProgressSteps:** ✓ Ingreso ✓ Diagnostico ✓ Presupuesto 4 Reparacion (activo) 5 Finalizado 6 Entregado.
- **Tabla Repuestos asignados:** REPUESTO | CANT. | STOCK RESTANTE | ACCION (Quitar). Pastillas freno disco Shimano 2 / 14 u.; Cable de cambio inox 1 / 38 u.
- **Asignar repuesto:** Repuesto (input Camara 29x2.10 + 🔍 Buscar), Cantidad (1), **+ Asignar repuesto**.
- **Tabla Tareas de la reparacion:** TAREA | ESTADO | ACCION. Ajuste y purgado de frenos (Hecha / Marcar hecha), Calibracion de cambios (Hecha), Centrado de rueda trasera (En curso / Cambiar estado), Lubricacion general (Pendiente).
- **Cambio de estado:** Estado actual (En reparacion), Nuevo estado (select Finalizado▾), Notificar por (select WhatsApp 3493 41-2345▾). **Info `i`:** "Al finalizar: se registran las tareas terminadas y se envia el aviso 'Tu bicicleta esta lista para retirar'."
- **Botones:** Guardar avance | **Finalizar reparacion y notificar**.

## Pag. 9 - Bicicletas del cliente  ⏵ HU4.2
- **Ruta:** `/clientes/:id/bicicletas` | **Rol:** JP (consulta LG) | **Breadcrumb:** `Clientes / Rodriguez, Ana / Bicicletas` | **Titulo:** "Bicicletas del cliente"
- **Buscador:** DNI o apellido (input `Rodriguez` + 🔍 Buscar cliente). Ficha cliente: Nombre Ana Rodriguez, DNI 32.456.789, Telefono 3493 41-2345, Bicicletas 2.
- **Tabla Rodados asociados:** MARCA/MODELO | COLOR | N° DE CUADRO | ACCIONES (Usar en nueva OT, Editar). Venzo Raptor R29 / Negro mate / VZ29-77812; Topmega Sunshine R26 / Blanca / (sin cuadro en prototipo).
- **Formulario "Registrar nuevo rodado":** Marca (`Raleigh`), Modelo (`Mojave 2.0 R27.5`), Tipo (select MTB▾), Color (`Azul`), N° de cuadro (`RL-5520931`), Observaciones ("Bicicleta del hijo"). Botones Cancelar | **Asociar rodado al cliente**.
- **Banner `✓`:** "Al asociarlo, el rodado aparece en Bicicletas del cliente al crear una nueva OT, sin volver a cargar sus datos."

## Pag. 10 - Stock: movimientos en tiempo real  ⏵ HU2.2
- **Ruta:** `/stock/movimientos` | **Rol:** JP/LG/MR (consulta) | **Breadcrumb:** `Stock / Movimientos en tiempo real` | **Titulo:** "Existencias y descuento automatico"
- **Banner `i`:** "Las existencias se descuentan solas al confirmar una venta o al guardar una OT con repuestos. No se carga nada a mano."
- **Filtros:** "Buscar producto por codigo o nombre", Origen: Ventas y OT ▾, Fecha: Hoy ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla "Descuentos automaticos de hoy":** HORA | ORIGEN | PRODUCTO | CANT. | STOCK ANTES → DESPUES | ACCION (Ver origen). 10:42 OT-0142 Pastillas freno disco Shimano -2 16→14; 10:15 Venta V-2281 Casco Fox Mainframe M -1 5→4; 09:58 OT-0139 Camara 27.5x2.10 -1 9→8; 09:30 Venta V-2280 Luz trasera LED USB -2 22→20.
- **Tabla "Existencias disponibles":** CODIGO | PRODUCTO | DISPONIBLE. R-1021 Pastillas freno disco 14; R-1530 Camara 29x2.10 2; A-1102 Casco Fox M 4.
- **Panel "Ultima transaccion procesada":** Origen OT-0142 guardada, Usuario Juan Perez, Descontado 2 u., Reflejado En tiempo real. Boton **Actualizar**.

## Pag. 11 - Caja diaria  ⏵ HU6.1
- **Ruta:** `/caja` | **Rol:** LG (y AD) | **Breadcrumb:** `Caja / Jornada 11/11/2026` | **Titulo:** "Caja diaria: apertura, movimientos y cierre"
- **KPIs:** Monto inicial **$50.000** (Apertura 08:30) | Ingresos **$604.700** (Ventas + taller) | Egresos **$38.000** (2 movimientos) | Saldo esperado **$616.700** (Al cierre)
- **Panel Apertura + movimiento extra:** Fecha (`11/11/2026`), Monto inicial en efectivo (`$50.000`), Tipo (Egreso▾), Concepto (`Pago flete proveedor`), Medio de pago (Efectivo▾), Importe (`$18.000`). Botones **Abrir caja**, **Registrar movimiento**.
- **Filtros:** "Buscar movimiento por concepto", Tipo: Todos ▾, Medio: Todos ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Movimientos de la jornada:** HORA | CONCEPTO | MEDIO | TIPO | IMPORTE | ACCION (Ver comprobante). 10:15 Venta V-2281 Tarjeta Ingreso $189.000; 11:20 Cobro OT-0139 Transferencia Ingreso $64.500; 12:05 Pago flete proveedor Efectivo Egreso $18.000.
- **Arqueo:** Efectivo contado `$236.200`, Tarjeta (lote) `$251.000`, Transferencias `$128.500` + **Procesar arqueo**.
- **Tabla Resultado del arqueo:** MEDIO | REGISTRADO (VENTAS+TALLER) | DECLARADO | DIFERENCIA. Efectivo $236.200/$236.200/$0; Tarjeta $251.000/$251.000/$0; Transferencia $129.500/$128.500/**$1.000** (diferencia destacada en rojo).
- **Botones:** Exportar planilla | **Cerrar caja y generar planilla**.

## Pag. 12 - Nueva venta  ⏵ HU3.1
- **Ruta:** `/ventas/nueva` | **Rol:** LG (y AD) | **Breadcrumb:** `Ventas / Nueva venta` | **Titulo:** "Registrar venta en mostrador"
- **Cliente:** DNI o nombre (input `Ferrero, Lucas` + 🔍 Buscar cliente).
- **Agregar articulo:** Codigo o nombre (`B-0311 Venzo Loki R29` + 🔍 Buscar producto), Cantidad (1), **+ Agregar a la venta**.
- **Detalle:** PRODUCTO | CANT. | SUBTOTAL | ACCION (Quitar). Bicicleta Venzo Loki R29 M 1 $520.000; Casco Fox Mainframe M 1 $89.000; Candado U Kryptonite 1 $42.000.
- **Resumen:** Subtotal **$651.000** | Descuento 5% efectivo **$32.550** | **Total a cobrar $618.450**. Comprobante: Factura B.
- **Medio de pago:** (efectivo, tarjeta o transferencia) select Efectivo▾; Descuento/recargo select "5% pago en efectivo ▾" + **Aplicar descuento**. **Banner `i`:** "Descuentos mayores al 10% requieren autorizacion del dueno. Pago en cuotas con tarjeta: recargo segun cantidad de cuotas."
- **Botones:** Cancelar venta | **Confirmar cowbro y emitir comprobante** [sic prototipo: "Confirmar cobro y emitir comprobante"].

## Pag. 13 - Señas y reservas  ⏵ HU3.2
- **Ruta:** `/ventas/reservas` | **Rol:** LG (y AD) | **Breadcrumb:** `Ventas / Senas y reservas` | **Titulo:** "Registrar seña o reserva"
- **Formulario Nueva reserva:** Cliente (obligatorio) (`Sosa, Marcela — DNI 28.114.902` + 🔍 Buscar cliente), Producto a reservar (`Olmo Folding R20 · Gris` + 🔍 Buscar producto), Precio del producto (`$410.000`), Sena abonada (`$123.000`), Saldo restante (automatico) **$287.000**. Boton **Calcular saldo**.
- **Panel Control de la reserva:** Sena minima (30%) **$123.000** | Stock libre antes 2 u. | Stock libre despues 1 u. | Precio congelado Si | Saldo adeudado $287.000.
- **Botones:** Cancelar | **Confirmar reserva**.
- **Filtros:** "Buscar reserva por cliente o numero", Estado: Activas ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Reservas activas:** N° | CLIENTE | PRODUCTO | SEÑA | SALDO | ACCIONES (Cobrar saldo, Anular). R-0051 Sosa Marcela Olmo Folding R20 $123.000/$287.000; R-0049 Paz Diego Rueda 29 Shimano $30.000/$41.000.

## Pag. 14 - Devoluciones  ⏵ HU3.3
- **Ruta:** `/ventas/devoluciones` | **Rol:** LG (y AD) | **Breadcrumb:** `Sistema de gestion / Ventas / Devoluciones` | **Titulo:** "Registrar devolucion"
- **Validar comprobante:** N° de comprobante presentado (`V-2274 (Factura B) · Medina, Raul` + 🔍 Validar comprobante). Tabla Articulos del comprobante: PRODUCTO | CANT. | IMPORTE | ACCION (Seleccionado/Seleccionar). Pedal plataforma aluminio 1 $23.000 Seleccionado; Puños ergonomicos 1 $12.500 Seleccionar.
- **Banner `✓`:** "Comprobante valido: compra del 06/11/2026, dentro de los 7 dias corridos."
- **Datos de la devolucion:** Motivo/causa (select "No es compatible ▾"), Fecha (`11/11/2026`), Resolucion (select "Nota de credito ▾"), ¿Reingresa al stock? (select "Si empaque original ▾").
- **Botones:** Cancelar | **Confirmar devolucion**.
- **Filtros:** "Buscar devolucion por comprobante o cliente", Periodo: Mes ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Devoluciones registradas:** FECHA | COMPROBANTE | PRODUCTO | MOTIVO | RESOLUCION | ACCION (Ver nota de credito). 11/11 V-2274 Pedal plataforma Incompatible Nota de credito; 04/11 V-2219 Guantes talle L Talle incorrecto Cambio.

## Pag. 15 - Entregas de taller / Liquidacion OT  ⏵ HU1.4
- **Ruta:** `/taller/entregas` | **Rol:** LG | **Breadcrumb:** `Taller / Entregas` | **Titulo:** "Entrega y liquidacion de servicios de taller"
- **Buscador:** "Buscar OT por numero, cliente o telefono", Estado: Finalizado ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Ordenes de trabajo:** OT | CLIENTE | ESTADO | ACCION. OT-0139 Bianchi Julia Finalizado Seleccionado; OT-0136 Medina Raul Finalizado Seleccionar; OT-0142 Rodriguez Ana En reparacion "No disponible".
- **Panel Liquidacion OT-0139:** Bicicleta Raleigh Mojave 2.0, Repuestos usados **$36.500**, Mano de obra **$28.000**, Garantia mano de obra 30 dias, Total consolidado **$64.500**.
- **Banner `!`:** "Solo las OT en estado Finalizado se pueden retirar. La OT 0142 sigue en reparacion y no tiene el boton habilitado."
- **Info `i`:** "Al confirmar: el total pasa automaticamente al modulo de cowbro y la OT queda Entregada y Liquidada" [sic: "cobro"].
- **Botones:** Imprimir comprobante | **Registrar retiro y enviar a cowbro** [sic: "a cobro"].

## Pag. 16 - Alta y actualizacion de cliente  ⏵ HU4.1
- **Ruta:** `/clientes/nuevo` | **Rol:** LG (JP recepcion) | **Breadcrumb:** `Clientes / Nuevo cliente` | **Titulo:** "Alta y actualizacion de cliente"
- **Formulario Datos del cliente (* obligatorios):** Nombre y apellido * (`Lucas Ferrero`), DNI * (`35.908.211`), Telefono * (`3493 50 1188`), Correo electronico * (`lferrero@mail.com`), Domicilio (`Av. Belgrano 845`), Localidad (select Sunchales▾). Acciones: 🔍 Buscar, **Validar DNI**, Cancelar, Limpiar, **Guardar cliente**.
- **Banner `✓`:** "DNI validado: no existe en la base. Se puede crear la ficha unica."
- **Buscador:** "Buscar cliente por nombre, DNI o telefono" + Limpiar filtros.
- **Tabla Clientes registrados:** CLIENTE | DNI | TELEFONO | ACCIONES (Ver ficha, Editar). Rodriguez Ana 32.456.789 3493 41 2345; Gomez Pablo 30.221.554 3493 43 9087; Sosa Marcela 28.114.902 3493 40 5521.

## Pag. 17 - Historial de compras y servicios del cliente  ⏵ HU4.3
- **Ruta:** `/clientes/:id/historial` | **Rol:** LG/JP | **Breadcrumb:** `Clientes / Rodriguez, Ana / Historial` | **Titulo:** "Historial de compras y servicios del cliente"
- **Buscador:** DNI o nombre (`Rodriguez, Ana — 32.456.789` + 🔍 Buscar cliente).
- **KPIs:** Compras **3** (Desde 12/2025) | Ordenes de trabajo **2** (2 bicicletas) | Total operado **$937.500** | Saldo pendiente **$0** (Al dia)
- **Tabla Historial de compras (cronologico):** FECHA | COMPROBANTE | DETALLE | IMPORTE | ACCION (Ver comprobante). 02/09/2026 V-2011 Casco + luces $64.000; 20/12/2025 V-1904 Bicicleta Venzo Raptor R29 $780.000. (Tercera compra no detallada en prototipo; total cierra en $937.500.)
- **Tabla Ordenes de trabajo de sus bicicletas:** FECHA | OT | BICICLETA | REPUESTOS REEMPLAZADOS | GARANTIA | ACCION (Ver OT). 09/11/2026 OT-0142 Venzo Raptor R29 Pastillas, cable Vigente; 14/03/2026 OT-0088 Topmega R26 Camara Vencida.
- **Boton:** Imprimir historial.

## Pag. 18 - Cuentas corrientes y saldos  ⏵ HU4.4
- **Ruta:** `/clientes/cuentas-corrientes` | **Rol:** LG (y AD) | **Breadcrumb:** `Clientes / Cuentas corrientes` | **Titulo:** "Cuentas corrientes y saldos"
- **Banner `!`:** "Politica comercial: cuenta corriente solo para clientes corporativos o casos autorizados por el dueno."
- **Buscador:** "Buscar cliente con saldo", Estado: Adeuda ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Clientes con saldo:** CLIENTE | SALDO | ESTADO | ACCION (Ver cuenta). Club Ciclista Sunchales $245.000 Adeuda; Municipalidad (flota) $180.000 Adeuda; Gomez Pablo $5.000 A favor.
- **Formulario Registrar pago parcial:** Cliente (`Club Ciclista Sunchales`), Importe abonado (`$100.000`), Medio de pago (Transferencia▾), Saldo recalculado **$145.000**. Boton **Registrar pago parcial**.
- **Tabla Estado de cuenta Club Ciclista Sunchales (vista en ficha):** FECHA | CONCEPTO | DEBE | HABER | SALDO. 15/10 V-2190 cascos y luces $165.000 / / $165.000; 28/10 OT-0117 service 2 bicis $80.000 / / $245.000; 11/11 Pago parcial transferencia / $100.000 $145.000.
- **Boton:** Imprimir estado de cuenta.

## Pag. 19 - Catalogo de productos / Nuevo producto  ⏵ HU2.1
- **Ruta:** `/stock/catalogo/nuevo` | **Rol:** MR | **Breadcrumb:** `Stock / Catalogo / Nuevo producto` | **Titulo:** "Alta de producto en el catalogo"
- **Formulario Datos del producto (*):** Codigo * (`R-1544`), Descripcion (`Cadena Shimano HG40 8v`), Categoria * (select `Repuestos › Transmision ▾`), Marca * (`Shimano`), Precio de costo * (`$11.200`), Precio de venta * (`$18.500`), Stock inicial (`20`), Stock minimo (`6`), Unidad (select Unidad▾).
- **Banner `✓`:** "Al guardar, el articulo queda habilitado automaticamente para la venta directa y para asignarse en reparaciones del taller."
- **Botones:** Cancelar | 🔍 Buscar | **Guardar producto**.
- **Buscador:** "Buscar en el catalogo por codigo o nombre", Categoria: Todas ▾, Limpiar filtros.
- **Tabla Catalogo unificado:** CODIGO | PRODUCTO | MARCA | VENTA | STOCK | DISPONIBLE EN | ACCIONES (Ver, Editar). R-1544 Cadena HG40 8v Shimano $18.500 20 "Venta y taller"; B-0311 Venzo Loki R29 M Venzo $520.000 3 "Venta"; R-1530 Camara 29x2.10 Kenda $8.200 2 "Venta y taller".

## Pag. 20 - Stock minimo e informe de reposicion  ⏵ HU2.3
- **Ruta:** `/stock/reposicion` | **Rol:** MR | **Breadcrumb:** `Stock / Reposicion` | **Titulo:** "Stock minimo e informe de reposicion" | Boton **Consultar informe de reposicion**
- **Banner `!`:** "4 productos con stock igual o por debajo del minimo: advertencia de stock critico."
- **Filtros:** "Buscar producto por codigo o nombre", Categoria ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Informe de reposicion:** PRODUCTO | STOCK | MIN. | ADVERTENCIA | ACCION (Configurar minimo). Camara 29x2.10 2/10 ⚠ Critico; Pastillas V-brake 4/12 ⚠ Critico; Cubierta 26x2.10 5/6 ⚠ Critico; Inflador de mano 6/6 ⚠ En el limite.
- **Panel Configurar stock minimo:** Producto (`R-1530 Camara 29x2.10`), Stock actual (2), Nuevo stock minimo (`10`), **Guardar minimo**.
- **Accion global:** **Generar orden de compra con criticos**.

## Pag. 21 - Administracion de proveedores  ⏵ HU5.1
- **Ruta:** `/compras/proveedores` | **Rol:** MR | **Breadcrumb:** `Compras / Proveedores` | **Titulo:** "Administracion de proveedores"
- **Formulario Nuevo proveedor:** Razon social * (`Distribuidora Rodados SRL`), CUIT * (`30-71234567-8`), Contacto (`Marcelo Diaz`), Telefono/WhatsApp (`341 555-0192`), Correo (`ventas@rodados.com.ar`), Rubros que provee * (`Cubiertas, camaras ▾`), Condicion de pago (Transferencia 30 dias▾), Canal de pedido (Web▾). Botones Cancelar | **Guardar proveedor**.
- **Filtros:** "Buscar proveedor por nombre, CUIT o rubro", Estado: Activos ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Proveedores registrados:** PROVEEDOR | CUIT | RUBROS | ACCIONES (Editar, Nueva OC). Distribuidora Rodados SRL 30-71234567-8 Cubiertas, camaras; Shimano Argentina (dist.) 30-69876543-2 Transmision, frenos; Venzo Bikes 30-70555444-1 Bicicletas.

## Pag. 22 - Nueva orden de compra  ⏵ HU5.2
- **Ruta:** `/compras/ordenes/nueva` | **Rol:** MR | **Breadcrumb:** `Compras / Nueva orden de compra` | **Titulo:** "Generar orden de compra"
- **Encabezado:** Proveedor (select "Proveedor registrado ▾" = `Distribuidora Rodados SRL`), Entrega estimada (`18/11/2026`), boton **Seleccionar proveedor**.
- **Agregar articulo:** Articulo (`R-0412 Pastillas V-brake` + 🔍 Buscar articulo), Cantidad solicitada (`24`), **+ Agregar articulo**.
- **Tabla Articulos de la orden:** ARTICULO | STOCK | CANTIDAD | COSTO EST. | ACCION (Quitar). Camara 29x2.10 2 / 20 / $98.000; Cubierta 26x2.10 5 / 12 / $178.800; Pastillas V-brake 4 / 24 / $86.400.
- **Resumen:** Articulos 3 | Unidades 56 | Estado al emitir "Pendiente / Enviada" | Total estimado **$363.200**.
- **Botones:** Guardar borrador | **Emitir orden de compra**.

## Pag. 23 - Recepcion de mercaderia  ⏵ HU5.3
- **Ruta:** `/compras/recepcion` | **Rol:** MR | **Breadcrumb:** `Compras / Recepcion de mercaderia` | **Titulo:** "Recepcion de mercaderia"
- **Encabezado Orden de compra recibida:** N° de OC (`OC-0055 · Distribuidora Rodados SRL` + 🔍 Buscar OC), Remito (`R 0003-00018822`), Fecha de recepcion (`11/11/2026`).
- **Tabla Control pedido vs. recibido:** PRODUCTO | PEDIDO | RECIBIDO | STOCK ANTES → DESPUES | ACCION. Camara 29x2.10 20/20 2→22 Confirmado; Cubierta 26x2.10 12/12 5→17 Confirmado; Pastillas V-brake 24/24 4→28 **Confirmar item** (pendiente en captura).
- **Banner `✓`:** "Al confirmar, las cantidades se suman automaticamente al stock y la OC 0055 pasa a Completada."
- **Botones:** Registrar faltante | **Confirmar recepcion**.

## Pag. 24 - Seguimiento e historial de compras  ⏵ HU5.4
- **Ruta:** `/compras/pedidos` | **Rol:** MR | **Breadcrumb:** `Compras / Pedidos` | **Titulo:** "Seguimiento e historial de compras"
- **KPIs:** Pendientes **2** (Llegan esta semana) | Parciales **1** (Faltante reclamado) | Recibidas (mes) **6** | Compras del mes **$2.140.000**
- **Filtros:** "Buscar por N° de OC", Proveedor: Todos ▾, Estado: Pendiente / Parcial / Recibido ▾, **Aplicar filtros**, Limpiar filtros. Boton **+ Nueva orden de compra**.
- **Tabla Pedidos de compra:** OC | PROVEEDOR | LLEGADA ESTIMADA | TOTAL | ESTADO | ACCIONES. OC-0058 Distribuidora Rodados 18/11/2026 $363.200 Pendiente (Ver detalle, Recibir); OC-0056 Shimano (dist.) 10/11/2026 $212.000 Parcial (Ver detalle, Recibir); OC-0055 Distribuidora Rodados 11/11/2026 $402.400 Recibido (Ver detalle).

## Pag. 25 - Reporte de facturacion por sector  ⏵ HU6.2
- **Ruta:** `/informes/por-sector` | **Rol:** AD | **Breadcrumb:** `Informes / Rendimiento por unidad de negocio` | **Titulo:** "Reporte de facturacion por sector"
- **Parametros:** Periodo del informe Desde `01/01/2026` Hasta `31/10/2026`, Vista (Mensual▾).
- **KPIs:** Total recaudado **$84.600.000** (Periodo seleccionado) | Mano de obra **$15.230.000** (18%) | Repuestos en taller **$11.840.000** (14%) | Ventas en mostrador **$57.530.000** (68%)
- **Grafico:** "Facturacion mensual por rubro (miles de $)" Ene-Oct, series Mano de obra / Repuestos en taller / Mostrador.
- **Botones:** Exportar PDF | Imprimir | **Generar informe**.

## Pag. 26 - Rotacion de inventario  ⏵ HU6.3
- **Ruta:** `/informes/rotacion` | **Rol:** AD (MR consulta) | **Breadcrumb:** `Informes / Rotacion de inventario` | **Titulo:** "Ranking de rotacion de productos"
- **Parametros:** Rango Desde `01/08/2026` Hasta `31/10/2026`, Categoria (Todas▾). Botones Exportar | **Consultar rotacion**.
- **Tabla Ranking de mayor salida:** # | PRODUCTO | UNIDADES | ACCION (Ver producto). 1 Camara 29x2.10 142; 2 Pastillas V-brake 118; 3 Cubierta 26x2.10 76; 4 Cadena HG40 8v 61. (Sigue: Luz LED, Inflador — Top 6)
- **Grafico:** "Unidades vendidas Top 6" barras: Camara 29, Pastillas, Cubierta 26, Cadena, Luz LED, Inflador.
- **Tabla Sin movimiento en el periodo:** PRODUCTO | STOCK | CAPITAL | ACCION (Ver producto). Rodillo entrenamiento 3 $474.000; Zapatillas calas 44 4 $268.000; Portabultos aluminio 6 $84.000.

## Pag. 27 - Evolucion de la cantidad de ventas  ⏵ HU6.4
- **Ruta:** `/informes/evolucion-ventas` | **Rol:** AD | **Breadcrumb:** `Informes / Historial de operaciones` | **Titulo:** "Evolucion de la cantidad de ventas"
- **Filtros comparativos:** Periodo A (Octubre 2026▾), Periodo B (Octubre 2025▾), Agrupar por (Mes▾). Botones Exportar | **Comparar periodos**.
- **KPIs:** Operaciones periodo A **412** (Oct. 2026) | Periodo B **381** (Oct. 2025) | Variacion **▲8,1%** (+31 operaciones) | Mes pico 2026 **Septiembre** (448 operaciones)
- **Grafico:** "Cantidad de operaciones por mes" Ene-Oct, series 2025 / 2026.

## Pag. 28 - Historial de comprobantes de venta  ⏵ HU3.4
- **Ruta:** `/ventas/historial` | **Rol:** AD (LG consulta) | **Breadcrumb:** `Ventas / Historial de comprobantes` | **Titulo:** "Historial de comprobantes de venta"
- **Filtros:** Desde `01/11/2026`, Hasta `11/11/2026`, N° de comprobante (`V-2282`), Cliente/vendedor (Todos▾), Limpiar, 🔍 **Buscar ventas**.
- **KPI:** Comprobantes encontrados (cantidad segun filtro).
- **Tabla:** N° | FECHA | CLIENTE | TOTAL | ACCION (Ver detalle). V-2282 11/11 Ferrero Lucas $618.450; V-2281 11/11 Paz Diego $189.000; V-2274 06/11 Medina Raul $35.500.
- **Panel Detalle V-2282:** Bici Venzo Loki R29 M $520.000, Casco Fox Mainframe M $89.000, Candado U Kryptonite $42.000, Descuento 5% $32.550, Medio de pago Efectivo, Total $618.450. Boton **Reimprimir**.

## Pag. 29 - Ajustes manuales e historial de movimientos  ⏵ HU2.4
- **Ruta:** `/stock/auditoria` | **Rol:** AD | **Breadcrumb:** `Stock / Auditoria de inventario` | **Titulo:** "Ajustes manuales e historial de movimientos"
- **Formulario Nuevo ajuste manual:** Producto (`A-1102 Casco Fox Mainframe M` + 🔍 Buscar producto), Stock en sistema (4), Conteo fisico (`3`), Motivo (Rotura▾), Justificacion (obligatoria) * (`Golpe en exhibicion, no apto para la venta`).
- **Banner `!`:** "Sin justificacion el boton Confirmar ajuste no se habilita." Botones Cancelar | **Confirmar ajuste** (disabled hasta justificar).
- **Filtros:** "Buscar movimientos del producto", Tipo: Todos ▾, Periodo: Ultimo mes ▾, 🔍 Buscar, Limpiar filtros.
- **Tabla Historial de trazabilidad del inventario:** FECHA | TIPO | ORIGEN/JUSTIFICACION | CANT. | SALDO | USUARIO | ACCION (Ver detalle). 11/11 17:20 Ajuste Rotura en exhibicion 1 3 Admin.; 11/11 10:15 Venta V-2281 1 4 L. Gomez; 03/11 09:40 Ingreso Recepcion OC-0052 +4 5 M. Ruiz.

## Pag. 30 - Reporte de deudas y cobros pendientes  ⏵ HU6.5
- **Ruta:** `/informes/deudas` | **Rol:** AD (LG: ver/cobrar) | **Breadcrumb:** `Informes / Deudas y cobros pendientes` | **Titulo:** "Reporte de deudas y cobros pendientes"
- **Parametros:** Fecha de corte (`20/11/2026`), Origen de la deuda (Todos▾), Cliente (Todos), 🔍 Buscar, **Generar reporte**, Exportar.
- **KPIs:** Total adeudado **$838.000** (Acumulado a la fecha) | Ventas comerciales **$425.000** (2 clientes) | Reservas/senas **$328.000** (2 reservas) | Ordenes de trabajo **$85.000** (1 OT) | Clientes con deuda **5**
- **Tabla Clientes con saldo deudor:** CLIENTE | ORIGEN | OPERACION | FECHA | MONTO ADEUDADO | ACCIONES (Ver cuenta, Registrar cobro). Club Ciclista Sunchales Venta comercial V-2190 15/10/2026 $245.000; Municipalidad (flota) Venta comercial V-2201 20/10/2026 $180.000; Sosa Marcela Reserva/sena R-0051 11/11/2026 $287.000; Paz Diego Reserva/sena R-0049 08/11/2026 $41.000; Medina Raul OT OT-0136 08/11/2026 $85.000.
- **Pie:** "Total de deudas y cobros pendientes $838.000".

## Pag. 31 - Reporte consolidado de ingresos  ⏵ HU6.6
- **Ruta:** `/informes/ingresos` | **Rol:** AD | **Breadcrumb:** `Informes / Ingresos` | **Titulo:** "Reporte consolidado de ingresos"
- **Filtros:** Desde `01/11/2026`, Hasta `20/11/2026`, Medio de pago (Todos - efectivo, transferencia, tarjeta▾), Exportar, **Generar reporte**.
- **KPIs por medio:** Efectivo **$2.410.000** (Subtotal) | Transferencia **$1.870.000** (Subtotal) | Tarjeta **$2.960.000** (Subtotal) | **Total general $7.240.000** (Periodo)
- **Tabla Detalle de ingresos:** FECHA | ORIGEN | COMPROBANTE | MEDIO | IMPORTE | ACCION (Ver comprobante). 20/11 Venta directa V-2350 Tarjeta $189.000; 19/11 Cobro de taller OT-0151 Efectivo $64.500; 18/11 Sena R-0055 Transferencia $90.000; 18/11 Cancelacion de saldo Club Ciclista Transferencia $100.000.

## Pag. 32 - Reporte consolidado de egresos  ⏵ HU6.7
- **Ruta:** `/informes/egresos` | **Rol:** AD | **Breadcrumb:** `Informes / Egresos` | **Titulo:** "Reporte consolidado de egresos"
- **Filtros:** Desde `01/11/2026`, Hasta `20/11/2026`, Categoria/concepto (Todas▾), Exportar, **Consultar egresos**.
- **KPIs:** Pagos a proveedores **$1.180.000** | Reintegros por devolucion **$58.500** | Gastos generales de caja **$96.000** | **Total de egresos $1.334.500** (Periodo)
- **Tabla Detalle de egresos:** FECHA | CONCEPTO | DETALLE | MEDIO | MONTO | ACCION (Ver comprobante). 18/11 Pago a proveedores "OC-0055 Distribuidora Rodados" Transferencia $402.400; 11/11 Reintegro por devolucion "V-2274 pedal" Efectivo $23.000; 11/11 Gasto general de caja "Flete proveedor" Efectivo $18.000.

---

**Orden de implementacion sugerido:** Pag.1 (login/RBAC) -> Pag.2-5 (dashboards) -> Pag.6-9 (taller/cliente) -> Pag.19-20+10 (catalogo/stock) -> Pag.12-14 (ventas) -> Pag.11 (caja) -> Pag.15 (liquidacion OT) -> Pag.21-24 (compras) -> Pag.16-18 (clientes/cuenta) -> Pag.25-32 (reportes/auditoria).

**Siguiente documento:** `06-modelo-datos-y-reglas-negocio.md`
