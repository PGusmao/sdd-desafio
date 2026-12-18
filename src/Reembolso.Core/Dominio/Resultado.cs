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
}

/// <summary>Resultado de uma despesa (spec 4.2). <see cref="LimiteAplicado"/> é nulo se o item não chegou à fase de limite.</summary>
public sealed record ResultadoItem(
    string Id,
    DateOnly Data,
    string Categoria,
    decimal ValorSolicitado,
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
    Resumo Resumo,
    IReadOnlyList<ResultadoItem> Itens);
