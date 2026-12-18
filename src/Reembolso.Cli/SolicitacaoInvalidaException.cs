namespace Reembolso.Cli;

/// <summary>Entrada ilegível ou que viola a RN-012; a CLI converte em código de saída 1.</summary>
public sealed class SolicitacaoInvalidaException : Exception
{
    public SolicitacaoInvalidaException(string message)
        : base(message)
    {
    }

    public SolicitacaoInvalidaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
