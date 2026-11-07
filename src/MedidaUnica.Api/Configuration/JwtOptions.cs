using System.ComponentModel.DataAnnotations;

namespace MedidaUnica.Api.Configuration;

public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    [Required(ErrorMessage = "Configure Jwt:Key (user-secrets ou variável de ambiente Jwt__Key).")]
    [MinLength(32, ErrorMessage = "Jwt:Key deve ter pelo menos 32 caracteres.")]
    public string Key { get; set; } = string.Empty;

    [Required(ErrorMessage = "Configure Jwt:Issuer.")]
    public string Issuer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Configure Jwt:Audience.")]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Jwt:ExpirationMinutes deve estar entre 1 e 1440.")]
    public int ExpirationMinutes { get; set; } = 60;
}
