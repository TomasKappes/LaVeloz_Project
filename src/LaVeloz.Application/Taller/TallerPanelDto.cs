using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record TallerPanelDto(
    int EnDiagnostico,
    int PorAprobar,
    int EnReparacion,
    int Finalizado,
    List<OrdenTrabajoResumenDto> OrdenesActivas);
