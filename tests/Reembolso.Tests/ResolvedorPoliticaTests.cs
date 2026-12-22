using Reembolso.Core;

namespace Reembolso.Tests;

/// <summary>RN-013. Dados montados a partir de Envelope-02/politica-v4.json; esperados copiados da spec.</summary>
public class ResolvedorPoliticaTests
{
    private static LimiteCategoria Dia(decimal v) => new(v, Periodicidade.Dia);
    private static LimiteCategoria Diaria(decimal v) => new(v, Periodicidade.Diaria);

    private static readonly Politica V4 = new(
        "v4",
        new DateOnly(2026, 7, 1),
        100m,
        50m,
        new Dictionary<string, LimiteCategoria>
        {
            ["alimentacao"] = Dia(60m),
            ["transporte_urbano"] = Dia(80m),
            ["hospedagem"] = Diaria(250m),
        },
        new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>>
        {
            ["CC-ENG-PLATAFORMA"] = new Dictionary<string, LimiteCategoria>
            {
                ["alimentacao"] = Dia(75m),
                ["transporte_urbano"] = Dia(80m),
                ["hospedagem"] = Diaria(0m),
            },
            ["CC-COMERCIAL"] = new Dictionary<string, LimiteCategoria>
            {
                ["alimentacao"] = Dia(90m),
                ["transporte_urbano"] = Dia(150m),
                ["hospedagem"] = Diaria(400m),
                ["representacao"] = Dia(300m),
            },
            ["CC-ADM"] = new Dictionary<string, LimiteCategoria>
            {
                ["alimentacao"] = Dia(45m),
                ["transporte_urbano"] = Dia(60m),
            },
        });

    [Fact]
    public void RN013_CentroComEntrada_UsaOCentroDeCusto()
    {
        var p = ResolvedorPolitica.Resolver(V4, "CC-COMERCIAL");

        var alimentacao = p.LimiteDe("alimentacao")!;
        Assert.Equal(90m, alimentacao.Limite);
        Assert.Equal(OrigemPolitica.CentroCusto, alimentacao.Origem);
        var representacao = p.LimiteDe("representacao")!;
        Assert.Equal(300m, representacao.Limite);
        Assert.Equal(Periodicidade.Dia, representacao.Periodicidade);
        Assert.Equal(OrigemPolitica.CentroCusto, representacao.Origem);
    }

    [Fact]
    public void RN013_CentroSemEntrada_UsaOPadrao()
    {
        var p = ResolvedorPolitica.Resolver(V4, "CC-SUPORTE-N2");

        var alimentacao = p.LimiteDe("alimentacao")!;
        Assert.Equal(60m, alimentacao.Limite);
        Assert.Equal(OrigemPolitica.Padrao, alimentacao.Origem);
        Assert.Null(p.LimiteDe("representacao"));
        Assert.Equal(3, p.Limites.Count);
    }

    [Fact]
    public void RN013_CategoriaOmitida_CaiNoPadrao()
    {
        var p = ResolvedorPolitica.Resolver(V4, "CC-ADM");

        var alimentacao = p.LimiteDe("alimentacao")!;
        Assert.Equal(45m, alimentacao.Limite);
        Assert.Equal(OrigemPolitica.CentroCusto, alimentacao.Origem);
        var hospedagem = p.LimiteDe("hospedagem")!;
        Assert.Equal(250m, hospedagem.Limite);
        Assert.Equal(Periodicidade.Diaria, hospedagem.Periodicidade);
        Assert.Equal(OrigemPolitica.Padrao, hospedagem.Origem);
    }

    [Fact]
    public void RN013_CategoriaDeNenhum_NaoEDaPolitica()
    {
        Assert.Null(ResolvedorPolitica.Resolver(V4, "CC-ADM").LimiteDe("representacao"));
        Assert.Null(ResolvedorPolitica.Resolver(V4, "CC-COMERCIAL").LimiteDe("coworking"));
    }

    [Fact]
    public void RN013_CentroDeCusto_ComparaPadronizado()
    {
        var p = ResolvedorPolitica.Resolver(V4, "cc-comercial");

        Assert.Equal("cc-comercial", p.CentroCusto);
        Assert.Equal(OrigemPolitica.CentroCusto, p.Origem);
        Assert.Equal(90m, p.LimiteDe("alimentacao")!.Limite);
        Assert.Equal(300m, p.LimiteDe("representacao")!.Limite);
    }

    [Fact]
    public void RN013_Origem_PorCategoriaEGeral()
    {
        var adm = ResolvedorPolitica.Resolver(V4, "CC-ADM");
        var suporte = ResolvedorPolitica.Resolver(V4, "CC-SUPORTE-N2");

        Assert.Equal(OrigemPolitica.CentroCusto, adm.Origem);
        Assert.Equal(OrigemPolitica.Padrao, suporte.Origem);
        Assert.All(suporte.Limites, l => Assert.Equal(OrigemPolitica.Padrao, l.Origem));
        Assert.Equal(["alimentacao", "hospedagem", "transporte_urbano"], adm.Limites.Select(l => l.Categoria));
        Assert.Equal(["alimentacao", "hospedagem", "representacao", "transporte_urbano"],
            ResolvedorPolitica.Resolver(V4, "CC-COMERCIAL").Limites.Select(l => l.Categoria));
        Assert.Equal("v4", adm.Versao);
        Assert.Equal(new DateOnly(2026, 7, 1), adm.Vigencia);
        Assert.Equal(100m, adm.PisoNotaFiscal);
        Assert.Equal(50m, adm.AcrescimoViagemPercentual);
    }
}
