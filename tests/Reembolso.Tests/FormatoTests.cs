using System.Globalization;
using Reembolso.Core.Justificativas;

namespace Reembolso.Tests;

public class FormatoTests
{
    [Theory]
    [InlineData("50", "50")]
    [InlineData("50.0", "50")]
    [InlineData("25", "25")]
    [InlineData("12.5", "12,5")]
    [InlineData("12.50", "12,5")]
    [InlineData("12.25", "12,25")]
    [InlineData("0", "0")]
    public void Justificativa_Percentual_AteDuasCasasSemZerosADireita(string valor, string esperado)
    {
        Assert.Equal(esperado, Formato.Percentual(decimal.Parse(valor, CultureInfo.InvariantCulture)));
    }

    [Theory]
    [InlineData("50", "50")]
    [InlineData("12.5", "12,5")]
    public void Formato_Percentual_SemSimboloEComVirgula(string valor, string esperado)
    {
        Assert.Equal(esperado, Formato.Percentual(decimal.Parse(valor, CultureInfo.InvariantCulture)));
    }

    [Theory]
    [InlineData("1250.00", "R$ 1.250,00")]
    [InlineData("60", "R$ 60,00")]
    [InlineData("12.5", "R$ 12,50")]
    [InlineData("0", "R$ 0,00")]
    [InlineData("1234567.89", "R$ 1.234.567,89")]
    [InlineData("-45", "-R$ 45,00")]
    public void Formato_Dinheiro_IndependeDaCultura(string valor, string esperado)
    {
        var decimalValor = decimal.Parse(valor, CultureInfo.InvariantCulture);
        var original = CultureInfo.CurrentCulture;
        try
        {
            foreach (var nome in new[] { "pt-BR", "en-US", "de-DE", "fr-FR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(nome);
                Assert.Equal(esperado, Formato.Dinheiro(decimalValor));
            }

            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Assert.Equal(esperado, Formato.Dinheiro(decimalValor));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void Formato_Data_ddMMaaaa()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal("03/07/2026", Formato.Data(new DateOnly(2026, 7, 3)));
            Assert.Equal("31/12/2026", Formato.Data(new DateOnly(2026, 12, 31)));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData(1, "1 diária")]
    [InlineData(2, "2 diárias")]
    [InlineData(31, "31 diárias")]
    public void Formato_Diarias_SingularEPlural(int quantidade, string esperado)
    {
        Assert.Equal(esperado, Formato.Diarias(quantidade));
    }

    [Fact]
    public void Formato_Diarias_ZeroOuNegativo_Rejeita()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Formato.Diarias(0));
    }

    [Theory]
    [InlineData("d-001", "d-001")]
    [InlineData("d-001,d-002", "d-001 e d-002")]
    [InlineData("d-001,d-002,d-003", "d-001, d-002 e d-003")]
    public void Formato_Ids_ListaEmPortugues(string ids, string esperado)
    {
        Assert.Equal(esperado, Formato.Ids(ids.Split(',')));
    }

    [Fact]
    public void Formato_Ids_ListaVazia_Rejeita()
    {
        Assert.Throws<ArgumentException>(() => Formato.Ids([]));
    }
}
