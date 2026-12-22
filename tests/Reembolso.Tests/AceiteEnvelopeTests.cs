using System.Globalization;
using System.Text;
using System.Text.Json;
using Reembolso.Cli;

namespace Reembolso.Tests;

/// <summary>
/// T-031 — aceite de ponta a ponta do envelope e do exemplo com as duas políticas. Roda <c>ComandoCalcular</c>
/// sobre os arquivos reais (<c>exemplos/</c> e <c>Envelope-02/</c>) e confere as tabelas 9.2 a 9.4 e os casos
/// novos da seção 7. Os esperados foram copiados da spec, nunca da saída do sistema.
/// </summary>
public sealed class AceiteEnvelopeTests : IDisposable
{
    private sealed record Linha(
        string Id,
        string Moeda,
        decimal? Taxa,
        string? DataTaxa,
        decimal? Solicitado,
        decimal Reembolsavel,
        string Status,
        string Motivo,
        bool EmViagem,
        decimal? Limite);

    // Tabela 9.2 (política v4, exemplo da Marina). Moeda sempre BRL.
    private static readonly Linha[] Tabela92 =
    [
        B("d-001", 72.50m, 72.50m, "aprovado", "DENTRO_DO_LIMITE", false, 75.00m),
        B("d-002", 38.00m, 2.50m, "parcial", "LIMITE_EXCEDIDO", false, 75.00m),
        B("d-003", 100.00m, 80.00m, "parcial", "LIMITE_EXCEDIDO", false, 80.00m),
        B("d-004", 100.01m, 0.00m, "recusado", "SEM_NOTA_FISCAL", false, null),
        B("d-005", 89.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", false, null),
        B("d-006", 54.90m, 54.90m, "aprovado", "DENTRO_DO_LIMITE", false, 75.00m),
        B("d-007", 54.90m, 0.00m, "recusado", "DUPLICATA", false, null),
        B("d-008", 41.00m, 0.00m, "recusado", "FORA_DO_PERIODO", false, null),
        B("d-009", -45.00m, 0.00m, "ignorado", "VALOR_NAO_POSITIVO", false, null),
        B("d-010", 480.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", true, null),
        B("d-011", 33.33m, 33.33m, "aprovado", "DENTRO_DO_LIMITE", true, 112.50m),
        B("d-012", 47.20m, 47.20m, "aprovado", "DENTRO_DO_LIMITE", false, 75.00m),
        B("d-013", 690.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", true, null),
        B("d-014", 61.00m, 61.00m, "aprovado", "DENTRO_DO_LIMITE", false, 75.00m),
    ];

    // Tabela 9.3 (Rafael, CC-COMERCIAL, política v4).
    private static readonly Linha[] Tabela93 =
    [
        B("e-001", 340.00m, 300.00m, "parcial", "LIMITE_EXCEDIDO", false, 300.00m),
        new("e-002", "EUR", 5.93m, "2026-07-14", 130.46m, 90.00m, "parcial", "LIMITE_EXCEDIDO", false, 90.00m),
        new("e-003", "EUR", 5.88m, "2026-07-15", 85.26m, 85.26m, "aprovado", "DENTRO_DO_LIMITE", false, 90.00m),
        new("e-004", "EUR", 5.96m, "2026-07-17", 178.80m, 90.00m, "parcial", "LIMITE_EXCEDIDO", false, 90.00m),
        new("e-005", "USD", 5.50m, "2026-07-20", 220.00m, 0.00m, "recusado", "SEM_NOTA_FISCAL", false, null),
        new("e-006", "GBP", null, null, null, 0.00m, "recusado", "MOEDA_SEM_TAXA", false, null),
        B("e-007", 1200.00m, 1200.00m, "aprovado", "DENTRO_DO_LIMITE", true, 1200.00m),
        B("e-008", 95.00m, 95.00m, "aprovado", "DENTRO_DO_LIMITE", true, 135.00m),
        B("e-009", 120.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", true, null),
        B("e-010", 88.00m, 88.00m, "aprovado", "DENTRO_DO_LIMITE", false, 90.00m),
    ];

    // Tabela 9.4 (Dani, CC-SUPORTE-N2 sem entrada: política padrao).
    private static readonly Linha[] Tabela94 =
    [
        B("f-001", 58.00m, 58.00m, "aprovado", "DENTRO_DO_LIMITE", false, 60.00m),
        B("f-002", 310.00m, 250.00m, "parcial", "LIMITE_EXCEDIDO", true, 250.00m),
        B("f-003", 190.00m, 0.00m, "recusado", "CATEGORIA_NAO_REEMBOLSAVEL", true, null),
        new("f-004", "USD", 5.48m, "2026-07-21", 65.76m, 65.76m, "aprovado", "DENTRO_DO_LIMITE", false, 80.00m),
    ];

    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "reembolso-aceite-" + Guid.NewGuid().ToString("N"));
    private int _contador;

    public AceiteEnvelopeTests() => Directory.CreateDirectory(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private static Linha B(string id, decimal solicitado, decimal reembolsavel, string status, string motivo, bool emViagem, decimal? limite) =>
        new(id, "BRL", null, null, solicitado, reembolsavel, status, motivo, emViagem, limite);

    // ---------- infraestrutura ----------

    private static string RaizDoRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Reembolso.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Reembolso.sln não encontrado.");
    }

    private static string Repo(params string[] partes) => Path.Combine([RaizDoRepositorio(), .. partes]);

    private static string PoliticaPadrao => Repo("exemplos", "politica-padrao.json");

    private static string PoliticaV4 => Repo("Envelope-02", "politica-v4.json");

    private static string Cambio => Repo("Envelope-02", "cambio.json");

    private string Escrever(string conteudo)
    {
        var caminho = Path.Combine(_pasta, $"arquivo-{++_contador}.json");
        File.WriteAllText(caminho, conteudo, new UTF8Encoding(false));
        return caminho;
    }

    private (int Codigo, string Erro, string Saida) Rodar(string entrada, string? politica, string? cambio, string? nomeSaida = null)
    {
        var saida = Path.Combine(_pasta, nomeSaida ?? $"saida-{++_contador}.json");
        var args = new List<string> { "calcular", "--input", entrada, "--output", saida };
        if (politica is not null)
        {
            args.AddRange(["--politica", politica]);
        }

        if (cambio is not null)
        {
            args.AddRange(["--cambio", cambio]);
        }

        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        var codigo = ComandoCalcular.Executar([.. args], stdout, stderr);
        return (codigo, stderr.ToString(), saida);
    }

    private JsonDocument Processar(string entrada, string politica, string? cambio = null)
    {
        var (codigo, erro, saida) = Rodar(entrada, politica, cambio ?? Cambio);
        Assert.True(codigo == 0, $"CLI saiu com código {codigo}. stderr: {erro}");
        return JsonDocument.Parse(File.ReadAllText(saida));
    }

    private JsonDocument ProcessarJson(string solicitacao, string? politica = null) =>
        Processar(Escrever(solicitacao), politica ?? PoliticaV4);

    private static JsonElement[] Itens(JsonDocument json) => json.RootElement.GetProperty("itens").EnumerateArray().ToArray();

    private static JsonElement Item(JsonDocument json, string id) =>
        Itens(json).Single(i => i.GetProperty("id").GetString() == id);

    private static decimal Decimal(JsonElement e, string campo) => e.GetProperty(campo).GetDecimal();

    private static void ConferirTabela(JsonDocument json, Linha[] tabela)
    {
        var itens = Itens(json);
        Assert.Equal(tabela.Length, itens.Length);

        for (var i = 0; i < tabela.Length; i++)
        {
            var esperado = tabela[i];
            var item = itens[i];
            var id = esperado.Id;

            Assert.Equal(id, item.GetProperty("id").GetString());
            Assert.True(esperado.Moeda == item.GetProperty("moeda").GetString(), $"{id}: moeda");
            ConferirNumeroOuNulo(id, "taxa_cambio", esperado.Taxa, item.GetProperty("taxa_cambio"));
            if (esperado.DataTaxa is null)
            {
                Assert.True(item.GetProperty("data_taxa").ValueKind == JsonValueKind.Null, $"{id}: data_taxa deveria ser null");
            }
            else
            {
                Assert.Equal(esperado.DataTaxa, item.GetProperty("data_taxa").GetString());
            }

            ConferirNumeroOuNulo(id, "valor_solicitado", esperado.Solicitado, item.GetProperty("valor_solicitado"));
            Assert.True(esperado.Reembolsavel == Decimal(item, "valor_reembolsavel"),
                $"{id}: valor_reembolsavel esperado {esperado.Reembolsavel}, obtido {Decimal(item, "valor_reembolsavel")}");
            Assert.Equal(esperado.Status, item.GetProperty("status").GetString());
            Assert.Equal(esperado.Motivo, item.GetProperty("motivo").GetString());
            Assert.True(esperado.EmViagem == item.GetProperty("em_viagem").GetBoolean(), $"{id}: em_viagem");
            ConferirNumeroOuNulo(id, "limite_aplicado", esperado.Limite, item.GetProperty("limite_aplicado"));
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("justificativa").GetString()), $"{id}: justificativa vazia");
        }
    }

    private static void ConferirNumeroOuNulo(string id, string campo, decimal? esperado, JsonElement atual)
    {
        if (esperado is null)
        {
            Assert.True(atual.ValueKind == JsonValueKind.Null, $"{id}: {campo} deveria ser null, veio {atual}");
        }
        else
        {
            Assert.Equal(JsonValueKind.Number, atual.ValueKind);
            Assert.True(esperado.Value == atual.GetDecimal(), $"{id}: {campo} esperado {esperado}, obtido {atual.GetDecimal()}");
        }
    }

    private static void ConferirTotais(JsonDocument json, decimal solicitado, decimal reembolsavel, decimal naoReembolsavel)
    {
        var resumo = json.RootElement.GetProperty("resumo");
        Assert.Equal(solicitado, Decimal(resumo, "total_solicitado"));
        Assert.Equal(reembolsavel, Decimal(resumo, "total_reembolsavel"));
        Assert.Equal(naoReembolsavel, Decimal(resumo, "total_nao_reembolsavel"));
    }

    private static string Despesa(string id, string data, string categoria, string descricao, string fornecedor,
        string valor, bool nota, string? moedaJson = null) =>
        $$"""
        { "id": "{{id}}", "data": "{{data}}", "categoria": "{{categoria}}", "descricao": "{{descricao}}",
          "fornecedor": "{{fornecedor}}", "valor": {{valor}}, "tem_nota_fiscal": {{(nota ? "true" : "false")}}{{(moedaJson is null ? "" : $", \"moeda\": {moedaJson}")}} }
        """;

    private static string Solicitacao(string centroCusto, string[] despesas, string inicio = "2026-07-01", string fim = "2026-07-31") =>
        $$"""
        {
          "colaborador": { "id": "c-1", "nome": "Teste", "centro_custo": "{{centroCusto}}" },
          "periodo": { "competencia": "2026-07", "inicio": "{{inicio}}", "fim": "{{fim}}" },
          "despesas": [ {{string.Join(",\n", despesas)}} ]
        }
        """;

    // ---------- tabelas 9.1 a 9.4 ----------

    [Fact]
    public void Exemplo_PoliticaPadrao_TotalConformeTabela91()
    {
        // Os itens da 9.1 já são comparados em ExemploPontaAPontaTests.Exemplo_ItensETotais_ConformeSecao9;
        // aqui só se confirma o total pelo caminho Envelope-02/cambio.json do aceite desta task.
        using var json = Processar(Repo("exemplos", "despesas-exemplo.json"), PoliticaPadrao);

        ConferirTotais(json, 1861.84m, 815.43m, 1046.41m);
        Assert.Equal("v4", json.RootElement.GetProperty("politica").GetProperty("versao").GetString());
        Assert.Equal("padrao", json.RootElement.GetProperty("politica").GetProperty("origem").GetString());
    }

    [Fact]
    public void Exemplo_PoliticaV4_ConformeTabela92()
    {
        using var json = Processar(Repo("exemplos", "despesas-exemplo.json"), PoliticaV4);

        ConferirTabela(json, Tabela92);
        ConferirTotais(json, 1861.84m, 351.43m, 1510.41m);

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("v4", politica.GetProperty("versao").GetString());
        Assert.Equal("CC-ENG-PLATAFORMA", politica.GetProperty("centro_custo").GetString());
        Assert.Equal("centro_custo", politica.GetProperty("origem").GetString());

        // d-013 sai por categoria (hospedagem com limite zero), não por nota: a categoria vem antes (seção 8).
        Assert.Equal("Categoria 'hospedagem' tem limite zero na política aplicada; não é reembolsável.",
            Item(json, "d-013").GetProperty("justificativa").GetString());
        Assert.Equal("Limite diário de alimentação é R$ 75,00; restavam R$ 2,50 após d-001; excedente de R$ 35,50 cortado.",
            Item(json, "d-002").GetProperty("justificativa").GetString());
    }

    [Fact]
    public void Envelope_Rafael_ConformeTabela93()
    {
        using var json = Processar(Repo("Envelope-02", "despesas-envelope.json"), PoliticaV4);

        ConferirTabela(json, Tabela93);
        ConferirTotais(json, 2457.52m, 1948.26m, 509.26m);

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("CC-COMERCIAL", politica.GetProperty("centro_custo").GetString());
        Assert.Equal("centro_custo", politica.GetProperty("origem").GetString());

        // e-006 (GBP) fica fora dos totais e não tem valor solicitado.
        Assert.Equal(JsonValueKind.Null, Item(json, "e-006").GetProperty("valor_solicitado").ValueKind);

        // Justificativas montadas à mão a partir dos modelos da seção 4.3.
        Assert.Equal("Limite diário de representação é R$ 300,00; excedente de R$ 40,00 cortado.",
            Item(json, "e-001").GetProperty("justificativa").GetString());
        Assert.Equal("Limite diário de alimentação é R$ 90,00; excedente de R$ 40,46 cortado.",
            Item(json, "e-002").GetProperty("justificativa").GetString());
        Assert.Equal("Despesa de R$ 220,00 excede R$ 100,00 e exige nota fiscal, que não foi informada.",
            Item(json, "e-005").GetProperty("justificativa").GetString());
        Assert.Equal("Sem taxa de câmbio para GBP em 21/07/2026 ou em data anterior; despesa recusada.",
            Item(json, "e-006").GetProperty("justificativa").GetString());
        Assert.Equal("Limite de hospedagem é R$ 1.200,00 (3 diárias × R$ 400,00); valor dentro do limite.",
            Item(json, "e-007").GetProperty("justificativa").GetString());
        Assert.Equal("Limite diário de alimentação é R$ 135,00 (ampliado em 50% por viagem); valor dentro do limite.",
            Item(json, "e-008").GetProperty("justificativa").GetString());
        Assert.Equal("Categoria 'coworking' não é coberta pela política de reembolso.",
            Item(json, "e-009").GetProperty("justificativa").GetString());
    }

    [Fact]
    public void Envelope_Dani_ConformeTabela94()
    {
        using var json = Processar(Repo("Envelope-02", "despesas-envelope-cc-desconhecido.json"), PoliticaV4);

        ConferirTabela(json, Tabela94);
        ConferirTotais(json, 623.76m, 373.76m, 250.00m);

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("CC-SUPORTE-N2", politica.GetProperty("centro_custo").GetString());
        Assert.Equal("padrao", politica.GetProperty("origem").GetString());
        Assert.All(politica.GetProperty("limites").EnumerateArray(),
            l => Assert.Equal("padrao", l.GetProperty("origem").GetString()));

        Assert.Equal("Categoria 'representacao' não é coberta pela política de reembolso.",
            Item(json, "f-003").GetProperty("justificativa").GetString());
    }

    [Fact]
    public void Envelope_DuasExecucoes_MesmaSaida()
    {
        foreach (var entrada in new[] { "despesas-envelope.json", "despesas-envelope-cc-desconhecido.json" })
        {
            var caminho = Repo("Envelope-02", entrada);
            var (c1, e1, s1) = Rodar(caminho, PoliticaV4, Cambio);
            var (c2, e2, s2) = Rodar(caminho, PoliticaV4, Cambio);

            Assert.True(c1 == 0 && c2 == 0, $"{e1}{e2}");
            Assert.Equal(File.ReadAllBytes(s1), File.ReadAllBytes(s2));
        }
    }

    // ---------- seção 7: casos novos (moeda e câmbio, RN-014) ----------

    [Fact]
    public void RN014_TaxaDoProprioDia_130e46()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-14", "alimentacao", "Almoco", "X", "22.00", true, "\"EUR\"")]));

        var item = Item(json, "a-1");
        Assert.Equal(130.46m, Decimal(item, "valor_solicitado"));
        Assert.Equal("2026-07-14", item.GetProperty("data_taxa").GetString());
        Assert.Equal(5.93m, Decimal(item, "taxa_cambio"));
    }

    [Fact]
    public void RN014_DiaSemCotacao_UsaUltimaAnterior()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-18", "alimentacao", "Jantar", "X", "30.00", true, "\"EUR\"")]));

        var item = Item(json, "a-1");
        Assert.Equal(178.80m, Decimal(item, "valor_solicitado"));
        Assert.Equal("2026-07-17", item.GetProperty("data_taxa").GetString());
    }

    [Fact]
    public void RN014_MoedaForaDaTabela_MoedaSemTaxa_ForaDosTotais()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-21", "alimentacao", "Almoco", "X", "55.00", true, "\"GBP\"")]));

        var item = Item(json, "a-1");
        Assert.Equal("recusado", item.GetProperty("status").GetString());
        Assert.Equal("MOEDA_SEM_TAXA", item.GetProperty("motivo").GetString());
        Assert.Equal(JsonValueKind.Null, item.GetProperty("valor_solicitado").ValueKind);
        ConferirTotais(json, 0.00m, 0.00m, 0.00m);
    }

    [Fact]
    public void RN014_DataAntesDaPrimeiraCotacao_MoedaSemTaxa()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-10", "alimentacao", "Almoco", "X", "10.00", true, "\"USD\"")]));

        var item = Item(json, "a-1");
        Assert.Equal("recusado", item.GetProperty("status").GetString());
        Assert.Equal("MOEDA_SEM_TAXA", item.GetProperty("motivo").GetString());
    }

    [Fact]
    public void RN012_MoedaAusenteNulaOuMinuscula_BrlBrlEur()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
        [
            Despesa("m-1", "2026-07-14", "alimentacao", "A", "F1", "10.00", true),
            Despesa("m-2", "2026-07-14", "alimentacao", "B", "F2", "11.00", true, "null"),
            Despesa("m-3", "2026-07-14", "alimentacao", "C", "F3", "12.00", true, "\"eur\""),
        ]));

        Assert.Equal("BRL", Item(json, "m-1").GetProperty("moeda").GetString());
        Assert.Equal("BRL", Item(json, "m-2").GetProperty("moeda").GetString());
        Assert.Equal("EUR", Item(json, "m-3").GetProperty("moeda").GetString());
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"EURO\"")]
    public void RN012_MoedaInvalida_SolicitacaoRejeitadaSemResultado(string moedaJson)
    {
        var entrada = Escrever(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-14", "alimentacao", "Almoco", "X", "10.00", true, moedaJson)]));

        var (codigo, erro, saida) = Rodar(entrada, PoliticaV4, Cambio);

        Assert.Equal(1, codigo);
        Assert.NotEqual(string.Empty, erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void RN014_ConversaoCruzaPisoDaNota_SemNotaFiscal()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-20", "transporte_urbano", "Corridas", "X", "40.00", false, "\"USD\"")]));

        var item = Item(json, "a-1");
        Assert.Equal(220.00m, Decimal(item, "valor_solicitado"));
        Assert.Equal("recusado", item.GetProperty("status").GetString());
        Assert.Equal("SEM_NOTA_FISCAL", item.GetProperty("motivo").GetString());
    }

    [Fact]
    public void RN014_ArredondamentoDaConversao_0e06()
    {
        // 0,01 USD a 5,50 (cotação de 20/07 do cambio.json) = 0,055 → R$ 0,06.
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("a-1", "2026-07-20", "alimentacao", "Bala", "X", "0.01", false, "\"USD\"")]));

        Assert.Equal(0.06m, Decimal(Item(json, "a-1"), "valor_solicitado"));
    }

    [Fact]
    public void RN006_MesmoValorMoedasDiferentes_NaoSaoDuplicatas()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
        [
            Despesa("p-1", "2026-07-14", "alimentacao", "Almoco", "Mesmo Fornecedor", "10.00", true, "\"EUR\""),
            Despesa("p-2", "2026-07-14", "alimentacao", "Almoco", "Mesmo Fornecedor", "10.00", true, "\"USD\""),
        ]));

        Assert.Equal(59.30m, Decimal(Item(json, "p-1"), "valor_solicitado"));
        Assert.Equal(54.40m, Decimal(Item(json, "p-2"), "valor_solicitado"));
        Assert.All(Itens(json), i => Assert.NotEqual("DUPLICATA", i.GetProperty("motivo").GetString()));
    }

    // ---------- seção 7: casos novos (política por centro de custo, RN-013) ----------

    [Fact]
    public void RN013_CentroDeCustoSemEntrada_PoliticaPadrao()
    {
        using var json = ProcessarJson(Solicitacao("CC-SUPORTE-N2",
            [Despesa("a-1", "2026-07-14", "alimentacao", "Almoco", "X", "70.00", true)]));

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("padrao", politica.GetProperty("origem").GetString());
        Assert.Equal(60.00m, Decimal(Item(json, "a-1"), "limite_aplicado"));
    }

    [Fact]
    public void RN013_CentroDeCustoEmMinusculas_UsaPoliticaDoCentro_SaidaPreservaEscrita()
    {
        using var json = ProcessarJson(Solicitacao("cc-comercial",
            [Despesa("a-1", "2026-07-14", "alimentacao", "Almoco", "X", "70.00", true)]));

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("cc-comercial", politica.GetProperty("centro_custo").GetString());
        Assert.Equal("centro_custo", politica.GetProperty("origem").GetString());
        Assert.Equal(90.00m, Decimal(Item(json, "a-1"), "limite_aplicado"));
    }

    [Fact]
    public void RN013_CategoriaOmitidaNoCentroDeCusto_LimiteDoPadrao()
    {
        // CC-ADM não tem hospedagem; vale o padrão (R$ 250,00 por diária) com origem "padrao".
        using var json = ProcessarJson(Solicitacao("CC-ADM",
            [Despesa("h-1", "2026-07-14", "hospedagem", "Hotel - 1 diaria", "X", "300.00", true)]));

        var item = Item(json, "h-1");
        Assert.Equal("parcial", item.GetProperty("status").GetString());
        Assert.Equal(250.00m, Decimal(item, "limite_aplicado"));

        var politica = json.RootElement.GetProperty("politica");
        Assert.Equal("centro_custo", politica.GetProperty("origem").GetString());
        var hospedagem = politica.GetProperty("limites").EnumerateArray()
            .Single(l => l.GetProperty("categoria").GetString() == "hospedagem");
        Assert.Equal("padrao", hospedagem.GetProperty("origem").GetString());
        Assert.Equal(250.00m, Decimal(hospedagem, "limite"));
        var alimentacao = politica.GetProperty("limites").EnumerateArray()
            .Single(l => l.GetProperty("categoria").GetString() == "alimentacao");
        Assert.Equal("centro_custo", alimentacao.GetProperty("origem").GetString());
    }

    [Fact]
    public void RN005_CategoriaNovaForaDoCentroDeCusto_NaoReembolsavel()
    {
        using var json = ProcessarJson(Solicitacao("CC-SUPORTE-N2",
            [Despesa("r-1", "2026-07-14", "representacao", "Jantar", "X", "50.00", true)]));

        var item = Item(json, "r-1");
        Assert.Equal("recusado", item.GetProperty("status").GetString());
        Assert.Equal("CATEGORIA_NAO_REEMBOLSAVEL", item.GetProperty("motivo").GetString());
    }

    [Fact]
    public void RN005_LimiteZero_RecusadoMasComprovaViagem()
    {
        using var json = ProcessarJson(Solicitacao("CC-ENG-PLATAFORMA",
        [
            Despesa("h-1", "2026-07-14", "hospedagem", "Hotel - 1 diaria", "X", "200.00", true),
            Despesa("a-1", "2026-07-14", "alimentacao", "Almoco", "Y", "100.00", true),
        ]));

        var hotel = Item(json, "h-1");
        Assert.Equal("recusado", hotel.GetProperty("status").GetString());
        Assert.Equal("CATEGORIA_NAO_REEMBOLSAVEL", hotel.GetProperty("motivo").GetString());
        Assert.True(hotel.GetProperty("em_viagem").GetBoolean());
        Assert.True(Item(json, "a-1").GetProperty("em_viagem").GetBoolean());
    }

    [Fact]
    public void RN010_RepresentacaoAmpliadaEmViagem_LimiteDe450()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
        [
            Despesa("h-1", "2026-07-10", "hospedagem", "Hotel - 1 diaria", "H", "300.00", true),
            Despesa("r-1", "2026-07-10", "representacao", "Jantar", "R", "340.00", true),
        ]));

        var item = Item(json, "r-1");
        Assert.Equal("aprovado", item.GetProperty("status").GetString());
        Assert.Equal(340.00m, Decimal(item, "valor_reembolsavel"));
        Assert.Equal(450.00m, Decimal(item, "limite_aplicado"));
    }

    // ---------- seção 7: casos novos (vigência, RN-015) ----------

    private static string PoliticaVigencia() => File.ReadAllText(PoliticaV4);

    [Fact]
    public void RN015_DespesaAnteriorAVigencia_LancamentoForaDaPoliticaVigente()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("v-1", "2026-06-30", "alimentacao", "Almoco", "X", "50.00", true)], inicio: "2026-06-01"));

        var item = Item(json, "v-1");
        Assert.Equal("recusado", item.GetProperty("status").GetString());
        Assert.Equal("LANCAMENTO_FORA_DA_POLITICA_VIGENTE", item.GetProperty("motivo").GetString());
        Assert.Equal("Data 30/06/2026 anterior à vigência da política (01/07/2026); despesa recusada.",
            item.GetProperty("justificativa").GetString());
    }

    [Fact]
    public void RN015_DespesaNaDataDeVigencia_ProcessadaNormalmente()
    {
        using var json = ProcessarJson(Solicitacao("CC-COMERCIAL",
            [Despesa("v-1", "2026-07-01", "alimentacao", "Almoco", "X", "50.00", true)], inicio: "2026-06-01"));

        var item = Item(json, "v-1");
        Assert.Equal("aprovado", item.GetProperty("status").GetString());
        Assert.Equal("DENTRO_DO_LIMITE", item.GetProperty("motivo").GetString());
    }

    // ---------- seção 7: casos novos (política e câmbio obrigatórios, RN-012) ----------

    [Fact]
    public void RN012_PoliticaNaoInformada_Codigo2SemResultado()
    {
        var (codigo, erro, saida) = Rodar(Repo("exemplos", "despesas-exemplo.json"), null, Cambio);

        Assert.Equal(2, codigo);
        Assert.Contains("POLITICA_NAO_INFORMADA", erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void RN012_CambioNaoInformado_Codigo2SemResultado()
    {
        var (codigo, erro, saida) = Rodar(Repo("exemplos", "despesas-exemplo.json"), PoliticaPadrao, null);

        Assert.Equal(2, codigo);
        Assert.Contains("CAMBIO_NAO_INFORMADO", erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void RN012_PoliticaInvalidaLimiteNegativo_Codigo1SemResultado()
    {
        var invalida = Escrever(PoliticaVigencia().Replace("\"limite\": 60.00", "\"limite\": -60.00", StringComparison.Ordinal));
        Assert.NotEqual(PoliticaVigencia(), File.ReadAllText(invalida));

        var (codigo, erro, saida) = Rodar(Repo("exemplos", "despesas-exemplo.json"), invalida, Cambio);

        Assert.Equal(1, codigo);
        Assert.NotEqual(string.Empty, erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void Formato_UsaCulturaInvariante_NaoDependeDaCulturaDoSistema()
    {
        var atual = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            using var json = Processar(Repo("Envelope-02", "despesas-envelope.json"), PoliticaV4);
            ConferirTotais(json, 2457.52m, 1948.26m, 509.26m);
        }
        finally
        {
            CultureInfo.CurrentCulture = atual;
        }
    }
}
