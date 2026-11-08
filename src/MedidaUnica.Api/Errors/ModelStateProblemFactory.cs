using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MedidaUnica.Api.Errors;

/// <summary>Converte erros de validação do [ApiController] em ProblemDetails com a lista de erros por campo.</summary>
public static class ModelStateProblemFactory
{
    private const string MensagemCorpo = "O corpo da requisição está ausente ou não é um JSON válido.";
    private const string MensagemFormato = "Valor ausente, em formato inválido ou de tipo incorreto.";

    public static IActionResult Criar(ActionContext context)
    {
        var erros = new Dictionary<string, string[]>();

        foreach (var (chave, entrada) in context.ModelState)
        {
            if (entrada.Errors.Count == 0) continue;

            var campo = NormalizarCampo(chave);
            var mensagens = entrada.Errors
                .Select(e => MensagemDe(campo, e))
                .Distinct()
                .ToArray();

            erros[campo] = erros.TryGetValue(campo, out var existentes)
                ? existentes.Concat(mensagens).Distinct().ToArray()
                : mensagens;
        }

        var problem = ProblemFactory.CriarValidacao(context.HttpContext, erros);
        return new JsonResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentType = ProblemFactory.ContentType
        };
    }

    private static string MensagemDe(string campo, ModelError erro)
    {
        // Erros de conversão do System.Text.Json chegam em inglês, com detalhes técnicos.
        if (erro.Exception is not null ||
            erro.ErrorMessage?.Contains("converted", StringComparison.OrdinalIgnoreCase) == true)
            return campo == "corpo" ? MensagemCorpo : MensagemFormato;
        if (string.IsNullOrWhiteSpace(erro.ErrorMessage))
            return campo == "corpo" ? MensagemCorpo : "Valor inválido.";
        return campo == "corpo" ? MensagemCorpo : erro.ErrorMessage;
    }

    private static string NormalizarCampo(string chave)
    {
        var campo = chave.StartsWith("$.", StringComparison.Ordinal) ? chave[2..] : chave;
        if (campo is "" or "$" or "request") return "corpo";
        return char.ToLowerInvariant(campo[0]) + campo[1..];
    }
}
