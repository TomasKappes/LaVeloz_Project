using System.ComponentModel.DataAnnotations;
using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Clientes;

public sealed class ClienteService : IClienteService
{
    private readonly IClienteRepository _clientes;

    public ClienteService(IClienteRepository clientes)
    {
        _clientes = clientes;
    }

    public async Task<List<ClienteDto>> BuscarAsync(
        string? filtro,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _clientes.BuscarAsync(filtro, cancellationToken);
        return clientes.Select(Mapear).ToList();
    }

    public async Task<PaginaDto<ClienteDto>> BuscarPaginaAsync(
        string? filtro,
        int pagina = 1,
        int tamanoPagina = 25,
        CancellationToken cancellationToken = default)
    {
        var paginaNormalizada = Math.Max(1, pagina);
        var tamanoNormalizado = Math.Clamp(tamanoPagina, 1, 100);
        var (items, total) = await _clientes.BuscarPaginaAsync(
            filtro,
            paginaNormalizada,
            tamanoNormalizado,
            cancellationToken);

        return new PaginaDto<ClienteDto>(
            items.Select(Mapear).ToList(),
            total,
            paginaNormalizada,
            tamanoNormalizado);
    }

    public async Task<ClienteDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(id, cancellationToken);
        return cliente is null ? null : Mapear(cliente);
    }

    public async Task<bool> DniDisponibleAsync(
        string dni,
        int? excluirId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizado = Normalizador.Dni(dni);
        if (normalizado is null)
        {
            return false;
        }

        return !await _clientes.ExisteDniAsync(normalizado, excluirId, cancellationToken);
    }

    public async Task<Result<int>> CrearAsync(
        GuardarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request) ?? ValidarFormatoEmail(request.Email);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        var dni = Normalizador.Dni(request.Dni);
        if (dni is not null && await _clientes.ExisteDniAsync(dni, null, cancellationToken))
        {
            return Result<int>.Fallo("Ya existe un cliente registrado con ese DNI.");
        }

        var cliente = new Cliente
        {
            Nombre = request.Nombre.Trim(),
            Dni = dni,
            Telefono = request.Telefono.Trim(),
            Email = LimpiarOpcional(request.Email),
            Domicilio = LimpiarOpcional(request.Domicilio),
            Localidad = LimpiarOpcional(request.Localidad)
        };

        try
        {
            var id = await _clientes.CrearAsync(cliente, cancellationToken);
            return Result<int>.Ok(id);
        }
        catch (ConflictoDatosException ex)
        {
            return Result<int>.Fallo(ex.Message);
        }
    }

    public async Task<Result> ActualizarAsync(
        int id,
        GuardarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request) ?? ValidarFormatoEmail(request.Email);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var dni = Normalizador.Dni(request.Dni);
        if (dni is not null && await _clientes.ExisteDniAsync(dni, id, cancellationToken))
        {
            return Result.Fallo("Ya existe otro cliente registrado con ese DNI.");
        }

        var cliente = new Cliente
        {
            Id = id,
            Nombre = request.Nombre.Trim(),
            Dni = dni,
            Telefono = request.Telefono.Trim(),
            Email = LimpiarOpcional(request.Email),
            Domicilio = LimpiarOpcional(request.Domicilio),
            Localidad = LimpiarOpcional(request.Localidad),
            Activo = true
        };

        try
        {
            var actualizado = await _clientes.ActualizarAsync(cliente, cancellationToken);
            return actualizado
                ? Result.Ok()
                : Result.Fallo("El cliente que intentas editar ya no existe.");
        }
        catch (ConflictoDatosException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    private static ClienteDto Mapear(Cliente cliente)
    {
        return new ClienteDto(
            cliente.Id,
            cliente.Nombre,
            cliente.Dni,
            cliente.Telefono,
            cliente.Email,
            cliente.Domicilio,
            cliente.Localidad,
            cliente.Activo,
            cliente.Rodados.Count);
    }

    private static string? ValidarFormatoEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        return new EmailAddressAttribute().IsValid(email.Trim())
            ? null
            : "El correo electronico no tiene un formato valido.";
    }

    private static string? LimpiarOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
