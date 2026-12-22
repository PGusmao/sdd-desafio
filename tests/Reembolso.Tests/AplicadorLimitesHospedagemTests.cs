using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class AplicadorLimitesHospedagemTests
{
    private static readonly Periodo Julho = new("2025-07", new DateOnly(2025, 7, 1), new DateOnly(2025, 7, 31));
    private static readonly DateOnly CheckIn = new(2025, 7, 14);

    private static DespesaNormalizada Hospedagem(
        string id, decimal valor, string descricao, DateOnly? data = null, int posicao = 0) =>
        new(
            new Despesa(id, data ?? CheckIn, "hospedagem", descricao, "Hotel", valor, true),
            "hospedagem",
            valor,
            valor,
            null,
            null,
            posicao);

    private static IReadOnlyList<DecisaoLimite> Aplicar(
        IReadOnlyList<DespesaNormalizada> itens, Periodo? periodo = null) =>
        new AplicadorLimites(PoliticasDeTeste.SoPadrao).AplicarHospedagem(itens, periodo ?? Julho);

    [Fact]
    public void RN011_LimitePorDiaria()
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-010", 480.00m, "Hotel Rio - 2 diarias")]));

        Assert.Equal("d-010", d.Id);
        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(Motivo.DentroDoLimite, d.Motivo);
        Assert.Equal(480.00m, d.ValorReembolsavel);
        Assert.Equal(500.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); valor dentro do limite.",
            d.Justificativa);
    }

    [Fact]
    public void RN011_LimitePorDiaria_ValorExatamenteNoLimiteEAprovado()
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-1", 500.00m, "2 diarias")]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(500.00m, d.ValorReembolsavel);
    }

    [Fact]
    public void RN011_LimitePorDiaria_ExcedenteECortado()
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-2", 600.00m, "Hotel Rio - 2 diarias")]));

        Assert.Equal(Status.Parcial, d.Status);
        Assert.Equal(Motivo.LimiteExcedido, d.Motivo);
        Assert.Equal(500.00m, d.ValorReembolsavel);
        Assert.Equal(500.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); excedente de R$ 100,00 cortado.",
            d.Justificativa);
    }

    [Fact]
    public void RN011_LimitePorDiaria_SemIndicacaoDeDiariasValeUma()
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-3", 300.00m, "Hotel centro")]));

        Assert.Equal(Status.Parcial, d.Status);
        Assert.Equal(250.00m, d.ValorReembolsavel);
        Assert.Equal(250.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 250,00 (1 diária × R$ 250,00); excedente de R$ 50,00 cortado.",
            d.Justificativa);
    }

    [Fact]
    public void RN011_LimitePorDiaria_UsaAMaiorQuantidadeValida()
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-4", 700.00m, "99999999 noites, 3 diarias e 2 pernoites")]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(700.00m, d.ValorReembolsavel);
        Assert.Equal(750.00m, d.LimiteAplicado);
    }

    [Fact]
    public void RN011_DiariasInvalidas_NaoChegamAoLimite()
    {
        // A RegraDiariasValidas recusa antes; se uma chegar aqui, é erro de quem chamou, não um valor a inventar.
        var chamada = () => Aplicar([Hospedagem("d-4", 300.00m, "99999999 noites")]);

        Assert.Throws<InvalidOperationException>(chamada);
    }

    [Fact]
    public void RN011_ViagemNaoAmplia()
    {
        // O método não recebe dias de viagem: o resultado só depende da própria hospedagem.
        var hospedagem = Hospedagem("d-5", 600.00m, "Hotel Rio - 2 diarias");

        var d = Assert.Single(Aplicar([hospedagem]));

        Assert.Equal(500.00m, d.ValorReembolsavel);
        Assert.Equal(500.00m, d.LimiteAplicado);
    }

    [Fact]
    public void RN011_ViagemNaoAmplia_AplicarDiariosIgnoraAHospedagem()
    {
        var aplicador = new AplicadorLimites(PoliticasDeTeste.SoPadrao);
        var hospedagem = Hospedagem("d-5", 600.00m, "Hotel Rio - 2 diarias");
        var diasDeViagem = new HashSet<DateOnly> { CheckIn, CheckIn.AddDays(1), CheckIn.AddDays(2) };

        var diarios = aplicador.AplicarDiarios([hospedagem], diasDeViagem);
        var decisoes = aplicador.AplicarHospedagem([hospedagem], Julho);

        Assert.Empty(diarios);
        var d = Assert.Single(decisoes);
        Assert.Equal(500.00m, d.ValorReembolsavel);
        Assert.Equal(500.00m, d.LimiteAplicado);
    }

    [Fact]
    public void RN011_HospedagensNaoDividemLimite()
    {
        var decisoes = Aplicar([
            Hospedagem("d-6", 250.00m, "1 diaria", posicao: 0),
            Hospedagem("d-7", 250.00m, "1 diaria", posicao: 1),
        ]);

        Assert.Equal(2, decisoes.Count);
        Assert.All(decisoes, d =>
        {
            Assert.Equal(Status.Aprovado, d.Status);
            Assert.Equal(Motivo.DentroDoLimite, d.Motivo);
            Assert.Equal(250.00m, d.ValorReembolsavel);
            Assert.Equal(250.00m, d.LimiteAplicado);
        });
        Assert.Equal(["d-6", "d-7"], decisoes.Select(d => d.Id));
    }

    [Fact]
    public void RN011_HospedagensNaoDividemLimite_ExcedenteDeUmaNaoAfetaAOutra()
    {
        var decisoes = Aplicar([
            Hospedagem("d-6", 400.00m, "1 diaria", posicao: 0),
            Hospedagem("d-7", 100.00m, "1 diaria", posicao: 1),
        ]);

        Assert.Equal(Status.Parcial, decisoes[0].Status);
        Assert.Equal(250.00m, decisoes[0].ValorReembolsavel);
        Assert.Equal(Status.Aprovado, decisoes[1].Status);
        Assert.Equal(100.00m, decisoes[1].ValorReembolsavel);
    }

    [Theory]
    [InlineData(1, 250.00)]
    [InlineData(2, 500.00)]
    [InlineData(3, 750.00)]
    [InlineData(5, 1250.00)]
    public void RN011_LimiteAplicado_E250VezesDiarias(int diarias, double limiteEsperado)
    {
        var d = Assert.Single(Aplicar([Hospedagem("d-8", 10.00m, $"Hotel {diarias} diarias")]));

        Assert.Equal((decimal)limiteEsperado, d.LimiteAplicado);
    }

    [Fact]
    public void RN011_CheckInNoFimDoPeriodo_PagaDiariasInteiras()
    {
        var d = Assert.Single(Aplicar([
            Hospedagem("d-9", 1250.00m, "Hotel Beira Mar - 5 diarias", new DateOnly(2025, 7, 30)),
        ]));

        Assert.Equal(Status.Aprovado, d.Status);
        Assert.Equal(Motivo.DentroDoLimite, d.Motivo);
        Assert.Equal(1250.00m, d.ValorReembolsavel);
        Assert.Equal(1250.00m, d.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 1.250,00 (5 diárias × R$ 250,00); valor dentro do limite.",
            d.Justificativa);
    }

    [Fact]
    public void RN011_IgnoraOutrasCategoriasEMantemAOrdem()
    {
        var comida = new DespesaNormalizada(
            new Despesa("d-a", CheckIn, "alimentacao", "almoço", "Restaurante", 40.00m, true),
            "alimentacao", 40.00m, 40.00m, null, null, 0);

        var decisoes = Aplicar([
            comida,
            Hospedagem("d-b", 100.00m, "1 diaria", posicao: 1),
            Hospedagem("d-c", 100.00m, "1 diaria", posicao: 2),
        ]);

        Assert.Equal(["d-b", "d-c"], decisoes.Select(d => d.Id));
    }
}
