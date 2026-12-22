namespace Reembolso.Core;

/// <summary>Como o limite de uma categoria é contado (spec 4.1.1).</summary>
public enum Periodicidade
{
    /// <summary>Soma do dia, ampliada em viagem (RN-010).</summary>
    Dia,

    /// <summary>Por diária, nunca ampliada; só para <c>hospedagem</c> (RN-011).</summary>
    Diaria,
}

/// <summary>Limite de uma categoria na política: <see cref="Limite"/> 0,00 torna a categoria não reembolsável (RN-005).</summary>
public sealed record LimiteCategoria(decimal Limite, Periodicidade Periodicidade);

/// <summary>
/// A política lida do arquivo (spec 4.1.1, DT-010): dado, não código. As chaves de <see cref="Padrao"/>
/// e de cada centro de custo são categorias padronizadas (RN-002); a chave de <see cref="CentrosCusto"/>
/// é o centro de custo padronizado (RN-002, RN-013). Quem consulta é só o <c>ResolvedorPolitica</c> (T-022).
/// </summary>
public sealed record Politica(
    string Versao,
    DateOnly Vigencia,
    decimal PisoNotaFiscal,
    decimal AcrescimoViagemPercentual,
    IReadOnlyDictionary<string, LimiteCategoria> Padrao,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, LimiteCategoria>> CentrosCusto);
