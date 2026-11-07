using System.Text;
using MedidaUnica.Api.Errors;
using MedidaUnica.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MedidaUnica.Api.Configuration;

/// <summary>Configura o JWT Bearer a partir de <see cref="JwtOptions"/> (lidas só quando necessárias).</summary>
public sealed class ConfigureJwtBearerOptions(IOptions<JwtOptions> jwtOptions) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme) return;

        var jwt = jwtOptions.Value;

        options.MapInboundClaims = false; // mantém os nomes originais: sub, jti, exp...
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero, // expira exatamente no horário do token
            NameClaimType = JwtRegisteredClaimNames.Sub
        };

        options.Events = new JwtBearerEvents
        {
            // Logout (RF03): rejeita tokens cujo jti está na denylist.
            OnTokenValidated = context =>
            {
                var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                var denylist = context.HttpContext.RequestServices.GetRequiredService<ITokenDenylist>();

                if (jti is null || denylist.EstaRevogado(jti))
                    context.Fail("Token encerrado.");

                return Task.CompletedTask;
            },

            // Token ausente, inválido, expirado ou encerrado: 401 no padrão ProblemDetails.
            OnChallenge = async context =>
            {
                context.HandleResponse();
                var problem = ProblemFactory.Criar(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    "Não autorizado",
                    "Token de acesso ausente, inválido, expirado ou encerrado. Faça login novamente.");
                await ProblemFactory.EscreverAsync(context.HttpContext, problem, context.HttpContext.RequestAborted);
            }
        };
    }

    public void Configure(JwtBearerOptions options) => Configure(Options.DefaultName, options);
}
