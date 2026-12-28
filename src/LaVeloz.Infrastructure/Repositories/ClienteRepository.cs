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

        query = AplicarFiltro(query, filtro);

        return await query
            .OrderBy(cliente => cliente.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<Cliente> Items, int Total)> BuscarPaginaAsync(
        string? filtro,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = AplicarFiltro(db.Clientes.AsNoTracking(), filtro);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(cliente => cliente.Rodados)
            .OrderBy(cliente => cliente.Nombre)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    private static IQueryable<Cliente> AplicarFiltro(IQueryable<Cliente> query, string? filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro))
        {
            return query;
        }

        var texto = filtro.Trim().ToLowerInvariant();
        var textoDni = Normalizador.Dni(filtro) ?? string.Empty;
        return query.Where(cliente =>
            cliente.Nombre.ToLower().Contains(texto) ||
            (textoDni != string.Empty && cliente.Dni != null && cliente.Dni.Contains(textoDni)) ||
            cliente.Telefono.ToLower().Contains(texto));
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
        var normalizado = Normalizador.Dni(dni);
        if (normalizado is null)
        {
            return false;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Clientes.AnyAsync(
            cliente => cliente.Dni == normalizado && (excluirId == null || cliente.Id != excluirId),
            cancellationToken);
    }

    public async Task<int> CrearAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        cliente.Dni = Normalizador.Dni(cliente.Dni);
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
        existente.Dni = Normalizador.Dni(cliente.Dni);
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
