namespace MedidaUnica.Api.Services;

public interface IPasswordHasher
{
    string Hash(string senha);

    /// <summary>Verifica a senha. Com <paramref name="hash"/> nulo (usuário inexistente) ainda gasta o mesmo tempo de um BCrypt e retorna falso.</summary>
    bool Verify(string senha, string? hash);
}

public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 11;

    // Hash descartável usado para igualar o tempo de resposta quando o e-mail não existe.
    private static readonly string HashFicticio = BCrypt.Net.BCrypt.EnhancedHashPassword("senha-ficticia-nao-utilizada", WorkFactor);

    public string Hash(string senha) => BCrypt.Net.BCrypt.EnhancedHashPassword(senha, WorkFactor);

    public bool Verify(string senha, string? hash)
    {
        if (hash is null)
        {
            BCrypt.Net.BCrypt.EnhancedVerify(senha, HashFicticio);
            return false;
        }

        return BCrypt.Net.BCrypt.EnhancedVerify(senha, hash);
    }
}
