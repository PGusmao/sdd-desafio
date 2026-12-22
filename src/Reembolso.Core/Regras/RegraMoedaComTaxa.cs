using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-014: despesa em moeda sem cotação no dia da despesa nem antes (<see cref="DespesaNormalizada.ValorArredondado"/>
/// nulo depois do <see cref="ConversorMoeda"/>) é recusada integralmente (<c>MOEDA_SEM_TAXA</c>); o resultado
/// fica sem valor solicitado e sem limite aplicado.
/// </summary>
public sealed class RegraMoedaComTaxa : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);

        if (despesa.ValorArredondado is not null)
        {
            return null;
        }

        return new Eliminacao(
            Status.Recusado,
            Motivo.MoedaSemTaxa,
            ModelosJustificativa.MoedaSemTaxa(despesa.Despesa.Moeda, despesa.Despesa.Data));
    }
}
