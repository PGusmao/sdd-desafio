namespace Reembolso.Core;

/// <summary>As categorias cobertas pela política.</summary>
public enum CategoriaPolitica
{
    Alimentacao,
    TransporteUrbano,
    Hospedagem,
}

/// <summary>
/// Os números da política de reembolso. <see cref="V3"/> é a única fonte desses valores no código.
/// </summary>
public sealed record Politica
{
    public required decimal LimiteDiarioAlimentacao { get; init; }

    public required decimal LimiteDiarioTransporteUrbano { get; init; }

    public required decimal LimitePorDiariaHospedagem { get; init; }

    /// <summary>Nota fiscal é exigida para valor estritamente acima deste piso.</summary>
    public required decimal PisoNotaFiscal { get; init; }

    public required decimal FatorViagem { get; init; }

    public required IReadOnlySet<CategoriaPolitica> CategoriasAmpliadasEmViagem { get; init; }

    public static Politica V3 { get; } = new()
    {
        LimiteDiarioAlimentacao = 60m,
        LimiteDiarioTransporteUrbano = 80m,
        LimitePorDiariaHospedagem = 250m,
        PisoNotaFiscal = 100m,
        FatorViagem = 1.5m,
        CategoriasAmpliadasEmViagem = new HashSet<CategoriaPolitica>
        {
            CategoriaPolitica.Alimentacao,
            CategoriaPolitica.TransporteUrbano,
        },
    };

    /// <summary>Limite diário de alimentação ou transporte urbano, ampliado em viagem.</summary>
    public decimal LimiteDiario(CategoriaPolitica categoria, bool emViagem)
    {
        var limite = categoria switch
        {
            CategoriaPolitica.Alimentacao => LimiteDiarioAlimentacao,
            CategoriaPolitica.TransporteUrbano => LimiteDiarioTransporteUrbano,
            _ => throw new ArgumentOutOfRangeException(
                nameof(categoria), categoria, "A categoria não tem limite diário."),
        };

        return emViagem && CategoriasAmpliadasEmViagem.Contains(categoria)
            ? limite * FatorViagem
            : limite;
    }
}
