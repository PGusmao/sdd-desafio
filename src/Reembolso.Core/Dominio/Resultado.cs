namespace Reembolso.Core.Dominio;

public enum Status
{
    Aprovado,
    Parcial,
    Recusado,
    Ignorado,
}

public enum Motivo
{
    DentroDoLimite,
    LimiteExcedido,
    LimiteEsgotado,
    SemNotaFiscal,
    Duplicata,
    CategoriaNaoReembolsavel,
    ForaDoPeriodo,
    ValorNaoPositivo,
    DiariasInvalidas,
    MoedaSemTaxa,
    LancamentoForaDaPoliticaVigente,
}

/// <summary>
/// Resultado de uma despesa (spec 4.2). <see cref="Moeda"/> em maiúsculas; <see cref="ValorOriginal"/> na moeda da despesa;
/// <see cref="Taxa"/> e <see cref="DataTaxa"/> nulas em BRL e em <see cref="Motivo.MoedaSemTaxa"/>;
/// <see cref="ValorSolicitado"/> em BRL, nulo em <see cref="Motivo.MoedaSemTaxa"/>;
/// <see cref="LimiteAplicado"/> é nulo se o item não chegou à fase de limite.
/// </summary>
public sealed record ResultadoItem(
    string Id,
    DateOnly Data,
    string Categoria,
    string Moeda,
    decimal ValorOriginal,
    decimal? Taxa,
    DateOnly? DataTaxa,
    decimal? ValorSolicitado,
    decimal ValorReembolsavel,
    Status Status,
    Motivo Motivo,
    string Justificativa,
    bool EmViagem,
    decimal? LimiteAplicado);

public sealed record Resumo(
    decimal TotalSolicitado,
    decimal TotalReembolsavel,
    decimal TotalNaoReembolsavel);

public sealed record Resultado(
    Colaborador Colaborador,
    Periodo Periodo,
    PoliticaAplicada PoliticaAplicada,
    Resumo Resumo,
    IReadOnlyList<ResultadoItem> Itens);
