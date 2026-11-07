using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MedidaUnica.Api.Validation;

/// <summary>Aceita no máximo N casas decimais (RN02: medidas com 1 casa decimal).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class CasasDecimaisAttribute : ValidationAttribute
{
    public int Maximo { get; }

    public CasasDecimaisAttribute(int maximo)
    {
        Maximo = maximo;
        ErrorMessage = "O campo {0} aceita no máximo {1} casa decimal.";
    }

    public override string FormatErrorMessage(string name) =>
        string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, Maximo);

    public override bool IsValid(object? value) =>
        value is null || (value is decimal d && d == decimal.Round(d, Maximo));
}
