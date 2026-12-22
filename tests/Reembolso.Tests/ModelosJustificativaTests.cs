using Reembolso.Core;
using Reembolso.Core.Justificativas;

namespace Reembolso.Tests;

public class ModelosJustificativaTests
{
    private const string Alim = "alimentacao";
    private const string Transp = "transporte_urbano";
    private const string Repr = "representacao";

    // Textos esperados copiados da spec 4.3 (e do exemplo da 4.2), nunca da saída do código.
    public static IEnumerable<object[]> Modelos()
    {
        yield return Linha("DENTRO_DO_LIMITE alimentação",
            ModelosJustificativa.DentroDoLimiteDiario(Alim, 60m, false, 50m),
            "Limite diário de alimentação é R$ 60,00; valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE transporte",
            ModelosJustificativa.DentroDoLimiteDiario(Transp, 80m, false, 50m),
            "Limite diário de transporte urbano é R$ 80,00; valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE em viagem",
            ModelosJustificativa.DentroDoLimiteDiario(Alim, 90m, true, 50m),
            "Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE hospedagem",
            ModelosJustificativa.DentroDoLimiteHospedagem(500m, 2, 250m),
            "Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE hospedagem 1 diária",
            ModelosJustificativa.DentroDoLimiteHospedagem(250m, 1, 250m),
            "Limite de hospedagem é R$ 250,00 (1 diária × R$ 250,00); valor dentro do limite.");
        yield return Linha("LIMITE_EXCEDIDO alimentação (d-001 da spec 4.2)",
            ModelosJustificativa.LimiteExcedidoDiario(Alim, 60m, false, 50m, 12.50m),
            "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.");
        yield return Linha("LIMITE_EXCEDIDO transporte em viagem",
            ModelosJustificativa.LimiteExcedidoDiario(Transp, 120m, true, 50m, 5m),
            "Limite diário de transporte urbano é R$ 120,00 (ampliado em 50% por viagem); excedente de R$ 5,00 cortado.");
        yield return Linha("LIMITE_EXCEDIDO com consumo anterior",
            ModelosJustificativa.LimiteExcedidoDiarioComConsumo(Alim, 60m, false, 50m, 20m, ["d-020"], 10m),
            "Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 após d-020; excedente de R$ 10,00 cortado.");
        yield return Linha("LIMITE_EXCEDIDO com consumo de vários itens",
            ModelosJustificativa.LimiteExcedidoDiarioComConsumo(Alim, 90m, true, 50m, 15.50m, ["d-001", "d-002"], 4.50m),
            "Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); restavam R$ 15,50 após d-001 e d-002; excedente de R$ 4,50 cortado.");
        yield return Linha("LIMITE_EXCEDIDO hospedagem",
            ModelosJustificativa.LimiteExcedidoHospedagem(500m, 2, 250m, 100m),
            "Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); excedente de R$ 100,00 cortado.");
        yield return Linha("LIMITE_EXCEDIDO hospedagem acima de mil",
            ModelosJustificativa.LimiteExcedidoHospedagem(1250m, 5, 250m, 0.01m),
            "Limite de hospedagem é R$ 1.250,00 (5 diárias × R$ 250,00); excedente de R$ 0,01 cortado.");
        yield return Linha("LIMITE_ESGOTADO (d-002 da spec 4.2)",
            ModelosJustificativa.LimiteEsgotado(Alim, 60m, false, 50m, ["d-001"]),
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.");
        yield return Linha("LIMITE_ESGOTADO vários itens em viagem",
            ModelosJustificativa.LimiteEsgotado(Transp, 120m, true, 50m, ["d-001", "d-002", "d-003"]),
            "Limite diário de transporte urbano é R$ 120,00 (ampliado em 50% por viagem) e já foi consumido por d-001, d-002 e d-003.");
        yield return Linha("SEM_NOTA_FISCAL",
            ModelosJustificativa.SemNotaFiscal(100.01m, 100m),
            "Despesa de R$ 100,01 excede R$ 100,00 e exige nota fiscal, que não foi informada.");
        yield return Linha("DIARIAS_INVALIDAS",
            ModelosJustificativa.DiariasInvalidas(),
            "Quantidade de diárias inválida na descrição; hospedagem recusada.");
        yield return Linha("DUPLICATA",
            ModelosJustificativa.Duplicata("d-006"),
            "Duplicata de d-006: mesma data, categoria, fornecedor e valor.");
        yield return Linha("CATEGORIA_NAO_REEMBOLSAVEL",
            ModelosJustificativa.CategoriaNaoReembolsavel("coworking"),
            "Categoria 'coworking' não é coberta pela política de reembolso.");
        yield return Linha("FORA_DO_PERIODO",
            ModelosJustificativa.ForaDoPeriodo(new DateOnly(2026, 4, 15), new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
            "Data 15/04/2026 fora do período de 01/07/2026 a 31/07/2026.");
        yield return Linha("VALOR_NAO_POSITIVO",
            ModelosJustificativa.ValorNaoPositivo(-45m),
            "Valor de -R$ 45,00 não é positivo; despesa ignorada.");
        yield return Linha("DENTRO_DO_LIMITE representação em viagem",
            ModelosJustificativa.DentroDoLimiteDiario(Repr, 450m, true, 50m),
            "Limite diário de representação é R$ 450,00 (ampliado em 50% por viagem); valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE {percentual} vem da política",
            ModelosJustificativa.DentroDoLimiteDiario(Alim, 75m, true, 25m),
            "Limite diário de alimentação é R$ 75,00 (ampliado em 25% por viagem); valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE {percentual} fracionário",
            ModelosJustificativa.DentroDoLimiteDiario(Alim, 67.5m, true, 12.5m),
            "Limite diário de alimentação é R$ 67,50 (ampliado em 12,5% por viagem); valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE {percentual} não aparece fora de viagem",
            ModelosJustificativa.DentroDoLimiteDiario(Repr, 300m, false, 50m),
            "Limite diário de representação é R$ 300,00; valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE {rotulo} de outra categoria troca _ por espaço",
            ModelosJustificativa.DentroDoLimiteDiario("material_escritorio", 40m, false, 50m),
            "Limite diário de material escritorio é R$ 40,00; valor dentro do limite.");
        yield return Linha("DENTRO_DO_LIMITE hospedagem com limite_diaria de outro centro",
            ModelosJustificativa.DentroDoLimiteHospedagem(1200m, 3, 400m),
            "Limite de hospedagem é R$ 1.200,00 (3 diárias × R$ 400,00); valor dentro do limite.");
        yield return Linha("LIMITE_EXCEDIDO hospedagem com limite_diaria de outro centro",
            ModelosJustificativa.LimiteExcedidoHospedagem(1200m, 3, 400m, 50m),
            "Limite de hospedagem é R$ 1.200,00 (3 diárias × R$ 400,00); excedente de R$ 50,00 cortado.");
        yield return Linha("SEM_NOTA_FISCAL piso da política",
            ModelosJustificativa.SemNotaFiscal(220m, 150m),
            "Despesa de R$ 220,00 excede R$ 150,00 e exige nota fiscal, que não foi informada.");
        yield return Linha("CATEGORIA_NAO_REEMBOLSAVEL limite zero",
            ModelosJustificativa.CategoriaComLimiteZero("hospedagem"),
            "Categoria 'hospedagem' tem limite zero na política aplicada; não é reembolsável.");
        yield return Linha("MOEDA_SEM_TAXA",
            ModelosJustificativa.MoedaSemTaxa("GBP", new DateOnly(2026, 7, 14)),
            "Sem taxa de câmbio para GBP em 14/07/2026 ou em data anterior; despesa recusada.");
        yield return Linha("MOEDA_SEM_TAXA moeda em maiúsculas",
            ModelosJustificativa.MoedaSemTaxa("usd", new DateOnly(2026, 7, 10)),
            "Sem taxa de câmbio para USD em 10/07/2026 ou em data anterior; despesa recusada.");
        yield return Linha("LANCAMENTO_FORA_DA_POLITICA_VIGENTE",
            ModelosJustificativa.LancamentoForaDaPoliticaVigente(new DateOnly(2026, 6, 30), new DateOnly(2026, 7, 1)),
            "Data 30/06/2026 anterior à vigência da política (01/07/2026); despesa recusada.");
        yield return Linha("VALOR_NAO_POSITIVO zero",
            ModelosJustificativa.ValorNaoPositivo(0m),
            "Valor de R$ 0,00 não é positivo; despesa ignorada.");
    }

    [Theory]
    [MemberData(nameof(Modelos))]
    public void Justificativa_ModeloPorMotivo_TextoExatoDaSpec(string modelo, string atual, string esperado)
    {
        Assert.True(esperado == atual, $"{modelo}: esperado \"{esperado}\", obtido \"{atual}\"");
    }

    private static object[] Linha(string modelo, string atual, string esperado) => [modelo, atual, esperado];
}
