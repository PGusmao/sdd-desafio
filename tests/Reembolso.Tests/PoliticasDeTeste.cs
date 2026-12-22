using Reembolso.Core;

namespace Reembolso.Tests;

/// <summary>
/// Políticas de apoio aos testes, com os números do enunciado (60, 80, 250, nota acima de 100, 50% em viagem).
/// Não são fonte de regra: em produção a política vem de arquivo (spec 4.1.1, DT-010).
/// </summary>
public static class PoliticasDeTeste
{
    public static readonly DateOnly Vigencia = new(2026, 1, 1);

    /// <summary>Tabela de câmbio vazia: serve a quem só tem despesas em BRL.</summary>
    public static TabelaCambio SemCambio { get; } = new(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>());

    /// <summary>A política do enunciado como lida do arquivo (só <c>padrao</c>, sem centros de custo).</summary>
    public static Politica SoPadraoArquivo { get; } = new(
        Versao: "v4",
        Vigencia: Vigencia,
        PisoNotaFiscal: 100m,
        AcrescimoViagemPercentual: 50m,
        Padrao: new Dictionary<string, LimiteCategoria>
        {
            ["alimentacao"] = new(60m, Periodicidade.Dia),
            ["hospedagem"] = new(250m, Periodicidade.Diaria),
            ["transporte_urbano"] = new(80m, Periodicidade.Dia),
        },
        CentrosCusto: new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>>());

    /// <summary>A mesma política já aplicada ao centro de custo <c>CC-ENG-PLATAFORMA</c> (que cai no <c>padrao</c>).</summary>
    public static PoliticaAplicada SoPadrao { get; } = new(
        Versao: "v4",
        Vigencia: Vigencia,
        CentroCusto: "CC-ENG-PLATAFORMA",
        Origem: OrigemPolitica.Padrao,
        PisoNotaFiscal: 100m,
        AcrescimoViagemPercentual: 50m,
        Limites:
        [
            new("alimentacao", 60m, Periodicidade.Dia, OrigemPolitica.Padrao),
            new("hospedagem", 250m, Periodicidade.Diaria, OrigemPolitica.Padrao),
            new("transporte_urbano", 80m, Periodicidade.Dia, OrigemPolitica.Padrao),
        ]);
}
