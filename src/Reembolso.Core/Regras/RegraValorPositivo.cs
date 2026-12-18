using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-003: despesa com valor zero ou negativo (já arredondado, RN-001) é ignorada e não paga nada.
/// </summary>
public sealed class RegraValorPositivo : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);

        var valor = despesa.ValorArredondado;
        return valor <= 0m
            ? new Eliminacao(Status.Ignorado, Motivo.ValorNaoPositivo, ModelosJustificativa.ValorNaoPositivo(valor))
            : null;
    }
}
