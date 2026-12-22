using System.Text.Json;
using Reembolso.Cli;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>T-029: campos de moeda por item e bloco <c>politica</c> na saída (spec 4.2, RN-013, RN-014).</summary>
public class EscritorMoedaEPoliticaTests
{
    private static readonly Periodo Periodo = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));
    private static readonly Colaborador Colaborador = new("c-1", "Fulano", "CC-1");

    private static JsonElement Item(PoliticaAplicada politica, ResultadoItem item, out JsonDocument doc)
    {
        var resultado = new Resultado(Colaborador, Periodo, politica, new Resumo(0m, 0m, 0m), [item]);
        doc = JsonDocument.Parse(EscritorResultado.Serializar(resultado));
        return doc.RootElement.GetProperty("itens")[0];
    }

    [Fact]
    public void Saida_TemMoedaValorOriginalTaxaEDataTaxa()
    {
        // 22,00 EUR em 14/07, taxa 5,93 do próprio dia = R$ 130,46 (spec RN-014).
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 14), "alimentacao", "EUR", 22.00m, 5.93m, new DateOnly(2026, 7, 14),
            130.46m, 60.00m, Status.Parcial, Motivo.LimiteExcedido, "x", false, 60.00m);
        var e = Item(PoliticasDeTeste.SoPadrao, item, out var doc);
        using (doc)
        {
            Assert.Equal("EUR", e.GetProperty("moeda").GetString());
            Assert.Equal(22.0m, e.GetProperty("valor_original").GetDecimal());
            Assert.Equal(5.93m, e.GetProperty("taxa_cambio").GetDecimal());
            Assert.Equal("2026-07-14", e.GetProperty("data_taxa").GetString());
            Assert.Equal(130.46m, e.GetProperty("valor_solicitado").GetDecimal());
        }
    }

    [Theory]
    [InlineData("5.9", "5.90")]
    [InlineData("5.93", "5.93")]
    public void Saida_TaxaCambio_ComDuasCasas(string taxa, string esperado)
    {
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 14), "alimentacao", "EUR", 10.00m, decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture),
            new DateOnly(2026, 7, 14), 59.00m, 60.00m, Status.Aprovado, Motivo.DentroDoLimite, "x", false, 60.00m);

        var e = Item(PoliticasDeTeste.SoPadrao, item, out var doc);
        using (doc)
        {
            Assert.Equal(esperado, e.GetProperty("taxa_cambio").GetRawText());
        }
    }

    [Fact]
    public void Saida_EmBrl_TaxaEDataTaxaNulas()
    {
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 3), "alimentacao", "BRL", 72.50m, null, null,
            72.50m, 60.00m, Status.Parcial, Motivo.LimiteExcedido, "x", false, 60.00m);

        var e = Item(PoliticasDeTeste.SoPadrao, item, out var doc);
        using (doc)
        {
            Assert.Equal(JsonValueKind.Null, e.GetProperty("taxa_cambio").ValueKind);
            Assert.Equal(JsonValueKind.Null, e.GetProperty("data_taxa").ValueKind);
        }
    }

    [Fact]
    public void Saida_ValorSolicitadoNulo_EmMoedaSemTaxa()
    {
        // 55,00 GBP sem cotação: valor original aparece; taxa, data e valor em BRL ficam nulos.
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 14), "alimentacao", "GBP", 55.00m, null, null,
            null, 0.00m, Status.Recusado, Motivo.MoedaSemTaxa,
            "Sem taxa de câmbio para GBP em 14/07/2026 ou em data anterior; despesa recusada.", false, null);

        var e = Item(PoliticasDeTeste.SoPadrao, item, out var doc);
        using (doc)
        {
            Assert.Equal("GBP", e.GetProperty("moeda").GetString());
            Assert.Equal(55.0m, e.GetProperty("valor_original").GetDecimal());
            Assert.Equal(JsonValueKind.Null, e.GetProperty("valor_solicitado").ValueKind);
            Assert.Equal(JsonValueKind.Null, e.GetProperty("taxa_cambio").ValueKind);
            Assert.Equal(JsonValueKind.Null, e.GetProperty("data_taxa").ValueKind);
            Assert.Equal("MOEDA_SEM_TAXA", e.GetProperty("motivo").GetString());
        }
    }

    [Fact]
    public void Saida_BlocoPolitica_VersaoVigenciaOrigemELimites()
    {
        var politica = new PoliticaAplicada(
            "v4", new DateOnly(2026, 7, 1), "CC-VENDAS", OrigemPolitica.CentroCusto, 150m, 25m,
            [
                new("alimentacao", 90m, Periodicidade.Dia, OrigemPolitica.CentroCusto),
                new("hospedagem", 250m, Periodicidade.Diaria, OrigemPolitica.Padrao),
            ]);
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 3), "alimentacao", "BRL", 10m, null, null, 10m, 10m,
            Status.Aprovado, Motivo.DentroDoLimite, "x", false, 90m);

        var resultado = new Resultado(Colaborador, Periodo, politica, new Resumo(10m, 10m, 0m), [item]);
        var texto = EscritorResultado.Serializar(resultado);
        using var doc = JsonDocument.Parse(texto);
        var p = doc.RootElement.GetProperty("politica");

        Assert.Equal(
            ["versao", "vigencia", "centro_custo", "origem", "nota_fiscal_acima_de", "acrescimo_em_viagem_percentual", "limites"],
            p.EnumerateObject().Select(x => x.Name));
        Assert.Equal("v4", p.GetProperty("versao").GetString());
        Assert.Equal("2026-07-01", p.GetProperty("vigencia").GetString());
        Assert.Equal("CC-VENDAS", p.GetProperty("centro_custo").GetString());
        Assert.Equal("centro_custo", p.GetProperty("origem").GetString());
        Assert.Equal(150.0m, p.GetProperty("nota_fiscal_acima_de").GetDecimal());
        Assert.Equal(25.0m, p.GetProperty("acrescimo_em_viagem_percentual").GetDecimal());

        var limites = p.GetProperty("limites").EnumerateArray().ToList();
        Assert.Equal(2, limites.Count);
        Assert.Equal(["categoria", "limite", "periodicidade", "origem"], limites[0].EnumerateObject().Select(x => x.Name));
        Assert.Equal("alimentacao", limites[0].GetProperty("categoria").GetString());
        Assert.Equal(90.0m, limites[0].GetProperty("limite").GetDecimal());
        Assert.Equal("dia", limites[0].GetProperty("periodicidade").GetString());
        Assert.Equal("centro_custo", limites[0].GetProperty("origem").GetString());
        Assert.Equal("hospedagem", limites[1].GetProperty("categoria").GetString());
        Assert.Equal("diaria", limites[1].GetProperty("periodicidade").GetString());
        Assert.Equal("padrao", limites[1].GetProperty("origem").GetString());

        // Mesma forma do exemplo da spec 4.2: um limite por linha.
        Assert.Contains(
            """{ "categoria": "alimentacao", "limite": 90.0, "periodicidade": "dia", "origem": "centro_custo" }""",
            texto);
    }

    [Theory]
    [InlineData(Status.Recusado, Motivo.MoedaSemTaxa, "MOEDA_SEM_TAXA")]
    [InlineData(Status.Recusado, Motivo.LancamentoForaDaPoliticaVigente, "LANCAMENTO_FORA_DA_POLITICA_VIGENTE")]
    public void Saida_Motivos_NovosComoNaSpec(Status status, Motivo motivo, string esperado)
    {
        var item = new ResultadoItem(
            "d-1", new DateOnly(2026, 7, 3), "alimentacao", "BRL", 10m, null, null, 10m, 0m, status, motivo, "x", false, null);

        var e = Item(PoliticasDeTeste.SoPadrao, item, out var doc);
        using (doc)
        {
            Assert.Equal("recusado", e.GetProperty("status").GetString());
            Assert.Equal(esperado, e.GetProperty("motivo").GetString());
        }
    }
}
