using System.Collections.Concurrent;

namespace MedidaUnica.Api.Services;

/// <summary>Lista de tokens encerrados (logout). Cada entrada vale até o momento em que o próprio token expiraria.</summary>
public interface ITokenDenylist
{
    void Revogar(string jti, DateTimeOffset expiraEm);
    bool EstaRevogado(string jti);
}

/// <summary>
/// Implementação em memória. Limitação: reiniciar a API limpa a lista (tokens encerrados voltam a valer
/// até expirarem) e ela não é compartilhada entre várias instâncias. Em produção, use Redis ou uma tabela.
/// </summary>
public sealed class InMemoryTokenDenylist(TimeProvider time) : ITokenDenylist
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _revogados = new();

    public void Revogar(string jti, DateTimeOffset expiraEm)
    {
        LimparExpirados();
        _revogados[jti] = expiraEm;
    }

    public bool EstaRevogado(string jti)
    {
        if (!_revogados.TryGetValue(jti, out var expiraEm)) return false;

        if (expiraEm > time.GetUtcNow()) return true;

        _revogados.TryRemove(jti, out _); // o token já expirou sozinho
        return false;
    }

    private void LimparExpirados()
    {
        var agora = time.GetUtcNow();
        foreach (var (jti, expiraEm) in _revogados)
        {
            if (expiraEm <= agora) _revogados.TryRemove(jti, out _);
        }
    }
}
