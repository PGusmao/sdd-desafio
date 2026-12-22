using System.Globalization;
using System.Text;
using System.Text.Json;
using Reembolso.Cli;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class EscritorResultadoTests
{
    // Despesas d-001 e d-002 do exemplo da spec 4.2.
    private static Resultado ExemploDaSpec() => new(
        new Colaborador("c-0417", "Marina Volpi", "CC-ENG-PLATAFORMA"),
        new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
        PoliticasDeTeste.SoPadrao,
        new Resumo(110.50m, 60.00m, 50.50m),
        [
            new ResultadoItem(
                "d-001", new DateOnly(2026, 7, 3), "alimentacao", "BRL", 72.50m, null, null, 72.50m, 60.00m,
                Status.Parcial, Motivo.LimiteExcedido,
                "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
                false, 60.00m),
            new ResultadoItem(
                "d-002", new DateOnly(2026, 7, 3), "alimentacao", "BRL", 38.00m, null, null, 38.00m, 0.00m,
                Status.Recusado, Motivo.LimiteEsgotado,
                "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
                false, 60.00m),
        ]);

    private const string JsonDaSpec = """
        {
          "colaborador": {
            "id": "c-0417",
            "nome": "Marina Volpi",
            "centro_custo": "CC-ENG-PLATAFORMA"
          },
          "periodo": {
            "competencia": "2026-07",
            "inicio": "2026-07-01",
            "fim": "2026-07-31"
          },
          "politica": {
            "versao": "v4",
            "vigencia": "2026-01-01",
            "centro_custo": "CC-ENG-PLATAFORMA",
            "origem": "padrao",
            "nota_fiscal_acima_de": 100.0,
            "acrescimo_em_viagem_percentual": 50.0,
            "limites": [
              { "categoria": "alimentacao", "limite": 60.0, "periodicidade": "dia", "origem": "padrao" },
              { "categoria": "hospedagem", "limite": 250.0, "periodicidade": "diaria", "origem": "padrao" },
              { "categoria": "transporte_urbano", "limite": 80.0, "periodicidade": "dia", "origem": "padrao" }
            ]
          },
          "resumo": {
            "total_solicitado": 110.5,
            "total_reembolsavel": 60.0,
            "total_nao_reembolsavel": 50.5
          },
          "itens": [
            {
              "id": "d-001",
              "data": "2026-07-03",
              "categoria": "alimentacao",
              "moeda": "BRL",
              "valor_original": 72.5,
              "taxa_cambio": null,
              "data_taxa": null,
              "valor_solicitado": 72.5,
              "valor_reembolsavel": 60.0,
              "status": "parcial",
              "motivo": "LIMITE_EXCEDIDO",
              "justificativa": "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
              "em_viagem": false,
              "limite_aplicado": 60.0
            },
            {
              "id": "d-002",
              "data": "2026-07-03",
              "categoria": "alimentacao",
              "moeda": "BRL",
              "valor_original": 38.0,
              "taxa_cambio": null,
              "data_taxa": null,
              "valor_solicitado": 38.0,
              "valor_reembolsavel": 0.0,
              "status": "recusado",
              "motivo": "LIMITE_ESGOTADO",
              "justificativa": "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
              "em_viagem": false,
              "limite_aplicado": 60.0
            }
          ]
        }
        """;

    [Fact]
    public void Saida_TemTodosOsCamposDaSpec()
    {
        var texto = EscritorResultado.Serializar(ExemploDaSpec());

        // Mesmo texto do exemplo da spec 4.2 (campos, ordem, números, recuo).
        Assert.Equal(JsonDaSpec.ReplaceLineEndings("\n"), texto);

        using var doc = JsonDocument.Parse(texto);
        var raiz = doc.RootElement;
        Assert.Equal(["colaborador", "periodo", "politica", "resumo", "itens"], Nomes(raiz));
        Assert.Equal(["id", "nome", "centro_custo"], Nomes(raiz.GetProperty("colaborador")));
        Assert.Equal(["competencia", "inicio", "fim"], Nomes(raiz.GetProperty("periodo")));
        Assert.Equal(
            ["total_solicitado", "total_reembolsavel", "total_nao_reembolsavel"],
            Nomes(raiz.GetProperty("resumo")));
        Assert.Equal(
            [
                "id", "data", "categoria", "moeda", "valor_original", "taxa_cambio", "data_taxa", "valor_solicitado",
                "valor_reembolsavel", "status",
                "motivo", "justificativa", "em_viagem", "limite_aplicado",
            ],
            Nomes(raiz.GetProperty("itens")[0]));

        // Números são números JSON, não texto; booleano é booleano.
        var item = raiz.GetProperty("itens")[0];
        Assert.Equal(JsonValueKind.Number, item.GetProperty("valor_solicitado").ValueKind);
        Assert.Equal(JsonValueKind.Number, raiz.GetProperty("resumo").GetProperty("total_solicitado").ValueKind);
        Assert.Equal(JsonValueKind.False, item.GetProperty("em_viagem").ValueKind);
        Assert.Equal(["d-001", "d-002"], raiz.GetProperty("itens").EnumerateArray().Select(i => i.GetProperty("id").GetString()));
    }

    [Fact]
    public void Saida_LimiteAplicadoNulo_ViraNull()
    {
        var resultado = new Resultado(
            new Colaborador("c-1", "Fulano", "CC-1"),
            new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            PoliticasDeTeste.SoPadrao,
            new Resumo(0m, 0m, 0m),
            [
                new ResultadoItem(
                    "d-9", new DateOnly(2026, 7, 5), "alimentacao", "BRL", 45.00m, null, null, 45.00m, 0m,
                    Status.Recusado, Motivo.SemNotaFiscal, "x", true, null),
            ]);

        using var doc = JsonDocument.Parse(EscritorResultado.Serializar(resultado));
        var item = doc.RootElement.GetProperty("itens")[0];
        Assert.Equal(JsonValueKind.Null, item.GetProperty("limite_aplicado").ValueKind);
        Assert.Equal(JsonValueKind.True, item.GetProperty("em_viagem").ValueKind);
    }

    [Theory]
    [InlineData(Status.Aprovado, Motivo.DentroDoLimite, "aprovado", "DENTRO_DO_LIMITE")]
    [InlineData(Status.Parcial, Motivo.LimiteExcedido, "parcial", "LIMITE_EXCEDIDO")]
    [InlineData(Status.Recusado, Motivo.LimiteEsgotado, "recusado", "LIMITE_ESGOTADO")]
    [InlineData(Status.Recusado, Motivo.SemNotaFiscal, "recusado", "SEM_NOTA_FISCAL")]
    [InlineData(Status.Recusado, Motivo.Duplicata, "recusado", "DUPLICATA")]
    [InlineData(Status.Recusado, Motivo.CategoriaNaoReembolsavel, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL")]
    [InlineData(Status.Recusado, Motivo.ForaDoPeriodo, "recusado", "FORA_DO_PERIODO")]
    [InlineData(Status.Ignorado, Motivo.ValorNaoPositivo, "ignorado", "VALOR_NAO_POSITIVO")]
    [InlineData(Status.Recusado, Motivo.DiariasInvalidas, "recusado", "DIARIAS_INVALIDAS")]
    [InlineData(Status.Recusado, Motivo.MoedaSemTaxa, "recusado", "MOEDA_SEM_TAXA")]
    [InlineData(Status.Recusado, Motivo.LancamentoForaDaPoliticaVigente, "recusado", "LANCAMENTO_FORA_DA_POLITICA_VIGENTE")]
    public void Saida_StatusEMotivo_ComoNaSpec(Status status, Motivo motivo, string statusEsperado, string motivoEsperado)
    {
        var resultado = new Resultado(
            new Colaborador("c-1", "Fulano", "CC-1"),
            new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            PoliticasDeTeste.SoPadrao,
            new Resumo(0m, 0m, 0m),
            [new ResultadoItem("d-1", new DateOnly(2026, 7, 5), "transporte", "BRL", 10m, null, null, 10m, 0m, status, motivo, "x", false, null)]);

        using var doc = JsonDocument.Parse(EscritorResultado.Serializar(resultado));
        var item = doc.RootElement.GetProperty("itens")[0];
        Assert.Equal(statusEsperado, item.GetProperty("status").GetString());
        Assert.Equal(motivoEsperado, item.GetProperty("motivo").GetString());
    }

    [Fact]
    public void Saida_AcentosLegiveis()
    {
        var texto = EscritorResultado.Serializar(ExemploDaSpec());

        Assert.Contains("Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.", texto);
        Assert.DoesNotContain("\\u", texto);

        using var memoria = new MemoryStream();
        EscritorResultado.Escrever(ExemploDaSpec(), memoria);
        var bytes = memoria.ToArray();
        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, "não deve ter BOM");
        Assert.Equal(texto, new UTF8Encoding(false, true).GetString(bytes));
        Assert.True(bytes.AsSpan().IndexOf("diário"u8) >= 0, "acentos devem sair em UTF-8 cru");
    }

    [Fact]
    public void Saida_IndependeDaCulturaEDeterministica()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            var textos = new List<string>();
            foreach (var nome in new[] { "pt-BR", "de-DE", "en-US", "fr-FR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(nome);
                textos.Add(EscritorResultado.Serializar(ExemploDaSpec()));
            }

            Assert.All(textos, t => Assert.Equal(JsonDaSpec.ReplaceLineEndings("\n"), t));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("1234567.89", "1234567.89")]
    [InlineData("0", "0.0")]
    [InlineData("12.5", "12.5")]
    [InlineData("-45", "-45.0")]
    public void Saida_ValoresMonetarios_NumeroSemNotacaoCientifica(string valor, string esperado)
    {
        var v = decimal.Parse(valor, CultureInfo.InvariantCulture);
        var resultado = new Resultado(
            new Colaborador("c-1", "Fulano", "CC-1"),
            new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            PoliticasDeTeste.SoPadrao,
            new Resumo(v, 0m, v),
            []);

        var texto = EscritorResultado.Serializar(resultado);
        Assert.Contains($"\"total_solicitado\": {esperado},", texto);
        Assert.DoesNotContain("E+", texto);
    }

    private static string[] Nomes(JsonElement objeto) => objeto.EnumerateObject().Select(p => p.Name).ToArray();
}
