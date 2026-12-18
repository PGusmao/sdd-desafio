using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>
/// RN-008: recusa a hospedagem cuja descrição traz ocorrências de diárias e nenhuma vale
/// (<see cref="CalendarioViagem.ExtrairDiarias"/> devolve <c>null</c>). Só olha hospedagem; as demais
/// categorias passam. Só essa despesa é recusada: a solicitação segue (AMB-023).
/// </summary>
public sealed class RegraDiariasValidas : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);
        ArgumentNullException.ThrowIfNull(contexto);

        if (CategoriasPolitica.Reconhecer(despesa.CategoriaPadronizada) != CategoriaPolitica.Hospedagem)
        {
            return null;
        }

        return CalendarioViagem.ExtrairDiarias(despesa.Despesa.Descricao, contexto.Periodo) is null
            ? new Eliminacao(Status.Recusado, Motivo.DiariasInvalidas, ModelosJustificativa.DiariasInvalidas())
            : null;
    }
}
