# 07 - Datos Semilla del Prototipo (Seed Data)

> Dataset literal extraido de las 32 pantallas de `La_Veloz_Prototipos.pdf` para poblar la base de datos inicial y replicar exactamente el prototipo.
> Fecha ficticia del prototipo: **Mie 11/11/2026** (salvo reportes con cortes 20/11/2026 y 31/10/2026). Importes en ARS.
> Usar tal cual en inserts/`seeders`; los `id` numericos son referenciales (mapear a FK reales).

---

## 1. Usuarios de demostracion

| Usuario | Nombre | Rol | Iniciales | Notas |
|---|---|---|---|---|
| `jp` (sugerido) | Juan Perez | MECANICO (`ROL · MECANICO / TALLER`) | JP | Mecanico asignado en OT-0146 y OT-0142. |
| `lgomez` | Lucia Gomez | VENDEDOR (`ROL · VENDEDOR / CAJERO`) | LG | Precargado en el login del prototipo (Pag. 1). |
| `mr` (sugerido) | Martin Ruiz | COMPRAS (`ROL · COMPRAS Y STOCK`) | MR | Encargado de compras. |
| `admin` (sugerido) | Administrador | DUENO (`ROL · DUENO / ADMINISTRADOR`) | AD | Acceso total; usuario de ajustes "Admin." en auditoria. |

```json
[
  {"usuario": "jp", "nombre": "Juan Perez", "rol": "MECANICO", "iniciales": "JP"},
  {"usuario": "lgomez", "nombre": "Lucia Gomez", "rol": "VENDEDOR", "iniciales": "LG"},
  {"usuario": "mr", "nombre": "Martin Ruiz", "rol": "COMPRAS", "iniciales": "MR"},
  {"usuario": "admin", "nombre": "Administrador", "rol": "DUENO", "iniciales": "AD"}
]
```

## 2. Clientes

| Nombre | DNI | Telefono | Email | Obs. |
|---|---|---|---|---|
| Rodriguez, Ana | 32.456.789 | 3493 41-2345 | ana.rodriguez@mail.com | 2 bicicletas; saldo $0 (Pag. 17). |
| Gomez, Pablo | 30.221.554 | 3493 43 9087 | — | OT-0143; saldo a favor $5.000 (cta. cte.). |
| Sosa, Marcela | 28.114.902 | 3493 40 5521 | — | Reserva R-0051. |
| Bianchi, Julia | — | — | — | OT-0139 / OT-0142-related. |
| Ferrero, Lucas | 35.908.211 | 3493 50 1188 | lferrero@mail.com | Alta ejemplo Pag. 16 (Av. Belgrano 845, Sunchales). Compra V-2282. |
| Paz, Diego | — | — | — | V-2281; reserva R-0049. |
| Lopez, Carla | — | — | — | V-2279 $56.000 transferencia. |
| Medina, Raul | — | — | — | V-2274 devolucion; OT-0136. |
| Club Ciclista Sunchales | (corporativo) | — | — | Cta. cte. adeuda $245.000; pago parcial $100.000 → $145.000. |
| Municipalidad (flota) | (corporativo) | — | — | Adeuda $180.000 (V-2201). |
| Consumidor final | — | — | — | Venta anonima V-2280. |

## 3. Rodados (bicicletas de clientes)

| Cliente | Marca / Modelo | Color | N° cuadro | Tipo |
|---|---|---|---|---|
| Rodriguez, Ana | Venzo Raptor R29 | Negro mate | VZ29-77812 | — |
| Rodriguez, Ana | Topmega Sunshine R26 | Blanca | — | — |
| Rodriguez, Ana (nuevo, Pag. 9) | Raleigh Mojave 2.0 R27.5 | Azul | RL-5520931 | MTB — "Bicicleta del hijo" |
| Gomez, Pablo | Olmo Safari R26 | — | — (OT-0143) | — |
| Sosa, Marcela | Topmega R26 | — | — (OT-0144) | — |
| Bianchi, Julia | Raleigh Mojave 2.0 | — | — (OT-0139) | — |

## 4. Ordenes de Trabajo (OT) y presupuestos

| OT | Cliente | Bicicleta | Estado prototipo | Detalle |
|---|---|---|---|---|
| OT-0088 | Rodriguez, Ana | Topmega R26 | Historica | 14/03/2026; repuesto Camara; garantia Vencida. |
| OT-0117 | Club Ciclista Sunchales | (2 bicis, service) | Cta. cte. | 28/10; cargo $80.000. |
| OT-0136 | Medina, Raul | — | Finalizado (entrega) | Deuda/monto $85.000 en reporte HU6.5. |
| OT-0139 | Bianchi, Julia | Raleigh Mojave 2.0 | Finalizado | Liquidacion: repuestos $36.500 + mano obra $28.000 = **$64.500**; cobro baja en caja 11:20 $64.500 transferencia. Camara 27.5x2.10 descontada 09:58. |
| OT-0142 | Rodriguez, Ana | Venzo Raptor R29 | En reparacion | Falla: "Frenos traseros no responden, cambios duros". Repuestos: Pastillas freno disco Shimano x2 (stock 16→14), Cable de cambio inox x1 (quedan 38). Tareas: Ajuste/purgado frenos Hecha, Calibracion cambios Hecha, Centrado rueda trasera En curso, Lubricacion Pendiente. |
| OT-0143 | Gomez, Pablo | Olmo Safari R26 | Por aprobar | Diagnostico: Transmision gastada. Presupuesto v2: Cadena HG40 8v $18.500 + Pinon 8v $32.000 + Service/transmision $28.000 + Purgado freno $15.000. Totales prototipo: repuestos $75.400, mano obra $43.000, **total $118.400**. Justificacion mod.: "Se detecto aire en el circuito del freno trasero". |
| OT-0144 | Sosa, Marcela | Topmega R26 | En diagnostico | Dashboard taller. |
| OT-0146 | Rodriguez, Ana | Venzo Raptor R29 Negra | En diagnostico (al confirmar) | Se genera desde Pag. 6: trabajos "Service completo + revision de frenos", entrega est. 13/11/2026, mecanico Juan Perez. |
| OT-0151 | — | — | Cobro taller (ingresos) | 19/11: $64.500 efectivo (reporte HU6.6). |

## 5. Productos (catalogo unificado)

| Codigo | Producto | Marca | Costo | Venta | Stock | Min. | Disponible en |
|---|---|---|---|---|---|---|---|
| R-1544 | Cadena Shimano HG40 8v (desc. "Cadena HG40 8v") | Shimano | $11.200 | $18.500 | 20 (inicial) | 6 | Venta y taller |
| R-1530 | Camara 29x2.10 | Kenda | — | $8.200 | 3 (dash) / 2 (reposicion) | 10 | Venta y taller |
| R-0412 | Pastillas V-brake | — | — | — | 4 | 12 | — |
| R-0990 | Cubierta 26x2.10 | — | — | — | 5 | 6 | — |
| A-0221 | Inflador de mano | — | — | — | 6 | 6 | — |
| A-1102 | Casco Fox Mainframe M ("Casco Fox M") | Fox | — | — (item venta $89.000) | 4 sistema / 3 fisico | — | Venta |
| R-1021 | Pastillas freno disco (Shimano) | Shimano | — | — | 14 | — | Venta y taller |
| B-0311 | Venzo Loki R29 M | Venzo | — | $520.000 | 3 | — | Venta |

Otros productos mencionados en pantallas (sin fila completa en catalogo): Candado U Kryptonite ($42.000), Luz trasera LED USB (stock 22→20; tambien "Luz LED" en rotacion), Camara 27.5x2.10 (9→8), Cable de cambio inox (quedan 38), Rueda 29 Shimano, Olmo Folding R20 Gris, Pedal plataforma aluminio ($23.000), Puños ergonomicos ($12.500), Guantes talle L, Rodillo entrenamiento (stock 3, capital $474.000), Zapatillas calas 44 (4, $268.000), Portabultos aluminio (6, $84.000).

> **Nota Sprint 18 (2026-12-29):** la extraccion original no tenia costo/venta para varios productos. Para el seed y las pruebas se completaron valores estimados: R-1530 costo $4.900; R-0412 costo $3.600 y venta $6.200; R-0990 costo $14.900 y venta $24.500; A-0221 costo $6.500 y venta $11.500; A-1102 costo $52.000; R-1021 costo $9.500 y venta $16.500; B-0311 costo $360.000. R-1544 mantiene $11.200/$18.500.

Agregados del dashboard de stock (Pag. 4): catalogo **1.248 productos / 32 categorias**, stock critico **18**, OC pendientes **4** (2 esta semana), proveedores activos **14**.

## 6. Proveedores

| Razon social | CUIT | Rubros | Contacto / canal |
|---|---|---|---|
| Distribuidora Rodados SRL | 30-71234567-8 | Cubiertas, camaras | Marcelo Diaz; ventas@rodados.com.ar; 341 555-0192; Transferencia 30 dias; Web |
| Shimano Argentina (dist.) | 30-69876543-2 | Transmision, frenos | — |
| Venzo Bikes | 30-70555444-1 | Bicicletas | — |

## 7. Ordenes de compra y recepciones

| OC | Proveedor | Llegada est. | Total | Estado |
|---|---|---|---|---|
| OC-0052 | — | — | — | Ingreso +4 (pastillas) 03/11 por M. Ruiz (auditoria Pag. 29). |
| OC-0055 | Distribuidora Rodados SRL | 11/11/2026 | $402.400 | Recibido/Completada. Remito R 0003-00018822, recepcion 11/11/2026. Items: Camara 29x2.10 pedido 20 (2→22), Cubierta 26x2.10 12 (5→17), Pastillas V-brake 24 (4→28). Pago en egresos 18/11 $402.400 transferencia. |
| OC-0056 | Shimano (dist.) | 10/11/2026 | $212.000 | Parcial (faltante reclamado). |
| OC-0058 | Distribuidora Rodados | 18/11/2026 | $363.200 | Pendiente. Items de Pag. 22: Camara x20 $98.000, Cubierta x12 $178.800, Pastillas x24 $86.400; unidades 56. |

KPIs compras del mes (Pag. 24): pendientes 2, parciales 1, recibidas 6, **compras del mes $2.140.000**.

## 8. Ventas, reservas y devoluciones

### Ventas

| Comprobante | Fecha | Cliente | Detalle / total | Medio |
|---|---|---|---|---|
| V-1904 | 20/12/2025 | Rodriguez, Ana | Bicicleta Venzo Raptor R29 $780.000 | — |
| V-2011 | 02/09/2026 | Rodriguez, Ana | Casco + luces $64.000 | — |
| V-2190 | 15/10/2026 | Club Ciclista Sunchales | Cascos y luces $165.000 (cta. cte.) | — |
| V-2201 | 20/10/2026 | Municipalidad (flota) | $180.000 (cta. cte.) | — |
| V-2219 | (dev. 04/11) | — | Guantes talle L — devolucion "Cambio" | — |
| V-2274 | 06/11/2026 | Medina, Raul | Pedal plataforma $23.000 + Puños ergonomicos $12.500 = $35.500; devolucion 11/11 nota de credito $23.000 | — |
| V-2279 | 11/11/2026 | Lopez, Carla | $56.000 | Transferencia |
| V-2280 | 11/11/2026 | Consumidor final | $24.600 | Efectivo |
| V-2281 | 11/11/2026 | Paz, Diego | $189.000 (incluye Casco Fox Mainframe M -1: stock 5→4); ingreso caja tarjeta 10:15 | Tarjeta |
| V-2282 | 11/11/2026 | Ferrero, Lucas | Venzo Loki R29 M $520.000 + Casco Fox $89.000 + Candado U Kryptonite $42.000; subtotal $651.000 - 5% $32.550 = **$618.450**; Factura B | Efectivo |
| V-2350 | 20/11/2026 | — | $189.000 (ingreso HU6.6) | Tarjeta |

KPIs mostrador (Pag. 3): ventas del dia **$486.300** (12 operaciones) — nota: los renglones visibles suman mas por incluir compras grandes; para seed de dashboard usar el KPI tal cual o recalcular a partir de movimientos de caja del dia.

### Reservas

| Nro | Cliente | Producto | Precio | Sena | Saldo | Estado |
|---|---|---|---|---|---|---|
| R-0049 | Paz, Diego | Rueda 29 Shimano | $71.000 (inferido) | $30.000 | $41.000 | Activa |
| R-0051 | Sosa, Marcela | Olmo Folding R20 Gris | $410.000 | $123.000 (30%) | $287.000 | Activa; stock libre 2→1; precio congelado |
| R-0055 | — | — | — | $90.000 (ingreso HU6.6, 18/11 transferencia) | — | Sena registrada |

### Devoluciones

| Fecha | Comprobante origen | Producto | Motivo | Resolucion | Importe |
|---|---|---|---|---|---|
| 11/11/2026 | V-2274 | Pedal plataforma | Incompatible / "No es compatible" | Nota de credito (reingresa: Si, empaque original) | $23.000 |
| 04/11/2026 | V-2219 | Guantes talle L | Talle incorrecto | Cambio | — |

## 9. Caja diaria - Jornada 11/11/2026 (Pag. 11)

| Concepto | Valor |
|---|---|
| Apertura | 08:30 — **$50.000** |
| Ingresos del dia | $604.700 (ventas + taller) |
| Egresos del dia | $38.000 (2 movimientos; visible: flete $18.000 efectivo) |
| Saldo esperado | $616.700 al cierre |
| Movimientos | 10:15 Venta V-2281 Tarjeta Ingreso $189.000; 11:20 Cobro OT-0139 Transferencia Ingreso $64.500; 12:05 Pago flete proveedor Efectivo Egreso $18.000 |
| Arqueo declarado | Efectivo contado $236.200; Tarjeta (lote) $251.000; Transferencias $128.500 |
| Arqueo registrado | Efectivo $236.200 (dif. $0); Tarjeta $251.000 (dif. $0); Transferencia $129.500 (dif. **$1.000**) |

## 10. Cuenta corriente (Pag. 18 y Pag. 30)

| Cliente | Saldo inicial prototipo | Estado |
|---|---|---|
| Club Ciclista Sunchales | $245.000 (V-2190 $165.000 15/10 + OT-0117 $80.000 28/10); pago parcial 11/11 $100.000 transferencia → **$145.000** | Adeuda |
| Municipalidad (flota) | $180.000 (V-2201 20/10) | Adeuda |
| Gomez, Pablo | $5.000 | A favor |

## 11. Metricas de reportes (para seed de agregados)

### Facturacion por sector (HU6.2) - 01/01/2026 al 31/10/2026
Total recaudado **$84.600.000**: Mano de obra $15.230.000 (18%), Repuestos en taller $11.840.000 (14%), Ventas en mostrador $57.530.000 (68%).

### Panel general (Pag. 5) - mes en curso
Facturacion del mes **$9.840.000** (+12% vs. octubre): Taller $3.120.000 (32%), Mostrador $6.720.000 (68%); operaciones del mes **412** (+8% interanual).

### Rotacion (HU6.3) - 01/08/2026 al 31/10/2026
Mayor salida: Camara 29x2.10 **142**, Pastillas V-brake **118**, Cubierta 26x2.10 **76**, Cadena HG40 8v **61** (+ Luz LED e Inflador en Top 6). Sin movimiento: Rodillo entrenamiento (stock 3, capital $474.000), Zapatillas calas 44 (4, $268.000), Portabultos aluminio (6, $84.000).

### Evolucion de ventas (HU6.4)
Octubre 2026: **412** operaciones vs. Octubre 2025: **381** (**+8,1%**, +31). Mes pico 2026: Septiembre **448** operaciones.

### Reporte de deudas (HU6.5) - corte 20/11/2026
Total adeudado **$838.000** (5 clientes): ventas comerciales $425.000 (Club Ciclista $245.000 + Municipalidad $180.000), reservas/senas $328.000 (Sosa $287.000 + Paz $41.000), OT $85.000 (Medina OT-0136).

### Ingresos consolidados (HU6.6) - 01/11 al 20/11/2026
Total **$7.240.000**: Tarjeta $2.960.000, Efectivo $2.410.000, Transferencia $1.870.000. Detalle visible: V-2350 tarjeta $189.000; OT-0151 efectivo $64.500 (cobro taller); R-0055 transferencia $90.000 (sena); Club Ciclista transferencia $100.000 (cancelacion saldo).

### Egresos consolidados (HU6.7) - 01/11 al 20/11/2026
Total **$1.334.500**: Pagos a proveedores $1.180.000 (OC-0055 $402.400 transferencia 18/11), Reintegros por devolucion $58.500 (V-2274 pedal $23.000 efectivo 11/11), Gastos generales de caja $96.000 (flete proveedor $18.000 efectivo 11/11).

### Dashboard taller (Pag. 2)
En diagnostico 4 (2 hoy), En reparacion 7 (48-72 h habiles), Esperando aprobacion 3, Listas para entregar 5 (cliente avisado).

### Dashboard mostrador (Pag. 3)
Ventas del dia $486.300 (12 operaciones), caja Abierta desde 08:30 $50.000, senas activas 6 ($312.000 por cobrar), bicis listas p/entregar 5 (cobro pendiente).

---

## 12. JSON consolidado (copiar/pegar en seeders)

```json
{
  "usuarios": [
    {"usuario": "jp", "nombre": "Juan Perez", "rol": "MECANICO", "iniciales": "JP"},
    {"usuario": "lgomez", "nombre": "Lucia Gomez", "rol": "VENDEDOR", "iniciales": "LG"},
    {"usuario": "mr", "nombre": "Martin Ruiz", "rol": "COMPRAS", "iniciales": "MR"},
    {"usuario": "admin", "nombre": "Administrador", "rol": "DUENO", "iniciales": "AD"}
  ],
  "clientes": [
    {"nombre": "Rodriguez, Ana", "dni": "32.456.789", "telefono": "3493 41-2345", "email": "ana.rodriguez@mail.com"},
    {"nombre": "Gomez, Pablo", "dni": "30.221.554", "telefono": "3493 43 9087"},
    {"nombre": "Sosa, Marcela", "dni": "28.114.902", "telefono": "3493 40 5521"},
    {"nombre": "Ferrero, Lucas", "dni": "35.908.211", "telefono": "3493 50 1188", "email": "lferrero@mail.com", "domicilio": "Av. Belgrano 845", "localidad": "Sunchales"}
  ],
  "rodados": [
    {"cliente_dni": "32.456.789", "marca": "Venzo", "modelo": "Raptor R29", "tipo": null, "color": "Negro mate", "nro_cuadro": "VZ29-77812"},
    {"cliente_dni": "32.456.789", "marca": "Topmega", "modelo": "Sunshine R26", "tipo": null, "color": "Blanca", "nro_cuadro": null},
    {"cliente_dni": "32.456.789", "marca": "Raleigh", "modelo": "Mojave 2.0 R27.5", "tipo": "MTB", "color": "Azul", "nro_cuadro": "RL-5520931", "observaciones": "Bicicleta del hijo"}
  ],
  "ordenes_trabajo": [
    {"codigo": "OT-0139", "cliente": "Bianchi, Julia", "bicicleta": "Raleigh Mojave 2.0", "estado": "Finalizado", "liquidacion": {"repuestos": 36500, "mano_obra": 28000, "total": 64500}},
    {"codigo": "OT-0142", "cliente_dni": "32.456.789", "bicicleta": "Venzo Raptor R29", "estado": "En reparacion", "falla": "Frenos traseros no responden, cambios duros"},
    {"codigo": "OT-0143", "cliente_dni": "30.221.554", "bicicleta": "Olmo Safari R26", "estado": "Por aprobar", "diagnostico": "Transmision gastada"},
    {"codigo": "OT-0144", "cliente_dni": "28.114.902", "bicicleta": "Topmega R26", "estado": "En diagnostico"}
  ],
  "productos": [
    {"codigo": "R-1544", "descripcion": "Cadena Shimano HG40 8v", "categoria": "Repuestos > Transmision", "marca": "Shimano", "precio_costo": 11200, "precio_venta": 18500, "stock_actual": 20, "stock_minimo": 6, "disponible_en": "Venta y taller"},
    {"codigo": "R-1530", "descripcion": "Camara 29x2.10", "marca": "Kenda", "precio_venta": 8200, "stock_actual": 2, "stock_minimo": 10, "disponible_en": "Venta y taller"},
    {"codigo": "R-0412", "descripcion": "Pastillas V-brake", "stock_actual": 4, "stock_minimo": 12},
    {"codigo": "R-0990", "descripcion": "Cubierta 26x2.10", "stock_actual": 5, "stock_minimo": 6},
    {"codigo": "A-0221", "descripcion": "Inflador de mano", "stock_actual": 6, "stock_minimo": 6},
    {"codigo": "A-1102", "descripcion": "Casco Fox Mainframe M", "marca": "Fox", "stock_actual": 4, "disponible_en": "Venta"},
    {"codigo": "R-1021", "descripcion": "Pastillas freno disco Shimano", "stock_actual": 14, "disponible_en": "Venta y taller"},
    {"codigo": "B-0311", "descripcion": "Venzo Loki R29 M", "marca": "Venzo", "precio_venta": 520000, "stock_actual": 3, "disponible_en": "Venta"}
  ],
  "proveedores": [
    {"razon_social": "Distribuidora Rodados SRL", "cuit": "30-71234567-8", "rubros": "Cubiertas, camaras", "contacto": "Marcelo Diaz", "telefono": "341 555-0192", "email": "ventas@rodados.com.ar", "condicion_pago": "Transferencia 30 dias", "canal_pedido": "Web"},
    {"razon_social": "Shimano Argentina (dist.)", "cuit": "30-69876543-2", "rubros": "Transmision, frenos"},
    {"razon_social": "Venzo Bikes", "cuit": "30-70555444-1", "rubros": "Bicicletas"}
  ],
  "ordenes_compra": [
    {"codigo": "OC-0055", "proveedor_cuit": "30-71234567-8", "llegada_estimada": "2026-11-11", "total": 402400, "estado": "Completada", "items": [
      {"producto_codigo": "R-1530", "cantidad_solicitada": 20, "cantidad_recibida": 20},
      {"producto_codigo": "R-0990", "cantidad_solicitada": 12, "cantidad_recibida": 12},
      {"producto_codigo": "R-0412", "cantidad_solicitada": 24, "cantidad_recibida": 24}
    ], "remito": "R 0003-00018822"},
    {"codigo": "OC-0056", "proveedor_cuit": "30-69876543-2", "llegada_estimada": "2026-11-10", "total": 212000, "estado": "Parcial"},
    {"codigo": "OC-0058", "proveedor_cuit": "30-71234567-8", "llegada_estimada": "2026-11-18", "total": 363200, "estado": "Pendiente", "items": [
      {"producto_codigo": "R-1530", "cantidad_solicitada": 20, "costo_estimado_total": 98000},
      {"producto_codigo": "R-0990", "cantidad_solicitada": 12, "costo_estimado_total": 178800},
      {"producto_codigo": "R-0412", "cantidad_solicitada": 24, "costo_estimado_total": 86400}
    ]}
  ],
  "ventas": [
    {"codigo": "V-2279", "fecha": "2026-11-11", "cliente": "Lopez, Carla", "total": 56000, "medio_pago": "Transferencia"},
    {"codigo": "V-2280", "fecha": "2026-11-11", "cliente": "Consumidor final", "total": 24600, "medio_pago": "Efectivo"},
    {"codigo": "V-2281", "fecha": "2026-11-11", "cliente": "Paz, Diego", "total": 189000, "medio_pago": "Tarjeta"},
    {"codigo": "V-2282", "fecha": "2026-11-11", "cliente_dni": "35.908.211", "total": 618450, "medio_pago": "Efectivo", "comprobante_tipo": "Factura B", "items": [
      {"producto_codigo": "B-0311", "descripcion": "Bicicleta Venzo Loki R29 M", "cantidad": 1, "precio_unitario": 520000},
      {"producto_codigo": "A-1102", "descripcion": "Casco Fox Mainframe M", "cantidad": 1, "precio_unitario": 89000},
      {"descripcion": "Candado U Kryptonite", "cantidad": 1, "precio_unitario": 42000}
    ], "subtotal": 651000, "descuento": 32550}
  ],
  "reservas": [
    {"codigo": "R-0051", "cliente_dni": "28.114.902", "producto": "Olmo Folding R20 Gris", "precio": 410000, "sena": 123000, "saldo": 287000, "estado": "Activa"},
    {"codigo": "R-0049", "cliente": "Paz, Diego", "producto": "Rueda 29 Shimano", "sena": 30000, "saldo": 41000, "estado": "Activa"}
  ],
  "devoluciones": [
    {"fecha": "2026-11-11", "venta_codigo": "V-2274", "producto": "Pedal plataforma", "motivo": "Incompatible", "resolucion": "Nota de credito", "importe": 23000},
    {"fecha": "2026-11-04", "venta_codigo": "V-2219", "producto": "Guantes talle L", "motivo": "Talle incorrecto", "resolucion": "Cambio"}
  ],
  "caja": {
    "fecha": "2026-11-11", "monto_inicial": 50000, "apertura": "08:30", "estado": "Abierta",
    "ingresos": 604700, "egresos": 38000, "saldo_esperado": 616700,
    "movimientos": [
      {"hora": "10:15", "concepto": "Venta V-2281", "medio": "Tarjeta", "tipo": "Ingreso", "importe": 189000},
      {"hora": "11:20", "concepto": "Cobro OT-0139", "medio": "Transferencia", "tipo": "Ingreso", "importe": 64500},
      {"hora": "12:05", "concepto": "Pago flete proveedor", "medio": "Efectivo", "tipo": "Egreso", "importe": 18000}
    ],
    "arqueo": {"declarado": {"Efectivo": 236200, "Tarjeta": 251000, "Transferencia": 128500}, "registrado": {"Efectivo": 236200, "Tarjeta": 251000, "Transferencia": 129500}}
  },
  "cuentas_corrientes": [
    {"cliente": "Club Ciclista Sunchales", "saldo": 145000, "estado": "Adeuda", "movimientos": [
      {"fecha": "2026-10-15", "concepto": "V-2190 cascos y luces", "debe": 165000, "saldo": 165000},
      {"fecha": "2026-10-28", "concepto": "OT-0117 service 2 bicis", "debe": 80000, "saldo": 245000},
      {"fecha": "2026-11-11", "concepto": "Pago parcial transferencia", "haber": 100000, "saldo": 145000}
    ]},
    {"cliente": "Municipalidad (flota)", "saldo": 180000, "estado": "Adeuda"},
    {"cliente_dni": "30.221.554", "saldo": -5000, "estado": "A favor"}
  ]
}
```

> **Nota:** donde el prototipo no muestra un precio/stock exacto se deja `null`/sin fila y se marca "(inferido)" en las secciones anteriores; no inventar datos en el seed mas alla de lo necesario para cerrar totales visibles.

---

**Fin de la documentacion tecnica.** Para implementar, comenzar por `AGENTS.md` (indice) y seguir el orden sugerido al final de `05-especificacion-pantallas-ui.md`.
