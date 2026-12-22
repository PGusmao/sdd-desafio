using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class ResolvedorDuplicatasMoedaTests
{
    private static readonly DateOnly Dia = new(2025, 3, 10);
    private static readonly Periodo Marco = new("2025-03", new DateOnly(2025, 3, 1), new DateOnly(2025, 3, 31));

    private static DespesaNormalizada Item(string id, int posicao, string moeda = "BRL", decimal valor = 10.00m) =>
        Normalizador.Normalizar(
            new Despesa(id, Dia, "alimentacao", "Almoço", "Bistro Central", valor, true, moeda),
            posicao);

    private static IReadOnlyDictionary<string, string> Resolver(params DespesaNormalizada[] despesas) =>
        ResolvedorDuplicatas.Resolver(despesas, Marco).Copias;

    [Fact]
    public void RN006_MoedasDiferentes_NaoSaoDuplicatas()
    {
        // Spec RN-006: 10,00 EUR e 10,00 USD no mesmo dia, categoria e fornecedor não são duplicatas.
        Assert.Empty(Resolver(Item("a", 0, "EUR"), Item("b", 1, "USD")));
    }

    [Fact]
    public void RN006_MesmaMoedaEValor_Duplicata()
    {
        var copias = Resolver(Item("a", 0, "EUR"), Item("b", 1, "eur"));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Fact]
    public void RN006_BrlAusenteEBrlExplicito_SaoIguais()
    {
        var copias = Resolver(Item("a", 0, "BRL"), Item("b", 1, "brl"));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }
}
