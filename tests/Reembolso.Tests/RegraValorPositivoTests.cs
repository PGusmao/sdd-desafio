using Reembolso.Core;
using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Tests;

public class RegraValorPositivoTests
{
    private static readonly ContextoAvaliacao Contexto = new(
        new Periodo("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)),
        PoliticasDeTeste.SoPadrao,
        new Dictionary<string, string>(),
        new HashSet<string>());

    private static Eliminacao? Avaliar(string id, decimal valor)
    {
        var despesa = new Despesa(id, new DateOnly(2026, 7, 10), "alimentacao", "Despesa", "Fornecedor", valor, true);
        return new RegraValorPositivo().Avaliar(Normalizador.Normalizar(despesa, 0), Contexto);
    }

    [Fact]
    public void RN003_ValorNegativo_Ignorado()
    {
        var eliminacao = Avaliar("d-009", -45.00m);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Ignorado, eliminacao.Status);
        Assert.Equal(Motivo.ValorNaoPositivo, eliminacao.Motivo);
        Assert.Equal("Valor de -R$ 45,00 não é positivo; despesa ignorada.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN003_ValorZero_Ignorado()
    {
        var eliminacao = Avaliar("d-zero", 0.00m);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Ignorado, eliminacao.Status);
        Assert.Equal(Motivo.ValorNaoPositivo, eliminacao.Motivo);
        Assert.Equal("Valor de R$ 0,00 não é positivo; despesa ignorada.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN003_ValorQueArredondaParaZero_Ignorado()
    {
        // Spec 7: R$ 0,004 vira R$ 0,00 (RN-001) e é ignorado (RN-003).
        var eliminacao = Avaliar("d-borda", 0.004m);

        Assert.NotNull(eliminacao);
        Assert.Equal(Status.Ignorado, eliminacao.Status);
        Assert.Equal(Motivo.ValorNaoPositivo, eliminacao.Motivo);
        Assert.Equal("Valor de R$ 0,00 não é positivo; despesa ignorada.", eliminacao.Justificativa);
    }

    [Fact]
    public void RN003_ValorPositivoMinimo_Passa()
    {
        Assert.Null(Avaliar("d-minimo", 0.01m));
    }

    [Fact]
    public void RN003_MeioCentavoPositivo_ArredondaParaUmCentavoEPassa()
    {
        // 0,005 → 0,01 (RN-001), portanto positivo.
        Assert.Null(Avaliar("d-meio", 0.005m));
    }
}
