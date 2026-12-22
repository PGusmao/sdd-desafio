using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraDiariasValidasTests
{
    private const string TextoRecusa = "Quantidade de diárias inválida na descrição; hospedagem recusada.";

    private static readonly ContextoAvaliacao Contexto = new(
        new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
        PoliticasDeTeste.SoPadrao,
        new Dictionary<string, string>(),
        new HashSet<string>());

    private static Eliminacao? Avaliar(string categoria, string descricao) =>
        new RegraDiariasValidas().Avaliar(
            Normalizador.Normalizar(
                new Despesa("d-1", new DateOnly(2026, 7, 10), categoria, descricao, "Hotel", 300m, true), 0),
            Contexto);

    [Theory]
    [InlineData("0 diarias")]
    [InlineData("Hotel -2 diarias")]
    [InlineData("99999999 diarias")]
    [InlineData("-99999999999999999999 diarias")]
    [InlineData("0 diarias e 99999999 pernoites")]
    public void RN008_RegraDiariasValidas_RecusaComOModelo(string descricao)
    {
        var eliminacao = Avaliar("hospedagem", descricao);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.DiariasInvalidas, eliminacao.Motivo);
        Assert.Equal(TextoRecusa, eliminacao.Justificativa);
    }

    [Theory]
    [InlineData("Hotel")]
    [InlineData("2 diarias")]
    [InlineData("0 diarias e 2 pernoites")]
    [InlineData("99999999 diarias e 2 pernoites")]
    [InlineData("Airbnb 3 noites")]
    public void RN008_RegraDiariasValidas_QuantidadeValidaOuAusente_Passa(string descricao)
    {
        Assert.Null(Avaliar("hospedagem", descricao));
    }

    [Theory]
    [InlineData("alimentacao")]
    [InlineData("transporte_urbano")]
    [InlineData("coworking")]
    public void RN008_RegraDiariasValidas_SoOlhaHospedagem(string categoria)
    {
        // "0 diarias" numa refeição não é assunto da RN-008
        Assert.Null(Avaliar(categoria, "0 diarias"));
    }

    [Fact]
    public void RN008_RegraDiariasValidas_CategoriaDaHospedagemComOutraGrafia_Recusa()
    {
        // a categoria chega padronizada (RN-002); a regra a reconhece por ela
        var eliminacao = Avaliar("Hospedagem", "0 diarias");

        Assert.NotNull(eliminacao);
        Assert.Equal(Motivo.DiariasInvalidas, eliminacao.Motivo);
    }
}
