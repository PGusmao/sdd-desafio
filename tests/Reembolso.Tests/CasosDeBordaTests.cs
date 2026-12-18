using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

/// <summary>
/// Casos de borda da spec (seção 7) que envolvem mais de uma regra, exercitados pelo <see cref="Motor"/> inteiro.
/// Os valores esperados vêm da spec, nunca da saída do sistema.
/// </summary>
public class CasosDeBordaTests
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
        new Motor(Politica.V3).Calcular(new Solicitacao(Marina, Julho, despesas));

    // RN-001 + RN-007: o arredondamento acontece antes da regra da nota (spec 7: "Arredondamento cruza a fronteira")

    [Fact]
    public void RN001_RN007_100_004_ViraCemENaoExige()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-03", "alimentacao", 100.004m, nota: false));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(100.00m, item.ValorSolicitado);
        // não é recusado por nota: segue para o limite diário de alimentação (R$ 60,00)
        Assert.Equal(Status.Parcial, item.Status);
        Assert.Equal(Motivo.LimiteExcedido, item.Motivo);
        Assert.Equal(60m, item.ValorReembolsavel);
        Assert.Equal(60m, item.LimiteAplicado);
        Assert.Equal("Limite diário de alimentação é R$ 60,00; excedente de R$ 40,00 cortado.", item.Justificativa);
    }

    [Fact]
    public void RN007_100_00ExatoSemNota_SegueParaOLimite_E_100_01Recusa()
    {
        var resultado = Calcular(
            Despesa("d-003", "2026-07-04", "transporte urbano", 100.00m, nota: false),
            Despesa("d-004", "2026-07-05", "transporte urbano", 100.01m, nota: false));

        var d003 = resultado.Itens[0];
        Assert.Equal(Status.Parcial, d003.Status);
        Assert.Equal(Motivo.LimiteExcedido, d003.Motivo);
        Assert.Equal(80m, d003.ValorReembolsavel);
        Assert.Equal(80m, d003.LimiteAplicado);

        var d004 = resultado.Itens[1];
        Assert.Equal(Status.Recusado, d004.Status);
        Assert.Equal(Motivo.SemNotaFiscal, d004.Motivo);
        Assert.Equal(0m, d004.ValorReembolsavel);
        Assert.Null(d004.LimiteAplicado);
        Assert.Equal("Despesa de R$ 100,01 excede R$ 100,00 e exige nota fiscal, que não foi informada.", d004.Justificativa);
    }

    // RN-007 + RN-010: item recusado não consome limite

    [Fact]
    public void RN010_ItemRecusado_NaoConsomeLimite()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-06", "transporte urbano", 100.01m, nota: false),
            Despesa("d-2", "2026-07-06", "transporte urbano", 50m));

        var recusado = resultado.Itens[0];
        Assert.Equal(Status.Recusado, recusado.Status);
        Assert.Equal(Motivo.SemNotaFiscal, recusado.Motivo);
        Assert.Equal(0m, recusado.ValorReembolsavel);

        var pago = resultado.Itens[1];
        Assert.Equal(Status.Aprovado, pago.Status);
        Assert.Equal(Motivo.DentroDoLimite, pago.Motivo);
        Assert.Equal(50m, pago.ValorReembolsavel);
        Assert.Equal(80m, pago.LimiteAplicado);
        Assert.Equal("Limite diário de transporte urbano é R$ 80,00; valor dentro do limite.", pago.Justificativa);
        Assert.Equal(50m, resultado.Resumo.TotalReembolsavel);
    }

    [Fact]
    public void RN010_ValorExatamenteNoLimite_Aprovado()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-06", "alimentacao", 60m));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Aprovado, item.Status);
        Assert.Equal(Motivo.DentroDoLimite, item.Motivo);
        Assert.Equal(60m, item.ValorReembolsavel);
    }

    [Fact]
    public void RN010_VariosItensNoDia_ConsomemOLimiteNaOrdemDaEntrada()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-06", "alimentacao", 40m),
            Despesa("d-2", "2026-07-06", "alimentacao", 30m));

        var primeiro = resultado.Itens[0];
        Assert.Equal(Status.Aprovado, primeiro.Status);
        Assert.Equal(40m, primeiro.ValorReembolsavel);

        var segundo = resultado.Itens[1];
        Assert.Equal(Status.Parcial, segundo.Status);
        Assert.Equal(Motivo.LimiteExcedido, segundo.Motivo);
        Assert.Equal(20m, segundo.ValorReembolsavel);
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 após d-1; excedente de R$ 10,00 cortado.",
            segundo.Justificativa);
    }

    // RN-009 + RN-010: dia do check-out

    [Fact]
    public void RN009_RN010_DiaDoCheckOut_Ampliado()
    {
        // 14/07 com 2 diárias: viagem de 14 a 16/07 (D a D+N); 17/07 já não é
        var resultado = Calcular(
            Despesa("d-h", "2026-07-14", "hospedagem", 480m, descricao: "Hotel Rio - 2 diarias"),
            Despesa("d-checkout", "2026-07-16", "alimentacao", 90m),
            Despesa("d-depois", "2026-07-17", "alimentacao", 90m));

        var checkOut = resultado.Itens[1];
        Assert.True(checkOut.EmViagem);
        Assert.Equal(Status.Aprovado, checkOut.Status);
        Assert.Equal(Motivo.DentroDoLimite, checkOut.Motivo);
        Assert.Equal(90m, checkOut.ValorReembolsavel);
        Assert.Equal(90m, checkOut.LimiteAplicado);
        Assert.Equal(
            "Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.",
            checkOut.Justificativa);

        var depois = resultado.Itens[2];
        Assert.False(depois.EmViagem);
        Assert.Equal(Status.Parcial, depois.Status);
        Assert.Equal(60m, depois.ValorReembolsavel);
        Assert.Equal(60m, depois.LimiteAplicado);
    }

    // RN-007 + RN-009: hospedagem recusada por falta de nota ainda comprova viagem

    [Fact]
    public void RN007_RN009_HotelSemNota_AmpliaAlimentacao()
    {
        // a alimentação vem antes da hospedagem na lista: a posição não importa
        var resultado = Calcular(
            Despesa("d-alim", "2026-07-20", "alimentacao", 90m),
            Despesa("d-013", "2026-07-20", "hospedagem", 690m, nota: false, descricao: "Hotel"));

        var alimentacao = resultado.Itens[0];
        Assert.True(alimentacao.EmViagem);
        Assert.Equal(Status.Aprovado, alimentacao.Status);
        Assert.Equal(90m, alimentacao.ValorReembolsavel);
        Assert.Equal(90m, alimentacao.LimiteAplicado);

        var hospedagem = resultado.Itens[1];
        Assert.Equal(Status.Recusado, hospedagem.Status);
        Assert.Equal(Motivo.SemNotaFiscal, hospedagem.Motivo);
        Assert.Equal(0m, hospedagem.ValorReembolsavel);
        Assert.True(hospedagem.EmViagem);
        Assert.Null(hospedagem.LimiteAplicado);
        Assert.Equal("Despesa de R$ 690,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.", hospedagem.Justificativa);
    }

    // RN-008 + RN-011: quantidade absurda de diárias vale 1

    [Fact]
    public void RN008_RN011_DiariasAbsurdas_PagaUmaDiaria()
    {
        // 1 diária: a viagem cobre 10 e 11/07; 12/07 não
        var resultado = Calcular(
            Despesa("d-h", "2026-07-10", "hospedagem", 300m, descricao: "99999999 noites"),
            Despesa("d-a", "2026-07-11", "alimentacao", 90m),
            Despesa("d-b", "2026-07-12", "alimentacao", 90m));

        var hospedagem = resultado.Itens[0];
        Assert.Equal(Status.Parcial, hospedagem.Status);
        Assert.Equal(Motivo.LimiteExcedido, hospedagem.Motivo);
        Assert.Equal(250m, hospedagem.ValorReembolsavel);
        Assert.Equal(250m, hospedagem.LimiteAplicado);
        Assert.Equal(
            "Limite de hospedagem é R$ 250,00 (1 diária × R$ 250,00); excedente de R$ 50,00 cortado.",
            hospedagem.Justificativa);

        Assert.True(resultado.Itens[1].EmViagem);
        Assert.False(resultado.Itens[2].EmViagem);
        Assert.Equal(60m, resultado.Itens[2].ValorReembolsavel);
    }

    // RN-012: lista vazia

    [Fact]
    public void Motor_ListaVazia_TotaisZero()
    {
        var resultado = Calcular();

        Assert.Empty(resultado.Itens);
        Assert.Equal(0m, resultado.Resumo.TotalSolicitado);
        Assert.Equal(0m, resultado.Resumo.TotalReembolsavel);
        Assert.Equal(0m, resultado.Resumo.TotalNaoReembolsavel);
    }

    // RN-001 + RN-003: o arredondamento faz o valor virar zero

    [Fact]
    public void RN001_RN003_0_004_ViraZeroEIgnorado()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-03", "alimentacao", 0.004m),
            Despesa("d-2", "2026-07-03", "alimentacao", 60m));

        var ignorado = resultado.Itens[0];
        Assert.Equal(0m, ignorado.ValorSolicitado);
        Assert.Equal(Status.Ignorado, ignorado.Status);
        Assert.Equal(Motivo.ValorNaoPositivo, ignorado.Motivo);
        Assert.Equal(0m, ignorado.ValorReembolsavel);
        Assert.Null(ignorado.LimiteAplicado);
        Assert.Equal("Valor de R$ 0,00 não é positivo; despesa ignorada.", ignorado.Justificativa);

        // não consome limite nem entra nos totais
        Assert.Equal(Status.Aprovado, resultado.Itens[1].Status);
        Assert.Equal(60m, resultado.Itens[1].ValorReembolsavel);
        Assert.Equal(60m, resultado.Resumo.TotalSolicitado);
        Assert.Equal(60m, resultado.Resumo.TotalReembolsavel);
        Assert.Equal(0m, resultado.Resumo.TotalNaoReembolsavel);
    }

    [Fact]
    public void RN003_ValorZero_Ignorado()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-03", "alimentacao", 0m));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Ignorado, item.Status);
        Assert.Equal(Motivo.ValorNaoPositivo, item.Motivo);
        Assert.Equal(0m, resultado.Resumo.TotalSolicitado);
    }

    // RN-002 + RN-005: categoria vazia e sem separador

    [Fact]
    public void RN002_RN005_CategoriaVazia_Recusa()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-03", "", 30m));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal("", item.Categoria);
        Assert.Equal(Status.Recusado, item.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, item.Motivo);
        Assert.Equal(0m, item.ValorReembolsavel);
        Assert.Null(item.LimiteAplicado);
        Assert.Equal("Categoria '' não é coberta pela política de reembolso.", item.Justificativa);
    }

    [Fact]
    public void RN002_RN005_CategoriaSemSeparador_Recusa()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-03", "transporteurbano", 30m));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal("transporteurbano", item.Categoria);
        Assert.Equal(Status.Recusado, item.Status);
        Assert.Equal(Motivo.CategoriaNaoReembolsavel, item.Motivo);
        Assert.Equal(0m, item.ValorReembolsavel);
        Assert.Equal("Categoria 'transporteurbano' não é coberta pela política de reembolso.", item.Justificativa);
    }

    [Fact]
    public void RN002_CategoriaComSeparador_AmbasViramTransporteUrbanoEDividemOLimite()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-03", "Transporte-Urbano", 50m, fornecedor: "Taxi A"),
            Despesa("d-2", "2026-07-03", "transporte urbano", 50m, fornecedor: "Taxi B"));

        Assert.All(resultado.Itens, item => Assert.Equal("transporte_urbano", item.Categoria));
        Assert.Equal(Status.Aprovado, resultado.Itens[0].Status);
        Assert.Equal(Status.Parcial, resultado.Itens[1].Status);
        Assert.Equal(30m, resultado.Itens[1].ValorReembolsavel);
        Assert.Equal(80m, resultado.Itens[1].LimiteAplicado);
    }

    // RN-002 + RN-006: duplicatas

    [Fact]
    public void RN002_RN006_DuplicataComGrafiaDiferente()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-08", "ALIMENTACAO", 45m, fornecedor: "Bistro Central"),
            Despesa("d-2", "2026-07-08", "alimentacao", 45m, fornecedor: "bistro-central"));

        Assert.Equal(Status.Aprovado, resultado.Itens[0].Status);
        Assert.Equal(45m, resultado.Itens[0].ValorReembolsavel);

        var copia = resultado.Itens[1];
        Assert.Equal("alimentacao", copia.Categoria);
        Assert.Equal(Status.Recusado, copia.Status);
        Assert.Equal(Motivo.Duplicata, copia.Motivo);
        Assert.Equal(0m, copia.ValorReembolsavel);
        Assert.Null(copia.LimiteAplicado);
        Assert.Equal("Duplicata de d-1: mesma data, categoria, fornecedor e valor.", copia.Justificativa);
        Assert.Equal(45m, resultado.Resumo.TotalReembolsavel);
    }

    [Fact]
    public void RN006_TresCopias_UmaPagaDuasCitamAMesma()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-08", "alimentacao", 30m, fornecedor: "Padaria"),
            Despesa("d-2", "2026-07-08", "alimentacao", 30m, fornecedor: "Padaria"),
            Despesa("d-3", "2026-07-08", "alimentacao", 30m, fornecedor: "Padaria"));

        Assert.Equal(Status.Aprovado, resultado.Itens[0].Status);
        Assert.Equal(30m, resultado.Itens[0].ValorReembolsavel);

        foreach (var copia in resultado.Itens.Skip(1))
        {
            Assert.Equal(Status.Recusado, copia.Status);
            Assert.Equal(Motivo.Duplicata, copia.Motivo);
            Assert.Equal(0m, copia.ValorReembolsavel);
            Assert.Equal("Duplicata de d-1: mesma data, categoria, fornecedor e valor.", copia.Justificativa);
        }

        Assert.Equal(30m, resultado.Resumo.TotalReembolsavel);
    }

    [Fact]
    public void RN006_PrimeiraCopiaSemNota_MantidaACopiaComNota()
    {
        var resultado = Calcular(
            Despesa("d-1", "2026-07-08", "transporte urbano", 120m, nota: false, fornecedor: "Taxi"),
            Despesa("d-2", "2026-07-08", "transporte urbano", 120m, nota: true, fornecedor: "Taxi"));

        var semNota = resultado.Itens[0];
        Assert.Equal(Status.Recusado, semNota.Status);
        Assert.Equal(Motivo.Duplicata, semNota.Motivo);
        Assert.Equal("Duplicata de d-2: mesma data, categoria, fornecedor e valor.", semNota.Justificativa);

        var comNota = resultado.Itens[1];
        Assert.Equal(Status.Parcial, comNota.Status);
        Assert.Equal(Motivo.LimiteExcedido, comNota.Motivo);
        Assert.Equal(80m, comNota.ValorReembolsavel);
    }

    // RN-004 + RN-009 + RN-011: hospedagem e o período

    [Fact]
    public void RN004_RN009_HospedagemAntesDoPeriodo_RecusadaENaoComprovaViagem()
    {
        // check-in em 29/06 com 3 diárias: as diárias chegariam a 02/07, dentro do período
        var resultado = Calcular(
            Despesa("d-h", "2026-06-29", "hospedagem", 600m, descricao: "Hotel - 3 diarias"),
            Despesa("d-a", "2026-07-01", "alimentacao", 90m),
            Despesa("d-b", "2026-07-02", "alimentacao", 90m));

        var hospedagem = resultado.Itens[0];
        Assert.Equal(Status.Recusado, hospedagem.Status);
        Assert.Equal(Motivo.ForaDoPeriodo, hospedagem.Motivo);
        Assert.Equal(0m, hospedagem.ValorReembolsavel);
        Assert.False(hospedagem.EmViagem);
        Assert.Null(hospedagem.LimiteAplicado);
        Assert.Equal("Data 29/06/2026 fora do período de 01/07/2026 a 31/07/2026.", hospedagem.Justificativa);

        foreach (var alimentacao in resultado.Itens.Skip(1))
        {
            Assert.False(alimentacao.EmViagem);
            Assert.Equal(Status.Parcial, alimentacao.Status);
            Assert.Equal(60m, alimentacao.ValorReembolsavel);
            Assert.Equal(60m, alimentacao.LimiteAplicado);
        }
    }

    [Fact]
    public void RN004_RN011_HospedagemTerminaAposPeriodo_PagaInteira()
    {
        var resultado = Calcular(
            Despesa("d-h", "2026-07-30", "hospedagem", 1250m, descricao: "Hotel - 5 diarias"));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Aprovado, item.Status);
        Assert.Equal(Motivo.DentroDoLimite, item.Motivo);
        Assert.Equal(1250m, item.ValorReembolsavel);
        Assert.Equal(1250m, item.LimiteAplicado);
        Assert.True(item.EmViagem);
        Assert.Equal(
            "Limite de hospedagem é R$ 1.250,00 (5 diárias × R$ 250,00); valor dentro do limite.",
            item.Justificativa);
    }

    // RN-006 + RN-009: só a hospedagem mantida comprova viagem

    [Fact]
    public void RN006_RN009_HospedagensDuplicadas_ViagemCobreSoDaMantida()
    {
        // a mantida declara 2 diárias (viagem de 10 a 12/07); a cópia declara 5 noites e não vale
        var resultado = Calcular(
            Despesa("d-h1", "2026-07-10", "hospedagem", 400m, fornecedor: "Hotel Sol", descricao: "2 diarias"),
            Despesa("d-h2", "2026-07-10", "hospedagem", 400m, fornecedor: "Hotel Sol", descricao: "5 noites"),
            Despesa("d-a", "2026-07-12", "alimentacao", 90m),
            Despesa("d-b", "2026-07-13", "alimentacao", 90m));

        Assert.Equal(Status.Aprovado, resultado.Itens[0].Status);
        Assert.Equal(400m, resultado.Itens[0].ValorReembolsavel);
        Assert.Equal(500m, resultado.Itens[0].LimiteAplicado);

        var copia = resultado.Itens[1];
        Assert.Equal(Status.Recusado, copia.Status);
        Assert.Equal(Motivo.Duplicata, copia.Motivo);
        Assert.Equal("Duplicata de d-h1: mesma data, categoria, fornecedor e valor.", copia.Justificativa);

        Assert.True(resultado.Itens[2].EmViagem);
        Assert.Equal(90m, resultado.Itens[2].LimiteAplicado);
        Assert.False(resultado.Itens[3].EmViagem);
        Assert.Equal(60m, resultado.Itens[3].ValorReembolsavel);
        Assert.Equal(60m, resultado.Itens[3].LimiteAplicado);
    }

    // RN-008: escritas variadas da quantidade de diárias

    [Fact]
    public void RN008_EscritasVariadasDeDiarias_2_3_1_1()
    {
        // datas e valores distintos: nenhuma é duplicata; o limite_aplicado revela a quantidade lida
        var resultado = Calcular(
            Despesa("d-1", "2026-07-01", "hospedagem", 100m, descricao: "2diarias"),
            Despesa("d-2", "2026-07-10", "hospedagem", 110m, descricao: "3 pernoites"),
            Despesa("d-3", "2026-07-15", "hospedagem", 120m, descricao: "1,5 diarias"),
            Despesa("d-4", "2026-07-20", "hospedagem", 130m, descricao: "2 diariamente"));

        Assert.Equal([500m, 750m, 250m, 250m], resultado.Itens.Select(item => item.LimiteAplicado));
        Assert.All(resultado.Itens, item => Assert.Equal(Status.Aprovado, item.Status));
        Assert.Equal("Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); valor dentro do limite.", resultado.Itens[0].Justificativa);
        Assert.Equal("Limite de hospedagem é R$ 750,00 (3 diárias × R$ 250,00); valor dentro do limite.", resultado.Itens[1].Justificativa);
        Assert.Equal("Limite de hospedagem é R$ 250,00 (1 diária × R$ 250,00); valor dentro do limite.", resultado.Itens[2].Justificativa);
        Assert.Equal("Limite de hospedagem é R$ 250,00 (1 diária × R$ 250,00); valor dentro do limite.", resultado.Itens[3].Justificativa);
    }

    // RN-012: texto vazio no fornecedor não impede o processamento

    [Fact]
    public void RN012_FornecedorVazio_ProcessadaNormalmente()
    {
        var resultado = Calcular(Despesa("d-1", "2026-07-03", "alimentacao", 40m, fornecedor: ""));

        var item = Assert.Single(resultado.Itens);
        Assert.Equal(Status.Aprovado, item.Status);
        Assert.Equal(40m, item.ValorReembolsavel);
    }
}
