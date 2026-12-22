using System.Text.Json;
using Reembolso.Cli;

namespace Reembolso.Tests;

/// <summary>
/// T-017 — executa a CLI de verdade sobre <c>exemplos/despesas-exemplo.json</c> e confere o resultado
/// contra a tabela da spec (seção 9) e os textos da seção 4.2. Os esperados vêm da spec, não da saída.
/// </summary>
public sealed class ExemploPontaAPontaTests : IDisposable
{
    private sealed record ItemEsperado(
        string Id,
        decimal Solicitado,
        decimal Reembolsavel,
        string Status,
        string Motivo,
        bool EmViagem,
        decimal? LimiteAplicado);

    // Tabela da seção 9 da spec; "nulo" vira null.
    private static readonly ItemEsperado[] TabelaSecao9 =
    [
        new("d-001", 72.50m, 60.00m, "parcial", "LIMITE_EXCEDIDO", false, 60.00m),
        new("d-002", 38.00m, 0.00m, "recusado", "LIMITE_ESGOTADO", false, 60.00m),
        new("d-003", 100.00m, 80.00m, "parcial", "LIMITE_EXCEDIDO", false, 80.00m),
        new("d-004", 100.01m, 0.00m, "recusado", "SEM_NOTA_FISCAL", false, null),
        new("d-005", 89.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", false, null),
        new("d-006", 54.90m, 54.90m, "aprovado", "DENTRO_DO_LIMITE", false, 60.00m),
        new("d-007", 54.90m, 0.00m, "recusado", "DUPLICATA", false, null),
        new("d-008", 41.00m, 0.00m, "recusado", "FORA_DO_PERIODO", false, null),
        new("d-009", -45.00m, 0.00m, "ignorado", "VALOR_NAO_POSITIVO", false, null),
        new("d-010", 480.00m, 480.00m, "aprovado", "DENTRO_DO_LIMITE", true, 500.00m),
        new("d-011", 33.33m, 33.33m, "aprovado", "DENTRO_DO_LIMITE", true, 90.00m),
        new("d-012", 47.20m, 47.20m, "aprovado", "DENTRO_DO_LIMITE", false, 60.00m),
        new("d-013", 690.00m, 0.00m, "recusado", "SEM_NOTA_FISCAL", true, null),
        new("d-014", 61.00m, 60.00m, "parcial", "LIMITE_EXCEDIDO", false, 60.00m),
    ];

    private const decimal TotalSolicitadoSpec = 1861.84m;
    private const decimal TotalReembolsavelSpec = 815.43m;
    private const decimal TotalNaoReembolsavelSpec = 1046.41m;

    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "reembolso-exemplo-" + Guid.NewGuid().ToString("N"));

    public ExemploPontaAPontaTests() => Directory.CreateDirectory(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private static string RaizDoRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Reembolso.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Reembolso.sln não encontrado.");
    }

    private static string CaminhoExemplo() => Path.Combine(RaizDoRepositorio(), "exemplos", "despesas-exemplo.json");

    private string ExecutarCli(string nomeSaida)
    {
        var saida = Path.Combine(_pasta, nomeSaida);
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();

        var codigo = ComandoCalcular.Executar([
            "calcular", "--input", CaminhoExemplo(), "--output", saida,
            "--politica", Path.Combine(RaizDoRepositorio(), "exemplos", "politica-padrao.json"),
            "--cambio", Path.Combine(RaizDoRepositorio(), "Envelope-02", "cambio.json"),
        ], stdout, stderr);

        Assert.True(codigo == 0, $"CLI saiu com código {codigo}. stderr: {stderr}");
        Assert.True(File.Exists(saida));
        return saida;
    }

    private JsonDocument ProcessarExemplo() => JsonDocument.Parse(File.ReadAllText(ExecutarCli("resultado.json")));

    private static JsonElement[] Itens(JsonDocument json) => json.RootElement.GetProperty("itens").EnumerateArray().ToArray();

    private static JsonElement ItemPorId(JsonDocument json, string id) =>
        Itens(json).Single(i => i.GetProperty("id").GetString() == id);

    [Fact]
    public void Exemplo_ItensETotais_ConformeSecao9()
    {
        using var json = ProcessarExemplo();
        var itens = Itens(json);

        Assert.Equal(14, itens.Length);
        Assert.Equal(TabelaSecao9.Length, itens.Length);

        for (var i = 0; i < TabelaSecao9.Length; i++)
        {
            var esperado = TabelaSecao9[i];
            var item = itens[i];

            Assert.Equal(esperado.Id, item.GetProperty("id").GetString());
            Assert.True(esperado.Solicitado == item.GetProperty("valor_solicitado").GetDecimal(),
                $"{esperado.Id}: valor_solicitado esperado {esperado.Solicitado}, obtido {item.GetProperty("valor_solicitado").GetDecimal()}");
            Assert.True(esperado.Reembolsavel == item.GetProperty("valor_reembolsavel").GetDecimal(),
                $"{esperado.Id}: valor_reembolsavel esperado {esperado.Reembolsavel}, obtido {item.GetProperty("valor_reembolsavel").GetDecimal()}");
            Assert.Equal(esperado.Status, item.GetProperty("status").GetString());
            Assert.Equal(esperado.Motivo, item.GetProperty("motivo").GetString());
            Assert.Equal(esperado.EmViagem, item.GetProperty("em_viagem").GetBoolean());

            var limite = item.GetProperty("limite_aplicado");
            if (esperado.LimiteAplicado is null)
            {
                Assert.True(limite.ValueKind == JsonValueKind.Null, $"{esperado.Id}: limite_aplicado deveria ser null, veio {limite}");
            }
            else
            {
                Assert.Equal(JsonValueKind.Number, limite.ValueKind);
                Assert.True(esperado.LimiteAplicado.Value == limite.GetDecimal(),
                    $"{esperado.Id}: limite_aplicado esperado {esperado.LimiteAplicado}, obtido {limite.GetDecimal()}");
            }
        }

        var resumo = json.RootElement.GetProperty("resumo");
        Assert.Equal(TotalSolicitadoSpec, resumo.GetProperty("total_solicitado").GetDecimal());
        Assert.Equal(TotalReembolsavelSpec, resumo.GetProperty("total_reembolsavel").GetDecimal());
        Assert.Equal(TotalNaoReembolsavelSpec, resumo.GetProperty("total_nao_reembolsavel").GetDecimal());
    }

    [Fact]
    public void Exemplo_Justificativas_D001eD002_TextoDaSpec()
    {
        using var json = ProcessarExemplo();

        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
            ItemPorId(json, "d-001").GetProperty("justificativa").GetString());
        Assert.Equal(
            "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
            ItemPorId(json, "d-002").GetProperty("justificativa").GetString());
    }

    [Fact]
    public void Exemplo_JustificativasDeModelosSimples_ConformeSecao43()
    {
        // Modelos da seção 4.3 cujos campos são determinados pela própria tabela da seção 9 e pela entrada.
        using var json = ProcessarExemplo();

        var esperadas = new Dictionary<string, string>
        {
            ["d-004"] = "Despesa de R$ 100,01 excede R$ 100,00 e exige nota fiscal, que não foi informada.",
            ["d-005"] = "Categoria 'coworking' não é coberta pela política de reembolso.",
            ["d-007"] = "Duplicata de d-006: mesma data, categoria, fornecedor e valor.",
            ["d-008"] = "Data 15/04/2026 fora do período de 01/07/2026 a 31/07/2026.",
            ["d-009"] = "Valor de -R$ 45,00 não é positivo; despesa ignorada.",
            ["d-013"] = "Despesa de R$ 690,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.",
        };

        foreach (var (id, texto) in esperadas)
        {
            Assert.Equal(texto, ItemPorId(json, id).GetProperty("justificativa").GetString());
        }
    }

    [Fact]
    public void Exemplo_TodoItemDaEntrada_AparecePreenchidoNaOrdemDaEntrada()
    {
        using var entrada = JsonDocument.Parse(File.ReadAllText(CaminhoExemplo()));
        var idsEntrada = entrada.RootElement.GetProperty("despesas").EnumerateArray()
            .Select(d => d.GetProperty("id").GetString())
            .ToArray();

        using var json = ProcessarExemplo();
        var itens = Itens(json);

        Assert.Equal(idsEntrada, itens.Select(i => i.GetProperty("id").GetString()).ToArray());

        foreach (var item in itens)
        {
            var id = item.GetProperty("id").GetString();
            foreach (var campo in new[] { "status", "motivo", "justificativa" })
            {
                Assert.True(
                    !string.IsNullOrWhiteSpace(item.GetProperty(campo).GetString()),
                    $"{id}: campo '{campo}' vazio");
            }
        }
    }

    [Fact]
    public void Exemplo_TotalReembolsavel_ESomaExataDosItens()
    {
        using var json = ProcessarExemplo();
        var resumo = json.RootElement.GetProperty("resumo");

        var somaReembolsavel = Itens(json).Sum(i => i.GetProperty("valor_reembolsavel").GetDecimal());
        var somaSolicitado = Itens(json)
            .Where(i => i.GetProperty("status").GetString() != "ignorado")
            .Sum(i => i.GetProperty("valor_solicitado").GetDecimal());

        Assert.Equal(somaReembolsavel, resumo.GetProperty("total_reembolsavel").GetDecimal());
        Assert.Equal(somaSolicitado, resumo.GetProperty("total_solicitado").GetDecimal());
        Assert.Equal(
            resumo.GetProperty("total_solicitado").GetDecimal() - resumo.GetProperty("total_reembolsavel").GetDecimal(),
            resumo.GetProperty("total_nao_reembolsavel").GetDecimal());
    }

    [Fact]
    public void Exemplo_DuasExecucoes_MesmaSaida()
    {
        var primeira = ExecutarCli("execucao-1.json");
        var segunda = ExecutarCli("execucao-2.json");

        Assert.Equal(File.ReadAllBytes(primeira), File.ReadAllBytes(segunda));
    }
}
