# Plan de Alcance — Versión 1.0 (MVP) — Bicicletería "La Veloz"

Este documento define el **recorte funcional prioritario para la Versión 1.0** del sistema. Mientras que los archivos `01` a `07` en `/docs` describen la visión integral relevada para el negocio, **el agente de programación debe limitarse exclusivamente a lo especificado aquí** durante la primera etapa, manteniendo la arquitectura en 4 capas preparada para escalar hacia los módulos restantes en futuras versiones.

---

## 1. Filosofía de la Versión 1.0 y Escalabilidad
- **Foco de Valor:** Resolver los tres cuellos de botella críticos del negocio: trazabilidad del **Taller**, control real de **Stock** y control diario de **Caja y Reportes**.
- **Preparación para Escalar (v2.0+):** Las entidades de dominio y tablas deben diseñarse limpias y normalizadas para que, en futuras iteraciones, se puedan acoplar sin refactorizaciones destructivas los módulos diferidos (`RG3` Ventas complejas/Señas/Devoluciones, `RG4` Cuentas Corrientes e historial extendido, `RG5` Compras y Proveedores).

---

## 2. Matriz de Prioridades Funcionales (Qué entra y qué se difiere)

### Prioridad 0 — Soporte Base (Mínimo indispensable para operar)
*Necesario para dar identidad a las operaciones del taller y la caja sin sobreingeniería.*
- **Acceso y Roles (`RNF1`):** Selector rápido de usuario/rol demo (`Mecánico`, `Vendedor/Cajero`, `Stock`, `Administrador`) con control de vistas visibles por perfil.
- **Clientes y Rodados Mínimos (`HU4.1`, `HU4.2` simplificadas):** Alta, búsqueda y edición básica de Clientes (Nombre, Teléfono, DNI/CUIT) y asociación de sus Bicicletas (Marca, Modelo, Rodado, Color, N° de Serie/Observaciones). *Se difiere gestión de saldos/cuentas corrientes (`HU4.4`).*

### Prioridad 1 — Gestión de Stock e Inventario (`RG2`)
*Base para saber qué repuestos hay disponibles antes de presupuestar o reparar.*
- **Incluye:**
  - `HU2.1`: Alta y catálogo unificado de productos/repuestos (código, nombre, categoría, precio costo, precio venta, stock actual, stock mínimo).
  - `HU2.3`: Alertas visuales de stock bajo/crítico cuando `StockActual <= StockMinimo`.
  - `HU2.4`: Ajuste manual de inventario (permite cargar stock inicial y registrar entradas/salidas manuales con motivo, supliendo temporalmente al módulo de Compras).
- **Automático (`HU2.2`):** Descuento automático de stock al asignar repuestos a una Orden de Taller (o registrar una salida/venta rápida).

### Prioridad 2 — Gestión Integral de Taller y Reparaciones (`RG1`)
*Corazón operativo del sistema.*
- **Incluye:**
  - `HU1.1`: Registro de ingreso de bicicleta al taller (vinculada a Cliente y Rodado, descripción del problema, fecha estimada).
  - `HU1.2`: Emisión y aprobación de presupuesto (detalle de mano de obra + repuestos estimados, estado `Presupuestado` / `Aprobado` / `Rechazado`).
  - `HU1.3`: Asignación de repuestos reales (impacta en Stock) y máquina de estados de la orden (`Ingresada` -> `En Reparación` -> `Lista para Retirar` -> `Entregada`).
  - `HU1.4`: Entrega y liquidación del servicio (cálculo del total final, medio de pago y generación automática del ingreso en Caja).

### Prioridad 3 — Caja Diaria y Reportes Directivos (`RG6` y `RG7`)
*Visibilidad financiera real del negocio.*
- **Incluye:**
  - `HU6.1`: Apertura de caja diaria (monto inicial), registro automático de ingresos por cobros de taller (y ventas rápidas de mostrador básicas si se habilitan), registro manual de ingresos/egresos varios (ej. gastos menores, retiros) y cierre de caja con arqueo.
  - `HU6.6` y `HU6.7`: Reporte consolidado de Ingresos y Egresos por rango de fechas y medio de pago.
  - `HU6.2` y `HU6.3` (versión esencial): Resumen de rendimiento (Taller vs. Mostrador) y listado de productos con mayor rotación / stock crítico.

---

## 3. Módulos Diferidos para Versión 2.0 (NO implementar en v1.0)
Para mantener el código limpio, acotado y fácil de auditar durante el aprendizaje, quedan explícitamente fuera del alcance inicial:
- **Ventas avanzadas (`RG3`):** Señas y reservas (`HU3.2`), gestión de devoluciones/notas de crédito (`HU3.3`). *(Solo se contempla venta simple de mostrador o cobro directo de orden de taller si se requiere).*
- **Compras y Proveedores (`RG5`):** Gestión de proveedores (`HU5.1`), órdenes de compra (`HU5.2` a `HU5.4`). *(El ingreso de mercadería en v1.0 se resuelve mediante el ajuste manual de stock `HU2.4`).*
- **Finanzas avanzadas:** Cuentas corrientes de clientes (`HU4.4`) y reporte de deudas pendientes (`HU6.5`).

---

## 4. Orden Sugerido de Implementación (Sprints Cortos)
1. **Sprint 0:** Solución en 4 capas + PostgreSQL en Docker + Healthcheck.
2. **Sprint 1:** Entidades del MVP en `Domain` + `AppDbContext` + Primera migración en PostgreSQL + Datos Semilla (`Seed`).
3. **Sprint 2:** Layout MudBlazor + Selector de Roles Demo + CRUD de Clientes y Bicicletas (`HU4.1`, `HU4.2`).
4. **Sprint 3:** Catálogo de Productos, Alertas de Stock Mínimo y Ajuste Manual (`HU2.1`, `HU2.3`, `HU2.4`).
5. **Sprint 4:** Flujo completo de Taller (`HU1.1` a `HU1.4`) conectado con descuento de Stock.
6. **Sprint 5:** Caja Diaria (`HU6.1`) conectada a los cobros de Taller + Reportes básicos de Ingresos, Egresos y Rotación (`HU6.2`, `HU6.3`, `HU6.6`, `HU6.7`).