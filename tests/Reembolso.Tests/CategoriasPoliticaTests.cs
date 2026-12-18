using Reembolso.Core;

namespace Reembolso.Tests;

public class CategoriasPoliticaTests
{
    // RN-002 / RN-005

    [Theory]
    [InlineData("alimentacao", CategoriaPolitica.Alimentacao)]
    [InlineData("transporte_urbano", CategoriaPolitica.TransporteUrbano)]
    [InlineData("hospedagem", CategoriaPolitica.Hospedagem)]
    public void RN002_CategoriasDaPolitica_SaoReconhecidas(string padronizada, CategoriaPolitica esperada)
    {
        Assert.Equal(esperada, CategoriasPolitica.Reconhecer(padronizada));
    }

    [Theory]
    [InlineData("coworking")]
    [InlineData("transporteurbano")]
    [InlineData("")]
    public void RN002_ForaDaPolitica_NaoEReconhecida(string padronizada)
    {
        Assert.Null(CategoriasPolitica.Reconhecer(padronizada));
    }

    [Theory]
    [InlineData("ALIMENTAÇÃO", CategoriaPolitica.Alimentacao)]
    [InlineData(" transporte / urbano ", CategoriaPolitica.TransporteUrbano)]
    [InlineData("Hospedagem", CategoriaPolitica.Hospedagem)]
    public void RN002_TextoDeclarado_PadronizadoEReconhecido(string declarada, CategoriaPolitica esperada)
    {
        var padronizada = Normalizador.PadronizarTexto(declarada);

        Assert.Equal(esperada, CategoriasPolitica.Reconhecer(padronizada));
    }
}
