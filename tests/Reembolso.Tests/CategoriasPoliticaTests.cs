using Reembolso.Core;

namespace Reembolso.Tests;

public class CategoriasPoliticaTests
{
    [Theory]
    [InlineData("hospedagem", true)]
    [InlineData("alimentacao", false)]
    [InlineData("transporte_urbano", false)]
    [InlineData("hospedagens", false)]
    [InlineData("", false)]
    public void RN002_SoHospedagemTemTratamentoEspecial(string padronizada, bool esperado)
    {
        Assert.Equal(esperado, CategoriasPolitica.EhHospedagem(padronizada));
    }

    [Theory]
    [InlineData("Hospedagem")]
    [InlineData(" hospedagem ")]
    public void RN002_TextoDeclarado_PadronizadoEReconhecidoComoHospedagem(string declarada)
    {
        Assert.True(CategoriasPolitica.EhHospedagem(Normalizador.PadronizarTexto(declarada)));
    }
}
