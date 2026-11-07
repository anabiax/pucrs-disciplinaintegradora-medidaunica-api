using MedidaUnica.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedidaUnica.Api.Repositories;

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private const string CodigoUniqueViolation = PostgresErrorCodes.UniqueViolation;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            // SaveChanges roda em uma única transação: medida e código são gravados (ou removidos) juntos.
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: CodigoUniqueViolation } pg)
        {
            throw new UniqueConstraintViolationException(pg.ConstraintName ?? string.Empty, ex);
        }
    }

    public void DescartarAlteracoes() => db.ChangeTracker.Clear();
}
