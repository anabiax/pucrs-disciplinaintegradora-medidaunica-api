using MedidaUnica.Api.Domain;

namespace MedidaUnica.Api.Repositories;

public interface IUsuarioRepository
{
    Task<bool> EmailExisteAsync(string email, CancellationToken ct);
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
    void Adicionar(Usuario usuario);
}

public interface IMedidaRepository
{
    Task<bool> ExistePorUsuarioAsync(Guid usuarioId, CancellationToken ct);

    /// <summary>Retorna a entidade rastreada (para exclusão).</summary>
    Task<Medida?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct);

    /// <summary>Consulta pública: busca as medidas vinculadas ao código (somente leitura, sem dados do usuário).</summary>
    Task<Medida?> ObterPorCodigoAsync(string codigo, CancellationToken ct);

    void Adicionar(Medida medida);
    void Remover(Medida medida);
}

public interface ICodigoAcessoRepository
{
    Task<bool> CodigoExisteAsync(string codigo, CancellationToken ct);

    /// <summary>Retorna a entidade rastreada (serve para leitura e exclusão).</summary>
    Task<CodigoAcesso?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct);

    void Adicionar(CodigoAcesso codigo);
    void Remover(CodigoAcesso codigo);
}

/// <summary>Confirma, em uma única transação, tudo o que foi adicionado ou removido pelos repositórios.</summary>
public interface IUnitOfWork
{
    /// <exception cref="UniqueConstraintViolationException">Quando um índice único é violado.</exception>
    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>Descarta as alterações pendentes (usado antes de repetir uma operação após conflito).</summary>
    void DescartarAlteracoes();
}

public sealed class UniqueConstraintViolationException(string restricao, Exception inner)
    : Exception($"Violação de índice único: {restricao}.", inner)
{
    public string Restricao { get; } = restricao;
}
