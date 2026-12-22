using Reembolso.Cli;

namespace Reembolso.Tests;

/// <summary>T-041 (AMB-037, AMB-044, D-013): rótulos de erro, SAIDA_IGUAL_A_ENTRADA, --opcao=valor e ordem das opções.</summary>
public sealed class ComandoCalcularErrosTests : IDisposable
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

    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "reembolso-cli-erros-" + Guid.NewGuid().ToString("N"));

    public ComandoCalcularErrosTests() => Directory.CreateDirectory(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private static string Raiz()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Reembolso.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Reembolso.sln não encontrado.");
    }

    private static string PoliticaPadrao => Path.Combine(Raiz(), "exemplos", "politica-padrao.json");

    private static string CambioPadrao => Path.Combine(Raiz(), "Envelope-02", "cambio.json");

    private string Escrever(string nome, string conteudo)
    {
        var caminho = Path.Combine(_pasta, nome);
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

    public static TheoryData<string> Alvos => new() { "--input", "--politica", "--cambio" };

    private (string In, string Pol, string Cam) Arquivos()
    {
        var entrada = Escrever("entrada.json", EntradaMinima);
        var politica = Escrever("politica.json", File.ReadAllText(PoliticaPadrao));
        var cambio = Escrever("cambio.json", File.ReadAllText(CambioPadrao));
        return (entrada, politica, cambio);
    }

    private static string Escolher(string alvo, (string In, string Pol, string Cam) a) =>
        alvo switch { "--input" => a.In, "--politica" => a.Pol, _ => a.Cam };

    private static (int Codigo, string Saida, string Erro) RodarCom((string In, string Pol, string Cam) a, string output) =>
        Rodar("calcular", "--input", a.In, "--output", output, "--politica", a.Pol, "--cambio", a.Cam);

    [Theory]
    [MemberData(nameof(Alvos))]
    public void Cli_SaidaIgualAEntrada_Codigo2_SaidaIgualAEntrada(string alvo)
    {
        var a = Arquivos();
        var igual = Escolher(alvo, a);
        var variantes = new List<string> { igual, Path.Combine(Path.GetDirectoryName(igual)!, ".", Path.GetFileName(igual)) };
        var antes = Directory.GetCurrentDirectory();
        variantes.Add(Path.GetRelativePath(antes, igual));
        if (OperatingSystem.IsWindows())
        {
            variantes.Add(igual.ToUpperInvariant());
        }

        foreach (var output in variantes)
        {
            var (codigo, _, erro) = RodarCom(a, output);

            Assert.Equal(2, codigo);
            Assert.Contains("SAIDA_IGUAL_A_ENTRADA", erro, StringComparison.Ordinal);
        }
    }

    [Theory]
    [MemberData(nameof(Alvos))]
    public void Cli_SaidaIgualAEntrada_NaoLeNemGrava(string alvo)
    {
        var a = Arquivos();
        var igual = Escolher(alvo, a);
        var antes = File.ReadAllBytes(igual);

        var (codigo, saida, _) = RodarCom(a, igual);

        Assert.Equal(2, codigo);
        Assert.Equal(string.Empty, saida);
        Assert.Equal(antes, File.ReadAllBytes(igual));
        Assert.Empty(Directory.GetFiles(_pasta, "*.tmp"));
    }

    [Fact]
    public void Cli_SaidaIgualAEntrada_ArquivoDeEntradaInexistente_AindaCodigo2()
    {
        var (codigo, _, erro) = Rodar("calcular", "--input", Path.Combine(_pasta, "nao.json"), "--output", Path.Combine(_pasta, "nao.json"),
            "--politica", PoliticaPadrao, "--cambio", CambioPadrao);

        Assert.Equal(2, codigo);
        Assert.Contains("SAIDA_IGUAL_A_ENTRADA", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_PoliticaInexistente_RotuloPoliticaInvalida()
    {
        var a = Arquivos();

        var (codigo, _, erro) = Rodar("calcular", "--input", a.In, "--output", Path.Combine(_pasta, "s.json"),
            "--politica", Path.Combine(_pasta, "nao-existe.json"), "--cambio", a.Cam);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Política inválida:", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_PoliticaInvalida_RotuloPoliticaInvalida()
    {
        var a = Arquivos();
        var ruim = Escrever("ruim.json", "{ nao é json");

        var (codigo, _, erro) = Rodar("calcular", "--input", a.In, "--output", Path.Combine(_pasta, "s.json"), "--politica", ruim, "--cambio", a.Cam);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Política inválida:", erro, StringComparison.Ordinal);
        Assert.False(File.Exists(Path.Combine(_pasta, "s.json")));
    }

    [Fact]
    public void Cli_CambioInvalido_RotuloCambioInvalido()
    {
        var a = Arquivos();
        var ruim = Escrever("ruim.json", "[]");

        var (codigo, _, erro) = Rodar("calcular", "--input", a.In, "--output", Path.Combine(_pasta, "s.json"), "--politica", a.Pol, "--cambio", ruim);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Câmbio inválido:", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_CambioInexistente_RotuloCambioInvalido()
    {
        var a = Arquivos();

        var (codigo, _, erro) = Rodar("calcular", "--input", a.In, "--output", Path.Combine(_pasta, "s.json"),
            "--politica", a.Pol, "--cambio", Path.Combine(_pasta, "nao-existe.json"));

        Assert.Equal(1, codigo);
        Assert.StartsWith("Câmbio inválido:", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_SolicitacaoInvalida_RotuloSolicitacaoInvalida()
    {
        var a = Arquivos();
        var ruim = Escrever("ruim.json", "{}");

        var (codigo, _, erro) = Rodar("calcular", "--input", ruim, "--output", Path.Combine(_pasta, "s.json"), "--politica", a.Pol, "--cambio", a.Cam);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Solicitação inválida:", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_SolicitacaoInexistente_RotuloSolicitacaoInvalida()
    {
        var a = Arquivos();

        var (codigo, _, erro) = Rodar("calcular", "--input", Path.Combine(_pasta, "nao-existe.json"), "--output", Path.Combine(_pasta, "s.json"),
            "--politica", a.Pol, "--cambio", a.Cam);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Solicitação inválida:", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_PoliticaECambioInvalidos_InformaSoAPolitica()
    {
        var a = Arquivos();
        var ruim = Escrever("ruim.json", "{ x");

        var (codigo, _, erro) = Rodar("calcular", "--input", ruim, "--output", Path.Combine(_pasta, "s.json"), "--politica", ruim + "x", "--cambio", ruim);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Política inválida:", erro, StringComparison.Ordinal);
        Assert.DoesNotContain("Câmbio", erro, StringComparison.Ordinal);
        _ = a;
    }

    [Theory]
    [InlineData("--input=x")]
    [InlineData("--output=x")]
    [InlineData("--politica=x")]
    [InlineData("--cambio=x")]
    public void Cli_OpcaoComIgual_Codigo2_UsoIncorreto(string opcao)
    {
        var a = Arquivos();

        var (codigo, _, erro) = Rodar("calcular", opcao, "--input", a.In, "--output", Path.Combine(_pasta, "s.json"), "--politica", a.Pol, "--cambio", a.Cam);

        Assert.Equal(2, codigo);
        Assert.Contains("opção desconhecida", erro, StringComparison.Ordinal);
        Assert.False(File.Exists(Path.Combine(_pasta, "s.json")));
    }

    [Fact]
    public void Cli_OpcaoComIgual_NoLugarDaOpcao_Codigo2()
    {
        var (codigo, _, erro) = Rodar("calcular", "--input=x", "--output", "s.json", "--politica", "p.json", "--cambio", "c.json");

        Assert.Equal(2, codigo);
        Assert.Contains("--input=x", erro, StringComparison.Ordinal);
    }

    [Fact]
    public void Cli_OpcoesAusentes_InformaAPrimeiraDaOrdem()
    {
        var (c1, _, e1) = Rodar("calcular", "--input", "a.json", "--cambio", "c.json");
        var (c2, _, e2) = Rodar("calcular", "--input", "a.json", "--output", "s.json");
        var (c3, _, e3) = Rodar("calcular", "--output", "s.json", "--politica", "p.json");

        Assert.Equal(2, c1);
        Assert.Contains("'--output'", e1, StringComparison.Ordinal);
        Assert.DoesNotContain("'--politica'", e1, StringComparison.Ordinal);
        Assert.Equal(2, c2);
        Assert.Contains("POLITICA_NAO_INFORMADA", e2, StringComparison.Ordinal);
        Assert.DoesNotContain("CAMBIO_NAO_INFORMADO", e2, StringComparison.Ordinal);
        Assert.Equal(2, c3);
        Assert.Contains("'--input'", e3, StringComparison.Ordinal);
        Assert.DoesNotContain("CAMBIO_NAO_INFORMADO", e3, StringComparison.Ordinal);
    }
}
