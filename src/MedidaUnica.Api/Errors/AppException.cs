namespace MedidaUnica.Api.Errors;

/// <summary>Erro de negócio com status HTTP associado; convertido em ProblemDetails pelo <see cref="GlobalExceptionHandler"/>.</summary>
public abstract class AppException(string message, int statusCode, string titulo) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Titulo { get; } = titulo;
}

public sealed class NotFoundException(string message)
    : AppException(message, StatusCodes.Status404NotFound, "Recurso não encontrado");

public sealed class ConflictException(string message)
    : AppException(message, StatusCodes.Status409Conflict, "Conflito");

public sealed class UnauthorizedException(string message)
    : AppException(message, StatusCodes.Status401Unauthorized, "Não autorizado");

public sealed class ValidacaoException : AppException
{
    public IReadOnlyDictionary<string, string[]> Erros { get; }

    public ValidacaoException(string campo, string mensagem)
        : base(mensagem, StatusCodes.Status400BadRequest, "Dados inválidos")
    {
        Erros = new Dictionary<string, string[]> { [campo] = [mensagem] };
    }
}
