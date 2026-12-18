using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class CalendarioViagemDiariasTests
{
    // Período de 31 dias (julho/2026) usado pela spec no exemplo "31 diarias".
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    // RN-008 — todas as linhas da tabela da spec (null = quantidade inválida, hospedagem recusada)

    [Theory]
    [InlineData("Hotel Rio - 2 diarias", 2)]
    [InlineData("Hotel Copa, 2 Diárias", 2)]
    [InlineData("2diarias", 2)]
    [InlineData("4   PERNOITES", 4)]
    [InlineData("1 pernoite", 1)]
    [InlineData("Airbnb 3 noites", 3)]
    [InlineData("2 diariamente", 2)]
    [InlineData("2 pernoites e 3 diarias", 3)]
    [InlineData("2 noites e 3 diarias", 3)]
    [InlineData("5 noites (2 diarias)", 5)]
    [InlineData("Hotel 2-3 diarias", 3)]
    [InlineData("Hotel-2 diarias", 2)]
    [InlineData("02 diarias", 2)]
    [InlineData("31 diarias", 31)]
    [InlineData("Hotel", 1)]
    [InlineData("Hotel centro", 1)]
    [InlineData("Apto2 diarias", 1)]
    [InlineData("Duas diarias", 1)]
    [InlineData("1,5 diarias", 1)]
    [InlineData("2 diariasx", 1)]
    [InlineData("0 diarias e 2 pernoites", 2)]
    [InlineData("Hotel -2 diarias e 3 pernoites", 3)]
    [InlineData("99999999 diarias e 2 pernoites", 2)]
    [InlineData("0 diarias", null)]
    [InlineData("Hotel -2 diarias", null)]
    [InlineData("99999999 diarias", null)]
    [InlineData("-99999999999999999999 diarias", null)]
    [InlineData("0 diarias e 99999999 pernoites", null)]
    public void RN008_ExemplosDaTabelaDaSpec(string descricao, int? esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Hotel Rio - 2 diarias", 2)]
    [InlineData("4 pernoites", 4)]
    [InlineData("1 pernoite", 1)]
    [InlineData("2 diária", 2)]
    [InlineData("2 DIÁRIAS", 2)]
    public void RN008_LeDiariasNoitesEPernoites(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Airbnb 3 noites", 3)]
    [InlineData("1 noite", 1)]
    [InlineData("3noites", 3)]
    [InlineData("4 NOITES", 4)]
    public void RN008_Noites_SaoLidas(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("2 diariamente", 2)]
    [InlineData("2diariamente", 2)]
    [InlineData("3 DIARIAMENTE", 3)]
    public void RN008_Diariamente_ELida(string descricao, int esperado)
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
    [InlineData("2 pernoites e 3 diarias", 3)]
    [InlineData("2 noites e 3 diarias", 3)]
    [InlineData("5 noites (2 diarias)", 5)]
    [InlineData("3 diarias e 2 pernoites", 3)]
    [InlineData("1 noite, 4 diarias, 2 pernoites", 4)]
    public void RN008_VariasOcorrencias_ValeAMaior(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("0 diarias e 2 pernoites", 2)]
    [InlineData("Hotel -2 diarias e 3 pernoites", 3)]
    [InlineData("99999999 diarias e 2 pernoites", 2)]
    [InlineData("99999999999999999999 diarias e 2 pernoites", 2)] // estoura int: maior que o período
    [InlineData("-99999999999999999999 diarias e 2 pernoites", 2)] // estoura int com sinal: negativo
    [InlineData("32 noites e 4 diarias", 4)]
    public void RN008_ZeroNegativoOuAbsurdo_SaoDescartados(string descricao, int esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Hotel")]
    [InlineData("Hotel centro")]
    [InlineData("")]
    [InlineData("Apto2 diarias")]
    [InlineData("Duas diarias")]
    [InlineData("1,5 diarias")]
    [InlineData("1.5 diarias")]
    [InlineData("2 diariasx")]
    [InlineData("3 noitesx")]
    [InlineData("٢ noites")] // dígito árabe-índico: o número só aceita 0-9
    [InlineData("٢2 noites")] // colado em dígito Unicode não vale
    public void RN008_SemOcorrencia_Vale1(string descricao)
    {
        Assert.Equal(1, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("Hotel -2 diarias", null)]
    [InlineData("-2 diarias", null)]
    [InlineData("(-2 diarias)", null)]
    [InlineData("Hotel-2 diarias", 2)]
    [InlineData("Hotel Rio - 2 diarias", 2)]
    [InlineData("Hotel - 2 diarias", 2)]
    [InlineData("Hotel 2-3 diarias", 3)]
    public void RN008_SinalDeMenos_SoColadoAoNumero(string descricao, int? esperado)
    {
        Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Theory]
    [InlineData("0 diarias")]
    [InlineData("00 diarias")]
    [InlineData("99999999 diarias")]
    [InlineData("32 noites")]
    [InlineData("-99999999999999999999 diarias")]
    [InlineData("99999999999999999999 noites")]
    [InlineData("0 diarias e 99999999 pernoites")]
    [InlineData("0 noites e -1 diarias")]
    public void RN008_NenhumaOcorrenciaValida_Invalida(string descricao)
    {
        Assert.Null(CalendarioViagem.ExtrairDiarias(descricao, Julho));
    }

    [Fact]
    public void RN008_NoLimiteDosDiasDoPeriodo_ValeOQueEstaEscrito()
    {
        var periodo = new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 5));

        Assert.Equal(5, CalendarioViagem.ExtrairDiarias("5 noites", periodo));
        Assert.Null(CalendarioViagem.ExtrairDiarias("6 noites", periodo));
        Assert.Equal(5, CalendarioViagem.ExtrairDiarias("6 noites e 5 diarias", periodo));
    }

    [Fact]
    public void RN008_PeriodoDeUmDia_AceitaSoUmaDiaria()
    {
        var periodo = new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 1));

        Assert.Equal(1, CalendarioViagem.ExtrairDiarias("1 diaria", periodo));
        Assert.Null(CalendarioViagem.ExtrairDiarias("2 diarias", periodo));
    }

    [Fact]
    public void RN008_DescricaoNula_LancaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CalendarioViagem.ExtrairDiarias(null!, Julho));
    }
}
