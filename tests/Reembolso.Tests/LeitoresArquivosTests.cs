using Reembolso.Cli;
using Reembolso.Core;

namespace Reembolso.Tests;

public class LeitoresArquivosTests
{
    private static string RaizDoRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Reembolso.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Raiz do repositório (Reembolso.sln) não encontrada.");
    }

    private static string Caminho(string relativo) => Path.Combine(RaizDoRepositorio(), relativo);

    private const string PoliticaMinima = """
        {
          "versao": "vX", "vigencia": "2026-07-01", "moeda_base": "BRL",
          "padrao": { "alimentacao": { "limite": 60, "periodicidade": "dia" },
                      "hospedagem": { "limite": 250, "periodicidade": "diaria" } },
          "nota_fiscal_obrigatoria_acima_de": 100,
          "acrescimo_em_viagem_percentual": 50
        }
        """;

    private static SolicitacaoInvalidaException Rejeita(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorPolitica.Ler(json));

    [Fact]
    public void RN012_Politica_LeArquivoV4()
    {
        var p = LeitorPolitica.LerArquivo(Caminho("Envelope-02/politica-v4.json"));

        Assert.Equal("v4", p.Versao);
        Assert.Equal(new DateOnly(2026, 7, 1), p.Vigencia);
        Assert.Equal(100m, p.PisoNotaFiscal);
        Assert.Equal(50m, p.AcrescimoViagemPercentual);
        Assert.Equal(new LimiteCategoria(60m, Periodicidade.Dia), p.Padrao["alimentacao"]);
        Assert.Equal(new LimiteCategoria(80m, Periodicidade.Dia), p.Padrao["transporte_urbano"]);
        Assert.Equal(new LimiteCategoria(250m, Periodicidade.Diaria), p.Padrao["hospedagem"]);
        Assert.Equal(3, p.Padrao.Count);

        Assert.Equal(3, p.CentrosCusto.Count);
        var eng = p.CentrosCusto["cc_eng_plataforma"];
        Assert.Equal(new LimiteCategoria(75m, Periodicidade.Dia), eng["alimentacao"]);
        Assert.Equal(new LimiteCategoria(80m, Periodicidade.Dia), eng["transporte_urbano"]);
        Assert.Equal(new LimiteCategoria(0m, Periodicidade.Diaria), eng["hospedagem"]);
        var com = p.CentrosCusto["cc_comercial"];
        Assert.Equal(new LimiteCategoria(90m, Periodicidade.Dia), com["alimentacao"]);
        Assert.Equal(new LimiteCategoria(150m, Periodicidade.Dia), com["transporte_urbano"]);
        Assert.Equal(new LimiteCategoria(400m, Periodicidade.Diaria), com["hospedagem"]);
        Assert.Equal(new LimiteCategoria(300m, Periodicidade.Dia), com["representacao"]);
        var adm = p.CentrosCusto["cc_adm"];
        Assert.Equal(new LimiteCategoria(45m, Periodicidade.Dia), adm["alimentacao"]);
        Assert.Equal(new LimiteCategoria(60m, Periodicidade.Dia), adm["transporte_urbano"]);
        Assert.Equal(2, adm.Count);
    }

    [Fact]
    public void RN012_Politica_LimiteNegativo_Rejeita()
    {
        var e = Rejeita(PoliticaMinima.Replace("\"limite\": 60", "\"limite\": -1"));
        Assert.Contains("padrao.alimentacao.limite", e.Message);
    }

    [Fact]
    public void RN012_Politica_PeriodicidadeInvalida_Rejeita()
    {
        var e = Rejeita(PoliticaMinima.Replace("\"periodicidade\": \"dia\"", "\"periodicidade\": \"semana\""));
        Assert.Contains("padrao.alimentacao.periodicidade", e.Message);

        // "diaria" só vale para a hospedagem.
        var e2 = Rejeita(PoliticaMinima.Replace("\"periodicidade\": \"dia\"", "\"periodicidade\": \"diaria\""));
        Assert.Contains("padrao.alimentacao.periodicidade", e2.Message);
    }

    [Fact]
    public void RN012_Politica_HospedagemNaoDiaria_Rejeita()
    {
        var e = Rejeita(PoliticaMinima.Replace("\"periodicidade\": \"diaria\"", "\"periodicidade\": \"dia\""));
        Assert.Contains("padrao.hospedagem.periodicidade", e.Message);
    }

    [Fact]
    public void RN012_Politica_MoedaBaseNaoBRL_Rejeita()
    {
        var e = Rejeita(PoliticaMinima.Replace("\"moeda_base\": \"BRL\"", "\"moeda_base\": \"USD\""));
        Assert.Contains("moeda_base", e.Message);
    }

    [Theory]
    [InlineData("\"versao\": \"vX\",", "versao")]
    [InlineData("\"vigencia\": \"2026-07-01\",", "vigencia")]
    [InlineData("\"moeda_base\": \"BRL\",", "moeda_base")]
    [InlineData("\"nota_fiscal_obrigatoria_acima_de\": 100,", "nota_fiscal_obrigatoria_acima_de")]
    [InlineData("\"acrescimo_em_viagem_percentual\": 50", "acrescimo_em_viagem_percentual")]
    public void RN012_Politica_CampoAusente_CitaOCampo(string trecho, string campo)
    {
        var json = PoliticaMinima.Replace(trecho, string.Empty);
        if (campo == "acrescimo_em_viagem_percentual")
        {
            json = json.Replace("\"nota_fiscal_obrigatoria_acima_de\": 100,", "\"nota_fiscal_obrigatoria_acima_de\": 100");
        }

        var e = Rejeita(json);
        Assert.Contains(campo, e.Message);
    }

    [Fact]
    public void RN012_Politica_PadraoAusente_CitaOCampo()
    {
        var e = Rejeita("""
            { "versao": "v", "vigencia": "2026-07-01", "moeda_base": "BRL",
              "nota_fiscal_obrigatoria_acima_de": 100, "acrescimo_em_viagem_percentual": 50 }
            """);
        Assert.Contains("padrao", e.Message);
    }

    [Fact]
    public void RN012_Politica_PisoOuAcrescimoNegativo_Rejeita()
    {
        Assert.Contains("nota_fiscal_obrigatoria_acima_de", Rejeita(PoliticaMinima.Replace("acima_de\": 100", "acima_de\": -1")).Message);
        Assert.Contains("acrescimo_em_viagem_percentual", Rejeita(PoliticaMinima.Replace("percentual\": 50", "percentual\": -5")).Message);
    }

    [Fact]
    public void RN012_Politica_PercentualComTresCasas_RejeitaCitandoOCampo()
    {
        var e = Rejeita(PoliticaMinima.Replace("percentual\": 50", "percentual\": 12.345"));
        Assert.Contains("acrescimo_em_viagem_percentual", e.Message);
    }

    [Theory]
    [InlineData("12.5", "12.5")]
    [InlineData("12.25", "12.25")]
    [InlineData("12.50", "12.5")]
    public void RN012_Politica_PercentualComDuasCasas_Aceita(string texto, string esperado)
    {
        var p = LeitorPolitica.Ler(PoliticaMinima.Replace("percentual\": 50", $"percentual\": {texto}"));
        Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture), p.AcrescimoViagemPercentual);
    }

    [Fact]
    public void RN012_Cambio_TaxaComTresCasas_RejeitaCitandoOCampo()
    {
        var e = Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler("""{ "moeda_base": "BRL", "taxas": { "2026-07-13": { "EUR": 5.931 } } }"""));
        Assert.Contains("taxas.2026-07-13.EUR", e.Message);
    }

    [Fact]
    public void RN012_Cambio_TaxaComZerosADireita_Aceita()
    {
        var c = LeitorCambio.Ler("""{ "moeda_base": "BRL", "taxas": { "2026-07-13": { "EUR": 5.930 } } }""");
        Assert.Equal(5.93m, c.Taxas[new DateOnly(2026, 7, 13)]["EUR"]);
    }

    [Fact]
    public void RN012_Politica_DataInvalidaOuJsonMalformado_Rejeita()
    {
        Assert.Contains("vigencia", Rejeita(PoliticaMinima.Replace("2026-07-01", "01/07/2026")).Message);
        Rejeita("{ nao é json");
    }

    [Fact]
    public void RN012_Politica_ArquivoInexistente_Rejeita() =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorPolitica.LerArquivo(Caminho("nao-existe.json")));

    [Fact]
    public void Politica_SoPadraoArquivo_TemOsNumerosDoEnunciado()
    {
        var p = LeitorPolitica.LerArquivo(Caminho("exemplos/politica-padrao.json"));

        Assert.Equal(new LimiteCategoria(60m, Periodicidade.Dia), p.Padrao["alimentacao"]);
        Assert.Equal(new LimiteCategoria(80m, Periodicidade.Dia), p.Padrao["transporte_urbano"]);
        Assert.Equal(new LimiteCategoria(250m, Periodicidade.Diaria), p.Padrao["hospedagem"]);
        Assert.Equal(3, p.Padrao.Count);
        Assert.Equal(100m, p.PisoNotaFiscal);
        Assert.Equal(50m, p.AcrescimoViagemPercentual);
        Assert.Empty(p.CentrosCusto);
    }

    [Fact]
    public void RN012_Cambio_LeArquivo()
    {
        var c = LeitorCambio.LerArquivo(Caminho("Envelope-02/cambio.json"));

        Assert.Equal(12, c.Taxas.Count);
        Assert.Equal(5.42m, c.Taxas[new DateOnly(2026, 7, 13)]["USD"]);
        Assert.Equal(5.91m, c.Taxas[new DateOnly(2026, 7, 13)]["EUR"]);
        Assert.Equal(5.96m, c.Taxas[new DateOnly(2026, 7, 17)]["EUR"]);
        Assert.Equal(6.02m, c.Taxas[new DateOnly(2026, 7, 28)]["EUR"]);
        Assert.False(c.Taxas.ContainsKey(new DateOnly(2026, 7, 18)));
    }

    [Fact]
    public void RN012_Cambio_MoedaEmMinusculas_ViraMaiuscula()
    {
        var c = LeitorCambio.Ler("""{ "moeda_base": "BRL", "taxas": { "2026-07-13": { "usd": 5.42 } } }""");
        Assert.Equal(5.42m, c.Taxas[new DateOnly(2026, 7, 13)]["USD"]);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5.4")]
    public void RN012_Cambio_TaxaNaoPositiva_Rejeita(string taxa)
    {
        var e = Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler($$"""{ "moeda_base": "BRL", "taxas": { "2026-07-13": { "USD": {{taxa}} } } }"""));
        Assert.Contains("taxas.2026-07-13.USD", e.Message);
    }

    [Fact]
    public void RN012_Cambio_DataInvalida_Rejeita()
    {
        var e = Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler("""{ "moeda_base": "BRL", "taxas": { "13/07/2026": { "USD": 5.4 } } }"""));
        Assert.Contains("13/07/2026", e.Message);
    }

    [Fact]
    public void RN012_Cambio_MoedaBaseOuTaxasInvalidas_Rejeita()
    {
        Assert.Contains("moeda_base", Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler("""{ "moeda_base": "USD", "taxas": {} }""")).Message);
        Assert.Contains("taxas", Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler("""{ "moeda_base": "BRL" }""")).Message);
        Assert.Contains("taxas.2026-07-13.USD", Assert.Throws<SolicitacaoInvalidaException>(() =>
            LeitorCambio.Ler("""{ "moeda_base": "BRL", "taxas": { "2026-07-13": { "USD": "5" } } }""")).Message);
    }
}
