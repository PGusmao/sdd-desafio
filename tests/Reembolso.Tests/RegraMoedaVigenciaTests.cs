using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraMoedaVigenciaTests
{
    private static readonly Periodo Junho = new("2026-06", new DateOnly(2026, 6, 1), new DateOnly(2026, 7, 31));
    private static readonly DateOnly Vigencia = new(2026, 7, 1);

    private static readonly PoliticaAplicada Politica = PoliticasDeTeste.SoPadrao with { Vigencia = Vigencia };

    private static ContextoAvaliacao Contexto() =>
        new(Junho, Politica, new Dictionary<string, string>(), new HashSet<string>());

    private static TabelaCambio Cambio() =>
        new(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
        {
            [new DateOnly(2026, 7, 14)] = new Dictionary<string, decimal> { ["EUR"] = 5.93m },
        });

    private static DespesaNormalizada Item(
        string id, DateOnly data, string categoria, string descricao, decimal valor, string moeda = "BRL") =>
        ConversorMoeda.Converter(
            Normalizador.Normalizar(new Despesa(id, data, categoria, descricao, "Fornecedor", valor, true, moeda), 0),
            Cambio());

    [Fact]
    public void RN014_RegraMoedaComTaxa_RecusaComOModelo()
    {
        // e-006: 55,00 GBP em 14/07, moeda fora da tabela.
        var despesa = Item("e-006", new DateOnly(2026, 7, 14), "alimentacao", "almoço", 55m, "GBP");

        var eliminacao = new RegraMoedaComTaxa().Avaliar(despesa, Contexto());

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.MoedaSemTaxa, eliminacao.Motivo);
        Assert.Equal("Sem taxa de câmbio para GBP em 14/07/2026 ou em data anterior; despesa recusada.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN014_RegraMoedaComTaxa_ComTaxaOuBrl_Passa()
    {
        var comTaxa = Item("e-001", new DateOnly(2026, 7, 14), "alimentacao", "almoço", 22m, "EUR");
        var brl = Item("e-002", new DateOnly(2026, 7, 14), "alimentacao", "almoço", 22m);

        Assert.Null(new RegraMoedaComTaxa().Avaliar(comTaxa, Contexto()));
        Assert.Null(new RegraMoedaComTaxa().Avaliar(brl, Contexto()));
    }

    [Fact]
    public void RN015_AnteriorAVigencia_Recusa()
    {
        var despesa = Item("d-200", new DateOnly(2026, 6, 30), "alimentacao", "almoço", 40m);

        var eliminacao = new RegraVigenciaDaPolitica().Avaliar(despesa, Contexto());

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Recusado, eliminacao.Status);
        Assert.Equal(Motivo.LancamentoForaDaPoliticaVigente, eliminacao.Motivo);
        Assert.Equal("Data 30/06/2026 anterior à vigência da política (01/07/2026); despesa recusada.", eliminacao.Justificativa);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void RN015_NaDataDeVigencia_Processa(int dia)
    {
        var despesa = Item("d-201", new DateOnly(2026, 7, dia), "alimentacao", "almoço", 40m);

        Assert.Null(new RegraVigenciaDaPolitica().Avaliar(despesa, Contexto()));
    }

    [Fact]
    public void RN015_Hospedagem_ForaDaVigencia_NaoComprovaViagem()
    {
        var antes = Item("h-1", new DateOnly(2026, 6, 29), "hospedagem", "Hotel - 3 diarias", 600m);
        var naVigencia = Item("h-2", new DateOnly(2026, 7, 10), "hospedagem", "Hotel - 1 diaria", 250m);
        var despesas = new[] { antes, naVigencia };

        var dias = CalendarioViagem.ApurarDiasDeViagem(despesas, new Dictionary<string, string>(), Junho, Vigencia);

        Assert.Equal(new HashSet<DateOnly> { new(2026, 7, 10), new(2026, 7, 11) }, dias);
        Assert.DoesNotContain(new DateOnly(2026, 7, 1), dias);
    }

    [Fact]
    public void RN009_HospedagemSemTaxa_NaoComprovaViagem()
    {
        var semTaxa = Item("h-3", new DateOnly(2026, 7, 14), "hospedagem", "Hotel - 2 diarias", 100m, "GBP");

        var dias = CalendarioViagem.ApurarDiasDeViagem([semTaxa], new Dictionary<string, string>(), Junho, Vigencia);

        Assert.Empty(dias);
    }
}
