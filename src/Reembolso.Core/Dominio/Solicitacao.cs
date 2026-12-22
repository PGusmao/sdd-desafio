namespace Reembolso.Core.Dominio;

public sealed record Colaborador(string Id, string Nome, string CentroCusto);

public sealed record Periodo(string Competencia, DateOnly Inicio, DateOnly Fim);

/// <summary>
/// Despesa como lida da entrada (spec 4.1). Na hospedagem, <see cref="Data"/> é o check-in. <see cref="Valor"/> está
/// na <see cref="Moeda"/> (<c>BRL</c> se ausente na entrada; maiúsculas ou minúsculas, o leitor normaliza).
/// </summary>
public sealed record Despesa(
    string Id,
    DateOnly Data,
    string Categoria,
    string Descricao,
    string Fornecedor,
    decimal Valor,
    bool TemNotaFiscal,
    string Moeda = "BRL");

public sealed record Solicitacao(
    Colaborador Colaborador,
    Periodo Periodo,
    IReadOnlyList<Despesa> Despesas);
