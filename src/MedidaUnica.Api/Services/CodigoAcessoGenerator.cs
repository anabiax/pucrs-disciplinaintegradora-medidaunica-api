using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace MedidaUnica.Api.Services;

public interface ICodigoAcessoGenerator
{
    /// <summary>Gera um código no formato MU-XXXX-XXXX.</summary>
    string Gerar();
}

public sealed class CodigoAcessoGenerator : ICodigoAcessoGenerator
{
    /// <summary>31 símbolos: dígitos 2–9 e letras A–Z sem I, L e O (evita confusão com 1 e 0).</summary>
    public const string Alfabeto = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

    private const string Prefixo = "MU";
    private const int TamanhoAleatorio = 8;

    private static readonly Regex Formato = new(
        @"^MU-[A-HJKMNP-Z2-9]{4}-[A-HJKMNP-Z2-9]{4}\z",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static bool FormatoValido(string? codigo) => codigo is not null && Formato.IsMatch(codigo);

    public string Gerar()
    {
        Span<char> simbolos = stackalloc char[TamanhoAleatorio];
        for (var i = 0; i < simbolos.Length; i++)
        {
            // GetInt32 usa gerador criptográfico e é livre de viés de módulo.
            simbolos[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
        }

        return $"{Prefixo}-{new string(simbolos[..4])}-{new string(simbolos[4..])}";
    }
}
