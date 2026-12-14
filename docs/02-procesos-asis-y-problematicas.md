# 02 - Procesos AS-IS, Problematicas y Objetivos

> Analisis de la situacion actual (AS-IS) de Bicicleteria "La Veloz" segun relevamiento (entrevistas, cuestionario y visita de campo).
> Cada proceso incluye su diagrama BPMN traducido a **Mermaid** para que un modelo de lenguaje/progracion de texto pueda interpretarlo sin imagenes.

---

## 1. Clasificacion general de procesos

### A. Procesos esenciales / operativos (vinculados a la mision: atencion al cliente)

1. Ingreso de bicicleta para reparacion.
2. Venta de repuestos.
3. Venta de bicicletas.

### B. Procesos de soporte / apoyo (suministran recursos e informacion)

4. Control de stock.
5. Armado y recepcion de pedidos a proveedores.

---

## 2. Proceso N°1 - Ingreso de bicicleta para reparacion (Servicio Tecnico)

| Campo | Detalle AS-IS |
|---|---|
| Disparador | El cliente se presenta en el local con su bicicleta solicitando mantenimiento o reparacion. |
| Entradas | Bicicleta del cliente, solicitud/motivo de la falla y datos de contacto (principalmente apellido y telefono). |
| Salidas | Bicicleta reparada y verificada, cobro concretado, comprobante emitido y entrega del vehiculo al cliente. |
| Participantes | Cliente, Personal de Atencion al Cliente / Ventas, Mecanico / Personal de Taller, Personal de Administracion y Caja. |

### Descripcion paso a paso

1. El cliente llega al area de atencion y solicita dejar la bicicleta para reparar.
2. Atencion comunica la situacion al mecanico, quien hace una evaluacion inicial (tareas necesarias y tiempo estimado).
3. Si el cliente pidio presupuesto previo, se evalua el costo y se comunica un valor estimado para su aprobacion; si autoriza (o decide dejarla directamente), la bicicleta pasa al area de mecanica.
4. Atencion registra **a mano en papel/anotador** los datos (apellido/telefono) y la ficha se coloca junto a la bicicleta para identificarla y vincularla con la reparacion.
5. El mecanico ejecuta los trabajos tecnicos correspondientes.
6. Al finalizar: en reparaciones sencillas (pinchadura) se acuerda horario aproximado de retiro; en el resto se envia **mensaje manual** informando precio final y disponibilidad.
7. Al presentarse el cliente, se le detallan los trabajos y verifica el estado de la bicicleta.
8. Conforme, pasa a administracion: paga (efectivo, transferencia, debito o credito) y se le emite factura/comprobante si lo requiere.
9. Con el pago registrado y la entrega, el proceso finaliza.

### Puntos de dolor

- **Registro manual de datos e identificacion:** papel pegado a la bicicleta con riesgo de perdida, traspaso o deterioro; dificulta seguimiento y contacto con el dueno.
- **Estimacion informada y presupuestos no centralizados:** dependencia de la evaluacion verbal del mecanico, sin catalogo unificado de tarifas/repuestos; inconsistencias de tiempos y demoras en comunicar el presupuesto final.
- **Notificacion manual y seguimiento del estado:** avisos manuales por mensaje/WhatsApp que consumen tiempo operativo; el cliente no conoce el avance en tiempo real.

### BPMN (Mermaid)

```mermaid
flowchart LR
    A([Cliente se presenta con bicicleta]) --> B[Atencion comunica al mecanico]
    B --> C[Evaluacion inicial: tareas y tiempo estimado]
    C --> D{Pide presupuesto previo?}
    D -- Si --> E[Evalua costo y comunica monto estimado]
    E --> F{Cliente aprueba?}
    F -- Si --> G[Traslada bici al taller<br/>Registra datos en papel junto a la bici]
    F -- No --> H([Fin / no se repara])
    D -- No / directo --> G
    G --> I[Mecanico ejecuta reparaciones]
    I --> J[Control y calidad final]
    J --> K{Aviso al cliente}
    K -- Simple: horario acordado --> L[Cliente retira y verifica]
    K -- Resto: mensaje manual precio + listo --> L
    L --> M[Administracion: cobro y comprobante]
    M --> N([Entrega de bicicleta - Fin])
```

**Resultado TO-BE asociado:** digitaliza la recepcion con Orden de Trabajo (OT) unica, presupuesto formal versionado con justificacion obligatoria ante cambios, asignacion de repuestos con descuento de stock, seguimiento por estados y notificacion automatica al finalizar. Ver **RG1** (`HU1.1`-`HU1.4`) en el documento 03.

---

## 3. Proceso N°2 - Venta de repuestos

| Campo | Detalle AS-IS |
|---|---|
| Disparador | Ingreso de un cliente solicitando un repuesto o accesorio. |
| Entradas | Solicitud del cliente y repuesto fisico seleccionado de deposito/estanteria. |
| Salidas | Entrega del repuesto y cobro realizado. |
| Participantes | Cliente, Personal de Ventas, Personal del Area de Mecanica. |

### Descripcion paso a paso

1. El cliente solicita el repuesto en atencion/ventas.
2. Si conoce exactamente el producto (tipo/modelo/medida), el vendedor verifica disponibilidad y lo retira para su confirmacion.
3. Si **no** conoce con precision que necesita, el vendedor pregunta sobre la bicicleta y el problema para identificar/sugerir el repuesto.
4. Si hay dudas o el vendedor no identifica el producto, **consulta al personal de mecanica** para determinar el repuesto correcto.
5. Identificado y aceptado el producto, se cobra y se entrega.
6. Se informa que, si no es el adecuado, puede volver con la bicicleta o fotografias para realizar el cambio.

### Puntos de dolor

- **Consulta verbal del repuesto:** depender de diagnosticos verbales o interrumpir al mecanico genera demoras y riesgo de vender la pieza equivocada.
- **Verificacion manual de stock:** buscar fisicamente en deposito sin sistema de inventario pierde tiempo en mostrador.
- **Procesos de devolucion:** el error de incompatibilidad posterior a la venta aumenta devoluciones y tramites administrativos.

### BPMN (Mermaid)

```mermaid
flowchart LR
    A([Cliente pide repuesto o accesorio]) --> B{Conoce el producto exacto?}
    B -- Si --> C[Vendedor verifica disponibilidad fisica]
    B -- No --> D[Vendedor pregunta: bicicleta y problema]
    D --> E{Identifica el repuesto?}
    E -- No --> F[Consulta al mecanico / taller]
    F --> C
    E -- Si --> C
    C --> G[Presenta producto al cliente]
    G --> H{Cobro en caja y entrega}
    H --> I([Fin])
    H -. Cambio posterior .-> J[Cliente vuelve con bici o fotos<br/>para determinar repuesto correcto]
```

**Resultado TO-BE asociado:** catalogo unificado con busqueda por codigo/nombre y stock en tiempo real, permitiendo validar compatibilidad sin interrumpir al mecanico; devoluciones formalizadas con motivo/fecha/impacto en stock y caja. Ver **RG2/RG3** (`HU2.1`, `HU2.2`, `HU3.1`, `HU3.3`).

---

## 4. Proceso N°3 - Venta de bicicletas

| Campo | Detalle AS-IS |
|---|---|
| Disparador | Ingreso de un cliente interesado en comprar una bicicleta. |
| Entradas | Preferencias y presupuesto del cliente; bicicletas en exhibicion. |
| Salidas | Bicicleta entregada, pago registrado y documentacion de venta. |
| Participantes | Cliente, Personal de Ventas, Personal de Administracion y Caja. |

### Descripcion paso a paso

1. El cliente comunica que tipo de producto busca.
2. Si tiene definidas caracteristicas (rodado, color, componentes, marca), el vendedor identifica opciones disponibles y se las presenta.
3. Si no tiene modelo definido, el vendedor pregunta necesidades, uso, caracteristicas del usuario y presupuesto, y recomienda alternativas.
4. El cliente selecciona la bicicleta y acepta las condiciones de compra.
5. Se registra la venta, se realiza el cobro y se entrega la unidad con tareas administrativas/comprobantes correspondientes (ajuste basico de asiento/manubrio y garantia de 6 meses).

### Puntos de dolor

- **Consulta manual de disponibilidad:** verificar bicicletas disponibles manualmente pierde tiempo y arriesga informacion desactualizada sobre el stock.
- **Asesoramiento dependiente del vendedor:** sin definicion previa del cliente, todo depende de preguntas y conocimientos del vendedor, con demoras y riesgo de recomendacion inadecuada.

### BPMN (Mermaid)

```mermaid
flowchart LR
    A([Cliente interesado en comprar bicicleta]) --> B{Define modelo con<br/>rodado/color/componentes?}
    B -- Si --> C[Identifica opciones disponibles]
    B -- No --> D[Pregunta uso, necesidades<br/>y presupuesto]
    D --> E[Recomienda alternativas]
    C --> F[Presenta opciones al cliente]
    E --> F
    F --> G{[Selecciona y acepta condiciones]}
    G --> H[Registra venta y cobro en caja<br/>comprobante + ajuste basico]
    H --> I([Entrega bicicleta - Fin])
```

**Resultado TO-BE asociado:** venta desde mostrador con catalogo/busqueda, control de senas y reservas (sena minima 30%), descuentos/recargos por politica, descuento automatico de stock y trazabilidad en caja. Ver **RG3** (`HU3.1`, `HU3.2`, `HU3.4`).

---

## 5. Proceso N°4 - Control de stock

| Campo | Detalle AS-IS |
|---|---|
| Disparador | Deteccion visual periodica en los sectores del local. |
| Entradas | Inspeccion fisica visual de gondolas y estanterias. |
| Salidas | Listado informal de faltantes para reposicion. |
| Participantes | Personal de Ventas / Atencion al Cliente, Personal de Taller / Mecanico, Gerencia General / Encargado de Compras. |

### Descripcion paso a paso

1. El personal recorre visualmente los sectores (asientos, camaras, cubiertas, rodamientos, bolilleros, tornillos, etc.).
2. Estima aproximadamente las cantidades disponibles **sin planilla, sistema ni registro escrito**.
3. Si advierte que un producto esta bajo, lo incorpora al proximo pedido a proveedores.

### Puntos de dolor

- **Inexistencia de registro sistematico y formal:** sin inventario digital ni planilla, no se conoce el stock real ni el punto de reposicion (stock minimo); riesgo de quiebres o sobrestock.
- **Dependencia total de la subjetividad humana:** estimaciones visuales y memoria del personal, imprecisas, propensas a descuentos y vulnerables ante rotacion/ausencia de empleados experimentados.
- **Invisibilidad de perdidas, extravios o faltantes:** sin control de entradas/salidas no se detectan diferencias entre unidades fisicas reales y comercializadas (perdidas, roturas, extravios de insumos pequenos).

### BPMN (Mermaid)

```mermaid
flowchart LR
    A([Inicio: recorrida visual periodica]) --> B[Observa gondolas y estanterias]
    B --> C[Estima cantidades disponibles a ojo<br/>sin registro escrito]
    C --> D{Detecta producto bajo?}
    D -- Si --> E[Lista informal de faltantes<br/>para el proximo pedido]
    D -- No --> F([Fin hasta proxima recorrida])
    E --> F
```

**Resultado TO-BE asociado:** catalogo unico con stock disponible en tiempo real, configuracion de stock minimo por articulo, informe de reposicion con advertencias visuales de criticidad y auditoria de movimientos con ajustes justificados. Ver **RG2** (`HU2.1`-`HU2.4`).

---

## 6. Proceso N°5 - Armado y recepcion de pedidos a proveedores

| Campo | Detalle AS-IS |
|---|---|
| Disparador | Deteccion de bajo stock o falta critica de insumos/repuestos. |
| Entradas | Pedido armado, catalogos/WhatsApp de proveedores, mercaderia fisica recibida. |
| Salidas | Stock fisico repuesto en el local y pago a proveedores. |
| Participantes | Encargado de Compras / Gerencia General, Personal de Administracion, Proveedores. |

### Descripcion paso a paso

1. Se identifica la necesidad de reposicion (visual, por transcurso de tiempo o por quiebre ya producido).
2. Se selecciona el proveedor segun disponibilidad, precios y tiempos de entrega.
3. Se arma el pedido detallando productos y cantidades. Hoy se usa la **web del proveedor** o **WhatsApp** segun el caso.
4. El proveedor confirma recepcion e informa fecha aproximada de entrega.
5. Al recibir mercaderia, el personal verifica visualmente productos/cantidades contra **remito y factura en papel**.
6. Se acomoda en deposito (**sin carga automatica en sistema de stock**) y se realiza el pago (transferencia, cheque o efectivo).

### Puntos de dolor

- **Generacion reactiva de pedidos por quiebre de stock:** al depender de la revision visual, los pedidos nacen ante la urgencia de un faltante, frenando reparaciones y generando ventas perdidas.
- **Descentralizacion y variabilidad en canales de pedido:** WhatsApp/web dispersos dificultan el historial unificado de ordenes de compra y el seguimiento preciso de entregas pactadas.
- **Control de recepcion manual y desconectado:** verificacion fisica contra remito/factura sin impacto automatico en un inventario digital; suma carga operativa e inconsistencias.

### BPMN (Mermaid)

```mermaid
flowchart LR
    A([Falta critica detectada visualmente<br/>o por transcurso de tiempo]) --> B[Selecciona proveedor segun<br/>disponibilidad, precio y plazo]
    B --> C[Arma pedido detallando productos<br/>y cantidades]
    C -->     D{Canal de pedido} --> E[Envia pedido al proveedor]
    D -- Web --> E
    D -- WhatsApp --> E
    E --> F[Proveedor confirma recepcion<br/>e informa entrega estimada]
    F --> G[Recepciona mercaderia<br/>Control visual contra remito/factura]
    G --> H{Acoincide con lo pedido?}
    H -- Si --> I[Acomoda en deposito<br/>sin actualizar stock digital]
    H -- No --> J[Reclama / ajusta con proveedor]
    J --> G
    I --> K[Pago al proveedor<br/>transferencia, cheque o efectivo]
    K --> L([Fin: stock fisico repuesto])
```

**Resultado TO-BE asociado:** ordenes de compra digitales con estado (Pendiente/Enviada, Parcial, Recibida/Completada), recepcion confirmada por item que suma automaticamente al stock, historial centralizado y seguimiento por proveedor/estado/fecha estimada. Ver **RG5** (`HU5.1`-`HU5.4`).

---

## 7. Problematicas diagnosticadas (9)

Durante el relevamiento se identificaron los siguientes puntos donde la falta de una herramienta informatica genera demoras, perdida de datos o inconvenientes en la gestion diaria:

| Nro | Problematica | Evidencia / sintoma principal |
|---|---|---|
| **P1** | Gestion manual de ingresos y reparaciones del taller | El ingreso se anota a mano en papel junto al rodado; facil perder historial, desvincular bici-dueño o desconocer el estado real de cada reparacion. |
| **P2** | Presupuestos informales (verbales) | Cuesta tener registro de lo cotizado y de si el cliente acepto un trabajo extra ante un imprevisto. |
| **P3** | Control de stock visual | Inventario revisado "a ojo" recorriendo estanterias; sin registro digital faltan insumos clave para taller/venta sin notarlo a tiempo. |
| **P4** | Imposibilidad de poder hacer compras con proveedores (ordenadas) | Sin alertas de stock minimo las compras dependen del ojo del personal y la recepcion se controla en papel sin impacto automatico en stock. |
| **P5** | Falta de integracion y control de ventas e inventario | La planilla Excel de caja no conversa con el inventario: perdida de trazabilidad de ventas/reparaciones y del stock en tiempo real. |
| **P6** | Falta de informacion estadistica para la toma de decisiones | Sin reportes historicos es dificil medir rentabilidad real por sector (ventas vs. taller) o conocer productos de mayor rotacion. |
| **P7** | Perdida y falta de centralizacion de datos de clientes | Datos personales/de contacto manuales y dispersos; dificulta recuperar informacion, identificar al dueno de una bici o consultar antecedentes. |
| **P8** | Falta de registro y seguimiento de devoluciones | Sin registro centralizado de articulo devuelto, motivo, fecha y resolucion: dificultad de seguimiento y de control de existencias. |
| **P9** | Falta de informacion historica sobre cantidad de ventas realizadas | Sin base centralizada no se conoce con precision la cantidad de ventas por periodo ni se pueden comparar dias/meses o detectar picos de actividad. |

---

## 8. Objetivos del sistema

### Objetivo general

> Brindar un sistema de informacion integral que unifique la gestion comercial y del taller de reparaciones de "La Veloz", centralizando los datos operativos y de clientes, automatizando el control de inventario y la actualizacion de caja en tiempo real, e incorporando reportes estadisticos para optimizar los flujos de trabajo y respaldar la toma de decisiones estrategicas del comercio.

### Objetivos especificos

**1. Gestion e integracion del taller de reparaciones**
- Digitalizar la recepcion e historial de rodados: asentar ordenes de trabajo digitales (datos del cliente, estado del rodado, diagnostico y servicios requeridos) para eliminar fichas de papel y evitar la perdida de trazabilidad.
- Formalizar presupuestos y trabajos adicionales: emitir presupuestos detallados (repuestos y mano de obra) para validacion previa del cliente, permitiendo registrar formalmente modificaciones, repuestos extra y nuevos costos surgidos durante la reparacion.

**2. Automatizacion y control del inventario (ventas y taller)**
- Centralizar y descontar stock en tiempo real: catalogo unificado de productos, bicicletas y repuestos que reduce automaticamente el inventario al concretar una venta directa o asignar repuestos a una orden de reparacion.
- Optimizar las compras y la recepcion de mercaderia: alertas automaticas de stock minimo para planificar pedidos sin recurrir al control visual, e impactar automaticamente la recepcion de insumos en el inventario digital.

**3. Integracion comercial, caja y gestion de devoluciones**
- Vincular el taller con el area de cobros: conectar el flujo del taller con la caja comercial para liquidar servicios y repuestos fluidamente, registrando detallen que se cobro y con que medio de pago.
- Sustituir la planilla Excel e integrar devoluciones: reemplazar el registro manual de ingresos por un flujo unificado en tiempo real, e incorporar un modulo de registro para gestionar devoluciones (motivo, fecha e impacto en stock/caja).

**4. Gestion centralizada de clientes y toma de decisiones**
- Consolidar la base de datos de clientes: fuente unica con datos personales, de contacto e historial de operaciones/mantenimientos de cada cliente y rodado, facilitando seguimiento postventa y atencion personalizada.
- Generar estadisticas e historial de ventas: reportes comparativos e historicos de volumen de ventas por periodos para analizar tendencias de demanda, productos de mayor rotacion y medir rentabilidad individual de cada sector (taller vs. ventas).

---

**Siguiente documento:** `03-requerimientos-e-historias-de-usuario.md`
