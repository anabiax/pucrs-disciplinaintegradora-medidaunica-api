using System.Net;
using System.Net.Http.Json;
using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Services;
using static MedidaUnica.Tests.Integration.ApiHelper;

namespace MedidaUnica.Tests.Integration;

public class FluxoCompletoTests(MedidaUnicaFactory factory) : IClassFixture<MedidaUnicaFactory>
{
    [Fact]
    public async Task Fluxo_CadastroLoginMedidasConsultaPublicaExclusao()
    {
        var anonimo = factory.CreateClient();
        var email = EmailUnico();

        // 1) Cadastro (RF01)
        var cadastro = await anonimo.PostAsJsonAsync($"{Base}/auth/cadastro", CadastroValido(email));
        Assert.Equal(HttpStatusCode.Created, cadastro.StatusCode);
        var usuario = await cadastro.Content.ReadFromJsonAsync<UsuarioResponse>();
        Assert.Equal(email, usuario!.Email);
        Assert.DoesNotContain("senha", await cadastro.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);

        // 2) Login (RF02)
        var login = await LoginAsync(anonimo, email);
        Assert.False(string.IsNullOrWhiteSpace(login.Token));
        var minutos = (login.ExpiraEm - DateTimeOffset.UtcNow).TotalMinutes;
        Assert.InRange(minutos, 55, 61); // JWT com expiração de 60 min

        var logado = factory.CreateClient();
        logado.DefaultRequestHeaders.Authorization = new("Bearer", login.Token);

        // 3) Salva as medidas e recebe o código (RF04, RF05, RF08)
        var criacao = await logado.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas());
        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);
        var criada = await criacao.Content.ReadFromJsonAsync<CriarMedidasResponse>();
        Assert.True(CodigoAcessoGenerator.FormatoValido(criada!.Codigo), $"Código fora do formato: {criada.Codigo}");
        Assert.Equal(92.0m, criada.Medidas.Busto);
        Assert.Equal(37.5m, criada.Medidas.NumeroCalcado);
        Assert.Equal("cm", criada.Medidas.Unidade);

        // 4) Consulta as próprias medidas (RF06)
        var minhas = await logado.GetAsync($"{Base}/me/medidas");
        Assert.Equal(HttpStatusCode.OK, minhas.StatusCode);
        var medidas = await minhas.Content.ReadFromJsonAsync<MedidasResponse>();
        Assert.Equal(88.0m, medidas!.Torax);
        Assert.Equal(74.0m, medidas.Cintura);
        Assert.Equal(100.5m, medidas.Quadril);
        Assert.Equal(58.0m, medidas.Coxa);
        Assert.True(medidas.AtualizadoEm > DateTimeOffset.UtcNow.AddMinutes(-5));

        // 5) Consulta o próprio código (RF09)
        var meuCodigo = await logado.GetAsync($"{Base}/me/codigo");
        Assert.Equal(HttpStatusCode.OK, meuCodigo.StatusCode);
        var codigo = await meuCodigo.Content.ReadFromJsonAsync<CodigoResponse>();
        Assert.Equal(criada.Codigo, codigo!.Codigo);

        // 6) API pública, sem autenticação (RF10)
        var publica = await anonimo.GetAsync($"{Base}/medidas/{criada.Codigo}");
        Assert.Equal(HttpStatusCode.OK, publica.StatusCode);
        var publicas = await publica.Content.ReadFromJsonAsync<MedidasPublicasResponse>();
        Assert.Equal(92.0m, publicas!.Busto);
        Assert.Equal(88.0m, publicas.Torax);
        Assert.Equal(74.0m, publicas.Cintura);
        Assert.Equal(100.5m, publicas.Quadril);
        Assert.Equal(58.0m, publicas.Coxa);
        Assert.Equal(37.5m, publicas.NumeroCalcado);
        Assert.Equal("cm", publicas.Unidade);

        // 7) Exclusão das medidas (RF07)
        var exclusao = await logado.DeleteAsync($"{Base}/me/medidas");
        Assert.Equal(HttpStatusCode.NoContent, exclusao.StatusCode);

        // 8) O código removido passa a retornar 404 na API pública (RN04)
        var depois = await anonimo.GetAsync($"{Base}/medidas/{criada.Codigo}");
        await ExigirProblemaAsync(depois, HttpStatusCode.NotFound);

        // 9) O usuário volta ao estado "sem medidas e sem código"
        await ExigirProblemaAsync(await logado.GetAsync($"{Base}/me/medidas"), HttpStatusCode.NotFound);
        await ExigirProblemaAsync(await logado.GetAsync($"{Base}/me/codigo"), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ExcluirMedidas_PermiteCadastrarNovamente_ComUmNovoCodigo()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        var primeira = await (await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas()))
            .Content.ReadFromJsonAsync<CriarMedidasResponse>();
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"{Base}/me/medidas")).StatusCode);

        var segunda = await client.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas());

        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        var nova = await segunda.Content.ReadFromJsonAsync<CriarMedidasResponse>();
        Assert.NotEqual(primeira!.Codigo, nova!.Codigo);
    }

    [Fact]
    public async Task ExcluirMedidas_SemMedidasCadastradas_Retorna404()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        var resposta = await client.DeleteAsync($"{Base}/me/medidas");

        await ExigirProblemaAsync(resposta, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ConsultarMedidasECodigo_SemMedidasCadastradas_Retorna404()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);

        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/medidas"), HttpStatusCode.NotFound);
        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/codigo"), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UsuariosDiferentes_RecebemCodigosDiferentes_ENaoVeemOsDadosUmDoOutro()
    {
        var (ana, _, _) = await CriarUsuarioAutenticadoAsync(factory, "Ana");
        var (bia, _, _) = await CriarUsuarioAutenticadoAsync(factory, "Bia");

        var codigoAna = (await (await ana.PostAsJsonAsync($"{Base}/me/medidas", MedidasValidas()))
            .Content.ReadFromJsonAsync<CriarMedidasResponse>())!.Codigo;

        // Bia ainda não cadastrou nada: não enxerga as medidas nem o código da Ana
        await ExigirProblemaAsync(await bia.GetAsync($"{Base}/me/medidas"), HttpStatusCode.NotFound);
        await ExigirProblemaAsync(await bia.GetAsync($"{Base}/me/codigo"), HttpStatusCode.NotFound);

        var medidasBia = new { busto = 80.0, torax = 78.0, cintura = 64.0, quadril = 90.0, coxa = 50.0, numeroCalcado = 36.0 };
        var codigoBia = (await (await bia.PostAsJsonAsync($"{Base}/me/medidas", medidasBia))
            .Content.ReadFromJsonAsync<CriarMedidasResponse>())!.Codigo;

        Assert.NotEqual(codigoAna, codigoBia);

        var publicaAna = await ana.GetFromJsonAsync<MedidasResponse>($"{Base}/me/medidas");
        var publicaBia = await bia.GetFromJsonAsync<MedidasResponse>($"{Base}/me/medidas");
        Assert.Equal(92.0m, publicaAna!.Busto);
        Assert.Equal(80.0m, publicaBia!.Busto);
    }
}
