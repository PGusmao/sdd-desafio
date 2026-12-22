using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>RN-001 (arredondamento) e RN-002 (padronização de texto), aplicadas antes de qualquer outra regra.</summary>
public static partial class Normalizador
{
    /// <summary>Arredonda para centavos, metade para cima (RN-001).</summary>
    public static decimal ArredondarValor(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Padroniza um texto (RN-002): sem acentos e em minúsculas; cada sequência de caracteres que
    /// não são letra nem dígito vira um único <c>_</c>; as das pontas são descartadas. Serve à
    /// categoria e à chave de comparação do fornecedor (RN-006); não altera o texto original.
    /// </summary>
    public static string PadronizarTexto(string texto)
    {
        ArgumentNullException.ThrowIfNull(texto);

        var semAcento = RemoverAcentos(texto).ToLowerInvariant();
        return SequenciaNaoAlfanumerica().Replace(semAcento, "_").Trim('_');
    }

    public static DespesaNormalizada Normalizar(Despesa despesa, int posicao)
    {
        ArgumentNullException.ThrowIfNull(despesa);

        // Em BRL o valor original já é o valor em reais; em outra moeda, o ConversorMoeda (RN-014) o preenche.
        var valorOriginal = ArredondarValor(despesa.Valor);
        var emBrl = string.Equals(despesa.Moeda, "BRL", StringComparison.OrdinalIgnoreCase);

        return new DespesaNormalizada(
            despesa,
            PadronizarTexto(despesa.Categoria),
            valorOriginal,
            emBrl ? valorOriginal : null,
            null,
            null,
            posicao);
    }

    /// <summary>Normaliza todas as despesas, mantendo a ordem da entrada.</summary>
    public static IReadOnlyList<DespesaNormalizada> Normalizar(IReadOnlyList<Despesa> despesas)
    {
        ArgumentNullException.ThrowIfNull(despesas);

        return despesas.Select(Normalizar).ToList();
    }

    private static string RemoverAcentos(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(decomposto.Length);
        foreach (var caractere in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(caractere);
            }
        }

        return resultado.ToString();
    }

    [GeneratedRegex(@"[^\p{L}\p{N}]+", RegexOptions.CultureInvariant)]
    private static partial Regex SequenciaNaoAlfanumerica();
}
