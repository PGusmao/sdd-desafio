using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>Quantidade de diárias (RN-008) e dias de viagem (RN-009).</summary>
public static partial class CalendarioViagem
{
    /// <summary>
    /// Lê a quantidade de diárias da descrição de uma hospedagem (RN-008), com o padrão e o algoritmo
    /// do plano 4.1. Sem nenhuma ocorrência (<c>diária</c>, <c>noite</c>, <c>pernoite</c> ou
    /// <c>diariamente</c> precedida de número inteiro) vale 1. Havendo ocorrências, só valem as de 1 até
    /// os dias do período (zero, negativo e acima disso, inclusive estouro de <see cref="int"/>, são
    /// descartadas) e vale a maior. Havendo ocorrências e nenhuma valendo, devolve <c>null</c>: a
    /// quantidade é inválida.
    /// </summary>
    public static int? ExtrairDiarias(string descricao, Periodo periodo)
    {
        ArgumentNullException.ThrowIfNull(descricao);
        ArgumentNullException.ThrowIfNull(periodo);

        var texto = RemoverAcentos(descricao).ToLowerInvariant();
        var ocorrencias = PadraoDiarias().Matches(texto);
        if (ocorrencias.Count == 0)
        {
            return 1;
        }

        var diasDoPeriodo = periodo.Fim.DayNumber - periodo.Inicio.DayNumber + 1;
        int? maior = null;
        foreach (Match ocorrencia in ocorrencias)
        {
            var valor = ValorDaOcorrencia(ocorrencia);
            if (valor >= 1 && valor <= diasDoPeriodo && (maior is null || valor > maior))
            {
                maior = valor;
            }
        }

        return maior;
    }

    /// <summary>
    /// Apura os dias de viagem (RN-009): para cada hospedagem com valor positivo, data dentro do período,
    /// quantidade de diárias válida (RN-008) e que não seja cópia (RN-006), as datas de D até D+N
    /// inclusive (check-in ao check-out), com N vindo de <see cref="ExtrairDiarias"/>. A falta de nota
    /// fiscal não impede a comprovação (AMB-009); o check-out pode passar de <c>fim</c> do período.
    /// </summary>
    /// <param name="despesas">Despesas normalizadas (RN-001 e RN-002).</param>
    /// <param name="duplicatasMantidas">Cópias de <see cref="ResolvedorDuplicatas.Resolver"/>: id da cópia → id da mantida.</param>
    /// <param name="periodo">Período de apuração.</param>
    /// <param name="vigencia">
    /// Primeiro dia da política (RN-015, DT-012): hospedagem de data anterior não comprova viagem. Sem valor,
    /// não há corte. A hospedagem sem valor em BRL (moeda sem taxa, RN-014) também não comprova.
    /// </param>
    public static IReadOnlySet<DateOnly> ApurarDiasDeViagem(
        IReadOnlyList<DespesaNormalizada> despesas,
        IReadOnlyDictionary<string, string> duplicatasMantidas,
        Periodo periodo,
        DateOnly? vigencia = null)
    {
        ArgumentNullException.ThrowIfNull(despesas);
        ArgumentNullException.ThrowIfNull(duplicatasMantidas);
        ArgumentNullException.ThrowIfNull(periodo);

        var dias = new HashSet<DateOnly>();
        foreach (var item in despesas)
        {
            var data = item.Despesa.Data;
            if (!CategoriasPolitica.EhHospedagem(item.CategoriaPadronizada)
                || item.ValorArredondado is not > 0
                || data < periodo.Inicio
                || data > periodo.Fim
                || (vigencia is { } inicioVigencia && data < inicioVigencia)
                || duplicatasMantidas.ContainsKey(item.Despesa.Id))
            {
                continue;
            }

            if (ExtrairDiarias(item.Despesa.Descricao, periodo) is not { } diarias)
            {
                continue;
            }

            for (var deslocamento = 0; deslocamento <= diarias; deslocamento++)
            {
                dias.Add(data.AddDays(deslocamento));
            }
        }

        return dias;
    }

    // Passo 2 do algoritmo do plano 4.1: com sinal, negativo mesmo que o número estoure; sem sinal, o
    // número lido, e int.MaxValue se não couber em int.
    private static int ValorDaOcorrencia(Match ocorrencia)
    {
        if (ocorrencia.Groups["sinal"].Success)
        {
            return -1;
        }

        return int.TryParse(ocorrencia.Groups["numero"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var numero)
            ? numero
            : int.MaxValue;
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
        @"(?:(?<![\p{L}\p{N}])(?<sinal>-))?(?<![\p{L}\p{N}])(?<![0-9][.,])(?<numero>[0-9]+)\s*(?:diarias?|noites?|pernoites?|diariamente)(?![\p{L}\p{N}])",
        RegexOptions.CultureInvariant)]
    private static partial Regex PadraoDiarias();
}
