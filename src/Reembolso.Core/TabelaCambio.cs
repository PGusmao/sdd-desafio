namespace Reembolso.Core;

/// <summary>
/// Tabela de câmbio lida do arquivo (spec 4.1.2): para cada data de cotação, a taxa em reais por unidade
/// de cada moeda. As moedas são códigos em maiúsculas. Só dado: a busca da taxa do dia ou da última
/// anterior é do <c>ConversorMoeda</c> (T-024, RN-014).
/// </summary>
public sealed record TabelaCambio(IReadOnlyDictionary<DateOnly, IReadOnlyDictionary<string, decimal>> Taxas);
