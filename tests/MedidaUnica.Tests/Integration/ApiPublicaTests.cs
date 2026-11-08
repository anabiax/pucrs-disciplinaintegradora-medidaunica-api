using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MedidaUnica.Api.Dtos;
using static MedidaUnica.Tests.Integration.ApiHelper;

namespace MedidaUnica.Tests.Integration;

public class ApiPublicaTests(MedidaUnicaFactory factory) : IClassFixture<MedidaUnicaFactory>
{
    private async Task<(string Codigo, string Email, string Nome)> CriarUsuarioComMedidasAsync()
    {
        var nome = $"Nome Secreto {Guid.NewGuid():N}";
        var (client, email, _) = await CriarUsuarioAutenticadoAsync(factory, nome);
        var criada = await (await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas()))
            .Content.ReadFromJsonAsync<CriarMedidasResponse>();
        return (criada!.Codigo, email, nome);
    }

    [Fact]
    public async Task ConsultaPublica_NaoExigeAutenticacao()
    {
        var (codigo, _, _) = await CriarUsuarioComMedidasAsync();
        var semToken = factory.CreateClient();

        var resposta = await semToken.GetAsync($"{Base}/medidas/{codigo}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task ConsultaPublica_NaoExpoeNomeEmailNemIdentificadores()
    {
        var (codigo, email, nome) = await CriarUsuarioComMedidasAsync();

        var resposta = await factory.CreateClient().GetAsync($"{Base}/medidas/{codigo}");
        var texto = await resposta.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(texto).RootElement;

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.DoesNotContain(nome, texto);
        Assert.DoesNotContain(email, texto, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("nome", texto, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("email", texto, StringComparison.OrdinalIgnoreCase);

        // contrato exato da resposta pública: somente as medidas, a unidade e a data de atualização
        var propriedades = json.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();
        var esperadas = new[] { "atualizadoEm", "busto", "coxa", "cintura", "numeroCalcado", "quadril", "torax", "unidade" }
            .OrderBy(n => n).ToArray();
        Assert.Equal(esperadas, propriedades);
    }

    [Fact]
    public async Task ConsultaPublica_RetornaOsValoresCadastrados()
    {
        var (codigo, _, _) = await CriarUsuarioComMedidasAsync();

        var json = await LerJsonAsync(await factory.CreateClient().GetAsync($"{Base}/medidas/{codigo}"));

        Assert.Equal(92.0m, json.GetProperty("busto").GetDecimal());
        Assert.Equal(88.0m, json.GetProperty("torax").GetDecimal());
        Assert.Equal(74.0m, json.GetProperty("cintura").GetDecimal());
        Assert.Equal(100.5m, json.GetProperty("quadril").GetDecimal());
        Assert.Equal(58.0m, json.GetProperty("coxa").GetDecimal());
        Assert.Equal(37.5m, json.GetProperty("numeroCalcado").GetDecimal());
        Assert.Equal("cm", json.GetProperty("unidade").GetString());
        Assert.True(json.GetProperty("atualizadoEm").GetDateTimeOffset() > DateTimeOffset.UtcNow.AddMinutes(-5));
    }

    [Fact]
    public async Task ConsultaPublica_AceitaCodigoEmMinusculas()
    {
        var (codigo, _, _) = await CriarUsuarioComMedidasAsync();

        var resposta = await factory.CreateClient().GetAsync($"{Base}/medidas/{codigo.ToLowerInvariant()}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Theory]
    [InlineData("ABC")]
    [InlineData("MU-ABCD")]
    [InlineData("MU-ABCD-2340")]    // contém 0
    [InlineData("MU-ABCI-2345")]    // contém I
    [InlineData("MU-ABCD-23456")]
    [InlineData("XX-ABCD-2345")]
    [InlineData("123")]
    public async Task ConsultaPublica_ComFormatoInvalido_Retorna400(string codigo)
    {
        var resposta = await factory.CreateClient().GetAsync($"{Base}/medidas/{codigo}");

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "codigo"));
        Assert.Contains("MU-XXXX-XXXX", ErrosDoCampo(problema, "codigo")[0]);
    }

    [Fact]
    public async Task ConsultaPublica_ComCodigoValidoPorem_Inexistente_Retorna404()
    {
        var resposta = await factory.CreateClient().GetAsync($"{Base}/medidas/MU-AAAA-2222");

        await ExigirProblemaAsync(resposta, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ConsultaPublica_AposExcluirMedidas_Retorna404()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        var codigo = (await (await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas()))
            .Content.ReadFromJsonAsync<CriarMedidasResponse>())!.Codigo;
        var publico = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await publico.GetAsync($"{Base}/medidas/{codigo}")).StatusCode);

        await client.DeleteAsync($"{Base}/me/medidas");

        await ExigirProblemaAsync(await publico.GetAsync($"{Base}/medidas/{codigo}"), HttpStatusCode.NotFound);
    }
}
