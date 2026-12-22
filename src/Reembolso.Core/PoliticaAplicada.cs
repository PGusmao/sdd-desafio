namespace Reembolso.Core;

/// <summary>De onde veio uma entrada da política aplicada (RN-013).</summary>
public enum OrigemPolitica
{
    CentroCusto,
    Padrao,
}

/// <summary>Limite de uma categoria já resolvido e de onde veio (spec 4.2, bloco <c>politica.limites</c>).</summary>
public sealed record LimiteDaCategoria(
    string Categoria,
    decimal Limite,
    Periodicidade Periodicidade,
    OrigemPolitica Origem);

/// <summary>
/// A política que vale para a solicitação (RN-013), montada pelo <c>ResolvedorPolitica</c> (T-022). Toda
/// regra e o <c>AplicadorLimites</c> consultam só este tipo. <see cref="Limites"/> está em ordem alfabética
/// de categoria; <see cref="CentroCusto"/> é o nome como informado; <see cref="Origem"/> é
/// <see cref="OrigemPolitica.CentroCusto"/> se o centro tem entrada na tabela, senão
/// <see cref="OrigemPolitica.Padrao"/>.
/// </summary>
public sealed record PoliticaAplicada(
    string Versao,
    DateOnly Vigencia,
    string CentroCusto,
    OrigemPolitica Origem,
    decimal PisoNotaFiscal,
    decimal AcrescimoViagemPercentual,
    IReadOnlyList<LimiteDaCategoria> Limites)
{
    /// <summary>O limite da categoria padronizada, ou <c>null</c> se ela não é da política (RN-005).</summary>
    public LimiteDaCategoria? LimiteDe(string categoriaPadronizada)
    {
        ArgumentNullException.ThrowIfNull(categoriaPadronizada);

        return Limites.FirstOrDefault(l => l.Categoria == categoriaPadronizada);
    }
}
