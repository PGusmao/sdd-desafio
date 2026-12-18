using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class ResolvedorDuplicatasTests
{
    private static readonly DateOnly Dia = new(2025, 3, 10);
    private static readonly Periodo Marco = new("2025-03", new DateOnly(2025, 3, 1), new DateOnly(2025, 3, 31));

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
        ResolvedorDuplicatas.Resolver(despesas, Marco).Copias;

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

    // RN-006 na hospedagem (AMB-024): a escolha da mantida olha as diárias e a mantida herda a nota

    private static DespesaNormalizada Hospedagem(string id, int posicao, string descricao, bool nota) =>
        Item(id, posicao, categoria: "hospedagem", fornecedor: "Hotel Sol", valor: 400m, nota: nota, descricao: descricao);

    private static ResolucaoDuplicatas Resolucao(params DespesaNormalizada[] despesas) =>
        ResolvedorDuplicatas.Resolver(despesas, Marco);

    [Fact]
    public void RN006_Hospedagem_MantidaTemDiariasValidas_ERecebeANota()
    {
        // Aceite da RN-006: d-a com nota e "0 diarias"; d-b sem nota e "2 pernoites".
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "0 diarias", nota: true),
            Hospedagem("d-b", 1, "2 pernoites", nota: false));

        Assert.Equal(new Dictionary<string, string> { ["d-a"] = "d-b" }, resolucao.Copias);
        Assert.Equal(new HashSet<string> { "d-b" }, resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_Hospedagem_ComNotaEDiariasValidas_Mantem()
    {
        // A primeira com diárias válidas e nota vence, ainda que uma anterior sem nota seja válida.
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "2 diarias", nota: false),
            Hospedagem("d-b", 1, "3 noites", nota: true),
            Hospedagem("d-c", 2, "2 diarias", nota: true));

        Assert.Equal(new Dictionary<string, string> { ["d-a"] = "d-b", ["d-c"] = "d-b" }, resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_Hospedagem_SemNotaEmNenhuma_MantemAPrimeiraComDiariasValidas()
    {
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "0 diarias", nota: false),
            Hospedagem("d-b", 1, "2 diarias", nota: false),
            Hospedagem("d-c", 2, "3 diarias", nota: false));

        Assert.Equal(new Dictionary<string, string> { ["d-a"] = "d-b", ["d-c"] = "d-b" }, resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_Hospedagem_NenhumaValida_VigoraARegraGeral()
    {
        // Nenhuma cópia tem diárias válidas: mantém-se a primeira com nota (a mantida será recusada
        // depois por DIARIAS_INVALIDAS) e nada é herdado, pois ela mesma tem nota.
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "0 diarias", nota: false),
            Hospedagem("d-b", 1, "Hotel -2 diarias", nota: true));

        Assert.Equal(new Dictionary<string, string> { ["d-a"] = "d-b" }, resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_Hospedagem_NenhumaValidaESemNota_MantemAPrimeira()
    {
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "0 diarias", nota: false),
            Hospedagem("d-b", 1, "99999999 diarias", nota: false));

        Assert.Equal(new Dictionary<string, string> { ["d-b"] = "d-a" }, resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_Hospedagem_CopiasDeDiariasDiferentes_NaoSaoMescladasSeOValorDifere()
    {
        // AMB-024: só se mescla o que a RN-006 chama de cópia (mesma data, categoria, fornecedor e valor).
        var resolucao = Resolucao(
            Hospedagem("d-a", 0, "0 diarias", nota: true),
            Item("d-b", 1, categoria: "hospedagem", fornecedor: "Hotel Sol", valor: 410m, nota: false, descricao: "2 pernoites"));

        Assert.Empty(resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }

    [Fact]
    public void RN006_NaoHospedagem_NaoOlhaADescricaoNemHerdaNota()
    {
        // Fora da hospedagem a regra é a de sempre: a primeira com nota, e ela já tem nota.
        var resolucao = Resolucao(
            Item("a", 0, descricao: "0 diarias", nota: false),
            Item("b", 1, descricao: "2 pernoites", nota: true));

        Assert.Equal(new Dictionary<string, string> { ["a"] = "b" }, resolucao.Copias);
        Assert.Empty(resolucao.MantidasComNotaHerdada);
    }
}
