namespace Reembolso.Core;

/// <summary>Liga a categoria já padronizada (RN-002) às categorias cobertas pela política.</summary>
public static class CategoriasPolitica
{
    /// <summary>
    /// Devolve a categoria da política correspondente ao texto já padronizado, ou <c>null</c> se ele
    /// estiver fora da política (RN-005). <c>transporteurbano</c> e texto vazio não são da política.
    /// </summary>
    public static CategoriaPolitica? Reconhecer(string categoriaPadronizada)
    {
        ArgumentNullException.ThrowIfNull(categoriaPadronizada);

        return categoriaPadronizada switch
        {
            "alimentacao" => CategoriaPolitica.Alimentacao,
            "transporte_urbano" => CategoriaPolitica.TransporteUrbano,
            "hospedagem" => CategoriaPolitica.Hospedagem,
            _ => null,
        };
    }
}
