using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class MotorTests
{
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    private static readonly Colaborador Marina = new("c-0417", "Marina Volpi", "CC-ENG-PLATAFORMA");

    private static Despesa Despesa(
        string id,
        string data,
        string categoria,
        decimal valor,
        bool nota = true,
        string fornecedor = "Fornecedor",
        string descricao = "") =>
        new(id, DateOnly.Parse(data, System.Globalization.CultureInfo.InvariantCulture), categoria, descricao, fornecedor, valor, nota);

    private static Resultado Calcular(params Despesa[] despesas) =>
        new Motor(PoliticasDeTeste.SoPadraoArquivo, PoliticasDeTeste.SemCambio).Calcular(new Solicitacao(Marina, Julho, despesas));

    // Spec seção 8: a primeira regra que recusa ou ignora define o motivo

    [Fact]
    public void Motor_PrimeiraRegraQueRecusaDefineOMotivo()
    {
        var resultado = Calcular(
            // valor não positivo vem antes de fora do período e de categoria fora da política
            Despesa("a", "2026-04-15", "coworking", -10m),
            // fora do período vem antes de categoria fora da política
            Despesa("b", "2026-04-15", "coworking", 89m),
            // categoria fora da política vem antes de duplicata e de nota
            Despesa("c", "2026-07-05", "coworking", 150m, nota: false),
            Despesa("d", "2026-07-05", "coworking", 150m, nota: false),
            // a mantida (primeira, sem nota nenhuma) cai em nota; a cópia cai antes, em duplicata
            Despesa("e", "2026-07-06", "transporte urbano", 150m, nota: false, fornecedor: "Taxi"),
            Despesa("f", "2026-07-06", "transporte urbano", 150m, nota: false, fornecedor: "Taxi"));

        var motivos = resultado.Itens.ToDictionary(item => item.Id, item => item.Motivo);

        Assert.Equal(Motivo.ValorNaoPositivo, motivos["a"]);
        Assert.Equal(Motivo.ForaDoPeriodo, motivos["b"]);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, motivos["c"]);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, motivos["d"]);
        Assert.Equal(Motivo.SemNotaFiscal, motivos["e"]);
        Assert.Equal(Motivo.Duplicata, motivos["f"]);
    }

    [Fact]
    public void Motor_PrimeiraRegraQueRecusaDefineOMotivo_ItemEliminadoNaoTemLimiteAplicado()
    {
        var resultado = Calcular(Despesa("d-004", "2026-07-03", "transporte urbano", 100.01m, nota: false));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Recusado, item.Status);
        Assert.Equal(0m, item.ValorReembolsavel);
        Assert.Null(item.LimiteAplicado);
    }

    // Spec 4.2: totais

    [Fact]
    public void Motor_ResumoSomaSemDiferenca()
    {
        // Exemplo da spec 4.2 (d-001 e d-002), mais d-009 (ignorada, fora do total solicitado)
        var resultado = Calcular(
            Despesa("d-001", "2026-07-03", "alimentacao", 72.5m),
            Despesa("d-002", "2026-07-03", "alimentacao", 38m),
            Despesa("d-009", "2026-07-08", "alimentacao", -45m));

        Assert.Equal(110.5m, resultado.Resumo.TotalSolicitado);
        Assert.Equal(60.0m, resultado.Resumo.TotalReembolsavel);
        Assert.Equal(50.5m, resultado.Resumo.TotalNaoReembolsavel);
        Assert.Equal(resultado.Itens.Sum(item => item.ValorReembolsavel), resultado.Resumo.TotalReembolsavel);
    }

    [Fact]
    public void Motor_ItensNaOrdemDaEntrada()
    {
        var resultado = Calcular(
            Despesa("z", "2026-07-20", "alimentacao", 10m),
            Despesa("a", "2026-07-03", "hospedagem", 100m),
            Despesa("m", "2026-07-10", "coworking", 5m),
            Despesa("b", "2026-07-03", "alimentacao", 10m));

        Assert.Equal(["z", "a", "m", "b"], resultado.Itens.Select(item => item.Id));
    }

    [Fact]
    public void Motor_ExemploDaSpec_TextosEMotivosDoD001eD002()
    {
        var resultado = Calcular(
            Despesa("d-001", "2026-07-03", "alimentacao", 72.5m),
            Despesa("d-002", "2026-07-03", "alimentacao", 38m));

        var d001 = resultado.Itens[0];
        var d002 = resultado.Itens[1];

        Assert.Equal(Motivo.LimiteExcedido, d001.Motivo);
        Assert.Equal("Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.", d001.Justificativa);
        Assert.Equal(60m, d001.LimiteAplicado);
        Assert.Equal(Motivo.LimiteEsgotado, d002.Motivo);
        Assert.Equal("Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.", d002.Justificativa);
        Assert.Equal(60m, d002.LimiteAplicado);
    }

    [Fact]
    public void Motor_HospedagemComprovaViagem_EmViagemVaiParaTodosOsStatus()
    {
        // d-010 paga e d-013 (sem nota) recusada; ambas comprovam viagem (RN-009, AMB-009)
        var resultado = Calcular(
            Despesa("d-010", "2026-07-14", "hospedagem", 480m, descricao: "Hotel Rio - 2 diarias"),
            Despesa("d-011", "2026-07-15", "alimentacao", 33.333m),
            Despesa("d-012", "2026-07-17", "alimentacao", 47.2m),
            Despesa("d-013", "2026-07-20", "hospedagem", 690m, nota: false, descricao: "Hotel"));

        Assert.True(resultado.Itens[0].EmViagem);
        Assert.Equal(500m, resultado.Itens[0].LimiteAplicado);
        Assert.True(resultado.Itens[1].EmViagem);
        Assert.Equal(90m, resultado.Itens[1].LimiteAplicado);
        Assert.False(resultado.Itens[2].EmViagem);
        Assert.Equal(60m, resultado.Itens[2].LimiteAplicado);
        Assert.True(resultado.Itens[3].EmViagem);
        Assert.Equal(Motivo.SemNotaFiscal, resultado.Itens[3].Motivo);
        Assert.Null(resultado.Itens[3].LimiteAplicado);
    }

    [Fact]
    public void Motor_ListaVazia_ResultadoVazio()
    {
        var resultado = Calcular();

        Assert.Empty(resultado.Itens);
        Assert.Equal(new Resumo(0m, 0m, 0m), resultado.Resumo);
    }

    // RN-008 na ordem da seção 8: a regra de diárias vem depois da nota e antes do limite

    [Fact]
    public void Motor_DiariasInvalidas_VemDepoisDaNotaEAntesDoLimite()
    {
        var resultado = Calcular(
            // sem nota e acima do piso: a nota vem antes e define o motivo
            Despesa("a", "2026-07-10", "hospedagem", 300m, nota: false, fornecedor: "Hotel A", descricao: "0 diarias"),
            // com nota: chega à regra de diárias, que recusa
            Despesa("b", "2026-07-12", "hospedagem", 300m, nota: true, fornecedor: "Hotel B", descricao: "0 diarias"));

        var a = resultado.Itens[0];
        Assert.Equal(Status.Recusado, a.Status);
        Assert.Equal(Motivo.SemNotaFiscal, a.Motivo);
        Assert.Equal("Despesa de R$ 300,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.", a.Justificativa);

        var b = resultado.Itens[1];
        Assert.Equal(Status.Recusado, b.Status);
        Assert.Equal(Motivo.DiariasInvalidas, b.Motivo);
        Assert.Equal(0m, b.ValorReembolsavel);
        Assert.Equal("Quantidade de diárias inválida na descrição; hospedagem recusada.", b.Justificativa);
        Assert.Null(b.LimiteAplicado);
    }

    [Fact]
    public void Motor_DiariasInvalidas_RecusaSoAquelaDespesaEAsOutrasSeguem()
    {
        var resultado = Calcular(
            Despesa("h", "2026-07-10", "hospedagem", 300m, descricao: "99999999 diarias"),
            Despesa("a", "2026-07-11", "alimentacao", 90m));

        Assert.Equal(Motivo.DiariasInvalidas, resultado.Itens[0].Motivo);
        Assert.False(resultado.Itens[0].EmViagem);

        // sem viagem comprovada, o limite de alimentação é o de R$ 60,00
        Assert.Equal(Status.Parcial, resultado.Itens[1].Status);
        Assert.Equal(60m, resultado.Itens[1].ValorReembolsavel);
        Assert.Equal(new Resumo(390m, 60m, 330m), resultado.Resumo);
    }
}
