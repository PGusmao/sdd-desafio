namespace Reembolso.Core;

/// <summary>
/// O único nome de categoria que a spec trata de modo especial (RN-008, RN-009, RN-011): <c>hospedagem</c>.
/// Todas as demais categorias vêm da política aplicada.
/// </summary>
public static class CategoriasPolitica
{
    public const string Hospedagem = "hospedagem";

    /// <summary>Indica se a categoria já padronizada (RN-002) é a hospedagem.</summary>
    public static bool EhHospedagem(string categoriaPadronizada)
    {
        ArgumentNullException.ThrowIfNull(categoriaPadronizada);

        return categoriaPadronizada == Hospedagem;
    }
}
