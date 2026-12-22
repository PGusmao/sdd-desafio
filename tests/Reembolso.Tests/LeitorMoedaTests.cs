using Reembolso.Cli;

namespace Reembolso.Tests;

/// <summary>T-029: campo <c>moeda</c> da despesa (spec 4.1, RN-012, AMB-033).</summary>
public class LeitorMoedaTests
{
    private static string Entrada(string trechoMoeda)
        => $$"""
        {"colaborador":{"id":"c-1","nome":"Ana","centro_custo":"CC-10"},
         "periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},
         "despesas":[{"id":"d-001","data":"2026-07-01","categoria":"alimentacao","descricao":"almoço","fornecedor":"Bar","valor":45.50,{{trechoMoeda}}"tem_nota_fiscal":true}]}
        """;

    [Theory]
    [InlineData("")]
    [InlineData("\"moeda\":null,")]
    public void RN012_Moeda_AusenteENulaValemBrl(string trecho)
        => Assert.Equal("BRL", LeitorSolicitacao.Ler(Entrada(trecho)).Despesas[0].Moeda);

    [Theory]
    [InlineData("\"moeda\":\"\",")]
    [InlineData("\"moeda\":\"EURO\",")]
    [InlineData("\"moeda\":\"EU\",")]
    [InlineData("\"moeda\":\"E1R\",")]
    [InlineData("\"moeda\":\"   \",")]
    [InlineData("\"moeda\":5,")]
    public void RN012_Moeda_VaziaOuInvalida_Rejeita(string trecho)
    {
        var e = Assert.Throws<SolicitacaoInvalidaException>(() => LeitorSolicitacao.Ler(Entrada(trecho)));
        Assert.Contains("despesas[0].moeda", e.Message);
    }

    [Theory]
    [InlineData("eur", "EUR")]
    [InlineData("Usd", "USD")]
    [InlineData("GBP", "GBP")]
    public void RN012_Moeda_PassaParaMaiusculas(string entrada, string esperado)
        => Assert.Equal(esperado, LeitorSolicitacao.Ler(Entrada($"\"moeda\":\"{entrada}\",")).Despesas[0].Moeda);
}
