using Reembolso.Core;

namespace Reembolso.Tests;

public class PoliticaTests
{
    [Fact]
    public void Politica_SoPadrao_TemOsNumerosDoEnunciado()
    {
        var padrao = PoliticasDeTeste.SoPadrao;

        Assert.Equal(100m, padrao.PisoNotaFiscal);
        Assert.Equal(50m, padrao.AcrescimoViagemPercentual);
        Assert.Equal(60m, padrao.LimiteDe("alimentacao")!.Limite);
        Assert.Equal(80m, padrao.LimiteDe("transporte_urbano")!.Limite);
        Assert.Equal(250m, padrao.LimiteDe("hospedagem")!.Limite);
    }

    [Fact]
    public void Politica_SoPadrao_HospedagemEPorDiaria_OutrasSaoPorDia()
    {
        var padrao = PoliticasDeTeste.SoPadrao;

        Assert.Equal(Periodicidade.Diaria, padrao.LimiteDe("hospedagem")!.Periodicidade);
        Assert.Equal(Periodicidade.Dia, padrao.LimiteDe("alimentacao")!.Periodicidade);
        Assert.Equal(Periodicidade.Dia, padrao.LimiteDe("transporte_urbano")!.Periodicidade);
    }

    [Fact]
    public void RN005_CategoriaForaDaPolitica_NaoTemLimite()
    {
        Assert.Null(PoliticasDeTeste.SoPadrao.LimiteDe("coworking"));
        Assert.Null(PoliticasDeTeste.SoPadrao.LimiteDe("transporteurbano"));
        Assert.Null(PoliticasDeTeste.SoPadrao.LimiteDe(""));
    }
}
