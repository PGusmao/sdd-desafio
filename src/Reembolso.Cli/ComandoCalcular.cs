using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Cli;

/// <summary>
/// Comando <c>calcular --input --output --politica --cambio</c> (spec seção 4, RN-012, DT-005, DT-010).
/// Códigos de saída: 0 sucesso; 1 entrada inválida/ilegível ou falha ao gravar; 2 uso incorreto.
/// </summary>
public static class ComandoCalcular
{
    public const int Sucesso = 0;
    public const int EntradaInvalida = 1;
    public const int UsoIncorreto = 2;

    private const string Uso = "Uso: calcular --input <arquivo> --output <arquivo> --politica <arquivo> --cambio <arquivo>";

    public static int Executar(string[] args, TextWriter saida, TextWriter erro)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(saida);
        ArgumentNullException.ThrowIfNull(erro);

        if (!TentarLerArgumentos(args, out var argumentos, out var problema))
        {
            erro.WriteLine($"Erro de uso: {problema}");
            erro.WriteLine(Uso);
            return UsoIncorreto;
        }

        try
        {
            return Processar(argumentos, saida, erro);
        }
#pragma warning disable CA1031 // Nenhuma exceção pode escapar como pilha (RN-012, DT-018).
        catch (Exception e)
#pragma warning restore CA1031
        {
            erro.WriteLine($"Falha inesperada: {e.Message}");
            return EntradaInvalida;
        }
    }

    private static int Processar(Argumentos argumentos, TextWriter saida, TextWriter erro)
    {
        if (SaidaIgualAEntrada(argumentos, out var igual))
        {
            erro.WriteLine($"Erro de uso: SAIDA_IGUAL_A_ENTRADA: '--output' aponta para o mesmo arquivo de '{igual}'.");
            erro.WriteLine(Uso);
            return UsoIncorreto;
        }

        // Um try por leitor: o rótulo diz de qual arquivo veio o erro (spec seção 4, DT-022).
        Politica politica;
        try
        {
            politica = LeitorPolitica.LerArquivo(argumentos.Politica);
        }
        catch (SolicitacaoInvalidaException e)
        {
            erro.WriteLine($"Política inválida: {e.Message}");
            return EntradaInvalida;
        }

        TabelaCambio cambio;
        try
        {
            cambio = LeitorCambio.LerArquivo(argumentos.Cambio);
        }
        catch (SolicitacaoInvalidaException e)
        {
            erro.WriteLine($"Câmbio inválido: {e.Message}");
            return EntradaInvalida;
        }

        Resultado resultado;
        try
        {
            var solicitacao = LeitorSolicitacao.LerArquivo(argumentos.Entrada);
            resultado = new Motor(politica, cambio).Calcular(solicitacao);
        }
        catch (SolicitacaoInvalidaException e)
        {
            erro.WriteLine($"Solicitação inválida: {e.Message}");
            return EntradaInvalida;
        }

        var destino = argumentos.Destino;
        if (!TentarGravar(resultado, destino, out var falha))
        {
            erro.WriteLine($"Não foi possível gravar o resultado em '{destino}': {falha}");
            return EntradaInvalida;
        }

        saida.WriteLine($"Resultado gravado em '{destino}'.");
        return Sucesso;
    }

    // Caminhos completos e normalizados; sem diferenciar maiúsculas só no Windows; links não são resolvidos (spec 4, DT-022).
    private static bool SaidaIgualAEntrada(Argumentos argumentos, out string igual)
    {
        var comparacao = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var destino = Path.GetFullPath(argumentos.Destino);
        foreach (var (opcao, caminho) in new[] { ("--input", argumentos.Entrada), ("--politica", argumentos.Politica), ("--cambio", argumentos.Cambio) })
        {
            if (string.Equals(destino, Path.GetFullPath(caminho), comparacao))
            {
                igual = opcao;
                return true;
            }
        }

        igual = string.Empty;
        return false;
    }

    private static bool TentarLerArgumentos(string[] args, out Argumentos argumentos, out string problema)
    {
        argumentos = default;
        var valores = new Dictionary<string, string>(StringComparer.Ordinal);

        if (args.Length == 0)
        {
            problema = "informe o subcomando 'calcular'.";
            return false;
        }

        if (args[0] != "calcular")
        {
            problema = $"subcomando desconhecido '{args[0]}'.";
            return false;
        }

        for (var i = 1; i < args.Length; i += 2)
        {
            var opcao = args[i];
            if (opcao is not ("--input" or "--output" or "--politica" or "--cambio"))
            {
                problema = $"opção desconhecida '{opcao}'.";
                return false;
            }

            if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                problema = $"a opção '{opcao}' exige um valor.";
                return false;
            }

            if (!valores.TryAdd(opcao, args[i + 1]))
            {
                problema = $"a opção '{opcao}' foi repetida.";
                return false;
            }
        }

        foreach (var obrigatoria in new[] { "--input", "--output" })
        {
            if (!valores.ContainsKey(obrigatoria))
            {
                problema = $"falta a opção '{obrigatoria}'.";
                return false;
            }
        }

        if (!valores.ContainsKey("--politica"))
        {
            problema = "POLITICA_NAO_INFORMADA: falta a opção '--politica'.";
            return false;
        }

        if (!valores.ContainsKey("--cambio"))
        {
            problema = "CAMBIO_NAO_INFORMADO: falta a opção '--cambio'.";
            return false;
        }

        argumentos = new Argumentos(valores["--input"], valores["--output"], valores["--politica"], valores["--cambio"]);
        problema = string.Empty;
        return true;
    }

    private readonly record struct Argumentos(string Entrada, string Destino, string Politica, string Cambio);

    // Gravação segura (DT-005): temporário na mesma pasta do destino, substituição só depois de gravar completo.
    private static bool TentarGravar(Resultado resultado, string destino, out string falha)
    {
        string? temporario = null;
        try
        {
            var pasta = Path.GetDirectoryName(Path.GetFullPath(destino))!;
            temporario = Path.Combine(pasta, $".{Path.GetFileName(destino)}.{Guid.NewGuid():N}.tmp");

            using (var arquivo = new FileStream(temporario, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                EscritorResultado.Escrever(resultado, arquivo);
                arquivo.Flush(true);
            }

            File.Move(temporario, destino, overwrite: true);
            temporario = null;
            falha = string.Empty;
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            falha = e.Message;
            return false;
        }
        finally
        {
            if (temporario is not null)
            {
                try
                {
                    File.Delete(temporario);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    // Melhor esforço: o erro original já será reportado.
                }
            }
        }
    }
}
