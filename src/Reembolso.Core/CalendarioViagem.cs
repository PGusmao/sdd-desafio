using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>Quantidade de diárias (RN-008) e dias de viagem (RN-009).</summary>
public static partial class CalendarioViagem
{
    /// <summary>
    /// Lê a quantidade de diárias da descrição de uma hospedagem (RN-008): a primeira ocorrência de
    /// número inteiro em algarismos seguido de <c>diária</c>, <c>noite</c> ou <c>pernoite</c>
    /// (padrão do plano 4.1). Sem ocorrência, com zero ou com número maior que os dias do período
    /// (inclusive estouro de <see cref="int"/>), vale 1.
    /// </summary>
    public static int ExtrairDiarias(string descricao, Periodo periodo)
    {
        ArgumentNullException.ThrowIfNull(descricao);
        ArgumentNullException.ThrowIfNull(periodo);

        var texto = RemoverAcentos(descricao).ToLowerInvariant();
        var ocorrencia = PadraoDiarias().Match(texto);
        if (!ocorrencia.Success)
        {
            return 1;
        }

        var diasDoPeriodo = periodo.Fim.DayNumber - periodo.Inicio.DayNumber + 1;
        if (!int.TryParse(ocorrencia.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var diarias)
            || diarias == 0
            || diarias > diasDoPeriodo)
        {
            return 1;
        }

        return diarias;
    }

    // Etapa 1 do plano 4.1: decompor acentos, descartar marcas combinantes.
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

    [GeneratedRegex(
        @"(?<![\p{L}\p{N}])(?<![0-9][.,])([0-9]+)\s*(?:diarias?|noites?|pernoites?)(?![\p{L}\p{N}])",
        RegexOptions.CultureInvariant)]
    private static partial Regex PadraoDiarias();
}
