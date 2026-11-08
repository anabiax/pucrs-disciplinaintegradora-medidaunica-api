using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MedidaUnica.Api.Dtos;

namespace MedidaUnica.Tests.Integration;

internal static class ApiHelper
{
    public const string Base = "/api/v1";

    public static string EmailUnico() => $"usuario-{Guid.NewGuid():N}@teste.com";

    public static object CadastroValido(string email, string nome = "Ana Beatriz dos Santos") =>
        new { nome, email, senha = MedidaUnicaFactory.SenhaPadrao };

    public static object MedidasValidas() =>
        new { busto = 92.0, torax = 88.0, cintura = 74.0, quadril = 100.5, coxa = 58.0, numeroCalcado = 37.5 };

    public static async Task CadastrarAsync(HttpClient client, string email, string nome = "Ana Beatriz dos Santos")
    {
        var resposta = await client.PostAsJsonAsync($"{Base}/auth/cadastro", CadastroValido(email, nome));
        Assert.Equal(System.Net.HttpStatusCode.Created, resposta.StatusCode);
    }

    public static async Task<LoginResponse> LoginAsync(HttpClient client, string email, string senha = MedidaUnicaFactory.SenhaPadrao)
    {
        var resposta = await client.PostAsJsonAsync($"{Base}/auth/login", new { email, senha });
        Assert.Equal(System.Net.HttpStatusCode.OK, resposta.StatusCode);
        var login = await resposta.Content.ReadFromJsonAsync<LoginResponse>();
        return Assert.IsType<LoginResponse>(login);
    }

    /// <summary>Cria um usuário novo e devolve um cliente HTTP já autenticado (e o e-mail usado).</summary>
    public static async Task<(HttpClient Client, string Email, string Token)> CriarUsuarioAutenticadoAsync(
        MedidaUnicaFactory factory, string nome = "Ana Beatriz dos Santos")
    {
        var email = EmailUnico();
        var anonimo = factory.CreateClient();
        await CadastrarAsync(anonimo, email, nome);
        var login = await LoginAsync(anonimo, email);

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        return (client, email, login.Token);
    }

    public static async Task<JsonElement> LerJsonAsync(HttpResponseMessage resposta) =>
        (await resposta.Content.ReadFromJsonAsync<JsonElement>());

    /// <summary>Confere que a resposta é um ProblemDetails com o status esperado.</summary>
    public static async Task<JsonElement> ExigirProblemaAsync(HttpResponseMessage resposta, System.Net.HttpStatusCode status)
    {
        Assert.Equal(status, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await LerJsonAsync(resposta);
        Assert.Equal((int)status, problema.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(problema.GetProperty("title").GetString()));
        return problema;
    }

    public static string[] ErrosDoCampo(JsonElement problema, string campo) =>
        problema.GetProperty("errors").GetProperty(campo).EnumerateArray().Select(e => e.GetString()!).ToArray();

    public static bool TemErroNoCampo(JsonElement problema, string campo) =>
        problema.TryGetProperty("errors", out var erros) && erros.TryGetProperty(campo, out _);
}
