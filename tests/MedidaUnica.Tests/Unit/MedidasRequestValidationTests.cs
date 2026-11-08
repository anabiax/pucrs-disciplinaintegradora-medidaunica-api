using System.ComponentModel.DataAnnotations;
using System.Globalization;
using MedidaUnica.Api.Dtos;

namespace MedidaUnica.Tests.Unit;

/// <summary>Valida as faixas (RN03), o passo do calçado e as casas decimais (RN02) do <see cref="MedidasRequest"/>.</summary>
public class MedidasRequestValidationTests
{
    private static decimal D(string valor) => decimal.Parse(valor, CultureInfo.InvariantCulture);

    private static MedidasRequest Criar(
        decimal? busto = 92.0m, decimal? torax = 88.0m, decimal? cintura = 74.0m,
        decimal? quadril = 100.5m, decimal? coxa = 58.0m, decimal? numeroCalcado = 37.5m) => new()
    {
        Busto = busto, Torax = torax, Cintura = cintura, Quadril = quadril, Coxa = coxa, NumeroCalcado = numeroCalcado
    };

    private static List<ValidationResult> Validar(MedidasRequest request)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), resultados, validateAllProperties: true);
        return resultados;
    }

    private static string[] CamposComErro(MedidasRequest request) =>
        Validar(request).SelectMany(r => r.MemberNames).Distinct().ToArray();

    [Fact]
    public void RequisicaoValida_NaoGeraErros() => Assert.Empty(Validar(Criar()));

    [Theory]
    [InlineData("30")]
    [InlineData("200")]
    [InlineData("92.5")]
    public void Busto_ValoresDentroDaFaixa_SaoValidos(string valor) =>
        Assert.Empty(Validar(Criar(busto: D(valor))));

    [Theory]
    [InlineData("29.9")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("200.1")]
    [InlineData("1000")]
    public void Busto_ForaDaFaixa_GeraErro(string valor) =>
        Assert.Equal(new[] { nameof(MedidasRequest.Busto) }, CamposComErro(Criar(busto: D(valor))));

    [Theory]
    [InlineData(nameof(MedidasRequest.Torax), "29.9")]
    [InlineData(nameof(MedidasRequest.Torax), "200.1")]
    [InlineData(nameof(MedidasRequest.Cintura), "29.9")]
    [InlineData(nameof(MedidasRequest.Cintura), "200.1")]
    [InlineData(nameof(MedidasRequest.Quadril), "29.9")]
    [InlineData(nameof(MedidasRequest.Quadril), "200.1")]
    [InlineData(nameof(MedidasRequest.Coxa), "19.9")]
    [InlineData(nameof(MedidasRequest.Coxa), "100.1")]
    [InlineData(nameof(MedidasRequest.NumeroCalcado), "19.5")]
    [InlineData(nameof(MedidasRequest.NumeroCalcado), "52.5")]
    public void CadaCampo_ForaDaFaixa_GeraErroSomenteNesseCampo(string campo, string valor)
    {
        var request = campo switch
        {
            nameof(MedidasRequest.Torax) => Criar(torax: D(valor)),
            nameof(MedidasRequest.Cintura) => Criar(cintura: D(valor)),
            nameof(MedidasRequest.Quadril) => Criar(quadril: D(valor)),
            nameof(MedidasRequest.Coxa) => Criar(coxa: D(valor)),
            nameof(MedidasRequest.NumeroCalcado) => Criar(numeroCalcado: D(valor)),
            _ => throw new ArgumentOutOfRangeException(nameof(campo))
        };

        Assert.Equal(new[] { campo }, CamposComErro(request));
    }

    [Theory]
    [InlineData("100", "52")]   // máximos da coxa e do calçado
    [InlineData("20", "20")]    // mínimos da coxa e do calçado
    public void Limites_DeCoxaECalcado_SaoValidos(string coxa, string calcado) =>
        Assert.Empty(Validar(Criar(coxa: D(coxa), numeroCalcado: D(calcado))));

    [Theory]
    [InlineData("30", "30", "30", "30")]
    [InlineData("200", "200", "200", "200")]
    public void Limites_DeBustoToraxCinturaEQuadril_SaoValidos(string busto, string torax, string cintura, string quadril) =>
        Assert.Empty(Validar(Criar(D(busto), D(torax), D(cintura), D(quadril))));

    [Theory]
    [InlineData("37")]
    [InlineData("37.5")]
    [InlineData("20")]
    [InlineData("52")]
    [InlineData("38.0")]
    public void Calcado_MultiplosDeMeio_SaoValidos(string valor) =>
        Assert.Empty(Validar(Criar(numeroCalcado: D(valor))));

    [Theory]
    [InlineData("37.3")]
    [InlineData("37.25")]
    [InlineData("37.1")]
    [InlineData("40.75")]
    public void Calcado_ForaDoPassoDeMeio_GeraErro(string valor)
    {
        var erros = Validar(Criar(numeroCalcado: D(valor)));

        var erro = Assert.Single(erros);
        Assert.Equal(new[] { nameof(MedidasRequest.NumeroCalcado) }, erro.MemberNames.ToArray());
        Assert.Contains("múltiplo", erro.ErrorMessage);
    }

    [Theory]
    [InlineData("92")]
    [InlineData("92.5")]
    [InlineData("92.50")]   // zero à direita não conta como casa decimal a mais
    public void Medidas_ComAteUmaCasaDecimal_SaoValidas(string valor) =>
        Assert.Empty(Validar(Criar(busto: D(valor), cintura: D(valor))));

    [Theory]
    [InlineData("92.55")]
    [InlineData("92.01")]
    [InlineData("100.123")]
    public void Medidas_ComMaisDeUmaCasaDecimal_GeramErro(string valor)
    {
        var campos = CamposComErro(Criar(quadril: D(valor)));

        Assert.Equal(new[] { nameof(MedidasRequest.Quadril) }, campos);
    }

    [Theory]
    [InlineData(nameof(MedidasRequest.Busto))]
    [InlineData(nameof(MedidasRequest.Torax))]
    [InlineData(nameof(MedidasRequest.Cintura))]
    [InlineData(nameof(MedidasRequest.Quadril))]
    [InlineData(nameof(MedidasRequest.Coxa))]
    [InlineData(nameof(MedidasRequest.NumeroCalcado))]
    public void CamposAusentes_SaoObrigatorios(string campo)
    {
        var request = campo switch
        {
            nameof(MedidasRequest.Busto) => Criar(busto: null),
            nameof(MedidasRequest.Torax) => Criar(torax: null),
            nameof(MedidasRequest.Cintura) => Criar(cintura: null),
            nameof(MedidasRequest.Quadril) => Criar(quadril: null),
            nameof(MedidasRequest.Coxa) => Criar(coxa: null),
            _ => Criar(numeroCalcado: null)
        };

        var erro = Assert.Single(Validar(request));
        Assert.Equal(new[] { campo }, erro.MemberNames.ToArray());
        Assert.Contains("obrigatório", erro.ErrorMessage);
    }

    [Fact]
    public void RequisicaoVazia_GeraUmErroParaCadaCampo()
    {
        var campos = CamposComErro(new MedidasRequest());

        Assert.Equal(6, campos.Length);
    }

    [Fact]
    public void MensagensDeErro_EstaoEmPortugues()
    {
        var erros = Validar(Criar(cintura: 20m));

        var mensagem = Assert.Single(erros).ErrorMessage!;
        Assert.Contains("cintura", mensagem);
        Assert.Contains("deve estar entre", mensagem);
    }
}
