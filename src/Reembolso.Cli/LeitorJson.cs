using System.Globalization;
using System.Text.Json;

namespace Reembolso.Cli;

/// <summary>Acesso tipado e validado a campos JSON, compartilhado pelos leitores de política e de câmbio (RN-012).</summary>
internal static class LeitorJson
{
    private const string FormatoData = "yyyy-MM-dd";

    public const decimal TetoValor = 1_000_000_000_000m;
    public const decimal TetoPercentual = 1_000m;
    public const decimal TetoTaxa = 1_000_000m;
    public static readonly DateOnly PrimeiraData = new(1900, 1, 1);
    public static readonly DateOnly UltimaData = new(2100, 12, 31);

    public static JsonDocument LerDocumento(string caminho, string rotulo)
    {
        string json;
        try
        {
            json = File.ReadAllText(caminho);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            throw new SolicitacaoInvalidaException($"Não foi possível ler o arquivo de {rotulo} '{caminho}': {e.Message}", e);
        }

        return Analisar(json);
    }

    public static JsonDocument Analisar(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException e)
        {
            throw new SolicitacaoInvalidaException($"JSON malformado: {e.Message}", e);
        }
    }

    public static JsonElement Obrigatorio(JsonElement pai, string nome, string caminho)
    {
        if (!pai.TryGetProperty(nome, out var valor) || valor.ValueKind == JsonValueKind.Null)
        {
            throw new SolicitacaoInvalidaException($"Campo obrigatório ausente: {caminho}.");
        }

        return valor;
    }

    public static JsonElement Objeto(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        return ComoObjeto(valor, caminho);
    }

    public static JsonElement ComoObjeto(JsonElement valor, string caminho)
    {
        if (valor.ValueKind != JsonValueKind.Object)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um objeto.");
        }

        return valor;
    }

    public static string Texto(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        if (valor.ValueKind != JsonValueKind.String)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um texto.");
        }

        return valor.GetString()!;
    }

    public static decimal Numero(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        return ComoNumero(valor, caminho);
    }

    public static decimal ComoNumero(JsonElement valor, string caminho)
    {
        if (valor.ValueKind != JsonValueKind.Number || !valor.TryGetDecimal(out var numero))
        {
            throw new SolicitacaoInvalidaException(
                valor.ValueKind == JsonValueKind.Number
                    ? $"{caminho}: número fora do que o sistema comporta."
                    : $"{caminho}: esperava um número.");
        }

        return numero;
    }

    /// <summary>Percentual e taxa têm no máximo duas casas decimais; zeros à direita não contam (RN-012, D-011).</summary>
    public static void ExigirAteDuasCasas(decimal valor, string caminho)
    {
        if (decimal.Round(valor, 2, MidpointRounding.AwayFromZero) != valor)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: no máximo duas casas decimais.");
        }
    }

    /// <summary>Faixas da spec 4.1.3 (D-013): fora de [mínimo, máximo] o arquivo é inválido e a mensagem cita o campo.</summary>
    public static void ExigirFaixa(decimal valor, string caminho, decimal minimo, decimal maximo)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new SolicitacaoInvalidaException(
                $"{caminho}: valor fora da faixa aceita (de {minimo.ToString("0.##", CultureInfo.InvariantCulture)} até {maximo.ToString("0.##", CultureInfo.InvariantCulture)}).");
        }
    }

    public static void ExigirDataNaFaixa(DateOnly data, string caminho)
    {
        if (data < PrimeiraData || data > UltimaData)
        {
            throw new SolicitacaoInvalidaException(
                $"{caminho}: data fora da faixa aceita (de {PrimeiraData:yyyy-MM-dd} até {UltimaData:yyyy-MM-dd}).");
        }
    }

    public static DateOnly Data(JsonElement pai, string nome, string caminho) =>
        ComoData(Texto(pai, nome, caminho), caminho);

    public static DateOnly ComoData(string texto, string caminho)
    {
        if (!DateOnly.TryParseExact(texto, FormatoData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: data inválida '{texto}', esperava AAAA-MM-DD.");
        }

        ExigirDataNaFaixa(data, caminho);
        return data;
    }

    public static void ExigirMoedaBaseBrl(JsonElement raiz)
    {
        var moedaBase = Texto(raiz, "moeda_base", "moeda_base");
        if (moedaBase != "BRL")
        {
            throw new SolicitacaoInvalidaException($"moeda_base: deve ser BRL, mas veio '{moedaBase}'.");
        }
    }
}
