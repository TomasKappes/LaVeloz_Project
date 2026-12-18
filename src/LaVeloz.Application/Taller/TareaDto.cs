using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record TareaDto(int Id, string Tarea, EstadoTarea Estado);
