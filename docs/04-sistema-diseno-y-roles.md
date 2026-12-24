# 04 - Sistema de Diseno y Roles

> Design System extraido del prototipo Figma (`La_Veloz_Prototipos.pdf`, 32 pantallas) y matriz de navegacion/permisos por rol (RBAC).
> Los valores hexadecimales son **aproximaciones fieles** del export de Figma (muestreo visual); al implementarlos, validar contraste AA y unificarlos como tokens CSS/Tailwind.
> **Nota de implementacion (ADR-018):** la aplicacion usa tema teal `#0F766E` como color primario y reserva el acento naranja `#EA580C` para logo/avatar; el modo oscuro slate se rige por ADR-019.

---

## 1. Identidad y layout general

**Concepto:** sistema web de gestion operativa ("Sistema de gestion LV") con marca **LV / "La Veloz"**, orientado a uso en mostrador/taller por personal no tecnico.

**Layout principal (todas las pantallas autenticadas):**

```
+---------------+-------------------------------+
|  SIDEBAR      |  TOPBAR (breadcrumb + fecha)  |
|  (oscura)     +-------------------------------+
|  - Logo LV    |  Contenido: titulo pantalla   |
|  - Rol        |  Cards KPI                    |
|  - Menu rol   |  Paneles / Formularios        |
|  - Usuario    |  Tablas con filtros           |
|  - Logout     |  Acciones primarias           |
+---------------+-------------------------------+
```

- **Sidebar izquierda fija, oscura** (`#1F2937`-ish), ancho ~240-260px: logo `LV`, subtitulo "Sistema de gestion LV", etiqueta de rol (`ROL · MECANICO / TALLER`, etc.), menu vertical segun rol, bloque inferior con usuario (nombre, rol, avatar con iniciales `JP`/`LG`/`MR`/`AD`) y boton **"Cerrar sesion"**.
- **Topbar superior:** a la derecha muestra fecha (`Mie 11/11/2026`), iniciales de usuario y, segun pantalla, acciones rapidas/filtros globales (ej. "Abrir / ver caja", "Generar reportes").
- **Breadcrumb / contexto:** cada pantalla declara modulo y ruta (ej. `Taller / OT-0143 / Presupuesto`, `Ventas / Nueva venta`, `Stock / Catalogo / Nuevo producto`, `Informes / Ingresos`).
- **Contenido:** tarjetas KPI con borde suave, tablas densas con encabezado claro, formularios en 2 columnas en desktop, chips/badges de estado, banners informativos (`✓` exito, `i` informacion, `!` advertencia/error bloqueante).
- **Acciones primarias:** boton solido oscuro/naranja segun jerarquia (ej. "Confirmar ingreso y generar OT", "Confirmar cowbro y emitir comprobante", "Emitir orden de compra", "Confirmar recepcion", "Cerrar caja y generar planilla"). Secundarias: ghost/contorno ("Cancelar", "Limpiar filtros", "Limpiar formulario").

---

## 2. Paleta de colores (tokens)

| Token | Hex aprox. | Uso |
|---|---|---|
| `--lv-sidebar` | `#1F2937` | Fondo sidebar oscura, texto claro sobre ella. |
| `--lv-sidebar-text` | `#E5E7EB` | Items de menu inactivos. |
| `--lv-sidebar-active` | `#F97316` (o fondo blanco translucido) | Item activo / acento de marca. |
| `--lv-primary` | `#F97316` | Boton primario naranja, acentos, links de accion. |
| `--lv-primary-dark` | `#EA580C` | Hover del primario. |
| `--lv-surface` | `#FFFFFF` | Cards y paneles. |
| `--lv-bg` | `#F3F4F6` | Fondo general de la app. |
| `--lv-border` | `#E5E7EB` | Bordes de cards/tablas/inputs. |
| `--lv-text` | `#111827` | Texto principal. |
| `--lv-text-muted` | `#6B7280` | Etiquetas, subtitulos, placeholders. |
| `--lv-success-bg` / `--lv-success` | `#ECFDF5` / `#059669` | Badge "Finalizado/Recibido/Al dia", banner `✓`. |
| `--lv-warning-bg` / `--lv-warning` | `#FFFBEB` / `#D97706` | Badge "Por aprobar/En el limite", banner `i`/`!` suave. |
| `--lv-danger-bg` / `--lv-danger` | `#FEF2F2` / `#DC2626` | Badge "Critico/Adeuda", banner `!` bloqueante. |
| `--lv-info-bg` / `--lv-info` | `#EFF6FF` / `#2563EB` | Badge "En diagnostico/Parcial", banner `i`. |
| `--lv-neutral-badge` | `#F3F4F6` / `#374151` | Badge "Pendiente/Consumidor final". |

> El dinero se formatea en pesos argentinos: `$ 618.450` (punto de miles, sin decimales). Cantidades de stock como enteros.

---

## 3. Tipografia y espaciado base

- **Fuente:** sans-serif del sistema / Inter-equivalente (Figma export). Pesos: 400 cuerpo, 500-600 titulos y botones, 700 KPIs montos.
- **Escala:** H1 pantalla 20-24px; H2 seccion 15-16px semibold; KPI valor 20-22px bold; cuerpo 13-14px; labels de formulario 12-13px; microcopy/banners 12-13px.
- **Grilla:** padding de contenido 20-24px; gap entre cards 16px; radio de bordes 8-12px en cards/inputs/botones; sombra muy suave en cards.
- **Iconografia:** emojis/iconos de sistema inline en accesos rapidos (🛒 🚲 🔧 🧾 📦 🚚 📊 📈 💰 💵 📤 ⚠️ 🔁 🏷️ ↩️); en implementacion reemplazar por set de iconos consistente (Lucide/heroicons) manteniendo la semantica.

---

## 4. Componentes UI reutilizables

| Componente | Descripcion / variantes |
|---|---|
| `Sidebar` | Logo, rol, menu por rol, usuario + logout; item activo resaltado. |
| `Topbar` | Breadcrumb de modulo, fecha, iniciales, acciones globales por pantalla. |
| `KpiCard` | Titulo uppercase chico, valor grande, subtitulo/contexto (ej. "2 ingresaron hoy", "Desde 08:30 $50.000"). 3-4 por fila. |
| `QuickAccessCard` | Tarjeta clickeable con icono+ titulo + descripcion (ej. "Nuevo ingreso", "Registrar seña"). Navega a la HU correspondiente. |
| `DataTable` | Encabezado uppercase, zebra suave, acciones por fila a la derecha ("Ver OT", "Cobrar saldo", "Ver detalle/Recibir"). |
| `Badge` (estado) | Pill con fondo tintado y texto semantico (ver paleta). Estados: En diagnostico, Por aprobar/Esperando aprobacion, En reparacion, Finalizado, Entregado y Liquidada, Critico, Bajo minimo, En el limite, Adeuda, A favor, Al dia, Pendiente, Parcial, Recibido/Completada, Abierta. |
| `FilterBar` | Input de busqueda con icono 🔍/⌕ + selects (Estado, Categoria, Medio, Tipo, Periodo) + botones "Buscar" y "Limpiar filtros". |
| `FormField` | Label + `*` si obligatorio, input/select/textarea, helper de validacion. Buscadores con boton lupa ("Buscar cliente", "Buscar producto", "Buscar OT", "Buscar OC"). |
| `Banner` | `✓` verde exito/validacion; `i` azul informativo (reglas auto); `!` ambar/rojo advertencia o bloqueo (ej. sin justificacion no guarda; cuenta corriente solo corporativos). |
| `ProgressSteps` | Flujo OT en 6 pasos: 1 Ingreso 2 Diagnostico 3 Presupuesto 4 Reparacion 5 Finalizado 6 Entregado, con ✅ paso completo y numero en curso. |
| `SummaryBox` | Panel derecho/lateral con calculos: totales, saldo restante, control de reserva, resumen OC, arqueo registrado vs declarado vs diferencia. |
| `Modal / Panel lateral` | (Uso inferido) Detalle de venta/OT/producto y confirmaciones de cobro/anulacion. |
| `Button` | Primario (solido), secundario (contorno), peligro/ghost para quitar items ("Quitar"). Estados disabled reales cuando faltan validaciones (ej. "Confirmar ajuste" sin justificacion). |

---

## 5. Roles, usuarios de demostracion y accesos

### 5.1 Usuarios demo (Login Pag. 1)

| Rol (etiqueta sidebar) | Nombre | Usuario | Iniciales | Acceso directo demo (Pag. 1) |
|---|---|---|---|---|
| MECANICO / TALLER | Juan Perez | (JP) | JP | "Ingresar como Mecanico / Taller" |
| VENDEDOR / CAJERO | Lucia Gomez | `lgomez` | LG | "Ingresar como Vendedor / Cajero" |
| COMPRAS Y STOCK | Martin Ruiz | (MR) | MR | "Ingresar como Compras y Stock" |
| DUENO / ADMINISTRADOR | Administrador | (AD) | AD | "Ingresar como Dueno / Administrador" |

Login (Pag. 1): campos Usuario (`lgomez` precargado en prototipo) y Contrasena (oculta), boton **"Ingresar al sistema"**, link "¿Olvidaste tu contrasena?" y bloque **"ACCESOS DE DEMOSTRACION POR ROL"** con los 4 botones anteriores. Nota `RNF1`: "Solo usuarios autorizados acceden al sistema." El sistema muestra el menu segun el rol.

### 5.2 Matriz de navegacion y permisos (RBAC)

`✔` = visible/accesible. `—` = no visible. El **Dueno/Administrador** tiene acceso total gerencial + acceso a los 3 modulos operativos (seccion sidebar "ACCESO TOTAL": Modulo Taller / Ventas y Caja / Compras y Stock).

| Modulo / pantalla | Mecanico (JP) | Vendedor (LG) | Compras (MR) | Dueno (AD) |
|---|---|---|---|---|
| Login (Pag. 1) | ✔ | ✔ | ✔ | ✔ |
| Panel inicio del rol (Pag. 2-5) | ✔ (su dashboard) | ✔ | ✔ | ✔ |
| Ingreso de rodado / nueva OT (Pag. 6, HU1.1) | ✔ | — | — | ✔ (via Modulo Taller) |
| Presupuestos (Pag. 7, HU1.2) | ✔ | — | — | ✔ |
| Ordenes en curso / seguimiento OT (Pag. 8, HU1.3) | ✔ | — | — | ✔ |
| Bicicletas por cliente (Pag. 9, HU4.2) | ✔ | ✔ (consulta) | — | ✔ |
| Stock movimientos tiempo real (Pag. 10, HU2.2) | ✔ (consulta) | ✔ (consulta) | ✔ | ✔ |
| Caja diaria (Pag. 11, HU6.1) | — | ✔ | — | ✔ (via Modulo Ventas y Caja) |
| Nueva venta (Pag. 12, HU3.1) | — | ✔ | — | ✔ |
| Senas y reservas (Pag. 13, HU3.2) | — | ✔ | — | ✔ |
| Devoluciones (Pag. 14, HU3.3) | — | ✔ | ✔ (impacto stock solo lectura) | ✔ |
| Entregas de taller (Pag. 15, HU1.4) | — | ✔ | — | ✔ |
| Clientes: alta (Pag. 16, HU4.1) | ✔ (recepcion) | ✔ | — | ✔ |
| Historial de cliente (Pag. 17, HU4.3) | ✔ | ✔ | — | ✔ |
| Cuentas corrientes (Pag. 18, HU4.4) | — | ✔ | — | ✔ |
| Catalogo / nuevo producto (Pag. 19, HU2.1) | — | — | ✔ | ✔ |
| Stock minimo / reposicion (Pag. 20, HU2.3) | — | — | ✔ | ✔ |
| Proveedores (Pag. 21, HU5.1) | — | — | ✔ | ✔ |
| Nueva orden de compra (Pag. 22, HU5.2) | — | — | ✔ | ✔ |
| Recepcion de mercaderia (Pag. 23, HU5.3) | — | — | ✔ | ✔ |
| Seguimiento pedidos (Pag. 24, HU5.4) | — | — | ✔ | ✔ |
| Reportes por sector (Pag. 25, HU6.2) | — | — | — | ✔ |
| Rotacion productos (Pag. 26, HU6.3) | — | — | ✔ (consulta) | ✔ |
| Evolucion de ventas (Pag. 27, HU6.4) | — | — | — | ✔ |
| Historial de comprobantes (Pag. 28, HU3.4) | — | ✔ | — | ✔ |
| Ajustes de inventario (Pag. 29, HU2.4) | — | — | — | ✔ (Administrador) |
| Reporte de deudas (Pag. 30, HU6.5) | — | ✔ (consulta/cobro) | — | ✔ |
| Reporte de ingresos (Pag. 31, HU6.6) | — | — | — | ✔ |
| Reporte de egresos (Pag. 32, HU6.7) | — | — | — | ✔ |

> Las celdas "consulta" derivan de que el prototipo muestra esas pantallas bajo el sidebar de otro rol (ej. Pag. 10 bajo JP; Pag. 9 bajo JP). Al implementar, preferir minimo privilegio: habilita **consulta** cruzada solo donde el prototipo lo muestra; acciones de escritura quedan en el rol dueño de la HU.

### 5.3 Arbol de menu exacto por rol (segun sidebar Figma)

**Mecanico / Taller (JP):** Inicio | Ingreso de rodado | Presupuestos | Ordenes en curso | Bicicletas por cliente | Stock de repuestos.

**Vendedor / Cajero (LG):** Inicio | Caja diaria | Nueva venta | Senas y reservas | Devoluciones | Entregas de taller | Clientes | Historial de cliente | Cuentas corrientes.

**Compras y Stock (MR):** Inicio | Catalogo de productos | Stock minimo y alertas | Proveedores | Ordenes de compra | Recepcion de mercaderia | Seguimiento de pedidos.

**Dueno / Administrador (AD):** Inicio | Reportes por sector | Rotacion de productos | Evolucion de ventas | Historial de ventas | Ajustes de inventario | Reporte de deudas | Reporte de ingresos | Reporte de egresos | *(separador)* ACCESO TOTAL: Modulo Taller | Modulo Ventas y Caja | Modulo Compras y Stock.

### 5.4 Reglas RBAC para implementar

1. Sin sesion -> solo Login. Toda ruta autenticada valida sesion y rol.
2. El menu lateral se construye **solo** con items del rol (AD ve los suyos + acceso total operativo).
3. Guard de ruta por modulo: un Mecanico no puede abrir `/caja` ni `/compras` aunque conozca la URL (403/back to dashboard).
4. Acciones sensibles solo en rol dueño: **Ajustes de inventario (HU2.4)** y **Reportes directivos (HU6.2-HU6.7, salvo consulta de deudas de LG)** quedan restringidas a AD; descuentos >10% en venta requieren autorizacion del dueno (flujo de aprobacion o flag de gerente).
5. "Cerrar sesion" invalida sesion y vuelve a Pag. 1 desde cualquier rol.

---

**Siguiente documento:** `05-especificacion-pantallas-ui.md`
