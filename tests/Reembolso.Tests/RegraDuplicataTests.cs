using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraDuplicataTests
{
    private static readonly Periodo Periodo = new("2025-03", new DateOnly(2025, 3, 1), new DateOnly(2025, 3, 31));

    private static DespesaNormalizada Item(string id) =>
        Normalizador.Normalizar(
            new Despesa(id, new DateOnly(2025, 3, 10), "alimentacao", "Almoço", "Bistro Central", 54.90m, true),
            0);

    private static ContextoAvaliacao Contexto(params (string Copia, string Mantida)[] duplicatas) =>
        new(Periodo, PoliticasDeTeste.SoPadrao, duplicatas.ToDictionary(d => d.Copia, d => d.Mantida), new HashSet<string>());

    [Fact]
    public void RN006_Copia_RecusadaCitandoAMantida()
    {
        var eliminacao = new RegraDuplicata().Avaliar(Item("d-007"), Contexto(("d-007", "d-006")));

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.Duplicata, eliminacao.Motivo);
        Assert.Equal("Duplicata de d-006: mesma data, categoria, fornecedor e valor.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN006_DespesaMantida_Passa()
    {
        Assert.Null(new RegraDuplicata().Avaliar(Item("d-006"), Contexto(("d-007", "d-006"))));
    }

    [Fact]
    public void RN006_SemDuplicatas_Passa()
    {
        Assert.Null(new RegraDuplicata().Avaliar(Item("d-001"), Contexto()));
    }

    [Fact]
    public void RN006_TresCopias_AsDuasCitamAMesmaMantida()
    {
        var contexto = Contexto(("b", "a"), ("c", "a"));
        var regra = new RegraDuplicata();

        Assert.Null(regra.Avaliar(Item("a"), contexto));
        Assert.Equal(
            "Duplicata de a: mesma data, categoria, fornecedor e valor.",
            regra.Avaliar(Item("b"), contexto)!.Justificativa);
        Assert.Equal(
            "Duplicata de a: mesma data, categoria, fornecedor e valor.",
            regra.Avaliar(Item("c"), contexto)!.Justificativa);
    }
}
