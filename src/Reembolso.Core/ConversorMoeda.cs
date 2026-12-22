using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>
/// Converte a despesa para BRL (RN-014, RN-001; plano DT-011): valor × taxa da moeda na data da despesa
/// (na hospedagem, a do check-in, que é a <c>Data</c>), com uma só passagem de arredondamento. A taxa é a do
/// próprio dia, se há cotação da moeda nele; senão a da última cotação anterior daquela moeda.
/// Sem taxa, os campos de conversão ficam nulos; a recusa (<c>MOEDA_SEM_TAXA</c>) é da T-025.
/// </summary>
public static class ConversorMoeda
{
    public static DespesaNormalizada Converter(DespesaNormalizada despesa, TabelaCambio tabela)
    {
        ArgumentNullException.ThrowIfNull(despesa);
        ArgumentNullException.ThrowIfNull(tabela);

        var moeda = despesa.Despesa.Moeda;
        if (string.IsNullOrWhiteSpace(moeda) || string.Equals(moeda, "BRL", StringComparison.OrdinalIgnoreCase))
        {
            return despesa;
        }

        var cotacao = BuscarCotacao(tabela, moeda, despesa.Despesa.Data);
        if (cotacao is null)
        {
            return despesa with { ValorArredondado = null, Taxa = null, DataTaxa = null };
        }

        var (dataTaxa, taxa) = cotacao.Value;
        return despesa with
        {
            ValorArredondado = Normalizador.ArredondarValor(despesa.Despesa.Valor * taxa),
            Taxa = taxa,
            DataTaxa = dataTaxa,
        };
    }

    /// <summary>Converte todas as despesas, mantendo a ordem.</summary>
    public static IReadOnlyList<DespesaNormalizada> Converter(IReadOnlyList<DespesaNormalizada> despesas, TabelaCambio tabela)
    {
        ArgumentNullException.ThrowIfNull(despesas);
        return despesas.Select(d => Converter(d, tabela)).ToList();
    }

    private static (DateOnly Data, decimal Taxa)? BuscarCotacao(TabelaCambio tabela, string moeda, DateOnly data)
    {
        (DateOnly Data, decimal Taxa)? melhor = null;
        foreach (var (diaCotacao, taxas) in tabela.Taxas)
        {
            if (diaCotacao > data || (melhor is not null && diaCotacao <= melhor.Value.Data))
            {
                continue;
            }

            var taxa = taxas.FirstOrDefault(t => string.Equals(t.Key, moeda, StringComparison.OrdinalIgnoreCase));
            if (taxa.Key is not null)
            {
                melhor = (diaCotacao, taxa.Value);
            }
        }

        return melhor;
    }
}
