using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core.Regras;

/// <summary>RN-006: recusa a cópia de uma despesa, citando a mantida.</summary>
public sealed class RegraDuplicata : IRegraEliminatoria
{
    public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)
    {
        ArgumentNullException.ThrowIfNull(despesa);
        ArgumentNullException.ThrowIfNull(contexto);

        return contexto.DuplicatasMantidas.TryGetValue(despesa.Despesa.Id, out var idMantida)
            ? new Eliminacao(Status.Recusado, Motivo.Duplicata, ModelosJustificativa.Duplicata(idMantida))
            : null;
    }
}
