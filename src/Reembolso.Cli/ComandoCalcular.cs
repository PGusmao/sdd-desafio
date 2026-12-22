using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Cli;

/// <summary>
/// Comando <c>calcular --input &lt;arquivo&gt; --output &lt;arquivo&gt;</c> (spec seção 4, RN-012, DT-005).
/// Códigos de saída: 0 sucesso; 1 entrada inválida/ilegível ou falha ao gravar; 2 uso incorreto.
/// </summary>
public static class ComandoCalcular
{
    public const int Sucesso = 0;
    public const int EntradaInvalida = 1;
    public const int UsoIncorreto = 2;

    private const string Uso = "Uso: calcular --input <arquivo> --output <arquivo>";

    public static int Executar(string[] args, TextWriter saida, TextWriter erro)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(saida);
        ArgumentNullException.ThrowIfNull(erro);

        if (!TentarLerArgumentos(args, out var entrada, out var destino, out var problema))
        {
            erro.WriteLine($"Erro de uso: {problema}");
            erro.WriteLine(Uso);
            return UsoIncorreto;
        }

        Resultado resultado;
        try
        {
            var solicitacao = LeitorSolicitacao.LerArquivo(entrada);
            resultado = new Motor(PoliticaProvisoria.V3(solicitacao.Colaborador.CentroCusto)).Calcular(solicitacao);
        }
        catch (SolicitacaoInvalidaException e)
        {
            erro.WriteLine($"Solicitação inválida: {e.Message}");
            return EntradaInvalida;
        }

        if (!TentarGravar(resultado, destino, out var falha))
        {
            erro.WriteLine($"Não foi possível gravar o resultado em '{destino}': {falha}");
            return EntradaInvalida;
        }

        saida.WriteLine($"Resultado gravado em '{destino}'.");
        return Sucesso;
    }

    private static bool TentarLerArgumentos(string[] args, out string entrada, out string destino, out string problema)
    {
        entrada = string.Empty;
        destino = string.Empty;
        string? input = null;
        string? output = null;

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
            if (opcao is not ("--input" or "--output"))
            {
                problema = $"opção desconhecida '{opcao}'.";
                return false;
            }

            if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                problema = $"a opção '{opcao}' exige um valor.";
                return false;
            }

            var valor = args[i + 1];
            if (opcao == "--input")
            {
                if (input is not null)
                {
                    problema = "a opção '--input' foi repetida.";
                    return false;
                }

                input = valor;
            }
            else
            {
                if (output is not null)
                {
                    problema = "a opção '--output' foi repetida.";
                    return false;
                }

                output = valor;
            }
        }

        if (input is null)
        {
            problema = "falta a opção '--input'.";
            return false;
        }

        if (output is null)
        {
            problema = "falta a opção '--output'.";
            return false;
        }

        entrada = input;
        destino = output;
        problema = string.Empty;
        return true;
    }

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
