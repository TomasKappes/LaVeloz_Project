namespace LaVeloz.Application.Exportacion;

public sealed record ArchivoExportacionDto(
    string NombreArchivo,
    string ContentType,
    byte[] Contenido);
