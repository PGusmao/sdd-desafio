using Reembolso.Core;

namespace Reembolso.Cli;

/// <summary>
/// PROVISÓRIO (T-021): enquanto a política não é lida de arquivo (<c>--politica</c>, T-030), o comando usa os
/// números do enunciado, como a antiga <c>Politica.V3</c>. A T-030 apaga este arquivo.
/// </summary>
internal static class PoliticaProvisoria
{
    public static PoliticaAplicada V3(string centroCusto) => new(
        Versao: "v3",
        Vigencia: new DateOnly(2026, 1, 1),
        CentroCusto: centroCusto,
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
