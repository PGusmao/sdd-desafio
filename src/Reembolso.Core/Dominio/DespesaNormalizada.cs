namespace Reembolso.Core.Dominio;

/// <summary>
/// Despesa depois de RN-001 e RN-002: valor arredondado e categoria padronizada.
/// <see cref="Posicao"/> é o índice (base zero) na lista da entrada.
/// </summary>
public sealed record DespesaNormalizada(
    Despesa Despesa,
    string CategoriaPadronizada,
    decimal ValorArredondado,
    int Posicao);
