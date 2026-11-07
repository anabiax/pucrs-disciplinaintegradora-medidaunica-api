using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedidaUnica.Api.Controllers;

/// <summary>API pública para e-commerces parceiros.</summary>
[ApiController]
[Route("api/v1/medidas")]
[AllowAnonymous]
[Produces("application/json")]
[Tags("API pública (lojistas)")]
public class MedidasPublicasController(IMedidaService medidas) : ControllerBase
{
    /// <summary>
    /// Consulta as medidas pelo código de acesso (RF10). Não exige autenticação e nunca retorna
    /// nome, e-mail ou identificador do usuário.
    /// </summary>
    /// <param name="codigo" example="MU-7K3Q-9XPD">Código de acesso no formato MU-XXXX-XXXX.</param>
    [HttpGet("{codigo}")]
    [ProducesResponseType<MedidasPublicasResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<MedidasPublicasResponse>> Consultar(string codigo, CancellationToken ct) =>
        await medidas.ConsultarPorCodigoAsync(codigo, ct);
}
