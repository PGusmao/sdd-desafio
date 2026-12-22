using Reembolso.Cli;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class LeitorSolicitacaoTests
{
    private const string Despesa0 =
        """{"id":"d-001","data":"2026-07-01","categoria":"alimentacao","descricao":"almoço","fornecedor":"Bar","valor":45.50,"tem_nota_fiscal":true}""";

    private static string Entrada(string despesas = "[" + Despesa0 + "]", string inicio = "2026-07-01", string fim = "2026-07-31")
        => $$"""
        {"colaborador":{"id":"c-1","nome":"Ana","centro_custo":"CC-10"},
         "periodo":{"competencia":"2026-07","inicio":"{{inicio}}","fim":"{{fim}}"},
         "despesas":{{despesas}}}
        """;

    private static string DespesaCom(string campo, string? novoTrecho)
    {
        // Substitui (ou remove, se nulo) um campo da despesa-base.
        var campos = new Dictionary<string, string>
        {
            ["id"] = "\"d-001\"",
            ["data"] = "\"2026-07-01\"",
            ["categoria"] = "\"alimentacao\"",
            ["descricao"] = "\"almoço\"",
            ["fornecedor"] = "\"Bar\"",
            ["valor"] = "45.50",
            ["tem_nota_fiscal"] = "true",
        };
        if (novoTrecho is null)
        {
            campos.Remove(campo);
        }
        else
        {
            campos[campo] = novoTrecho;
        }

        return "{" + string.Join(",", campos.Select(c => $"\"{c.Key}\":{c.Value}")) + "}";
    }

    private static SolicitacaoInvalidaException Rejeita(string json)
        => Assert.Throws<SolicitacaoInvalidaException>(() => LeitorSolicitacao.Ler(json));

    [Fact]
    public void Entrada_Valida_LeTodosOsCampos()
    {
        var s = LeitorSolicitacao.Ler(Entrada());

        Assert.Equal(new Colaborador("c-1", "Ana", "CC-10"), s.Colaborador);
        Assert.Equal(new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)), s.Periodo);
        var d = Assert.Single(s.Despesas);
        Assert.Equal(new Despesa("d-001", new DateOnly(2026, 7, 1), "alimentacao", "almoço", "Bar", 45.50m, true), d);
    }

    [Fact]
    public void Entrada_CamposNaoListados_SaoIgnorados()
    {
        var json = """
            {"extra":1,"colaborador":{"id":"c","nome":"n","centro_custo":"x","outro":[]},
             "periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},
             "despesas":[{"id":"a","data":"2026-07-01","categoria":"c","descricao":"d","fornecedor":"f","valor":1,"tem_nota_fiscal":false,"x":null}]}
            """;

        var s = LeitorSolicitacao.Ler(json);

        Assert.Single(s.Despesas);
    }

    [Fact]
    public void Entrada_ValorDecimal_LidoSemPerdaDePrecisao()
    {
        var s = LeitorSolicitacao.Ler(Entrada("[" + DespesaCom("valor", "0.005") + "]"));

        Assert.Equal(0.005m, s.Despesas[0].Valor);
    }

    [Fact]
    public void RN012_CampoAusente_CitaOCampo()
    {
        var e = Rejeita(Entrada("[" + Despesa0 + "," + DespesaCom("valor", null).Replace("d-001", "d-002") + "]"));

        Assert.Contains("despesas[1].valor", e.Message);
    }

    [Theory]
    [InlineData("colaborador.id", """{"colaborador":{"nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},"despesas":[]}""")]
    [InlineData("colaborador", """{"periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},"despesas":[]}""")]
    [InlineData("periodo.fim", """{"colaborador":{"id":"c","nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-07-01"},"despesas":[]}""")]
    [InlineData("despesas", """{"colaborador":{"id":"c","nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"}}""")]
    public void RN012_CampoAusenteNaRaiz_CitaOCampo(string campo, string json)
    {
        var e = Rejeita(json);

        Assert.Contains(campo, e.Message);
    }

    [Theory]
    [InlineData("valor", "\"45.50\"")]
    [InlineData("valor", "null")]
    [InlineData("valor", "true")]
    [InlineData("tem_nota_fiscal", "\"true\"")]
    [InlineData("tem_nota_fiscal", "1")]
    [InlineData("tem_nota_fiscal", "null")]
    [InlineData("descricao", "5")]
    [InlineData("fornecedor", "null")]
    [InlineData("data", "\"01/07/2026\"")]
    [InlineData("data", "\"2026-02-30\"")]
    [InlineData("data", "\"2026-7-1\"")]
    [InlineData("data", "\"2026-07-01T10:00:00\"")]
    [InlineData("data", "20260701")]
    public void RN012_TipoOuDataInvalidos_Rejeita(string campo, string valor)
    {
        var e = Rejeita(Entrada("[" + DespesaCom(campo, valor) + "]"));

        Assert.Contains($"despesas[0].{campo}", e.Message);
    }

    [Theory]
    [InlineData("""{"colaborador":"Ana","periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},"despesas":[]}""", "colaborador")]
    [InlineData("""{"colaborador":{"id":"c","nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-13-01","fim":"2026-07-31"},"despesas":[]}""", "periodo.inicio")]
    [InlineData("""{"colaborador":{"id":"c","nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},"despesas":{}}""", "despesas")]
    [InlineData("""{"colaborador":{"id":"c","nome":"n","centro_custo":"x"},"periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},"despesas":[5]}""", "despesas[0]")]
    public void RN012_TipoOuDataInvalidosForaDaDespesa_Rejeita(string json, string campo)
    {
        var e = Rejeita(json);

        Assert.Contains(campo, e.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{")]
    [InlineData("não é json")]
    [InlineData("[]")]
    [InlineData("42")]
    [InlineData("null")]
    public void RN012_JsonMalformadoOuRaizNaoObjeto_Rejeita(string json)
    {
        Rejeita(json);
    }

    [Fact]
    public void RN012_ArquivoInexistente_Rejeita()
    {
        var caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "nao-existe.json");

        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorSolicitacao.LerArquivo(caminho));
    }

    [Fact]
    public void Entrada_Arquivo_Le()
    {
        var caminho = Path.GetTempFileName();
        try
        {
            File.WriteAllText(caminho, Entrada());

            var s = LeitorSolicitacao.LerArquivo(caminho);

            Assert.Single(s.Despesas);
        }
        finally
        {
            File.Delete(caminho);
        }
    }

    [Fact]
    public void RN012_InicioDepoisDoFim_Rejeita()
    {
        var e = Rejeita(Entrada(inicio: "2026-08-01", fim: "2026-07-31"));

        Assert.Contains("periodo.inicio", e.Message);
    }

    [Fact]
    public void RN012_InicioIgualAoFim_Aceita()
    {
        var s = LeitorSolicitacao.Ler(Entrada(inicio: "2026-07-15", fim: "2026-07-15"));

        Assert.Equal(s.Periodo.Inicio, s.Periodo.Fim);
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"   \"")]
    [InlineData("null")]
    public void RN012_IdVazio_Rejeita(string id)
    {
        var e = Rejeita(Entrada("[" + DespesaCom("id", id) + "]"));

        Assert.Contains("despesas[0].id", e.Message);
    }

    [Fact]
    public void RN012_IdRepetido_Rejeita()
    {
        var e = Rejeita(Entrada("[" + Despesa0 + "," + Despesa0 + "]"));

        Assert.Contains("despesas[1].id", e.Message);
        Assert.Contains("d-001", e.Message);
    }

    [Fact]
    public void RN012_FornecedorVazio_Aceita()
    {
        var s = LeitorSolicitacao.Ler(Entrada("[" + DespesaCom("fornecedor", "\"\"") + "]"));

        Assert.Equal("", s.Despesas[0].Fornecedor);
    }

    [Fact]
    public void RN012_OutrosTextosVazios_Aceita()
    {
        var json = """
            {"colaborador":{"id":"","nome":"","centro_custo":""},
             "periodo":{"competencia":"2026-07","inicio":"2026-07-01","fim":"2026-07-31"},
             "despesas":[{"id":"a","data":"2026-07-01","categoria":"","descricao":"","fornecedor":"","valor":0,"tem_nota_fiscal":false}]}
            """;

        var s = LeitorSolicitacao.Ler(json);

        Assert.Equal("", s.Despesas[0].Categoria);
        Assert.Equal("", s.Despesas[0].Descricao);
    }

    [Fact]
    public void RN012_ListaVazia_Aceita()
    {
        var s = LeitorSolicitacao.Ler(Entrada("[]"));

        Assert.Empty(s.Despesas);
    }
}
