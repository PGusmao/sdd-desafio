namespace Reembolso.Core;

/// <summary>Monta a política aplicada à solicitação (RN-013): categoria a categoria, o centro de custo ou o <c>padrao</c>.</summary>
public static class ResolvedorPolitica
{
    /// <summary>
    /// Para cada categoria, vale a entrada do centro de custo, se a tabela dele a traz; senão, a do <c>padrao</c>.
    /// O centro é comparado padronizado (RN-002); a saída guarda o nome como informado. A origem geral é
    /// <see cref="OrigemPolitica.CentroCusto"/> se o centro tem entrada na tabela, senão <see cref="OrigemPolitica.Padrao"/>.
    /// </summary>
    public static PoliticaAplicada Resolver(Politica politica, string centroCusto)
    {
        ArgumentNullException.ThrowIfNull(politica);
        ArgumentNullException.ThrowIfNull(centroCusto);

        var chave = Normalizador.PadronizarTexto(centroCusto);
        IReadOnlyDictionary<string, LimiteCategoria>? doCentro = null;
        foreach (var (nome, limites) in politica.CentrosCusto)
        {
            if (Normalizador.PadronizarTexto(nome) == chave)
            {
                doCentro = limites;
                break;
            }
        }

        var categorias = politica.Padrao.Keys.Concat(doCentro?.Keys ?? []).Distinct().Order(StringComparer.Ordinal);
        var resolvidos = new List<LimiteDaCategoria>();
        foreach (var categoria in categorias)
        {
            if (doCentro is not null && doCentro.TryGetValue(categoria, out var proprio))
            {
                resolvidos.Add(new(categoria, proprio.Limite, proprio.Periodicidade, OrigemPolitica.CentroCusto));
            }
            else
            {
                var padrao = politica.Padrao[categoria];
                resolvidos.Add(new(categoria, padrao.Limite, padrao.Periodicidade, OrigemPolitica.Padrao));
            }
        }

        return new PoliticaAplicada(
            politica.Versao,
            politica.Vigencia,
            centroCusto,
            doCentro is null ? OrigemPolitica.Padrao : OrigemPolitica.CentroCusto,
            politica.PisoNotaFiscal,
            politica.AcrescimoViagemPercentual,
            resolvidos);
    }
}
