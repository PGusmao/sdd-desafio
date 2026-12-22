using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>
/// T-028: o <see cref="Motor"/> com política e câmbio, na ordem da spec seção 8 (RN-013 a RN-015, RN-009).
/// Esperados da spec (RN-014, RN-015, seção 4.2), nunca da saída do sistema.
/// </summary>
public class MotorOrdemETotaisTests
{
    private static DateOnly D(string data) => DateOnly.Parse(data, System.Globalization.CultureInfo.InvariantCulture);

    private static readonly Colaborador Marina = new("c-0417", "Marina Volpi", "CC-ENG-PLATAFORMA");

    // Câmbio da RN-014: EUR 5,93 em 14/07; GBP e USD sem cotação até a data das despesas usadas aqui.
    private static readonly TabelaCambio Cambio = new(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
    {
        [D("2026-07-14")] = new Dictionary<string, decimal> { ["EUR"] = 5.93m },
    });

    private static Despesa Despesa(
        string id, string data, string categoria, decimal valor, string moeda = "BRL", string descricao = "", bool nota = true) =>
        new(id, D(data), categoria, descricao, "Fornecedor", valor, nota, moeda);

    private static Resultado Calcular(Periodo periodo, Politica politica, Colaborador colaborador, params Despesa[] despesas) =>
        new Motor(politica, Cambio).Calcular(new Solicitacao(colaborador, periodo, despesas));

    // Política com vigência em 01/07 (RN-015), período de 01/06 a 31/07.
    private static readonly Periodo JunhoEJulho = new("2026-07", D("2026-06-01"), D("2026-07-31"));

    private static readonly Politica VigenteEmJulho = PoliticasDeTeste.SoPadraoArquivo with { Vigencia = D("2026-07-01") };

    [Fact]
    public void Motor_Ordem_MoedaSemTaxaAntesDeTudo()
    {
        // GBP não está na tabela; o item seria, por outras regras, valor não positivo, fora do período, anterior
        // à vigência e categoria fora da política. A regra 1 (spec seção 8) vem antes e define o motivo.
        var resultado = Calcular(
            JunhoEJulho, VigenteEmJulho, Marina,
            Despesa("a", "2026-06-20", "coworking", -5m, "GBP"),
            Despesa("b", "2026-05-10", "coworking", 55m, "GBP"));

        foreach (var item in resultado.Itens)
        {
            Assert.Equal(Status.Recusado, item.Status);
            Assert.Equal(Motivo.MoedaSemTaxa, item.Motivo);
            Assert.Null(item.ValorSolicitado);
            Assert.Null(item.LimiteAplicado);
            Assert.Null(item.Taxa);
            Assert.Null(item.DataTaxa);
            Assert.Equal("GBP", item.Moeda);
            Assert.Equal(0m, item.ValorReembolsavel);
        }
    }

    [Fact]
    public void Motor_Ordem_VigenciaDepoisDoPeriodo()
    {
        var resultado = Calcular(
            new Periodo("2026-07", D("2026-07-01"), D("2026-07-31")), PoliticasDeTeste.SoPadraoArquivo with { Vigencia = D("2026-07-10") }, Marina,
            // anterior à vigência e fora do período: o período vem antes (RN-004 antes de RN-015)
            Despesa("a", "2026-06-20", "alimentacao", 30m),
            // dentro do período, anterior à vigência: a vigência vem antes de categoria fora da política (RN-015 antes de RN-005)
            Despesa("b", "2026-07-05", "coworking", 30m),
            // valor não positivo vem antes da vigência
            Despesa("c", "2026-07-05", "alimentacao", -1m),
            // na data da vigência, processada pelas regras normais
            Despesa("d", "2026-07-10", "alimentacao", 30m));

        var motivos = resultado.Itens.ToDictionary(i => i.Id, i => i.Motivo);
        Assert.Equal(Motivo.ForaDoPeriodo, motivos["a"]);
        Assert.Equal(Motivo.LancamentoForaDaPoliticaVigente, motivos["b"]);
        Assert.Equal(Motivo.ValorNaoPositivo, motivos["c"]);
        Assert.Equal(Motivo.DentroDoLimite, motivos["d"]);
    }

    [Fact]
    public void Motor_Ordem_HospedagemAnteriorAVigenciaNaoComprovaViagem()
    {
        // Hospedagem de 30/06 (1 diária) cobriria 30/06 e 01/07; recusada pela vigência (RN-015), não comprova viagem.
        var resultado = Calcular(
            JunhoEJulho, VigenteEmJulho, Marina,
            Despesa("h", "2026-06-30", "hospedagem", 200m, descricao: "1 diaria"),
            Despesa("r", "2026-07-01", "alimentacao", 60m));

        var hospedagem = resultado.Itens.Single(i => i.Id == "h");
        Assert.Equal(Motivo.LancamentoForaDaPoliticaVigente, hospedagem.Motivo);
        Assert.False(hospedagem.EmViagem);
        Assert.False(resultado.Itens.Single(i => i.Id == "r").EmViagem);
    }

    [Fact]
    public void Motor_Totais_ItemSemTaxaFicaFora()
    {
        var periodo = new Periodo("2026-07", D("2026-07-01"), D("2026-07-31"));
        var resultado = Calcular(
            periodo, PoliticasDeTeste.SoPadraoArquivo, Marina,
            Despesa("e-1", "2026-07-14", "alimentacao", 22m, "EUR"),   // 22,00 × 5,93 = 130,46 (RN-014); limite 60
            Despesa("e-2", "2026-07-15", "alimentacao", 50m),
            Despesa("e-3", "2026-07-16", "alimentacao", 55m, "GBP")); // sem taxa

        var eur = resultado.Itens[0];
        Assert.Equal(130.46m, eur.ValorSolicitado);
        Assert.Equal(5.93m, eur.Taxa);
        Assert.Equal(D("2026-07-14"), eur.DataTaxa);
        Assert.Equal(22m, eur.ValorOriginal);
        Assert.Equal("EUR", eur.Moeda);
        Assert.Equal(60m, eur.ValorReembolsavel);

        Assert.Null(resultado.Itens[2].ValorSolicitado);
        Assert.Equal(180.46m, resultado.Resumo.TotalSolicitado);
        Assert.Equal(110m, resultado.Resumo.TotalReembolsavel);
        Assert.Equal(70.46m, resultado.Resumo.TotalNaoReembolsavel);
    }

    [Fact]
    public void Motor_PoliticaAplicada_VaiNoResultado()
    {
        var comercial = new Dictionary<string, LimiteCategoria> { ["alimentacao"] = new(90m, Periodicidade.Dia) };
        var politica = PoliticasDeTeste.SoPadraoArquivo with
        {
            CentrosCusto = new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>> { ["cc_comercial"] = comercial },
        };
        var periodo = new Periodo("2026-07", D("2026-07-01"), D("2026-07-31"));

        var rafael = new Colaborador("c-1", "Rafael", "CC-COMERCIAL");
        var resultado = Calcular(periodo, politica, rafael, Despesa("x", "2026-07-05", "alimentacao", 80m));

        var aplicada = resultado.PoliticaAplicada;
        Assert.Equal("v4", aplicada.Versao);
        Assert.Equal("CC-COMERCIAL", aplicada.CentroCusto);
        Assert.Equal(OrigemPolitica.CentroCusto, aplicada.Origem);
        Assert.Equal(new LimiteDaCategoria("alimentacao", 90m, Periodicidade.Dia, OrigemPolitica.CentroCusto), aplicada.LimiteDe("alimentacao"));
        Assert.Equal(new LimiteDaCategoria("hospedagem", 250m, Periodicidade.Diaria, OrigemPolitica.Padrao), aplicada.LimiteDe("hospedagem"));
        // o limite do centro de custo vale na decisão: 80 está dentro de 90
        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Motivo.DentroDoLimite, item.Motivo);
        Assert.Equal(90m, item.LimiteAplicado);

        // centro sem entrada: padrão
        var dani = Calcular(periodo, politica, new Colaborador("c-2", "Dani", "CC-SUPORTE-N2"), Despesa("y", "2026-07-05", "alimentacao", 58m));
        Assert.Equal(OrigemPolitica.Padrao, dani.PoliticaAplicada.Origem);
        Assert.Equal(60m, dani.PoliticaAplicada.LimiteDe("alimentacao")!.Limite);
    }
}
