using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class CalendarioViagemDiariasTests
{
    // Período de 31 dias (julho/2026) usado pela spec no exemplo "31 noites".
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    // RN-008 — todos os exemplos da tabela da spec

    [Theory]
    [InlineData("Hotel Rio - 2 diarias", 2)]
    [InlineData("Airbnb 3 noites", 3)]
    [InlineData("Hotel Copa, 2 Diárias", 2)]
    [InlineData("2diarias", 2)]
    [InlineData("4   PERNOITES", 4)]
    [InlineData("1 pernoite", 1)]
    [InlineData("2 noites e 3 diarias", 2)]
    [InlineData("Apto2 noites", 1)]
    [InlineData("Hotel centro", 1)]
    [InlineData("Duas noites", 1)]
    [InlineData("1,5 diarias", 1)]
    [InlineData("2 diariamente", 1)]
    [InlineData("0 noites", 1)]
    [InlineData("31 noites", 31)]
    [InlineData("99999999 noites", 1)]
    public void RN008_ExemplosDaTabelaDaSpec(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Hotel Rio - 2 diarias", 2)]
    [InlineData("Airbnb 3 noites", 3)]
    [InlineData("4 pernoites", 4)]
    [InlineData("1 pernoite", 1)]
    [InlineData("2 diária", 2)]
    public void RN008_LeDiariasNoitesEPernoites(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("2diarias", 2)]
    [InlineData("3noites", 3)]
    [InlineData("4   PERNOITES", 4)]
    public void RN008_EspacoOpcional(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("2 noites e 3 diarias", 2)]
    [InlineData("Duas noites, depois 3 diarias", 3)]
    [InlineData("Apto2 noites, 4 pernoites", 4)]
    public void RN008_PrimeiraOcorrenciaValida(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Hotel centro")]
    [InlineData("")]
    [InlineData("0 noites")]
    [InlineData("00 diarias")]
    public void RN008_SemPadraoOuZero_Vale1(string descricao)
    {
        Assert.Equal(1, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("1,5 diarias")]
    [InlineData("1.5 diarias")]
    [InlineData("Apto2 noites")]
    [InlineData("2diariamente")]
    [InlineData("2 diariamente")]
    [InlineData("3 noitesx")]
    [InlineData("Duas noites")]
    [InlineData("٢ noites")] // dígito árabe-índico: o número só aceita 0-9
    [InlineData("٢2 noites")] // colado em dígito Unicode não vale
    public void RN008_DecimalNumeroColadoOuPalavraMaior_Vale1(string descricao)
    {
        Assert.Equal(1, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("99999999 noites")]
    [InlineData("32 noites")]
    [InlineData("99999999999999999999 noites")] // estoura int: conta como maior que o período
    public void RN008_AcimaDosDiasDoPeriodo_Vale1(string descricao)
    {
        Assert.Equal(1, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Fact]
    public void RN008_NoLimiteDosDiasDoPeriodo_ValeOQueEstaEscrito()
    {
        var periodo = new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 5));

        Assert.Equal(5, CalendarioViagem.ExtrairDiarias("5 noites", periodo));
        Assert.Equal(1, CalendarioViagem.ExtrairDiarias("6 noites", periodo));
    }

    [Fact]
    public void RN008_DescricaoNula_LancaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CalendarioViagem.ExtrairDiarias(null!, Julho));
    }
}
