using System.Text.Json;
using Reembolso.Cli;

namespace Reembolso.Tests;

public sealed class ComandoCalcularTests : IDisposable
{
    private const string EntradaMinima = """
        {
          "colaborador": { "id": "c-1", "nome": "Ana", "centro_custo": "CC-1" },
          "periodo": { "competencia": "2026-07", "inicio": "2026-07-01", "fim": "2026-07-31" },
          "despesas": [
            {
              "id": "d-001", "data": "2026-07-03", "categoria": "alimentacao",
              "descricao": "Almoço", "fornecedor": "Cantina", "valor": 72.50, "tem_nota_fiscal": true
            }
          ]
        }
        """;

    private const string EntradaSemValor = """
        {
          "colaborador": { "id": "c-1", "nome": "Ana", "centro_custo": "CC-1" },
          "periodo": { "competencia": "2026-07", "inicio": "2026-07-01", "fim": "2026-07-31" },
          "despesas": [
            {
              "id": "d-001", "data": "2026-07-03", "categoria": "alimentacao",
              "descricao": "Almoço", "fornecedor": "Cantina", "tem_nota_fiscal": true
            }
          ]
        }
        """;

    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "reembolso-cli-" + Guid.NewGuid().ToString("N"));

    public ComandoCalcularTests() => Directory.CreateDirectory(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private string Caminho(string nome) => Path.Combine(_pasta, nome);

    private string Entrada(string conteudo, string nome = "entrada.json")
    {
        var caminho = Caminho(nome);
        File.WriteAllText(caminho, conteudo);
        return caminho;
    }

    private static (int Codigo, string Saida, string Erro) Rodar(params string[] args)
    {
        using var saida = new StringWriter();
        using var erro = new StringWriter();
        var codigo = ComandoCalcular.Executar(args, saida, erro);
        return (codigo, saida.ToString(), erro.ToString());
    }

    private string[] ArquivosTemporarios() => Directory.GetFiles(_pasta, "*.tmp");

    private static string RaizDoRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Reembolso.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Reembolso.sln não encontrado.");
    }

    [Fact]
    public void Cli_EntradaValida_GravaECodigo0()
    {
        var saida = Caminho("saida.json");

        var (codigo, _, erro) = Rodar("calcular", "--input", Entrada(EntradaMinima), "--output", saida);

        Assert.Equal(0, codigo);
        Assert.Equal(string.Empty, erro);
        Assert.True(File.Exists(saida));
        using var json = JsonDocument.Parse(File.ReadAllText(saida));
        Assert.True(json.RootElement.TryGetProperty("resumo", out _));
        Assert.Equal(1, json.RootElement.GetProperty("itens").GetArrayLength());
        Assert.Empty(ArquivosTemporarios());
    }

    [Fact]
    public void Cli_ExemploDaSpec_TotalReembolsavel81543()
    {
        var saida = Caminho("saida.json");
        var exemplo = Path.Combine(RaizDoRepositorio(), "exemplos", "despesas-exemplo.json");

        var (codigo, _, _) = Rodar("calcular", "--input", exemplo, "--output", saida);

        Assert.Equal(0, codigo);
        using var json = JsonDocument.Parse(File.ReadAllText(saida));
        Assert.Equal(815.43m, json.RootElement.GetProperty("resumo").GetProperty("total_reembolsavel").GetDecimal());
    }

    [Fact]
    public void Cli_SaidaEmUtf8SemBom()
    {
        var saida = Caminho("saida.json");

        Rodar("calcular", "--input", Entrada(EntradaMinima), "--output", saida);

        var bytes = File.ReadAllBytes(saida);
        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
    }

    [Fact]
    public void Cli_OrdemInvertidaDosParametros_Funciona()
    {
        var saida = Caminho("saida.json");

        var (codigo, _, _) = Rodar("calcular", "--output", saida, "--input", Entrada(EntradaMinima));

        Assert.Equal(0, codigo);
        Assert.True(File.Exists(saida));
    }

    [Fact]
    public void Cli_MesmaEntradaDuasVezes_BytesIdenticos()
    {
        var entrada = Entrada(EntradaMinima);
        var primeira = Caminho("a.json");
        var segunda = Caminho("b.json");

        Rodar("calcular", "--input", entrada, "--output", primeira);
        Rodar("calcular", "--input", entrada, "--output", segunda);

        Assert.Equal(File.ReadAllBytes(primeira), File.ReadAllBytes(segunda));
    }

    [Fact]
    public void Cli_SaidaPreExistenteEntradaValida_Substitui()
    {
        var saida = Caminho("saida.json");
        File.WriteAllText(saida, "antigo");

        var (codigo, _, _) = Rodar("calcular", "--input", Entrada(EntradaMinima), "--output", saida);

        Assert.Equal(0, codigo);
        Assert.NotEqual("antigo", File.ReadAllText(saida));
        Assert.Empty(ArquivosTemporarios());
    }

    [Fact]
    public void RN012_EntradaInvalida_NaoGravaECodigo1()
    {
        var saida = Caminho("saida.json");

        var (codigo, _, erro) = Rodar("calcular", "--input", Entrada(EntradaSemValor), "--output", saida);

        Assert.Equal(1, codigo);
        Assert.Contains("valor", erro);
        Assert.False(File.Exists(saida));
        Assert.Empty(ArquivosTemporarios());
    }

    [Fact]
    public void RN012_EntradaInvalidaComSaidaPreExistente_MantemConteudoAntigo()
    {
        var saida = Caminho("saida.json");
        File.WriteAllText(saida, "conteudo antigo");

        var (codigo, _, _) = Rodar("calcular", "--input", Entrada(EntradaSemValor), "--output", saida);

        Assert.Equal(1, codigo);
        Assert.Equal("conteudo antigo", File.ReadAllText(saida));
    }

    [Fact]
    public void RN012_JsonMalformado_Codigo1SemGravar()
    {
        var saida = Caminho("saida.json");

        var (codigo, _, erro) = Rodar("calcular", "--input", Entrada("{ isso não é json"), "--output", saida);

        Assert.Equal(1, codigo);
        Assert.NotEqual(string.Empty, erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void Cli_ArquivoDeEntradaInexistente_Codigo1()
    {
        var saida = Caminho("saida.json");

        var (codigo, _, erro) = Rodar("calcular", "--input", Caminho("nao-existe.json"), "--output", saida);

        Assert.Equal(1, codigo);
        Assert.Contains("nao-existe.json", erro);
        Assert.False(File.Exists(saida));
    }

    [Fact]
    public void Cli_FalhaNaGravacao_Codigo1SemTemporarioSobrando()
    {
        // O destino é uma pasta existente: a substituição falha depois de o temporário ser gravado.
        var destino = Caminho("pasta-destino");
        Directory.CreateDirectory(destino);

        var (codigo, _, erro) = Rodar("calcular", "--input", Entrada(EntradaMinima), "--output", destino);

        Assert.Equal(1, codigo);
        Assert.NotEqual(string.Empty, erro);
        Assert.Empty(ArquivosTemporarios());
        Assert.Empty(Directory.GetFileSystemEntries(destino));
    }

    [Fact]
    public void Cli_PastaDeSaidaInexistente_Codigo1()
    {
        var saida = Path.Combine(_pasta, "nao-existe", "saida.json");

        var (codigo, _, erro) = Rodar("calcular", "--input", Entrada(EntradaMinima), "--output", saida);

        Assert.Equal(1, codigo);
        Assert.NotEqual(string.Empty, erro);
        Assert.Empty(ArquivosTemporarios());
    }

    [Fact]
    public void Cli_UsoIncorreto_Codigo2()
    {
        var entrada = Entrada(EntradaMinima);
        var saida = Caminho("saida.json");

        string[][] usosIncorretos =
        [
            [],
            ["--input", entrada, "--output", saida],
            ["outro", "--input", entrada, "--output", saida],
            ["calcular", "--input", entrada],
            ["calcular", "--output", saida],
            ["calcular", "--input", entrada, "--output"],
            ["calcular", "--input", "--output", saida],
            ["calcular", "--input", entrada, "--output", saida, "--extra", "x"],
            ["calcular", "--input", entrada, "--input", entrada, "--output", saida],
        ];

        foreach (var args in usosIncorretos)
        {
            var (codigo, _, erro) = Rodar(args);

            Assert.True(codigo == 2, $"args [{string.Join(' ', args)}] devolveu {codigo}");
            Assert.Contains("Uso:", erro);
            Assert.False(File.Exists(saida), $"args [{string.Join(' ', args)}] criou o arquivo");
            Assert.Empty(ArquivosTemporarios());
        }
    }
}
