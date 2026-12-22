using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

/// <summary>T-026: categoria, nota fiscal e limites lidos da política aplicada (Envelope-02/politica-v4.json).</summary>
public class PoliticaV4CategoriaNotaELimitesTests
{
    private static readonly DateOnly Vigencia = new(2026, 7, 1);
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    private static PoliticaAplicada Politica(string centro, decimal acrescimo, params LimiteDaCategoria[] limites) =>
        new("v4", Vigencia, centro, OrigemPolitica.CentroCusto, 100m, acrescimo, limites);

    private static LimiteDaCategoria L(string categoria, decimal limite, Periodicidade periodicidade) =>
        new(categoria, limite, periodicidade, OrigemPolitica.CentroCusto);

    private static PoliticaAplicada CcEngPlataforma { get; } = Politica(
        "CC-ENG-PLATAFORMA", 50m,
        L("alimentacao", 75m, Periodicidade.Dia),
        L("hospedagem", 0m, Periodicidade.Diaria),
        L("transporte_urbano", 80m, Periodicidade.Dia));

    private static PoliticaAplicada CcComercial(decimal acrescimo = 50m) => Politica(
        "CC-COMERCIAL", acrescimo,
        L("alimentacao", 90m, Periodicidade.Dia),
        L("hospedagem", 400m, Periodicidade.Diaria),
        L("representacao", 300m, Periodicidade.Dia),
        L("transporte_urbano", 150m, Periodicidade.Dia));

    private static ContextoAvaliacao Contexto(PoliticaAplicada politica) =>
        new(Julho, politica, new Dictionary<string, string>(), new HashSet<string>());

    private static DespesaNormalizada Item(
        string id, string categoria, decimal valor, DateOnly data, string descricao = "descrição", bool nota = true) =>
        Normalizador.Normalizar(new Despesa(id, data, categoria, descricao, "Fornecedor", valor, nota), 0);

    // RN-005

    [Fact]
    public void RN005_LimiteZero_RecusaComModeloProprio()
    {
        var item = Item("e-003", "hospedagem", 500m, new DateOnly(2026, 7, 10), "Hotel - 2 diárias");

        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(item, Contexto(CcEngPlataforma));

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, eliminacao.Motivo);
        Assert.Equal(
            "Categoria 'hospedagem' tem limite zero na política aplicada; não é reembolsável.",
            eliminacao.Justificativa);
    }

    [Fact]
    public void RN005_LimiteZero_HospedagemComprovaViagem()
    {
        var item = Item("e-003", "hospedagem", 500m, new DateOnly(2026, 7, 10), "Hotel - 2 diárias");

        var dias = CalendarioViagem.ApurarDiasDeViagem([item], new Dictionary<string, string>(), Julho);

        Assert.Equal(
            new HashSet<DateOnly> { new(2026, 7, 10), new(2026, 7, 11), new(2026, 7, 12) },
            dias);
    }

    [Fact]
    public void RN005_CategoriaNovaForaDoCentro_Recusa()
    {
        var item = Item("f-003", "representacao", 200m, new DateOnly(2026, 7, 10));

        var eliminacao = new RegraCategoriaDaPolitica().Avaliar(item, Contexto(CcEngPlataforma));

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, eliminacao.Motivo);
        Assert.Equal("Categoria 'representacao' não é coberta pela política de reembolso.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN005_CategoriaNovaNoCentro_Passa()
    {
        var item = Item("e-009", "representacao", 200m, new DateOnly(2026, 7, 10));

        Assert.Null(new RegraCategoriaDaPolitica().Avaliar(item, Contexto(CcComercial())));
    }

    // RN-007

    [Fact]
    public void RN007_PisoDaPolitica_ComparaEmBrl()
    {
        // 40,00 USD a 5,50 = R$ 220,00, sem nota: acima do piso de R$ 100,00 em BRL.
        var despesa = new Despesa("e-005", new DateOnly(2026, 7, 10), "alimentacao", "Jantar", "Restaurant", 40m, false);
        var item = new DespesaNormalizada(despesa, "alimentacao", 40m, 220.00m, 5.50m, new DateOnly(2026, 7, 9), 0);

        var eliminacao = new RegraNotaFiscal().Avaliar(item, Contexto(CcComercial()));

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.SemNotaFiscal, eliminacao.Motivo);
        Assert.Equal(
            "Despesa de R$ 220,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.",
            eliminacao.Justificativa);
    }

    [Fact]
    public void RN007_PisoVemDaPolitica_NaoDeLiteral()
    {
        var politica = CcComercial() with { PisoNotaFiscal = 150m };
        var item = Item("x-1", "alimentacao", 120m, new DateOnly(2026, 7, 10), nota: false);

        Assert.Null(new RegraNotaFiscal().Avaliar(item, Contexto(politica)));
    }

    // RN-010

    private static readonly IReadOnlySet<DateOnly> DiaDeViagem = new HashSet<DateOnly> { new(2026, 7, 10) };
    private static readonly IReadOnlySet<DateOnly> SemViagem = new HashSet<DateOnly>();

    [Fact]
    public void RN010_Representacao_EmViagem_Amplia()
    {
        var item = Item("e-009", "representacao", 340m, new DateOnly(2026, 7, 10));
        var aplicador = new AplicadorLimites(CcComercial());

        var emViagem = Assert.Single(aplicador.AplicarDiarios([item], DiaDeViagem));
        var foraDeViagem = Assert.Single(aplicador.AplicarDiarios([item], SemViagem));

        Assert.Equal(Status.Aprovado, emViagem.Status);
        Assert.Equal(340m, emViagem.ValorReembolsavel);
        Assert.Equal(450m, emViagem.LimiteAplicado);
        Assert.Equal(
            "Limite diário de representação é R$ 450,00 (ampliado em 50% por viagem); valor dentro do limite.",
            emViagem.Justificativa);

        Assert.Equal(Status.Parcial, foraDeViagem.Status);
        Assert.Equal(300m, foraDeViagem.ValorReembolsavel);
        Assert.Equal(300m, foraDeViagem.LimiteAplicado);
    }

    [Fact]
    public void RN010_Hospedagem_NuncaAmplia()
    {
        var item = Item("h-1", "hospedagem", 1300m, new DateOnly(2026, 7, 10), "Hotel - 3 noites");
        var aplicador = new AplicadorLimites(CcComercial());

        Assert.Empty(aplicador.AplicarDiarios([item], DiaDeViagem));

        var decisao = Assert.Single(aplicador.AplicarHospedagem([item], Julho));
        Assert.Equal(Status.Parcial, decisao.Status);
        Assert.Equal(1200m, decisao.ValorReembolsavel);
        Assert.Equal(1200m, decisao.LimiteAplicado);
    }

    [Fact]
    public void RN010_AlimentacaoEmViagem_AmplificaPeloPercentualDoArquivo()
    {
        var item = Item("e-001", "alimentacao", 135m, new DateOnly(2026, 7, 10));

        var decisao = Assert.Single(new AplicadorLimites(CcComercial()).AplicarDiarios([item], DiaDeViagem));

        Assert.Equal(Status.Aprovado, decisao.Status);
        Assert.Equal(135m, decisao.ValorReembolsavel);
        Assert.Equal(135m, decisao.LimiteAplicado);
    }

    [Fact]
    public void RN010_AcrescimoZero_NaoAmplia()
    {
        var item = Item("e-001", "alimentacao", 100m, new DateOnly(2026, 7, 10));

        var decisao = Assert.Single(new AplicadorLimites(CcComercial(acrescimo: 0m)).AplicarDiarios([item], DiaDeViagem));

        Assert.Equal(Status.Parcial, decisao.Status);
        Assert.Equal(90m, decisao.ValorReembolsavel);
        Assert.Equal(90m, decisao.LimiteAplicado);
        Assert.Equal("Limite diário de alimentação é R$ 90,00; excedente de R$ 10,00 cortado.", decisao.Justificativa);
    }

    [Fact]
    public void RN010_AcrescimoZero_OmiteOTrecho_EmDiaDeViagem()
    {
        var item = Item("e-001", "alimentacao", 50m, new DateOnly(2026, 7, 10));

        var decisao = Assert.Single(new AplicadorLimites(PoliticaAcrescimoZero()).AplicarDiarios([item], DiaDeViagem));

        Assert.Equal(Status.Aprovado, decisao.Status);
        Assert.Equal("Limite diário de alimentação é R$ 60,00; valor dentro do limite.", decisao.Justificativa);
    }

    [Fact]
    public void RN010_AcrescimoZero_OmiteOTrecho_EmLimiteExcedido()
    {
        var item = Item("e-001", "alimentacao", 70m, new DateOnly(2026, 7, 10));

        var decisao = Assert.Single(new AplicadorLimites(PoliticaAcrescimoZero()).AplicarDiarios([item], DiaDeViagem));

        Assert.Equal("Limite diário de alimentação é R$ 60,00; excedente de R$ 10,00 cortado.", decisao.Justificativa);
    }

    [Fact]
    public void RN010_AcrescimoPositivo_MantemOTrecho()
    {
        var item = Item("e-001", "alimentacao", 50m, new DateOnly(2026, 7, 10));

        var decisao = Assert.Single(new AplicadorLimites(Politica("CC-X", 50m, L("alimentacao", 60m, Periodicidade.Dia)))
            .AplicarDiarios([item], DiaDeViagem));

        Assert.Equal(
            "Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.",
            decisao.Justificativa);
    }

    private static PoliticaAplicada PoliticaAcrescimoZero() =>
        Politica("CC-X", 0m, L("alimentacao", 60m, Periodicidade.Dia));

    // RN-011

    [Fact]
    public void RN011_LimiteDaDiariaDaPolitica()
    {
        var item = Item("e-007", "hospedagem", 1200m, new DateOnly(2026, 7, 10), "Hotel - 3 noites");

        var decisao = Assert.Single(new AplicadorLimites(CcComercial()).AplicarHospedagem([item], Julho));

        Assert.Equal(Status.Aprovado, decisao.Status);
        Assert.Equal(1200m, decisao.ValorReembolsavel);
        Assert.Equal(1200m, decisao.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 1.200,00 (3 diárias × R$ 400,00); valor dentro do limite.",
            decisao.Justificativa);
    }
}
