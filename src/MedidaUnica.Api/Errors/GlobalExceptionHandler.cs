using Microsoft.AspNetCore.Diagnostics;

namespace MedidaUnica.Api.Errors;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case ValidacaoException validacao:
                await ProblemFactory.EscreverAsync(httpContext,
                    ProblemFactory.CriarValidacao(httpContext, validacao.Erros.ToDictionary(e => e.Key, e => e.Value), validacao.Message),
                    cancellationToken);
                return true;

            case AppException app:
                await ProblemFactory.EscreverAsync(httpContext,
                    ProblemFactory.Criar(httpContext, app.StatusCode, app.Titulo, app.Message),
                    cancellationToken);
                return true;

            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                // O cliente desistiu da requisição; não há o que responder.
                return true;

            default:
                logger.LogError(exception, "Erro não tratado em {Metodo} {Caminho}", httpContext.Request.Method, httpContext.Request.Path);
                await ProblemFactory.EscreverAsync(httpContext,
                    ProblemFactory.Criar(httpContext, StatusCodes.Status500InternalServerError,
                        "Erro interno", "Ocorreu um erro inesperado. Tente novamente mais tarde."),
                    cancellationToken);
                return true;
        }
    }
}
