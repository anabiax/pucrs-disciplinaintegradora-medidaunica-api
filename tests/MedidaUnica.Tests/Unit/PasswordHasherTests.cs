using MedidaUnica.Api.Services;

namespace MedidaUnica.Tests.Unit;

public class PasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_NaoGuardaASenhaEmTextoPuro()
    {
        var hash = _hasher.Hash("senhaSegura123");

        Assert.NotEqual("senhaSegura123", hash);
        Assert.DoesNotContain("senhaSegura123", hash);
        Assert.StartsWith("$2", hash); // formato BCrypt
    }

    [Fact]
    public void Hash_CabeNaColunaSenhaHash()
    {
        // usuario.senha_hash é VARCHAR(100)
        Assert.True(_hasher.Hash(new string('x', 72)).Length <= 100);
    }

    [Fact]
    public void Verify_ComSenhaCorreta_RetornaVerdadeiro()
    {
        var hash = _hasher.Hash("senhaSegura123");

        Assert.True(_hasher.Verify("senhaSegura123", hash));
    }

    [Theory]
    [InlineData("senhaSegura124")]
    [InlineData("SENHASEGURA123")]
    [InlineData("")]
    [InlineData("senhaSegura123 ")]
    public void Verify_ComSenhaIncorreta_RetornaFalso(string tentativa)
    {
        var hash = _hasher.Hash("senhaSegura123");

        Assert.False(_hasher.Verify(tentativa, hash));
    }

    [Fact]
    public void Hash_DaMesmaSenha_ProduzHashesDiferentesPorCausaDoSalt()
    {
        var primeiro = _hasher.Hash("senhaSegura123");
        var segundo = _hasher.Hash("senhaSegura123");

        Assert.NotEqual(primeiro, segundo);
        Assert.True(_hasher.Verify("senhaSegura123", primeiro));
        Assert.True(_hasher.Verify("senhaSegura123", segundo));
    }

    [Fact]
    public void Verify_ComHashNulo_RetornaFalso()
    {
        // usuário inexistente: ainda gasta o tempo de um BCrypt, mas nunca autentica
        Assert.False(_hasher.Verify("senhaSegura123", null));
    }
}
