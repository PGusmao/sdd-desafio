using Reembolso.Core;

namespace Reembolso.Cli;

/// <summary>
/// PROVISÓRIO (T-021): enquanto a política não é lida de arquivo (<c>--politica</c>, T-030), o comando usa os
/// números do enunciado, como a antiga <c>Politica.V3</c>. A T-030 apaga este arquivo.
/// </summary>
internal static class PoliticaProvisoria
{
    public static Politica V3 { get; } = new(
        Versao: "v3",
        Vigencia: new DateOnly(2026, 1, 1),
        PisoNotaFiscal: 100m,
        AcrescimoViagemPercentual: 50m,
        Padrao: new Dictionary<string, LimiteCategoria>
        {
            ["alimentacao"] = new(60m, Periodicidade.Dia),
            ["hospedagem"] = new(250m, Periodicidade.Diaria),
            ["transporte_urbano"] = new(80m, Periodicidade.Dia),
        },
        CentrosCusto: new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>>());

    /// <summary>Sem arquivo <c>--cambio</c> ainda: tabela vazia, então despesa em outra moeda é recusada (RN-014).</summary>
    public static TabelaCambio CambioVazio { get; } =
        new(new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>());
}
