using System.Globalization;

namespace Reembolso.Core.Justificativas;

/// <summary>Formatos de texto das justificativas, fixos em pt-BR e independentes da cultura da máquina.</summary>
public static class Formato
{
    private static readonly NumberFormatInfo NumeroPtBr = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberGroupSizes = [3],
    };

    /// <summary><c>R$ 1.250,00</c>; negativo: <c>-R$ 45,00</c>.</summary>
    public static string Dinheiro(decimal valor)
    {
        var texto = Math.Abs(valor).ToString("N2", NumeroPtBr);
        return valor < 0 ? $"-R$ {texto}" : $"R$ {texto}";
    }

    /// <summary>Percentual sem o símbolo: <c>50</c>, <c>12,5</c> (até duas casas, vírgula decimal).</summary>
    public static string Percentual(decimal valor) =>
        valor.ToString("0.##", NumeroPtBr);

    /// <summary><c>dd/mm/aaaa</c>.</summary>
    public static string Data(DateOnly data) =>
        data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    /// <summary><c>1 diária</c> ou <c>N diárias</c>.</summary>
    public static string Diarias(int quantidade)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantidade, 1);
        return quantidade == 1 ? "1 diária" : $"{quantidade.ToString(CultureInfo.InvariantCulture)} diárias";
    }

    /// <summary><c>d-001</c>, <c>d-001 e d-002</c>, <c>d-001, d-002 e d-003</c>.</summary>
    public static string Ids(IReadOnlyList<string> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count == 0)
        {
            throw new ArgumentException("É preciso ao menos um id.", nameof(ids));
        }

        return ids.Count == 1
            ? ids[0]
            : $"{string.Join(", ", ids.Take(ids.Count - 1))} e {ids[^1]}";
    }
}
