using System.Text.Json;
using Reembolso.Core;

namespace Reembolso.Cli;

/// <summary>Lê e valida o arquivo de política (spec 4.1.1, RN-012, DT-010). Problema vira <see cref="SolicitacaoInvalidaException"/>.</summary>
public static class LeitorPolitica
{
    public static Politica LerArquivo(string caminho)
    {
        using var documento = LeitorJson.LerDocumento(caminho, "política");
        return Montar(documento.RootElement);
    }

    public static Politica Ler(string json)
    {
        using var documento = LeitorJson.Analisar(json);
        return Montar(documento.RootElement);
    }

    private static Politica Montar(JsonElement raiz)
    {
        if (raiz.ValueKind != JsonValueKind.Object)
        {
            throw new SolicitacaoInvalidaException("A política deve ser um objeto JSON.");
        }

        var versao = LeitorJson.Texto(raiz, "versao", "versao");
        var vigencia = LeitorJson.Data(raiz, "vigencia", "vigencia");
        LeitorJson.ExigirMoedaBaseBrl(raiz);

        var padrao = LerLimites(LeitorJson.Objeto(raiz, "padrao", "padrao"), "padrao");

        var centros = new Dictionary<string, IReadOnlyDictionary<string, LimiteCategoria>>(StringComparer.Ordinal);
        if (raiz.TryGetProperty("centros_custo", out var centrosJson) && centrosJson.ValueKind != JsonValueKind.Null)
        {
            foreach (var centro in LeitorJson.ComoObjeto(centrosJson, "centros_custo").EnumerateObject())
            {
                var chave = Normalizador.PadronizarTexto(centro.Name);
                if (chave.Length == 0)
                {
                    throw new SolicitacaoInvalidaException($"centros_custo.{centro.Name}: nome de centro de custo vazio depois de padronizado.");
                }

                if (centros.ContainsKey(chave))
                {
                    throw new SolicitacaoInvalidaException($"centros_custo: centro de custo repetido '{centro.Name}'.");
                }

                var caminho = $"centros_custo.{centro.Name}";
                centros[chave] = LerLimites(LeitorJson.ComoObjeto(centro.Value, caminho), caminho);
            }
        }

        var piso = LeitorJson.Numero(raiz, "nota_fiscal_obrigatoria_acima_de", "nota_fiscal_obrigatoria_acima_de");
        if (piso < 0)
        {
            throw new SolicitacaoInvalidaException("nota_fiscal_obrigatoria_acima_de: não pode ser negativo.");
        }

        LeitorJson.ExigirFaixa(piso, "nota_fiscal_obrigatoria_acima_de", 0m, LeitorJson.TetoValor);
        LeitorJson.ExigirAteDuasCasas(piso, "nota_fiscal_obrigatoria_acima_de");

        var acrescimo = LeitorJson.Numero(raiz, "acrescimo_em_viagem_percentual", "acrescimo_em_viagem_percentual");
        if (acrescimo < 0)
        {
            throw new SolicitacaoInvalidaException("acrescimo_em_viagem_percentual: não pode ser negativo.");
        }

        LeitorJson.ExigirFaixa(acrescimo, "acrescimo_em_viagem_percentual", 0m, LeitorJson.TetoPercentual);
        LeitorJson.ExigirAteDuasCasas(acrescimo, "acrescimo_em_viagem_percentual");

        return new Politica(versao, vigencia, piso, acrescimo, padrao, centros);
    }

    private static Dictionary<string, LimiteCategoria> LerLimites(JsonElement tabela, string caminho)
    {
        var limites = new Dictionary<string, LimiteCategoria>(StringComparer.Ordinal);
        foreach (var categoria in tabela.EnumerateObject())
        {
            var chave = Normalizador.PadronizarTexto(categoria.Name);
            var campo = $"{caminho}.{categoria.Name}";
            if (chave.Length == 0)
            {
                throw new SolicitacaoInvalidaException($"{campo}: nome de categoria vazio depois de padronizado.");
            }

            if (limites.ContainsKey(chave))
            {
                throw new SolicitacaoInvalidaException($"{caminho}: categoria repetida '{categoria.Name}'.");
            }

            var item = LeitorJson.ComoObjeto(categoria.Value, campo);
            var limite = LeitorJson.Numero(item, "limite", $"{campo}.limite");
            if (limite < 0)
            {
                throw new SolicitacaoInvalidaException($"{campo}.limite: não pode ser negativo.");
            }

            LeitorJson.ExigirFaixa(limite, $"{campo}.limite", 0m, LeitorJson.TetoValor);
            LeitorJson.ExigirAteDuasCasas(limite, $"{campo}.limite");

            var periodicidade = LerPeriodicidade(item, chave, campo);
            limites[chave] = new LimiteCategoria(limite, periodicidade);
        }

        return limites;
    }

    private static Periodicidade LerPeriodicidade(JsonElement item, string categoriaPadronizada, string campo)
    {
        var texto = LeitorJson.Texto(item, "periodicidade", $"{campo}.periodicidade");
        var periodicidade = texto switch
        {
            "dia" => Periodicidade.Dia,
            "diaria" => Periodicidade.Diaria,
            _ => throw new SolicitacaoInvalidaException($"{campo}.periodicidade: valor inválido '{texto}', esperava 'dia' ou 'diaria'."),
        };

        if (CategoriasPolitica.EhHospedagem(categoriaPadronizada) != (periodicidade == Periodicidade.Diaria))
        {
            throw new SolicitacaoInvalidaException(
                $"{campo}.periodicidade: '{texto}' não vale para '{categoriaPadronizada}'; hospedagem exige 'diaria' e as demais categorias, 'dia'.");
        }

        return periodicidade;
    }
}
