using Reembolso.Core;

namespace Reembolso.Tests;

public class PoliticaTests
{
    [Fact]
    public void Politica_V3_TemOsNumerosDoEnunciado()
    {
        var v3 = PoliticasDeTeste.V3;

        Assert.Equal(100m, v3.PisoNotaFiscal);
        Assert.Equal(50m, v3.AcrescimoViagemPercentual);
        Assert.Equal(60m, v3.LimiteDe("alimentacao")!.Limite);
        Assert.Equal(80m, v3.LimiteDe("transporte_urbano")!.Limite);
        Assert.Equal(250m, v3.LimiteDe("hospedagem")!.Limite);
    }

    [Fact]
    public void Politica_V3_HospedagemEPorDiaria_OutrasSaoPorDia()
    {
        var v3 = PoliticasDeTeste.V3;

        Assert.Equal(Periodicidade.Diaria, v3.LimiteDe("hospedagem")!.Periodicidade);
        Assert.Equal(Periodicidade.Dia, v3.LimiteDe("alimentacao")!.Periodicidade);
        Assert.Equal(Periodicidade.Dia, v3.LimiteDe("transporte_urbano")!.Periodicidade);
    }

    [Fact]
    public void RN005_CategoriaForaDaPolitica_NaoTemLimite()
    {
        Assert.Null(PoliticasDeTeste.V3.LimiteDe("coworking"));
        Assert.Null(PoliticasDeTeste.V3.LimiteDe("transporteurbano"));
        Assert.Null(PoliticasDeTeste.V3.LimiteDe(""));
    }
}
