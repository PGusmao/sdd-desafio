using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-004: só é reembolsável a despesa com <c>inicio</c> ≤ <c>data</c> ≤ <c>fim</c>.
/// Na hospedagem a data é o check-in; as diárias que passam de <c>fim</c> não importam aqui (AMB-021).
/// </summary>
public sealed class RegraPeriodo : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        var data = despesa.Despesa.Data;
        var periodo = contexto.Periodo;

        if (data >= periodo.Inicio && data <= periodo.Fim)
        {
            return null;
        }

        return new Eliminacao(
            Status.Recusado,
            Motivo.ForaDoPeriodo,
            ModelosJustificativa.ForaDoPeriodo(data, periodo.Inicio, periodo.Fim));
    }
}
