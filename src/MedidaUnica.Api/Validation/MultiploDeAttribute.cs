using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MedidaUnica.Api.Validation;

/// <summary>Valida que o valor é múltiplo do passo informado (RN03: calçado em passos de 0,5).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class MultiploDeAttribute : ValidationAttribute
{
    public double Passo { get; }

    public MultiploDeAttribute(double passo)
    {
        Passo = passo;
        ErrorMessage = "O campo {0} deve ser múltiplo de {1} (ex.: 37 ou 37,5).";
    }

    public override string FormatErrorMessage(string name) =>
        string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, Passo);

    public override bool IsValid(object? value) =>
        value is null || (value is decimal d && d % (decimal)Passo == 0m);
}
