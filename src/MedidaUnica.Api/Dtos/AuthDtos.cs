using System.ComponentModel.DataAnnotations;
using MedidaUnica.Api.Validation;

namespace MedidaUnica.Api.Dtos;

public class CadastroRequest
{
    /// <example>Ana Beatriz dos Santos</example>
    [Display(Name = "nome")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [StringLength(120, ErrorMessage = Mensagens.TamanhoMaximo)]
    public string Nome { get; init; } = string.Empty;

    /// <example>ana@email.com</example>
    [Display(Name = "e-mail")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [EmailAddress(ErrorMessage = Mensagens.EmailInvalido)]
    [StringLength(160, ErrorMessage = Mensagens.TamanhoMaximo)]
    public string Email { get; init; } = string.Empty;

    /// <summary>Mínimo de 8 caracteres (máximo de 72: limite do BCrypt).</summary>
    /// <example>senhaSegura123</example>
    [Display(Name = "senha")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [StringLength(72, MinimumLength = 8, ErrorMessage = Mensagens.Tamanho)]
    public string Senha { get; init; } = string.Empty;
}

public class LoginRequest
{
    /// <example>ana@email.com</example>
    [Display(Name = "e-mail")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    public string Email { get; init; } = string.Empty;

    /// <example>senhaSegura123</example>
    [Display(Name = "senha")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    public string Senha { get; init; } = string.Empty;
}

public record UsuarioResponse(Guid Id, string Nome, string Email, DateTimeOffset CriadoEm);

public record LoginResponse(string Token, DateTimeOffset ExpiraEm);
