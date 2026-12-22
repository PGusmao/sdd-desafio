namespace Reembolso.Core.Dominio;

/// <summary>
/// Despesa depois de RN-001 e RN-002 (e da conversão, RN-014): <see cref="ValorOriginal"/> é o valor na moeda da
/// despesa, arredondado; <see cref="ValorArredondado"/> é o valor <b>em BRL</b>, <c>null</c> enquanto não convertido
/// ou se a moeda não tem taxa; <see cref="Taxa"/> e <see cref="DataTaxa"/> são nulos em BRL e sem taxa.
/// <see cref="Posicao"/> é o índice (base zero) na lista da entrada.
/// </summary>
public sealed record DespesaNormalizada(
    Despesa Despesa,
    string CategoriaPadronizada,
    decimal ValorOriginal,
    decimal? ValorArredondado,
    decimal? Taxa,
    DateOnly? DataTaxa,
    int Posicao)
{
    /// <summary>Valor em BRL; falha se a despesa ainda não tem valor convertido (as regras só a veem depois da T-025).</summary>
    public decimal ValorEmBrl =>
        ValorArredondado ?? throw new InvalidOperationException(
            $"A despesa '{Despesa.Id}' não tem valor em BRL (moeda sem taxa ou ainda não convertida).");
}
