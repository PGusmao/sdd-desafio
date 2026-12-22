using System.Globalization;
using Reembolso.Cli;

namespace Reembolso.Tests;

/// <summary>T-037 (AMB-039, D-013, DT-018): faixas da spec 4.1.3 e falha inesperada como erro de entrada (código 1).</summary>
public sealed class FaixasEFalhaInesperadaTests : IDisposable
{
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "reembolso-faixas-" + Guid.NewGuid().ToString("N"));

    public FaixasEFalhaInesperadaTests() => Directory.CreateDirectory(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private static string Solicitacao(string valor = "72.50", string data = "2026-07-03", string inicio = "2026-07-01",
        string fim = "2026-07-31", string moeda = "BRL", string despesasExtras = "") => $$"""
        {
          "colaborador": { "id": "c-1", "nome": "Ana", "centro_custo": "CC-1" },
          "periodo": { "competencia": "2026-07", "inicio": "{{inicio}}", "fim": "{{fim}}" },
          "despesas": [
            { "id": "d-1", "data": "{{data}}", "categoria": "alimentacao", "descricao": "x", "fornecedor": "y",
              "valor": {{valor}}, "moeda": "{{moeda}}", "tem_nota_fiscal": true }{{despesasExtras}}
          ]
        }
        """;

    private static string Politica(string limite = "60", string piso = "100", string percentual = "50", string vigencia = "2026-07-01") => $$"""
        {
          "versao": "vX", "vigencia": "{{vigencia}}", "moeda_base": "BRL",
          "padrao": { "alimentacao": { "limite": {{limite}}, "periodicidade": "dia" },
                      "hospedagem": { "limite": 250, "periodicidade": "diaria" } },
          "nota_fiscal_obrigatoria_acima_de": {{piso}},
          "acrescimo_em_viagem_percentual": {{percentual}}
        }
        """;

    private static string Cambio(string taxa = "5.50", string data = "2026-07-01") => $$"""
        { "moeda_base": "BRL", "taxas": { "{{data}}": { "USD": {{taxa}} } } }
        """;

    private static SolicitacaoInvalidaException RejeitaSolicitacao(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorSolicitacao.Ler(json));

    private static SolicitacaoInvalidaException RejeitaPolitica(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorPolitica.Ler(json));

    private static SolicitacaoInvalidaException RejeitaCambio(string json) =>
        Assert.Throws<SolicitacaoInvalidaException>(() => LeitorCambio.Ler(json));

    [Theory]
    [InlineData("1000000000000.01")]
    [InlineData("-1000000000000.01")]
    public void RN012_Valor_AcimaDoTeto_RejeitaCitandoOCampo(string valor)
    {
        var e = RejeitaSolicitacao(Solicitacao(valor));
        Assert.Contains("despesas[0].valor", e.Message);
    }

    [Theory]
    [InlineData("1000000000000.00")]
    [InlineData("-1000000000000.00")]
    public void RN012_Valor_NoTeto_Aceita(string valor)
    {
        var s = LeitorSolicitacao.Ler(Solicitacao(valor));
        Assert.Single(s.Despesas);
    }

    [Theory]
    [InlineData("1e30")]
    [InlineData("1e400")]
    [InlineData("7e28")]
    public void RN012_Valor_NaoCabeEmDecimal_Rejeita(string valor)
    {
        var e = RejeitaSolicitacao(Solicitacao(valor));
        Assert.Contains("despesas[0].valor", e.Message);
    }

    [Fact]
    public void RN012_Politica_LimiteEPisoAcimaDoTeto_Rejeita()
    {
        Assert.Contains("padrao.alimentacao.limite", RejeitaPolitica(Politica(limite: "1000000000000.01")).Message);
        Assert.Contains("nota_fiscal_obrigatoria_acima_de", RejeitaPolitica(Politica(piso: "1000000000000.01")).Message);
        LeitorPolitica.Ler(Politica(limite: "1000000000000.00", piso: "1000000000000.00"));
    }

    [Fact]
    public void RN012_Politica_PercentualAcimaDe1000_Rejeita()
    {
        Assert.Contains("acrescimo_em_viagem_percentual", RejeitaPolitica(Politica(percentual: "1000.01")).Message);
        LeitorPolitica.Ler(Politica(percentual: "1000"));
    }

    [Fact]
    public void RN012_Cambio_TaxaAcimaDoTeto_Rejeita()
    {
        Assert.Contains("USD", RejeitaCambio(Cambio("1000000.01")).Message);
        Assert.NotNull(LeitorCambio.Ler(Cambio("1000000.00")));
    }

    [Theory]
    [InlineData("1899-12-31")]
    [InlineData("2101-01-01")]
    [InlineData("0001-01-01")]
    [InlineData("9999-12-31")]
    public void RN012_Datas_ForaDaFaixa_Rejeita(string data)
    {
        Assert.Contains("periodo.inicio", RejeitaSolicitacao(Solicitacao(inicio: data, fim: "9999-12-31")).Message);
        Assert.Contains("periodo.fim", RejeitaSolicitacao(Solicitacao(inicio: "1900-01-01", fim: data)).Message);
        Assert.Contains("despesas[0].data", RejeitaSolicitacao(Solicitacao(data: data)).Message);
        Assert.Contains("vigencia", RejeitaPolitica(Politica(vigencia: data)).Message);
        Assert.Contains(data, RejeitaCambio(Cambio(data: data)).Message);
    }

    [Fact]
    public void RN012_Datas_NasBordasDaFaixa_Aceita()
    {
        var s = LeitorSolicitacao.Ler(Solicitacao(data: "1900-01-01", inicio: "1900-01-01", fim: "2100-12-31"));
        Assert.Equal(new DateOnly(2100, 12, 31), s.Periodo.Fim);
        LeitorSolicitacao.Ler(Solicitacao(data: "2100-12-31", inicio: "1900-01-01", fim: "2100-12-31"));
        LeitorPolitica.Ler(Politica(vigencia: "1900-01-01"));
        LeitorPolitica.Ler(Politica(vigencia: "2100-12-31"));
        LeitorCambio.Ler(Cambio(data: "1900-01-01"));
        LeitorCambio.Ler(Cambio(data: "2100-12-31"));
    }

    private (int Codigo, string Saida, string Erro, string Destino) Rodar(string solicitacao, string? politica = null,
        string? cambio = null, string? entradaCaminho = null, string? destino = null)
    {
        var entrada = entradaCaminho ?? Escrever("entrada.json", solicitacao);
        var pol = Escrever("politica.json", politica ?? Politica());
        var cam = Escrever("cambio.json", cambio ?? Cambio());
        destino ??= Path.Combine(_pasta, "saida.json");
        using var saida = new StringWriter();
        using var erro = new StringWriter();
        var codigo = ComandoCalcular.Executar(
            ["calcular", "--input", entrada, "--output", destino, "--politica", pol, "--cambio", cam], saida, erro);
        return (codigo, saida.ToString(), erro.ToString(), destino);
    }

    private string Escrever(string nome, string conteudo)
    {
        var caminho = Path.Combine(_pasta, nome);
        File.WriteAllText(caminho, conteudo);
        return caminho;
    }

    [Fact]
    public void Cli_ValoresNoTeto_TotalNaoEstoura()
    {
        // 10^12 USD x taxa 1.000.000,00 = 10^18 reais por item; dois itens somam sem estouro.
        var extra = """
            , { "id": "d-2", "data": "2026-07-04", "categoria": "alimentacao", "descricao": "x", "fornecedor": "z",
                "valor": 1000000000000.00, "moeda": "USD", "tem_nota_fiscal": true }
            """;
        var r = Rodar(Solicitacao("1000000000000.00", moeda: "USD", despesasExtras: extra),
            cambio: Cambio("1000000.00"), politica: Politica(limite: "1000000000000.00"));

        Assert.Equal(0, r.Codigo);
        Assert.True(File.Exists(r.Destino));
    }

    [Theory]
    [InlineData("valor-7e28-usd")]
    [InlineData("dois-5e28-brl")]
    [InlineData("checkin-9999")]
    [InlineData("aninhamento-1000")]
    [InlineData("numero-1e999")]
    [InlineData("caminho-invalido")]
    [InlineData("surrogate-solto")]
    [InlineData("saida-e-pasta")]
    [InlineData("entrada-e-pasta")]
    public void Cli_EntradaPatologica_Codigo1SemStackTrace(string caso)
    {
        var extra = """
            , { "id": "d-2", "data": "2026-07-04", "categoria": "alimentacao", "descricao": "x", "fornecedor": "z",
                "valor": 50000000000000000000000000000, "tem_nota_fiscal": true }
            """;
        var r = caso switch
        {
            "valor-7e28-usd" => Rodar(Solicitacao("7e28", moeda: "USD")),
            "dois-5e28-brl" => Rodar(Solicitacao("50000000000000000000000000000", despesasExtras: extra)),
            "checkin-9999" => Rodar(Solicitacao(data: "9999-12-31", fim: "9999-12-31")),
            "aninhamento-1000" => Rodar(new string('[', 1000) + new string(']', 1000)),
            "numero-1e999" => Rodar(Solicitacao("1e999")),
            "caminho-invalido" => Rodar("", entradaCaminho: Path.Combine(_pasta, "a\0b.json")),
            "surrogate-solto" => Rodar(Solicitacao().Replace("\"x\"", "\"\\ud800\"")),
            "saida-e-pasta" => Rodar(Solicitacao(), destino: _pasta),
            "entrada-e-pasta" => Rodar("", entradaCaminho: _pasta),
            _ => throw new ArgumentOutOfRangeException(nameof(caso)),
        };

        Assert.Equal(1, r.Codigo);
        Assert.NotEmpty(r.Erro);
        Assert.DoesNotContain("   at ", r.Erro);
        Assert.DoesNotContain("Exception", r.Erro);
        Assert.False(File.Exists(r.Destino));
    }

    [Fact]
    public void Cli_FalhaInesperada_Codigo1SemStackTrace_MesmoComDestinoInvalido()
    {
        var r = Rodar(Solicitacao(), destino: Path.Combine(_pasta, "x\0y.json"));

        Assert.Equal(1, r.Codigo);
        Assert.DoesNotContain("   at ", r.Erro);
        Assert.DoesNotContain("Exception", r.Erro);
    }
}
