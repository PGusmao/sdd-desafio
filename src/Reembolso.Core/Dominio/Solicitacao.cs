namespace Reembolso.Core.Dominio;

public sealed record Colaborador(string Id, string Nome, string CentroCusto);

public sealed record Periodo(string Competencia, DateOnly Inicio, DateOnly Fim);

/// <summary>Despesa como lida da entrada (spec 4.1). Na hospedagem, <see cref="Data"/> é o check-in.</summary>
public sealed record Despesa(
    string Id,
    DateOnly Data,
    string Categoria,
    string Descricao,
    string Fornecedor,
    decimal Valor,
    bool TemNotaFiscal);

public sealed record Solicitacao(
    Colaborador Colaborador,
    Periodo Periodo,
    IReadOnlyList<Despesa> Despesas);
