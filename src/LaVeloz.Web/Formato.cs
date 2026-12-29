using System.Globalization;
using LaVeloz.Application.Stock;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Web;

public static class Formato
{
    private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

    public static string Moneda(decimal valor)
    {
        return valor.ToString("C0", EsAr);
    }

    public static string FechaHora(DateTime fechaUtc)
    {
        return FechaNegocio.Formatear(fechaUtc, "dd/MM/yyyy HH:mm");
    }

    public static string Fecha(DateTime fechaUtc)
    {
        return FechaNegocio.Formatear(fechaUtc, "dd/MM/yyyy");
    }

    public static string Hora(DateTime fechaUtc)
    {
        return FechaNegocio.Formatear(fechaUtc, "HH:mm");
    }

    public static string FechaCorta(DateOnly fecha)
    {
        return fecha.ToString("dd/MM/yyyy", EsAr);
    }

    public static string ParametroFecha(DateOnly fecha)
    {
        return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    // CSS siempre usa punto decimal, sin importar la cultura es-AR de la app.
    public static string PorcentajeCss(decimal valor)
    {
        return valor.ToString("0.##", CultureInfo.InvariantCulture) + "%";
    }

    public static string Disponibilidad(DisponibilidadProducto disponibilidad)
    {
        return disponibilidad switch
        {
            DisponibilidadProducto.Venta => "Venta",
            DisponibilidadProducto.Taller => "Taller",
            DisponibilidadProducto.VentaYTaller => "Venta y taller",
            _ => disponibilidad.ToString()
        };
    }

    public static string NivelStockTexto(NivelStock nivel)
    {
        return nivel switch
        {
            NivelStock.Agotado => "Agotado",
            NivelStock.Critico => "Crítico",
            NivelStock.EnElLimite => "En el límite",
            _ => "Disponible"
        };
    }

    public static string MotivoAjusteTexto(MotivoAjuste? motivo)
    {
        return motivo switch
        {
            MotivoAjuste.Rotura => "Rotura",
            MotivoAjuste.Perdida => "Perdida",
            MotivoAjuste.Balance => "Balance",
            _ => "—"
        };
    }

    public static string TipoMovimiento(TipoMovimientoStock tipo)
    {
        return tipo switch
        {
            TipoMovimientoStock.Ajuste => "Ajuste",
            TipoMovimientoStock.SalidaOt => "Salida OT",
            TipoMovimientoStock.Venta => "Venta",
            TipoMovimientoStock.Reversa => "Reversa",
            _ => tipo.ToString()
        };
    }

    public static string EstadoOt(EstadoOrdenTrabajo estado)
    {
        return estado switch
        {
            EstadoOrdenTrabajo.EnDiagnostico => "En diagnóstico",
            EstadoOrdenTrabajo.PorAprobar => "Por aprobar",
            EstadoOrdenTrabajo.EnReparacion => "En reparación",
            EstadoOrdenTrabajo.Finalizado => "Finalizado",
            EstadoOrdenTrabajo.Entregado => "Entregado y liquidado",
            _ => estado.ToString()
        };
    }

    public static string ClaseBadgeEstadoOt(EstadoOrdenTrabajo estado)
    {
        return estado switch
        {
            EstadoOrdenTrabajo.EnDiagnostico => "lv-badge-info",
            EstadoOrdenTrabajo.PorAprobar => "lv-badge-warning",
            EstadoOrdenTrabajo.EnReparacion => "lv-badge-warning",
            EstadoOrdenTrabajo.Finalizado => "lv-badge-success",
            _ => "lv-badge-neutral"
        };
    }

    public static string TipoItem(TipoItemPresupuesto tipo)
    {
        return tipo switch
        {
            TipoItemPresupuesto.Repuesto => "Repuesto",
            TipoItemPresupuesto.ManoObra => "Mano de obra",
            TipoItemPresupuesto.Adicional => "Adicional",
            _ => tipo.ToString()
        };
    }

    public static string EstadoPresupuestoTexto(EstadoPresupuesto estado)
    {
        return estado switch
        {
            EstadoPresupuesto.Pendiente => "Pendiente",
            EstadoPresupuesto.Aprobado => "Aprobado",
            EstadoPresupuesto.Rechazado => "Rechazado",
            _ => estado.ToString()
        };
    }

    public static string EstadoTareaTexto(EstadoTarea estado)
    {
        return estado switch
        {
            EstadoTarea.Pendiente => "Pendiente",
            EstadoTarea.EnCurso => "En curso",
            EstadoTarea.Hecha => "Hecha",
            _ => estado.ToString()
        };
    }

    public static string ClaseBadgeEstadoTarea(EstadoTarea estado)
    {
        return estado switch
        {
            EstadoTarea.Pendiente => "lv-badge-neutral",
            EstadoTarea.EnCurso => "lv-badge-warning",
            _ => "lv-badge-success"
        };
    }

    public static string MedioPagoTexto(MedioPago medioPago)
    {
        return medioPago switch
        {
            MedioPago.Efectivo => "Efectivo",
            MedioPago.Tarjeta => "Tarjeta",
            MedioPago.Transferencia => "Transferencia",
            _ => medioPago.ToString()
        };
    }

    public static string TipoMovimientoCajaTexto(TipoMovimientoCaja tipo)
    {
        return tipo switch
        {
            TipoMovimientoCaja.Ingreso => "Ingreso",
            TipoMovimientoCaja.Egreso => "Egreso",
            _ => tipo.ToString()
        };
    }

    public static string OrigenMovimientoCajaTexto(OrigenMovimientoCaja origen)
    {
        return origen switch
        {
            OrigenMovimientoCaja.CobroTaller => "Cobro de taller",
            OrigenMovimientoCaja.VentaMostrador => "Venta mostrador",
            OrigenMovimientoCaja.Gasto => "Gasto",
            OrigenMovimientoCaja.Retiro => "Retiro",
            OrigenMovimientoCaja.Otro => "Otro",
            _ => origen.ToString()
        };
    }

    public static string OrigenCostoTexto(OrigenCostoRepuesto origen)
    {
        return origen switch
        {
            OrigenCostoRepuesto.Mostrador => "Mostrador",
            OrigenCostoRepuesto.Taller => "Taller",
            _ => origen.ToString()
        };
    }

    public static string EstadoCajaTexto(EstadoCaja estado)
    {
        return estado switch
        {
            EstadoCaja.Abierta => "Abierta",
            EstadoCaja.Cerrada => "Cerrada",
            _ => estado.ToString()
        };
    }
}
