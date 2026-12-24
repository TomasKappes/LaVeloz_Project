using LaVeloz.Application.Clientes;
using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class ClienteRepository : IClienteRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public ClienteRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Cliente>> BuscarAsync(
        string? filtro,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<Cliente> query = db.Clientes
            .AsNoTracking()
            .Include(cliente => cliente.Rodados);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLowerInvariant();
            query = query.Where(cliente =>
                cliente.Nombre.ToLower().Contains(texto) ||
                (cliente.Dni != null && cliente.Dni.ToLower().Contains(texto)) ||
                cliente.Telefono.ToLower().Contains(texto));
        }

        return await query
            .OrderBy(cliente => cliente.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Clientes
            .AsNoTracking()
            .Include(cliente => cliente.Rodados)
            .FirstOrDefaultAsync(cliente => cliente.Id == id, cancellationToken);
    }

    public async Task<bool> ExisteDniAsync(
        string dni,
        int? excluirId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var normalizado = dni.Trim();

        return await db.Clientes.AnyAsync(
            cliente => cliente.Dni == normalizado && (excluirId == null || cliente.Id != excluirId),
            cancellationToken);
    }

    public async Task<int> CrearAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        db.Clientes.Add(cliente);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Ya existe un cliente registrado con ese DNI.");
        }

        return cliente.Id;
    }

    public async Task<bool> ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var existente = await db.Clientes.FirstOrDefaultAsync(
            candidato => candidato.Id == cliente.Id,
            cancellationToken);

        if (existente is null)
        {
            return false;
        }

        existente.Nombre = cliente.Nombre;
        existente.Dni = cliente.Dni;
        existente.Telefono = cliente.Telefono;
        existente.Email = cliente.Email;
        existente.Domicilio = cliente.Domicilio;
        existente.Localidad = cliente.Localidad;
        existente.Activo = cliente.Activo;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Ya existe otro cliente registrado con ese DNI.");
        }

        return true;
    }
}
