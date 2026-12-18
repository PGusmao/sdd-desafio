using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-007: despesa sem nota fiscal e com valor estritamente acima do piso da política é recusada.
/// Avalia a despesa individual (não a soma do dia) e não conhece viagem: o piso não é ampliado.
/// Vale como tendo nota a mantida que a herdou de uma cópia (hospedagem duplicada).
/// </summary>
public sealed class RegraNotaFiscal : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        var piso = contexto.Politica.PisoNotaFiscal;

        if (despesa.Despesa.TemNotaFiscal
            || contexto.NotasHerdadas.Contains(despesa.Despesa.Id)
            || despesa.ValorArredondado <= piso)
        {
            return null;
        }

        return new Eliminacao(
            Status.Recusado,
            Motivo.SemNotaFiscal,
            ModelosJustificativa.SemNotaFiscal(despesa.ValorArredondado, piso));
    }
}
