using MedidaUnica.Api.Auth;
using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedidaUnica.Api.Controllers;

/// <summary>Medidas e código do usuário logado.</summary>
[ApiController]
[Route("api/v1/me")]
[Authorize]
[Produces("application/json")]
[Tags("Minhas medidas e código")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public class MeController(IMedidaService medidas) : ControllerBase
{
    /// <summary>Salva as medidas e gera o código de acesso (RF04, RF05, RF08).</summary>
    [HttpPost("medidas")]
    [ProducesResponseType<CriarMedidasResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> CriarMedidas(MedidasRequest request, CancellationToken ct)
    {
        var resposta = await medidas.CriarAsync(User.ObterUsuarioId(), request, ct);
        return CreatedAtAction(nameof(ObterMedidas), null, resposta);
    }

    /// <summary>Retorna as medidas do usuário logado (RF06).</summary>
    [HttpGet("medidas")]
    [ProducesResponseType<MedidasResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<MedidasResponse>> ObterMedidas(CancellationToken ct) =>
        await medidas.ObterAsync(User.ObterUsuarioId(), ct);

    /// <summary>Exclui definitivamente as medidas e o código de acesso (RF07).</summary>
    [HttpDelete("medidas")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> ExcluirMedidas(CancellationToken ct)
    {
        await medidas.ExcluirAsync(User.ObterUsuarioId(), ct);
        return NoContent();
    }

    /// <summary>Retorna o código de acesso do usuário logado (RF09). A cópia é feita pelo front-end.</summary>
    [HttpGet("codigo")]
    [ProducesResponseType<CodigoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CodigoResponse>> ObterCodigo(CancellationToken ct) =>
        await medidas.ObterCodigoAsync(User.ObterUsuarioId(), ct);
}
