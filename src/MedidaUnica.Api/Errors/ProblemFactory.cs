using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MedidaUnica.Api.Errors;

/// <summary>Cria respostas de erro no padrão ProblemDetails (RFC 7807 / RFC 9457) em português.</summary>
public static class ProblemFactory
{
    public const string ContentType = "application/problem+json";

    public static ProblemDetails Criar(HttpContext context, int status, string titulo, string detalhe)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe,
            Type = TipoDoStatus(status),
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
        return problem;
    }

    public static ValidationProblemDetails CriarValidacao(
        HttpContext context, IDictionary<string, string[]> erros, string detalhe = "Um ou mais campos são inválidos.")
    {
        var problem = new ValidationProblemDetails(erros)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Dados inválidos",
            Detail = detalhe,
            Type = TipoDoStatus(StatusCodes.Status400BadRequest),
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
        return problem;
    }

    public static async Task EscreverAsync(HttpContext context, ProblemDetails problem, CancellationToken ct = default)
    {
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        // Usa o tipo em tempo de execução para que ValidationProblemDetails inclua "errors".
        await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: ContentType, cancellationToken: ct);
    }

    private static string TipoDoStatus(int status) => status switch
    {
        400 => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
        401 => "https://tools.ietf.org/html/rfc9110#section-15.5.2",
        404 => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
        409 => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
        _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1"
    };
}
