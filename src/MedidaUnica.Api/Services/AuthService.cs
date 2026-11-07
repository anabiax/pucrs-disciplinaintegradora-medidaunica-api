using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Domain;
using MedidaUnica.Api.Errors;
using MedidaUnica.Api.Repositories;

namespace MedidaUnica.Api.Services;

public interface IAuthService
{
    Task<UsuarioResponse> CadastrarAsync(CadastroRequest request, CancellationToken ct);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct);
    void Logout(string jti, DateTimeOffset expiraEm);
}

public sealed class AuthService(
    IUsuarioRepository usuarios,
    IUnitOfWork unitOfWork,
    IPasswordHasher hasher,
    ITokenService tokens,
    ITokenDenylist denylist,
    TimeProvider time,
    ILogger<AuthService> logger) : IAuthService
{
    private const string MensagemEmailDuplicado = "Este e-mail já está cadastrado.";

    public async Task<UsuarioResponse> CadastrarAsync(CadastroRequest request, CancellationToken ct)
    {
        var email = NormalizarEmail(request.Email);

        if (await usuarios.EmailExisteAsync(email, ct))
            throw new ConflictException(MensagemEmailDuplicado);

        var usuario = new Usuario
        {
            Id = Guid.CreateVersion7(),
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = hasher.Hash(request.Senha),
            CriadoEm = time.GetUtcNow()
        };

        usuarios.Adicionar(usuario);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException)
        {
            // Duas requisições simultâneas com o mesmo e-mail: o índice único decide.
            throw new ConflictException(MensagemEmailDuplicado);
        }

        logger.LogInformation("Usuário {UsuarioId} cadastrado", usuario.Id);
        return new UsuarioResponse(usuario.Id, usuario.Nome, usuario.Email, usuario.CriadoEm);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var usuario = await usuarios.ObterPorEmailAsync(NormalizarEmail(request.Email), ct);

        if (!hasher.Verify(request.Senha, usuario?.SenhaHash) || usuario is null)
        {
            // Mesma mensagem para e-mail inexistente e senha errada: não revela qual campo falhou.
            logger.LogWarning("Falha de login");
            throw new UnauthorizedException("E-mail ou senha incorretos.");
        }

        var emitido = tokens.Emitir(usuario);
        logger.LogInformation("Usuário {UsuarioId} autenticado", usuario.Id);
        return new LoginResponse(emitido.Token, emitido.ExpiraEm);
    }

    public void Logout(string jti, DateTimeOffset expiraEm) => denylist.Revogar(jti, expiraEm);

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
