using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-015: despesa de data anterior à vigência da política aplicada é recusada integralmente
/// (<c>LANCAMENTO_FORA_DA_POLITICA_VIGENTE</c>); na data da vigência ou depois, passa (DT-012).
/// </summary>
public sealed class RegraVigenciaDaPolitica : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);
        ArgumentNullException.ThrowIfNull(contexto);

        var data = despesa.Despesa.Data;
        var vigencia = contexto.Politica.Vigencia;

        return data < vigencia
            ? new Eliminacao(
                Status.Recusado,
                Motivo.LancamentoForaDaPoliticaVigente,
                ModelosJustificativa.LancamentoForaDaPoliticaVigente(data, vigencia))
            : null;
    }
}
