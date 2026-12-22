using Reembolso.Cli;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>T-036 (AMB-038, D-013): limite ampliado arredondado pela RN-001 e valores da política com no máximo duas casas.</summary>
public class LimiteAmpliadoArredondadoTests
{
    private static readonly DateOnly Dia = new(2026, 7, 3);
    private static readonly IReadOnlySet<DateOnly> EmViagem = new HashSet<DateOnly> { Dia };

    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));
    private static readonly Colaborador Marina = new("c-0417", "Marina Volpi", "CC-ENG-PLATAFORMA");

    private static PoliticaAplicada Aplicada(decimal limiteAlimentacao, decimal percentual) =>
        PoliticasDeTeste.SoPadrao with
        {
            AcrescimoViagemPercentual = percentual,
            Limites =
            [
                new("alimentacao", limiteAlimentacao, Periodicidade.Dia, OrigemPolitica.Padrao),
                new("hospedagem", 250m, Periodicidade.Diaria, OrigemPolitica.Padrao),
                new("transporte_urbano", 80m, Periodicidade.Dia, OrigemPolitica.Padrao),
            ],
        };

    private static DespesaNormalizada Item(string id, decimal valor) =>
        new(new Despesa(id, Dia, "alimentacao", "refeição", "Fornecedor", valor, true),
            "alimentacao", valor, valor, null, null, 0);

    private static DecisaoLimite Unica(PoliticaAplicada politica, decimal valor) =>
        Assert.Single(new AplicadorLimites(politica).AplicarDiarios([Item("d-1", valor)], EmViagem));

    private static SolicitacaoInvalidaException Rejeita(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorPolitica.Ler(json));

    private static string Politica(string limite, string piso = "100") => $$"""
        {
          "versao": "vX", "vigencia": "2026-07-01", "moeda_base": "BRL",
          "padrao": { "alimentacao": { "limite": {{limite}}, "periodicidade": "dia" },
                      "hospedagem": { "limite": 250, "periodicidade": "diaria" } },
          "centros_custo": { "CC-X": { "alimentacao": { "limite": {{limite}}, "periodicidade": "dia" } } },
          "nota_fiscal_obrigatoria_acima_de": {{piso}},
          "acrescimo_em_viagem_percentual": 50
        }
        """;

    [Fact]
    public void RN010_LimiteAmpliado_ArredondaPelaRN001()
    {
        var d = Unica(Aplicada(30.01m, 50m), 50.00m);

        Assert.Equal(Status.Parcial, d.Status);
        Assert.Equal(45.02m, d.ValorReembolsavel);
        Assert.Equal(45.02m, d.LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 45,02 (ampliado em 50% por viagem); excedente de R$ 4,98 cortado.",
            d.Justificativa);
    }

    [Fact]
    public void RN010_PercentualComDuasCasas_LimiteArredondado()
    {
        var politica = Aplicada(60.00m, 33.33m);

        var parcial = Unica(politica, 85.00m);
        Assert.Equal(Status.Parcial, parcial.Status);
        Assert.Equal(80.00m, parcial.ValorReembolsavel);
        Assert.Equal(80.00m, parcial.LimiteAplicado);

        var aprovado = Unica(politica, 80.00m);
        Assert.Equal(Status.Aprovado, aprovado.Status);
        Assert.Equal(80.00m, aprovado.ValorReembolsavel);
    }

    [Fact]
    public void RN001_LimiteAmpliado_MeioCentavoSobe()
    {
        // 30,01 * 1,50 = 45,015 → 45,02
        Assert.Equal(45.02m, Unica(Aplicada(30.01m, 50m), 100m).LimiteAplicado);
    }

    [Fact]
    public void RN010_LimiteAmpliadoFracionario_TotalEASomaExataDosItens()
    {
        var politica = new Politica(
            "vX", PoliticasDeTeste.Vigencia, 100m, 50m,
            new Dictionary<string, LimiteCategoria>
            {
                ["alimentacao"] = new(30.01m, Periodicidade.Dia),
                ["hospedagem"] = new(250m, Periodicidade.Diaria),
            },
            new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>>());
        var solicitacao = new Solicitacao(Marina, Julho,
        [
            new Despesa("h", Dia, "hospedagem", "Hotel 1 diária", "Hotel", 200m, true),
            new Despesa("a", Dia, "alimentacao", "Almoço", "Rest", 30.00m, true),
            new Despesa("b", Dia, "alimentacao", "Jantar", "Bar", 30.00m, true),
        ]);

        var resultado = new Motor(politica, PoliticasDeTeste.SemCambio).Calcular(solicitacao);

        var alimentacao = resultado.Itens.Where(i => i.Categoria == "alimentacao").ToList();
        Assert.Equal(30.00m, alimentacao[0].ValorReembolsavel);
        Assert.Equal(15.02m, alimentacao[1].ValorReembolsavel);
        Assert.Equal(resultado.Itens.Sum(i => i.ValorReembolsavel), resultado.Resumo.TotalReembolsavel);
        Assert.Equal(245.02m, resultado.Resumo.TotalReembolsavel);
    }

    [Fact]
    public void RN012_Politica_LimiteComTresCasas_RejeitaCitandoOCampo()
    {
        const string json = """
            {
              "versao": "vX", "vigencia": "2026-07-01", "moeda_base": "BRL",
              "padrao": { "alimentacao": { "limite": 60.001, "periodicidade": "dia" },
                          "hospedagem": { "limite": 250, "periodicidade": "diaria" } },
              "nota_fiscal_obrigatoria_acima_de": 100,
              "acrescimo_em_viagem_percentual": 50
            }
            """;

        Assert.Contains("padrao.alimentacao.limite", Rejeita(json).Message);
    }

    [Fact]
    public void RN012_Politica_LimiteComTresCasasNoCentroDeCusto_RejeitaCitandoOCampo()
    {
        const string json = """
            {
              "versao": "vX", "vigencia": "2026-07-01", "moeda_base": "BRL",
              "padrao": { "alimentacao": { "limite": 60, "periodicidade": "dia" },
                          "hospedagem": { "limite": 250, "periodicidade": "diaria" } },
              "centros_custo": { "CC-X": { "alimentacao": { "limite": 60.001, "periodicidade": "dia" } } },
              "nota_fiscal_obrigatoria_acima_de": 100,
              "acrescimo_em_viagem_percentual": 50
            }
            """;

        Assert.Contains("centros_custo.CC-X.alimentacao.limite", Rejeita(json).Message);
    }

    [Fact]
    public void RN012_Politica_LimiteComZerosADireita_Aceita()
    {
        var politica = LeitorPolitica.Ler(Politica("60.000"));

        Assert.Equal(60m, politica.Padrao["alimentacao"].Limite);
    }

    [Fact]
    public void RN012_Politica_PisoComTresCasas_RejeitaCitandoOCampo()
    {
        Assert.Contains("nota_fiscal_obrigatoria_acima_de", Rejeita(Politica("60", piso: "100.005")).Message);
    }
}
