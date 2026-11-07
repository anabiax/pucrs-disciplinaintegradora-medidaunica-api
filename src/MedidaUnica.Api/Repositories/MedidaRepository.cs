using MedidaUnica.Api.Data;
using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MedidaUnica.Api.Repositories;

public sealed class MedidaRepository(AppDbContext db) : IMedidaRepository
{
    public Task<bool> ExistePorUsuarioAsync(Guid usuarioId, CancellationToken ct) =>
        db.Medidas.AnyAsync(m => m.UsuarioId == usuarioId, ct);

    public Task<Medida?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct) =>
        db.Medidas.FirstOrDefaultAsync(m => m.UsuarioId == usuarioId, ct);

    public Task<Medida?> ObterPorCodigoAsync(string codigo, CancellationToken ct) =>
        db.CodigosAcesso
            .AsNoTracking()
            .Where(c => c.Codigo == codigo)
            .Join(db.Medidas.AsNoTracking(), c => c.UsuarioId, m => m.UsuarioId, (_, m) => m)
            .FirstOrDefaultAsync(ct);

    public void Adicionar(Medida medida) => db.Medidas.Add(medida);

    public void Remover(Medida medida) => db.Medidas.Remove(medida);
}
