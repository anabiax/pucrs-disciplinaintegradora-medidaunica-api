using System.Security.Claims;
using System.Text;
using MedidaUnica.Api.Configuration;
using MedidaUnica.Api.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MedidaUnica.Api.Services;

public record TokenEmitido(string Token, DateTimeOffset ExpiraEm);

public interface ITokenService
{
    TokenEmitido Emitir(Usuario usuario);
}

public sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider time) : ITokenService
{
    public TokenEmitido Emitir(Usuario usuario)
    {
        var jwt = options.Value;
        var agora = time.GetUtcNow();
        var expiraEm = agora.AddMinutes(jwt.ExpirationMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expiraEm.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                // O jti identifica o token individualmente; é o que o logout coloca na denylist.
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email)
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenEmitido(token, expiraEm);
    }
}
