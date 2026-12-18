using System.Globalization;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class NormalizadorTests
{
    // RN-001

    [Theory]
    [InlineData("33.333", "33.33")]
    [InlineData("33.335", "33.34")]
    [InlineData("33.334", "33.33")]
    [InlineData("33.336", "33.34")]
    [InlineData("100.004", "100.00")]
    [InlineData("0.004", "0.00")]
    [InlineData("0.005", "0.01")]
    [InlineData("72.50", "72.50")]
    [InlineData("-45", "-45.00")]
    [InlineData("-45.005", "-45.01")]
    [InlineData("-0.005", "-0.01")]
    public void RN001_Arredonda_MetadeParaCima(string valor, string esperado)
    {
        var arredondado = Normalizador.ArredondarValor(Decimal(valor));

        Assert.Equal(Decimal(esperado), arredondado);
    }

    [Fact]
    public void RN001_Normalizar_GuardaOValorArredondadoSemAlterarOOriginal()
    {
        var normalizada = Normalizador.Normalizar(Despesa("d-011", "alimentacao", 33.333m), 10);

        Assert.Equal(33.33m, normalizada.ValorArredondado);
        Assert.Equal(33.333m, normalizada.Despesa.Valor);
    }

    // RN-002

    [Theory]
    [InlineData("ALIMENTACAO", "alimentacao")]
    [InlineData("Alimentação", "alimentacao")]
    [InlineData("alimentacao", "alimentacao")]
    [InlineData("  Hospedagem  ", "hospedagem")]
    public void RN002_Categoria_IgnoraCaixaAcentoEspaco(string declarada, string esperada)
    {
        Assert.Equal(esperada, Normalizador.PadronizarTexto(declarada));
    }

    [Theory]
    [InlineData("Transporte Urbano")]
    [InlineData("transporte-urbano")]
    [InlineData(" transporte / urbano ")]
    [InlineData("TRANSPORTE__URBANO")]
    [InlineData("Transporte_Urbano")]
    [InlineData("transporte.urbano")]
    [InlineData("-Transporte - Urbano-")]
    public void RN002_Separadores_ViramUnderscore(string declarada)
    {
        Assert.Equal("transporte_urbano", Normalizador.PadronizarTexto(declarada));
    }

    [Fact]
    public void RN002_Separadores_CafeEBar_ViraCafeBar()
    {
        Assert.Equal("cafe_bar", Normalizador.PadronizarTexto("Café & Bar"));
    }

    [Fact]
    public void RN002_SemSeparador_NaoEDaPolitica()
    {
        var padronizada = Normalizador.PadronizarTexto("transporteurbano");

        Assert.Equal("transporteurbano", padronizada);
        Assert.NotEqual("transporte_urbano", padronizada);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("---")]
    [InlineData(" / ")]
    [InlineData("***_***")]
    public void RN002_SoSimbolos_FicaVazia(string declarada)
    {
        Assert.Equal("", Normalizador.PadronizarTexto(declarada));
    }

    [Fact]
    public void RN002_Digitos_SaoPreservados()
    {
        Assert.Equal("categoria_2", Normalizador.PadronizarTexto("Categoria 2"));
    }

    [Theory]
    [InlineData("Bistro Central", "bistro-central")]
    [InlineData("Padaria União", "padaria uniao")]
    [InlineData("  RESTAURANTE   TAVOLA ", "restaurante-tavola")]
    public void RN002_ChaveDoFornecedor_IgualaGrafiasDiferentes(string a, string b)
    {
        Assert.Equal(Normalizador.PadronizarTexto(a), Normalizador.PadronizarTexto(b));
    }

    [Fact]
    public void RN002_ChaveDoFornecedor_PadronizaSemAlterarOTexto()
    {
        var despesa = Despesa("d-006", "alimentacao", 54.90m) with { Fornecedor = "Bistro Central" };

        var normalizada = Normalizador.Normalizar(despesa, 0);

        Assert.Equal("bistro_central", Normalizador.PadronizarTexto(normalizada.Despesa.Fornecedor));
        Assert.Equal("Bistro Central", normalizada.Despesa.Fornecedor);
    }

    [Fact]
    public void RN002_PadronizacaoNaoDependeDaCultura()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            Assert.Equal("alimentacao", Normalizador.PadronizarTexto("ALIMENTACAO"));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    // Normalizar

    [Fact]
    public void Normalizar_Lista_MantemAOrdemEAPosicaoDaEntrada()
    {
        var despesas = new[]
        {
            Despesa("d-014", "ALIMENTACAO", 61m),
            Despesa("d-005", "coworking", 89m),
            Despesa("d-011", "Alimentação", 33.333m),
        };

        var normalizadas = Normalizador.Normalizar(despesas);

        Assert.Equal(new[] { "d-014", "d-005", "d-011" }, normalizadas.Select(n => n.Despesa.Id));
        Assert.Equal(new[] { 0, 1, 2 }, normalizadas.Select(n => n.Posicao));
        Assert.Equal(new[] { "alimentacao", "coworking", "alimentacao" }, normalizadas.Select(n => n.CategoriaPadronizada));
        Assert.Equal(new[] { 61m, 89m, 33.33m }, normalizadas.Select(n => n.ValorArredondado));
    }

    private static decimal Decimal(string texto) => decimal.Parse(texto, CultureInfo.InvariantCulture);

    private static Despesa Despesa(string id, string categoria, decimal valor) =>
        new(id, new DateOnly(2026, 7, 1), categoria, "descrição", "Fornecedor", valor, true);
}
