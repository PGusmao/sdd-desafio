using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>RN-006: agrupa as duplicatas e indica, para cada cópia, a despesa mantida.</summary>
public static class ResolvedorDuplicatas
{
    /// <summary>
    /// Devolve um dicionário do <c>id</c> de cada cópia para o <c>id</c> da despesa mantida; a mantida
    /// não aparece como chave. Duplicatas têm mesma data, categoria padronizada, fornecedor padronizado
    /// e valor arredondado (a descrição não entra). Mantém-se a primeira, na ordem da entrada, com nota
    /// fiscal ou, se nenhuma tiver, a primeira (AMB-012).
    /// </summary>
    public static IReadOnlyDictionary<string, string> Resolver(IReadOnlyList<DespesaNormalizada> despesas)
    {
        ArgumentNullException.ThrowIfNull(despesas);

        var grupos = new Dictionary<(DateOnly, string, string, decimal), List<DespesaNormalizada>>();
        foreach (var despesa in despesas.OrderBy(d => d.Posicao))
        {
            var chave = (
                despesa.Despesa.Data,
                despesa.CategoriaPadronizada,
                Normalizador.PadronizarTexto(despesa.Despesa.Fornecedor),
                despesa.ValorArredondado);

            if (!grupos.TryGetValue(chave, out var grupo))
            {
                grupo = [];
                grupos[chave] = grupo;
            }

            grupo.Add(despesa);
        }

        var copias = new Dictionary<string, string>();
        foreach (var grupo in grupos.Values.Where(g => g.Count > 1))
        {
            var mantida = grupo.FirstOrDefault(d => d.Despesa.TemNotaFiscal) ?? grupo[0];
            foreach (var copia in grupo.Where(d => !ReferenceEquals(d, mantida)))
            {
                copias[copia.Despesa.Id] = mantida.Despesa.Id;
            }
        }

        return copias;
    }
}
