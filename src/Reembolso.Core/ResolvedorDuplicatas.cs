using Reembolso.Core.Dominio;

namespace Reembolso.Core;

/// <summary>
/// Resultado de <see cref="ResolvedorDuplicatas.Resolver"/>. <see cref="Copias"/> liga o <c>id</c> de
/// cada cópia ao <c>id</c> da mantida (a mantida não é chave). <see cref="MantidasComNotaHerdada"/> reúne
/// os <c>id</c> das mantidas que não têm nota fiscal própria, mas cujo grupo tem (RN-006, RN-007).
/// </summary>
public sealed record ResolucaoDuplicatas(
    IReadOnlyDictionary<string, string> Copias,
    IReadOnlySet<string> MantidasComNotaHerdada);

/// <summary>RN-006: agrupa as duplicatas e indica, para cada cópia, a despesa mantida.</summary>
public static class ResolvedorDuplicatas
{
    /// <summary>
    /// Duplicatas têm mesma data, categoria padronizada, fornecedor padronizado, moeda (sem diferenciar
    /// maiúsculas; ausente vale BRL) e valor original arredondado (a descrição não entra; AMB-030). Mantém-se a primeira, na ordem da entrada, com nota fiscal ou, se nenhuma
    /// tiver, a primeira (AMB-012). Na hospedagem a escolha olha antes as diárias (RN-008): a primeira
    /// cópia com quantidade válida e nota, senão a primeira com quantidade válida; se nenhuma tiver
    /// quantidade válida, vale a regra geral (AMB-024). A mantida que não tem nota, mas cujo grupo tem,
    /// herda a nota (RN-007). Despesa ignorada (valor em BRL ≤ 0,00, RN-003) fica fora de todos os grupos (AMB-041).
    /// </summary>
    public static ResolucaoDuplicatas Resolver(IReadOnlyList<DespesaNormalizada> despesas, Periodo periodo)
    {
        ArgumentNullException.ThrowIfNull(despesas);
        ArgumentNullException.ThrowIfNull(periodo);

        var grupos = new Dictionary<(DateOnly, string, string, string, decimal), List<DespesaNormalizada>>();
        foreach (var despesa in despesas.OrderBy(d => d.Posicao))
        {
            // RN-003: despesa ignorada (valor em BRL zero ou negativo) não é original nem cópia (AMB-041).
            // Sem valor em BRL (moeda sem taxa) segue no grupo, como antes.
            if (despesa.ValorArredondado <= 0m)
            {
                continue;
            }

            var chave = (
                despesa.Despesa.Data,
                despesa.CategoriaPadronizada,
                Normalizador.PadronizarTexto(despesa.Despesa.Fornecedor),
                string.IsNullOrEmpty(despesa.Despesa.Moeda) ? "BRL" : despesa.Despesa.Moeda.ToUpperInvariant(),
                despesa.ValorOriginal);

            if (!grupos.TryGetValue(chave, out var grupo))
            {
                grupo = [];
                grupos[chave] = grupo;
            }

            grupo.Add(despesa);
        }

        var copias = new Dictionary<string, string>();
        var herdaramNota = new HashSet<string>();
        foreach (var grupo in grupos.Values.Where(g => g.Count > 1))
        {
            var mantida = EscolherMantida(grupo, periodo);
            foreach (var copia in grupo.Where(d => !ReferenceEquals(d, mantida)))
            {
                copias[copia.Despesa.Id] = mantida.Despesa.Id;
            }

            if (!mantida.Despesa.TemNotaFiscal && grupo.Any(d => d.Despesa.TemNotaFiscal))
            {
                herdaramNota.Add(mantida.Despesa.Id);
            }
        }

        return new ResolucaoDuplicatas(copias, herdaramNota);
    }

    private static DespesaNormalizada EscolherMantida(List<DespesaNormalizada> grupo, Periodo periodo)
    {
        var candidatas = grupo;
        if (CategoriasPolitica.EhHospedagem(grupo[0].CategoriaPadronizada))
        {
            var comDiariasValidas = grupo
                .Where(d => CalendarioViagem.ExtrairDiarias(d.Despesa.Descricao, periodo) is not null)
                .ToList();
            if (comDiariasValidas.Count > 0)
            {
                candidatas = comDiariasValidas;
            }
        }

        return candidatas.FirstOrDefault(d => d.Despesa.TemNotaFiscal) ?? candidatas[0];
    }
}
