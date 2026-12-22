using Reembolso.Cli;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>T-038 (AMB-040, D-013, DT-019): chave de categoria ou de centro de custo vazia ou repetida invalida a política.</summary>
public sealed class PoliticaChaveVaziaOuRepetidaTests
{
    private static string Politica(string padrao = "", string centros = "") => $$"""
        {
          "versao": "vX", "vigencia": "2026-07-01", "moeda_base": "BRL",
          "padrao": { "alimentacao": { "limite": 60, "periodicidade": "dia" }{{padrao}} },
          "centros_custo": { {{centros}} },
          "nota_fiscal_obrigatoria_acima_de": 100,
          "acrescimo_em_viagem_percentual": 50
        }
        """;

    private static SolicitacaoInvalidaException Rejeita(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorPolitica.Ler(json));

    [Fact]
    public void RN012_Politica_CategoriaQueViraVazia_Rejeita_NoPadrao()
    {
        var e = Rejeita(Politica(padrao: """, "---": { "limite": 10, "periodicidade": "dia" }"""));
        Assert.Contains("padrao.---", e.Message);
    }

    [Fact]
    public void RN012_Politica_CategoriaQueViraVazia_Rejeita_DentroDeCentro()
    {
        var e = Rejeita(Politica(centros: """ "CC-1": { "...": { "limite": 10, "periodicidade": "dia" } } """));
        Assert.Contains("centros_custo.CC-1....", e.Message);
    }

    [Fact]
    public void RN012_Politica_CentroDeCustoQueViraVazio_Rejeita()
    {
        var e = Rejeita(Politica(centros: """ "!!!": { "alimentacao": { "limite": 10, "periodicidade": "dia" } } """));
        Assert.Contains("centros_custo.!!!", e.Message);
    }

    [Fact]
    public void RN012_Politica_ChavesRepetidasAposPadronizar_Rejeita_Categoria()
    {
        var e = Rejeita(Politica(padrao: """, "Alimentação": { "limite": 10, "periodicidade": "dia" }"""));
        Assert.Contains("padrao", e.Message);
        Assert.Contains("Alimentação", e.Message);
    }

    [Fact]
    public void RN012_Politica_ChavesRepetidasAposPadronizar_Rejeita_Centro()
    {
        var e = Rejeita(Politica(centros:
            """ "CC-ADM": { "alimentacao": { "limite": 10, "periodicidade": "dia" } }, "cc-adm": { "alimentacao": { "limite": 20, "periodicidade": "dia" } } """));
        Assert.Contains("centros_custo", e.Message);
        Assert.Contains("cc-adm", e.Message);
    }

    [Fact]
    public void RN005_CategoriaVaziaDeDespesa_ContinuaForaDaPolitica()
    {
        var politica = LeitorPolitica.Ler(Politica());
        var solicitacao = LeitorSolicitacao.Ler("""
            {
              "colaborador": { "id": "c-1", "nome": "Ana", "centro_custo": "CC-1" },
              "periodo": { "competencia": "2026-07", "inicio": "2026-07-01", "fim": "2026-07-31" },
              "despesas": [
                { "id": "d-1", "data": "2026-07-03", "categoria": "", "descricao": "x", "fornecedor": "y",
                  "valor": 30, "moeda": "BRL", "tem_nota_fiscal": true }
              ]
            }
            """);

        var resultado = new Motor(politica, PoliticasDeTeste.SemCambio).Calcular(solicitacao);

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Recusado, item.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, item.Motivo);
    }
}
