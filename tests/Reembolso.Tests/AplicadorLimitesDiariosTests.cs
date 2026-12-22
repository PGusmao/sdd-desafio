using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class AplicadorLimitesDiariosTests
{
    private static readonly DateOnly Dia = new(2025, 7, 3);
    private static readonly IReadOnlySet<DateOnly> SemViagem = new HashSet<DateOnly>();

    private static DespesaNormalizada Item(
        string id, string categoria, decimal valor, DateOnly? data = null, int posicao = 0) =>
        new(
            new Despesa(id, data ?? Dia, categoria, "descrição", "fornecedor", valor, true),
            categoria,
            valor,
            valor,
            null,
            null,
            posicao);

    private static IReadOnlyList<DecisaoLimite> Aplicar(
        IReadOnlyList<DespesaNormalizada> itens, IReadOnlySet<DateOnly>? viagem = null) =>
        new AplicadorLimites(PoliticasDeTeste.SoPadrao).AplicarDiarios(itens, viagem ?? SemViagem);

    [Fact]
    public void RN010_ValorNoLimite_Aprovado()
    {
        var d = Assert.Single(Aplicar([Item("d-100", "alimentacao", 60.00m)]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(Motivo.DentroDoLimite, d.Motivo);
        Assert.Equal(60.00m, d.ValorReembolsavel);
        Assert.Equal(60.00m, d.LimiteAplicado);
        Assert.Equal("Limite diário de alimentação é R$ 60,00; valor dentro do limite.", d.Justificativa);
    }

    [Fact]
    public void RN010_ValorNoLimite_TransporteAprovado()
    {
        var d = Assert.Single(Aplicar([Item("d-101", "transporte_urbano", 80.00m)]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(80.00m, d.ValorReembolsavel);
        Assert.Equal(80.00m, d.LimiteAplicado);
        Assert.Equal("Limite diário de transporte urbano é R$ 80,00; valor dentro do limite.", d.Justificativa);
    }

    [Fact]
    public void RN010_VariosNoDia_ConsomeNaOrdem()
    {
        var decisoes = Aplicar([
            Item("d-020", "alimentacao", 40.00m, posicao: 0),
            Item("d-021", "alimentacao", 30.00m, posicao: 1),
        ]);

        Assert.Equal(2, decisoes.Count);
        Assert.Equal(Status.Aprovado, decisoes[0].Status);
        Assert.Equal(40.00m, decisoes[0].ValorReembolsavel);

        Assert.Equal(Status.Parcial, decisoes[1].Status);
        Assert.Equal(Motivo.LimiteExcedido, decisoes[1].Motivo);
        Assert.Equal(20.00m, decisoes[1].ValorReembolsavel);
        Assert.Equal(60.00m, decisoes[1].LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 após d-020; excedente de R$ 10,00 cortado.",
            decisoes[1].Justificativa);
    }

    [Fact]
    public void RN010_VariosNoDia_OrdemDaEntradaDefineQuemRecebe()
    {
        var decisoes = Aplicar([
            Item("d-021", "alimentacao", 30.00m),
            Item("d-020", "alimentacao", 40.00m),
        ]);

        Assert.Equal(30.00m, decisoes[0].ValorReembolsavel);
        Assert.Equal(Status.Parcial, decisoes[1].Status);
        Assert.Equal(30.00m, decisoes[1].ValorReembolsavel);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; restavam R$ 30,00 após d-021; excedente de R$ 10,00 cortado.",
            decisoes[1].Justificativa);
    }

    [Fact]
    public void RN010_LimiteEsgotado_Recusa()
    {
        var decisoes = Aplicar([
            Item("d-001", "alimentacao", 72.50m, posicao: 0),
            Item("d-002", "alimentacao", 38.00m, posicao: 1),
        ]);

        Assert.Equal(Status.Parcial, decisoes[0].Status);
        Assert.Equal(Motivo.LimiteExcedido, decisoes[0].Motivo);
        Assert.Equal(60.00m, decisoes[0].ValorReembolsavel);
        Assert.Equal(60.00m, decisoes[0].LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
            decisoes[0].Justificativa);

        Assert.Equal(Status.Recusado, decisoes[1].Status);
        Assert.Equal(Motivo.LimiteEsgotado, decisoes[1].Motivo);
        Assert.Equal(0.00m, decisoes[1].ValorReembolsavel);
        Assert.Equal(60.00m, decisoes[1].LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
            decisoes[1].Justificativa);
    }

    [Fact]
    public void RN010_LimiteEsgotado_CitaDoisItensQueConsumiram()
    {
        var decisoes = Aplicar([
            Item("d-001", "alimentacao", 20.00m),
            Item("d-002", "alimentacao", 40.00m),
            Item("d-003", "alimentacao", 5.00m),
        ]);

        Assert.Equal(Motivo.LimiteEsgotado, decisoes[2].Motivo);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001 e d-002.",
            decisoes[2].Justificativa);
    }

    [Fact]
    public void RN010_LimiteEsgotado_CitaTresItensQueConsumiram()
    {
        var decisoes = Aplicar([
            Item("d-001", "alimentacao", 20.00m),
            Item("d-002", "alimentacao", 20.00m),
            Item("d-003", "alimentacao", 20.00m),
            Item("d-004", "alimentacao", 1.00m),
        ]);

        Assert.Equal(Motivo.LimiteEsgotado, decisoes[3].Motivo);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001, d-002 e d-003.",
            decisoes[3].Justificativa);
    }

    [Fact]
    public void RN010_LimiteEsgotado_NaoCitaQuemNaoConsumiu()
    {
        var decisoes = Aplicar([
            Item("d-001", "alimentacao", 72.50m),
            Item("d-002", "alimentacao", 38.00m),
            Item("d-003", "alimentacao", 10.00m),
        ]);

        Assert.Equal(0.00m, decisoes[2].ValorReembolsavel);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
            decisoes[2].Justificativa);
    }

    [Fact]
    public void RN010_EmViagem_Amplia50()
    {
        var viagem = new HashSet<DateOnly> { new(2025, 7, 8) };

        var d = Assert.Single(Aplicar([Item("d-011", "alimentacao", 33.33m, new DateOnly(2025, 7, 8))], viagem));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(33.33m, d.ValorReembolsavel);
        Assert.Equal(90.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.",
            d.Justificativa);
    }

    [Fact]
    public void RN010_EmViagem_TransporteAte120()
    {
        var viagem = new HashSet<DateOnly> { Dia };

        var decisoes = Aplicar(
            [Item("d-030", "transporte_urbano", 100.00m), Item("d-031", "transporte_urbano", 25.00m)],
            viagem);

        Assert.Equal(100.00m, decisoes[0].ValorReembolsavel);
        Assert.Equal(120.00m, decisoes[0].LimiteAplicado);
        Assert.Equal(Status.Parcial, decisoes[1].Status);
        Assert.Equal(20.00m, decisoes[1].ValorReembolsavel);
        Assert.Equal(
            "Limite diário de transporte urbano é R$ 120,00 (ampliado em 50% por viagem); restavam R$ 20,00 após d-030; excedente de R$ 5,00 cortado.",
            decisoes[1].Justificativa);
    }

    [Fact]
    public void RN010_ForaDaViagem_NaoAmplia()
    {
        var viagem = new HashSet<DateOnly> { new(2025, 7, 8) };

        var d = Assert.Single(Aplicar([Item("d-032", "transporte_urbano", 100.00m)], viagem));

        Assert.Equal(Status.Parcial, d.Status);
        Assert.Equal(80.00m, d.ValorReembolsavel);
        Assert.Equal(80.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite diário de transporte urbano é R$ 80,00; excedente de R$ 20,00 cortado.",
            d.Justificativa);
    }

    [Fact]
    public void RN010_Sabado_MesmoLimite()
    {
        var sabado = new DateOnly(2025, 7, 5);
        Assert.Equal(DayOfWeek.Saturday, sabado.DayOfWeek);

        var d = Assert.Single(Aplicar([Item("d-012", "alimentacao", 47.20m, sabado)]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(47.20m, d.ValorReembolsavel);
        Assert.Equal(60.00m, d.LimiteAplicado);
    }

    [Fact]
    public void RN010_AlimentacaoETransporteNoMesmoDia_NaoDividemLimite()
    {
        var decisoes = Aplicar([
            Item("d-040", "alimentacao", 60.00m),
            Item("d-041", "transporte_urbano", 80.00m),
        ]);

        Assert.All(decisoes, d => Assert.Equal(Status.Aprovado, d.Status));
        Assert.Equal(60.00m, decisoes[0].ValorReembolsavel);
        Assert.Equal(80.00m, decisoes[1].ValorReembolsavel);
    }

    [Fact]
    public void RN010_DatasDiferentes_NaoDividemLimite()
    {
        var decisoes = Aplicar([
            Item("d-050", "alimentacao", 60.00m, new DateOnly(2025, 7, 3)),
            Item("d-051", "alimentacao", 60.00m, new DateOnly(2025, 7, 4)),
        ]);

        Assert.All(decisoes, d => Assert.Equal(Status.Aprovado, d.Status));
    }

    [Fact]
    public void RN010_DiasIntercalados_ContamPorDiaECategoria()
    {
        var decisoes = Aplicar([
            Item("d-060", "alimentacao", 50.00m, new DateOnly(2025, 7, 3)),
            Item("d-061", "alimentacao", 50.00m, new DateOnly(2025, 7, 4)),
            Item("d-062", "alimentacao", 20.00m, new DateOnly(2025, 7, 3)),
        ]);

        Assert.Equal(50.00m, decisoes[1].ValorReembolsavel);
        Assert.Equal(Status.Parcial, decisoes[2].Status);
        Assert.Equal(10.00m, decisoes[2].ValorReembolsavel);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; restavam R$ 10,00 após d-060; excedente de R$ 10,00 cortado.",
            decisoes[2].Justificativa);
    }

    [Fact]
    public void RN010_Hospedagem_EIgnoradaNestaFase()
    {
        var decisoes = Aplicar([
            Item("d-070", "hospedagem", 480.00m),
            Item("d-071", "alimentacao", 10.00m),
        ]);

        var d = Assert.Single(decisoes);
        Assert.Equal("d-071", d.Id);
    }
}
