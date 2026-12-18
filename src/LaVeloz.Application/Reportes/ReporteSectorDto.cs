namespace LaVeloz.Application.Reportes;

public sealed record ReporteSectorDto(
    DateOnly Desde,
    DateOnly Hasta,
    decimal ManoObraTaller,
    decimal RepuestosTaller,
    decimal VentasMostrador,
    decimal Total,
    decimal PorcentajeManoObra,
    decimal PorcentajeRepuestos,
    decimal PorcentajeMostrador);
