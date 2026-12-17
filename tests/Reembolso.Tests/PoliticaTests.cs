using Reembolso.Core;

namespace Reembolso.Tests;

public class PoliticaTests
{
    [Fact]
    public void Politica_V3_TemOsValoresDaPolitica()
    {
        var v3 = Politica.V3;

        Assert.Equal(60m, v3.LimiteDiarioAlimentacao);
        Assert.Equal(80m, v3.LimiteDiarioTransporteUrbano);
        Assert.Equal(250m, v3.LimitePorDiariaHospedagem);
        Assert.Equal(100m, v3.PisoNotaFiscal);
        Assert.Equal(1.5m, v3.FatorViagem);
        Assert.Equivalent(
            new[] { CategoriaPolitica.Alimentacao, CategoriaPolitica.TransporteUrbano },
            v3.CategoriasAmpliadasEmViagem);
    }

    [Theory]
    [InlineData(CategoriaPolitica.Alimentacao, false, 60)]
    [InlineData(CategoriaPolitica.Alimentacao, true, 90)]
    [InlineData(CategoriaPolitica.TransporteUrbano, false, 80)]
    [InlineData(CategoriaPolitica.TransporteUrbano, true, 120)]
    public void Politica_V3_LimiteDiario_AmpliaEmViagem(CategoriaPolitica categoria, bool emViagem, int esperado)
    {
        Assert.Equal((decimal)esperado, Politica.V3.LimiteDiario(categoria, emViagem));
    }

    [Fact]
    public void Politica_V3_HospedagemNaoTemLimiteDiario()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Politica.V3.LimiteDiario(CategoriaPolitica.Hospedagem, emViagem: true));
    }
}
