using System.Globalization;
using System.Text.Json;

namespace Reembolso.Cli;

/// <summary>Acesso tipado e validado a campos JSON, compartilhado pelos leitores de política e de câmbio (RN-012).</summary>
internal static class LeitorJson
{
    private const string FormatoData = "yyyy-MM-dd";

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
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um número.");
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

    public static DateOnly Data(JsonElement pai, string nome, string caminho) =>
        ComoData(Texto(pai, nome, caminho), caminho);

    public static DateOnly ComoData(string texto, string caminho)
    {
        if (!DateOnly.TryParseExact(texto, FormatoData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: data inválida '{texto}', esperava AAAA-MM-DD.");
        }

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
