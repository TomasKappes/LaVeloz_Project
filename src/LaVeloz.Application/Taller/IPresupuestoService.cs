using LaVeloz.Application.Common;

namespace LaVeloz.Application.Taller;

public interface IPresupuestoService
{
    Task<Result> GuardarAsync(
        int ordenId,
        GuardarPresupuestoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> EnviarAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<Result> AprobarAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<Result> RechazarAsync(int ordenId, CancellationToken cancellationToken = default);
}
