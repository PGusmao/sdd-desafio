using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class ConversorMoedaTests
{
    // Envelope-02/cambio.json (USD e EUR por dia de cotação).
    private static readonly TabelaCambio Tabela = Montar(
        ("2026-07-13", 5.42m, 5.91m), ("2026-07-14", 5.44m, 5.93m), ("2026-07-15", 5.39m, 5.88m),
        ("2026-07-16", 5.41m, 5.90m), ("2026-07-17", 5.47m, 5.96m), ("2026-07-20", 5.50m, 6.01m),
        ("2026-07-21", 5.48m, 5.99m));

    private static TabelaCambio Montar(params (string Dia, decimal Usd, decimal Eur)[] dias) =>
        new(dias.ToDictionary(
            d => DateOnly.Parse(d.Dia),
            d => (IReadOnlyDictionary<string, decimal>)new Dictionary<string, decimal> { ["USD"] = d.Usd, ["EUR"] = d.Eur }));

    private static DespesaNormalizada Converter(string data, decimal valor, string moeda, TabelaCambio? tabela = null)
    {
        var despesa = new Despesa("d", DateOnly.Parse(data), "alimentacao", "Despesa", "Fornecedor", valor, true, moeda);
        return ConversorMoeda.Converter(Normalizador.Normalizar(despesa, 0), tabela ?? Tabela);
    }

    [Fact]
    public void RN014_TaxaDoProprioDia()
    {
        var r = Converter("2026-07-14", 22.00m, "EUR");

        Assert.Equal(130.46m, r.ValorArredondado);
        Assert.Equal(5.93m, r.Taxa);
        Assert.Equal(new DateOnly(2026, 7, 14), r.DataTaxa);
        Assert.Equal(22.00m, r.ValorOriginal);
    }

    [Fact]
    public void RN014_DiaSemCotacao_UsaAUltimaAnterior()
    {
        var r = Converter("2026-07-18", 30.00m, "EUR");

        Assert.Equal(178.80m, r.ValorArredondado);
        Assert.Equal(5.96m, r.Taxa);
        Assert.Equal(new DateOnly(2026, 7, 17), r.DataTaxa);
    }

    [Fact]
    public void RN014_MoedaForaDaTabela_SemTaxa()
    {
        var r = Converter("2026-07-15", 55.00m, "GBP");

        Assert.Null(r.ValorArredondado);
        Assert.Null(r.Taxa);
        Assert.Null(r.DataTaxa);
    }

    [Fact]
    public void RN014_AntesDaPrimeiraCotacao_SemTaxa()
    {
        var r = Converter("2026-07-10", 10.00m, "USD");

        Assert.Null(r.ValorArredondado);
        Assert.Null(r.Taxa);
        Assert.Null(r.DataTaxa);
    }

    [Fact]
    public void RN014_Brl_NaoConverte()
    {
        var r = Converter("2026-07-14", 45.50m, "BRL");

        Assert.Equal(45.50m, r.ValorArredondado);
        Assert.Null(r.Taxa);
        Assert.Null(r.DataTaxa);
    }

    [Fact]
    public void RN014_MoedaMinuscula_Aceita()
    {
        var r = Converter("2026-07-14", 22.00m, "eur");

        Assert.Equal(130.46m, r.ValorArredondado);
        Assert.Equal(new DateOnly(2026, 7, 14), r.DataTaxa);
    }

    [Fact]
    public void RN001_Conversao_ArredondaUmaVez()
    {
        // 0,01 USD × 5,50 = 0,055 → 0,06 (metade para cima).
        var r = Converter("2026-07-20", 0.01m, "USD");

        Assert.Equal(0.06m, r.ValorArredondado);
    }

    [Fact]
    public void RN014_CotacaoPorMoeda()
    {
        // Dia 14 tem USD e não tem EUR; o EUR vem do dia 13, mesmo que o dia 14 exista para o USD.
        var tabela = new TabelaCambio(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
        {
            [new DateOnly(2026, 7, 13)] = new Dictionary<string, decimal> { ["USD"] = 5.42m, ["EUR"] = 5.91m },
            [new DateOnly(2026, 7, 14)] = new Dictionary<string, decimal> { ["USD"] = 5.44m },
        });

        var r = Converter("2026-07-14", 10.00m, "EUR", tabela);

        Assert.Equal(59.10m, r.ValorArredondado);
        Assert.Equal(5.91m, r.Taxa);
        Assert.Equal(new DateOnly(2026, 7, 13), r.DataTaxa);
    }
}
