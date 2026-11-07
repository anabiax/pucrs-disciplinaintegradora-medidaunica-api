using System.Security.Claims;
using MedidaUnica.Api.Errors;
using Microsoft.IdentityModel.JsonWebTokens;

namespace MedidaUnica.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid ObterUsuarioId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)
            ? id
            : throw new UnauthorizedException("Token de acesso inválido.");

    public static string ObterJti(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtRegisteredClaimNames.Jti)
            ?? throw new UnauthorizedException("Token de acesso inválido.");

    public static DateTimeOffset ObterExpiracao(this ClaimsPrincipal user) =>
        long.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Exp), out var exp)
            ? DateTimeOffset.FromUnixTimeSeconds(exp)
            : throw new UnauthorizedException("Token de acesso inválido.");
}
