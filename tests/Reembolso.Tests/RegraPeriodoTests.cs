using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraPeriodoTests
{
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    private static ContextoAvaliacao Contexto() =>
        new(Julho, PoliticasDeTeste.SoPadrao, new Dictionary<string, string>(), new HashSet<string>());

    private static DespesaNormalizada Despesa(
        string id, DateOnly data, string categoria, string descricao, decimal valor, bool nota = false) =>
        new(new Despesa(id, data, categoria, descricao, "Fornecedor", valor, nota),
            categoria, valor, valor, null, null, 0);

    private static Eliminacao? Avaliar(DespesaNormalizada despesa) =>
        new RegraPeriodo().Avaliar(despesa, Contexto());

    [Theory]
    [InlineData(2026, 7, 1)]  // inicio exato
    [InlineData(2026, 7, 15)] // meio do período
    [InlineData(2026, 7, 31)] // fim exato (d-014)
    public void RN004_DatasLimite_Aceitas(int ano, int mes, int dia)
    {
        var despesa = Despesa("d-014", new DateOnly(ano, mes, dia), "alimentacao", "almoço", 40m);

        Assert.Null(Avaliar(despesa));
    }

    [Theory]
    [InlineData(2026, 6, 30)] // um dia antes de inicio
    [InlineData(2026, 8, 1)]  // um dia depois de fim
    public void RN004_ForaDoPeriodo_Recusada_UmDiaDeDiferenca(int ano, int mes, int dia)
    {
        var despesa = Despesa("d-100", new DateOnly(ano, mes, dia), "alimentacao", "almoço", 40m);

        var eliminacao = Avaliar(despesa);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.ForaDoPeriodo, eliminacao.Motivo);
    }

    [Fact]
    public void RN004_ForaDoPeriodo_Recusada()
    {
        // d-008 da spec: 15/04, R$ 41,00, período 01/07 a 31/07 de 2026.
        var despesa = Despesa("d-008", new DateOnly(2026, 4, 15), "alimentacao", "almoço", 41m);

        var eliminacao = Avaliar(despesa);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.ForaDoPeriodo, eliminacao.Motivo);
        Assert.Equal("Data 15/04/2026 fora do período de 01/07/2026 a 31/07/2026.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN004_Hospedagem_ValeACheckIn()
    {
        // Check-in 30/07, "5 diarias", R$ 1.250,00 com nota: as diárias passam de fim e não importam.
        var noPeriodo = Despesa("d-200", new DateOnly(2026, 7, 30), "hospedagem", "5 diarias", 1250m, nota: true);

        Assert.Null(Avaliar(noPeriodo));

        // Check-in antes de inicio: recusada por inteiro, mesmo com diárias dentro do período.
        var antes = Despesa("d-201", new DateOnly(2026, 6, 29), "hospedagem", "5 diarias", 1250m, nota: true);

        var eliminacao = Avaliar(antes);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.ForaDoPeriodo, eliminacao.Motivo);
        Assert.Equal("Data 29/06/2026 fora do período de 01/07/2026 a 31/07/2026.", eliminacao.Justificativa);
    }
}
