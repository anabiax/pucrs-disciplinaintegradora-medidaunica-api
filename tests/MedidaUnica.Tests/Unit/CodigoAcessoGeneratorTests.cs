using MedidaUnica.Api.Services;

namespace MedidaUnica.Tests.Unit;

public class CodigoAcessoGeneratorTests
{
    private readonly CodigoAcessoGenerator _gerador = new();

    [Fact]
    public void Gerar_RetornaCodigoNoFormatoMUXXXXXXXX()
    {
        var codigo = _gerador.Gerar();

        Assert.Equal(12, codigo.Length);
        Assert.StartsWith("MU-", codigo);
        Assert.Equal('-', codigo[7]);
        Assert.True(CodigoAcessoGenerator.FormatoValido(codigo), $"Formato inválido: {codigo}");
    }

    [Fact]
    public void Gerar_UsaSomenteSimbolosDoAlfabeto()
    {
        for (var i = 0; i < 2_000; i++)
        {
            var codigo = _gerador.Gerar();
            var simbolos = codigo["MU-".Length..].Replace("-", string.Empty);

            Assert.Equal(8, simbolos.Length);
            Assert.All(simbolos, c => Assert.Contains(c, CodigoAcessoGenerator.Alfabeto));
        }
    }

    [Fact]
    public void Alfabeto_Tem31SimbolosDistintosSemCaracteresAmbiguos()
    {
        Assert.Equal(31, CodigoAcessoGenerator.Alfabeto.Length);
        Assert.Equal(31, CodigoAcessoGenerator.Alfabeto.Distinct().Count());
        Assert.All("ILO01", c => Assert.DoesNotContain(c, CodigoAcessoGenerator.Alfabeto));
        Assert.All("23456789", c => Assert.Contains(c, CodigoAcessoGenerator.Alfabeto));
    }

    [Fact]
    public void Gerar_ProduzCodigosDistintosEmVariasExecucoes()
    {
        // 31^8 ≈ 8,5 × 10^11 combinações: a chance de colisão em 5.000 códigos é desprezível (~1,5 × 10^-5).
        const int execucoes = 5_000;

        var codigos = Enumerable.Range(0, execucoes).Select(_ => _gerador.Gerar()).ToHashSet();

        Assert.Equal(execucoes, codigos.Count);
    }

    [Theory]
    [InlineData("MU-ABCD-2345")]
    [InlineData("MU-HJKM-NPQR")]
    [InlineData("MU-2222-ZZZZ")]
    public void FormatoValido_AceitaCodigosCorretos(string codigo) =>
        Assert.True(CodigoAcessoGenerator.FormatoValido(codigo));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("mu-abcd-2345")]        // minúsculas (a API normaliza antes de validar)
    [InlineData("MU-ABCI-2345")]        // contém I
    [InlineData("MU-ABCL-2345")]        // contém L
    [InlineData("MU-ABCO-2345")]        // contém O
    [InlineData("MU-ABCD-2340")]        // contém 0
    [InlineData("MU-ABCD-2341")]        // contém 1
    [InlineData("MU-ABCD-23456")]       // longo demais
    [InlineData("MU-ABC-2345")]         // curto demais
    [InlineData("MU-ABCD2345")]         // sem hífen
    [InlineData("XX-ABCD-2345")]        // prefixo errado
    [InlineData(" MU-ABCD-2345")]       // espaço no início
    [InlineData("MU-ABCD-2345\n")]      // quebra de linha no fim
    public void FormatoValido_RejeitaCodigosIncorretos(string? codigo) =>
        Assert.False(CodigoAcessoGenerator.FormatoValido(codigo));
}
