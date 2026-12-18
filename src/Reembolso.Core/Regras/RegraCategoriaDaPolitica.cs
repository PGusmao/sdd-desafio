using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-005: categoria diferente das três da política é recusada integralmente. A comparação usa a
/// categoria já padronizada (RN-002); categoria vazia e <c>transporteurbano</c> estão fora da política.
/// </summary>
public sealed class RegraCategoriaDaPolitica : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);

        return CategoriasPolitica.Reconhecer(despesa.CategoriaPadronizada) is null
            ? new Eliminacao(
                Status.Recusado,
                Motivo.CategoriaNaoReembolsavel,
                ModelosJustificativa.CategoriaNaoReembolsavel(despesa.CategoriaPadronizada))
            : null;
    }
}
