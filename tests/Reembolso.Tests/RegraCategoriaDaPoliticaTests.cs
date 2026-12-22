using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraCategoriaDaPoliticaTests
{
    private static readonly ContextoAvaliacao Contexto = new(
        new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
        PoliticasDeTeste.SoPadrao,
        new Dictionary<string, string>(),
        new HashSet<string>());

    private static DespesaNormalizada Despesa(string id, string categoria, decimal valor) =>
        Normalizador.Normalizar(
            new Despesa(id, new DateOnly(2026, 7, 10), categoria, "descrição", "Fornecedor", valor, true),
            0);

    // RN-005

    [Fact]
    public void RN005_Coworking_Recusado()
    {
        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(Despesa("d-005", "coworking", 89.00m), Contexto);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, eliminacao.Motivo);
        Assert.Equal("Categoria 'coworking' não é coberta pela política de reembolso.", eliminacao.Justificativa);
    }

    [Theory]
    [InlineData("alimentacao")]
    [InlineData("ALIMENTACAO")]
    [InlineData("Alimentação")]
    [InlineData("transporte_urbano")]
    [InlineData("Transporte-Urbano")]
    [InlineData(" transporte / urbano ")]
    [InlineData("Transporte Urbano")]
    [InlineData("hospedagem")]
    [InlineData("Hospedagem")]
    public void RN005_CategoriasDaPolitica_Passam(string categoria)
    {
        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(Despesa("d-x", categoria, 50m), Contexto);

        Assert.Null(eliminacao);
    }

    [Fact]
    public void RN005_CategoriaSemSeparador_Recusada()
    {
        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(Despesa("d-x", "transporteurbano", 30m), Contexto);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, eliminacao.Motivo);
        Assert.Equal(
            "Categoria 'transporteurbano' não é coberta pela política de reembolso.",
            eliminacao.Justificativa);
    }

    [Theory]
    [InlineData("")]
    [InlineData("---")]
    public void RN005_CategoriaVazia_Recusada(string categoria)
    {
        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(Despesa("d-x", categoria, 10m), Contexto);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, eliminacao.Motivo);
        Assert.Equal("Categoria '' não é coberta pela política de reembolso.", eliminacao.Justificativa);
    }
}
