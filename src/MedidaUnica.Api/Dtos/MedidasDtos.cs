using System.ComponentModel.DataAnnotations;
using MedidaUnica.Api.Validation;

namespace MedidaUnica.Api.Dtos;

/// <summary>Medidas em centímetros (uma casa decimal) e número do calçado (numeração brasileira, passo de 0,5).</summary>
public class MedidasRequest
{
    /// <example>92.0</example>
    [Display(Name = "busto")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "30", "200", ErrorMessage = Mensagens.Faixa)]
    [CasasDecimais(1)]
    public decimal? Busto { get; init; }

    /// <example>88.0</example>
    [Display(Name = "tórax")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "30", "200", ErrorMessage = Mensagens.Faixa)]
    [CasasDecimais(1)]
    public decimal? Torax { get; init; }

    /// <example>74.0</example>
    [Display(Name = "cintura")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "30", "200", ErrorMessage = Mensagens.Faixa)]
    [CasasDecimais(1)]
    public decimal? Cintura { get; init; }

    /// <example>100.5</example>
    [Display(Name = "quadril")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "30", "200", ErrorMessage = Mensagens.Faixa)]
    [CasasDecimais(1)]
    public decimal? Quadril { get; init; }

    /// <example>58.0</example>
    [Display(Name = "coxa")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "20", "100", ErrorMessage = Mensagens.Faixa)]
    [CasasDecimais(1)]
    public decimal? Coxa { get; init; }

    /// <example>37.5</example>
    [Display(Name = "número do calçado")]
    [Required(ErrorMessage = Mensagens.Obrigatorio)]
    [Range(typeof(decimal), "20", "52", ErrorMessage = Mensagens.Faixa)]
    [MultiploDe(0.5)]
    public decimal? NumeroCalcado { get; init; }
}

/// <summary>Medidas do usuário logado.</summary>
public record MedidasResponse(
    decimal Busto,
    decimal Torax,
    decimal Cintura,
    decimal Quadril,
    decimal Coxa,
    decimal NumeroCalcado,
    string Unidade,
    DateTimeOffset CriadoEm,
    DateTimeOffset AtualizadoEm);

public record CriarMedidasResponse(MedidasResponse Medidas, string Codigo);

public record CodigoResponse(string Codigo, DateTimeOffset CriadoEm);

/// <summary>Resposta da API pública: nunca contém nome, e-mail nem identificadores do usuário.</summary>
public record MedidasPublicasResponse(
    decimal Busto,
    decimal Torax,
    decimal Cintura,
    decimal Quadril,
    decimal Coxa,
    decimal NumeroCalcado,
    string Unidade,
    DateTimeOffset AtualizadoEm);
