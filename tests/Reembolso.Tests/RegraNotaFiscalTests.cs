using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraNotaFiscalTests
{
    private const string TextoRecusa100_01 =
        "Despesa de R$ 100,01 excede R$ 100,00 e exige nota fiscal, que não foi informada.";

    // RN-007

    [Fact]
    public void RN007_SemNota_100_00_NaoExige()
    {
        var eliminacao = Avaliar("d-003", "transporte urbano", 100.00m, temNota: false);

        Assert.Null(eliminacao);
    }

    [Fact]
    public void RN007_SemNota_100_01_Recusa()
    {
        var eliminacao = Avaliar("d-004", "transporte urbano", 100.01m, temNota: false);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.SemNotaFiscal, eliminacao.Motivo);
        Assert.Equal(TextoRecusa100_01, eliminacao.Justificativa);
    }

    [Theory]
    [InlineData(50.00)]
    [InlineData(100.00)]
    [InlineData(100.01)]
    [InlineData(690.00)]
    public void RN007_ComNota_QualquerValor_NaoExige(double valor)
    {
        var eliminacao = Avaliar("d-001", "alimentacao", (decimal)valor, temNota: true);

        Assert.Null(eliminacao);
    }

    [Fact]
    public void RN007_SemNota_AbaixoDoPiso_NaoExige()
    {
        var eliminacao = Avaliar("d-002", "alimentacao", 99.99m, temNota: false);

        Assert.Null(eliminacao);
    }

    [Fact]
    public void RN007_Hospedagem_SemNota_690_00_Recusa()
    {
        var eliminacao = Avaliar("d-013", "hospedagem", 690.00m, temNota: false);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.SemNotaFiscal, eliminacao.Motivo);
        Assert.Equal(
            "Despesa de R$ 690,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.",
            eliminacao.Justificativa);
    }

    [Fact]
    public void RN007_ArredondamentoCruzaAFronteira_100_004_NaoExige()
    {
        var normalizada = Normalizador.Normalizar(Despesa("d-020", "alimentacao", 100.004m, false), 0);

        var eliminacao = new RegraNotaFiscal().Avaliar(normalizada, Contexto(PoliticasDeTeste.SoPadrao));

        Assert.Equal(100.00m, normalizada.ValorArredondado);
        Assert.Null(eliminacao);
    }

    [Fact]
    public void RN007_ValorConsideradoEOIndividual_NaoASomaDoDia()
    {
        // Duas despesas de R$ 60,00 no mesmo dia somam R$ 120,00, mas cada uma é avaliada sozinha.
        var regra = new RegraNotaFiscal();
        var contexto = Contexto(PoliticasDeTeste.SoPadrao);

        var primeira = regra.Avaliar(Normalizar("d-021", "alimentacao", 60.00m, false, 0), contexto);
        var segunda = regra.Avaliar(Normalizar("d-022", "alimentacao", 60.00m, false, 1), contexto);

        Assert.Null(primeira);
        Assert.Null(segunda);
    }

    [Theory]
    [InlineData(50.0)]
    [InlineData(200.0)]
    public void RN007_EmViagem_NaoMudaOPiso(double acrescimoPercentual)
    {
        var politica = PoliticasDeTeste.SoPadrao with { AcrescimoViagemPercentual = (decimal)acrescimoPercentual };

        var noPiso = Avaliar("d-003", "alimentacao", 100.00m, temNota: false, politica);
        var umCentavoAcima = Avaliar("d-004", "alimentacao", 100.01m, temNota: false, politica);

        Assert.Null(noPiso);
        Assert.NotNull(umCentavoAcima);
        Assert.Equal(Motivo.SemNotaFiscal, umCentavoAcima.Motivo);
        Assert.Equal(TextoRecusa100_01, umCentavoAcima.Justificativa);
    }

    [Fact]
    public void RN007_PisoVemDaPolitica()
    {
        var politica = PoliticasDeTeste.SoPadrao with { PisoNotaFiscal = 200m };

        var acimaDoPisoPadrao = Avaliar("d-004", "alimentacao", 100.01m, temNota: false, politica);
        var noNovoPiso = Avaliar("d-005", "alimentacao", 200.00m, temNota: false, politica);
        var acimaDoNovoPiso = Avaliar("d-006", "alimentacao", 200.01m, temNota: false, politica);

        Assert.Null(acimaDoPisoPadrao);
        Assert.Null(noNovoPiso);
        Assert.NotNull(acimaDoNovoPiso);
        Assert.Equal(
            "Despesa de R$ 200,01 excede R$ 200,00 e exige nota fiscal, que não foi informada.",
            acimaDoNovoPiso.Justificativa);
    }

    [Fact]
    public void RN007_HospedagemDuplicada_NotaDeQualquerCopia()
    {
        // RN-006/RN-007: a mantida sem nota própria vale como tendo a nota de uma cópia; sem a
        // herança, R$ 400,00 sem nota seria recusada.
        var mantida = Normalizar("d-b", "hospedagem", 400m, temNota: false, 1);
        var semHeranca = Contexto(PoliticasDeTeste.SoPadrao);
        var comHeranca = semHeranca with { NotasHerdadas = new HashSet<string> { "d-b" } };

        Assert.NotNull(new RegraNotaFiscal().Avaliar(mantida, semHeranca));
        Assert.Null(new RegraNotaFiscal().Avaliar(mantida, comHeranca));
    }

    [Fact]
    public void RN007_NotaHerdada_SoValeParaAMantidaDoGrupo()
    {
        var outra = Normalizar("d-c", "hospedagem", 400m, temNota: false, 2);
        var contexto = Contexto(PoliticasDeTeste.SoPadrao) with { NotasHerdadas = new HashSet<string> { "d-b" } };

        var eliminacao = new RegraNotaFiscal().Avaliar(outra, contexto);

        Assert.NotNull(eliminacao);
        Assert.Equal(Motivo.SemNotaFiscal, eliminacao.Motivo);
    }

    private static Eliminacao? Avaliar(
        string id, string categoria, decimal valor, bool temNota, PoliticaAplicada? politica = null) =>
        new RegraNotaFiscal().Avaliar(
            Normalizar(id, categoria, valor, temNota, 0),
            Contexto(politica ?? PoliticasDeTeste.SoPadrao));

    private static DespesaNormalizada Normalizar(
        string id, string categoria, decimal valor, bool temNota, int posicao) =>
        Normalizador.Normalizar(Despesa(id, categoria, valor, temNota), posicao);

    private static Despesa Despesa(string id, string categoria, decimal valor, bool temNota) =>
        new(id, new DateOnly(2026, 7, 1), categoria, "descrição", "Fornecedor", valor, temNota);

    private static ContextoAvaliacao Contexto(PoliticaAplicada politica) =>
        new(
            new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            politica,
            new Dictionary<string, string>(),
            new HashSet<string>());
}
