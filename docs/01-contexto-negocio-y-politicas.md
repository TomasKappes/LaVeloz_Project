# 01 - Contexto de Negocio y Politicas

> Documento de referencia funcional para implementar el **Sistema de Gestion Integral de Bicicleteria "La Veloz"**.
> Fuente original: `PBLV-export.pdf` (relevamiento academico, Practica Profesionalizante 1).

---

## 1. Ficha academica del proyecto

| Campo | Detalle |
|---|---|
| Institucion / Carrera | Analista en Sistemas - ISSD |
| Materia | Practica Profesionalizante 1 |
| Anio | 2026 |
| Proyecto | Sistema de Gestion Integral para Bicicleteria "La Veloz" |
| Integrantes | Tomas Kappes, Franco Salomon, Franco Aguero, Alexander Diello |
| Docente | Horacio Choque |
| Documentos fuente | `PBLV-export.pdf` (relevamiento y propuesta), `La_Veloz_Prototipos.pdf` (prototipos Figma, 32 pantallas) |

Contexto del encargo: el equipo realizo un relevamiento inicial (entrevistas, cuestionario de 51 preguntas y visita de campo) para comprender el funcionamiento actual, identificar necesidades y definir la propuesta de un sistema de informacion. La etapa documentada corresponde al **analisis inicial (AS-IS) + propuesta/to-be funcional**, sin fijar todavia lenguaje, motor de base de datos ni arquitectura fisica.

---

## 2. Presentacion de la empresa

**"La Veloz"** es un comercio local dedicado al rubro del ciclismo, ubicado en **Sunchales, provincia de Santa Fe, Argentina**. Atiende en forma directa y presencial, sin tienda online ni e-commerce; alrededor del 100% de las ventas se concretan en el local. Las consultas por WhatsApp/redes sociales se responden dentro de las 4 horas habiles, pero el cierre y cobro se realiza en el local.

**Radio de influencia:** clientes de Sunchales y localidades en un radio aproximado de 40-50 km.

### Modelo de negocio

- **Comercio minorista** orientado al consumidor final: desde personas que usan la bicicleta como transporte diario hasta deportistas de alto nivel.
- **Dos patas que se retroalimentan:**
  1. **Salon de ventas:** bicicletas, repuestos, accesorios e indumentaria.
  2. **Taller mecanico:** mantenimiento, reparaciones y servicios tecnicos, que fideliza al cliente y genera venta de repuestos.
- **Atencion personalizada** como diferencial: asesoramiento segun uso, talle y presupuesto, con ajuste biometrico basico (asiento/manubrio) al entregar una bicicleta.

### Productos y servicios

**Taller / servicio tecnico**
- Mantenimiento preventivo y correctivo (frenos, cambios, centrado de ruedas, parches, lubricacion).
- Mecanica avanzada: suspensiones hidraulicas y de aire, purgado de frenos de disco, cableado interno, diagnostico de bicicletas/monopatines electricos.
- Restauracion de bicicletas clasicas/antiguas y customizacion (pintura, cambio de componentes).
- Armado desde cero de bicicletas a partir de piezas o cuadros personalizados.

**Comercializacion**
- Bicicletas nuevas y seminuevas (MTB, ruta, urbanas, playeras, infantiles, triciclos): Venzo Raptor R29, Olmo Safari R26, Topmega R26/Sunshine R26, Venzo Loki R29, Raleigh Mojave 2.0, Olmo Folding R20, entre otras.
- Repuestos criticos: cadenas, pinones, transmisiones, camaras (ej. 29x2.10), cubiertas (ej. 26x2.10), pastillas de freno (disco/V-brake), cables, pedales.
- Accesorios: cascos (ej. Fox Mainframe), luces (LED USB), candados U (Kryptonite), infladores, herramientas portatiles, espejos, portacelulares.
- Indumentaria ciclista: ropa tecnica, guantes, zapatillas con calas, lentes UV.

**Servicios de valor agregado**
- Ajuste biometrico basico.
- Consignacion de bicicletas usadas (comision por venta).
- Garantia y revisiones postventa.

---

## 3. Historia y trayectoria

- **Decada de 1960:** fundacion vinculada a la familia Villata, referente del ciclismo regional.
- **Crecimiento progresivo:** ampliacion de actividades (venta + taller) y adaptacion a nuevas tecnologias y tendencias.
- **1985:** incendio con destruccion total del local; reconstruccion completa.
- **2019:** cambio de firma y de propietarios; se conserva la denominacion comercial **"La Veloz"** por su trayectoria y reconocimiento.
- **2021:** tormenta severa con derrumbe del techo; reconstruccion y reorganizacion del espacio.
- **Actualidad:** continuan venta de bicicletas/repuestos/accesorios y taller, con objetivo de atender un radio de 40-50 km manteniendo atencion cercana y de calidad.

**Objetivo de la empresa:** seguir siendo el comercio de referencia en Sunchales y la region, brindar productos y servicios de ciclismo con atencion personalizada y ordenar los procesos internos para trabajar con agilidad y numeros claros.

---

## 4. Organigrama y roles

Estructura relevada (nivel, area, funciones y dotacion). Esta es la base de los perfiles del sistema (ver `04-sistema-diseno-y-roles.md`).

### 4.1 Gerencia General (1 persona - Dueno / Gerente General)

Nivel de direccion estrategica. Define politicas comerciales, metas de facturacion, adquisicion de grandes volumenes de stock/equipamiento y asignacion de recursos. Supervisa el rumbo y evalua la rentabilidad general.

### 4.2 Coordinacion General (1 persona - el mismo dueno)

Nexo operativo entre direccion y departamentos ejecutores. Supervisa el funcionamiento diario, coordina la comunicacion ventas-taller, gestiona personal y resuelve contingencias para cumplir los flujos y el estandar de atencion personalizada.

### 4.3 Departamento de Venta y Administracion (1 persona - Jefe de Ventas y Administracion)

Planifica, supervisa y estructura la gestion comercial y contable: metas de venta, negociacion con proveedores de bicicletas/repuestos, auditoria de inventario general y supervision del flujo de caja. Coordina administracion y salon.

### 4.4 Area de Administracion y Facturacion (1 persona - Administrativo / Cajero)

Gestion financiera diaria y registracion contable: cobro por caja en distintos medios de pago, emision de facturas/comprobantes, registro de egresos, carga de facturas de compra y liquidacion administrativa.

### 4.5 Area de Ventas y Atencion al Cliente (1 persona - Vendedor / Asesor Comercial)

Contacto directo con el consumidor final: asesoramiento en bicicletas/componentes/accesorios, busqueda de productos en exhibicion/deposito, presupuestos comerciales y recepcion inicial de bicicletas para servicio tecnico.

### 4.6 Area de Control de Stock (sin puesto exclusivo; 1 a 3 personas involucradas)

Exactitud y disponibilidad del inventario: abastecimiento continuo minimizando costos de almacenamiento y evitando perdidas por obsolescencia, dano o desvios. Garantiza que el stock nunca sufra desabastecimiento, con conteos e informes delegados al area de reposicion. **No existe encargado exclusivo de stock**: lo supervisa el dueno junto con ventas y taller.

### 4.7 Area de Gestion de Pedidos

Abastecimiento oportuno de repuestos, materias primas y productos terminados: negociacion de precio, calidad y tiempos de entrega con proveedores y relacion estrategica. Intervienen el dueno y personal administrativo.

### 4.8 Departamento de Taller y Servicio Tecnico (1 persona - Jefe de Taller / Encargado Tecnico)

Planificacion, distribucion y control del trabajo tecnico: recibe ordenes de trabajo, asigna prioridades y tareas a mecanicos, verifica stock interno de repuestos y realiza control de calidad final antes de la entrega.

### 4.9 Area de Mecanico General y Reparaciones (2 personas)

Diagnostico y ejecucion de servicios tecnicos complejos: purgado y service de frenos hidraulicos, calibracion fina de transmisiones, centrado de ruedas, cambio de componentes y puestas a punto integrales. Conformada por el mecanico y el jefe de taller (que tambien trabaja en mecanica y supervisa).

### 4.10 Area de Mantenimiento y Ensamblado (1 persona - Auxiliar Tecnico / Armador, el mismo mecanico)

Tareas de rutina y acondicionamiento: desembalaje, armado, ajuste y ensamblado de bicicletas 0 km para exhibicion/entrega, reparaciones simples (parches de camaras, lubricacion general y mantenimiento preventivo basico).

### 4.11 Perfiles de usuario del sistema (sintesis operativa)

| Perfil del sistema | Usuario demo | Iniciales | Responsabilidad principal |
|---|---|---|---|
| Mecanico / Taller | Juan Perez | JP | Ingresos, diagnostico, presupuestos, reparaciones, estados de OT |
| Vendedor / Cajero | Lucia Gomez (`lgomez`) | LG | Ventas, caja diaria, reservas, devoluciones, entregas, clientes |
| Compras y Stock | Martin Ruiz | MR | Catalogo, alertas de stock, proveedores, ordenes de compra, recepciones |
| Dueno / Administrador | Administrador | AD | Reportes directivos/financieros, ajustes de inventario, acceso total a los 3 modulos operativos |

---

## 5. Politicas de la empresa (reglas de negocio obligatorias)

> **Importante para implementacion:** estos valores y validaciones deben estar codificados en el sistema (no son solo documentales). Ver reglas detalladas en `06-modelo-datos-y-reglas-negocio.md`.

### 5.1 Politicas comerciales

| Regla | Valor / detalle |
|---|---|
| Facturacion en efectivo | Ventas en efectivo **> $100.000**: Factura B/C obligatoria (datos del cliente). Montos menores: puede ser ticket. |
| Descuentos maximos | **Sin descuentos > 10% sin autorizacion del dueno.** Descuento habitual en efectivo: 5% (ej. prototipo: subtotal $651.000 - 5% = $32.550). |
| Recargo en cuotas | Ventas en cuotas con tarjeta: **recargo del 15%** (segun cantidad de cuotas puede variar). |
| Reservas / senas | **Sena minima del 30%** del valor total (obligatoria para reservar bicicletas/repuestos). La sena congela el precio y descuenta la unidad del stock libre. |
| Cambios / devoluciones | Solo **dentro de los 7 dias corridos**, con producto en empaque original y ticket de compra. Se emite nota de credito o cambio segun resolucion. |
| Garantias (Ley 24.240) | Bicicletas nuevas: **6 meses** de garantia de fabrica. Repuestos: **30 dias**. Mano de obra de taller: **30 dias**. |
| Cuenta corriente | **Solo clientes corporativos o casos aislados autorizados por el dueno.** No se otorga a particulares. |

### 5.2 Politicas de taller

- Todo ingreso debe registrarse con: datos del cliente, datos de la bicicleta (marca, modelo, color, numero de cuadro si es visible) y motivo de ingreso.
- El presupuesto debe ser **aprobado por el cliente antes de iniciar** cualquier reparacion.
- Si surge un problema adicional durante la reparacion, **frenar, contactar al cliente y obtener aprobacion del nuevo presupuesto** antes de continuar. Toda modificacion exige justificacion (ver `HU1.2`).
- Plazo estandar de reparacion: **48 a 72 horas habiles**, salvo falta de repuestos.
- Si la bicicleta no se retira en los **90 dias corridos** posteriores al aviso de "lista", la empresa se desvincula de todo compromiso sobre el rodado (CCyC Art. 1340).
- Garantia de mano de obra de reparaciones: **30 dias**; los repuestos instalados mantienen la garantia del fabricante.
- Pago de la reparacion **al retirar** la bicicleta (efectivo, transferencia o tarjeta). No se acepta cuenta corriente salvo casos especiales autorizados.

### 5.3 Politicas administrativas y fiscales

- Condicion fiscal: **Monotributista** ante ARCA/AFIP.
- La facturacion se emite **en el momento de la venta**; no se emiten facturas diferidas salvo a clientes corporativos.
- El **cierre de caja es diario**, conciliando efectivo, tarjetas y transferencias contra comprobantes.
- Todo ingreso/egreso debe estar respaldado por comprobante (factura, recibo o nota interna).
- El sistema debe **reemplazar**: fichas de taller en papel, control visual de stock y planilla Excel aislada de caja.

### 5.4 Politicas de atencion al cliente

| Canal / situacion | Plazo maximo |
|---|---|
| Saludo y atencion al ingresar al local | 5 minutos |
| Respuesta a consultas por WhatsApp/redes sociales | 4 horas habiles |
| Respuesta a reclamos registrados por escrito | 48 horas |

---

## 6. Marco legal y normativo de respaldo

| Norma | Fundamento / uso en el negocio |
|---|---|
| **Ley 24.240 de Defensa del Consumidor (Art. 11)** | Garantia legal: 6 meses para bicicletas nuevas (bienes no consumibles) y 30 dias para reparaciones/repuestos prestados en el taller. |
| **Regimen de Facturacion y Comprobantes (ARCA/AFIP)** | Emision obligatoria de Factura B/C nominada en operaciones en efectivo > $100.000 a consumidor final; encuadre de Monotributo. |
| **Codigo Civil y Comercial (Art. 1340 y ss. - Deposito)** | Apercibimiento y deslinde de responsabilidad sobre bicicletas no retiradas pasados los 90 dias corridos tras el aviso de "finalizado". |

---

## 7. Glosario de terminos del negocio

| Termino | Definicion |
|---|---|
| Ajuste biometrico basico | Adaptacion de altura del asiento, posicion del manubrio y calas para optimizar la postura y prevenir lesiones. |
| Armado de cero | Desembalaje, ensamblado, centrado y calibracion de una bicicleta nueva antes de su entrega. |
| Numero de cuadro | Identificador alfanumerico grabado en el chasis; registro de propiedad y de taller. |
| Consignacion | El cliente deja su bicicleta usada para que la tienda la exhiba y venda a cambio de una comision. |
| Centrado de ruedas | Ajuste de la tension de los rayos para corregir deformaciones de la llanta. |
| OT (Orden de Trabajo) | Documento digital que identifica una reparacion: cliente, rodado, motivo, diagnostico, presupuesto, tareas, repuestos y estado. |
| OC (Orden de Compra) | Pedido formal a un proveedor con articulos y cantidades solicitadas, fecha estimada y estado. |
| Stock libre | Existencia disponible menos unidades reservadas con sena. |
| Nota de credito | Comprobante por devolucion/reintegro que impacta caja (y stock si el producto reingresa). |
| Arqueo | Conciliacion de caja: montos declarados por el cajero vs. registrados por el sistema, por medio de pago. |

---

## 8. Herramientas y registros actuales (AS-IS)

- Planilla **Excel** de ingresos y movimientos de caja diaria (repaciones, ventas de repuestos, medios de pago: efectivo, transferencia, debito, credito, egresos) **sin descuento automatico de stock ni intencion de factura automatica**.
- Sistema de **facturacion fiscal ARCA/AFIP**.
- **Fichas de papel** pegadas a cada bicicleta en el taller (apellido/telefono/motivo) sujetas a perdida/deterioro.
- **Remitos impresos** para compras; control de recepcion solo visual contra remito/factura en papel.
- **WhatsApp** para consultas, confirmacion de pedidos y aviso de bicicletas listas (manual).

**Evidencia de relevamiento directo:** imagen de la planilla digital de registro diario de taller y caja, que muestra la gestion semimanual y la falta de integracion con stock/facturacion.

---

## 9. Cuestionario de relevamiento (51 preguntas - sintesis de respuestas)

Entrevistado: **Dueno / Gerente General y Coordinador General** - Noviembre 2026. Prioridad alta marcada con `[ALTA]` en el original (`*` = obligatoria).

### Grupo 1 - Conociendo el negocio (P1-P10)

| Nro | Pregunta (resumen) | Respuesta clave |
|---|---|---|
| 1 `[ALTA]` | Origen y antiguedad | Origenes en la decada de 1960 (familia Villata); 2019 cambio de firma/propietarios conservando el nombre "La Veloz". |
| 2 `[ALTA]` | Evolucion del negocio | Crecimiento gradual; incendio 1985 (destruccion total) y tormenta 2021 (derrumbe de techo); atencion a 40-50 km. |
| 3 `[ALTA]` | Actividad principal e importancia de ventas/taller/repuestos | Comercializacion de bicis/repuestos/accesorios + taller; son las dos patas fundamentales que se retroalimentan. |
| 4 | Productos y servicios actuales | Salon: bicis nuevas/seminuevas, repuestos criticos, accesorios, indumentaria. Taller: desde mantenimiento basico y armado 0 km hasta mecanica especializada, restauraciones, personalizacion y ajuste biometrico basico. |
| 5 | Tipos de clientes y necesidades | Consumidor final presencial: uso diario/trabajo, familias/ninos, ciclistas amateur y de alto nivel (componentes especificos y ajustes finos). |
| 6 | Diferenciacion vs. otros comercios | (Sin respuesta registrada en la plantilla relevada.) |
| 7 | Fortalezas del negocio | (Sin respuesta registrada.) |
| 8 | Objetivos actuales | Ser el comercio de referencia, mantener atencion personalizada y ordenar procesos internos para agilidad y numeros claros. |
| 9 | Mejoras deseadas proximos anios | (Sin respuesta registrada.) |
| 10 | Descripcion de un dia normal | (Sin respuesta registrada.) |

### Grupo 2 - Ventas y atencion al cliente (P11-P22)

| Nro | Pregunta (resumen) | Respuesta clave |
|---|---|---|
| 11 `[ALTA]` | Paso a paso venta de bicicleta | Saludos y asesora segun uso/talle con ajuste basico; acuerdo de pago (efectivo/transferencia/tarjeta con recargo); comprobante en caja; entrega con 6 meses de garantia de fabrica. Reserva con sena minima 30%. |
| 12 `[ALTA]` | Paso a paso venta de repuesto/accesorio | Directa en mostrador: busca en exhibicion/deposito, informa precio, cobra por caja y entrega ticket/factura. |
| 13 | Como se asesora al cliente | (Sin respuesta registrada.) |
| 14 `[ALTA]` | Consulta de precio y disponibilidad | Disponibilidad real verificando fisicamente estanteria/deposito: **no hay inventario digital en tiempo real**. |
| 15 `[ALTA]` | Como se registra una venta | Cobro en caja y anotacion manual en **planilla Excel** de ingresos, sin descuento automatico del stock. |
| 16 `[ALTA]` | Ventas por redes/WhatsApp/MercadoLibre | Sin tienda online ni e-commerce; casi 100% presencial. Consultas por WhatsApp/redes con respuesta <= 4 h habiles y cierre en local hacia la planilla de caja. |
| 17 | Informacion a registrar en una venta | (Sin respuesta registrada; ver prototipos: cliente, articulos/cantidades, pago, comprobante.) |
| 18 `[ALTA]` | Facturacion e informacion registrada | **Monotributista.** Facturacion en el momento: efectivo > $100.000 Factura B/C, montos menores ticket. Cierre diario conciliando medios contra comprobantes. |
| 19 | Producto no disponible | (Sin respuesta registrada.) |
| 20 | Cambios, devoluciones y reclamos | Cambios dentro de 7 dias corridos con empaque original y ticket; reclamos por escrito con respuesta en 48 h. **Falta registro centralizado de devoluciones** (que volvio, motivo, impacto en stock/caja). |
| 21 `[ALTA]` | Dificultades/demoras en ventas | Excel de caja separado del stock y sin base centralizada de clientes: cuesta conocer disponibilidad exacta, recuperar historial de compras y medir ventas por periodo sin sumar planillas a mano. |
| 22 | Tareas de ventas manuales/repetitivas | (Sin respuesta registrada.) |

### Grupo 3 - Taller y reparaciones (P23-P34)

| Nro | Pregunta (resumen) | Respuesta clave |
|---|---|---|
| 23 `[ALTA]` | Paso a paso completo de reparacion | Recepcion por vendedor/jefe de taller con datos en papel; evaluacion del mecanico y presupuesto comunicada antes de tocar la bici; reparacion en 48-72 h habiles; control de calidad; aviso de lista; cobro al retirar (efectivo/transferencia/tarjeta). |
| 24 `[ALTA]` | Informacion registrada al ingresar una bicicleta | **Ficha de papel**: datos del cliente, caracteristicas del rodado (marca, modelo, color, nro. de cuadro si visible) y motivo/falla declarada. |
| 25 | Identificacion de cliente y bicicleta en taller | (Sin respuesta registrada; hoy via papel junto a la bici.) |
| 26 `[ALTA]` | Diagnostico y determinacion del trabajo | (Sin respuesta registrada en detalle; requiere evaluacion del mecanico.) |
| 27 `[ALTA]` | Calculo del presupuesto | Mecanico diagnostica repuestos a cambiar y estima mano de obra; monto informado **muchas veces en forma verbal**. |
| 28 | Como se informa trabajo y costo | (Sin respuesta registrada.) |
| 29 `[ALTA]` | Problema adicional detectado en reparacion | Politica: frenar y contactar al cliente para aprobar nuevo presupuesto. Al ser verbales, falta respaldo de lo cotizado/aceptado. |
| 30 `[ALTA]` | Control de pendientes/en proceso/terminadas | **Manejo visual** del jefe de taller (ubicacion fisica + papeles). Sin tablero/listado digital. |
| 31 | Aviso de bicicleta lista | (Sin respuesta registrada; hoy mensaje manual.) |
| 32 `[ALTA]` | Registro de entrega y pago | Cobro en caja al retirar (sin cuenta corriente para particulares salvo autorizacion del dueno) anotado en **Excel del dia**, sin ficha historica de la bicicleta. |
| 33 `[ALTA]` | Dificultades/demoras del taller | Papeles sueltos: perdida de historial, dificultad para identificar dueno/estado del rodado y malentendidos por presupuestos verbales. |
| 34 | Tareas manuales/repetitivas del taller | (Sin respuesta registrada.) |

### Grupo 4 - Stock, compras y proveedores (P35-P41)

| Nro | Pregunta (resumen) | Respuesta clave |
|---|---|---|
| 35 `[ALTA]` | Organizacion actual del stock | **Sin encargado exclusivo**: supervisa el dueno con ventas y taller, que comparten existencias para vender y reparar. |
| 36 | Registro de entrada/salida de mercaderia | (Sin respuesta registrada; hoy **sin registro digital**.) |
| 37 `[ALTA]` | Control de suficiencia de stock | **Control visual** recorriendo estanterias/deposito a ojo. |
| 38 | Deteccion de agotamiento y decision de compra | (Sin respuesta registrada; criterio visual/reactivo.) |
| 39 `[ALTA]` | Paso a paso de compra a proveedor | Deteccion visual de faltante -> negociacion de precios/plazos (dueno + administracion) -> pedido (web/WhatsApp) -> control contra factura/remito en papel -> acomodado en deposito **sin carga automatica en stock**. |
| 40 | Control pedido vs. recibido | (Sin respuesta registrada; hoy verificacion visual/manual.) |
| 41 `[ALTA]` | Dificultades en stock/compras/recepcion | Sin alertas de stock minimo ni descuento automatico al vender/usar en taller: se detecta tarde el quiebre de insumo clave; la recepcion en papel no actualiza existencias. |

### Grupo 5 - Administracion y sistemas (P42-P51)

| Nro | Pregunta (resumen) | Respuesta clave |
|---|---|---|
| 42 `[ALTA]` | Herramientas actuales de administracion | **Excel** de caja, **sistema de facturacion ARCA/AFIP**, **fichas de papel** de taller, **remitos impresos** de compras, **WhatsApp** para clientes. |
| 43 `[ALTA]` | Que va en digital y que en papel | (Sin respuesta registrada en detalle; Excel/facturacion fiscal en digital, resto en papel.) |
| 44 | Uso diario de registros e informacion mas consultada | (Sin respuesta registrada.) |
| 45 `[ALTA]` | Tareas administrativas manuales y tiempos | (Sin respuesta registrada.) |
| 46 `[ALTA]` | Errores/inconvenientes frecuentes en registros | Informacion dispersa: Excel de caja no conversa con inventario; clientes no centralizados; sin historial de devoluciones; papeles de taller extraviables/incompletos. |
| 47 `[ALTA]` | Informacion que se re-anota en otro lugar | (Sin respuesta registrada.) |
| 48 `[ALTA]` | Numeros clave / paneles deseados | Estadisticas comparativas mes/anio: cantidad de ventas por periodo, productos de mayor rotacion, facturacion salon vs. taller, ingresos/egresos y saldos pendientes de cobro. |
| 49 `[ALTA]` | Si pudiera mejorar una sola cosa... | **Unificar todo en un mismo lugar**: al ingresar una bici, usar un repuesto o cobrar una venta, todo registrado y descontado del stock en tiempo real, sin papeles ni planillas separadas. |
| 50 `[ALTA]` | Que se espera de este trabajo | Relevamiento fiel del dia a dia y **sistema ordenado, facil de usar**, con trazabilidad de taller, control real de stock y reportes claros para decisiones comerciales. |
| 51 | Condicion fiscal ARCA/AFIP | **Monotributista.** Factura B/C en efectivo > $100.000 y ticket en montos menores, en el momento de la operacion. |

---

## 10. Valoraciones academicas registradas en el documento fuente

- **Parcial N°1 y Parcial N°2:** videos y archivos de valoracion vinculados desde el espacio Confluence/Google Drive (`PP1_202609_V...loz.pdf`, `PP1_202608_V...(1).pdf`, `La Veloz ETAPA 2.mp4`). No aportan reglas de negocio adicionales al sistema.
- **Acceso Jira del proyecto:** se registra URL de Atlassian (proyecto de software) para seguimiento de tareas/historias.
- **Prototipos Figma:** link y PDF adjunto con las 32 capturas (`La_Veloz_Prototipos.pdf`). Pasos de navegacion: (1) en Login seleccionar rol; (2) navegar las funcionalidades del rol; (3) para otro rol, "Cerrar sesion" y elegir rol.

---

**Siguiente documento:** `02-procesos-asis-y-problematicas.md`
