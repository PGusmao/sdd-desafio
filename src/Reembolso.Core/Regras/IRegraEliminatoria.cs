using Reembolso.Core.Dominio;

namespace Reembolso.Core.Regras;

/// <summary>Decisão de uma regra eliminatória: o item é recusado ou ignorado, com o texto já montado.</summary>
public sealed record Eliminacao(Status Status, Motivo Motivo, string Justificativa);

/// <summary>
/// O que uma regra eliminatória precisa saber além da despesa.
/// <see cref="DuplicatasMantidas"/> liga o <c>id</c> de cada cópia ao <c>id</c> da despesa mantida (RN-006);
/// <see cref="NotasHerdadas"/> reúne os <c>id</c> das mantidas que valem como tendo nota fiscal por causa
/// de uma cópia (RN-006, RN-007).
/// </summary>
public sealed record ContextoAvaliacao(
    Periodo Periodo,
    PoliticaAplicada Politica,
    IReadOnlyDictionary<string, string> DuplicatasMantidas,
    IReadOnlySet<string> NotasHerdadas);

/// <summary>
/// Regra eliminatória (RN-003 a RN-008). Devolve <c>null</c> se a despesa passa; senão, a decisão
/// que encerra a avaliação. A ordem de aplicação é da spec, seção 8, e fica no motor.
/// </summary>
public interface IRegraEliminatoria
{
    Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto);
}
