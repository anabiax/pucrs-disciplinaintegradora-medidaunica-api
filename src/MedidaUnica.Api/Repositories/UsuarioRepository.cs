using MedidaUnica.Api.Data;
using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MedidaUnica.Api.Repositories;

public sealed class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    public Task<bool> EmailExisteAsync(string email, CancellationToken ct) =>
        db.Usuarios.AnyAsync(u => u.Email == email, ct);

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct) =>
        db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

    public void Adicionar(Usuario usuario) => db.Usuarios.Add(usuario);
}
