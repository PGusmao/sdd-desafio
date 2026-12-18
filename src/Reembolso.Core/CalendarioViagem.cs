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

    /// <summary>
    /// Apura os dias de viagem (RN-009): para cada hospedagem com valor positivo, data dentro do período
    /// e que não seja cópia (RN-006), as datas de D até D+N inclusive (check-in ao check-out), com N
    /// vindo de <see cref="ExtrairDiarias"/>. A falta de nota fiscal não impede a comprovação (AMB-009);
    /// o check-out pode passar de <c>fim</c> do período.
    /// </summary>
    /// <param name="despesas">Despesas normalizadas (RN-001 e RN-002).</param>
    /// <param name="duplicatasMantidas">Resultado de <see cref="ResolvedorDuplicatas.Resolver"/>: id da cópia → id da mantida.</param>
    /// <param name="periodo">Período de apuração.</param>
    public static IReadOnlySet<DateOnly> ApurarDiasDeViagem(
        IReadOnlyList<DespesaNormalizada> despesas,
        IReadOnlyDictionary<string, string> duplicatasMantidas,
        Periodo periodo)
    {
        ArgumentNullException.ThrowIfNull(despesas);
        ArgumentNullException.ThrowIfNull(duplicatasMantidas);
        ArgumentNullException.ThrowIfNull(periodo);

        var dias = new HashSet<DateOnly>();
        foreach (var item in despesas)
        {
            var data = item.Despesa.Data;
            if (CategoriasPolitica.Reconhecer(item.CategoriaPadronizada) != CategoriaPolitica.Hospedagem
                || item.ValorArredondado <= 0
                || data < periodo.Inicio
                || data > periodo.Fim
                || duplicatasMantidas.ContainsKey(item.Despesa.Id))
            {
                continue;
            }

            var diarias = ExtrairDiarias(item.Despesa.Descricao, periodo);
            for (var deslocamento = 0; deslocamento <= diarias; deslocamento++)
            {
                dias.Add(data.AddDays(deslocamento));
            }
        }

        return dias;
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
