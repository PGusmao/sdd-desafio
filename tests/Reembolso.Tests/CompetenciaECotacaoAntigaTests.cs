using Reembolso.Cli;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>T-040 (AMB-042, AMB-043, D-013, DT-021): competência AAAA-MM e cotação sem prazo de antiguidade.</summary>
public sealed class CompetenciaECotacaoAntigaTests
{
    private static string Solicitacao(string competencia, string inicio = "2026-07-01", string fim = "2026-07-31") => $$"""
        {
          "colaborador": { "id": "c-1", "nome": "Ana", "centro_custo": "CC-1" },
          "periodo": { "competencia": "{{competencia}}", "inicio": "{{inicio}}", "fim": "{{fim}}" },
          "despesas": [
            { "id": "d-1", "data": "2026-07-03", "categoria": "alimentacao", "descricao": "x", "fornecedor": "y",
              "valor": 50.00, "tem_nota_fiscal": true }
          ]
        }
        """;

    [Theory]
    [InlineData("2026-07")]
    [InlineData("2026-12")]
    [InlineData("0001-01")]
    public void RN012_Competencia_FormatoAAAAMM_Aceita(string competencia)
    {
        var solicitacao = LeitorSolicitacao.Ler(Solicitacao(competencia));

        Assert.Equal(competencia, solicitacao.Periodo.Competencia);
    }

    [Theory]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("2026-7")]
    [InlineData("202607")]
    [InlineData("julho/2026")]
    [InlineData("2026-07-01")]
    [InlineData(" 2026-07")]
    [InlineData("")]
    public void RN012_Competencia_Invalida_RejeitaCitandoOCampo(string competencia)
    {
        var e = Assert.Throws<SolicitacaoInvalidaException>(() => LeitorSolicitacao.Ler(Solicitacao(competencia)));

        Assert.Contains("periodo.competencia", e.Message);
    }

    [Fact]
    public void RN012_Competencia_NaoPrecisaCoincidirComPeriodo_Aceita()
    {
        var solicitacao = LeitorSolicitacao.Ler(Solicitacao("2026-06"));

        var resultado = new Motor(PoliticasDeTeste.SoPadraoArquivo, PoliticasDeTeste.SemCambio).Calcular(solicitacao);

        Assert.Equal("2026-06", resultado.Periodo.Competencia);
        Assert.Equal(new DateOnly(2026, 7, 1), resultado.Periodo.Inicio);
    }

    [Fact]
    public void RN014_CotacaoMuitoAntiga_Vale()
    {
        var cotacao = new DateOnly(2026, 1, 1);
        var despesaData = new DateOnly(2026, 7, 31);
        Assert.Equal(211, despesaData.DayNumber - cotacao.DayNumber);
        var tabela = new TabelaCambio(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
        {
            [cotacao] = new Dictionary<string, decimal> { ["USD"] = 5.00m },
        });
        var despesa = new Despesa("d", despesaData, "alimentacao", "Despesa", "Fornecedor", 10.00m, true, "USD");

        var r = ConversorMoeda.Converter(Normalizador.Normalizar(despesa, 0), tabela);

        Assert.Equal(50.00m, r.ValorArredondado);
        Assert.Equal(5.00m, r.Taxa);
        Assert.Equal(cotacao, r.DataTaxa);
    }
}
