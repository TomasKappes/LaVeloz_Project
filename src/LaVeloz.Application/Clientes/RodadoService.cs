using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Clientes;

public sealed class RodadoService : IRodadoService
{
    private readonly IRodadoRepository _rodados;
    private readonly IClienteRepository _clientes;

    public RodadoService(IRodadoRepository rodados, IClienteRepository clientes)
    {
        _rodados = rodados;
        _clientes = clientes;
    }

    public async Task<List<RodadoDto>> ObtenerPorClienteAsync(
        int clienteId,
        CancellationToken cancellationToken = default)
    {
        var rodados = await _rodados.ObtenerPorClienteAsync(clienteId, cancellationToken);
        return rodados.Select(Mapear).ToList();
    }

    public async Task<RodadoDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default)
    {
        var rodado = await _rodados.ObtenerPorIdAsync(id, cancellationToken);
        return rodado is null ? null : Mapear(rodado);
    }

    public async Task<Result<int>> CrearAsync(
        int clienteId,
        GuardarRodadoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        var cliente = await _clientes.ObtenerPorIdAsync(clienteId, cancellationToken);
        if (cliente is null)
        {
            return Result<int>.Fallo("El cliente seleccionado no existe.");
        }

        var numeroCuadro = LimpiarOpcional(request.NumeroCuadro);
        if (numeroCuadro is not null &&
            await _rodados.ExisteNumeroCuadroAsync(clienteId, numeroCuadro, null, cancellationToken))
        {
            return Result<int>.Fallo("Este cliente ya tiene un rodado con ese numero de cuadro.");
        }

        var rodado = new Rodado
        {
            ClienteId = clienteId,
            Marca = request.Marca.Trim(),
            Modelo = request.Modelo.Trim(),
            Tipo = LimpiarOpcional(request.Tipo),
            Color = LimpiarOpcional(request.Color),
            NumeroCuadro = numeroCuadro,
            Observaciones = LimpiarOpcional(request.Observaciones)
        };

        try
        {
            var id = await _rodados.CrearAsync(rodado, cancellationToken);
            return Result<int>.Ok(id);
        }
        catch (ConflictoDatosException ex)
        {
            return Result<int>.Fallo(ex.Message);
        }
    }

    public async Task<Result> ActualizarAsync(
        int id,
        GuardarRodadoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var existente = await _rodados.ObtenerPorIdAsync(id, cancellationToken);
        if (existente is null)
        {
            return Result.Fallo("El rodado que intentas editar ya no existe.");
        }

        var numeroCuadro = LimpiarOpcional(request.NumeroCuadro);
        if (numeroCuadro is not null &&
            await _rodados.ExisteNumeroCuadroAsync(existente.ClienteId, numeroCuadro, id, cancellationToken))
        {
            return Result.Fallo("Este cliente ya tiene otro rodado con ese numero de cuadro.");
        }

        var rodado = new Rodado
        {
            Id = id,
            ClienteId = existente.ClienteId,
            Marca = request.Marca.Trim(),
            Modelo = request.Modelo.Trim(),
            Tipo = LimpiarOpcional(request.Tipo),
            Color = LimpiarOpcional(request.Color),
            NumeroCuadro = numeroCuadro,
            Observaciones = LimpiarOpcional(request.Observaciones)
        };

        try
        {
            var actualizado = await _rodados.ActualizarAsync(rodado, cancellationToken);
            return actualizado
                ? Result.Ok()
                : Result.Fallo("El rodado que intentas editar ya no existe.");
        }
        catch (ConflictoDatosException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    private static RodadoDto Mapear(Rodado rodado)
    {
        return new RodadoDto(
            rodado.Id,
            rodado.ClienteId,
            rodado.Marca,
            rodado.Modelo,
            rodado.Tipo,
            rodado.Color,
            rodado.NumeroCuadro,
            rodado.Observaciones);
    }

    private static string? LimpiarOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
