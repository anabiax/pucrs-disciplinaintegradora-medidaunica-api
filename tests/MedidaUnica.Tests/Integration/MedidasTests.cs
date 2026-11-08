using System.Net;
using System.Net.Http.Json;
using System.Text;
using static MedidaUnica.Tests.Integration.ApiHelper;

namespace MedidaUnica.Tests.Integration;

public class MedidasTests(MedidaUnicaFactory factory) : IClassFixture<MedidaUnicaFactory>
{
    [Fact]
    public async Task SalvarMedidas_ForaDaFaixa_Retorna400ComErroNoCampo()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var medidas = new { busto = 92.0, torax = 88.0, cintura = 20.0, quadril = 100.5, coxa = 58.0, numeroCalcado = 37.5 };

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", medidas);

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "cintura"));
        Assert.False(TemErroNoCampo(problema, "busto"));
        Assert.Contains("entre 30 e 200", ErrosDoCampo(problema, "cintura")[0]);
    }

    [Fact]
    public async Task SalvarMedidas_ComVariosCamposInvalidos_ListaTodosOsErros()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var medidas = new { busto = 500.0, torax = 5.0, cintura = 74.0, quadril = 100.5, coxa = 150.0, numeroCalcado = 60.0 };

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", medidas);

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        foreach (var campo in new[] { "busto", "torax", "coxa", "numeroCalcado" })
            Assert.True(TemErroNoCampo(problema, campo), $"Esperava erro no campo {campo}");
        Assert.False(TemErroNoCampo(problema, "cintura"));
        Assert.False(TemErroNoCampo(problema, "quadril"));
    }

    [Fact]
    public async Task SalvarMedidas_CalcadoForaDoPassoDeMeio_Retorna400()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var medidas = new { busto = 92.0, torax = 88.0, cintura = 74.0, quadril = 100.5, coxa = 58.0, numeroCalcado = 37.3 };

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", medidas);

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "numeroCalcado"));
    }

    [Fact]
    public async Task SalvarMedidas_ComMaisDeUmaCasaDecimal_Retorna400()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var medidas = new { busto = 92.55, torax = 88.0, cintura = 74.0, quadril = 100.5, coxa = 58.0, numeroCalcado = 37.5 };

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", medidas);

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "busto"));
    }

    [Fact]
    public async Task SalvarMedidas_SemCampos_Retorna400ComUmErroParaCadaCampo()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", new { });

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        foreach (var campo in new[] { "busto", "torax", "cintura", "quadril", "coxa", "numeroCalcado" })
            Assert.True(TemErroNoCampo(problema, campo), $"Esperava erro no campo {campo}");
    }

    [Fact]
    public async Task SalvarMedidas_ComValorNaoNumerico_Retorna400ComMensagemEmPortugues()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        const string json = """{ "busto": "noventa", "torax": 88, "cintura": 74, "quadril": 100.5, "coxa": 58, "numeroCalcado": 37.5 }""";

        var resposta = await client.PostAsync($"{Base}/me/medidas", new StringContent(json, Encoding.UTF8, "application/json"));

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        var mensagem = ErrosDoCampo(problema, "busto")[0];
        Assert.DoesNotContain("System.", mensagem); // sem detalhes técnicos em inglês do serializador
        Assert.Contains("inválido", mensagem);
    }

    [Theory]
    [InlineData("{ isto não é json")]
    [InlineData("")]
    public async Task SalvarMedidas_ComCorpoInvalidoOuVazio_Retorna400(string corpo)
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        var resposta = await client.PostAsync($"{Base}/me/medidas", new StringContent(corpo, Encoding.UTF8, "application/json"));

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "corpo"));
    }

    [Fact]
    public async Task SalvarMedidas_NoLimiteDasFaixas_Retorna201()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var medidas = new { busto = 30.0, torax = 200.0, cintura = 30.0, quadril = 200.0, coxa = 20.0, numeroCalcado = 52.0 };

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", medidas);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
    }

    [Fact]
    public async Task SalvarMedidasInvalidas_NaoCriaMedidasNemCodigo()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        await client.PostAsJsonAsync($"{Base}/me/medidas",
            new { busto = 1.0, torax = 88.0, cintura = 74.0, quadril = 100.5, coxa = 58.0, numeroCalcado = 37.5 });

        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/medidas"), HttpStatusCode.NotFound);
        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/codigo"), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SalvarMedidas_SegundoPost_Retorna409_EMantemAsMedidasOriginais()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas())).StatusCode);

        var outras = new { busto = 70.0, torax = 70.0, cintura = 70.0, quadril = 70.0, coxa = 40.0, numeroCalcado = 35.0 };
        var segundo = await client.PostAsJsonAsync($"{Base}/me/medidas", outras);

        await ExigirProblemaAsync(segundo, HttpStatusCode.Conflict);
        var atuais = await LerJsonAsync(await client.GetAsync($"{Base}/me/medidas"));
        Assert.Equal(92.0m, atuais.GetProperty("busto").GetDecimal());
    }

    [Fact]
    public async Task SalvarMedidas_Retorna201ComHeaderLocation()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        var resposta = await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas());

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.EndsWith("/api/v1/me/medidas", resposta.Headers.Location?.AbsolutePath);
    }
}
