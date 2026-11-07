using MedidaUnica.Api.Auth;
using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedidaUnica.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
[Tags("Autenticação")]
public class AuthController(IAuthService auth) : ControllerBase
{
    /// <summary>Cadastra um novo usuário (RF01).</summary>
    [HttpPost("cadastro")]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Cadastro(CadastroRequest request, CancellationToken ct)
    {
        var usuario = await auth.CadastrarAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    /// <summary>Autentica por e-mail e senha e retorna o token JWT (RF02).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct) =>
        await auth.LoginAsync(request, ct);

    /// <summary>Encerra a sessão: o token atual deixa de ser aceito (RF03).</summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public IActionResult Logout()
    {
        auth.Logout(User.ObterJti(), User.ObterExpiracao());
        return NoContent();
    }
}
