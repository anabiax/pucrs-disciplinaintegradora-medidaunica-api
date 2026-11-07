using MedidaUnica.Api.Data;
using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MedidaUnica.Api.Repositories;

public sealed class CodigoAcessoRepository(AppDbContext db) : ICodigoAcessoRepository
{
    public Task<bool> CodigoExisteAsync(string codigo, CancellationToken ct) =>
        db.CodigosAcesso.AnyAsync(c => c.Codigo == codigo, ct);

    public Task<CodigoAcesso?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct) =>
        db.CodigosAcesso.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId, ct);

    public void Adicionar(CodigoAcesso codigo) => db.CodigosAcesso.Add(codigo);

    public void Remover(CodigoAcesso codigo) => db.CodigosAcesso.Remove(codigo);
}
