using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-005: categoria que não é da política aplicada (RN-013), ou que tem nela limite 0,00, é recusada integralmente
/// (sempre <c>recusado</c>, nunca <c>parcial</c>; a hospedagem assim recusada ainda comprova viagem, RN-009). A comparação usa a
/// categoria já padronizada (RN-002); categoria vazia e <c>transporteurbano</c> estão fora da política.
/// </summary>
public sealed class RegraCategoriaDaPolitica : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);
        ArgumentNullException.ThrowIfNull(contexto);

        var limite = contexto.Politica.LimiteDe(despesa.CategoriaPadronizada);

        if (limite is null)
        {
            return new Eliminacao(
                Status.Recusado,
                Motivo.CategoriaNaoReembolsavel,
                ModelosJustificativa.CategoriaNaoReembolsavel(despesa.CategoriaPadronizada));
        }

        return limite.Limite == 0m
            ? new Eliminacao(
                Status.Recusado,
                Motivo.CategoriaNaoReembolsavel,
                ModelosJustificativa.CategoriaComLimiteZero(despesa.CategoriaPadronizada))
            : null;
    }
}
