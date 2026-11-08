using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using static MedidaUnica.Tests.Integration.ApiHelper;

namespace MedidaUnica.Tests.Integration;

public class AutenticacaoTests(MedidaUnicaFactory factory) : IClassFixture<MedidaUnicaFactory>
{
    [Fact]
    public async Task Cadastro_ComEmailDuplicado_Retorna409()
    {
        var client = factory.CreateClient();
        var email = EmailUnico();
        await CadastrarAsync(client, email);

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/cadastro", CadastroValido(email));

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.Conflict);
        Assert.Contains("e-mail", problema.GetProperty("detail").GetString()!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Cadastro_EmailDuplicadoComOutraCaixa_Retorna409()
    {
        // o e-mail é normalizado em minúsculas
        var client = factory.CreateClient();
        var email = EmailUnico();
        await CadastrarAsync(client, email);

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/cadastro", CadastroValido(email.ToUpperInvariant()));

        await ExigirProblemaAsync(resposta, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Cadastro_EmailEmMaiusculas_PermiteLoginEmMinusculas()
    {
        var client = factory.CreateClient();
        var email = EmailUnico();
        await CadastrarAsync(client, email.ToUpperInvariant());

        var login = await LoginAsync(client, email);

        Assert.False(string.IsNullOrWhiteSpace(login.Token));
    }

    [Fact]
    public async Task Cadastro_ComDadosInvalidos_Retorna400ComErrosPorCampo()
    {
        var client = factory.CreateClient();

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/cadastro",
            new { nome = "", email = "isto-nao-e-um-email", senha = "curta" });

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "nome"));
        Assert.True(TemErroNoCampo(problema, "email"));
        Assert.True(TemErroNoCampo(problema, "senha"));
        Assert.Contains("8", ErrosDoCampo(problema, "senha")[0]);
    }

    [Fact]
    public async Task Login_ComSenhaIncorreta_Retorna401()
    {
        var client = factory.CreateClient();
        var email = EmailUnico();
        await CadastrarAsync(client, email);

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/login", new { email, senha = "senhaErrada999" });

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.Unauthorized);
        Assert.Equal("E-mail ou senha incorretos.", problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Login_ComEmailInexistente_Retorna401ComMesmaMensagem()
    {
        var client = factory.CreateClient();

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/login",
            new { email = EmailUnico(), senha = MedidaUnicaFactory.SenhaPadrao });

        // a mensagem não revela se o e-mail existe ou se a senha é que está errada
        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.Unauthorized);
        Assert.Equal("E-mail ou senha incorretos.", problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Login_SemCampos_Retorna400()
    {
        var client = factory.CreateClient();

        var resposta = await client.PostAsJsonAsync($"{Base}/auth/login", new { });

        var problema = await ExigirProblemaAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(TemErroNoCampo(problema, "email"));
        Assert.True(TemErroNoCampo(problema, "senha"));
    }

    [Theory]
    [InlineData("GET", "/me/medidas")]
    [InlineData("POST", "/me/medidas")]
    [InlineData("DELETE", "/me/medidas")]
    [InlineData("GET", "/me/codigo")]
    [InlineData("POST", "/auth/logout")]
    public async Task RotaProtegida_SemToken_Retorna401(string metodo, string rota)
    {
        var client = factory.CreateClient();

        var resposta = await client.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), $"{Base}{rota}"));

        await ExigirProblemaAsync(resposta, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RotaProtegida_ComTokenInvalido_Retorna401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "isto.nao.e-um-jwt");

        var resposta = await client.GetAsync($"{Base}/me/medidas");

        await ExigirProblemaAsync(resposta, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_Retorna204_EOTokenPassaAserRejeitado()
    {
        var (client, _, _) = await CriarUsuarioAutenticadoAsync(factory);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{Base}/me/medidas")).StatusCode); // token vale: chega à regra de negócio

        var logout = await client.PostAsync($"{Base}/auth/logout", content: null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        // depois do logout, o mesmo token deixa de funcionar em qualquer rota protegida
        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/medidas"), HttpStatusCode.Unauthorized);
        await ExigirProblemaAsync(await client.GetAsync($"{Base}/me/codigo"), HttpStatusCode.Unauthorized);
        await ExigirProblemaAsync(await client.PostAsync($"{Base}/auth/logout", content: null), HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_InvalidaSomenteOTokenEncerrado()
    {
        var email = EmailUnico();
        var anonimo = factory.CreateClient();
        await CadastrarAsync(anonimo, email);

        var tokenA = (await LoginAsync(anonimo, email)).Token;
        var tokenB = (await LoginAsync(anonimo, email)).Token;
        Assert.NotEqual(tokenA, tokenB); // cada login gera um jti próprio

        var clienteA = factory.CreateClient();
        clienteA.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenA);
        var clienteB = factory.CreateClient();
        clienteB.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenB);

        Assert.Equal(HttpStatusCode.NoContent, (await clienteA.PostAsync($"{Base}/auth/logout", content: null)).StatusCode);

        await ExigirProblemaAsync(await clienteA.GetAsync($"{Base}/me/medidas"), HttpStatusCode.Unauthorized);
        Assert.Equal(HttpStatusCode.NotFound, (await clienteB.GetAsync($"{Base}/me/medidas")).StatusCode); // sessão B continua válida
    }
}
