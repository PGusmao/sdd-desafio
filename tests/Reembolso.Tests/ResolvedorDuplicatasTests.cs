using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class ResolvedorDuplicatasTests
{
    private static readonly DateOnly Dia = new(2025, 3, 10);

    private static DespesaNormalizada Item(
        string id,
        int posicao,
        string categoria = "alimentacao",
        string fornecedor = "Bistro Central",
        decimal valor = 54.90m,
        bool nota = true,
        string descricao = "Almoço",
        DateOnly? data = null) =>
        Normalizador.Normalizar(
            new Despesa(id, data ?? Dia, categoria, descricao, fornecedor, valor, nota),
            posicao);

    private static IReadOnlyDictionary<string, string> Resolver(params DespesaNormalizada[] despesas) =>
        ResolvedorDuplicatas.Resolver(despesas);

    [Fact]
    public void RN006_Copia_RecusadaCitandoAMantida()
    {
        // d-006 e d-007 do exemplo da spec: d-006 é paga, d-007 cita d-006.
        var copias = Resolver(
            Item("d-006", 5, nota: true),
            Item("d-007", 6, nota: true));

        Assert.Equal(new Dictionary<string, string> { ["d-007"] = "d-006" }, copias);
        Assert.DoesNotContain("d-006", copias.Keys);
    }

    [Fact]
    public void RN006_MantemAPrimeiraComNota()
    {
        // Caso de borda: cópia sem nota seguida de cópia com nota; a com nota é mantida.
        var copias = Resolver(
            Item("a", 0, nota: false),
            Item("b", 1, nota: true));

        Assert.Equal(new Dictionary<string, string> { ["a"] = "b" }, copias);
    }

    [Fact]
    public void RN006_SemNenhumaNota_MantemAPrimeira()
    {
        var copias = Resolver(
            Item("a", 0, nota: false),
            Item("b", 1, nota: false));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Fact]
    public void RN006_VariasComNota_MantemAPrimeiraDelas()
    {
        var copias = Resolver(
            Item("a", 0, nota: false),
            Item("b", 1, nota: true),
            Item("c", 2, nota: true));

        Assert.Equal(new Dictionary<string, string> { ["a"] = "b", ["c"] = "b" }, copias);
    }

    [Fact]
    public void RN006_UsaAOrdemDaEntrada_NaoAOrdemDaLista()
    {
        // A lista chega fora de ordem; vale a Posicao.
        var copias = Resolver(
            Item("b", 1, nota: true),
            Item("a", 0, nota: true));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Fact]
    public void RN006_DescricaoDiferente_ContinuaDuplicata()
    {
        var copias = Resolver(
            Item("a", 0, descricao: "Almoço com cliente"),
            Item("b", 1, descricao: "refeicao"));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Theory]
    [InlineData("alimentacao", "ALIMENTACAO", "Bistro Central", "Bistro Central")]
    [InlineData("alimentacao", "alimentacao", "Bistro Central", "bistro-central")]
    public void RN006_CategoriaEFornecedor_ComparadosPadronizados(
        string categoriaA, string categoriaB, string fornecedorA, string fornecedorB)
    {
        var copias = Resolver(
            Item("a", 0, categoria: categoriaA, fornecedor: fornecedorA),
            Item("b", 1, categoria: categoriaB, fornecedor: fornecedorB));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Fact]
    public void RN006_TresCopias_MantemUma()
    {
        var copias = Resolver(
            Item("a", 0, nota: false),
            Item("b", 1, nota: true),
            Item("c", 2, nota: true));

        Assert.Equal(2, copias.Count);
        Assert.All(copias.Values, mantida => Assert.Equal("b", mantida));
        Assert.DoesNotContain("b", copias.Keys);
    }

    [Fact]
    public void RN006_TresCopiasIguais_AsDuasUltimasCitamAPrimeira()
    {
        var copias = Resolver(Item("a", 0), Item("b", 1), Item("c", 2));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a", ["c"] = "a" }, copias);
    }

    [Fact]
    public void RN006_ValorQueSoDifereAntesDoArredondamento_EDuplicata()
    {
        var copias = Resolver(
            Item("a", 0, valor: 33.333m),
            Item("b", 1, valor: 33.33m));

        Assert.Equal(new Dictionary<string, string> { ["b"] = "a" }, copias);
    }

    [Fact]
    public void RN006_ValorQueDifereDepoisDoArredondamento_NaoEDuplicata()
    {
        Assert.Empty(Resolver(
            Item("a", 0, valor: 33.33m),
            Item("b", 1, valor: 33.34m)));
    }

    [Fact]
    public void RN006_DataDiferente_NaoEDuplicata()
    {
        Assert.Empty(Resolver(
            Item("a", 0, data: Dia),
            Item("b", 1, data: Dia.AddDays(1))));
    }

    [Fact]
    public void RN006_FornecedorDiferente_NaoEDuplicata()
    {
        Assert.Empty(Resolver(
            Item("a", 0, fornecedor: "Bistro Central"),
            Item("b", 1, fornecedor: "Cantina do Zé")));
    }

    [Fact]
    public void RN006_CategoriaDiferente_NaoEDuplicata()
    {
        Assert.Empty(Resolver(
            Item("a", 0, categoria: "alimentacao"),
            Item("b", 1, categoria: "transporte_urbano")));
    }

    [Fact]
    public void RN006_SemDuplicatas_RetornaDicionarioVazio()
    {
        Assert.Empty(Resolver(Item("a", 0), Item("b", 1, valor: 10m)));
        Assert.Empty(Resolver());
    }

    [Fact]
    public void RN006_GruposIndependentes_CadaUmComSuaMantida()
    {
        var copias = Resolver(
            Item("a", 0, valor: 10m),
            Item("b", 1, valor: 20m, nota: false),
            Item("c", 2, valor: 10m),
            Item("d", 3, valor: 20m, nota: true));

        Assert.Equal(
            new Dictionary<string, string> { ["c"] = "a", ["b"] = "d" },
            copias);
    }
}
