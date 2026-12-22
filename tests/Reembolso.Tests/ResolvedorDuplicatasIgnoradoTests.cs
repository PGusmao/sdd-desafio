using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>T-039 (AMB-041, D-013): despesa ignorada (RN-003) não entra na detecção de duplicata.</summary>
public class ResolvedorDuplicatasIgnoradoTests
{
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));
    private static readonly Colaborador Marina = new("c-0417", "Marina Volpi", "CC-ENG-PLATAFORMA");
    private static readonly DateOnly Dia = new(2026, 7, 10);

    private static readonly TabelaCambio Cambio = new(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
    {
        [new DateOnly(2026, 7, 1)] = new Dictionary<string, decimal> { ["USD"] = 5.50m },
    });

    private static Despesa Item(string id, decimal valor, string moeda) =>
        new(id, Dia, "alimentacao", "Almoço", "Bistro Central", valor, true, moeda);

    private static IReadOnlyDictionary<string, ResultadoItem> Calcular(params Despesa[] despesas) =>
        new Motor(PoliticasDeTeste.SoPadraoArquivo, Cambio)
            .Calcular(new Solicitacao(Marina, Julho, despesas))
            .Itens.ToDictionary(item => item.Id);

    [Fact]
    public void RN006_Ignorado_NaoEMantida()
    {
        var itens = Calcular(Item("a", 0.0004m, "USD"), Item("b", 0.004m, "USD"));

        Assert.Equal(Status.Ignorado, itens["a"].Status);
        Assert.Equal(Status.Aprovado, itens["b"].Status);
        Assert.NotEqual(Motivo.Duplicata, itens["b"].Motivo);
        Assert.Equal(0.02m, itens["b"].ValorReembolsavel);
    }

    [Fact]
    public void RN006_Ignorado_NaoECopia()
    {
        var itens = Calcular(Item("b", 0.004m, "USD"), Item("a", 0.0004m, "USD"));

        Assert.Equal(Status.Aprovado, itens["b"].Status);
        Assert.Equal(0.02m, itens["b"].ValorReembolsavel);
        Assert.Equal(Status.Ignorado, itens["a"].Status);
        Assert.Equal(Motivo.ValorNaoPositivo, itens["a"].Motivo);
    }

    [Fact]
    public void RN006_DoisIgnorados_NenhumaDuplicata()
    {
        var itens = Calcular(Item("a", 0m, "BRL"), Item("b", 0m, "BRL"));

        Assert.All(itens.Values, item =>
        {
            Assert.Equal(Status.Ignorado, item.Status);
            Assert.Equal(Motivo.ValorNaoPositivo, item.Motivo);
        });
    }

    [Fact]
    public void RN006_ChaveContinuaOValorOriginalArredondado()
    {
        var itens = Calcular(Item("a", 0.004m, "USD"), Item("b", 0.0041m, "USD"));

        Assert.Equal(Status.Aprovado, itens["a"].Status);
        Assert.Equal(Status.Recusado, itens["b"].Status);
        Assert.Equal(Motivo.Duplicata, itens["b"].Motivo);
    }

    [Fact]
    public void RN006_SemTaxa_ContinuaComAMoedaSemTaxaAntes()
    {
        var itens = Calcular(Item("a", 10m, "GBP"), Item("b", 10m, "GBP"));

        Assert.All(itens.Values, item => Assert.Equal(Motivo.MoedaSemTaxa, item.Motivo));
    }
}
