using LaVeloz.Application.Clientes;
using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class RodadoRepository : IRodadoRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public RodadoRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Rodado>> ObtenerPorClienteAsync(
        int clienteId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Rodados
            .AsNoTracking()
            .Where(rodado => rodado.ClienteId == clienteId)
            .OrderBy(rodado => rodado.Marca)
            .ThenBy(rodado => rodado.Modelo)
            .ToListAsync(cancellationToken);
    }

    public async Task<Rodado?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Rodados
            .AsNoTracking()
            .FirstOrDefaultAsync(rodado => rodado.Id == id, cancellationToken);
    }

    public async Task<bool> ExisteNumeroCuadroAsync(
        int clienteId,
        string numeroCuadro,
        int? excluirId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var normalizado = numeroCuadro.Trim();

        return await db.Rodados.AnyAsync(
            rodado => rodado.ClienteId == clienteId &&
                      rodado.NumeroCuadro == normalizado &&
                      (excluirId == null || rodado.Id != excluirId),
            cancellationToken);
    }

    public async Task<int> CrearAsync(Rodado rodado, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        db.Rodados.Add(rodado);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Este cliente ya tiene un rodado con ese numero de cuadro.");
        }

        return rodado.Id;
    }

    public async Task<bool> ActualizarAsync(Rodado rodado, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var existente = await db.Rodados.FirstOrDefaultAsync(
            candidato => candidato.Id == rodado.Id,
            cancellationToken);

        if (existente is null)
        {
            return false;
        }

        existente.Marca = rodado.Marca;
        existente.Modelo = rodado.Modelo;
        existente.Tipo = rodado.Tipo;
        existente.Color = rodado.Color;
        existente.NumeroCuadro = rodado.NumeroCuadro;
        existente.Observaciones = rodado.Observaciones;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Este cliente ya tiene otro rodado con ese numero de cuadro.");
        }

        return true;
    }
}
