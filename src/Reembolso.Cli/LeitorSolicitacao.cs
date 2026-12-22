using System.Globalization;
using System.Text.Json;
using Reembolso.Core.Dominio;

namespace Reembolso.Cli;

/// <summary>Lê e valida a solicitação (spec 4.1, RN-012). Qualquer problema vira <see cref="SolicitacaoInvalidaException"/>.</summary>
public static class LeitorSolicitacao
{
    private const string FormatoData = "yyyy-MM-dd";

    public static Solicitacao LerArquivo(string caminho)
    {
        string json;
        try
        {
            json = File.ReadAllText(caminho);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            throw new SolicitacaoInvalidaException($"Não foi possível ler o arquivo de entrada '{caminho}': {e.Message}", e);
        }

        return Ler(json);
    }

    public static Solicitacao Ler(string json)
    {
        JsonDocument documento;
        try
        {
            documento = JsonDocument.Parse(json);
        }
        catch (JsonException e)
        {
            throw new SolicitacaoInvalidaException($"JSON malformado: {e.Message}", e);
        }

        using (documento)
        {
            var raiz = documento.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object)
            {
                throw new SolicitacaoInvalidaException("A entrada deve ser um objeto JSON.");
            }

            var colaboradorJson = Objeto(raiz, "colaborador", "colaborador");
            var colaborador = new Colaborador(
                Texto(colaboradorJson, "id", "colaborador.id"),
                Texto(colaboradorJson, "nome", "colaborador.nome"),
                Texto(colaboradorJson, "centro_custo", "colaborador.centro_custo"));

            var periodoJson = Objeto(raiz, "periodo", "periodo");
            var periodo = new Periodo(
                Competencia(periodoJson, "periodo.competencia"),
                Data(periodoJson, "inicio", "periodo.inicio"),
                Data(periodoJson, "fim", "periodo.fim"));
            if (periodo.Inicio > periodo.Fim)
            {
                throw new SolicitacaoInvalidaException("periodo.inicio não pode ser posterior a periodo.fim.");
            }

            var despesasJson = Obrigatorio(raiz, "despesas", "despesas");
            if (despesasJson.ValueKind != JsonValueKind.Array)
            {
                throw new SolicitacaoInvalidaException("despesas: esperava uma lista.");
            }

            var despesas = new List<Despesa>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var indice = 0;
            foreach (var item in despesasJson.EnumerateArray())
            {
                var despesa = LerDespesa(item, $"despesas[{indice}]");
                if (!ids.Add(despesa.Id))
                {
                    throw new SolicitacaoInvalidaException($"despesas[{indice}].id: id repetido '{despesa.Id}'.");
                }

                despesas.Add(despesa);
                indice++;
            }

            return new Solicitacao(colaborador, periodo, despesas);
        }
    }

    private static Despesa LerDespesa(JsonElement item, string caminho)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um objeto.");
        }

        var id = Texto(item, "id", $"{caminho}.id");
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new SolicitacaoInvalidaException($"{caminho}.id: o id não pode ser vazio.");
        }

        return new Despesa(
            id,
            Data(item, "data", $"{caminho}.data"),
            Texto(item, "categoria", $"{caminho}.categoria"),
            Texto(item, "descricao", $"{caminho}.descricao"),
            Texto(item, "fornecedor", $"{caminho}.fornecedor"),
            Numero(item, "valor", $"{caminho}.valor"),
            Booleano(item, "tem_nota_fiscal", $"{caminho}.tem_nota_fiscal"),
            Moeda(item, $"{caminho}.moeda"));
    }

    // AMB-033: ausente ou nula vale BRL; presente deve ser texto de três letras (A–Z), passado a maiúsculas.
    private static string Moeda(JsonElement item, string caminho)
    {
        if (!item.TryGetProperty("moeda", out var valor) || valor.ValueKind == JsonValueKind.Null)
        {
            return "BRL";
        }

        if (valor.ValueKind != JsonValueKind.String)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um texto.");
        }

        var texto = valor.GetString()!;
        if (texto.Length != 3 || !texto.All(char.IsAsciiLetter))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: moeda inválida '{texto}', esperava um código de três letras (ISO 4217).");
        }

        return texto.ToUpperInvariant();
    }

    private static JsonElement Obrigatorio(JsonElement pai, string nome, string caminho)
    {
        if (!pai.TryGetProperty(nome, out var valor) || valor.ValueKind == JsonValueKind.Null)
        {
            throw new SolicitacaoInvalidaException($"Campo obrigatório ausente: {caminho}.");
        }

        return valor;
    }

    private static JsonElement Objeto(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        if (valor.ValueKind != JsonValueKind.Object)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um objeto.");
        }

        return valor;
    }

    private static string Texto(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        if (valor.ValueKind != JsonValueKind.String)
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava um texto.");
        }

        return valor.GetString()!;
    }

    // AMB-042: rótulo AAAA-MM com mês de 01 a 12; não precisa coincidir com inicio e fim.
    private static string Competencia(JsonElement pai, string caminho)
    {
        var texto = Texto(pai, "competencia", caminho);
        if (!CompetenciaValida(texto))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: competência inválida '{texto}', esperava AAAA-MM (mês de 01 a 12).");
        }

        return texto;
    }

    private static bool CompetenciaValida(string texto) =>
        texto.Length == 7
        && texto[4] == '-'
        && texto.Take(4).All(char.IsAsciiDigit)
        && texto[5] is '0' or '1'
        && char.IsAsciiDigit(texto[6])
        && int.Parse(texto.AsSpan(5, 2), CultureInfo.InvariantCulture) is >= 1 and <= 12;

    private static DateOnly Data(JsonElement pai, string nome, string caminho)
    {
        var texto = Texto(pai, nome, caminho);
        if (!DateOnly.TryParseExact(texto, FormatoData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: data inválida '{texto}', esperava AAAA-MM-DD.");
        }

        LeitorJson.ExigirDataNaFaixa(data, caminho);
        return data;
    }

    private static decimal Numero(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        if (valor.ValueKind != JsonValueKind.Number || !valor.TryGetDecimal(out var numero))
        {
            throw new SolicitacaoInvalidaException(
                valor.ValueKind == JsonValueKind.Number
                    ? $"{caminho}: número fora do que o sistema comporta."
                    : $"{caminho}: esperava um número.");
        }

        LeitorJson.ExigirFaixa(numero, caminho, -LeitorJson.TetoValor, LeitorJson.TetoValor);
        return numero;
    }

    private static bool Booleano(JsonElement pai, string nome, string caminho)
    {
        var valor = Obrigatorio(pai, nome, caminho);
        if (valor.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            throw new SolicitacaoInvalidaException($"{caminho}: esperava verdadeiro ou falso.");
        }

        return valor.GetBoolean();
    }
}
